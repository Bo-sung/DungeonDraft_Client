using UnityEngine;

public abstract class MeleeWeaponBase : WeaponBase
{
    protected LayerMask targetLayer;

    // 공격 상태
    protected bool isPrimaryAttacking;
    protected bool isSecondaryAttacking;
    protected float primaryAttackTimer;
    protected float secondaryAttackTimer;
    protected Vector3 primaryAttackDirection;  // 공격 시작 시 저장
    protected Vector3 secondaryAttackDirection;  // 공격2 시작 시 저장

    // 공격2 중 이동/방향 가능 여부 (무기별 설정)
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

    protected override void OnInitialize()
    {
        ownerRb = owner.GetComponent<Rigidbody>();
        // 소유자의 팀에 따라 타겟 레이어 자동 설정
        targetLayer = GameConstants.GetTargetLayerForOwner(owner.gameObject.layer);
        attackEffect = GetComponentInChildren<IAttackEffect>();

        // 공격 판정 담당자 초기화 (리슨 서버 구조)
        attackAuthority = GetComponent<IAttackAuthority>();
        if (attackAuthority == null)
            attackAuthority = gameObject.AddComponent<ListenServerAttackAuthority>();
    }

    protected virtual void FixedUpdate()
    {
        if (isDashing)
            UpdateDash();

        // 공격 타이머 갱신
        if (isPrimaryAttacking)
        {
            primaryAttackTimer -= Time.fixedDeltaTime;
            if (primaryAttackTimer <= 0f)
            {
                isPrimaryAttacking = false;
                Debug.Log($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Primary Attack End - Ready for next");
                weaponAnimator?.PlayIdle();
            }
        }

        if (isSecondaryAttacking)
        {
            secondaryAttackTimer -= Time.fixedDeltaTime;
            if (secondaryAttackTimer <= 0f)
            {
                isSecondaryAttacking = false;
                Debug.Log($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Secondary Attack End - Ready for next");
                weaponAnimator?.PlayIdle();
            }
        }
    }

    // ── 공격 상태 관리 ─────────────────────────

    public override bool IsPrimaryAttacking => isPrimaryAttacking;
    public override bool IsSecondaryAttacking => isSecondaryAttacking;
    public override bool CanMoveWhileSecondaryAttacking => canMoveWhileSecondaryAttacking;

    protected bool CanPrimaryAttack => !isPrimaryAttacking;
    protected bool CanSecondaryAttack => !isSecondaryAttacking;

    protected void StartPrimaryAttack(float duration)
    {
        isPrimaryAttacking = true;
        primaryAttackTimer = duration;
        primaryAttackDirection = transform.forward;  // weapon 자신의 forward 사용 (owner가 회전하지 않으므로)
        Debug.Log($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Primary Attack Start (duration: {duration})");
    }

    protected void StartSecondaryAttack(float duration)
    {
        isSecondaryAttacking = true;
        secondaryAttackTimer = duration;
        secondaryAttackDirection = transform.forward;
        Debug.Log($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Secondary Attack Start (duration: {duration})");
    }

    // ── 근접 공격 판정 ─────────────────────────

    protected void ExecuteMeleeAttack(float damage, float radius, float angle, float duration)
    {
        Vector3 origin = owner.transform.position;
        Vector3 forward = primaryAttackDirection;  // 공격 시작 시 저장한 방향 사용

        Debug.Log($"[MeleeWeapon] ExecuteMeleeAttack - forward: {forward}, angle: {Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg}°");

        // 공격 판정을 attackAuthority에 위임 (리슨 서버 구조)
        var request = new AttackRequest
        {
            origin = origin,
            forward = forward,
            damage = damage,
            radius = radius,
            angle = angle,
            duration = duration,
            targetLayer = targetLayer
        };
        attackAuthority.RequestAttack(request);

        // Gizmo용 저장
        lastAttackOrigin = origin;
        lastAttackForward = forward;
        lastAttackRadius = radius;
        lastAttackAngle = angle;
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
            // 런타임: 공격 중일 때 저장된 방향으로 시각화
            DrawAttackGizmos(lastAttackOrigin, primaryAttackDirection, lastAttackRadius, lastAttackAngle, Color.red);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying && !isPrimaryAttacking)
        {
            // 런타임: 공격 중이 아닐 때만 마지막 공격 범위 시각화
            DrawAttackGizmos(lastAttackOrigin, lastAttackForward, lastAttackRadius, lastAttackAngle, Color.red);
        }
    }

    private void DrawAttackGizmos(Vector3 origin, Vector3 forward, float radius, float angle, Color color)
    {
        // 구 (피격 범위)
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

    // ── 대시 ──────────────────────────────────

    public override void Dash(Vector2 direction)
    {
        // 대시 시 진행 중인 공격 취소
        if (isPrimaryAttacking || isSecondaryAttacking)
        {
            isPrimaryAttacking = false;
            isSecondaryAttacking = false;
            primaryAttackTimer = 0f;
            secondaryAttackTimer = 0f;
            Debug.Log($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Dash used - Attack cancelled");
            weaponAnimator?.PlayIdle();
        }

        StartDash(direction);
    }
}
