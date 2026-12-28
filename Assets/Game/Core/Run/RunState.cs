using System.Collections.Generic;
using Game.Save;

namespace Game.Run
{
    public sealed class RunState//公开密封类：本局运行状态（不能被继承）
    {
        public string LevelId;               // 关卡ID
        public float ElapsedTime;            // 已用时间（本局经过的时间）
        public float DefenseHp;              // 防线当前血量
        public float DefenseMaxHp;           // 防线最大血量
        public int Xp;                       // 当前经验值
        public int RunLevel;                 // 本局等级
        public int PendingLevelUps;          // 待处理的升级次数（还没结算的升级）
        public List<string> AcquiredCards = new List<string>();// 已获得的卡牌列表（默认初始化为空）
        public List<ResourceAmount> CollectedResources = new List<ResourceAmount>(); // 已收集的资源列表（默认初始化为空）
        public int NextWaveIndex;            // 下一波次的索引
        public List<string> CardOffers = new List<string>(); // 当前提供的卡牌选项（三选一候选，默认初始化为空）
        public bool RerollUsed;              // 重掷是否已使用（本次升级是否用过重掷）
        public RunOutcome? Outcome;          // 本局结果（可空枚举：未结束时为 null）
    }
}