


using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle
{
    [CreateAssetMenu(menuName ="Demo2/Battle/Machine Squad Database",fileName ="MachineSquadDatabase")]
    public sealed class MachineSquadDatabase : ScriptableObject//squadId -> MachineSquadConfig
    {
        [SerializeField] private List<MachineSquadConfig> _squads = new List<MachineSquadConfig>();
        public IReadOnlyList<MachineSquadConfig> Squads => _squads;

        public bool TryGetConfig(string squadId,out MachineSquadConfig config)
        {
            if (string.IsNullOrWhiteSpace(squadId)) //IsNullOrEmpty ->this 只有空格也不算
            {
                config = null;
                return false;
            } 

            foreach(var squad in Squads)
            {
                if (squad == null) continue;

                if (string.Equals(squad.SquadId, squadId, StringComparison.Ordinal))
                {
                    config = squad;
                    return true;
                }
                //StringComparison.Ordinal?按 UTF-16 码元逐个比较
            }


            config = null;
            return false;
        }
    }
}
