using Game.Levels;
using Game.Run;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Game.Battle
{
    public class BattleSession : MonoBehaviour
    {
        [SerializeField] private Transform _cannonAnchor;
        //[SerializeField] private Transform _secondaryCannonAnchor;//发射非物理元素技能处
        [SerializeField] private Transform _defenseLineAnchor;
        [SerializeField] private Transform _enemySpawnAnchor;
        [SerializeField] private float _startingDefenseHp = 100f;
        [SerializeField] private int _randomSeed = 12345;
        [SerializeField] private BattleView _battleView;
        [SerializeField] private CardChoiceView _cardChoiceView;

        

        private BattleSimulation _simulation;
        void Start()
        {
            if (_cannonAnchor == null || _defenseLineAnchor == null || _enemySpawnAnchor == null||_battleView==null)
            {
                throw new InvalidOperationException(
                    "BattleSession 场景引用都必须设置。");
            }

            LevelRepository repository = LevelRepository.LoadFormalFromResources();
            if(!repository.TryGetContent("LEVEL_001",out LevelContent content)) throw new InvalidOperationException("找不到关卡：LEVEL_001");

            MachineBeastDatabase beastDb = Load<MachineBeastDatabase>("Config/MachineBeastDatabase");
            MachineSquadDatabase squadDb = Load<MachineSquadDatabase>("Config/MachineSquadDatabase");
            CardDatabase cardDb = Load<CardDatabase>("Config/CardDatabase");
            SkillDatabase skillDb = Load<SkillDatabase>("Config/SkillDatabase");
            EmitterDatabase emitterDb = Load<EmitterDatabase>("Config/EmitterDatabase");
            
            //BattleLayoutConfigAsset layout = Load<BattleLayoutConfigAsset>("Config/BattleLayoutConfig");
            //CannonConfigAsset cannon = Load<CannonConfigAsset>("Config/CannonConfig");
            GameRulesConfigAsset rules = Load<GameRulesConfigAsset>("Config/GameRulesConfig");


            var builder = new BattleSetupBuilder(squadDb, beastDb, cardDb);

            //把各种发射器加入emitters
            if (!emitterDb.TryGetEmitter("EMITTER_CANNON", out EmitterDefinition cannonEmitter))
                throw new InvalidOperationException("找不到大炮发射器：EMITTER_CANNON");
            
            var defenseLine = new DefenseLineSetup
            {
                Position = ToFloat2(_defenseLineAnchor.position),
                MaxHp = _startingDefenseHp
            };
            var emitters = new[]
            {
                new EmitterSetup
                {
                    Id = cannonEmitter.Id,
                    Position = ToFloat2(_cannonAnchor.position),
                    Range = cannonEmitter.Range
                }
            };

            var setup = new BattleSetup(
                builder.BuildSchedule(content),
                ToFloat2(_enemySpawnAnchor.position),
                defenseLine,
                emitters,
                skillDb.Skills,
                rules.Config,
                builder.BuildCardPool(content),
                xpPerLevel:100);
            var progression = new ProgressionRuntime
            {
                RunLevel = 1
            };
            var cards = new CardRuntime();
            var resources = new ResourceBagRuntime();

            _simulation = new BattleSimulation(
                setup,
                progression,
                cards,
                resources,
                new System.Random(_randomSeed));
            if(_simulation==null) throw new InvalidOperationException("BattleSimulation未成功启动。");
            Debug.Log("BattleSession 启动，关隘 LEVEL_001 已加载。");



            _battleView.Initialize();
            _cardChoiceView.Initialize(cardDb);
        }


        private void OnEnable()
        {
            _cardChoiceView.ChoiceRequested += HandleChoiceRequested;
            _cardChoiceView.RerollRequested += HandleChoiceRerolled;
            _cardChoiceView.SkipRequested += HandleChoiceSkipped;

        }
        private void OnDisable()
        {
            _cardChoiceView.ChoiceRequested -= HandleChoiceRequested;
            _cardChoiceView.RerollRequested -= HandleChoiceRerolled;
            _cardChoiceView.SkipRequested -= HandleChoiceSkipped;
        }


        // Update is called once per frame
        void Update()
        {
            //按帧时间进行模拟
            IReadOnlyList<BattleFact> facts = _simulation.Advance(Time.deltaTime);

            //应用模拟表现
            //一次性事实
            ApplyFacts(facts);//此帧事实


            //持续性事件
            //同步怪位置快照
            _battleView.SyncFromSnapshot(_simulation.Enemies);
              



        }

        private void ApplyFacts(IReadOnlyList<BattleFact> facts)
        {
            if (facts.Count > 0)
            {

                LogFacts(facts);

                _battleView.ApplyFacts(facts);

                _cardChoiceView.ApplyFacts(facts);
            }

            SyncPauseState();
        }


        //玩家选择第（0，1，2）张卡。
        private void HandleChoiceRequested(int offerIndex)
        {
            ApplyFacts(_simulation.ChooseCard(offerIndex));
        }
        //玩家选择重掷
        private void HandleChoiceRerolled()
        {
            ApplyFacts(_simulation.RerollCards());
        }
        
        //玩家选择跳过卡牌
        private void HandleChoiceSkipped()
        {
            ApplyFacts(_simulation.SkipCardChoice());
        }
        private static void LogFacts(IReadOnlyList<BattleFact> facts)
        {
            foreach (BattleFact fact in facts)
            {
                string text = fact switch
                {
                    EnemySpawned e =>
                        $"敌人生成：EnemySpawned {e.DefinitionId} #{e.InstanceId}，位置({e.Position.X:F2}, {e.Position.Y:F2})",

                    SkillCast e =>
                        $"技能释放：SkillCast {e.SkillId}，发射器 {e.EmitterId}，目标 #{e.TargetInstanceId}",

                    EnemyDamaged e =>
                        $"敌人受伤：EnemyDamaged #{e.TargetInstanceId} 受到 {e.Amount:F1} 点伤害（{(e.IsCritical ? "暴击" : "没暴击")}，{e.Matchup}），剩余 {e.HpAfter:F1}",

                    EnemyDied e =>
                        $"敌人死亡：EnemyDied #{e.InstanceId}",

                    DefenseDamaged e =>
                        $"防线受伤：DefenseDamaged 来源 #{e.SourceInstanceId}，伤害 {e.Amount:F1}，剩余 {e.DefenseHpAfter:F1}",

                    CardOffersPresented e =>
                        $"出现候选卡：CardOffersPresented {string.Join("、", e.CardIds)}",

                    CardOffersRerolled e =>
                        $"重抽候选卡：CardOffersRerolled {string.Join("、", e.CardIds)}",

                    CardChosen e =>
                        $"选择卡牌：CardChosen {e.CardId}",

                    CardOfferSkipped =>
                        "跳过本次选卡CardOfferSkipped ",

                    BattleEnded e =>
                        $"战斗结束：BattleEnded {e.Outcome}",

                    _ => $"其他战斗事件：{fact.GetType().Name}"
                };

                Debug.Log($"[Battle] {text}");
            }
        }


        //从Asset文件获得信息。（并对信息是否有效进行判断）
        private static T Load<T>(string resourcePath) where T : UnityEngine.Object
        {
            T asset = Resources.Load<T>(resourcePath);


            if(asset==null) throw new InvalidOperationException($"缺少 Resources/{resourcePath}");

            return asset;
        }

        private Float2 ToFloat2(Vector2 position)
        {
            return new Float2(position.x, position.y);
        }


        private void SyncPauseState()
        {
            bool waitForCard = _simulation.Cards.CardOffers.Count > 0;

            if (waitForCard)
            {
                Time.timeScale = 0f;
            }
            else
            {
                Time.timeScale = 1f;
            }
        }
    }
}
