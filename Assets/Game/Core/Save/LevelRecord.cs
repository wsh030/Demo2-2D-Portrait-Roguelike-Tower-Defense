

using System;
using System.Collections.Generic;

namespace Game.Save
{
    [Serializable]
    public class LevelRecord
    {
        public string LevelId;
        public int ClearCount;
        public int BestStars;
        public float BestBaseHpRatio;
        public List<int> ClaimedStarRewards = new List<int>();// 已领取的星级奖励档位列表（默认初始化为空列表）
    }
}
