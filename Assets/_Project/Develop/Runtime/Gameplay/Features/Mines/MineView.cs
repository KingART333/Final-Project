using UnityEngine;

namespace Assets._Project.Develop.Runtime.Gameplay.Features.Mines
{
    public class MineView : MonoBehaviour
    {
        [SerializeField] private Transform _effect;

        private ParticleSystem[] _particles;
        private AudioSource[] _audioSources;

        private void Awake()
        {
            _particles = _effect.GetComponentsInChildren<ParticleSystem>();
            _audioSources = _effect.GetComponentsInChildren<AudioSource>();
        }

        public void PlayExplosion()
        {
            _effect.SetParent(null);

            float maxDuration = 0f;

            foreach (ParticleSystem particle in _particles)
            {
                particle.Play();

                var main = particle.main;

                float duration = main.duration +
                                 main.startLifetime.constantMax;

                maxDuration = Mathf.Max(maxDuration, duration);
            }

            foreach (AudioSource audioSource in _audioSources)
            {
                audioSource.Play();

                if (audioSource.clip != null)
                {
                    float audioDuration = audioSource.clip.length /
                                          Mathf.Max(audioSource.pitch, 0.01f);

                    maxDuration = Mathf.Max(maxDuration, audioDuration);
                }
            }

            Destroy(_effect.gameObject, maxDuration);
        }
    }
}