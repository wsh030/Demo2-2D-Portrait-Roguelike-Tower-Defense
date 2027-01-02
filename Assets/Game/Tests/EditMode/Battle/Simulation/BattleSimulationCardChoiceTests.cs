using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Run;
using NUnit.Framework;
using Random = System.Random;

namespace Game.Tests.Battle
{
    public sealed class BattleSimulationCardChoiceTests
    {
        private static CardPool CreateCardPool()
        {
            return new CardPool(new[]
            {
                new CardDefinition { Id = "CARD_A" },
                new CardDefinition { Id = "CARD_B" },
                new CardDefinition { Id = "CARD_C" },
                new CardDefinition { Id = "CARD_D" },
                new CardDefinition { Id = "CARD_E" }
            });
        }

        private static BattleSimulation CreateSimulation(
            int xpReward,
            int initialXp,
            int initialLevel,
            int xpPerLevel)
        {
            var definition = new MachineBeastDefinition
            {
                Id = "MB_TEST",
                MaxHp = 5f,
                MoveSpeed = 0f,
                XpReward = xpReward
            };

            var squad = new ResolvedSquad
            {
                SquadId = "SQUAD_TEST",
                Members = new[]
                {
                    new ResolvedSquadMember
                    {
                        Definition = definition,
                        FormationOffset = new Float2(0f, 0f)
                    }
                }
            };

            // 第二个小队 2 秒后才出生，保证第一次击杀后不会立刻胜利。
            var schedule = new List<ScheduledSquadCall>
            {
                new ScheduledSquadCall { DueTime = 0f, Squad = squad, SourceOrder = 0 },
                new ScheduledSquadCall { DueTime = 2f, Squad = squad, SourceOrder = 1 }
            };

            var cannonConfig = new CannonConfig
            {
                BaseAttack = 10f,
                BaseCritRate = 0f,
                BaseCritDamage = 1f,
                AttackRange = 10f,
                AttackInterval = 0.5f
            };

            var rules = new GameRulesConfig
            {
                CardsPerChoice = 3,
                RerollsPerLevelUp = 1,
                WeaknessMultiplier = 1.5f,
                ResistanceMultiplier = 0.75f
            };

            var progression = new ProgressionRuntime
            {
                RunLevel = initialLevel,
                Xp = initialXp
            };
            var cards = new CardRuntime
            {
                PendingLevelUps = 0
            };

            return BattleSimulationTestFactory.Create(
                schedule,
                new Float2(0f, 2f),
                1f,
                cannonConfig,
                new Float2(0f, 0f),
                rulesConfig: rules,
                progression: progression,
                cards: cards,
                cardPool: CreateCardPool(),
                random: new Random(1),
                xpPerLevel: xpPerLevel,
                defenseMaxHp: 100f);
        }

        // 测试：选择合法下标后，对应卡牌加入 AcquiredCards，候选卡清空，待处理升级减一；
        // 处理完最后一次升级后，下一次 Advance 能恢复战斗，生成之后才到期的敌人。
        [Test]
        public void ChooseCard_ValidIndex_RecordsCardAndResumesBattleAfterLastPending()
        {
            BattleSimulation simulation = CreateSimulation(
                xpReward: 20, initialXp: 90, initialLevel: 1, xpPerLevel: 100);

            simulation.Advance(0f);

            string chosenId = simulation.Cards.CardOffers[1];

            IReadOnlyList<BattleFact> facts = simulation.ChooseCard(1);

            Assert.That(
                facts.Select(fact => fact.GetType()),
                Is.EqualTo(new[] { typeof(CardChosen) }));

            Assert.That(facts.OfType<CardChosen>().Single().CardId, Is.EqualTo(chosenId));
            Assert.That(simulation.Cards.AcquiredCards.ToArray(), Is.EqualTo(new[] { chosenId }));
            Assert.That(simulation.Cards.CardOffers, Is.Empty);
            Assert.That(simulation.Cards.PendingLevelUps, Is.EqualTo(0));
            Assert.That(simulation.Cards.RerollUsed, Is.False);

            IReadOnlyList<BattleFact> resumed = simulation.Advance(2f);

            Assert.That(resumed.OfType<EnemySpawned>().Count(), Is.EqualTo(1));
        }

