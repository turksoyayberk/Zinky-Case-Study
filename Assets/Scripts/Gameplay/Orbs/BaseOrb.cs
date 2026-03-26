using Core;
using GameData;
using Pooling;
using UnityEngine;

namespace Gameplay.Orbs
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(CircleCollider2D))]
    [RequireComponent(typeof(Rigidbody2D))]
    public abstract class BaseOrb : MonoBehaviour
    {
        protected Rigidbody2D Rb;
        protected CircleCollider2D Collider;
        protected SpriteRenderer SpriteRenderer;
        protected ObjectPool<BaseOrb> Pool;

        protected bool IsActivated;

        protected virtual void Awake()
        {
            Rb = GetComponent<Rigidbody2D>();
            Collider = GetComponent<CircleCollider2D>();
            SpriteRenderer = GetComponent<SpriteRenderer>();

            Rb.gravityScale = 0f;
            Collider.isTrigger = true;
        }

        public abstract void Initialize(OrbData orbData);

        public void SetPool(ObjectPool<BaseOrb> pool)
        {
            Pool = pool;
        }

        protected virtual void OnMouseDown()
        {
            if (GameStateManager.CurrentState != GameState.Playing) return;
            Drop();
        }

        protected virtual void Drop()
        {
            Rb.gravityScale = 1f;
        }

        protected virtual void OnTriggerEnter2D(Collider2D other)
        {
            if (IsActivated)
                return;

            if (!other.TryGetComponent<OrbActivationZone>(out _))
                return;

            IsActivated = true;
            Collider.isTrigger = false;
        }

        public virtual void PrepareAsResultOrb()
        {
            Rb.gravityScale = 0f;
            Collider.isTrigger = false;
        }

        public virtual void PrepareForMergeAnimation()
        {
            Rb.gravityScale = 0f;
            Collider.enabled = false;
            Collider.isTrigger = false;
        }

        public virtual void CompleteMergeSpawn()
        {
            Collider.enabled = true;
            Collider.isTrigger = false;
            Rb.gravityScale = 1f;
            IsActivated = true;
        }

        public virtual void SetScale(float scale)
        {
            transform.localScale = Vector3.one * scale;
        }

        public virtual void ResetTransformVisuals()
        {
            transform.localScale = Vector3.one;
        }

        public virtual void ReleaseToPool()
        {
            ResetState();

            if (Pool == null)
            {
                Debug.LogError($"{nameof(BaseOrb)} on {name}: Pool reference is missing.");
                gameObject.SetActive(false);
                return;
            }

            Pool.Release(this);
        }

        protected virtual void ResetState()
        {
            IsActivated = false;

            Rb.gravityScale = 0f;

            Collider.enabled = true;
            Collider.isTrigger = true;

            ResetTransformVisuals();
        }
    }
}