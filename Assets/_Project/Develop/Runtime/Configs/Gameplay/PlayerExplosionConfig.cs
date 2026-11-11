using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/NewPlayerExplosionConfig", fileName = "PlayerExplosionConfig")]
    public class PlayerExplosionConfig : ScriptableObject
    {
        [SerializeField, Min(0)] private float _radius = 5;

        [SerializeField, Min(0)] private float _damage = 50;

        public float Radius => _radius;

        public float Damage => _damage;
    }
}