using Core;
using Events;
using Utilities;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
    public sealed class LevelCompleteUI : MonoBehaviour
    {
        [SerializeField] private RectTransform popupPanel;
        [SerializeField] private Button nextLevelButton;

        private void Awake()
        {
            if (popupPanel==null)
            {
                Debug.LogError("PopupPanel is null");
            }

            if (nextLevelButton==null)
            {
                Debug.LogError("NextLevelButton is null");
            }
            
            popupPanel.gameObject.SetActive(false);

            nextLevelButton.onClick.AddListener(OnNextLevelClicked);
        }

        private void OnEnable()
        {
            GameEvents.LevelCompleted += OnLevelCompleted;
        }

        private void OnDisable()
        {
            GameEvents.LevelCompleted -= OnLevelCompleted;
        }

        private void OnLevelCompleted()
        {
            UIAnimationUtility.ShowPopup(popupPanel);
        }

        private void OnNextLevelClicked()
        {
            SceneLoader.LoadScene(SceneType.GameScene);
        }
    }
}