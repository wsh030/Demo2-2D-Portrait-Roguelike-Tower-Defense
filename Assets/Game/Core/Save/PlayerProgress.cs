
using System;
using System.Collections.Generic;

namespace Game.Save
{
    [Serializable]
    public class PlayerProgress
    {
        public int SchemaVersion;
        public List<ResourceAmount> Resources = new List<ResourceAmount>();
        public List<OwnedPluginRecord> OwnedPlugins = new List<OwnedPluginRecord>();
        public List<string> EquippedPluginIds = new List<string>();//已装备插件ID列表
        public int CannonUpgradeLevel;
        public int CannonAdvanceLevel;
        public int DefenseLineUpgradeLevel;

        public List<LevelRecord> LevelRecords = new List<LevelRecord>();
        public List<CustomLevelRecord> CustomLevelRecords = new List<CustomLevelRecord>();
    }
}
