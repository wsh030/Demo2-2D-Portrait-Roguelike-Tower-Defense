
using System;
using System.Globalization;
using UnityEngine;

namespace Game.Battle
{
    public class DamageNumbersView : MonoBehaviour
    {
        [SerializeField] private DamageNumberView _numberPrefab;
        [SerializeField] private Transform _numberRoot;

        [SerializeField] private float _spawnHeight = 0.35f;
        [SerializeField] private float _horizontalSpread = 0.22f;//横向分布区范围

        private int _nextSerial;//下一个序列号

        public void Initialize()
        {
            if (_numberPrefab == null)
                throw new InvalidOperationException(
                    "DamageNumbersView 没有设置 NumberPrefab。");

            if (_numberRoot == null)
                throw new InvalidOperationException(
                    "DamageNumbersView 没有设置 NumberRoot。");
        }

        public void Show(EnemyDamaged damaged)
        {
            DamageNumberView view = Instantiate(_numberPrefab, _numberRoot);

            // 用序列乘以黄金分割比例，得到比较分散的横向偏移。//准随机
            float phase = Mathf.Repeat(_nextSerial * 0.61803399f, 1f);//取模运算符，即取小数部分。[0,1]
            _nextSerial++;

            float offsetX = Mathf.Lerp( -_horizontalSpread, _horizontalSpread, phase);//a+(b-a)*c

            Vector3 origin = new Vector3(
                damaged.Position.X + offsetX,
                damaged.Position.Y + _spawnHeight,
                -0.2f);//Z轴更靠近相机，渲染精灵可用Order in Layer代替

            view.transform.position = origin;

            string content = damaged.Amount.ToString(
                "0.#",
                CultureInfo.InvariantCulture);//C# 的数字自定义格式字符串，# 表示这一位有数字才显示，没有就不显示。"15.0"就不带小数位了
            //CultureInfo.InvariantCulture，与地区无关的固定格式
            ResolveStyle(damaged, out Color color, out float styleScale,out bool playPop);

            view.Show(content, color, styleScale, offsetX * 0.6f,playPop);
        }

        //按元素分颜色，克制分大小
        private static void ResolveStyle(
            EnemyDamaged damaged,
            out Color color,
            out float styleScale,
            out bool playPop)
        {
            //暴击先这么处理，直接返回,后期伤害数字＋暴击图标+更大尺寸共同表示暴击。
            if (damaged.IsCritical)
            {
                color = new Color32(255, 212, 59, 255); // #FFD43B，暴击金
                styleScale = 1.45f;
                playPop = true;
                return;
            }
            //元素分颜色
            switch (damaged.Element)
            {
                case ElementType.Physical:
                    color = new Color32(232, 217, 176, 255);// 物理：暖钢银
                    break;
                case ElementType.Ice:
                    color = new Color32(127, 227, 255, 255); // 冰：冰青
                    break;
                case ElementType.Fire:
                    color = new Color32(255, 122, 69, 255);// 火：橙红
                    break;
                case ElementType.Lightning:
                    color = new Color32(197, 155, 255, 255);// 雷：电光紫
                    break;
                default:
                    color = new Color32(244, 240, 222, 255);  //默认
                    break;

            }
            //克制抵抗分大小,且变颜色明暗

            switch (damaged.Matchup)
            {
                case DamageMatchup.Neutral:
                    styleScale = 1f;
                    break;
                case DamageMatchup.Weakness:
                    styleScale = 1.2f;
                    color = Color.Lerp(color, Color.white, 0.2f);
                    break;
                case DamageMatchup.Resistance:
                    styleScale = 0.8f;
                    color = Color.Lerp(color,new Color(0.36f, 0.38f, 0.45f, 1f),0.4f);
                    break;
                default:
                    styleScale = 1f;//默认
                    break;
            }
            playPop = false;
        }

    }
}
