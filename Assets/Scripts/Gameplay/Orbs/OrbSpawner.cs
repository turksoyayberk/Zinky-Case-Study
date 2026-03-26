using Core;
using GameData;
using Pooling;
using UnityEngine;

namespace Gameplay.Orbs
{
    public sealed class OrbSpawner : MonoBehaviour
    {
        [SerializeField] private Transform orbGridPos;
        [SerializeField] private Vector2 cellOffset = new(1.5f, 1.5f);

        private IOrbPoolService _orbPoolService;
        private LevelData _levelData;

        public void Initialize(LevelData levelData)
        {
            if (levelData == null)
            {
                Debug.LogError("OrbSpawner: LevelData is null.");
                return;
            }

            _orbPoolService ??= ServiceLocator.Resolve<IOrbPoolService>();

            if (_orbPoolService == null)
            {
                Debug.LogError("OrbSpawner: No OrbPoolService found.");
                return;
            }

            if (orbGridPos == null)
            {
                Debug.LogError("OrbSpawner: OrbGridPos is null.");
                return;
            }

            _levelData = levelData;

            var xLength = _levelData.labeledMatrix.GetLength(0);
            var yLength = _levelData.labeledMatrix.GetLength(1);

            for (var y = yLength - 1; y >= 0; y--)
            {
                for (var x = 0; x < xLength; x++)
                {
                    SpawnOrb(x, y, yLength);
                }
            }
        }

        private void SpawnOrb(int x, int y, int yLength)
        {
            var cellData = _levelData.labeledMatrix[x, y];
            if (cellData == null || cellData.orb == null)
                return;

            var orb = _orbPoolService.GetOrb();

            if (orb == null)
            {
                Debug.LogError($"OrbSpawner: Pool returned null orb at ({x},{y}).");
                return;
            }

            orb.transform.SetParent(orbGridPos, false);
            orb.Initialize(cellData.orb);
            orb.transform.localPosition = new Vector3(
                x * cellOffset.x,
                (yLength - 1 - y) * cellOffset.y,
                0f
            );
            orb.name = $"Orb ({x},{y})";
        }
    }
}