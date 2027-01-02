using System.Collections.Generic;

namespace Game.Run
{
    public sealed class CardRuntime
    {
        public List<string> AcquiredCards = new List<string>();
        public List<string> CardOffers = new List<string>();
        public bool RerollUsed;
        public int PendingLevelUps;

        public void AddPendingLevelUps(int count)
        {
            if (count > 0) PendingLevelUps += count;
        }

        public void ConsumePendingLevelUp()
        {
            if (PendingLevelUps > 0) PendingLevelUps--;
        }

        public void SetOffers(IReadOnlyList<string> cardIds)
        {
            CardOffers.Clear();
            CardOffers.AddRange(cardIds); //等价于 foreach (var x in cardIds) list.Add(x)
        }

        //记录选择的卡
        public void RecordAcquired(string cardId)
        {
            AcquiredCards.Add(cardId);
        }

        public void ClearOffers()
        {
            CardOffers.Clear();
        }

        //刷新重选次数，标记筛子为未使用
        public void MarkRerollUsed()
        {
            RerollUsed = true;
        }

        //使用重掷
        public void ResetReroll()
        {
            RerollUsed = false;
        }
    }
}