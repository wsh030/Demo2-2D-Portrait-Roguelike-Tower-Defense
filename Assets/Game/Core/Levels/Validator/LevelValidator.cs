using System;
using System.Collections.Generic;
using Game.Battle;
using Game.Validation;
/*
 * schemaVersion 为 1；
 * ID 非空且不在“其他已有关卡 ID”中；
 * 名称非空；至少一波、startTime 有限非负且非递减；
 * 每波至少一个小组；
 * startDelay 有限非负；
 * squadId 非空且存在、小队成员敌人存在；
 * Boss 只能在最后一波且最后一波必须有；
 * 卡池至少 3 张、不空白、不重复、都存在；
 * Player 模式额外检查波数、每波小组数、总敌人数上限（总敌人数按小队成员数累加）。
 */
namespace Game.Levels
{
    public static class LevelValidator
    {
        public static ValidationResult Validate(
            LevelContent level,
            LevelValidationContext context,
            LevelValidationMode mode = LevelValidationMode.Formal)
        {
            if (level == null) throw new ArgumentNullException(nameof(level));
            if (context == null) throw new ArgumentNullException(nameof(context));
            if (mode != LevelValidationMode.Formal && mode != LevelValidationMode.Player)
                throw new ArgumentOutOfRangeException(nameof(mode));

            var result = new ValidationResult();

            if (level.SchemaVersion != 1)
                result.Add(ValidationIssueCode.UnsupportedSchemaVersion, "schemaVersion", $"不支持的 schemaVersion：{level.SchemaVersion}，当前只支持 1。");

            if (string.IsNullOrWhiteSpace(level.Id))
                result.Add(ValidationIssueCode.LevelIdMissing, "id", "关卡 ID 不能为空。");
            else if (context.IsOtherLevelId(level.Id))
                result.Add(ValidationIssueCode.LevelIdDuplicate, "id", $"关卡 ID “{level.Id}” 已存在。");

            if (string.IsNullOrWhiteSpace(level.DisplayName))
                result.Add(ValidationIssueCode.DisplayNameMissing, "displayName", "关卡名称不能为空。");

            ValidateWaves(level, context, result);
            ValidateCardPool(level.CardPool, context, result);

            if (mode == LevelValidationMode.Player)
                ValidatePlayerLimits(level, context, result);

            return result;
        }

        private static void ValidateWaves(LevelContent level, LevelValidationContext context, ValidationResult result)
        {
            List<Wave> waves = level.Waves;
            if (waves == null || waves.Count == 0)
            {
                result.Add(ValidationIssueCode.WavesMissing, "waves", "至少需要 1 波敌人。");
                return;
            }

            int lastWaveIndex = waves.Count - 1;
            bool hasPreviousStart = false;
            float previousStart = 0f;

            for (int waveIndex = 0; waveIndex < waves.Count; waveIndex++)
            {
                string wavePath = $"waves[{waveIndex}]";
                Wave wave = waves[waveIndex];
                if (wave == null)
                {
                    result.Add(ValidationIssueCode.WaveNull, wavePath, "波次不能为 null。");
                    if (waveIndex == lastWaveIndex)
                        result.Add(ValidationIssueCode.BossMissingInLastWave, wavePath, "最后一波必须包含 Boss。");
                    continue;
                }

                if (float.IsNaN(wave.StartTime) || float.IsInfinity(wave.StartTime))
                {
                    result.Add(ValidationIssueCode.WaveStartTimeInvalid, $"{wavePath}.startTime", "波次开始时间必须是有限数字。");
                }
                else
                {
                    if (wave.StartTime < 0f)
                        result.Add(ValidationIssueCode.WaveStartTimeNegative, $"{wavePath}.startTime", "波次开始时间不能为负数。");

                    if (hasPreviousStart && wave.StartTime < previousStart)
                        result.Add(ValidationIssueCode.WaveStartTimeNotAscending, $"{wavePath}.startTime", "波次开始时间必须按非递减顺序排列。");

                    previousStart = wave.StartTime;
                    hasPreviousStart = true;
                }

                bool containsBoss = ValidateGroups(wave, wavePath, context, result);

                if (waveIndex == lastWaveIndex)
                {
                    if (!containsBoss)
                        result.Add(ValidationIssueCode.BossMissingInLastWave, $"{wavePath}.groups", "最后一波必须包含至少一个 Boss。");
                }
                else if (containsBoss)
                {
                    result.Add(ValidationIssueCode.BossBeforeLastWave, $"{wavePath}.groups", "Boss 只能出现在最后一波。");
                }
            }
        }

