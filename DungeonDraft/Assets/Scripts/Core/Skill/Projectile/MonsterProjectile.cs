using UnityEngine;

/// <summary>
/// 몬스터 발사체
///
/// 설명:
/// - 일반 몬스터가 발동하는 발사체
/// - 기본 직선 이동만 지원
/// - 피해: 맞춘 플레이어에게 damage 전달
///
/// 확장 가능:
/// - 추적 지원 추가
/// - 특수 효과 추가
/// </summary>
public class MonsterProjectile : ProjectileBase
    {
        // ===== Constants =====
        private const float DefaultCollisionRadius = 0.8f;

        // ===== Fields =====

        /// <summary>플레이어 레이어 마스크</summary>
        private LayerMask playerLayer;

        /// <summary>이미 피해를 준 대상들</summary>
        private System.Collections.Generic.HashSet<IDamageable> hitTargets
            = new System.Collections.Generic.HashSet<IDamageable>();

        // ===== Lifecycle =====

        public override void OnSpawn()
        {
            base.OnSpawn();
            hitTargets.Clear();
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            hitTargets.Clear();
        }

        // ===== Initialization =====

        public override void Init(Vector3 spawnPos, Vector3 dir, float spd, float dmg, float lifeTime)
        {
            base.Init(spawnPos, dir, spd, dmg, lifeTime);
            hitTargets.Clear();
            SetCollisionRadius(DefaultCollisionRadius);
        }

        /// <summary>플레이어 레이어 설정</summary>
        public void SetPlayerLayer(LayerMask layer)
        {
            playerLayer = layer;
        }

        // ===== Movement =====

        protected override void Move(float dt)
        {
            // 기본 직선 이동
            base.Move(dt);
        }

        // ===== Collision Detection =====

        protected override void CheckCollision()
        {
            // 범위 내 모든 플레이어 검사
            var targets = AttackHitDetector.DetectDamageablesInSphere(
                transform.position,
                collisionRadius,
                playerLayer
            );

            foreach (var target in targets)
            {
                if (IsOwnerTarget(target))
                    continue;

                if (!hitTargets.Contains(target))
                {
                    target.TakeDamage(damage);
                    hitTargets.Add(target);
                    ResolveImpact(target, transform.position);

                    if (!canPierce)
                        return;
                }
            }
        }

        // ===== Debug =====

        private void OnDrawGizmos()
        {
            if (IsActive)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(transform.position, collisionRadius);
            }
        }
    }
