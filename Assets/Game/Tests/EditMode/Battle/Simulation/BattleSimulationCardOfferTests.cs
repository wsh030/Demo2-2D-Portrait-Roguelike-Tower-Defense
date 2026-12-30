using System;
using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Run;
using NUnit.Framework;
using Random = System.Random;

namespace Game.Tests.Battle
{
    public sealed class BattleSimulationCardOfferTests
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

        // includeFutureCall = true 时，时间表里还有一只 2 秒后才出生的敌人，
        // 所以第一只被击杀后战斗还没胜利，可以进入升级选卡。
        private static BattleSimulation CreateSimulation(
            bool includeFutureCall,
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

            var schedule = new List<ScheduledSquadCall>
            {
                new ScheduledSquadCall
                {
                    DueTime = 0f,
                    Squad = squad,
                    SourceOrder = 0
                }
            };

            if (includeFutureCall)
            {
                schedule.Add(new ScheduledSquadCall
                {
                    DueTime = 2f,
                    Squad = squad,
                    SourceOrder = 1
                });
            }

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

            var state = new RunState
            {
                DefenseMaxHp = 100f,
                DefenseHp = 100f,
                RunLevel = initialLevel,
                Xp = initialXp
            };

            return BattleSimulationTestFactory.Create(
                schedule,
                new Float2(0f, 2f),
                1f,
                cannonConfig,
                new Float2(0f, 0f),
                rules,
                state,
                CreateCardPool(),
                new Random(1),
                xpPerLevel);
        }

        // 测试：战斗中击杀敌人升一级时，会打开三张互不相同且属于本关卡池的候选卡，
        // 写入 RunState.CardOffers，并发出包含同样卡牌 ID 的 CardOffersPresented 事实。
        [Test]
        public void Advance_LevelUpWhileBattleContinues_OpensThreeDistinctConfiguredOffers()
        {
            BattleSimulation simulation = CreateSimulation(
                includeFutureCall: true,
                xpReward: 20,
                initialXp: 90,
                initialLevel: 1,
                xpPerLevel: 100);

            IReadOnlyList<BattleFact> facts = simulation.Advance(0f);

            CardOffersPresented presented =
                facts.OfType<CardOffersPresented>().Single();

            Assert.That(presented.CardIds.Length, Is.EqualTo(3));
            Assert.That(presented.CardIds.Distinct().Count(), Is.EqualTo(3));

            var allowedIds = new HashSet<string>(
                new[] { "CARD_A", "CARD_B", "CARD_C", "CARD_D", "CARD_E" });

            Assert.That(presented.CardIds.All(id => allowedIds.Contains(id)), Is.True);
            Assert.That(
                simulation.State.CardOffers.ToArray(),
                Is.EqualTo(presented.CardIds));

            Assert.That(simulation.State.RunLevel, Is.EqualTo(2));
            Assert.That(simulation.State.Xp, Is.EqualTo(10));
            Assert.That(simulation.State.PendingLevelUps, Is.EqualTo(1));
            Assert.That(simulation.State.RerollUsed, Is.False);
            Assert.That(simulation.State.Outcome, Is.Null);
        }

        // 测试：已经出现候选卡但还没处理时，继续 Advance 不会推进时间，也不会生成后续敌人，
        // CardOffers 和待处理升级次数保持不变。
        [Test]
        public void Advance_WhileOffersAreWaiting_FreezesBattleAndKeepsOffers()
        {
            BattleSimulation simulation = CreateSimulation(
                includeFutureCall: true,
                xpReward: 20,
                initialXp: 90,
                initialLevel: 1,
                xpPerLevel: 100);

            simulation.Advance(0f);

            string[] offersBefore = simulation.State.CardOffers.ToArray();

            IReadOnlyList<BattleFact> pausedFacts = simulation.Advance(5f);

            Assert.That(pausedFacts, Is.Empty);
            Assert.That(simulation.Enemies, Is.Empty);
            Assert.That(
                simulation.State.CardOffers.ToArray(),
                Is.EqualTo(offersBefore));
            Assert.That(simulation.State.PendingLevelUps, Is.EqualTo(1));
            Assert.That(simulation.State.Outcome, Is.Null);
        }

        // 测试：升了多级时，这次只展示一组三张卡，不会一次生成 12 张；
        // 所有升级次数保留在 PendingLevelUps 中，后续逐个处理。
        [Test]
        public void Advance_MultipleLevelUps_OpensOnlyOneGroupAndKeepsPendingCount()
        {
            BattleSimulation simulation = CreateSimulation(
                includeFutureCall: true,
                xpReward: 40,
                initialXp: 5,
                initialLevel: 1,
                xpPerLevel: 10);

            IReadOnlyList<BattleFact> facts = simulation.Advance(0f);

            Assert.That(simulation.State.RunLevel, Is.EqualTo(5));
            Assert.That(simulation.State.PendingLevelUps, Is.EqualTo(4));
            Assert.That(simulation.State.CardOffers.Count, Is.EqualTo(3));
            Assert.That(facts.OfType<CardOffersPresented>().Single().CardIds.Length,
                Is.EqualTo(3));
        }

        // 测试：最后一击同时获得足够升级的经验时，因为已经胜利，不打开候选卡，
        // CardOffers 保持为空，也不会发出 CardOffersPresented。
        [Test]
        public void Advance_FinalKillAlsoLevelsUp_DoesNotOpenOffersAfterVictory()
        {
            BattleSimulation simulation = CreateSimulation(
                includeFutureCall: false,
                xpReward: 20,
                initialXp: 90,
                initialLevel: 1,
                xpPerLevel: 100);

            IReadOnlyList<BattleFact> facts = simulation.Advance(0f);

            Assert.That(simulation.State.Outcome, Is.EqualTo(Game.Save.RunOutcome.Victory));
            Assert.That(simulation.State.CardOffers, Is.Empty);
            Assert.That(facts.OfType<CardOffersPresented>(), Is.Empty);
        }
    }
}