        private static bool ValidateGroups(Wave wave, string wavePath, LevelValidationContext context, ValidationResult result)
        {
            bool containsBoss = false;
            if (wave.Groups == null || wave.Groups.Count == 0)
            {
                result.Add(ValidationIssueCode.WaveGroupsMissing, $"{wavePath}.groups", "每一波至少需要调用一支怪物小队。");
                return false;
            }

            for (int groupIndex = 0; groupIndex < wave.Groups.Count; groupIndex++)
            {
                string groupPath = $"{wavePath}.groups[{groupIndex}]";
                WaveGroup group = wave.Groups[groupIndex];
                if (group == null)
                {
                    result.Add(ValidationIssueCode.WaveGroupNull, groupPath, "小队调用项不能为 null。");
                    continue;
                }

                if (float.IsNaN(group.StartDelay) || float.IsInfinity(group.StartDelay))
                    result.Add(ValidationIssueCode.GroupStartDelayInvalid, $"{groupPath}.startDelay", "小队延迟必须是有限数字。");
                else if (group.StartDelay < 0f)
                    result.Add(ValidationIssueCode.GroupStartDelayNegative, $"{groupPath}.startDelay", "小队延迟不能为负数。");

                if (string.IsNullOrWhiteSpace(group.SquadId))
                {
                    result.Add(ValidationIssueCode.GroupSquadIdMissing, $"{groupPath}.squadId", "squadId 不能为空。");
                    continue;
                }

                if (!context.TryGetSquadMemberIds(group.SquadId, out string[] memberIds))
                {
                    result.Add(ValidationIssueCode.GroupSquadNotFound, $"{groupPath}.squadId", $"小队配置 “{group.SquadId}” 不存在。");
                    continue;
                }

                if (memberIds.Length == 0)
                {
                    result.Add(ValidationIssueCode.SquadHasNoMembers, $"{groupPath}.squadId", $"小队 “{group.SquadId}” 没有配置成员。");
                    continue;
                }

                foreach (string memberEnemyId in memberIds)
                {
                    if (!context.TryGetEnemy(memberEnemyId, out MachineBeastDefinition enemy))
                    {
                        result.Add(ValidationIssueCode.SquadMemberEnemyNotFound, $"{groupPath}.squadId", $"小队 “{group.SquadId}” 的成员敌人 “{memberEnemyId}” 不存在。");
                        continue;
                    }

                    if (enemy.Category == MachineBeastCategory.Boss)
                        containsBoss = true;
                }
            }

            return containsBoss;
        }

        private static void ValidateCardPool(List<string> cardPool, LevelValidationContext context, ValidationResult result)
        {
            if (cardPool == null)
            {
                result.Add(ValidationIssueCode.CardPoolTooSmall, "cardPool", "卡池至少需要 3 张不重复的卡牌。");
                return;
            }

            if (cardPool.Count < 3)
                result.Add(ValidationIssueCode.CardPoolTooSmall, "cardPool", "卡池至少需要 3 张不重复的卡牌。");

            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (int i = 0; i < cardPool.Count; i++)
            {
                string cardId = cardPool[i];
                string itemPath = $"cardPool[{i}]";
                if (string.IsNullOrWhiteSpace(cardId))
                {
                    result.Add(ValidationIssueCode.CardPoolCardIdMissing, itemPath, "卡牌 ID 不能为空。");
                    continue;
                }

                if (!seen.Add(cardId))
                    result.Add(ValidationIssueCode.CardPoolDuplicate, itemPath, $"卡牌 “{cardId}” 重复。");

                if (!context.HasCard(cardId))
                    result.Add(ValidationIssueCode.CardPoolCardNotFound, itemPath, $"卡牌 “{cardId}” 不存在。");
            }
        }

        private static void ValidatePlayerLimits(LevelContent level, LevelValidationContext context, ValidationResult result)
        {
            GameRulesConfig rules = context.Rules;
            List<Wave> waves = level.Waves;
            if (waves == null) return;

            if (waves.Count > rules.CustomLevelMaxWaves)
                result.Add(ValidationIssueCode.CustomLevelWaveLimitExceeded, "waves", $"玩家关卡波数不能超过 {rules.CustomLevelMaxWaves}。");

            long totalEnemies = 0;
            for (int waveIndex = 0; waveIndex < waves.Count; waveIndex++)
            {
                Wave wave = waves[waveIndex];
                if (wave == null || wave.Groups == null) continue;

                if (wave.Groups.Count > rules.CustomLevelMaxGroupsPerWave)
                    result.Add(ValidationIssueCode.CustomLevelGroupsPerWaveLimitExceeded, $"waves[{waveIndex}].groups", $"每波小队数不能超过 {rules.CustomLevelMaxGroupsPerWave}。");

                foreach (WaveGroup group in wave.Groups)
                {
                    if (group == null) continue;
                    if (context.TryGetSquadMemberIds(group.SquadId, out string[] memberIds))
                        totalEnemies += memberIds.Length;
                }
            }

            if (totalEnemies > rules.CustomLevelMaxTotalEnemies)
                result.Add(ValidationIssueCode.CustomLevelTotalEnemiesLimitExceeded, "waves", $"玩家关卡总敌人数不能超过 {rules.CustomLevelMaxTotalEnemies}，当前为 {totalEnemies}。");
        }
    }
}