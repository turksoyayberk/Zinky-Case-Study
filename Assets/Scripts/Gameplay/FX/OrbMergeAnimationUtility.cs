using System;
using System.Collections.Generic;
using DG.Tweening;
using Gameplay.Orbs;

namespace Gameplay.FX
{
    public static class OrbMergeAnimationUtility
    {
        public static Sequence PlayMerge(
            BaseOrb centerOrb,
            IReadOnlyList<BaseOrb> absorbedOrbs,
            BaseOrb resultOrb,
            float pullDuration = 0.18f,
            float spawnDuration = 0.22f,
            float absorbedTargetScale = 0.3f,
            Ease pullEase = Ease.InQuad,
            Ease spawnEase = Ease.OutBack,
            Action onAbsorbComplete = null,
            Action onSpawnComplete = null)
        {
            var mergePoint = centerOrb.transform.position;

            centerOrb.PrepareForMergeAnimation();

            foreach (var orb in absorbedOrbs)
            {
                if (orb == null) continue;
                orb.PrepareForMergeAnimation();
            }

            resultOrb.PrepareAsResultOrb();
            resultOrb.transform.position = mergePoint;
            resultOrb.SetScale(0f);

            Sequence sequence = DOTween.Sequence();

            sequence.Join(centerOrb.transform.DOScale(absorbedTargetScale, pullDuration).SetEase(pullEase));

            foreach (var orb in absorbedOrbs)
            {
                if (orb == null) continue;

                sequence.Join(orb.transform.DOMove(mergePoint, pullDuration).SetEase(pullEase));
                sequence.Join(orb.transform.DOScale(absorbedTargetScale, pullDuration).SetEase(pullEase));
            }

            sequence.AppendCallback(() => { onAbsorbComplete?.Invoke(); });

            sequence.Append(resultOrb.transform.DOScale(1f, spawnDuration).SetEase(spawnEase));

            sequence.AppendCallback(() =>
            {
                resultOrb.CompleteMergeSpawn();
                onSpawnComplete?.Invoke();
            });

            return sequence;
        }
    }
}