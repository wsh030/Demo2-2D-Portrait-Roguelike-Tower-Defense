
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle
{
    [CreateAssetMenu(menuName = "Demo2/Battle/Card Database", fileName = "CardDatabase")]
    public class CardDatabase :ScriptableObject
    {
        [SerializeField] private List<CardDefinition> _cards = new List<CardDefinition>();

        public IReadOnlyList<CardDefinition> Cards => _cards;

        public bool TryGetCard(string cardId,out CardDefinition card)
        {
            if (string.IsNullOrWhiteSpace(cardId))
            {
                card = null;
                return false;
            }
            foreach(var item in _cards)
            {
                if (item == null) continue;
                if (string.Equals(item.Id, cardId, StringComparison.Ordinal))
                {
                    card = item;
                    return true;
                }
            }

            card = null;
            return false;
        }
    }
}
