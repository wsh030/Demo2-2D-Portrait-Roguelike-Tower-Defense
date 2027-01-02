using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Run;
using NUnit.Framework;

namespace Game.Tests.Battle
{
    public sealed class BattleSimulationProgressionTests
    {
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

            var schedule = new List<ScheduledSquadCall>
            {
                new ScheduledSquadCall
                {
                    DueTime = 0f,
                    Squad = squad,
                    SourceOrder = 0
                }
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
                rules,
                CreateTestCardPool(),
                new System.Random(1),
                xpPerLevel,
                defenseMaxHp: 100f,
                progression: progression,
                cards: cards);
        }

        private static CardPool CreateTestCardPool()
        {
            return new CardPool(new[]
            {
        new CardDefinition { Id = "CARD_TEST_A" },
        new CardDefinition { Id = "CARD_TEST_B" },
        new CardDefinition { Id = "CARD_TEST_C" }
    });
        }

        // 测试：击杀敌人获得经验，但经验没达到升级阈值时，只增加 Xp，不升级也不增加待选次数。
        [Test]
        public void Advance_KillEnemyBelowThreshold_AddsXpWithoutLevelUp()
        {
            BattleSimulation simulation = CreateSimulation(
                xpReward: 40,
                initialXp: 0,
                initialLevel: 1,
                xpPerLevel: 100);

            IReadOnlyList<BattleFact> facts = simulation.Advance(0f);

            Assert.That(facts.OfType<EnemyDied>().Count(), Is.EqualTo(1));
            Assert.That(simulation.Progression.Xp, Is.EqualTo(40));
            Assert.That(simulation.Progression.RunLevel, Is.EqualTo(1));
            Assert.That(simulation.Cards.PendingLevelUps, Is.EqualTo(0));
        }

        // 测试：击杀后经验达到升级阈值时消耗一级所需经验、等级加一、待选升级次数加一，剩余经验保留。
        [Test]
        public void Advance_KillEnemyReachesThreshold_LevelsUpOnceAndKeepsRemainder()
        {
            BattleSimulation simulation = CreateSimulation(
                xpReward: 20,
                initialXp: 90,
                initialLevel: 1,
                xpPerLevel: 100);

            simulation.Advance(0f);

            Assert.That(simulation.Progression.Xp, Is.EqualTo(10));
            Assert.That(simulation.Progression.RunLevel, Is.EqualTo(2));
            Assert.That(simulation.Cards.PendingLevelUps, Is.EqualTo(1));
        }

        // 测试：一次击杀给予的经验足够跨越多个阈值时，可以连续升多级，每一级都增加一次待选升级。
        [Test]
        public void Advance_KillEnemyGrantsMultipleLevels_QueuesEveryLevelUp()
        {
            BattleSimulation simulation = CreateSimulation(
                xpReward: 40,
                initialXp: 5,
                initialLevel: 1,
                xpPerLevel: 10);

            simulation.Advance(0f);

            Assert.That(simulation.Progression.Xp, Is.EqualTo(5));
            Assert.That(simulation.Progression.RunLevel, Is.EqualTo(5));
            Assert.That(simulation.Cards.PendingLevelUps, Is.EqualTo(4));
        }
    }
}