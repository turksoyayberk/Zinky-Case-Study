using System;
using UnityEngine;

namespace Events
{
    public static class GameEvents
    {
        // Eventler çoğalırsa OrbEvents, ScoreEvents gibi ayrı dosyalara bölünebilir.
        // ya da projenin akışına göre EventBus kullanılabilir.
        public static event Action<int> OrbMerged;
        public static void RaiseOrbMerged(int orbId) => OrbMerged?.Invoke(orbId);


        public static event Action<int> OrbMergeScored;
        public static void RaiseOrbMergeScored(int orbPoint) => OrbMergeScored?.Invoke(orbPoint);


        public static event Action<Vector3, Color> OrbMergeParticleRequested;

        public static void RaiseOrbMergeParticleRequested(Vector3 pos, Color color) =>
            OrbMergeParticleRequested?.Invoke(pos, color);
        
        public static event Action LevelCompleted;
        public static void RaiseLevelCompleted() => LevelCompleted?.Invoke();
    }
}