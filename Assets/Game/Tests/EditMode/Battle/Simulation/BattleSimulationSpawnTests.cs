using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Run;
using NUnit.Framework;

namespace Game.Tests.Battle
{
    public sealed class BattleSimulationSpawnTests
    {
        private static MachineBeastDefinition CreateDefinition(string id, float maxHp)
        {
            return new MachineBeastDefinition
            {
                Id = id,
                MaxHp = maxHp
            };
        }

        private static ResolvedSquad CreateSquad(
            string squadId,
            MachineBeastDefinition definition,
            params Float2[] offsets)
        {
            var members = new ResolvedSquadMember[offsets.Length];

            for (int i = 0; i < offsets.Length; i++)
            {
                members[i] = new ResolvedSquadMember
                {
                    Definition = definition,
                    FormationOffset = offsets[i]
                };
            }

            return new ResolvedSquad
            {
                SquadId = squadId,
                Members = members
            };
        }

        // 出生、移动测试不关心大炮，让大炮离得很远且射程为 0，永不干扰。
        private static BattleSimulation CreateSimulation(
            IReadOnlyList<ScheduledSquadCall> schedule,
            Float2 spawnAnchor,
            float defenseLineY = 1f)
        {
            
            return BattleSimulationTestFactory.Create(
                schedule,
                spawnAnchor,
                defenseLineY);
        }

       

        [Test]
        public void Advance_DueSquad_SpawnsAllMembersAtAnchorPlusOffset()
        {
            MachineBeastDefinition definition = CreateDefinition("MB_SCAVENGER", 30f);
            ResolvedSquad squad = CreateSquad(
                "SQUAD_TEST_A",
                definition,
                new Float2(0f, 0f),
                new Float2(2f, 3f));

            var schedule = new List<ScheduledSquadCall>
            {
                new ScheduledSquadCall
                {
                    DueTime = 0f,
                    Squad = squad,
                    SourceOrder = 0
                }
            };

            BattleSimulation simulation = CreateSimulation(
                schedule, new Float2(100f, 50f), defenseLineY: 1f);

            IReadOnlyList<BattleFact> facts = simulation.Advance(0f);

            EnemySpawned[] spawned = facts.OfType<EnemySpawned>().ToArray();

            Assert.That(spawned.Length, Is.EqualTo(2));
            Assert.That(simulation.Enemies.Count, Is.EqualTo(2));

            Assert.That(simulation.Enemies[0].InstanceId, Is.EqualTo(1));
            Assert.That(simulation.Enemies[1].InstanceId, Is.EqualTo(2));

            Assert.That(simulation.Enemies[0].Position.X, Is.EqualTo(100f));
            Assert.That(simulation.Enemies[0].Position.Y, Is.EqualTo(50f));
            Assert.That(simulation.Enemies[1].Position.X, Is.EqualTo(102f));
            Assert.That(simulation.Enemies[1].Position.Y, Is.EqualTo(53f));

            Assert.That(simulation.Enemies[0].Hp, Is.EqualTo(30f));
            Assert.That(simulation.Enemies[0].Definition, Is.SameAs(definition));
            Assert.That(spawned[0].DefinitionId, Is.EqualTo("MB_SCAVENGER"));
        }

        [Test]
        public void Advance_BeforeDueTime_ReturnsNoSpawnFact_AndSpawnsLater()
        {
            MachineBeastDefinition definition = CreateDefinition("MB_SCOUT", 20f);
            ResolvedSquad squad = CreateSquad(
                "SQUAD_TEST_B",
                definition,
                new Float2(0f, 0f));

            var schedule = new List<ScheduledSquadCall>
            {
                new ScheduledSquadCall
                {
                    DueTime = 2f,
                    Squad = squad,
                    SourceOrder = 0
                }
            };

            BattleSimulation simulation = CreateSimulation(
                schedule, new Float2(0f, 10f), defenseLineY: 1f);

            IReadOnlyList<BattleFact> early = simulation.Advance(1.9f);

            Assert.That(early.OfType<EnemySpawned>(), Is.Empty);
            Assert.That(simulation.Enemies, Is.Empty);

            IReadOnlyList<BattleFact> onTime = simulation.Advance(0.2f);

            Assert.That(onTime.OfType<EnemySpawned>().Count(), Is.EqualTo(1));
            Assert.That(simulation.Enemies.Count, Is.EqualTo(1));
        }

