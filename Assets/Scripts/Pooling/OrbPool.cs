using Core;
using Gameplay.Orbs;
using UnityEngine;

namespace Pooling
{
    public sealed class OrbPool : MonoBehaviour, IOrbPoolService
    {
        private BaseOrb _orbPrefab;

        private ObjectPool<BaseOrb> _orbPool;

        private const int OrbInitialSize = 45;

        private void Awake()
        {
            _orbPrefab = GameAssetDatabase.Instance.ColorOrbPrefab;

            _orbPool = new ObjectPool<BaseOrb>(
                _orbPrefab,
                OrbInitialSize,
                parent: transform
            );

            _orbPool.SetCreateCallback(item => { item.SetPool(_orbPool); });
            _orbPool.Initialize();

            ServiceLocator.Register<IOrbPoolService>(this);
        }

        public BaseOrb GetOrb() => _orbPool.Get();
        public void ReleaseOrb(BaseOrb orb) => _orbPool.Release(orb);
    }
}