
using System;
using System.Collections.Generic;

namespace Game.Battle
{
    [Serializable]
    public sealed class MachineBeastEntry
    {
        public string Id;
        public string DisplayName;
        public MachineBeastCategory Category;
        public float MaxHp;
        public float MoveSpeed;
        public float DefenseDamage;
        public float AttackDelay;
        public float AttackInterval;
        public int XpReward;

        public bool HasWeakness;
        public ElementType WeaknessElement;
        public bool HasResistance;
        public ElementType ResistanceElement;

        public string TraitId;
        public List<DropOutcome> DropTable = new List<DropOutcome>();

        public MachineBeastDefinition ToDefinition()
        {

            ElementType? convertedWeaknessElement = HasWeakness ? WeaknessElement :null;
            ElementType? convertedResistanceElement = HasResistance ? ResistanceElement : null;


            var convertedDrops = new List<DropOutcome>();

            if (DropTable != null)
            {
                foreach(DropOutcome drop in DropTable)//大概1-3种掉落物，时间复杂O(1)
                {
                    if (drop == null) continue;

                    convertedDrops.Add(new DropOutcome
                    {
                        ResourceId = string.IsNullOrWhiteSpace(drop.ResourceId) ? null : drop.ResourceId,
                        Chance = drop.Chance,
                        MinCount = drop.MinCount,
                        MaxCount = drop.MaxCount
                    });
                }
            }

            return new MachineBeastDefinition
            {
                Id = Id,
                DisplayName = DisplayName,
                Category = Category,
                MaxHp = MaxHp,
                MoveSpeed = MoveSpeed,
                DefenseDamage = DefenseDamage,
                AttackDelay = AttackDelay,
                AttackInterval = AttackInterval,
                XpReward = XpReward,
                WeaknessElement = convertedWeaknessElement,
                ResistanceElement = convertedResistanceElement,
                TraitId = string.IsNullOrEmpty(TraitId) ? null : TraitId,
                DropTable = convertedDrops
            };
        }

    }
}
