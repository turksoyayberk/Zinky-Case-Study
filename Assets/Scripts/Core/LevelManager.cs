using Events;
using Utilities;
using GameData;
using Gameplay.Orbs;
using Gameplay.Rope;
using UnityEngine;

namespace Core
{
    public sealed class LevelManager : MonoBehaviour
    {
        [SerializeField] private OrbSpawner orbSpawner;
        [SerializeField] private RopeManager ropeManager;

        private LevelBank _levelBank;
        private int _currentLevel;

        private void OnEnable()
        {
            GameEvents.LevelCompleted += OnLevelCompleted;
        }

        private void OnDisable()
        {
            GameEvents.LevelCompleted -= OnLevelCompleted;
        }

        private void Start()
        {
            LoadLevel();
        }

        private void LoadLevel()
        {
            _levelBank = GameAssetDatabase.Instance.LevelBank;

            if (_levelBank == null || _levelBank.Levels == null || _levelBank.Levels.Count == 0)
            {
                Debug.LogError("LevelBank is empty.");
                return;
            }

            _currentLevel = Mathf.Clamp(PlayerPrefsManager.GetLevel(), 0, _levelBank.Levels.Count - 1);
            var level = _levelBank.Levels[_currentLevel];

            if (level == null)
            {
                Debug.LogError("Level loading failed.");
                return;
            }

            orbSpawner.Initialize(level);
            ropeManager.Initialize(level);

            GameStateManager.SetState(GameState.Playing);
        }

        private void OnLevelCompleted()
        {
            GameStateManager.SetState(GameState.LevelCompleted);

            var nextLevel = _currentLevel + 1;
            var levelToSave = nextLevel < _levelBank.Levels.Count ? nextLevel : 0;
            PlayerPrefsManager.SetLevel(levelToSave);
        }
    }
}