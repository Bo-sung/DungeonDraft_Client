using UnityEngine;

public abstract class MeleeWeaponBase : WeaponBase
{
    protected LayerMask targetLayer;

    // 공격 상태
    protected bool isPrimaryAttacking;
    protected bool isSecondaryAttacking;
    protected float primaryAttackTimer;
    protected float secondaryAttackTimer;
    protected Vector3 primaryAttackDirection;  // 공격 시작 방향
    protected Vector3 secondaryAttackDirection;  // 공격2 시작 방향

    // 공격2 중 이동/회전 가능 여부 (무기별 설정)
    protected bool canMoveWhileSecondaryAttacking = false;
    protected bool canRotateWhileSecondaryAttacking = false;

    // 대시 상태
    protected bool isDashing;
    protected float dashTimer;
    protected Vector3 dashDirection;

    protected Rigidbody ownerRb;
    protected IAttackEffect attackEffect;
    protected IAttackAuthority attackAuthority;

    // Gizmo 시각화용
    private Vector3 lastAttackOrigin;
    private Vector3 lastAttackForward;
    private float lastAttackRadius;
    private float lastAttackAngle;

    // 판정 예약 (pending attack)
    private bool _hasPendingAttack;
    private float _pendingDelayRemaining;
    private float _pendingDamage;
    private float _pendingRadius;
    private float _pendingAngle;
    private float _pendingDuration;
    private Vector3 _pendingForward;

    protected override void OnInitialize()
    {
        ownerRb = owner.GetComponent<Rigidbody>();
        // 소유자의 레이어에 따라 타겟 레이어 자동 설정
        targetLayer = GameConstants.GetTargetLayerForOwner(owner.gameObject.layer);
        attackEffect = GetComponentInChildren<IAttackEffect>();

        // 공격 판정 권한 초기화 (리슨 서버 구조)
        attackAuthority = GetComponent<IAttackAuthority>();
        if (attackAuthority == null)
            attackAuthority = gameObject.AddComponent<ListenServerAttackAuthority>();
    }

