

namespace Game.Battle
{
    public sealed class EnemySpawned :BattleFact//定义战斗事实：敌人已生成
    {
        public int InstanceId;//实例
        public string DefinitionId;//定义
        public Float2 Position;//位置
    }
}
