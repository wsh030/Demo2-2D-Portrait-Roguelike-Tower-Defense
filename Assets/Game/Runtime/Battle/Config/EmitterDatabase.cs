using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle
{
    [CreateAssetMenu(menuName = "Demo2/Battle/Emitter Database", fileName = "EmitterDatabase")]
    public class EmitterDatabase : ScriptableObject
    {
        [SerializeField] private List<EmitterDefinition> _emitters = new List<EmitterDefinition>();

        public IReadOnlyList<EmitterDefinition> Emitters => _emitters;

        public bool TryGetEmitter(string emitterId, out EmitterDefinition emitter)
        {
            foreach (EmitterDefinition item in _emitters)
            {
                if (item == null) continue;

                if (string.Equals(item.Id, emitterId, StringComparison.Ordinal))
                {
                    emitter = item;
                    return true;
                }
            }

            emitter = null;
            return false;
        }
    }
}
