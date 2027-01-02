
using System;

namespace Game.Battle
{
    [Serializable]
    public class GameRulesConfig
    {
        public int CardsPerChoice;                // 每次升级提供的卡牌选项数量
        public int RerollsPerLevelUp;             // 每次升级可重掷（Reroll）的次数
        public float TwoStarHpThreshold;          // 二星血量阈值
        public float ThreeStarHpThreshold;        // 三星血量阈值
        public float WeaknessMultiplier;          // 命中弱点时的伤害倍率
        public float ResistanceMultiplier;        // 命中抗性时的伤害倍率
        public int CustomLevelMaxWaves;           // 自定义关卡最大波次数
        public int CustomLevelMaxGroupsPerWave;   // 单波最大小队（Group）数量
        public int CustomLevelMaxTotalEnemies;    // 自定义关卡总敌人数上限
    }
}
