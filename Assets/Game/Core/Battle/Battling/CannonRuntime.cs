
namespace Game.Battle
{
    public sealed class CannonRuntime
    {
        public CannonConfig Config { get; }
        public Float2 Position { get; }
        public float CooldownRemaining { get; private set; }//´óÅÚÀäÈ´Ê£ÓàÊ±¼ä£¨<=¹¥»÷¼ä¸ô£©
        public bool IsReady => CooldownRemaining <= 0;
       

        public CannonRuntime(CannonConfig config,Float2 position)
        {
            Config = config;
            Position = position;
        }

        public void TickCooldown(float deltaTime)
        {
            
            
                CooldownRemaining -= deltaTime;
            
        }

        public void StartCooldown()//Ê¹ÓÃµØ·½£º¹¥»÷·¶Î§ÄÚ
        {
            CooldownRemaining = Config.AttackInterval;
        }


        
    }
}