        // 测试：选择不存在的候选卡下标时，返回空事实，不获得卡牌、不清空候选卡、不消耗升级次数。
        [Test]
        public void ChooseCard_InvalidIndex_ReturnsEmptyAndLeavesStateUnchanged()
        {
            BattleSimulation simulation = CreateSimulation(
                xpReward: 20, initialXp: 90, initialLevel: 1, xpPerLevel: 100);

            simulation.Advance(0f);

            string[] offersBefore = simulation.Cards.CardOffers.ToArray();

            Assert.That(simulation.ChooseCard(-1), Is.Empty);
            Assert.That(simulation.ChooseCard(3), Is.Empty);

            Assert.That(simulation.Cards.AcquiredCards, Is.Empty);
            Assert.That(simulation.Cards.CardOffers.ToArray(), Is.EqualTo(offersBefore));
            Assert.That(simulation.Cards.PendingLevelUps, Is.EqualTo(1));
        }

        // 测试：还有多次升级待处理时，选完一次会立刻展示下一组三张新候选卡，
        // 剩余待处理次数加少一，RerollUsed 重置为 false。
        [Test]
        public void ChooseCard_WithRemainingPendingLevelUps_PresentsNextGroupAndResetsReroll()
        {
            BattleSimulation simulation = CreateSimulation(
                xpReward: 40, initialXp: 5, initialLevel: 1, xpPerLevel: 10);

            simulation.Advance(0f);              // PendingLevelUps = 4
            simulation.RerollCards();            // RerollUsed = true

            IReadOnlyList<BattleFact> facts = simulation.ChooseCard(0);

            Assert.That(
                facts.Select(fact => fact.GetType()),
                Is.EqualTo(new[] { typeof(CardChosen), typeof(CardOffersPresented) }));

            Assert.That(simulation.Cards.AcquiredCards.Count, Is.EqualTo(1));
            Assert.That(simulation.Cards.PendingLevelUps, Is.EqualTo(3));
            Assert.That(simulation.Cards.CardOffers.Count, Is.EqualTo(3));
            Assert.That(simulation.Cards.CardOffers.Distinct().Count(), Is.EqualTo(3));
            Assert.That(simulation.Cards.RerollUsed, Is.False);
        }

        // 测试：每级第一次重抽成功，替换三张候选卡、设置 RerollUsed 为 true，
        // 不获得卡牌、不减少待处理升级；第二次重抽被拒绝，候选卡保持不变。
        [Test]
        public void RerollCards_FirstUseAllowed_SecondUseRejected()
        {
            BattleSimulation simulation = CreateSimulation(
                xpReward: 20, initialXp: 90, initialLevel: 1, xpPerLevel: 100);

            simulation.Advance(0f);

            IReadOnlyList<BattleFact> first = simulation.RerollCards();
            CardOffersRerolled rerolled = first.OfType<CardOffersRerolled>().Single();

            Assert.That(rerolled.CardIds.Length, Is.EqualTo(3));
            Assert.That(rerolled.CardIds.Distinct().Count(), Is.EqualTo(3));
            Assert.That(simulation.Cards.CardOffers.ToArray(), Is.EqualTo(rerolled.CardIds));
            Assert.That(simulation.Cards.RerollUsed, Is.True);
            Assert.That(simulation.Cards.PendingLevelUps, Is.EqualTo(1));
            Assert.That(simulation.Cards.AcquiredCards, Is.Empty);

            string[] offersAfterFirstReroll = simulation.Cards.CardOffers.ToArray();

            IReadOnlyList<BattleFact> second = simulation.RerollCards();

            Assert.That(second, Is.Empty);
            Assert.That(simulation.Cards.CardOffers.ToArray(),
                Is.EqualTo(offersAfterFirstReroll));
            Assert.That(simulation.Cards.RerollUsed, Is.True);
            Assert.That(simulation.Cards.PendingLevelUps, Is.EqualTo(1));
        }

        // 测试：跳过后不获得卡牌，候选卡清空，待处理升级减一；
        // 如果还有待处理升级，会立即发出下一组 CardOffersPresented，并重置 RerollUsed。
        [Test]
        public void SkipCardChoice_WithRemainingPendingLevelUps_OpensNextGroupWithoutGrantingCard()
        {
            BattleSimulation simulation = CreateSimulation(
                xpReward: 40, initialXp: 5, initialLevel: 1, xpPerLevel: 10);

            simulation.Advance(0f);              // PendingLevelUps = 4

            IReadOnlyList<BattleFact> facts = simulation.SkipCardChoice();

            Assert.That(
                facts.Select(fact => fact.GetType()),
                Is.EqualTo(new[] { typeof(CardOfferSkipped), typeof(CardOffersPresented) }));

            Assert.That(simulation.Cards.AcquiredCards, Is.Empty);
            Assert.That(simulation.Cards.PendingLevelUps, Is.EqualTo(3));
            Assert.That(simulation.Cards.CardOffers.Count, Is.EqualTo(3));
            Assert.That(simulation.Cards.RerollUsed, Is.False);
        }
    }
}