        [Test]
        public void Advance_LargeStep_SpawnsAllDueCallsOnceWithUniqueInstances()
        {
            MachineBeastDefinition a = CreateDefinition("MB_A", 10f);
            MachineBeastDefinition b = CreateDefinition("MB_B", 10f);

            ResolvedSquad squadA = CreateSquad(
                "SQUAD_A", a,
                new Float2(0f, 0f),
                new Float2(1f, 0f));

            ResolvedSquad squadB = CreateSquad(
                "SQUAD_B", b,
                new Float2(0f, 0f));

            var schedule = new List<ScheduledSquadCall>
            {
                new ScheduledSquadCall { DueTime = 0f, Squad = squadA, SourceOrder = 0 },
                new ScheduledSquadCall { DueTime = 2f, Squad = squadB, SourceOrder = 1 },
                new ScheduledSquadCall { DueTime = 5f, Squad = squadA, SourceOrder = 2 }
            };

            BattleSimulation simulation = CreateSimulation(
                schedule, new Float2(0f, 10f), defenseLineY: 1f);

            IReadOnlyList<BattleFact> facts = simulation.Advance(6f);

            Assert.That(simulation.Enemies.Count, Is.EqualTo(5));
            Assert.That(facts.OfType<EnemySpawned>().Count(), Is.EqualTo(5));

            int[] ids = simulation.Enemies.Select(e => e.InstanceId).ToArray();
            Assert.That(ids, Is.EqualTo(new[] { 1, 2, 3, 4, 5 }));

            string[] order = simulation.Enemies.Select(e => e.Definition.Id).ToArray();
            Assert.That(
                order,
                Is.EqualTo(new[] { "MB_A", "MB_A", "MB_B", "MB_A", "MB_A" }));

            IReadOnlyList<BattleFact> more = simulation.Advance(10f);

            Assert.That(more.OfType<EnemySpawned>(), Is.Empty);
            Assert.That(simulation.Enemies.Count, Is.EqualTo(5));
        }

        [Test]
        public void Advance_MovesAtMoveSpeed_ThenStopsExactlyAtDefenseLine()
        {
            MachineBeastDefinition definition = CreateDefinition("MB_SCAVENGER", 40f);
            definition.MoveSpeed = 0.06f;

            ResolvedSquad squad = CreateSquad(
                "SQUAD_TEST_A", definition, new Float2(0f, 0f));

            var schedule = new List<ScheduledSquadCall>
            {
                new ScheduledSquadCall { DueTime = 0f, Squad = squad, SourceOrder = 0 }
            };

            BattleSimulation simulation = CreateSimulation(
                schedule, new Float2(5f, 10f), defenseLineY: 1f);

            simulation.Advance(0f);
            simulation.Advance(1f);

            EnemyRuntime enemy = simulation.Enemies[0];

            Assert.That(enemy.Position.X, Is.EqualTo(5f).Within(0.0001f));
            Assert.That(enemy.Position.Y, Is.EqualTo(9.94f).Within(0.0001f));
            Assert.That(enemy.IsAtDefenseLine, Is.False);

            simulation.Advance(1000f);

            Assert.That(enemy.Position.Y, Is.EqualTo(1f).Within(0.0001f));
            Assert.That(enemy.IsAtDefenseLine, Is.True);

            simulation.Advance(5f);

            Assert.That(enemy.Position.Y, Is.EqualTo(1f).Within(0.0001f));
        }
    }
}