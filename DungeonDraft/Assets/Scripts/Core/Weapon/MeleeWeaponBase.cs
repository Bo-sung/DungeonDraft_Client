using UnityEngine;
using DungeonDraft.Skill;

public abstract class MeleeWeaponBase : WeaponBase
{
    [Header("레이어")]
    [SerializeField] protected LayerMask targetLayer;

    // 대시 상태
    protected bool isDashing;
    protected float dashTimer;
    protected Vector3 dashDirection;

    protected Rigidbody ownerRb;

    protected override void OnInitialize()
    {
        ownerRb = owner.GetComponent<Rigidbody>();
    }

    protected virtual void FixedUpdate()
    {
        if (isDashing)
            UpdateDash();
    }

    // ── 근접 공격 판정 ─────────────────────────

    protected void ExecuteMeleeAttack(float damage, float radius, float angle)
    {
        Vector3 origin = owner.transform.position;
        var targets = AttackHitDetector.DetectDamageablesInSphere(origin, radius, targetLayer);

        foreach (var target in targets)
        {
            var targetEntity = (target as BaseEntity);
            if (targetEntity == null) continue;

            Vector3 dir = (targetEntity.transform.position - origin).normalized;
            float hitAngle = Vector3.Angle(owner.transform.forward, dir);

            if (hitAngle <= angle * 0.5f)
                target.TakeDamage(damage);
        }
    }

    // ── 대시 공통 ─────────────────────────────

    protected void StartDash(Vector2 direction)
    {
        isDashing = true;
        dashTimer = 0f;
        dashDirection = new Vector3(direction.x, 0f, direction.y);
    }

    private void UpdateDash()
    {
        dashTimer += Time.fixedDeltaTime;
        float t = Mathf.Clamp01(dashTimer / data.dashDuration);
        float prevT = Mathf.Clamp01((dashTimer - Time.fixedDeltaTime) / data.dashDuration);
        float delta = data.dashCurve.Evaluate(t) - data.dashCurve.Evaluate(prevT);

        ownerRb.MovePosition(ownerRb.position + dashDirection * (delta * data.dashDistance));

        if (t >= 1f)
        {
            isDashing = false;
            ownerRb.linearVelocity = new Vector3(0f, ownerRb.linearVelocity.y, 0f);
        }
    }
}
