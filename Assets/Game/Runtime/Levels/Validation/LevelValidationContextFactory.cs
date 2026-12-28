using System;
using System.Collections.Generic;
using Game.Battle;
/*
 * 把各个 ScriptableObject 数据库翻译成 Core 能理解的普通集合。
 */
namespace Game.Levels
{
    public static class LevelValidationContextFactory
    {
        public static LevelValidationContext Create(
            GameRulesConfig rules,
            MachineBeastDatabase beastDatabase,
            MachineSquadDatabase squadDatabase,
            CardDatabase cardDatabase,
            IEnumerable<string> otherLevelIds = null)
        {
            if (rules == null) throw new ArgumentNullException(nameof(rules));
            if (beastDatabase == null) throw new ArgumentNullException(nameof(beastDatabase));
            if (squadDatabase == null) throw new ArgumentNullException(nameof(squadDatabase));
            if (cardDatabase == null) throw new ArgumentNullException(nameof(cardDatabase));

            var squads = new Dictionary<string, string[]>(StringComparer.Ordinal);
            foreach (MachineSquadConfig squad in squadDatabase.Squads)
            {
                if (squad == null || string.IsNullOrWhiteSpace(squad.SquadId)) continue;
                squads[squad.SquadId] = squad.MemberEnemyIds ?? Array.Empty<string>();
            }

            var cardIds = new List<string>();
            foreach (CardDefinition card in cardDatabase.Cards)
            {
                if (card != null && !string.IsNullOrWhiteSpace(card.Id)) cardIds.Add(card.Id);
            }

            return new LevelValidationContext(
                rules,
                beastDatabase.GetMachineBeasts(),
                squads,
                cardIds,
                otherLevelIds);
        }
    }
}