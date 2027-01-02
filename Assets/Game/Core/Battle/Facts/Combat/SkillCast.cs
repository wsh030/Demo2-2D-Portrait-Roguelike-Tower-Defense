namespace Game.Battle
{
    public class SkillCast : BattleFact//发生了一次技能释放
    {
        public string SkillId;
        public string EmitterId;
        public int TargetInstanceId;
        public Float2 TargetPosition;
    }
}