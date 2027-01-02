using System.Collections.Generic;

namespace Game.Battle
{
    public sealed class SquadSpawnerRuntime
    {
        private readonly IReadOnlyList<ScheduledSquadCall> _schedule;
        private int _nextCallIndex;

        public Float2 SpawnAnchor { get; }//小队生成锚点

        public bool IsFinished => _nextCallIndex >= _schedule.Count;

        public SquadSpawnerRuntime(IReadOnlyList<ScheduledSquadCall> schedule,Float2 spawnAnchor)
        {
            _schedule = schedule;
            SpawnAnchor = spawnAnchor;
        }

        // 按时间顺序取出一个到期的小队调用；没有到期就返回 false
        public bool TryTakeDue(float elapsedTime, out ScheduledSquadCall call)
        {
            if (IsFinished || _schedule[_nextCallIndex].DueTime > elapsedTime)//时刻调度表全调用了||下一个调用时间还没到
            {
                call = default;//call是引用类型，即call = null
                return false;
            }

            call = _schedule[_nextCallIndex];
            _nextCallIndex++;
            return true;
        }

        
    }
}