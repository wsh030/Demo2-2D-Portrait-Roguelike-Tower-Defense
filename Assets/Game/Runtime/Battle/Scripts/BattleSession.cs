using Game.Levels;
using Game.Run;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle
{
    public class BattleSession : MonoBehaviour
    {
        [SerializeField] private Transform _spawnAnchor;
        [SerializeField] private float _startingDefenseHp = 100f;
        [SerializeField] private int _randomSeed = 12345;

        [Header("灰盒测试")]
        [SerializeField] private bool _autoChooseFirstCard = true;

        private BattleSimulation _simulation;
        void Start()
        {
            if(_spawnAnchor==null) throw new InvalidOperationException("BattleSession 没有设置 SpawnAnchor。");
            
            LevelRepository repository = LevelRepository.LoadFormalFromResources();
            if(!repository.TryGetContent("LEVEL_001",out LevelContent content)) throw new InvalidOperationException("找不到关卡：LEVEL_001");

            MachineBeastDatabase beastDb = Load<MachineBeastDatabase>("Config/MachineBeastDatabase");
            MachineSquadDatabase squadDb = Load<MachineSquadDatabase>("Config/MachineSquadDatabase");
            CardDatabase cardDb = Load<CardDatabase>("Config/CardDatabase");

            BattleLayoutConfigAsset layout = Load<BattleLayoutConfigAsset>("Config/BattleLayoutConfig");
            CannonConfigAsset cannon = Load<CannonConfigAsset>("Config/CannonConfig");
            GameRulesConfigAsset rules = Load<GameRulesConfigAsset>("Config/GameRulesConfig");


            var builder = new BattleSetupBuilder(squadDb, beastDb, cardDb);

            var setup = new BattleSetup(
                builder.BuildSchedule(content),
                new Float2(_spawnAnchor.position.x,_spawnAnchor.position.y),
                layout.Config.DefenseLinePosition.Y,
                cannon.Config,
                layout.Config.CannonPosition,
                rules.Config,
                builder.BuildCardPool(content),
                xpPerLevel:100);

            var state = new RunState
            {
                LevelId = content.Id,
                DefenseMaxHp = _startingDefenseHp,
                DefenseHp = _startingDefenseHp,
                RunLevel = 1,
                Xp = 0,
                PendingLevelUps = 0
            };
            _simulation = new BattleSimulation(
                setup,
                state,
                new System.Random(_randomSeed));
            if(_simulation==null) throw new InvalidOperationException("BattleSimulation未成功启动。");
            Debug.Log("BattleSession 启动，关隘 LEVEL_001 已加载。");
        }

        // Update is called once per frame
        void Update()
        {
            IReadOnlyList<BattleFact> facts = _simulation.Advance(Time.deltaTime);
            LogFacts(facts);//打印测试

            // 还没有选卡界面，先用自动选第一张让灰盒战斗能继续跑。
            if (_autoChooseFirstCard && _simulation.State.CardOffers.Count > 0)
            {
                LogFacts(_simulation.ChooseCard(0));
            }
        }

        private static void LogFacts(IReadOnlyList<BattleFact> facts)
        {
            foreach (BattleFact fact in facts)
            {
                Debug.Log($"[Battle] {fact.GetType().Name}");
            }
        }


        //从Asset文件获得信息。（并对信息是否有效进行判断）
        private static T Load<T>(string resourcePath) where T : UnityEngine.Object
        {
            T asset = Resources.Load<T>(resourcePath);


            if(asset==null) throw new InvalidOperationException($"缺少 Resources/{resourcePath}");

            return asset;
        }
    }
}
