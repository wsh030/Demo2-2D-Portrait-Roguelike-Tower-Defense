
using Game.Run;
using Game.Save;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Xml.Schema;
using Unity.Android.Gradle;

namespace Game.Battle
{
    public sealed class BattleSimulation//战斗模拟
    {
        

        //机械兽
        private readonly IReadOnlyList<ScheduledSquadCall> _schedule;//小队安排表
        private readonly Float2 _spawnAnchor;//生成锚点
        private readonly List<EnemyRuntime> _enemies = new List<EnemyRuntime>();//维护一个此时的敌人名单。生成加，死亡减
        //机械兽初始
        private float _elapsedTime;//默认为0
        private int _nextCallIndex;//下一个小队安排
        private int _nextInstanceId = 1;


        //防线
        private readonly float _defenseLineY;

        //大炮
        private readonly CannonRuntime _cannon;
        private readonly float _attackRangeSquared;//攻击范围
        private readonly int _xpPreLevel;//-占位-

        //游戏规则
        private readonly GameRulesConfig _rules;
        private readonly Random _random;
        
        //游戏状态
        private readonly RunState _state;
        private readonly CardPool _cardPool;

        public IReadOnlyList<EnemyRuntime> Enemies => _enemies;
        public RunState State => _state;

        public BattleSimulation(
            BattleSetup setup,
            RunState runState,
            Random random=null)
        {
            if (setup == null)
                throw new ArgumentNullException(nameof(setup));
            if (runState == null)
                throw new ArgumentNullException(nameof(runState));

            _schedule = setup.Schedule;
            _spawnAnchor = setup.SpawnAnchor;

            _defenseLineY = setup.DefenseLineY;

            _cannon = new CannonRuntime(setup.CannonConfig, setup.CannonPosition);
            _attackRangeSquared = setup.CannonConfig.AttackRange * setup.CannonConfig.AttackRange;

            _rules = setup.RulesConfig;
            _state = runState;
            _cardPool = setup.CardPool;

            _random = random ?? new Random();
            _xpPreLevel = setup.XpPerLevel;
        }

        //传参：每帧帧时间（Time.datlaTime）
        //时间推进
        //返回战斗事实（子类敌人生成的事实）集合——小队生成事实
        public IReadOnlyList<BattleFact> Advance(float deltaTime)
        {
            

            var facts = new List<BattleFact>();//生成的事实

            if (_state.Outcome.HasValue) return facts;//游戏结束
            if (_state.CardOffers.Count > 0) return facts;//卡牌选择，暂停时间。


            _elapsedTime += deltaTime;
            //敌人生成
            SpawnDueSquads(facts);

            //敌人移动
            MoveEnemies(deltaTime);

            //敌人攻击
            UpdateEnemyAttacks(deltaTime, facts);

            //大炮索敌开火
            OpenCannonFire(deltaTime,facts);

            //子弹检测

            //战况
            CheckIsOrNoOutcome(facts);

            //特殊情况判断-连升触发连续抽卡
            //数值设计上要一般避免连升这种情况，触发三选一事件应该是接近log递增的，x轴为游戏时间（不包括暂停），y轴为[此刻触发三选一所需的时间]。即升级所需经验每级递增。
            //特殊情况，比如击杀奖励怪，超级杀伤AOE伤害，可能触发。
            if (!_state.Outcome.HasValue) TryOpenNextCardOffer(facts);

            return facts;//目前可能有事实：小队生成、大炮开火&（目标受伤|目标死亡）
        }
        private void SpawnDueSquads(List<BattleFact> facts)//生成此刻小队
        {
            while (_nextCallIndex < _schedule.Count &&
                   _schedule[_nextCallIndex].DueTime <= _elapsedTime)//同一时间多个小队生成，则进入循环。
            {
                ScheduledSquadCall call = _schedule[_nextCallIndex];
                _nextCallIndex++;

                foreach (ResolvedSquadMember member in call.Squad.Members)
                {
                    Float2 position = new Float2(
                        _spawnAnchor.X + member.FormationOffset.X,
                        _spawnAnchor.Y + member.FormationOffset.Y);

                    
                    var enemy = new EnemyRuntime(
                        _nextInstanceId++,//写入再后自增
                        member.Definition,
                        position);

                    _enemies.Add(enemy);

                    facts.Add(new EnemySpawned
                    {
                        InstanceId = enemy.InstanceId,
                        DefinitionId = enemy.Definition.Id,
                        Position = enemy.Position
                    });
                }
            }
        }

