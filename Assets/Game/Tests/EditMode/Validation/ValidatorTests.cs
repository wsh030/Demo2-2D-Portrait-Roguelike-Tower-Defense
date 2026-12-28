using System;
using System.Collections.Generic;
using System.Linq;
using Game.Battle;
using Game.Levels;
using Game.Validation;
using NUnit.Framework;

namespace Game.Tests.Validation
{
    public sealed class ValidatorTests
    {
        private const string NormalSquad = "SQUAD_NORMAL";
        private const string BossSquad = "SQUAD_BOSS";
        private const string MixedSquad = "SQUAD_MIXED";
        private const string MissingEnemySquad = "SQUAD_BAD_MEMBER";

        private static GameRulesConfig CreateRules()
        {
            return new GameRulesConfig
            {
                CardsPerChoice = 3,
                RerollsPerLevelUp = 1,
                TwoStarHpThreshold = 0.5f,
                ThreeStarHpThreshold = 1f,
                WeaknessMultiplier = 1.5f,
                ResistanceMultiplier = 0.5f,
                CustomLevelMaxWaves = 3,
                CustomLevelMaxGroupsPerWave = 2,
                CustomLevelMaxTotalEnemies = 10
            };
        }

        private static LevelValidationContext CreateContext(GameRulesConfig rules = null, IEnumerable<string> otherLevelIds = null)
        {
            var enemies = new List<MachineBeastDefinition>
            {
                new MachineBeastDefinition { Id = "MB_NORMAL", DisplayName = "普通怪", Category = MachineBeastCategory.Normal },
                new MachineBeastDefinition { Id = "MB_BOSS", DisplayName = "Boss", Category = MachineBeastCategory.Boss }
            };
            var squads = new Dictionary<string, string[]>
            {
                { NormalSquad, new[] { "MB_NORMAL" } },
                { BossSquad, new[] { "MB_BOSS" } },
                { MixedSquad, new[] { "MB_NORMAL", "MB_BOSS" } },
                { MissingEnemySquad, new[] { "MB_MISSING" } }
            };
            return new LevelValidationContext(
                rules ?? CreateRules(),
                enemies,
                squads,
                new[] { "CARD_A", "CARD_B", "CARD_C" },
                otherLevelIds);
        }

        private static LevelContent CreateValidLevel()
        {
            return new LevelContent
            {
                SchemaVersion = 1,
                Id = "LEVEL_TEST",
                DisplayName = "测试关卡",
                Waves = new List<Wave>
                {
                    new Wave { StartTime = 0f, Groups = new List<WaveGroup> { new WaveGroup { StartDelay = 0f, SquadId = NormalSquad } } },
                    new Wave { StartTime = 10f, Groups = new List<WaveGroup> { new WaveGroup { StartDelay = 0f, SquadId = BossSquad } } }
                },
                CardPool = new List<string> { "CARD_A", "CARD_B", "CARD_C" }
            };
        }

        private static void AssertHasCode(ValidationResult result, ValidationIssueCode code)
        {
            Assert.That(result.IsValid, Is.False, "预期校验失败，但结果是通过。");
            Assert.That(result.Issues.Any(i => i.Code == code), Is.True,
                "缺少错误码 " + code + "；实际：" + string.Join(", ", result.Issues.Select(i => i.Code)));
        }

        [Test]
        public void Validate_ValidLevel_Passes()
        {
            LevelContent level = CreateValidLevel();
            LevelValidationContext context = CreateContext();
            Assert.That(LevelValidator.Validate(level, context, LevelValidationMode.Formal).IsValid, Is.True);
            Assert.That(LevelValidator.Validate(level, context, LevelValidationMode.Player).IsValid, Is.True);
        }

        [Test]
        public void Validate_BossInNonLastWave_IsRejected()
        {
            LevelContent level = CreateValidLevel();
            level.Waves[0].Groups[0].SquadId = MixedSquad;
            AssertHasCode(LevelValidator.Validate(level, CreateContext()), ValidationIssueCode.BossBeforeLastWave);
        }

        [Test]
        public void Validate_BossMissingInLastWave_IsRejected()
        {
            LevelContent level = CreateValidLevel();
            level.Waves[1].Groups[0].SquadId = NormalSquad;
            AssertHasCode(LevelValidator.Validate(level, CreateContext()), ValidationIssueCode.BossMissingInLastWave);
        }

        [Test]
        public void Validate_CardPoolTooSmall_IsRejected()
        {
            LevelContent level = CreateValidLevel();
            level.CardPool = new List<string> { "CARD_A", "CARD_B" };
            AssertHasCode(LevelValidator.Validate(level, CreateContext()), ValidationIssueCode.CardPoolTooSmall);
        }

