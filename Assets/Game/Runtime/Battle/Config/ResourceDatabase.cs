
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle
{
    [CreateAssetMenu(menuName = "Demo2/Battle/Resource Database", fileName = "ResourceDatabase")]
    public sealed class ResourceDatabase : ScriptableObject
    {
        [SerializeField] private List<ResourceDefinition> _resources = new List<ResourceDefinition>();

        public IReadOnlyList<ResourceDefinition> Resources => _resources;//只读集合

        public bool TryGetResource(string resourceId, out ResourceDefinition resource)
        {
            // 与 MachineSquadDatabase.TryGetConfig 同样的写法：
            if (string.IsNullOrWhiteSpace(resourceId))
            {
                resource = null;
                return false;
            }

            foreach(var item in _resources)
            {
                if (item == null) continue;

                if(string.Equals(item.Id, resourceId, StringComparison.Ordinal))
                {
                    resource = item;
                    return true;
                }
                
            }

            resource = null;
            return false;
        }
    }
}
