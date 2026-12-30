using Game.Battle;
using Game.Run;
using Game.Save;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Game.Tests.Battle
{
    public sealed class BattleSimulationDamageTests
    {
        // 场景：
        // 敌人 MaxHp = 15，MoveSpeed = 0，出生在 (0,2)
        // 大炮在 (0,0)，BaseAttack = 10，射程 10，攻击间隔 0.5
        // 防线高度 1。敌人始终在射程内且不会移动。
        private static BattleSimulation CreateSimulation()
        {
            var definition = new MachineBeastDefinition
            {
                Id = "MB_SCAVENGER",
                MaxHp = 15f,
                MoveSpeed = 0f
            };

            var squad = new ResolvedSquad
            {
                SquadId = "SQUAD_TEST_A",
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
            var state = new RunState
            {
                DefenseMaxHp = 1000f,
                DefenseHp = 1000f
            };
            return BattleSimulationTestFactory.Create(
                schedule,
                new Float2(0f, 2f),
                1f,
                cannonConfig,
                new Float2(0f, 0f),
                rulesConfig: rules,
                state: state,
                random: new Random(1));

        }
        


        [Test]
        public void Advance_FirstHit_ReducesHpAndEmitsDamageFact()
        {
            BattleSimulation simulation = CreateSimulation();

            IReadOnlyList<BattleFact> facts = simulation.Advance(0f);

            // 本次推进依次发生：出生、开火、受伤
            Assert.That(
                facts.Select(fact => fact.GetType()),
                Is.EqualTo(new[]
                {
                    typeof(EnemySpawned),
                    typeof(CannonFired),
                    typeof(EnemyDamaged)
                }));

            EnemySpawned spawned = facts.OfType<EnemySpawned>().Single();
            CannonFired shot = facts.OfType<CannonFired>().Single();
            EnemyDamaged hit = facts.OfType<EnemyDamaged>().Single();

            Assert.That(shot.TargetInstanceId, Is.EqualTo(spawned.InstanceId));
            Assert.That(hit.TargetInstanceId, Is.EqualTo(shot.TargetInstanceId));

            Assert.That(hit.Amount, Is.EqualTo(10f));
            Assert.That(hit.HpAfter, Is.EqualTo(5f));

            // 还剩 5 点生命，不应该死亡
            Assert.That(facts.OfType<EnemyDied>(), Is.Empty);
            Assert.That(simulation.Enemies.Count, Is.EqualTo(1));

            EnemyRuntime enemy = simulation.Enemies.Single();
            Assert.That(enemy.InstanceId, Is.EqualTo(1));
            Assert.That(enemy.Hp, Is.EqualTo(5f));
            Assert.That(enemy.IsDead, Is.False);
        }

        [Test]
        public void Advance_LethalHit_EmitsDamagedThenDiedAndRemovesEnemy()
        {
            BattleSimulation simulation = CreateSimulation();

            simulation.Advance(0f); // 第一炮：15 → 5

            IReadOnlyList<BattleFact> facts = simulation.Advance(0.5f);

            // 第二炮恰好冷却完毕：开火、受伤、死亡
            Assert.That(
            facts.Select(fact => fact.GetType()),
            Is.EqualTo(new[]
            {
                typeof(CannonFired),
                typeof(EnemyDamaged),
                typeof(EnemyDied),
                 typeof(BattleEnded)
            }));

            Assert.That(
            facts.OfType<BattleEnded>().Single().Outcome,
            Is.EqualTo(RunOutcome.Victory));

            CannonFired shot = facts.OfType<CannonFired>().Single();
            EnemyDamaged hit = facts.OfType<EnemyDamaged>().Single();
            EnemyDied died = facts.OfType<EnemyDied>().Single();

            Assert.That(hit.TargetInstanceId, Is.EqualTo(shot.TargetInstanceId));

            // Amount 记录本次攻击的伤害，即使实际只剩 5 点生命
            Assert.That(hit.Amount, Is.EqualTo(10f));
            Assert.That(hit.HpAfter, Is.EqualTo(0f));

            Assert.That(died.InstanceId, Is.EqualTo(hit.TargetInstanceId));
            Assert.That(died.Position.X, Is.EqualTo(0f).Within(0.0001f));
            Assert.That(died.Position.Y, Is.EqualTo(2f).Within(0.0001f));

            // 死亡后立刻从存活名单移除
            Assert.That(simulation.Enemies, Is.Empty);
        }

        [Test]
        public void Advance_AfterEnemyDies_DoesNotShootOrDamageAgain()
        {
            BattleSimulation simulation = CreateSimulation();

            simulation.Advance(0f);  // 第一炮
            simulation.Advance(0.5f); // 第二炮击杀

            IReadOnlyList<BattleFact> later = simulation.Advance(5f);

            Assert.That(later.OfType<CannonFired>(), Is.Empty);
            Assert.That(later.OfType<EnemyDamaged>(), Is.Empty);
            Assert.That(later.OfType<EnemyDied>(), Is.Empty);
            Assert.That(simulation.Enemies, Is.Empty);
        }
    }
}