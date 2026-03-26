using Utilities;
using Events;
using TMPro;
using UnityEngine;

namespace UI
{
    public sealed class ScoreUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI scoreText;

        [SerializeField] private RectTransform scoreUITransform;

        //Ayrı bir score system olabilirdi fakat şu anki aşamada gerek görmedim.
        private int _totalScore;

        private void Awake()
        {
            if (scoreText == null)
            {
                Debug.LogError("ScoreText is null!");
            }

            if (scoreUITransform == null)
            {
                Debug.LogError("ScoreUITransform is null!");
            }
        }

        private void OnEnable()
        {
            GameEvents.OrbMergeScored += OnOrbMergeScored;
        }

        private void OnDisable()
        {
            GameEvents.OrbMergeScored -= OnOrbMergeScored;
        }

        private void OnOrbMergeScored(int point)
        {
            _totalScore += point;
            scoreText.SetText($"Score \n{_totalScore}");
            AnimationUtility.PlayPopScale(scoreUITransform);
        }
    }
}