

using System.Collections.Generic;

namespace Game.Battle
{
    public sealed class EnemyRegistryRuntime
    {
        private readonly List<EnemyRuntime> _enemies = new List<EnemyRuntime>();
        private int _nextInstanceId=1;

        public IReadOnlyList<EnemyRuntime> Enemies => _enemies;

        

        public EnemyRuntime AddEnemy(MachineBeastDefinition definition,Float2 position)
        {
            var enemy = new EnemyRuntime(_nextInstanceId++, definition, position);
            _enemies.Add(enemy);
            return enemy;
        }

        public void Remove(EnemyRuntime enemy) => _enemies.Remove(enemy);

        

    }
}
