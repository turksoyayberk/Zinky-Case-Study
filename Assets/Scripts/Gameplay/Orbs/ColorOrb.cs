using System.Collections.Generic;
using Core;
using Events;
using GameData;
using Gameplay.FX;
using Pooling;
using TMPro;
using UnityEngine;

namespace Gameplay.Orbs
{
    public sealed class ColorOrb : BaseOrb
    {
        [SerializeField] private TextMeshPro idText;

        private readonly HashSet<ColorOrb> _matchingNeighbors = new();

        private IOrbPoolService _orbPoolService;

        public int Id { get; private set; }

        private OrbData _data;
        public OrbData Data => _data;
        
        private static bool _isMerging;

        protected override void Awake()
        {
            base.Awake();
            if (idText == null)
            {
                Debug.LogError($"{nameof(BaseOrb)} on {name}: IdText reference is missing.");
            }
        }

        public override void Initialize(OrbData orbData)
        {
            if (orbData == null)
            {
                Debug.LogError($"{nameof(ColorOrb)} on {name}: OrbData is null.");
                return;
            }

            _orbPoolService ??= ServiceLocator.Resolve<IOrbPoolService>();

            _matchingNeighbors.Clear();
            _data = orbData;
            Id = orbData.id;

            RefreshVisual();
            ResetTransformVisuals();
        }

        private void RefreshVisual()
        {
            SpriteRenderer.color = _data.color;

            if (idText != null)
            {
                idText.SetText($"{_data.id}");
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!collision.collider.TryGetComponent<ColorOrb>(out var otherOrb))
                return;

            if (otherOrb == this)
                return;

            if (otherOrb.Id != Id)
                return;

            _matchingNeighbors.Add(otherOrb);

            TryMatch();
        }

        private void OnCollisionExit2D(Collision2D collision)
        {
            if (!collision.collider.TryGetComponent<ColorOrb>(out var otherOrb))
                return;

            if (otherOrb == this)
                return;

            _matchingNeighbors.Remove(otherOrb);
        }

        private void TryMatch()
        {
            if (_matchingNeighbors.Count >= 2)
            {
                Match();
            }
        }

        private void Match()
        {
            if (_isMerging) return;
            if (_data == null) return;
            
            _isMerging = true;

            List<BaseOrb> absorbedOrbs = new(_matchingNeighbors.Count);

            foreach (var orb in _matchingNeighbors)
            {
                if (orb == null || !orb.gameObject.activeSelf) continue;
                absorbedOrbs.Add(orb);
                if (absorbedOrbs.Count == 2) break;
            }

            if (absorbedOrbs.Count < 2)
                return;

            _matchingNeighbors.Clear();

            if (_data.isLastOrb || _data.nextOrb == null)
            {
                foreach (var orb in absorbedOrbs)
                {
                    orb.ReleaseToPool();
                }

                ReleaseToPool();
                _isMerging = false;
                return;
            }

            var resultOrb = _orbPoolService.GetOrb() as ColorOrb;
            if (resultOrb == null)
            {
                Debug.LogError($"ResultOrb is null!");
                return;
            }

            resultOrb.transform.position = transform.position + Vector3.up;
            resultOrb.Initialize(_data.nextOrb);
            
            OrbMergeAnimationUtility.PlayMerge(
                centerOrb: this,
                absorbedOrbs: absorbedOrbs,
                resultOrb: resultOrb,
                onAbsorbComplete: () =>
                {
                    foreach (var orb in absorbedOrbs)
                    {
                        GameEvents.RaiseOrbMergeParticleRequested(orb.transform.position, _data.color);
                        orb.ReleaseToPool();
                    }

                    ReleaseToPool();
                },
                onSpawnComplete: () =>
                {
                    _isMerging = false;
                    GameEvents.RaiseOrbMerged(resultOrb.Id);
                    GameEvents.RaiseOrbMergeScored(resultOrb.Data.point);
                }
            );
        }

        public override void ReleaseToPool()
        {
            _matchingNeighbors.Clear();
            base.ReleaseToPool();
        }
    }
}