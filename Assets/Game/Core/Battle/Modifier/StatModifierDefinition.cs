
using System;

namespace Game.Battle
{
    [Serializable]
    public sealed class StatModifierDefinition //统计修饰器定义
    {
        public string TargetSkillId;//作用到哪个技能
        public SkillStatType Stat;//技能的哪个属性
        public StatModifierOperation Operation;
        public float Value; // PercentAdd 时 0.2 表示 +20%
    }
}
