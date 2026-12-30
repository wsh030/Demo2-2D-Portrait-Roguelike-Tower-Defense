
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

namespace Game.Battle
{
    [CreateAssetMenu(menuName ="Demo2/Battle/Machine Beast Database",fileName ="MachineBeastDatabase")]
    public class MachineBeastDatabase : ScriptableObject
    {
        [SerializeField] private List<MachineBeastEntry> _entries = new List<MachineBeastEntry>();
        public IReadOnlyList<MachineBeastDefinition> GetMachineBeasts()
        {
            var MachineBeasts = new List<MachineBeastDefinition>(_entries.Count);
            foreach(MachineBeastEntry entry in _entries)
            {
                if (entry == null) continue;
                MachineBeasts.Add(entry.ToDefinition());
            }
            return MachineBeasts;
        }
        


        


        public bool TryGetMachineBeast(string machineBeastId,out MachineBeastDefinition machineBeast)
        {
            if (string.IsNullOrWhiteSpace(machineBeastId))
            {
                machineBeast = null;
                return false;
            }
            foreach(var entry in _entries)
            {
                if(entry==null) continue;
                if (string.Equals(entry.Id, machineBeastId, StringComparison.Ordinal))
                {
                    machineBeast = entry.ToDefinition();
                    return true;
                }

            }

            machineBeast = null;
            return false;
        }
        
    }
        
    
}