        private void MoveEnemies(float deltaTime)
        {
            foreach(EnemyRuntime enemy in _enemies)
            {
                enemy.UpdateMovement(_defenseLineY, deltaTime);
            }
        }


        private void OpenCannonFire(float deltaTime, List<BattleFact> fasts)
        {
            _cannon.TickCooldown(deltaTime);
            if (!_cannon.IsReady) return;

            EnemyRuntime target = FindNearestTargetInRange();

            
            if (target == null) return;//范围内未找到敌怪

            //加入此刻（帧）战斗事实，开火
            fasts.Add(new CannonFired
            {
                TargetInstanceId = target.InstanceId,
                TargetPosition = target.Position
            });
            _cannon.StartCooldown();

            ApplyCannonDamage(target, fasts);
         }

        /*
         * 如果怪>100000,如何优化？
         * 假设：怪多，移速不一致，血少的情况
         * 1，不遍历所有怪，把地图划分为格子，只遍历射程覆盖的格子。（基础，但大炮范围近怪出生点位，收效低。
         * 2，目标缓存，更优重选（得按移速监控敌怪了，比目标移速低的滚一边去，高的是潜在切换目标
         * 3，平方距离
         * 4，维护一个按距离排序的怪队列， O(1)取队首
         * 
         * 5，ECS / Burst / DOTS
         * 
         */
        private EnemyRuntime FindNearestTargetInRange()
        {
            EnemyRuntime best = null;

            float minDistanceY = float.PositiveInfinity;//_spawnAnchor.Y - _defenseLineY;
            //选一个离防线最近的怪
            foreach (EnemyRuntime enemy in _enemies)
            {
                //不在射程，排除
                float dx = enemy.Position.X - _cannon.Position.X;
                float dy = enemy.Position.Y - _cannon.Position.Y;
                float distanceSquared = dx * dx + dy * dy;
                if (distanceSquared > _attackRangeSquared) continue;


                float dY = enemy.Position.Y - _defenseLineY;//这只怪到防线距离
                if ( dY<= minDistanceY)
                {
                    

                    minDistanceY = dY ;
                    best = enemy;
                    
                }
            }
            return best;
        }

        //应用时机：开火同一时刻 ——迭代阶段——子弹目标敌人碰撞检测，子弹与某个_enemies[i]碰撞检测。触发。
        private void ApplyCannonDamage(EnemyRuntime target,List<BattleFact> facts)
        {

            //伤害计算
            float amount = _cannon.Config.BaseAttack;
            bool isCritical = _random.NextDouble() < _cannon.Config.BaseCritRate;
            if (isCritical) amount *= _cannon.Config.BaseCritDamage;
            ElementType element = ElementType.Physical;//实际是子弹的伤害类型
            DamageMatchup matchup = DamageMatchup.Neutral;
            if (target.Definition.WeaknessElement == element)
            {
                matchup = DamageMatchup.Weakness;
                amount *= _rules.WeaknessMultiplier;
            }
            else if (target.Definition.ResistanceElement == element)
            {
                matchup = DamageMatchup.Resistance;
                amount *= _rules.ResistanceMultiplier;
            }
            target.TakeDamage(amount);

            //增加敌怪受击事实
            facts.Add(new EnemyDamaged
            {
                TargetInstanceId = target.InstanceId,
                Position = target.Position,
                Amount = amount,
                HpAfter = target.Hp,
                IsCritical = isCritical,
                Element = element,
                Matchup = matchup
            });

            if (!target.IsDead) return;

            //死亡：加事实、从场上敌怪集合移除、加经验
            facts.Add(new EnemyDied
            {
                InstanceId = target.InstanceId,
                Position = target.Position
            });

            _enemies.Remove(target);

            GainExperiencee(target.Definition.XpReward);
        }

        private void UpdateEnemyAttacks(float deltaTime, List<BattleFact> facts)
        {
            foreach(var enemy in _enemies)
            {
                if (!enemy.UpdateDefenseAttack(deltaTime)) continue;

                _state.DefenseHp = Math.Max(0f, _state.DefenseHp - enemy.Definition.DefenseDamage);
                facts.Add(new DefenseDamaged
                {
                    SourceInstanceId = enemy.InstanceId,
                    Amount = enemy.Definition.DefenseDamage,
                    DefenseHpAfter = _state.DefenseHp
                });

                if (_state.DefenseHp <= 0f)
                    break;//防线摧毁，其他怪不算了。
            }
        }

