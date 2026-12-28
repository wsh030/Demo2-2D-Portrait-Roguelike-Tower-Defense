using System;
using System.Collections.Generic;
using System.Globalization;
using Game.Validation;
/*概率有限且在 0~1、整表之和为 1（容差 1e-4）、
 * 无掉落行最多一个且 MinCount == MaxCount == 0、
 * 资源 ID 非空白且存在、
 * 有资源时 MinCount >= 1、MaxCount >= MinCount。
 */
namespace Game.Battle
{
    public static class DropTableValidator
    {
        private const double ChanceSumTolerance = 1e-4d;

        public static ValidationResult Validate(
            IReadOnlyList<DropOutcome> dropTable,
            IReadOnlyCollection<string> knownResourceIds,
            string path = "dropTable")
        {
            if (knownResourceIds == null) throw new ArgumentNullException(nameof(knownResourceIds));

            var result = new ValidationResult();
            if (dropTable == null)
            {
                result.Add(ValidationIssueCode.DropTableMissing, path, "掉落表不能为 null。");
                return result;
            }

            var knownResources = new HashSet<string>(knownResourceIds, StringComparer.Ordinal);
            double chanceSum = 0d;
            int noDropCount = 0;

            for (int i = 0; i < dropTable.Count; i++)
            {
                DropOutcome outcome = dropTable[i];
                string itemPath = $"{path}[{i}]";
                if (outcome == null)
                {
                    result.Add(ValidationIssueCode.DropOutcomeNull, itemPath, "掉落结果不能为 null。");
                    continue;
                }

                float chance = outcome.Chance;
                if (float.IsNaN(chance) || float.IsInfinity(chance) || chance < 0f || chance > 1f)
                {
                    result.Add(ValidationIssueCode.DropChanceOutOfRange, $"{itemPath}.chance", "掉落概率必须在 0~1 之间且为有限数字。");
                }
                else
                {
                    chanceSum += chance;
                }

                if (outcome.ResourceId == null)
                {
                    noDropCount++;
                    if (outcome.MinCount != 0 || outcome.MaxCount != 0)
                    {
                        result.Add(ValidationIssueCode.DropNoDropCountNotZero, itemPath, "无掉落结果的 MinCount 和 MaxCount 都必须为 0。");
                    }
                    continue;
                }

                if (string.IsNullOrWhiteSpace(outcome.ResourceId))
                {
                    result.Add(ValidationIssueCode.DropResourceIdEmpty, $"{itemPath}.resourceId", "资源 ID 不能是空字符串；无掉落请使用 null。");
                    continue;
                }

                if (!knownResources.Contains(outcome.ResourceId))
                {
                    result.Add(ValidationIssueCode.DropResourceNotFound, $"{itemPath}.resourceId", $"资源 ID “{outcome.ResourceId}” 不存在。");
                }

                if (outcome.MinCount < 1)
                {
                    result.Add(ValidationIssueCode.DropMinCountTooSmall, $"{itemPath}.minCount", "有资源掉落时 MinCount 必须大于等于 1。");
                }

                if (outcome.MaxCount < outcome.MinCount)
                {
                    result.Add(ValidationIssueCode.DropMaxCountBelowMin, $"{itemPath}.maxCount", "MaxCount 不能小于 MinCount。");
                }
            }

            if (noDropCount > 1)
            {
                result.Add(ValidationIssueCode.DropNoDropMultiple, path, "每张掉落表最多只能有一个无掉落结果。");
            }

            if (Math.Abs(chanceSum - 1d) > ChanceSumTolerance)
            {
                result.Add(ValidationIssueCode.DropChanceSumNotOne, path,
                    $"掉落概率之和必须为 1，当前为 {chanceSum.ToString("0.####", CultureInfo.InvariantCulture)}。");
            }

            return result;
        }
    }
}