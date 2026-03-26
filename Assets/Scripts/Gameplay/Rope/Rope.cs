using System.Collections.Generic;
using GameData;
using TMPro;
using UnityEngine;

namespace Gameplay.Rope
{
    public sealed class Rope : MonoBehaviour
    {
        // Şu an tek tip rope var.
        // İleride farklı davranışlar (buzlu, zamanlayıcılı vb.) eklenirse
        // BaseRope soyutlamasına taşınabilir.
        
        [SerializeField] private List<SpriteRenderer> segments;
        [SerializeField] private TextMeshPro requiredText;

        private int _requiredOrbId;
        private bool _isActive;
        private Color _baseColor;

        public void Initialize(LevelData.LevelRopeData ropeInfo)
        {
            if (ropeInfo == null || ropeInfo.ropeData == null)
            {
                Debug.LogError("Rope initialize failed.");
                return;
            }

            _requiredOrbId = ropeInfo.requiredOrbId;
            _baseColor = ropeInfo.ropeData.ropeColor;

            foreach (var segment in segments)
            {
                if (segment == null) continue;
                segment.color = _baseColor;
                //segment.sprite = ropeInfo.ropeData.segmentSprite;
            }

            if (requiredText != null)
            {
                requiredText.SetText(_requiredOrbId.ToString());
            }

            SetActiveState(false);
            gameObject.SetActive(true);
        }

        public void SetActiveState(bool isActive)
        {
            _isActive = isActive;

            var alpha = isActive ? 1f : 0.45f;

            foreach (var segment in segments)
            {
                if (segment == null) continue;
                segment.color = new Color(_baseColor.r, _baseColor.g, _baseColor.b, alpha);
            }
        }

        public bool CanBreak(int mergedOrbId)
        {
            return _isActive && mergedOrbId == _requiredOrbId;
        }

        public void Break()
        {
            gameObject.SetActive(false);
        }
    }
}