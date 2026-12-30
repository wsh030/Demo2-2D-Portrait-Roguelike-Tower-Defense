
using System.Collections.Generic;
using UnityEngine;
using System;
using Game.Levels;


namespace Game.Battle
{
    public sealed class BattleSetupBuilder
    {
        private readonly MachineSquadDatabase _squadDatabase;
        private readonly MachineBeastDatabase _beastDatabase;
        private readonly CardDatabase _cardDatabase;

        public BattleSetupBuilder(
            MachineSquadDatabase squadDatabase,
            MachineBeastDatabase beastDatabase,
            CardDatabase cardDatabase)
        {
            _squadDatabase = squadDatabase;
            _beastDatabase = beastDatabase;
            _cardDatabase = cardDatabase;
        }

        public List<ScheduledSquadCall> BuildSchedule(LevelContent level)
        {
            var lookup = new Dictionary<string, ResolvedSquad>(StringComparer.Ordinal);
            var calls = new List<ScheduledSquadCall>();
            int sourceOrder = 0;
            
            foreach (Wave wave in level.Waves)//每一波怪
            {
                for (int g = 0; g < wave.Groups.Count; g++)//每一队怪
                {
                    WaveGroup group = wave.Groups[g];//第[i]队怪

                    //缓存已待命的小队数据
                    if(!lookup.TryGetValue(group.SquadId,out ResolvedSquad squad))
                    {
                        squad = ResolvedMachineBeastSquad(group.SquadId);
                        lookup.Add(group.SquadId, squad);
                    }

                    calls.Add(new ScheduledSquadCall
                    {
                        DueTime = wave.StartTime + group.StartDelay,
                        Squad = squad,//从缓存里取用
                        SourceOrder = sourceOrder++//小队在JSON中从上往下原始排位，时间排序。
                    });
                }
            }
            calls.Sort((x, y) =>
            {
                int byTime = x.DueTime.CompareTo(y.DueTime);
                if (byTime != 0) return byTime;//xy调度的时机一样
                return x.SourceOrder.CompareTo(y.SourceOrder);
            });//调度表按时间排，相同时机按--排。
            return calls;
        }

        //这个关卡开始对卡池做了一个构建，要啥牌，关卡JSON根据ID找,找到了再看数据库里是否存在，存在了就合法，加入。
        public CardPool BuildCardPool(LevelContent level)
        {
            var cards = new List<CardDefinition>(level.CardPool.Count);

            foreach(string cardId in level.CardPool)
            {
                if (!_cardDatabase.TryGetCard(cardId, out CardDefinition card))
                    throw new InvalidOperationException($"找不到卡牌：{cardId}");
                cards.Add(card);
            }
            return new CardPool(cards);
        }


        //传入从关卡JSON文件获得的此波的此时机要调度的小队“编号”
        //返回这个小队的数据（小队各成员是谁，以及位于小队哪个位置）
        //最终把小队数据传给表现层的预制体。
        private ResolvedSquad ResolvedMachineBeastSquad(string squadId)
        {
            if (!_squadDatabase.TryGetConfig(squadId, out MachineSquadConfig config))
                throw new InvalidOperationException($"找不到小队：{squadId}");

            string[] enemyIds = config.MemberEnemyIds;
            Vector2[] points = config.FormationPoints;

            //可给校验器校验
            if (enemyIds == null || points == null || enemyIds.Length != points.Length)
                throw new InvalidOperationException($"小队配置不一致：{squadId}");



            //组合 由enemyIds得到的difinition 与 points
            var members = new ResolvedSquadMember[enemyIds.Length];
            for(int i = 0; i < members.Length; i++)
            {
                if (!_beastDatabase.TryGetMachineBeast(enemyIds[i], out MachineBeastDefinition definition))
                    throw new InvalidOperationException($"找不到机械兽：{enemyIds[i]}");

                members[i] = new ResolvedSquadMember
                {
                    Definition = definition,
                    FormationOffset = new Float2(points[i].x, points[i].y)
                };
            }

            return new ResolvedSquad
            {
                SquadId = squadId,
                Members = members
            };



        }

        
    }
}
