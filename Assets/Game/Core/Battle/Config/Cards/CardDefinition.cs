
using System;
using System.Collections.Generic;

namespace Game.Battle
{
    [Serializable]
    public class CardDefinition
    {
        public string Id;
        public string DisplayName;
        public CardType CardType;//Á½¸ö¹öÄ¾
        public ElementType Element;
        public string Description;

        public List<StatModifierDefinition> Modifiers = new List<StatModifierDefinition>();
    }
}
