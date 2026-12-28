

using System;
using System.Collections.Generic;

namespace Game.Levels
{
    [Serializable]
    public class LevelContent
    {
        public int SchemaVersion;//数据结构的版本号
        public string Id;
        public string DisplayName;
        public List<Wave> Waves = new List<Wave>();//比如一关20波，数组长就为20;
        public List<string> CardPool = new List<string>();
    }
}
