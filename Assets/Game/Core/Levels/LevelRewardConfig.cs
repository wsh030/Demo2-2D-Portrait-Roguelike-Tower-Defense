

using System;
using System.Collections.Generic;

namespace Game.Levels
{
    [Serializable]
    public class LevelRewardConfig
    {
        public int SchemaVersion;
        public string LevelId;
        public int FirstClearCurrency;
        public int RepeatClearCurrency;
        public List<StarReward> StarRewards = new List<StarReward>();//只能有三个元素，1、2、3星
    }
}
