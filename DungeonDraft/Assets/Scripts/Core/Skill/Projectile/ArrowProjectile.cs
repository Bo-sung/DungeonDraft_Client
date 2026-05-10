using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 화살 발사체
///
/// 설명:
/// - 활 기본공격/차지공격용 화살
/// - 극단순: 직선 이동만, 한 번만 피해
/// - 충돌 시 첫 대상에게만 피해, 그 후 소멸
/// - 추적 없음
///
/// 사용 예시:
/// var arrow = pool.Get<ArrowProjectile>();
/// arrow.Init(spawnPos, direction, speed, damage, lifetime);
/// arrow.SetTargetLayer(LayerMask.GetMask("Enemy"));
/// // 생명시간 만료 또는 충돌 시 자동으로 풀에 반환
/// </summary>
public class ArrowProjectile : ProjectileBase
    {
        // ===== Fields =====

        /// <summary>히트 여부 (한 번만 피해 주기)</summary>
        private bool hasHit = false;
        private readonly HashSet<IDamageable> hitTargets = new();

        /// <summary>화살 충돌 범위</summary>
        [SerializeField]
        private float arrowRadius = 0.5f;

        /// <summary>대상 레이어 마스크</summary>
        private LayerMask targetLayer;

        // ===== Lifecycle =====

        public override void OnSpawn()
        {
            base.OnSpawn();
            hasHit = false;
            hitTargets.Clear();
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            hasHit = false;
            hitTargets.Clear();
        }

        // ===== Initialization =====

        public override void Init(Vector3 spawnPos, Vector3 dir, float spd, float dmg, float lifeTime)
        {
            base.Init(spawnPos, dir, spd, dmg, lifeTime);
            hasHit = false;
            hitTargets.Clear();
            SetCollisionRadius(arrowRadius);
        }

        /// <summary>대상 레이어 설정</summary>
        public void SetTargetLayer(LayerMask layer)
        {
            targetLayer = layer;
        }

        /// <summary>화살 충돌 범위 설정</summary>
        public void SetArrowRadius(float radius)
        {
            arrowRadius = radius;
        }

        // ===== Movement =====

        protected override void Move(float dt)
        {
            // 화살은 방향 변화 없음 - 순수 직선
            base.Move(dt);

            // 방향 벡터 방향으로 회전 (시각적 표현)
            if (direction != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(-direction);
            }
        }

        // ===== Collision Detection =====

        protected override void CheckCollision()
        {
            if (hasHit && !canPierce && !canRicochet) return;

            // 범위 내 첫 번째 충돌 검사
            var targets = AttackHitDetector.DetectDamageablesInSphere(
                transform.position,
                arrowRadius,
                targetLayer
            );

            if (targets.Length > 0)
            {
                // 첫 대상에게만 피해
                foreach (var target in targets)
                {
                    if (IsOwnerTarget(target))
                        continue;

                    if (hitTargets.Contains(target))
                        continue;

                    target.TakeDamage(damage, transform.position);
                    hitTargets.Add(target);
                    hasHit = true;
                    ResolveImpact(target, transform.position);
                    break;
                }
            }
        }

        // ===== Properties =====

        public bool HasHit => hasHit;

        // ===== Debug =====

        private void OnDrawGizmos()
        {
            if (IsActive)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(transform.position, arrowRadius);
            }
        }
    }
