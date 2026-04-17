using UnityEngine;

namespace DungeonDraft.Skill
{
    /// <summary>
    /// 얼음 장판
    ///
    /// 설명:
    /// - 범위 내 적에게 주기적으로 피해 + 슬로우 효과
    /// - 지속 피해 (DoT: Damage over Time)
    /// - 시각적 이펙트는 프리팹에 포함
    ///
    /// 확장 가능:
    /// - 슬로우 스태스 적용 추가
    /// - 빙결 상태 추가
    ///
    /// 사용 예시:
    /// var ice = pool.Get<IceGround>();
    /// ice.Init(position, radius, damage, damageInterval, lifetime);
    /// ice.SetTargetLayer(LayerMask.GetMask("Enemy"));
    /// </summary>
    public class IceGround : GroundEffectBase
    {
        // ===== Fields =====

        /// <summary>대상 레이어 마스크</summary>
        private LayerMask targetLayer;

        /// <summary>현재 범위 내 대상들</summary>
        private System.Collections.Generic.HashSet<IDamageable> currentTargets
            = new System.Collections.Generic.HashSet<IDamageable>();

        // ===== Lifecycle =====

        public override void OnSpawn()
        {
            base.OnSpawn();
            currentTargets.Clear();
        }

        public override void OnDespawn()
        {
            base.OnDespawn();
            currentTargets.Clear();
        }

        // ===== Initialization =====

        public override void Init(Vector3 pos, float rad, float dmg, float interval, float lifeTime)
        {
            base.Init(pos, rad, dmg, interval, lifeTime);
            currentTargets.Clear();
        }

        /// <summary>대상 레이어 설정</summary>
        public void SetTargetLayer(LayerMask layer)
        {
            targetLayer = layer;
        }

        // ===== Effect Application =====

        protected override void ApplyEffect()
        {
            // 범위 내 모든 대상 검사
            var targets = AttackHitDetector.DetectDamageablesInSphere(
                position,
                radius,
                targetLayer
            );

            foreach (var target in targets)
            {
                target.TakeDamage(damage);
                // TODO: 슬로우 스태스 적용 (스태스 시스템 구현 후)
            }
        }

        // ===== Debug =====

        private void OnDrawGizmos()
        {
            if (IsActive)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawWireSphere(position, radius);
            }
        }
    }
}
