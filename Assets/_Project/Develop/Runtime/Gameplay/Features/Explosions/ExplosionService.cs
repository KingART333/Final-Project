using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.TeamsFeature;
using Assets._Project.Develop.Runtime.Utilities;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Explosions
{
    public class ExplosionService
    {
        private readonly CollidersRegistryService _collidersRegistryService;

        private readonly Buffer<Collider> _colliders = new Buffer<Collider>(128);
        private readonly List<Entity> _processedEntities = new();

        public ExplosionService(CollidersRegistryService collidersRegistryService)
        {
            _collidersRegistryService = collidersRegistryService;
        }

        public int Explode(Vector3 position, float radius, float damage, Teams ownerTeam)
        {
            _processedEntities.Clear();

            _colliders.Count = Physics.OverlapSphereNonAlloc(
                position,
                radius,
                _colliders.Items,
                Layers.CharactersMask,
                QueryTriggerInteraction.Collide);

            int damagedCount = 0;

            for (int i = 0; i < _colliders.Count; i++)
            {
                Entity target = _collidersRegistryService.GetBy(_colliders.Items[i]);

                if (target == null || _processedEntities.Contains(target))
                    continue;

                _processedEntities.Add(target);

                if (target.TryGetTeam(out ReactiveVariable<Teams> targetTeam) && targetTeam.Value == ownerTeam)
                    continue;

                if (target.TryGetTakeDamageRequest(out ReactiveEvent<float> takeDamageRequest) == false)
                    continue;

                takeDamageRequest.Invoke(damage);
                damagedCount++;
            }

            return damagedCount;
        }
    }
}
