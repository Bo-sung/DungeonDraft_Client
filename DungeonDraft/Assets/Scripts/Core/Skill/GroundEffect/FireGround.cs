using UnityEngine;

namespace DungeonDraft.Skill
{
    /// <summary>
    /// 화염 장판
    ///
    /// 설명:
    /// - 범위 내 적에게 주기적으로 피해
    /// - 시각적 이펙트는 프리팹에 포함
    ///
    /// 사용 예시:
    /// var fire = pool.Get<FireGround>();
    /// fire.Init(position, radius, damage, damageInterval, lifetime);
    /// fire.SetTargetLayer(LayerMask.GetMask("Enemy"));
    /// </summary>
    public class FireGround : GroundEffectBase
    {
        // ===== Fields =====

        /// <summary>대상 레이어 마스크</summary>
        private LayerMask targetLayer;

        /// <summary>이미 피해를 준 대상들 (같은 주기 내 중복 피해 방지)</summary>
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

            // 현 주기 피해 대상 추적
            var damageThisCycle = new System.Collections.Generic.HashSet<IDamageable>();

            foreach (var target in targets)
            {
                target.TakeDamage(damage);
                damageThisCycle.Add(target);
            }

            currentTargets = damageThisCycle;
        }

        // ===== Debug =====

        private void OnDrawGizmos()
        {
            if (IsActive)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(position, radius);
            }
        }
    }
}
