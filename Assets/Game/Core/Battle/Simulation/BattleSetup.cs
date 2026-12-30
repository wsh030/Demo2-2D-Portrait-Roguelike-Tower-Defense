using System;
using System.Collections.Generic;

namespace Game.Battle
{
    public sealed class BattleSetup//关卡开始时候固定的数据
    {
        public IReadOnlyList<ScheduledSquadCall> Schedule { get; }
        public Float2 SpawnAnchor { get; }
        public float DefenseLineY { get; }
        public CannonConfig CannonConfig { get; }
        public Float2 CannonPosition { get; }
        public GameRulesConfig RulesConfig { get; }
        public CardPool CardPool { get; }
        public int XpPerLevel { get; }//每级经验

        public BattleSetup(
            IReadOnlyList<ScheduledSquadCall> schedule,
            Float2 spawnAnchor,
            float defenseLineY,
            CannonConfig cannonConfig,
            Float2 cannonPosition,
            GameRulesConfig rulesConfig,
            CardPool cardPool,
            int xpPerLevel)
        {
            Schedule = schedule ?? throw new ArgumentNullException(nameof(schedule));
            SpawnAnchor = spawnAnchor;
            DefenseLineY = defenseLineY;
            CannonConfig = cannonConfig ?? throw new ArgumentNullException(nameof(cannonConfig));
            CannonPosition = cannonPosition;
            RulesConfig = rulesConfig ?? throw new ArgumentNullException(nameof(rulesConfig));
            CardPool = cardPool ?? throw new ArgumentNullException(nameof(cardPool));

            if (xpPerLevel <= 0)
                throw new ArgumentOutOfRangeException(nameof(xpPerLevel));

            XpPerLevel = xpPerLevel;
        }
    }
}