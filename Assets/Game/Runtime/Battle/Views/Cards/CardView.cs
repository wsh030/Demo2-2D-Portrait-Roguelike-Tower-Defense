
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Game.Battle
{
    public class CardView : MonoBehaviour,IPointerDownHandler,IPointerUpHandler
    {
        [SerializeField] private Button _button;
        [SerializeField] private TMP_Text _cardName;
        [SerializeField] private TMP_Text _descriptionText;

        [SerializeField] private CanvasGroup _visualGroup;

        [Tooltip("点击透明度")]
        [SerializeField] private float _pressedAlpha = 0.75f;

        private int _offerIndex = -1;

        public event Action<int> Clicked;

        private void Awake()
        {
            if (_button == null) throw new InvalidOperationException("CardView未设置Button");

            _button.interactable = false;//不可交互
            _button.onClick.AddListener(HandleClick);//绑定方法
        }


        private void OnDestroy()
        {
            if(_button != null) _button.onClick.RemoveListener(HandleClick);//销毁时解绑按钮方法
        }
        

        //图片靠路径？
        public void Bind(int offerIndex,CardDefinition card)
        {
            if (card == null) throw new ArgumentNullException(nameof(card));

            _offerIndex = offerIndex;

            _cardName.text = card.DisplayName;
            _descriptionText.text = card.Description;

            _button.interactable = true;//可交互
        }



        private void HandleClick()
        {
            if (_offerIndex < 0) return;

            Clicked?.Invoke(_offerIndex);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _visualGroup.alpha = _pressedAlpha;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _visualGroup.alpha = 1f;
        }
    }
}