    protected virtual void FixedUpdate()
    {
        if (isDashing)
            UpdateDash();

        UpdateWeaponCooldowns(Time.fixedDeltaTime);

        // 공격 타이머 갱신
        if (isPrimaryAttacking)
        {
            primaryAttackTimer -= Time.fixedDeltaTime;
            if (primaryAttackTimer <= 0f)
            {
                isPrimaryAttacking = false;
                DLog.Combat($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Primary Attack End - Ready for next");
                weaponAnimator?.PlayIdle();
            }
        }

        if (isSecondaryAttacking)
        {
            secondaryAttackTimer -= Time.fixedDeltaTime;
            if (secondaryAttackTimer <= 0f)
            {
                isSecondaryAttacking = false;
                DLog.Combat($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Secondary Attack End - Ready for next");
                weaponAnimator?.PlayIdle();
            }
        }

        if (_hasPendingAttack)
        {
            _pendingDelayRemaining -= Time.fixedDeltaTime;
            if (_pendingDelayRemaining <= 0f)
            {
                _hasPendingAttack = false;
                FireDamage(_pendingDamage, _pendingRadius, _pendingAngle, _pendingDuration, _pendingForward);
            }
        }
    }

    // -- 공격 상태 관리 --

    public override bool IsPrimaryAttacking => isPrimaryAttacking;
    public override bool IsSecondaryAttacking => isSecondaryAttacking;
    public override bool CanMoveWhileSecondaryAttacking => canMoveWhileSecondaryAttacking;

    protected bool CanPrimaryAttack => !isPrimaryAttacking && CanUsePrimary;
    protected bool CanSecondaryAttack => !isSecondaryAttacking && CanUseSecondary;

    protected void StartPrimaryAttack(float duration)
    {
        isPrimaryAttacking = true;
        primaryAttackTimer = duration;
        primaryAttackDirection = transform.forward;  // weapon 자신의 forward 사용 (owner가 회전하지 않으므로)
        DLog.Combat($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Primary Attack Start (duration: {duration})");
    }

    protected void StartSecondaryAttack(float duration)
    {
        isSecondaryAttacking = true;
        secondaryAttackTimer = duration;
        secondaryAttackDirection = transform.forward;
        StartSecondaryCooldown();
        DLog.Combat($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Secondary Attack Start (duration: {duration})");
    }

    // -- 근접 공격 판정 --

    // 이펙트 즉시 표시 + hitDelay 후 데미지 판정 예약. 공격 방향은 호출 시점에 고정.
    protected void ScheduleMeleeAttack(float hitDelay, float damage, float radius, float angle, float duration)
    {
        Vector3 forward = isSecondaryAttacking ? secondaryAttackDirection : primaryAttackDirection;
        Vector3 effectOrigin = owner.transform.position;

        // 이펙트는 입력 직후 즉시 표시
        ShowAttackEffect(effectOrigin, forward, radius, angle, duration);

        if (hitDelay <= 0f)
        {
            FireDamage(damage, radius, angle, duration, forward);
            return;
        }

        _hasPendingAttack = true;
        _pendingDelayRemaining = hitDelay;
        _pendingDamage = damage;
        _pendingRadius = radius;
        _pendingAngle = angle;
        _pendingDuration = duration;
        _pendingForward = forward;
        DLog.Combat($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Damage scheduled (delay: {hitDelay:F3}s)");
    }

    // 이펙트와 데미지 동시 실행 (SpearWeapon 연속 찌르기, GreatSword 차지 공격 전용 경로)
    protected void ExecuteMeleeAttack(float damage, float radius, float angle, float duration)
    {
        Vector3 forward = isSecondaryAttacking ? secondaryAttackDirection : primaryAttackDirection;
        Vector3 origin = owner.transform.position;
        ShowAttackEffect(origin, forward, radius, angle, duration);
        FireDamage(damage, radius, angle, duration, forward);
    }

    // 이펙트 표시 요청 (데미지 없음)
    private void ShowAttackEffect(Vector3 origin, Vector3 forward, float radius, float angle, float duration)
    {
        attackAuthority.ShowEffect(new AttackRequest
        {
            origin = origin,
            forward = forward,
            radius = radius,
            angle = angle,
            duration = duration,
            targetLayer = targetLayer
        });
        lastAttackOrigin = origin;
        lastAttackForward = forward;
        lastAttackRadius = radius;
        lastAttackAngle = angle;
    }

    // 데미지 판정만 실행 (이펙트는 ShowAttackEffect에서 이미 처리됨)
    private void FireDamage(float damage, float radius, float angle, float duration, Vector3 forward)
    {
        Vector3 origin = owner.transform.position;
        DLog.Combat($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] FireDamage - forward: {forward}, angle: {Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg}°");

        attackAuthority.RequestAttack(new AttackRequest
        {
            origin = origin,
            forward = forward,
            damage = damage,
            radius = radius,
            angle = angle,
            duration = duration,
            targetLayer = targetLayer
        });
    }

    // 아직 발동되지 않은 데미지 판정 취소 (대시/공격 취소 시 호출)
    protected void CancelPendingAttack()
    {
        _hasPendingAttack = false;
        _pendingDelayRemaining = 0f;
    }

    // -- 대시 공통 --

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

        // 전방 적 감지 → 대시 중단
        if (data.dashCollisionRadius > 0f)
        {
            Vector3 checkPos = ownerRb.position + dashDirection * data.dashCollisionRadius;
            if (Physics.CheckSphere(checkPos, data.dashCollisionRadius, targetLayer))
            {
                StopDash();
                return;
            }
        }

        ownerRb.MovePosition(ownerRb.position + dashDirection * (delta * data.dashDistance));

        if (t >= 1f)
            StopDash();
    }

    private void StopDash()
    {
        isDashing = false;
        ownerRb.linearVelocity = new Vector3(0f, ownerRb.linearVelocity.y, 0f);
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying)
        {
            // 에디터: 현재 데이터로 시각화
            if (data != null)
            {
                Vector3 origin = transform.position;
                Vector3 forward = transform.forward;
                DrawAttackGizmos(origin, forward, data.primaryRadius, data.primaryAngle, Color.yellow);
            }
        }
        else if (isPrimaryAttacking)
        {
            // 플레이: 공격 중일 때 저장된 방향으로 시각화
            DrawAttackGizmos(lastAttackOrigin, primaryAttackDirection, lastAttackRadius, lastAttackAngle, Color.red);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying && !isPrimaryAttacking)
        {
            // 플레이: 공격 중이 아닐 때만 마지막 공격 범위 시각화
            DrawAttackGizmos(lastAttackOrigin, lastAttackForward, lastAttackRadius, lastAttackAngle, Color.red);
        }
    }

    private void DrawAttackGizmos(Vector3 origin, Vector3 forward, float radius, float angle, Color color)
    {
        // 구 (타격 범위)
        Gizmos.color = new Color(color.r, color.g, color.b, 0.2f);
        Gizmos.DrawWireSphere(origin, radius);

        // 부채꼴 (각도 범위)
        Gizmos.color = color;
        int segments = 12;
        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            float currentAngle = -angle * 0.5f + (t * angle);
            Vector3 dir = Quaternion.AngleAxis(currentAngle, Vector3.up) * forward;
            Vector3 point = origin + dir * radius;

            if (i == 0)
                Gizmos.DrawLine(origin, point);
            else
            {
                float prevAngle = -angle * 0.5f + ((i - 1) / (float)segments * angle);
                Vector3 prevDir = Quaternion.AngleAxis(prevAngle, Vector3.up) * forward;
                Vector3 prevPoint = origin + prevDir * radius;
                Gizmos.DrawLine(prevPoint, point);
            }
        }

        // 끝점 (좌측)
        Vector3 leftDir = Quaternion.AngleAxis(-angle * 0.5f, Vector3.up) * forward;
        Vector3 leftPoint = origin + leftDir * radius;
        Gizmos.DrawLine(origin, leftPoint);
    }

    // -- 대시 --

    public override void Dash(Vector2 direction)
    {
        // 대시 시 진행 중인 공격 및 예약 판정 취소
        if (isPrimaryAttacking || isSecondaryAttacking)
        {
            isPrimaryAttacking = false;
            isSecondaryAttacking = false;
            primaryAttackTimer = 0f;
            secondaryAttackTimer = 0f;
            CancelPendingAttack();
            DLog.Info($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Dash used - Attack cancelled");
            weaponAnimator?.PlayIdle();
        }

        StartDash(direction);
    }
}

