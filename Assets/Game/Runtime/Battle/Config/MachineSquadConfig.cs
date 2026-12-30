
using UnityEngine;

namespace Game.Battle
{
    [CreateAssetMenu(menuName ="Demo2/Battle/Machine Squad",fileName ="SQUAD_New")]
    public class MachineSquadConfig : ScriptableObject//机械怪小队配置
    {
        [SerializeField] private string _squadId;
        [SerializeField] private Vector2[] _formationPoints;
        [SerializeField] private string[] _memberEnemyIds;//member翻译为小队成员

        public string SquadId => _squadId;
        public Vector2[] FormationPoints => _formationPoints;
        public string[] MemberEnemyIds => _memberEnemyIds;
    }
}
