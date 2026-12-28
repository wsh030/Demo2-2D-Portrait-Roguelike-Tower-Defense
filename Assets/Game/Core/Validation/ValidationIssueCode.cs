namespace Game.Validation
{
    public enum ValidationIssueCode
    {
        // µÙ¬‰±Ì
        DropTableMissing,
        DropOutcomeNull,
        DropChanceOutOfRange,
        DropChanceSumNotOne,
        DropNoDropMultiple,
        DropNoDropCountNotZero,
        DropResourceIdEmpty,
        DropResourceNotFound,
        DropMinCountTooSmall,
        DropMaxCountBelowMin,

        // πÿø®ƒ⁄»›
        UnsupportedSchemaVersion,
        LevelIdMissing,
        LevelIdDuplicate,
        DisplayNameMissing,
        WavesMissing,
        WaveNull,
        WaveGroupsMissing,
        WaveStartTimeInvalid,
        WaveStartTimeNegative,
        WaveStartTimeNotAscending,
        WaveGroupNull,
        GroupStartDelayInvalid,
        GroupStartDelayNegative,
        GroupSquadIdMissing,
        GroupSquadNotFound,
        SquadHasNoMembers,
        SquadMemberEnemyNotFound,
        BossMissingInLastWave,
        BossBeforeLastWave,
        CardPoolTooSmall,
        CardPoolCardIdMissing,
        CardPoolDuplicate,
        CardPoolCardNotFound,
        CustomLevelWaveLimitExceeded,
        CustomLevelGroupsPerWaveLimitExceeded,
        CustomLevelTotalEnemiesLimitExceeded,

        // Ω±¿¯≈‰÷√
        RewardLevelIdMissing,
        RewardLevelIdMismatch,
        RewardFirstClearCurrencyNegative,
        RewardRepeatClearCurrencyNegative,
        StarRewardsMissing,
        StarRewardNull,
        StarRewardTierInvalid,
        StarRewardTierDuplicate,
        StarRewardTierMissing,
        StarRewardCurrencyNegative
    }
}