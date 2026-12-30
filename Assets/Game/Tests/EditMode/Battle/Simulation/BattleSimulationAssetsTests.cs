using System.Linq;
using Game.Battle;
using Game.Levels;
using Game.Run;
using NUnit.Framework;
using UnityEngine;

namespace Game.Tests.Battle
{
    //测试证明从实际关卡和小队资产解析出来的数据确实能接上模拟层
    public class BattleSimulationAssetsTests
    {

        
        [Test]
        public void Level001_AllSquadsSpawn_AtConfiguredOffsets()
        {
            

            LevelRepository repository = LevelRepository.LoadFormalFromResources();
            MachineSquadDatabase squadDb =
                Resources.Load<MachineSquadDatabase>("Config/MachineSquadDatabase");
            MachineBeastDatabase beastDb =
                Resources.Load<MachineBeastDatabase>("Config/MachineBeastDatabase");

            Assert.That(repository.TryGetContent("LEVEL_001", out LevelContent content), Is.True);
            Assert.That(squadDb, Is.Not.Null);
            Assert.That(beastDb, Is.Not.Null);

            CardDatabase cardDb =
                 Resources.Load<CardDatabase>("Config/CardDatabase");

            Assert.That(cardDb, Is.Not.Null);

            var builder = new BattleSetupBuilder(squadDb, beastDb, cardDb);
            var schedule = builder.BuildSchedule(content);
            

            Assert.That(schedule.Count, Is.EqualTo(7));
            Assert.That(
                schedule.Select(c => c.DueTime).ToArray(),
                Is.EqualTo(new[] { 0f, 2f, 12f, 13.5f, 28f, 30f, 32f }));


            var cannonConfig = new CannonConfig
            {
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
                DefenseMaxHp = 1000f,
                DefenseHp = 1000f
            };
            CardPool cardPool = builder.BuildCardPool(content);
            var simulation = BattleSimulationTestFactory.Create(
    schedule,
    new Float2(0f, 100f),
    1f,
    cannonConfig,
    new Float2(9999f, 9999f),
    rulesConfig: rules,
    state: state,
    cardPool: cardPool,
    random: new System.Random(1));
            simulation.Advance(100f);

            Assert.That(simulation.Enemies.Count, Is.EqualTo(16));
            Assert.That(
                simulation.Enemies.Select(e => e.InstanceId).ToArray(),
                Is.EqualTo(Enumerable.Range(1, 16).ToArray()));
        }

        
    }
    
}
