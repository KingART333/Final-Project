using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/NewMineConfig", fileName = "MineConfig")]
    public class MineConfig : ScriptableObject
    {
        [SerializeField, Min(0)] private int _goldPrice = 50;

        [SerializeField, Min(0)] private float _triggerRadius = 3;

        [SerializeField, Min(0)] private float _explosionRadius = 5;

        [SerializeField, Min(0)] private float _explosionDamage = 100;

        [SerializeField] private string _prefabPath = "Entities/Mine";

        public int GoldPrice => _goldPrice;

        public float TriggerRadius => _triggerRadius;

        public float ExplosionRadius => _explosionRadius;

        public float ExplosionDamage => _explosionDamage;

        public string PrefabPath => _prefabPath;
    }
}