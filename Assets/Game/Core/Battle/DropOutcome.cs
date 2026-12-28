

using System;

namespace Game.Battle
{
    [Serializable]
    public sealed class DropOutcome//掉落物
    {
        public string ResourceId;//null = 无掉落
        public float Chance;//概率0-1
        public int MinCount;
        public int MaxCount;//一般都设为1
    }
}
