using UnityEngine;

/// <summary>
/// 스킬 발사체
///
/// 설명:
/// - 스킬에서 발동하는 발사체 (스킬 집행자가 생성)
/// - 추적(tracking) 옵션 지원
/// - 범위 판정: SkillHitDetector 사용
/// - 피해: 맞춘 대상에게 damage 전달
///
/// 사용 예시:
/// var projectile = skillPool.Get<SkillProjectile>();
/// projectile.Init(spawnPos, direction, speed, damage, lifetime);
/// projectile.SetTracking(targetTransform, trackingSpeed); // 선택사항
/// </summary>
public class SkillProjectile : ProjectileBase
    {
        // ===== Fields =====

        /// <summary>추적 대상 (null이면 직선만)</summary>
        private Transform trackingTarget;
        private float trackingSpeed = 5f;

        /// <summary>스킬 범위 (SkillHitDetector로 범위 내 대상 검사)</summary>
        [SerializeField]
        private float skillRadius = 1f;

        /// <summary>대상 레이어 마스크</summary>
        private LayerMask targetLayer;

        /// <summary>이미 히트한 대상들 (같은 스킬 실행 내에서 중복 히트 방지)</summary>
        private System.Collections.Generic.HashSet<IDamageable> alreadyHit
            = new System.Collections.Generic.HashSet<IDamageable>();

        // ===== Lifecycle =====

        public override void OnSpawn()
        {
            base.OnSpawn();
            trackingTarget = null;
            alreadyHit.Clear();
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            trackingTarget = null;
            alreadyHit.Clear();
        }

        // ===== Initialization =====

        public override void Init(Vector3 spawnPos, Vector3 dir, float spd, float dmg, float lifeTime)
        {
            base.Init(spawnPos, dir, spd, dmg, lifeTime);
            alreadyHit.Clear();
            SetCollisionRadius(skillRadius);
            // targetLayer는 외부에서 SetTargetLayer()로 설정해야 함
        }

        /// <summary>대상 레이어 설정 (Init 후 호출)</summary>
        public void SetTargetLayer(LayerMask layer)
        {
            targetLayer = layer;
        }

        /// <summary>추적 설정 (선택사항)</summary>
        public void SetTracking(Transform target, float trackSpeed = 5f)
        {
            trackingTarget = target;
            trackingSpeed = trackSpeed;
        }

        /// <summary>스킬 범위 설정</summary>
        public void SetSkillRadius(float radius)
        {
            skillRadius = radius;
        }

        // ===== Movement =====

        protected override void Move(float dt)
        {
            if (trackingTarget != null && trackingTarget.gameObject.activeSelf)
            {
                // 추적 모드: 목표 방향으로 부드럽게 회전
                Vector3 targetDir = (trackingTarget.position - transform.position).normalized;
                direction = Vector3.Lerp(direction, targetDir, trackingSpeed * dt);
            }

            // 기본 직선 이동
            base.Move(dt);
        }

        // ===== Collision Detection =====

        protected override void CheckCollision()
        {
            var targets = AttackHitDetector.DetectDamageablesInSphere(
                transform.position,
                skillRadius,
                targetLayer,
                ref alreadyHit
            );

            foreach (var target in targets)
            {
                if (IsOwnerTarget(target))
                    continue;

                target.TakeDamage(damage, transform.position);
                ResolveImpact(target, transform.position);

                if (!canPierce)
                    return;
            }

            // 공격 범위 시각화 (프로토타입)
            var effect = GetComponentInChildren<IAttackEffect>();
            effect?.Show(new AttackEffectData
            {
                type = AttackEffectType.Sphere,
                origin = transform.position,
                radius = skillRadius,
                duration = 0.2f
            });
        }

        // ===== Debug =====

        private void OnDrawGizmos()
        {
            if (IsActive)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(transform.position, skillRadius);
            }
        }
    }
