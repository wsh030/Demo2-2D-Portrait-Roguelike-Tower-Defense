
using System;

namespace Game.Battle
{
    [Serializable]
    public class CardDefinition
    {
        public string Id;
        public string DisplayName;
        public CardType CardType;
        public ElementType Element;
        public string Description;

    }
}
