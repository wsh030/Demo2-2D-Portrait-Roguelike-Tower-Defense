

using UnityEngine;

namespace Game.Battle
{
    [CreateAssetMenu(menuName ="Demo2/Battle/Cannon Config",fileName ="CannonConfig")]
    public class CannonConfigAsset : ScriptableObject
    {
        [SerializeField] private CannonConfig _config = new CannonConfig();

        public CannonConfig Config { get { return _config; } }//=>
    }
}
