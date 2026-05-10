using UnityEngine;

/// <summary>
/// 보스 발사체
///
/// 설명:
/// - 보스가 발동하는 특수 발사체
/// - 기본 직선 이동 지원
/// - 추적(tracking) 옵션 지원
/// - 피해: 맞춘 플레이어에게 damage 전달
///
/// 확장 가능:
/// - 패턴 공격 (복수 발사체)
/// - 부채꼴 발사
/// - 주기적 회전
/// </summary>
public class BossProjectile : ProjectileBase
    {
        // ===== Constants =====
        private const float DefaultCollisionRadius = 1f;

        // ===== Fields =====

        /// <summary>추적 대상 (플레이어)</summary>
        private Transform trackingTarget;
        private float trackingSpeed = 3f;

        /// <summary>플레이어 레이어 마스크</summary>
        private LayerMask playerLayer;

        /// <summary>이미 피해를 준 대상들</summary>
        private System.Collections.Generic.HashSet<IDamageable> hitTargets
            = new System.Collections.Generic.HashSet<IDamageable>();

        // ===== Lifecycle =====

        public override void OnSpawn()
        {
            base.OnSpawn();
            trackingTarget = null;
            hitTargets.Clear();
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            trackingTarget = null;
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

        /// <summary>추적 설정 (선택사항)</summary>
        public void SetTracking(Transform target, float trackSpeed = 3f)
        {
            trackingTarget = target;
            trackingSpeed = trackSpeed;
        }

        // ===== Movement =====

        protected override void Move(float dt)
        {
            if (trackingTarget != null && trackingTarget.gameObject.activeSelf)
            {
                // 추적 모드: 목표 방향으로 회전
                Vector3 targetDir = (trackingTarget.position - transform.position).normalized;
                direction = Vector3.Lerp(direction, targetDir, trackingSpeed * dt);
            }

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

        // ===== Properties =====

        public Transform TrackingTarget => trackingTarget;

        // ===== Debug =====

        private void OnDrawGizmos()
        {
            if (IsActive)
            {
                Gizmos.color = Color.magenta;
                Gizmos.DrawWireSphere(transform.position, collisionRadius);
            }
        }
    }
