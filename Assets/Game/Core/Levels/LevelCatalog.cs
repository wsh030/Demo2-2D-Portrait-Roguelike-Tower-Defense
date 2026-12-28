
using System;
using System.Collections.Generic;

namespace Game.Levels
{
    [Serializable]
    public class LevelCatalog
    {
        public int SchemaVersion;
        public List<String> LevelIds = new List<string>();
    }
}
