

using System;
using System.Collections.Generic;

namespace Game.Battle
{
    public class SkillRuntime
    {
        private readonly List<StatModifier> _modifiers = new List<StatModifier>();

        public SkillDefinition Definition { get; }
        public EmitterRuntime Emitter { get; }

        public float CooldownRemaining { get; private set; }
        public bool IsReady => CooldownRemaining <= 0f;

        //通过_modifiers修饰器修改后的属性
        public float Damage => Calculate(SkillStatType.Damage);
        public float CritRate => Calculate(SkillStatType.CritRate);
        public float CritDamage => Calculate(SkillStatType.CritDamage);
        public float Cooldown => Calculate(SkillStatType.Cooldown);

        public SkillRuntime(SkillDefinition definition, EmitterRuntime emitter)
        {
            Definition = definition;
            Emitter = emitter;
        }
        public void TickCooldown(float deltaTime)
        {
            CooldownRemaining -= deltaTime;
        }

        public void StartCooldown()
        {
            CooldownRemaining = Cooldown;
        }

        public void AddModifier(StatModifier modifier)
        {
            if (modifier == null)
                throw new ArgumentNullException(nameof(modifier));

            _modifiers.Add(modifier);
        }

        private float Calculate(SkillStatType stat)
        {
            float baseValue = GetBaseValue(stat);
            float flat = 0f;
            float percent = 0f;
            foreach (StatModifier modifier in _modifiers)
            {
                if (modifier.Stat != stat) continue;

                switch (modifier.Operation)
                {
                    case StatModifierOperation.Flat:
                        flat += modifier.Value;
                        break;
                    case StatModifierOperation.PercentAdd:
                        percent += modifier.Value;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(modifier.Operation), modifier.Operation, "修饰器无法进行这种方式的计算");
                }

            }

            return (baseValue + flat) * (1 + percent);
        }


        private float GetBaseValue(SkillStatType stat)
        {
            return stat switch
            {
                SkillStatType.Damage => Definition.Damage,
                SkillStatType.CritRate => Definition.CritRate,
                SkillStatType.CritDamage => Definition.CritDamage,
                SkillStatType.Cooldown => Definition.Cooldown,
                _ => throw new ArgumentOutOfRangeException(nameof(stat),"不支持的技能属性修改。")

            };

        }
    }
}
