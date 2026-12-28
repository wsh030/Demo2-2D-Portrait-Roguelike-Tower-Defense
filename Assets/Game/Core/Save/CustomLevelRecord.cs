

using System;

namespace Game.Save
{
    [Serializable]
    public class CustomLevelRecord           // 自定义关卡记录类
    {
        public string CustomLevelId;         // 自定义关卡ID
        public int BestWaveReached;          // 最高到达波次（战斗结束时已经开始的最高波次）
        public bool Cleared;                 // 是否已通关
    }
}
