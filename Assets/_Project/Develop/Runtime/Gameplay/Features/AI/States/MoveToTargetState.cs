using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using Assets._Project.Develop.Runtime.Utilities.StateMachineCore;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.AI.States
{
    public class MoveToTargetState : State, IUpdatableState
    {
        private Entity _entity;
        private ReactiveVariable<Vector3> _movementDirection;
        private ReactiveVariable<Vector3> _rotationDirection;
        private ReactiveVariable<Entity> _currentTarget;

        public MoveToTargetState(Entity entity)
        {
            _entity = entity;
            _movementDirection = entity.MoveDirection;
            _rotationDirection = entity.RotationDirection;
            _currentTarget = entity.CurrentTarget;
        }

        public void Update(float deltaTime)
        {
            Entity target = _currentTarget.Value;

            if (target == null)
            {
                _movementDirection.Value = Vector3.zero;
                _rotationDirection.Value = Vector3.zero;
                return;
            }

            Vector3 direction =
                target.Transform.position -
                _entity.Rigidbody.transform.position;

            direction.y = 0f;
            direction.Normalize();

            _movementDirection.Value = direction;
            _rotationDirection.Value = direction;
        }

        public override void Exit()
        {
            base.Exit();

            _movementDirection.Value = Vector3.zero;
            _rotationDirection.Value = Vector3.zero;
        }
    }
}
