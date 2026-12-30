

namespace Game.Battle
{
    public class DefenseDamaged :BattleFact
    {
        public int SourceInstanceId;// 哪个敌人打的
        public float Amount;
        public float DefenseHpAfter;
    }
}
