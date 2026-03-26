using Pooling;
using UnityEngine;

namespace Gameplay.FX
{
    [RequireComponent(typeof(ParticleSystem))]
    public class ParticleController : MonoBehaviour
    {
        private ParticleSystem _mainPs;
        private ObjectPool<ParticleController> _pool;

        private void Awake()
        {
            Initialize();
        }

        private void Initialize()
        {
            _mainPs = GetComponent<ParticleSystem>();
            var main = _mainPs.main;
            main.stopAction = ParticleSystemStopAction.Callback;
        }

        public void SetMainColor(Color color)
        {
            if (_mainPs == null) return;

            var main = _mainPs.main;
            main.startColor = color;
        }

        public void SetPool(ObjectPool<ParticleController> pool)
        {
            _pool = pool;
        }

        private void Release()
        {
            _pool?.Release(this);
        }

        private void OnParticleSystemStopped()
        {
            Release();
        }
    }
}