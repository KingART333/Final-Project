using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.ApplyDamage;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.EnemyExplosion
{
    public class EnemySelfExplosionSystem : IInitializableSystem, IUpdatableSystem
    {
        private Entity _entity;

        public void OnInit(Entity entity)
        {
            _entity = entity;
        }

        public void OnUpdate(float deltaTime)
        {
            if (_entity.IsDead.Value || _entity.IsExploded.Value)
                return;

            Entity target = _entity.CurrentTarget.Value;

            if (target == null)
                return;

            Vector3 enemyPosition = _entity.Rigidbody.transform.position;
            Collider targetCollider = target.Transform.GetComponentInChildren<Collider>();

            Vector3 targetPosition = targetCollider != null
                ? targetCollider.ClosestPoint(enemyPosition)
                : target.Transform.position;

            Vector3 offset = targetPosition - enemyPosition;
            offset.y = 0f;

            if (offset.magnitude > _entity.ExplosionDistance.Value)
                return;

            if (target.HasComponent<TakeDamageRequest>())
            {
                target.TakeDamageRequest.Invoke(_entity.ExplosionDamage.Value);
            }

            _entity.IsExploded.Value = true;

            Debug.Log($"Enemy exploded! Damage: {_entity.ExplosionDamage.Value}");
        }
    }
}
