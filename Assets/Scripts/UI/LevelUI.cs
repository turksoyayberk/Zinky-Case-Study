using Utilities;
using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class LevelUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI levelText;

        private void Awake()
        {
            var level = PlayerPrefsManager.GetLevel() + 1;
            levelText.SetText($"Level {level}");
        }
    }
}