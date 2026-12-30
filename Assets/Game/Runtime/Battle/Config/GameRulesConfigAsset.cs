
using UnityEngine;

namespace Game.Battle
{
    [CreateAssetMenu(menuName ="Demo2/Battle/Game Rules Config",fileName ="GameRulesConfig")]
    public class GameRulesConfigAsset : ScriptableObject
    {
        [SerializeField] private GameRulesConfig _config = new GameRulesConfig();

        public GameRulesConfig Config => _config;
    }
}
