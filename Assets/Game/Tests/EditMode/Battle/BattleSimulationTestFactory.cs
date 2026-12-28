using System;
using System.Collections.Generic;
using Game.Battle;
using Game.Run;
using Random = System.Random;

namespace Game.Tests.Battle
{
    internal static class BattleSimulationTestFactory
    {
        // 创建测试用模拟：所有参数都有合理的默认值，
        // 单个测试只传自己关心的配置，其余走默认。
        internal static BattleSimulation Create(
            IReadOnlyList<ScheduledSquadCall> schedule,
            Float2 spawnAnchor,
            float defenseLineY = 1f,
            CannonConfig cannonConfig = null,
            Float2? cannonPosition = null,
            GameRulesConfig rulesConfig = null,
            RunState state = null,
            CardPool cardPool = null,
            Random random = null,
            int xpPerLevel = 100)
        {
            var setup = new BattleSetup(
                schedule,
                spawnAnchor,
                defenseLineY,
                cannonConfig ?? CreateDefaultCannonConfig(),
                cannonPosition ?? new Float2(9999f, 9999f),
                rulesConfig ?? CreateDefaultRulesConfig(),
                cardPool ?? CreateDefaultCardPool(),
                xpPerLevel);

            return new BattleSimulation(
                setup,
                state ?? CreateDefaultRunState(),
                random ?? new Random(1));
        }

        internal static CannonConfig CreateDefaultCannonConfig()
        {
            return new CannonConfig
            {
                BaseAttack = 0f,
                BaseCritRate = 0f,
                BaseCritDamage = 1f,
                AttackRange = 0f,
                AttackInterval = 1f
            };
        }

        internal static GameRulesConfig CreateDefaultRulesConfig()
        {
            return new GameRulesConfig
            {
                CardsPerChoice = 3,
                RerollsPerLevelUp = 1,
                WeaknessMultiplier = 1.5f,
                ResistanceMultiplier = 0.75f
            };
        }

        internal static RunState CreateDefaultRunState()
        {
            return new RunState
            {
                DefenseMaxHp = 1000f,
                DefenseHp = 1000f,
                RunLevel = 1,
                Xp = 0,
                PendingLevelUps = 0
            };
        }

        internal static CardPool CreateDefaultCardPool()
        {
            return new CardPool(new[]
            {
                new CardDefinition { Id = "CARD_TEST_A" },
                new CardDefinition { Id = "CARD_TEST_B" },
                new CardDefinition { Id = "CARD_TEST_C" }
            });
        }
    }
}