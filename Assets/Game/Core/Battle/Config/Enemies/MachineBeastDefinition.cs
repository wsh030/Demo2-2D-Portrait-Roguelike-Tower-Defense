

using System;
using System.Collections.Generic;

namespace Game.Battle
{
    [Serializable]
    public class MachineBeastDefinition
    {
        public string Id;
        public string DisplayName;
        public MachineBeastCategory Category;
        public float MaxHp;
        public float MoveSpeed;
        public float DefenseDamage;// 对防线的伤害 / 防御伤害
        public float AttackDelay;// 攻击延迟（首次攻击前的等待时间）
        public float AttackInterval;// 攻击间隔
        public int XpReward;// 经验奖励（击杀后获得的经验值）
        public ElementType? WeaknessElement;// 弱点元素（可空：没有弱点则为 null）
        public ElementType? ResistanceElement;// 抗性元素（可空：没有抗性则为 null）
        public string TraitId;// 特性ID（特殊能力/词条ID）
        public List<DropOutcome> DropTable = new List<DropOutcome>();// 掉落表（掉落结果列表，默认初始化为空列表）
    }
}
