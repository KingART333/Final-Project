using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Entities
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Entities/NewEnemyConfig", fileName = "EnemyConfig")]
    public class EnemyConfig : EntityConfig
    {
        [field: SerializeField]
        public string PrefabPath { get; private set; } = "Entities/Enemy";

        [field: SerializeField, Min(0)]
        public float MoveSpeed { get; private set; } = 5;

        [field: SerializeField, Min(0)]
        public float RotationSpeed { get; private set; } = 360;

        [field: SerializeField, Min(0)]
        public float MaxHealth { get; private set; } = 100;

        [field: SerializeField, Min(0)]
        public float ExplosionDistance { get; private set; } = 2;

        [field: SerializeField, Min(0)]
        public float BuildingDamage { get; private set; } = 20;

        [field: SerializeField, Min(0)]
        public float DeathProcessTime { get; private set; } = 2;
    }
}