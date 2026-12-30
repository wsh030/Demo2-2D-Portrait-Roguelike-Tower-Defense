

namespace Game.Battle
{
    public class CannonFired :BattleFact //大炮朝目标开火，开了但炮弹未命中，未出伤的时刻
    {
        public int TargetInstanceId;//BattleSimulation._enemies的某一个元素
        public Float2 TargetPosition;
    }
}
