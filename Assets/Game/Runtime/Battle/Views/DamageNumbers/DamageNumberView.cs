
using TMPro;
using UnityEngine;

namespace Game.Battle
{
    public class DamageNumberView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;

        [SerializeField] private float _lifetime = 0.65f;//总寿命
        [SerializeField] private float _riseHeight = 0.55f;//上升距离
        [SerializeField] private float _popDuration = 0.14f;//弹出持续时间,比总寿命少，是_lifetime开头部分

        private Vector3 _origin;
        private Vector3 _baseScale;
        private Color _baseColor;
        private float _styleScale = 1f;//数字级别，普通、暴击的伤害级别不同
        private float _driftX;//X轴方向上的飘移{-1,1}
        private float _age;//数字活了多少秒了。
        private bool _playing;
        private bool _playPop;

        public void Show(string content,Color color,float styleScale,float driftX,bool playPop)
        {
            if (_text == null) throw new System.InvalidOperationException("DamageNumberView 没有设置 Text。");

            _text.text = content;
            _text.color = color;

            _origin = transform.position;
            _baseScale = transform.localScale;
            _baseColor = color;
            _styleScale = styleScale;
            _driftX = driftX;

            _age = 0f;
            _playing = true;
            _playPop = playPop;
            
        }

        private void Update()
        {
            if (!_playing) return;

            _age += Time.deltaTime;


            if (_age >= _lifetime)
            {
                Destroy(gameObject);
                return;
            }


            Apply(_age);
            
        }

        private void Apply(float age)
        {

            //规范时间，随时间从0增长到1。因为age随帧从0增加到最大，物体销毁。
            float normalizedTime = _lifetime > 0f ? Mathf.Clamp01(age / _lifetime) : 1f;//约束0-1区间，y=kx,x[0,1]

            float riseT = 1f - (1f - normalizedTime)*(1f - normalizedTime);//开口向下的抛物线，X轴交点(0,0)(2,0),x=1对称
            //上浮
            transform.position = _origin + Vector3.up * (_riseHeight * riseT) + Vector3.right * (_driftX*normalizedTime );
            //暴击则弹出
            float popScale = 1f;
            if (_playPop && _popDuration > 0f && age < _popDuration)
            {
                float popT = Mathf.Clamp01(age / _popDuration);//[0,过_popDuration秒后为1]
                popScale = EaseOutBack(popT);//出现时候0，快速超过1，然后回到1.
            }
            
            transform.localScale = _baseScale * (_styleScale * popScale);

            // 最后40%的生命周期淡出
            float fadeT = Mathf.InverseLerp(0.6f, 1f, normalizedTime);//返回插值，表示normalizedTime在a到b距离上的比例。

            Color color = _baseColor;
            color.a = _baseColor.a * (1f - fadeT);
            _text.color = color;

        }

        //缓动函数，三次公式。节点：x=0,y=0;x=0.5,y约1.09；x=1,y=1;
        private static float EaseOutBack(float x)
        {
            const float c1 = 1.70158f;
            const float c3 = c1 + 1f;

            float y = x - 1f;
            return 1f+c3 * y * y * y + c1 * y * y;
        }

    }
}
