
using System;

namespace Game.Battle
{
    [Serializable]
    public sealed class SkillDefinition 
    {
        public string Id;
        public string DisplayName;
        public ElementType Element;
        public float Damage;
        public float CritRate;
        public float CritDamage;
        public float Cooldown;
        public SkillTargetRule TargetRule;
        public string EmitterId;//技能释放的载体
        public bool IsInitial;//是否开局解锁
    }
}
