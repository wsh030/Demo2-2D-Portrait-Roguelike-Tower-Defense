using UnityEngine;

namespace Game.Battle
{
    public sealed class CannonAttackRangeGizmo : MonoBehaviour
    {
        [SerializeField] private CannonConfigAsset _cannonConfig;
        [SerializeField] private Color _lineColor = new Color(1f, 0.85f, 0.2f, 1f);



        private void OnDrawGizmosSelected()
        {
            if (_cannonConfig == null)
                return;

            float radius = _cannonConfig.Config.AttackRange;

            if (radius <= 0f)
                return;

            Gizmos.color = _lineColor;
            Gizmos.DrawWireSphere(transform.position, radius);
        }
    }
}