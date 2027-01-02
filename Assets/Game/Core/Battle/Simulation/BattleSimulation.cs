
using Game.Run;
using System;
using System.Collections.Generic;



namespace Game.Battle
{
    public sealed class BattleSimulation//战斗模拟
    {
        //运行时状态
        private readonly BattleClockRuntime _clock;//时间推进，过去多久
        private readonly SquadSpawnerRuntime _spawner;//小队调度表，下一个是谁
        private readonly EnemyRegistryRuntime _enemyRegistry;//场上怪注册表，此时场上有何怪，下一只是什么
        private readonly DefenseLineRuntime _defense;//防线，血
        private readonly ProgressionRuntime _progression;//等级进度
        private readonly CardRuntime _cards;//获得的卡与待选卡
        private readonly ResourceBagRuntime _resources;//掉落物口袋里有什么
        private readonly Dictionary<string, EmitterRuntime> _emitters;//发射器
        private readonly List<SkillRuntime> _skills = new List<SkillRuntime>(); //技能

        public BattleClockRuntime Clock => _clock;
        public DefenseLineRuntime Defense => _defense;
        public ProgressionRuntime Progression => _progression;
        public CardRuntime Cards => _cards;
        public ResourceBagRuntime Resources => _resources;


        public IReadOnlyList<EnemyRuntime> Enemies => _enemyRegistry.Enemies;


        public RunOutcome? Outcome { get; private set; }

