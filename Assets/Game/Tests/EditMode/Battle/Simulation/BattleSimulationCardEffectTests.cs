using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Run;
using NUnit.Framework;
using Random = System.Random;

namespace Game.Tests.Battle
{
    public sealed class BattleSimulationCardEffectTests
    {
        private static CardPool CreatePool()
        {
            var attackCard = new CardDefinition
            {
                Id = "CARD_ATTACK",
                Modifiers = new List<StatModifierDefinition>
                {
                    new StatModifierDefinition
                    {
                        TargetSkillId = "SKILL_PHYSICAL_BULLET",
                        Stat = SkillStatType.Damage,
                        Operation = StatModifierOperation.PercentAdd,
                        Value = 0.2f
                    }
                }
            };

            // 卡池正好 3 张、三选一，所以每次候选里一定有攻击卡
            return new CardPool(new[]
            {
                attackCard,
                new CardDefinition { Id = "CARD_B" },
                new CardDefinition { Id = "CARD_C" }
            });
        }

        private static CannonConfig CreateCannonConfig()
        {
            return new CannonConfig
            {
                BaseAttack = 10f,
                BaseCritRate = 0f,
                BaseCritDamage = 1f,
                AttackRange = 10f,
                AttackInterval = 0.5f
            };
        }

        private static BattleSimulation CreateSimulation(
            CannonConfig cannonConfig,
            CardPool pool,
            int pendingLevelUps)
        {
            var enemy = new MachineBeastDefinition
            {
                Id = "MB_TARGET",
                MaxHp = 1000f,
                MoveSpeed = 0f,
                XpReward = 0
            };

            var squad = new ResolvedSquad
            {
                SquadId = "SQUAD_TEST",
                Members = new[]
                {
                    new ResolvedSquadMember
                    {
                        Definition = enemy,
                        FormationOffset = new Float2(0f, 0f)
                    }
                }
            };

            var schedule = new List<ScheduledSquadCall>
            {
                new ScheduledSquadCall { DueTime = 0f, Squad = squad, SourceOrder = 0 }
            };

            var progression = new ProgressionRuntime
            {
                RunLevel = 1
            };
            var cards = new CardRuntime
            {
                PendingLevelUps = pendingLevelUps
            };

            var rules = new GameRulesConfig
            {
                CardsPerChoice = 3,
                RerollsPerLevelUp = 1,
                WeaknessMultiplier = 1.5f,
                ResistanceMultiplier = 0.75f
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
                cardPool: pool,
                random: new Random(1));
        }

        [TestCase(1, 12f)]
        [TestCase(2, 14f)]
        public void ChooseCard_AttackPercent_StacksAndChangesActualDamage(
            int pickCount,
            float expectedDamage)
        {
            CannonConfig cannonConfig = CreateCannonConfig();
            CardPool pool = CreatePool();
            BattleSimulation simulation =
                CreateSimulation(cannonConfig, pool, pickCount);

            IReadOnlyList<BattleFact> first = simulation.Advance(0f);

            Assert.That(
                first.OfType<EnemyDamaged>().Single().Amount,
                Is.EqualTo(10f).Within(0.0001f));

            for (int i = 0; i < pickCount; i++)
            {
                int index = simulation.Cards.CardOffers.IndexOf("CARD_ATTACK");
                Assert.That(index, Is.GreaterThanOrEqualTo(0));
                simulation.ChooseCard(index);
            }

            IReadOnlyList<BattleFact> second = simulation.Advance(0.5f);

            Assert.That(
                second.OfType<EnemyDamaged>().Single().Amount,
                Is.EqualTo(expectedDamage).Within(0.0001f));

            Assert.That(cannonConfig.BaseAttack, Is.EqualTo(10f));
        }

        [Test]
        public void NewSimulation_WithSameConfig_DoesNotKeepModifiers()
        {
            CannonConfig cannonConfig = CreateCannonConfig();
            CardPool pool = CreatePool();

            BattleSimulation firstRun = CreateSimulation(cannonConfig, pool, 1);
            firstRun.Advance(0f);
            firstRun.ChooseCard(firstRun.Cards.CardOffers.IndexOf("CARD_ATTACK"));

            BattleSimulation secondRun = CreateSimulation(cannonConfig, pool, 0);
            IReadOnlyList<BattleFact> facts = secondRun.Advance(0f);

            Assert.That(
                facts.OfType<EnemyDamaged>().Single().Amount,
                Is.EqualTo(10f).Within(0.0001f));
        }
    }
}