using DG.Tweening;
using UnityEngine;

namespace Utilities
{
    public static class UIAnimationUtility
    {
        public static Sequence ShowPopup(
            Transform target,
            float duration = 0.4f,
            Ease ease = Ease.OutBack)
        {
            if (target == null)
            {
                Debug.LogWarning("ShowPopup called with null target.");
                return null;
            }

            target.localScale = Vector3.zero;
            target.gameObject.SetActive(true);

            return DOTween.Sequence()
                .Append(target.DOScale(Vector3.one, duration).SetEase(ease));
        }

        public static Sequence HidePopup(
            Transform target,
            float duration = 0.25f,
            Ease ease = Ease.InBack)
        {
            if (target == null)
            {
                Debug.LogWarning("HidePopup called with null target.");
                return null;
            }

            return DOTween.Sequence()
                .Append(target.DOScale(Vector3.zero, duration).SetEase(ease))
                .AppendCallback(() => target.gameObject.SetActive(false));
        }
    }
}