        //游戏规则
        private readonly GameRulesConfig _rules;
        private readonly Random _random;
        private readonly CardPool _cardPool;
        private readonly int _xpPreLevel;
        public BattleSimulation(
            BattleSetup setup,
            ProgressionRuntime progression,
            CardRuntime cards,
            ResourceBagRuntime resources,
            Random random=null)
        {
            if (setup == null)
                throw new ArgumentNullException(nameof(setup));
            if (progression == null)
                throw new ArgumentNullException(nameof(progression));
            if (cards == null)
                throw new ArgumentNullException(nameof(cards));
            if (resources == null)
                throw new ArgumentNullException(nameof(resources));

            _clock = new BattleClockRuntime();
            _spawner = new SquadSpawnerRuntime(setup.Schedule, setup.SpawnAnchor);
            _enemyRegistry = new EnemyRegistryRuntime();
            _defense = new DefenseLineRuntime(setup.DefenseLine);
            _progression = progression;
            _cards = cards;
            _resources = resources;
            _emitters = new Dictionary<string, EmitterRuntime>();
            foreach(EmitterSetup emitter in setup.Emitters)
            {
                _emitters.Add(emitter.Id, new EmitterRuntime(emitter));
            }
            foreach(SkillDefinition definition in setup.Skills)
            {
                if (!definition.IsInitial) continue;
                _skills.Add(new SkillRuntime(definition, _emitters[definition.EmitterId]));
            }


            //规则
            _rules = setup.RulesConfig; 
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

            if (Outcome.HasValue) return facts;//游戏结束

            if (_cards.CardOffers.Count > 0) return facts;//卡牌选择，暂停时间。

            //时间推进
            _clock.Advance(deltaTime);
            //敌人生成
            SpawnDueSquads(facts);

            //敌人移动
            MoveEnemies(deltaTime);

            //敌人攻击
            UpdateEnemyAttacks(deltaTime, facts);

            //己方释放技能
            UpdateSkills(deltaTime,facts);

            //子弹检测

            //战况
            CheckIsOrNoOutcome(facts);

            //特殊情况判断-连升触发连续抽卡
            //数值设计上要一般避免连升这种情况，触发三选一事件应该是接近log递增的，x轴为游戏时间（不包括暂停），y轴为[此刻触发三选一所需的时间]。即升级所需经验每级递增。
            //特殊情况，比如击杀奖励怪，超级杀伤AOE伤害，可能触发。
            if (!Outcome.HasValue) TryOpenNextCardOffer(facts);

            return facts;//目前可能有事实：小队生成、大炮开火&（目标受伤|目标死亡）
        }
        private void SpawnDueSquads(List<BattleFact> facts)//生成此刻小队
        {
            while (_spawner.TryTakeDue(_clock.ElapsedTime,out ScheduledSquadCall call))//同一时间多个小队生成，则进入循环。
            {

                foreach (ResolvedSquadMember member in call.Squad.Members)
                {
                    Float2 position = new Float2(
                        _spawner.SpawnAnchor.X + member.FormationOffset.X,
                        _spawner.SpawnAnchor.Y + member.FormationOffset.Y);

                    EnemyRuntime enemy =  _enemyRegistry.AddEnemy(member.Definition, position);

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
            foreach(EnemyRuntime enemy in Enemies)
            {
                enemy.UpdateMovement(_defense.Position.Y, deltaTime);
            }
        }

        //处理技能
        private void UpdateSkills(float deltaTime, List<BattleFact> fasts)
        {
            foreach(SkillRuntime skill in _skills)
            {
                UpdateSkill(deltaTime, skill, fasts);
            }

           
         }
        private void UpdateSkill(float deltaTime,SkillRuntime skill, List<BattleFact> fasts)
        {
            skill.TickCooldown(deltaTime);
            if (!skill.IsReady) return;

            EnemyRuntime target = FindTargetInRange(skill.Emitter.Position, skill.Emitter.Range);


            if (target == null) return;//范围内未找到敌怪

            //加入此刻（帧）战斗事实，开火
            fasts.Add(new SkillCast
            {
                SkillId = skill.Definition.Id,
                EmitterId = skill.Emitter.Id,
                TargetInstanceId = target.InstanceId,
                TargetPosition = target.Position
            });
            skill.StartCooldown();


            bool isCritical = _random.NextDouble() < skill.CritRate;
            float amount = isCritical ? skill.Damage * skill.CritDamage : skill.Damage;
            ApplyDamage(target, amount, isCritical, skill.Definition.Element, fasts);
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
        private EnemyRuntime FindTargetInRange(Float2 origin , float range)
        {
            EnemyRuntime best = null;

            float rangeSquared = range * range;
            float minDistanceY = float.PositiveInfinity;//_spawnAnchor.Y - _defenseLineY;
            //选一个离防线最近的怪
            foreach (EnemyRuntime enemy in Enemies)
            {
                //不在射程，排除
                float dx = enemy.Position.X - origin.X;
                float dy = enemy.Position.Y - origin.Y;
                float distanceSquared = dx * dx + dy * dy;
                if (distanceSquared > rangeSquared) continue;


                float dY = enemy.Position.Y - Defense.Position.Y;//这只怪到防线距离
                if ( dY<= minDistanceY)
                {
                    

                    minDistanceY = dY ;
                    best = enemy;
                    
                }
            }
            return best;
        }

        //应用时机：开火同一时刻 ——迭代阶段——子弹目标敌人碰撞检测，子弹与某个_enemies[i]碰撞检测。触发。
        private void ApplyDamage(
            EnemyRuntime target,
            float amount,
            bool isCritical,
            ElementType element,
            List<BattleFact> facts)
        {

           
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

            _enemyRegistry.Remove(target);

            int levelsGained = _progression.GainExperience(target.Definition.XpReward, _xpPreLevel);

            _cards.AddPendingLevelUps(levelsGained);
        }

        private void UpdateEnemyAttacks(float deltaTime, List<BattleFact> facts)
        {
            foreach(var enemy in Enemies)
            {
                if (!enemy.UpdateDefenseAttack(deltaTime)) continue;

                _defense.ApplyDamage(enemy.Definition.DefenseDamage);
                facts.Add(new DefenseDamaged
                {
                    SourceInstanceId = enemy.InstanceId,
                    Amount = enemy.Definition.DefenseDamage,
                    DefenseHpAfter = _defense.Hp
                });

                if (_defense.IsDestroyed)
                    break;//防线摧毁，其他怪不算了。
            }
        }

        

        private void CheckIsOrNoOutcome(List<BattleFact> facts)
        {
            if (_defense.IsDestroyed)//防线血量归零,失败
            {
                Outcome = RunOutcome.Defeat;
                facts.Add(new BattleEnded
                {
                    Outcome = RunOutcome.Defeat

                });
                return;

            }

            if (Enemies.Count <= 0 && _spawner.IsFinished )
            {
                Outcome = RunOutcome.Victory;//怪出完且打完，防线还在，胜利
                facts.Add(new BattleEnded
                {
                    Outcome = RunOutcome.Victory
                });
                return;
            }

            return;
        }

        //________卡池选择_________
        private void TryOpenNextCardOffer(List<BattleFact> facts)
        {
            if (Outcome.HasValue) return;
            if (_cards.PendingLevelUps <= 0) return;//核心-待处理升级
            if (_cards.CardOffers.Count > 0) return;//已经开选了（Advance开头就处理了这种情况，此处为冗余）

            string[] cardIds = DrawCardOfferIds();

            _cards.SetOffers(cardIds);
            _cards.ResetReroll();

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

        




        /*
         * 意图方法
         */
        public IReadOnlyList<BattleFact> ChooseCard(int offerIndex)
        {
            var facts = new List<BattleFact>();

            if (offerIndex < 0 || offerIndex >= _cards.CardOffers.Count) return facts;

            string cardId = _cards.CardOffers[offerIndex];

            //应用卡牌效果
            ApplyCardEffect(cardId);

            _cards.RecordAcquired(cardId);//加入已选卡牌列表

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

            if (_cards.CardOffers.Count == 0) return facts;//当前无卡牌选择

            if (_cards.RerollUsed) return facts;//重掷已经使用

            if (_rules.RerollsPerLevelUp <= 0) return facts;//此三选一使用次数耗尽

            string[] cardIds = DrawCardOfferIds();
            
            _cards.SetOffers(cardIds);

            _cards.MarkRerollUsed();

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

            if (_cards.CardOffers.Count == 0)
                return facts;

            facts.Add(new CardOfferSkipped());
            CompleteCurrentLevelUp(facts);
            return facts;
        }


        //结束升级选择。
        private void CompleteCurrentLevelUp(List<BattleFact> facts)
        {
            _cards.ClearOffers();
            _cards.ConsumePendingLevelUp();
            _cards.ResetReroll();

            TryOpenNextCardOffer(facts);
        }

        private void ApplyCardEffect(string cardId)//目前仅支持修改skill属性，不支持解锁技能
        {
            
            if(!_cardPool.TryGetCard(cardId,out CardDefinition card))
            {
                throw new InvalidOperationException($"局内卡池未找到{cardId}卡牌。");
            }
            
            // 旧资产里没设定该字段，为 null，视为没有数值效果
            if (card.Modifiers == null) return;

            //校验、构造再统一加入Skill
            var pending = new List<(SkillRuntime Skill, StatModifier Modifier)>(card.Modifiers.Count);

            for (int i = 0; i < card.Modifiers.Count; i++)
            {
                StatModifierDefinition definition = card.Modifiers[i];
                if (definition == null) throw new InvalidOperationException($"卡牌 {card.Id} 含有空的修饰器定义。");

                SkillRuntime skill = FindSkill(definition.TargetSkillId);
                pending.Add((skill,new StatModifier(definition.Stat, definition.Operation, definition.Value, card.Id)));
                
            }

            for (int i = 0; i < card.Modifiers.Count; i++)
            {
                pending[i].Skill.AddModifier(pending[i].Modifier);
            }
        }


        private SkillRuntime FindSkill(string skillId)
        {
            foreach (SkillRuntime skill in _skills)
            {
                if (string.Equals(skill.Definition.Id, skillId, StringComparison.Ordinal))
                    return skill;
            }

            throw new InvalidOperationException($"技能未解锁或不存在：{skillId}");
        }
    }
}
