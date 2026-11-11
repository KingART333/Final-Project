using Assets._Project.Develop.Runtime.Configs.Gameplay.Entities;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Stages
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Stages/NewWaveStage", fileName = "WaveStageConfig")]
    public class WaveStageConfig : StageConfig
    {
        [SerializeField, Min(1)] private int _enemiesCount = 5;

        [SerializeField, Min(0)] private float _spawnInterval = 1;

        [SerializeField, Min(0)] private float _spawnDistanceFromBuilding = 10;

        [SerializeField] private EnemyConfig _enemyConfig;

        public int EnemiesCount => _enemiesCount;

        public float SpawnInterval => _spawnInterval;

        public float SpawnDistanceFromBuilding => _spawnDistanceFromBuilding;

        public EnemyConfig EnemyConfig => _enemyConfig;
    }
}