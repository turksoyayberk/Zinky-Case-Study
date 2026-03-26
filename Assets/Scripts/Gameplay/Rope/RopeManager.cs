using System.Collections.Generic;
using Events;
using GameData;
using UnityEngine;

namespace Gameplay.Rope
{
    public sealed class RopeManager : MonoBehaviour
    {
        [SerializeField] private Rope ropePrefab;
        [SerializeField] private Transform ropeStartPoint;

        private const float VerticalSpacing = 1.5f;

        private readonly List<Rope> _ropes = new();
        private int _activeRopeIndex;

        private void OnEnable()
        {
            GameEvents.OrbMerged += OnOrbMerged;
        }

        private void OnDisable()
        {
            GameEvents.OrbMerged -= OnOrbMerged;
        }

        public void Initialize(LevelData levelData)
        {
            if (levelData == null || levelData.ropes == null || levelData.ropes.Length == 0)
                return;

            for (var i = 0; i < levelData.ropes.Length; i++)
            {
                Vector3 spawnPosition = ropeStartPoint.position + Vector3.down * (i * VerticalSpacing);

                Rope rope = Instantiate(ropePrefab, spawnPosition, Quaternion.identity, transform);
                rope.Initialize(levelData.ropes[i]);

                _ropes.Add(rope);
            }

            _activeRopeIndex = 0;
            UpdateActiveRope();
        }

        private void OnOrbMerged(int mergedOrbId)
        {
            if (_activeRopeIndex < 0 || _activeRopeIndex >= _ropes.Count)
                return;

            var activeRope = _ropes[_activeRopeIndex];

            if (activeRope == null || !activeRope.CanBreak(mergedOrbId))
                return;

            activeRope.Break();
            _activeRopeIndex++;

            UpdateActiveRope();
        }

        private void UpdateActiveRope()
        {
            for (var i = 0; i < _ropes.Count; i++)
            {
                if (_ropes[i] == null)
                    continue;

                if (!_ropes[i].gameObject.activeSelf)
                    continue;

                _ropes[i].SetActiveState(i == _activeRopeIndex);
            }

            CheckWinCondition();
        }

        private void CheckWinCondition()
        {
            if (_activeRopeIndex >= _ropes.Count)
            {
                GameEvents.RaiseLevelCompleted();
            }
        }
    }
}