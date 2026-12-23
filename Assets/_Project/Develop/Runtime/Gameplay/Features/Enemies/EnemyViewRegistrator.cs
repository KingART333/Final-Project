using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Enemies
{
    public class EnemyViewRegistrator : MonoEntityResgistrator
    {
        private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int DieHash = Animator.StringToHash("Die");

        [SerializeField] private Animator _animator;

        [SerializeField] private GameObject _buildingHitEffect;
        [SerializeField] private Vector3 _effectOffset = new Vector3(0f, 1f, 0f);

        private readonly List<IDisposable> _subscriptions = new();
        private Entity _entity;

        public override void Register(Entity entity)
        {
            _entity = entity;

            if (_animator == null)
                _animator = GetComponentInChildren<Animator>();

            _subscriptions.Add(entity.IsMoving.Subscribe((_, value) => _animator.SetBool(IsMovingHash, value)));
            _subscriptions.Add(entity.TakeDamageEvent.Subscribe(OnDamaged));
            _subscriptions.Add(entity.IsDead.Subscribe(OnDeadChanged));

            _subscriptions.Add(entity.IsExploded.Subscribe(OnExplodedChanged));
        }

        private void OnDamaged(float damage)
        {
            if (_entity.IsDead.Value)
                return;

            _animator.SetTrigger(HitHash);
        }

        private void OnDeadChanged(bool oldValue, bool isDead)
        {
            if (isDead)
                _animator.SetTrigger(DieHash);
        }

        private void OnExplodedChanged(bool oldValue, bool isExploded)
        {
            if (isExploded == false || _buildingHitEffect == null)
                return;

            GameObject effect = Instantiate(
                _buildingHitEffect,
                transform.position + _effectOffset,
                Quaternion.identity);

            Destroy(effect, 3f);
        }

        private void OnDestroy()
        {
            foreach (IDisposable subscription in _subscriptions)
                subscription.Dispose();

            _subscriptions.Clear();
        }
    }
}