
using UnityEngine;

namespace Game.Battle
{
    public class EnemyView : MonoBehaviour//敌人表现脚本，挂预制体的
    {
        public int InstanceId { get; private set; }
        [Header("何种机械兽")]
        [SerializeField] public string DefinitionId;
        //模拟层敌人id（enemies集合的）与场景物体绑定。：
        public void Bind(int instanceId)
        {
            InstanceId = instanceId;
            gameObject.name = $"Enemy_{instanceId}";
        }

        public void SetWorldPosition(Vector3 position)
        {

            transform.position = position;
        }
    }
}
