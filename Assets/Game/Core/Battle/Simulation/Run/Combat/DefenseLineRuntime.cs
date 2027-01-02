using System;

namespace Game.Battle
{
    public sealed class DefenseLineRuntime
    {
        public Float2 Position { get; }
        public float MaxHp { get; }
        public float Hp { get; private set; }
        public bool IsDestroyed => Hp <= 0f;

        public DefenseLineRuntime(DefenseLineSetup setup)
        {
            Position = setup.Position;
            MaxHp = setup.MaxHp;
            Hp = setup.MaxHp; // 开局满血；以后有非满血开局再扩展
        }

        public void ApplyDamage(float amount)
        {
            Hp = Math.Max(0f, Hp - amount);
        }
    }
}