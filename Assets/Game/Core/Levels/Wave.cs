
using System;
using System.Collections.Generic;

namespace Game.Levels
{
    [Serializable]
    public class Wave//一波怪，分组出
    {
        public float StartTime;
        public List<WaveGroup> Groups=new List<WaveGroup>();//元素按StartDelay顺序排列，无需循环遍历找

    }
}
