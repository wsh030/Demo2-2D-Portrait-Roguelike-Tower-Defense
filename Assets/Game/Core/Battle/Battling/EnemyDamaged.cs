
namespace Game.Battle
{
    public class EnemyDamaged :BattleFact
    {
        public int TargetInstanceId;
        public float Amount;//攻击伤害(会有免伤增伤啥的)
        public float HpAfter;//剩余HP(>=0)

        public bool IsCritical;//暴击
        public ElementType Element;
        public DamageMatchup Matchup;//此次攻击对怪是》普通?克制?抵抗
    }
}
