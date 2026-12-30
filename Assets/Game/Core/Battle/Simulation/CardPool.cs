
using System;
using System.Collections.Generic;
namespace Game.Battle
{
    public sealed class CardPool//写入Runtime
    {
        private readonly CardDefinition[] _cards;

        public IReadOnlyList<CardDefinition> Cards => _cards;

        public CardPool(IReadOnlyList<CardDefinition> cards)
        {
            if (cards == null) throw new ArgumentNullException(nameof(cards));

            _cards = new CardDefinition[cards.Count];
            for (int i = 0; i < cards.Count; i++) _cards[i] = cards[i];
        }

        public List<CardDefinition> Draw(int count ,Random random)
        {
            if (random == null) throw new ArgumentNullException(nameof(random));

            if (count < 0 || count > _cards.Length) throw new ArgumentOutOfRangeException(nameof(count));//游戏设计三选一

            var shuffled = new List<CardDefinition>(_cards);//洗牌，复制一份卡池

            for(int i = 0; i < count; i++)
            {
                int j = random.Next(i, shuffled.Count);//整数[i,shuffled.Count)

                CardDefinition temp = shuffled[i];
                shuffled[i] = shuffled[j];
                shuffled[j] = temp;
            }

            return shuffled.GetRange(0, count);//抽前count张洗出来的牌。
        }
    }

}
