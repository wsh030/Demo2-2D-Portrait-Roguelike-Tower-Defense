using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle
{
    [CreateAssetMenu(menuName = "Demo2/Battle/Skill Database", fileName = "SkillDatabase")]
    public class SkillDatabase : ScriptableObject
    {
        [SerializeField] private List<SkillDefinition> _skills = new List<SkillDefinition>();
        public IReadOnlyList<SkillDefinition> Skills => _skills;

        public bool TryGetSkill(string skillId,out SkillDefinition skill)
        {
            foreach(SkillDefinition item in _skills)
            {
                if (item == null) continue;
                if(string.Equals(item.Id, skillId, StringComparison.Ordinal))
                {
                    skill = item;
                    return true;
                }

            }

            skill = null;
            return false;
        }

    }
}