        //获得经验
        private void GainExperiencee(int amount)
        {
            if (amount <= 0) return;

            _state.Xp += amount;
            while (_state.Xp >= _xpPreLevel)
            {
                _state.Xp -= _xpPreLevel;
                _state.RunLevel++;
                _state.PendingLevelUps++;//待处理升级次数，抽卡
            }
        }

        private void CheckIsOrNoOutcome(List<BattleFact> facts)
        {
            if (_state.DefenseHp <= 0f)//防线血量归零,失败
            {
                _state.Outcome = RunOutcome.Defeat;
                facts.Add(new BattleEnded
                {
                    Outcome = RunOutcome.Defeat

                });
                return;

            }

            if (_enemies.Count <= 0 && _nextCallIndex >= _schedule.Count&&_state.DefenseHp>0f)
            {
                _state.Outcome = RunOutcome.Victory;//怪出完且打完，防线还在，胜利
                facts.Add(new BattleEnded
                {
                    Outcome = RunOutcome.Victory
                });
                return;
            }

            return;
        }

        //卡池选择
        private void TryOpenNextCardOffer(List<BattleFact> facts)
        {
            if (_state.Outcome.HasValue) return;
            if (_state.PendingLevelUps <= 0) return;//核心-待处理升级
            if (_state.CardOffers.Count > 0) return;//已经开选了（Advance开头就处理了这种情况，此处为冗余）

            string[] cardIds = DrawCardOfferIds();

            ReplaceCardOffers(cardIds);
            _state.RerollUsed = false;//重选是否使用

            facts.Add(new CardOffersPresented
            {
                CardIds = cardIds
            });
        }

        //抽取卡牌，返回ID集合
        private string[] DrawCardOfferIds()
        {
            List<CardDefinition> drawn = _cardPool.Draw(_rules.CardsPerChoice, _random);

            var cardIds = new string[drawn.Count];
            for (int i = 0; i < drawn.Count; i++)
            {
                cardIds[i] = drawn[i].Id;
            }
            return cardIds;
        }

        //刷新并放置卡牌进卡牌候选区，即_state.CardOffers
        private void ReplaceCardOffers(string[] cardIds)
        {
            _state.CardOffers.Clear();//如果之前的有，清空
            _state.CardOffers.AddRange(cardIds);//等价于 foreach (var x in cardIds) list.Add(x)
        }




        /*
         * 意图方法
         */
        public IReadOnlyList<BattleFact> ChooseCard(int offerIndex)
        {
            var facts = new List<BattleFact>();

            if (offerIndex < 0 || offerIndex >= _state.CardOffers.Count) return facts;

            string cardId = _state.CardOffers[offerIndex];

            _state.AcquiredCards.Add(cardId);//加入已选卡牌列表

            facts.Add(new CardChosen
            {
                CardId = cardId
            });

            //结束此次升级选择
            CompleteCurrentLevelUp(facts);

            return facts;
        }

        //重掷
        public IReadOnlyList<BattleFact> RerollCards()
        {
            var facts = new List<BattleFact>();

            if (_state.CardOffers.Count == 0) return facts;//当前无卡牌选择

            if (_state.RerollUsed) return facts;//重掷已经使用

            if (_rules.RerollsPerLevelUp <= 0) return facts;//此三选一使用次数耗尽

            string[] cardIds = DrawCardOfferIds();
            ReplaceCardOffers(cardIds);

            _state.RerollUsed = true;

            facts.Add(new CardOffersRerolled
            {
                CardIds = cardIds
            });

            return facts;
        }
        //跳过
        public IReadOnlyList<BattleFact> SkipCardChoice()
        {
            var facts = new List<BattleFact>();

            if (_state.CardOffers.Count == 0)
                return facts;

            facts.Add(new CardOfferSkipped());
            CompleteCurrentLevelUp(facts);
            return facts;
        }
        //结束升级选择。
        private void CompleteCurrentLevelUp(List<BattleFact> facts)
        {
            _state.CardOffers.Clear();
            _state.PendingLevelUps = Math.Max(0, _state.PendingLevelUps - 1);
            _state.RerollUsed = false;

            TryOpenNextCardOffer(facts);
        }
    }
}
