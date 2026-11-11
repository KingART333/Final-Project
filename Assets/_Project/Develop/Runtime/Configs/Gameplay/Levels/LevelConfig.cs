using Assets._Project.Develop.Runtime.Configs.Gameplay.Stages;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay.Levels
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Levels/NewLevelConfig", fileName = "LevelConfig")]
    public class LevelConfig : ScriptableObject
    {
        [SerializeField, Min(0)] private float _buildingHealth = 100;

        [SerializeField, Min(0)] private int _goldReward = 100;

        [SerializeField, Min(0)] private float _wavesRestTime = 3;

        [SerializeField] private List<StageConfig> _stageConfigs;

        public float BuildingHealth => _buildingHealth;

        public int GoldReward => _goldReward;

        public float WavesRestTime => _wavesRestTime;

        public IReadOnlyList<StageConfig> StageConfigs => _stageConfigs;
    }
}
