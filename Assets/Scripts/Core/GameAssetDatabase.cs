using GameData;
using Gameplay.FX;
using Gameplay.Orbs;
using UnityEngine;

namespace Core
{
    public class GameAssetDatabase
    {
        /*
         * Bu proje kapsamında Resources.Load yeterli bulduğum için kullandım.
         * Fakat proje büyürse daha farklı yöntemlerle(Addressables veya direkt SerializeField referanslarına geçiş yapılabilir.
         */
        public static GameAssetDatabase Instance = new();

        private BaseOrb _colorOrbPrefab;
        private LevelBank _levelBank;
        private ParticleController _colorParticlePrefab;

        public BaseOrb ColorOrbPrefab
            => _colorOrbPrefab ??= Resources.Load<BaseOrb>("ColorOrb");

        public LevelBank LevelBank
            => _levelBank ??= Resources.Load<LevelBank>("LevelBank");

        public ParticleController ColorParticlePrefab
            => _colorParticlePrefab ??= Resources.Load<ParticleController>("ColorParticle");
    }
}