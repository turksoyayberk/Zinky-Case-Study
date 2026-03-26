using DG.Tweening;
using UnityEngine;

namespace Utilities
{
    public static class AnimationUtility
    {
        public static Sequence PlayPopScale(
            Transform target,
            float duration = 0.5f,
            float scaleMultiplier = 1.35f,
            Ease growEase = Ease.OutBack,
            Ease shrinkEase = Ease.OutQuad)
        {
            if (target == null)
            {
                Debug.LogWarning("PlayPopScale called with null target.");
                return null;
            }

            target.DOKill();

            var originalScale = target.localScale;
            var targetScale = originalScale * scaleMultiplier;

            var sequence = DOTween.Sequence();
            sequence.Append(target.DOScale(targetScale, duration * 0.5f).SetEase(growEase));
            sequence.Append(target.DOScale(originalScale, duration * 0.5f).SetEase(shrinkEase));

            return sequence;
        }
    }
}