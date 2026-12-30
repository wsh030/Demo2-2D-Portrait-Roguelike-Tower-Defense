using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace Game.Battle
{
    public class CannonView : MonoBehaviour
    {
        [SerializeField] private Transform _pivot;
        [SerializeField] private Transform _turret;//炮塔
        [SerializeField] private Transform _muzzle;//炮口
        [SerializeField] private Transform _barrel;//炮管
        [SerializeField] private LineRenderer _tracer;//追踪器（轨迹）
        //LineRenderer:Unity提供，按一串点连成线

        [Header("开炮")]
        [SerializeField] private float _recoilDistance = 0.12f;//后坐力距离
        [SerializeField] private float _recoilDuration = 0.1f;//后坐力持续时间
        [SerializeField] private float _tracerDuration = 0.06f;//弹道持续时间

        private Vector2 _barrelBaseLocalPosition;//炮塔相对底座坐标
        private float _recoilRemaining;//剩余后坐力显示时间
        private float _tracerRemaining;//剩余弹道显示时间

        private float _turretInitialAngle = 90;

        public void Initialize()
        {
            if(_pivot == null || _turret == null || _barrel==null||_muzzle == null || _tracer == null)
            {
                throw new InvalidOperationException("Cannon未在Inspector中完整设置组件引用。");
            }

            _barrelBaseLocalPosition = _barrel.localPosition;

            _tracer.useWorldSpace = true;
            _tracer.enabled = false;
        }

        //接受怪坐标，转向与开火。
        public void PlayFire(Vector3 targetWorldPosition)
        {
            Vector2 direction = targetWorldPosition - _pivot.position;

            if (direction.sqrMagnitude > 0.00001f)//向量长度的平方,此处即判断两者不是贴着的情况
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;//v（x,y）与正X轴夹角，且从弧度转为度
                _pivot.rotation = Quaternion.Euler(0f, 0f, angle-_turretInitialAngle);//绕Z轴旋转angle度
            }
            //炮管复位
            _barrel.localPosition = _barrelBaseLocalPosition;

            _tracer.SetPosition(0, _muzzle.position);
            _tracer.SetPosition(1, targetWorldPosition);

            _tracerRemaining = _tracerDuration;
            _tracer.enabled = _tracerDuration > 0f;

            _recoilRemaining = _recoilDuration;
        }

        private void Update()
        {
            UpdateTracer();
            UpdateRecoil();
        }

        //冷却期
        private void UpdateTracer()
        {
            if (_tracerRemaining <= 0f) return;

            _tracerRemaining -= Time.deltaTime;

            if (_tracerRemaining <= 0f)
            {
                _tracerRemaining = 0f;
                _tracer.enabled = false;
            }
        }

        private void UpdateRecoil()
        {
            if (_recoilRemaining <= 0f) return;

            _recoilRemaining -= Time.deltaTime;

            if (_recoilRemaining <= 0f)
            {
                _recoilRemaining = 0f;
                _barrel.localPosition = _barrelBaseLocalPosition;
                return;
            }

            //冷却期
            //无冷却，取0，有冷却，progress由1降到0
            float progress = _recoilDuration > 0f ? _recoilRemaining / _recoilDuration : 0f;

            _barrel.localPosition = _barrelBaseLocalPosition + Vector2.down * (_recoilDistance * progress);

        }
    }
}
