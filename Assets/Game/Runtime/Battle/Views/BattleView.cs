using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Battle
{
    public class BattleView : MonoBehaviour
    {
        [SerializeField] private List<EnemyView> _enemyPrefabs;//能否初始化时候自动获取？
        [SerializeField] private Transform _enemyRoot;
        [SerializeField] private CannonView _cannonView;
        [SerializeField] private DamageNumbersView _damageNumbersView;

        private readonly Dictionary<int, EnemyView> _enemyViews = new Dictionary<int, EnemyView>();

        //初始
        public void Initialize()
        {
            if (_enemyPrefabs == null)
                throw new InvalidOperationException("BattleView 没有设置 EnemyPrefab。");

            if (_enemyRoot == null)
                throw new InvalidOperationException("BattleView 没有设置 EnemyRoot。");

            if (_cannonView == null)
                throw new InvalidOperationException("BattleView 没有配置 CannonView。");

            if (_damageNumbersView == null)
                throw new InvalidOperationException("BattleView 没有配置 DamageNumbersView。");

            _cannonView.Initialize();
            _damageNumbersView.Initialize();
        }

        // 一次性事实：出生就创建，死亡就移除,大炮开火
        public void ApplyFacts(IReadOnlyList<BattleFact> facts)
        {
            foreach (BattleFact fact in facts)
            {
                if (fact is EnemySpawned spawned)
                    CreateEnemy(spawned);
                else if (fact is EnemyDied died)
                    RemoveEnemy(died.InstanceId);
                else if (fact is SkillCast cast && cast.SkillId == "SKILL_PHYSICAL_BULLET")
                    _cannonView.PlayFire(ToWorld(cast.TargetPosition));
                else if (fact is EnemyDamaged damaged)
                    _damageNumbersView.Show(damaged);
            }

        }

        // 持续状态：每帧用模拟层的当前位置刷新视图，（使得表现层场景对象行走）
        public void SyncFromSnapshot(IReadOnlyList<EnemyRuntime> enemies)
        {
            foreach (EnemyRuntime enemy in enemies)
            {
                if (_enemyViews.TryGetValue(enemy.InstanceId, out EnemyView view))
                    view.SetWorldPosition(ToWorld(enemy.Position));
            }
        }

        //创建应该创建到对应的预制体，查DefinitionId，选一个相同DefinitionId的预制体
        private void CreateEnemy(EnemySpawned spawned)
        {
            if (_enemyViews.ContainsKey(spawned.InstanceId))
                return;

            EnemyView view = null;
            foreach(var enemyPrefab in _enemyPrefabs)
            {
                if (spawned.DefinitionId == enemyPrefab.DefinitionId)
                {
                    view = Instantiate(enemyPrefab, _enemyRoot);//深克隆，通常克隆预制体
                    view.Bind(spawned.InstanceId);
                    view.SetWorldPosition(ToWorld(spawned.Position));
                    break;
                }
                    
            }
            if (view == null) throw new InvalidOperationException($"缺少机械兽表现预制体：{spawned.DefinitionId}");


            _enemyViews.Add(spawned.InstanceId, view);
        }

        private void RemoveEnemy(int instanceId)
        {
            if (!_enemyViews.TryGetValue(instanceId, out EnemyView view))
                return;

            _enemyViews.Remove(instanceId);
            Destroy(view.gameObject);//可优化处——对象池。
        }

        private static Vector3 ToWorld(Float2 position)
        {
            return new Vector3(position.X, position.Y, 0f);
        }
    }
}
