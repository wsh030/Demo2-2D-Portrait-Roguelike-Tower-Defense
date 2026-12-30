using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.UI;
using System.Linq;

namespace Game.Battle
{
    public class CardChoiceView : MonoBehaviour
    {
        [SerializeField] private List<CardView> _cardViews;
        [SerializeField] private Button _rerollButton;
        [SerializeField] private Button _skipButton;
        private CardDatabase _cardDatabase;

        public event Action<int> ChoiceRequested;
        public event Action RerollRequested;
        public event Action SkipRequested;
        
        public void Initialize(CardDatabase cardDatabase)
        {
            if (cardDatabase == null) throw new ArgumentNullException(nameof(cardDatabase));
            if(_cardViews==null||_cardViews.Count==0) throw new InvalidOperationException("CardChoiceView 没有配置卡牌视图列表。");
            if(_rerollButton==null||_skipButton==null) throw new InvalidOperationException("CardChoiceView 没有配置重抽或跳过按钮。");
            foreach (CardView cardView in _cardViews)
            {
                if (cardView == null) throw new InvalidOperationException("CardChoiceView 的卡牌视图列表里有空项。");
            }

            _cardDatabase = cardDatabase;
            //按键绑定方法。
            _rerollButton.onClick.AddListener(HandleRerollClicked);
            _skipButton.onClick.AddListener(HandleSkipClicked);

            gameObject.SetActive(false);//初始时为关闭状态

        }

        private void OnEnable()
        {
            foreach(var cardView in _cardViews)
            {
                cardView.Clicked += HandleCardClicked;
            }
        }
        private void OnDisable()
        {
            foreach (var cardView in _cardViews)
            {
                cardView.Clicked -= HandleCardClicked;
            }
        }


        // 一次性事实：出生就创建，死亡就移除,大炮开火
        public void ApplyFacts(IReadOnlyList<BattleFact> facts)
        {
            foreach (BattleFact fact in facts)
            {
                if (fact is CardOffersPresented presented)
                    DrawCardWindow(presented);
                else if (fact is CardOffersRerolled rerolled)
                    RerolledUIChange(rerolled);
                else if (fact is CardOfferSkipped)
                    SkippedUIChange();
                else if (fact is CardChosen)
                    CardChosenUIChange();
            }

        }



        private void DrawCardWindow(CardOffersPresented presented)
        {
            string[] cardIds = presented.CardIds;
            ShowOffers(cardIds,true);
        }

        private void RerolledUIChange(CardOffersRerolled rerolled)
        {
            string[] cardIds = rerolled.CardIds;
            ShowOffers(cardIds,false);
        }


        private void SkippedUIChange()
        {
            HideWindow();
        }

        private void CardChosenUIChange()
        {
            HideWindow();
        }

        private void ShowOffers(string[] cardIds, bool canReroll)
        {
            //UI 激活
            if (!gameObject.activeSelf) gameObject.SetActive(true);

            if (cardIds.Length > _cardViews.Count) throw new InvalidOperationException("候选卡数量超过了已配置的 CardView 数量。");
            //卡信息：位置（0，1，2），应用哪张卡数据
            for (int i = 0; i < _cardViews.Count; i++)
            {
                CardView cardView = _cardViews[i];
                if (i >= cardIds.Length)
                {
                    cardView.gameObject.SetActive(false);
                    continue;
                }
                string cardId = cardIds[i];
                cardView.gameObject.SetActive(true);
                if (!_cardDatabase.TryGetCard(cardId, out CardDefinition card))
                    throw new InvalidOperationException($"CardDatabase 找不到卡牌：{cardId}");

                cardView.Bind(i, card);
            }

            _rerollButton.interactable = canReroll;
            _skipButton.interactable = true;
        }
        private void HideWindow()
        {
            //关闭窗口
            if (gameObject.activeSelf) gameObject.SetActive(false);
        }


        //绑定按键—— 广播消息函数
        //按下选择的卡
        private void HandleCardClicked(int offerIndex)
        {
            ChoiceRequested?.Invoke(offerIndex);
        }
        //按下重掷
        private void HandleRerollClicked()
        {
            RerollRequested?.Invoke();
        }
        //按下跳过
        private void HandleSkipClicked()
        {
            SkipRequested?.Invoke();
        }

    }
}
