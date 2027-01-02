
using System;

namespace Game.Battle
{
    public sealed class StatModifier //运行时 统计修饰器
    {
        public SkillStatType Stat { get; }
        public StatModifierOperation Operation { get; }
        public float Value { get; }
        public string SourceId { get; }

        public StatModifier(SkillStatType stat,StatModifierOperation operation,float value,string sourceId)
        {
            //校验
            if (!Enum.IsDefined(typeof(SkillStatType), stat))//枚举类是否包括stat变量
                throw new ArgumentOutOfRangeException(nameof(stat));

            if (!Enum.IsDefined(typeof(StatModifierOperation), operation))
                throw new ArgumentOutOfRangeException(nameof(operation));

            if (float.IsNaN(value) || float.IsInfinity(value))//不是一个数，或是正负无穷
                throw new ArgumentOutOfRangeException(nameof(value), "修饰值必须是有限数值。");

            if (string.IsNullOrWhiteSpace(sourceId))
                throw new ArgumentException("修饰器来源不能为空。", nameof(sourceId));



            Stat = stat;
            Operation = operation;
            Value = value;
            SourceId = sourceId;
        }


    }
}
