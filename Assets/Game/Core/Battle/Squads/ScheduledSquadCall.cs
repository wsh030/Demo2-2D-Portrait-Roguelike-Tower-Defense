
namespace Game.Battle
{
    public sealed class ScheduledSquadCall //小队调度安排（调度表中的一次调用
    {
        public float DueTime;//什么时间
        public ResolvedSquad Squad;//调的什么小队
        public int SourceOrder;//？JSON里原始顺序
    }
}
