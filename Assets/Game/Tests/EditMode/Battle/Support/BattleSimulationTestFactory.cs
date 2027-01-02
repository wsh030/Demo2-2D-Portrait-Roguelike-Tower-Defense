using System;
using System.Collections.Generic;
using Game.Battle;
using Game.Run;
using Random = System.Random;

namespace Game.Tests.Battle
{
    internal static class BattleSimulationTestFactory
    {
        // 测试统一使用的发射器和初始技能 ID
        internal const string EmitterId = "EMITTER_TEST";
        internal const string InitialSkillId = "SKILL_PHYSICAL_BULLET";

        internal static BattleSimulation Create(
            IReadOnlyList<ScheduledSquadCall> schedule,
            Float2 spawnAnchor,
            float defenseLineY = 1f,
            CannonConfig cannonConfig = null,
            Float2? cannonPosition = null,
            GameRulesConfig rulesConfig = null,
            CardPool cardPool = null,
            Random random = null,
            int xpPerLevel = 100,
            float defenseMaxHp = 1000f,
            ProgressionRuntime progression = null,
            CardRuntime cards = null,
            ResourceBagRuntime resources = null)
        {
            CannonConfig config = cannonConfig ?? CreateDefaultCannonConfig();

            var defenseLine = new DefenseLineSetup
            {
                Position = new Float2(0f, defenseLineY),
                MaxHp = defenseMaxHp
            };

            var emitters = new[]
            {
                new EmitterSetup
                {
                    Id = EmitterId,
                    Position = cannonPosition ?? new Float2(9999f, 9999f),
                    Range = config.AttackRange
                }
            };

            var skills = new[]
            {
                new SkillDefinition
                {
                    Id = InitialSkillId,
                    DisplayName = "物理弹",
                    Element = ElementType.Physical,
                    Damage = config.BaseAttack,
                    CritRate = config.BaseCritRate,
                    CritDamage = config.BaseCritDamage,
                    Cooldown = config.AttackInterval,
                    TargetRule = SkillTargetRule.NearestToDefenseLine,
                    EmitterId = EmitterId,
                    IsInitial = true
                }
            };

            var setup = new BattleSetup(
                schedule,
                spawnAnchor,
                defenseLine,
                emitters,
                skills,
                rulesConfig ?? CreateDefaultRulesConfig(),
                cardPool ?? CreateDefaultCardPool(),
                xpPerLevel);

            return new BattleSimulation(
                setup,
                progression ?? CreateDefaultProgression(),
                cards ?? CreateDefaultCards(),
                resources ?? CreateDefaultResources(),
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

        internal static ProgressionRuntime CreateDefaultProgression()
        {
            return new ProgressionRuntime
            {
                RunLevel = 1,
                Xp = 0
            };
        }

        internal static CardRuntime CreateDefaultCards()
        {
            return new CardRuntime
            {
                PendingLevelUps = 0
            };
        }

        internal static ResourceBagRuntime CreateDefaultResources()
        {
            return new ResourceBagRuntime();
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
