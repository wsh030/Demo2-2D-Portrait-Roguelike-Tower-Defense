using System;
using System.Collections.Generic;
using Game.Validation;

namespace Game.Levels
{
    public static class LevelRewardValidator
    {
        public static ValidationResult Validate(LevelRewardConfig config, string expectedLevelId = null)
        {
            if (config == null) throw new ArgumentNullException(nameof(config));

            var result = new ValidationResult();

            if (config.SchemaVersion != 1)
                result.Add(ValidationIssueCode.UnsupportedSchemaVersion, "schemaVersion", $"不支持的 schemaVersion：{config.SchemaVersion}，当前只支持 1。");

            if (string.IsNullOrWhiteSpace(config.LevelId))
                result.Add(ValidationIssueCode.RewardLevelIdMissing, "levelId", "奖励配置的 levelId 不能为空。");
            else if (expectedLevelId != null && !string.Equals(config.LevelId, expectedLevelId, StringComparison.Ordinal))
                result.Add(ValidationIssueCode.RewardLevelIdMismatch, "levelId", $"奖励配置的 levelId “{config.LevelId}” 与关卡 ID “{expectedLevelId}” 不一致。");

            if (config.FirstClearCurrency < 0)
                result.Add(ValidationIssueCode.RewardFirstClearCurrencyNegative, "firstClearCurrency", "首通奖励货币不能为负数。");

            if (config.RepeatClearCurrency < 0)
                result.Add(ValidationIssueCode.RewardRepeatClearCurrencyNegative, "repeatClearCurrency", "重复通关奖励货币不能为负数。");

            if (config.StarRewards == null)
            {
                result.Add(ValidationIssueCode.StarRewardsMissing, "starRewards", "星级奖励列表不能为 null。");
                return result;
            }

            var seenTiers = new HashSet<int>();
            for (int i = 0; i < config.StarRewards.Count; i++)
            {
                StarReward reward = config.StarRewards[i];
                string itemPath = $"starRewards[{i}]";
                if (reward == null)
                {
                    result.Add(ValidationIssueCode.StarRewardNull, itemPath, "星级奖励项不能为 null。");
                    continue;
                }

                if (reward.Stars < 1 || reward.Stars > 3)
                    result.Add(ValidationIssueCode.StarRewardTierInvalid, $"{itemPath}.stars", "星级只能是 1、2、3。");
                else if (!seenTiers.Add(reward.Stars))
                    result.Add(ValidationIssueCode.StarRewardTierDuplicate, $"{itemPath}.stars", $"星级 {reward.Stars} 重复配置。");

                if (reward.Currency < 0)
                    result.Add(ValidationIssueCode.StarRewardCurrencyNegative, $"{itemPath}.currency", "星级奖励货币不能为负数。");
            }

            for (int tier = 1; tier <= 3; tier++)
            {
                if (!seenTiers.Contains(tier))
                    result.Add(ValidationIssueCode.StarRewardTierMissing, "starRewards", $"缺少 {tier} 星奖励档位。");
            }

            return result;
        }
    }
}