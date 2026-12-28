

using System;

namespace Game.Levels
{
    [Serializable]
    public sealed class WaveGroup//密封类不可继承//一组怪，按怪物小队模板出。
    {
        public float StartDelay;// 相对本波开始时间的延迟，>= 0
        public string SquadId;//怪物小队
    }
    /*
     * 按我的理解，这个是说波次开始StartDelay秒后，出现机械兽Count只于SpawnPointId点位
     * 出现方式为每隔Interval出现一只。
     * 
     * 这不好，不符合我所想的出现形式
     * 应该是
     * 开始StartDelay秒后，在玩家相机外刷一组怪，然后怪走向玩家，从屏幕外进来。
     * 一组怪，同一时刻在屏幕外刷新，称为怪物小队，WaveGroup只需要知道“哦，我看看，要调用D队怪了
     * WaveGroup并不知道D队怪是啥，但它只需要调用就行了。
     *
     *所以WaveGroup的成员属性：StartDelay+小队配置（预制件）
     *MachineSquadConfig
     {
      阵型模板;//Vector2
      成员列表;//EnenyId[] 和阵型点位一一对应
      生成锚点；//整体生成，全部统一，比如在屏幕上方外搞个EmptyObject,以它为锚
      }
     *
     *不需要SpawnPointId这个出怪点位概念了
     */



}

