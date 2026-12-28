
using System;

namespace Game.Battle
{
    public sealed class EnemyRuntime //定义一个游戏运行时候活着的敌人
    {
        public int InstanceId { get; }//只读
        public MachineBeastDefinition Definition { get; }
        public Float2 Position { get; private set; }
        public float Hp { get; private set; }
        public bool IsDead => Hp <= 0f;
        public bool IsAtDefenseLine { get; private set; }
        
        private float _attackRemaining;//攻击防线剩余冷却

        public EnemyRuntime(int instanceId,MachineBeastDefinition definition,Float2 position)
        {
            InstanceId = instanceId;
            Definition = definition;
            Position = position;
            Hp = definition.MaxHp;
        }
        

        //移动
        public void UpdateMovement(float defenseLineY,float deltaTime)
        {
            if (IsAtDefenseLine || !(deltaTime >0f)) return;//在防线处或时间不大于0，不可移动

            float distance = Position.Y - defenseLineY;//与防线的此刻距离

            if (distance <= 0f)
            {
                //Position = new Float2(Position.X, defenseLineY);//外因（爆炸冲击波）若击退敌人越过防线，则处理为移置防线处。
                //IsAtDefenseLine = true;
                ReachDefenseLine(defenseLineY);
                return;
            }

            float step = Definition.MoveSpeed * deltaTime;


            //移动
            if (step >= distance)
            {
                ReachDefenseLine(defenseLineY);
            }
            else
            {
                Position = new Float2(Position.X, Position.Y - step);
            }
        }

        //受伤
        public void TakeDamage(float amount)
        {
            if (IsDead || amount <= 0f) return;

            Hp = Math.Max(0f, Hp - amount);
        }

        //到达防线
        private void ReachDefenseLine(float defenseLineY)
        {
            Position = new Float2(Position.X, defenseLineY);
            IsAtDefenseLine = true;
            _attackRemaining = Definition.AttackDelay;
        }

        //此帧攻击判定
        public bool UpdateDefenseAttack(float deltaTime)
        {
            if (!IsAtDefenseLine || IsDead) return false;

            _attackRemaining -= deltaTime;

            if (_attackRemaining > 0f) return false;

            _attackRemaining = Definition.AttackInterval;
            return true;
        }
    }
}
