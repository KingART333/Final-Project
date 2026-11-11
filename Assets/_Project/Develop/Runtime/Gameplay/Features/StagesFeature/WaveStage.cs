using Assets._Project.Develop.Runtime.Configs.Gameplay.Stages;
using Assets._Project.Develop.Runtime.Gameplay.EntitiesCore;
using Assets._Project.Develop.Runtime.Gameplay.Features.Building;
using Assets._Project.Develop.Runtime.Gameplay.Features.Enemies;
using Assets._Project.Develop.Runtime.Utilities.Reactive;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.StagesFeature
{
    public class WaveStage : IStage
    {
        private readonly WaveStageConfig _config;

        private readonly EnemiesFactory _enemiesFactory;
        private readonly EntitiesLifeContext _entitiesLifeContext;
        private readonly BuildingHolderService _buildingHolderService;

        private readonly ReactiveEvent _completed = new();

        private readonly Dictionary<Entity, IDisposable> _aliveEnemiesToRemoveReason = new();

        private bool _inProcess;
        private int _spawnedEnemiesCount;
        private float _timeToNextSpawn;

        public WaveStage(
            WaveStageConfig config,
            EnemiesFactory enemiesFactory,
            EntitiesLifeContext entitiesLifeContext,
            BuildingHolderService buildingHolderService)
        {
            _config = config;
            _enemiesFactory = enemiesFactory;
            _entitiesLifeContext = entitiesLifeContext;
            _buildingHolderService = buildingHolderService;
        }

        public IReadOnlyEvent Completed => _completed;

        public void Start()
        {
            if (_inProcess)
                throw new InvalidOperationException("Stage is already in process.");

            _spawnedEnemiesCount = 0;
            _timeToNextSpawn = 0f;

            _inProcess = true;
        }

        public void Update(float deltaTime)
        {
            if (_inProcess == false)
                return;

            if (_buildingHolderService.Building == null)
                return;

            if (_spawnedEnemiesCount < _config.EnemiesCount)
            {
                _timeToNextSpawn -= deltaTime;

                if (_timeToNextSpawn <= 0f)
                {
                    SpawnEnemy();

                    _spawnedEnemiesCount++;
                    _timeToNextSpawn = _config.SpawnInterval;
                }

                return;
            }

            if (_aliveEnemiesToRemoveReason.Count == 0)
                ProcessEnd();
        }

        private void ProcessEnd()
        {
            _inProcess = false;
            _completed.Invoke();
        }

        public void Cleanup()
        {
            foreach (KeyValuePair<Entity, IDisposable> item in _aliveEnemiesToRemoveReason)
            {
                item.Value.Dispose();
                _entitiesLifeContext.Release(item.Key);
            }

            _aliveEnemiesToRemoveReason.Clear();

            _inProcess = false;
        }

        public void Dispose()
        {
            foreach (KeyValuePair<Entity, IDisposable> item in _aliveEnemiesToRemoveReason)
                item.Value.Dispose();

            _aliveEnemiesToRemoveReason.Clear();

            _inProcess = false;
        }

        private void SpawnEnemy()
        {
            Vector3 buildingPosition = _buildingHolderService.Building.Transform.position;

            float angle = UnityEngine.Random.Range(0f, 360f) * Mathf.Deg2Rad;

            Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * _config.SpawnDistanceFromBuilding;

            Entity spawnedEnemy = _enemiesFactory.Create(buildingPosition + offset, _config.EnemyConfig);

            IDisposable removeReason = spawnedEnemy.IsDead.Subscribe((oldValue, isDead) =>
            {
                if (isDead)
                {
                    IDisposable disposable = _aliveEnemiesToRemoveReason[spawnedEnemy];
                    disposable.Dispose();
                    _aliveEnemiesToRemoveReason.Remove(spawnedEnemy);
                }
            });

            _aliveEnemiesToRemoveReason.Add(spawnedEnemy, removeReason);
        }
    }
}
