using System;
using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Run;
using Game.Save;
using NUnit.Framework;

namespace Game.Tests.Battle
{
    public sealed class BattleSimulationDefenseTests
    {
        private static BattleSimulation CreateDefenseSimulation(
            float defenseHp,
            float defenseDamage,
            float attackDelay,
            float attackInterval)
        {
            var definition = new MachineBeastDefinition
            {
                Id = "MB_TEST",
                MaxHp = 100f,
                MoveSpeed = 0f,
                DefenseDamage = defenseDamage,
                AttackDelay = attackDelay,
                AttackInterval = attackInterval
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
                new ScheduledSquadCall { DueTime = 0f, Squad = squad, SourceOrder = 0 }
            };

            // 让大炮不参与，只验证防线受击。
            var cannonConfig = new CannonConfig
            {
                BaseAttack = 0f,
                BaseCritRate = 0f,
                BaseCritDamage = 1f,
                AttackRange = 0f,
                AttackInterval = 1f
            };

            var rules = new GameRulesConfig
            {
                WeaknessMultiplier = 1.5f,
                ResistanceMultiplier = 0.75f
            };

            var state = new RunState
            {
                DefenseMaxHp = defenseHp,
                DefenseHp = defenseHp
            };

            return BattleSimulationTestFactory.Create(
    schedule,
    new Float2(0f, 1f),
    1f,
    cannonConfig,
    new Float2(9999f, 9999f),
    rulesConfig: rules,
    state: state,
    random: new Random(1));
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
        [Test]
        public void Advance_AtDefenseLine_WaitsAttackDelayThenDamagesDefense()
        {
            BattleSimulation simulation =
                CreateDefenseSimulation(100f, 5f, 2f, 1f);

            simulation.Advance(0f);      // 出生
            simulation.Advance(0.01f);   // 让 UpdateMovement 标记已抵达防线

            Assert.That(simulation.Enemies.Single().IsAtDefenseLine, Is.True);

            IReadOnlyList<BattleFact> waiting = simulation.Advance(1.9f);

            Assert.That(simulation.State.DefenseHp, Is.EqualTo(100f));
            Assert.That(waiting.OfType<DefenseDamaged>(), Is.Empty);

            IReadOnlyList<BattleFact> attacked = simulation.Advance(0.2f);

            DefenseDamaged damage = attacked.OfType<DefenseDamaged>().Single();

            Assert.That(damage.SourceInstanceId, Is.EqualTo(1));
            Assert.That(damage.Amount, Is.EqualTo(5f));
            Assert.That(damage.DefenseHpAfter, Is.EqualTo(95f));
            Assert.That(simulation.State.DefenseHp, Is.EqualTo(95f));
            Assert.That(simulation.State.Outcome, Is.Null);
            Assert.That(attacked.OfType<BattleEnded>(), Is.Empty);
        }

        [Test]
        public void Advance_DefenseHpReachesZero_EmitsDefeatAndStops()
        {
            BattleSimulation simulation =
                CreateDefenseSimulation(3f, 2f, 1f, 0.5f);

            simulation.Advance(0f);
            simulation.Advance(0.01f);

            simulation.Advance(1.1f); // 第一次攻击：3 → 1

            Assert.That(simulation.State.DefenseHp, Is.EqualTo(1f));
            Assert.That(simulation.State.Outcome, Is.Null);

            IReadOnlyList<BattleFact> fatal = simulation.Advance(0.6f);

            DefenseDamaged damage = fatal.OfType<DefenseDamaged>().Single();
            BattleEnded ended = fatal.OfType<BattleEnded>().Single();

            Assert.That(damage.DefenseHpAfter, Is.EqualTo(0f));
            Assert.That(simulation.State.DefenseHp, Is.EqualTo(0f));
            Assert.That(simulation.State.Outcome, Is.EqualTo(RunOutcome.Defeat));
            Assert.That(ended.Outcome, Is.EqualTo(RunOutcome.Defeat));

            IReadOnlyList<BattleFact> later = simulation.Advance(10f);

            Assert.That(later, Is.Empty);
            Assert.That(simulation.State.DefenseHp, Is.EqualTo(0f));
            Assert.That(simulation.State.Outcome, Is.EqualTo(RunOutcome.Defeat));
        }

        [Test]
        public void Advance_LastEnemyKilledAfterAllCallsSpawned_EmitsVictory()
        {
            var definition = new MachineBeastDefinition
            {
                Id = "MB_WEAK",
                MaxHp = 5f,
                MoveSpeed = 0f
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
                new ScheduledSquadCall { DueTime = 0f, Squad = squad, SourceOrder = 0 }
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

            var state = new RunState
            {
                DefenseMaxHp = 100f,
                DefenseHp = 100f
            };

            var simulation = BattleSimulationTestFactory.Create(
                schedule,
                new Float2(0f, 2f),
                1f,
                cannonConfig,
                new Float2(0f, 0f),
                rules,
                state,
                CreateTestCardPool(),
    new System.Random(1));

            IReadOnlyList<BattleFact> facts = simulation.Advance(0f);

            Assert.That(
                facts.Select(fact => fact.GetType()),
                Is.EqualTo(new[]
                {
                    typeof(EnemySpawned),
                    typeof(CannonFired),
                    typeof(EnemyDamaged),
                    typeof(EnemyDied),
                    typeof(BattleEnded)
                }));

            Assert.That(
                facts.OfType<BattleEnded>().Single().Outcome,
                Is.EqualTo(RunOutcome.Victory));
            Assert.That(simulation.State.Outcome, Is.EqualTo(RunOutcome.Victory));
            Assert.That(simulation.Enemies, Is.Empty);

            Assert.That(simulation.Advance(5f), Is.Empty);
            Assert.That(simulation.State.DefenseHp, Is.EqualTo(100f));
        }

        [Test]
        public void Advance_TwoEnemiesAtDefense_BothDamageDefenseInSameTick()
        {
            var definition = new MachineBeastDefinition
            {
                Id = "MB_TEST",
                MaxHp = 100f,
                MoveSpeed = 0f,
                DefenseDamage = 5f,
                AttackDelay = 1f,
                AttackInterval = 1f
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
            },
            new ResolvedSquadMember
            {
                Definition = definition,
                FormationOffset = new Float2(1f, 0f)
            }
        }
            };

            var schedule = new List<ScheduledSquadCall>
    {
        new ScheduledSquadCall { DueTime = 0f, Squad = squad, SourceOrder = 0 }
    };

            var cannonConfig = new CannonConfig
            {
                BaseAttack = 0f,
                BaseCritRate = 0f,
                BaseCritDamage = 1f,
                AttackRange = 0f,
                AttackInterval = 1f
            };

            var rules = new GameRulesConfig
            {
                WeaknessMultiplier = 1.5f,
                ResistanceMultiplier = 0.75f
            };

            var state = new RunState
            {
                DefenseMaxHp = 100f,
                DefenseHp = 100f
            };

            var simulation = BattleSimulationTestFactory.Create(
                schedule,
                new Float2(0f, 1f),
                1f,
                cannonConfig,
                new Float2(9999f, 9999f),
                rules,
                state,
                CreateTestCardPool(),
    new System.Random(1));

            simulation.Advance(0f);
            simulation.Advance(0.01f);

            IReadOnlyList<BattleFact> facts = simulation.Advance(1f);

            Assert.That(facts.OfType<DefenseDamaged>().Count(), Is.EqualTo(2));
            Assert.That(simulation.State.DefenseHp, Is.EqualTo(90f));
            Assert.That(simulation.State.Outcome, Is.Null);
        }
    }
}