        [Test]
        public void Validate_CardPoolDuplicate_IsRejected()
        {
            LevelContent level = CreateValidLevel();
            level.CardPool = new List<string> { "CARD_A", "CARD_A", "CARD_B" };
            AssertHasCode(LevelValidator.Validate(level, CreateContext()), ValidationIssueCode.CardPoolDuplicate);
        }

        [Test]
        public void Validate_CardPoolUnknownCard_IsRejected()
        {
            LevelContent level = CreateValidLevel();
            level.CardPool = new List<string> { "CARD_A", "CARD_B", "CARD_NOT_EXIST" };
            AssertHasCode(LevelValidator.Validate(level, CreateContext()), ValidationIssueCode.CardPoolCardNotFound);
        }

        [Test]
        public void Validate_UnknownSquadReference_IsRejected()
        {
            LevelContent level = CreateValidLevel();
            level.Waves[0].Groups[0].SquadId = "SQUAD_NOT_EXIST";
            AssertHasCode(LevelValidator.Validate(level, CreateContext()), ValidationIssueCode.GroupSquadNotFound);
        }

        [Test]
        public void Validate_SquadMemberEnemyMissing_IsRejected()
        {
            LevelContent level = CreateValidLevel();
            level.Waves[0].Groups[0].SquadId = MissingEnemySquad;
            AssertHasCode(LevelValidator.Validate(level, CreateContext()), ValidationIssueCode.SquadMemberEnemyNotFound);
        }

        [Test]
        public void Validate_PlayerMode_AppliesWaveLimit()
        {
            GameRulesConfig rules = CreateRules();
            rules.CustomLevelMaxWaves = 1;
            LevelContent level = CreateValidLevel();

            Assert.That(LevelValidator.Validate(level, CreateContext(rules), LevelValidationMode.Formal).IsValid, Is.True);
            AssertHasCode(LevelValidator.Validate(level, CreateContext(rules), LevelValidationMode.Player), ValidationIssueCode.CustomLevelWaveLimitExceeded);
        }

        [Test]
        public void DropTable_ValidTable_Passes()
        {
            var table = new List<DropOutcome>
            {
                new DropOutcome { ResourceId = "RES_SCRAP", Chance = 0.7f, MinCount = 1, MaxCount = 2 },
                new DropOutcome { ResourceId = null, Chance = 0.3f, MinCount = 0, MaxCount = 0 }
            };
            Assert.That(DropTableValidator.Validate(table, new[] { "RES_SCRAP" }).IsValid, Is.True);
        }

        [Test]
        public void DropTable_ChanceSumNotOne_IsRejected()
        {
            var table = new List<DropOutcome>
            {
                new DropOutcome { ResourceId = "RES_SCRAP", Chance = 0.5f, MinCount = 1, MaxCount = 1 },
                new DropOutcome { ResourceId = null, Chance = 0.3f, MinCount = 0, MaxCount = 0 }
            };
            AssertHasCode(DropTableValidator.Validate(table, new[] { "RES_SCRAP" }), ValidationIssueCode.DropChanceSumNotOne);
        }

        [Test]
        public void DropTable_UnknownResource_IsRejected()
        {
            var table = new List<DropOutcome>
            {
                new DropOutcome { ResourceId = "RES_NOT_EXIST", Chance = 1f, MinCount = 1, MaxCount = 1 }
            };
            AssertHasCode(DropTableValidator.Validate(table, new[] { "RES_SCRAP" }), ValidationIssueCode.DropResourceNotFound);
        }

        [Test]
        public void Reward_ValidConfig_Passes()
        {
            var config = new LevelRewardConfig
            {
                SchemaVersion = 1,
                LevelId = "LEVEL_TEST",
                FirstClearCurrency = 100,
                RepeatClearCurrency = 20,
                StarRewards = new List<StarReward>
                {
                    new StarReward { Stars = 1, Currency = 10 },
                    new StarReward { Stars = 2, Currency = 20 },
                    new StarReward { Stars = 3, Currency = 30 }
                }
            };
            Assert.That(LevelRewardValidator.Validate(config, "LEVEL_TEST").IsValid, Is.True);
        }

        [Test]
        public void Reward_NegativeStarCurrency_IsRejected()
        {
            var config = new LevelRewardConfig
            {
                SchemaVersion = 1,
                LevelId = "LEVEL_TEST",
                StarRewards = new List<StarReward>
                {
                    new StarReward { Stars = 1, Currency = -1 },
                    new StarReward { Stars = 2, Currency = 20 },
                    new StarReward { Stars = 3, Currency = 30 }
                }
            };
            AssertHasCode(LevelRewardValidator.Validate(config, "LEVEL_TEST"), ValidationIssueCode.StarRewardCurrencyNegative);
        }
    }
}