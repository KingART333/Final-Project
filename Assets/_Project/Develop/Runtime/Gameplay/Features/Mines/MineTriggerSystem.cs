using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using Assets._Project.Develop.Runtime.Gameplay.Features.Explosions;
using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Utilities;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Mines
{
    public class MineTriggerSystem : IInitializableSystem, IUpdatableSystem
    {
        private readonly CollidersRegistryService _collidersRegistryService;
        private readonly ExplosionService _explosionService;

        private MineView _mineView;

        private ReactiveVariable<float> _triggerRadius;
        private ReactiveVariable<float> _explosionRadius;
        private ReactiveVariable<float> _explosionDamage;
        private ReactiveVariable<bool> _isTriggered;

        private Buffer<Collider> _contacts;
        private LayerMask _mask;

        private Transform _transform;

        public MineTriggerSystem(CollidersRegistryService collidersRegistryService, ExplosionService explosionService)
        {
            _collidersRegistryService = collidersRegistryService;
            _explosionService = explosionService;
        }

        public void OnInit(Entity entity)
        {
            _triggerRadius = entity.MineTriggerRadius;
            _explosionRadius = entity.MineExplosionRadius;
            _explosionDamage = entity.MineExplosionDamage;
            _isTriggered = entity.IsMineTriggered;

            _contacts = entity.ContactCollidersBuffer;
            _mask = entity.ContactsDetectingMask;

            _transform = entity.Transform;
            _mineView = _transform.GetComponent<MineView>();
        }

        public void OnUpdate(float deltaTime)
        {
            if (_isTriggered.Value)
                return;

            _contacts.Count = Physics.OverlapSphereNonAlloc(
                _transform.position,
                _triggerRadius.Value,
                _contacts.Items,
                _mask,
                QueryTriggerInteraction.Collide);

            for (int i = 0; i < _contacts.Count; i++)
            {
                Entity contactEntity = _collidersRegistryService.GetBy(_contacts.Items[i]);

                if (IsAliveEnemy(contactEntity) == false)
                    continue;

                _mineView.PlayExplosion();

                _explosionService.Explode(
                    _transform.position,
                    _explosionRadius.Value,
                    _explosionDamage.Value,
                    Teams.Building);

                _isTriggered.Value = true;

                Debug.Log("Mine exploded!");

                return;
            }
        }

        private bool IsAliveEnemy(Entity entity)
        {
            if (entity == null)
                return false;

            if (entity.TryGetTeam(out ReactiveVariable<Teams> team) == false || team.Value != Teams.Enemies)
                return false;

            if (entity.TryGetIsDead(out ReactiveVariable<bool> isDead) && isDead.Value)
                return false;

            return true;
        }
    }
}
