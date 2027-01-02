using System;
using System.Collections.Generic;

namespace Game.Battle
{
    public sealed class BattleSetup//关卡开始时候固定的数据
    {
        public string LevelId { get; }
        public IReadOnlyList<ScheduledSquadCall> Schedule { get; }
        public Float2 SpawnAnchor { get; }
        public DefenseLineSetup DefenseLine { get; }
        public IReadOnlyList<EmitterSetup> Emitters { get; }
        public IReadOnlyList<SkillDefinition> Skills { get; }
        public GameRulesConfig RulesConfig { get; }
        public CardPool CardPool { get; }
        public int XpPerLevel { get; }//每级经验

        public BattleSetup(
            IReadOnlyList<ScheduledSquadCall> schedule,
            Float2 spawnAnchor,
            DefenseLineSetup defenseLine,
            IReadOnlyList<EmitterSetup> emitters,
            IReadOnlyList<SkillDefinition> skills,
            GameRulesConfig rulesConfig,
            CardPool cardPool,
            int xpPerLevel)
        {
            Schedule = schedule ?? throw new ArgumentNullException(nameof(schedule));
            SpawnAnchor = spawnAnchor;
            DefenseLine = defenseLine ?? throw new ArgumentNullException(nameof(defenseLine));
            Emitters = emitters ?? throw new ArgumentNullException(nameof(emitters));
            Skills = skills ?? throw new ArgumentNullException(nameof(skills));
            RulesConfig = rulesConfig ?? throw new ArgumentNullException(nameof(rulesConfig));
            CardPool = cardPool ?? throw new ArgumentNullException(nameof(cardPool));

            if (xpPerLevel <= 0)
                throw new ArgumentOutOfRangeException(nameof(xpPerLevel));

            XpPerLevel = xpPerLevel;
        }
    }
}