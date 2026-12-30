

using System;

namespace Game.Battle
{
    [Serializable]
    public class CannonConfig 
    {
        public float BaseAttack;             // 基础攻击力
        public float BaseCritRate;           // 基础暴击率（0~1）
        public float BaseCritDamage;         // 基础暴击伤害（1.5 表示暴击造成 150% 伤害）
        public float AttackRange;            // 攻击范围 / 射程
        public float AttackInterval;         // 攻击间隔
    }
}
