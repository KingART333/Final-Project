
using UnityEngine;

namespace Assets._Project.Develop.Runtime.Configs.Gameplay
{
    [CreateAssetMenu(
        fileName = "HitEffectConfig",
        menuName = "Configs/Gameplay/Hit Effect")]
    public class HitEffectConfig : ScriptableObject
    {
        [field: SerializeField]
        public GameObject HitPrefab { get; private set; }
    }
}
