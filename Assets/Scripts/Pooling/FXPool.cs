using Core;
using Events;
using Gameplay.FX;
using UnityEngine;

namespace Pooling
{
    public sealed class FXPool : MonoBehaviour
    {
        private ParticleController _particlePrefab;

        private ObjectPool<ParticleController> _pool;
        private const int ParticleInitialSize = 30;

        /*
         * FX Pool'da ileride farklı particle'lar eklenirse,
         * Dictionary yapısı ile bu classta birden fazla particle pool yapabiliriz.
         */
        private void Awake()
        {
            _particlePrefab = GameAssetDatabase.Instance.ColorParticlePrefab;

            _pool = new ObjectPool<ParticleController>(_particlePrefab, ParticleInitialSize,
                parent: transform);

            _pool.SetCreateCallback(p => p.SetPool(_pool));
            _pool.Initialize();
        }

        private void OnEnable()
        {
            GameEvents.OrbMergeParticleRequested += OnOrbMergeParticleRequested;
        }

        private void OnDisable()
        {
            GameEvents.OrbMergeParticleRequested -= OnOrbMergeParticleRequested;
        }

        private void OnOrbMergeParticleRequested(Vector3 pos, Color color)
        {
            Get(pos).SetMainColor(color);
        }

        private ParticleController Get(Vector3 pos)
        {
            return _pool.Get(pos);
        }
    }
}