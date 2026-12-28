using System;
using System.Collections.Generic;
using Game.Battle;
/*
 * Core 不能引用 MachineSquadDatabase 这类 Unity 对象，所以上下文只接收普通数据
 * 普通数据：敌人定义、卡牌 ID、每个小队的成员敌人 ID 映射、其他已有关卡 ID。
 * Boss 判断就是把小队成员展开后看 Category。
 */
namespace Game.Levels
{
    public sealed class LevelValidationContext
    {
        private readonly Dictionary<string, MachineBeastDefinition> _enemiesById;
        private readonly Dictionary<string, string[]> _squadMemberIds;
        private readonly HashSet<string> _knownCardIds;
        private readonly HashSet<string> _otherLevelIds;

        public GameRulesConfig Rules { get; }

        public LevelValidationContext(
            GameRulesConfig rules,
            IEnumerable<MachineBeastDefinition> enemies,
            IReadOnlyDictionary<string, string[]> squadMemberEnemyIds,
            IEnumerable<string> knownCardIds,
            IEnumerable<string> otherLevelIds = null)
        {
            Rules = rules ?? throw new ArgumentNullException(nameof(rules));
            if (enemies == null) throw new ArgumentNullException(nameof(enemies));
            if (squadMemberEnemyIds == null) throw new ArgumentNullException(nameof(squadMemberEnemyIds));
            if (knownCardIds == null) throw new ArgumentNullException(nameof(knownCardIds));

            _enemiesById = new Dictionary<string, MachineBeastDefinition>(StringComparer.Ordinal);
            foreach (MachineBeastDefinition enemy in enemies)
            {
                if (enemy == null || string.IsNullOrWhiteSpace(enemy.Id)) continue;
                if (!_enemiesById.ContainsKey(enemy.Id)) _enemiesById.Add(enemy.Id, enemy);
            }

            _squadMemberIds = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (KeyValuePair<string, string[]> pair in squadMemberEnemyIds)
            {
                if (string.IsNullOrWhiteSpace(pair.Key)) continue;
                _squadMemberIds[pair.Key] = pair.Value ?? Array.Empty<string>();
            }

            _knownCardIds = new HashSet<string>(StringComparer.Ordinal);
            foreach (string cardId in knownCardIds)
            {
                if (!string.IsNullOrWhiteSpace(cardId)) _knownCardIds.Add(cardId);
            }

            _otherLevelIds = new HashSet<string>(StringComparer.Ordinal);
            if (otherLevelIds != null)
            {
                foreach (string levelId in otherLevelIds)
                {
                    if (!string.IsNullOrWhiteSpace(levelId)) _otherLevelIds.Add(levelId);
                }
            }
        }

        public bool TryGetEnemy(string enemyId, out MachineBeastDefinition enemy)
        {
            enemy = null;
            return !string.IsNullOrWhiteSpace(enemyId) && _enemiesById.TryGetValue(enemyId, out enemy);
        }

        public bool TryGetSquadMemberIds(string squadId, out string[] memberEnemyIds)
        {
            memberEnemyIds = null;
            return !string.IsNullOrWhiteSpace(squadId) && _squadMemberIds.TryGetValue(squadId, out memberEnemyIds);
        }

        public bool HasCard(string cardId)
        {
            return !string.IsNullOrWhiteSpace(cardId) && _knownCardIds.Contains(cardId);
        }

        public bool IsOtherLevelId(string levelId)
        {
            return !string.IsNullOrWhiteSpace(levelId) && _otherLevelIds.Contains(levelId);
        }
    }
}