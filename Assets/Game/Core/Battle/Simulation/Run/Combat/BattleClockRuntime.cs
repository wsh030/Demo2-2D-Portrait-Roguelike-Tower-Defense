namespace Game.Battle
{
    public sealed class BattleClockRuntime
    {
        public float ElapsedTime { get; private set; }//距离开局过去多久

        public void Advance(float deltaTime)
        {
            ElapsedTime += deltaTime;
        }
    }
}