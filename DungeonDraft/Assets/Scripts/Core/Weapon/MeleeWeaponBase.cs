using UnityEngine;

public abstract class MeleeWeaponBase : WeaponBase
{
    protected LayerMask targetLayer;

    // 怨듦꺽 ?곹깭
    protected bool isPrimaryAttacking;
    protected bool isSecondaryAttacking;
    protected float primaryAttackTimer;
    protected float secondaryAttackTimer;
    protected Vector3 primaryAttackDirection;  // 怨듦꺽 ?쒖옉 ?????
    protected Vector3 secondaryAttackDirection;  // 怨듦꺽2 ?쒖옉 ?????

    // 怨듦꺽2 以??대룞/諛⑺뼢 媛???щ? (臾닿린蹂??ㅼ젙)
    protected bool canMoveWhileSecondaryAttacking = false;
    protected bool canRotateWhileSecondaryAttacking = false;

    // ????곹깭
    protected bool isDashing;
    protected float dashTimer;
    protected Vector3 dashDirection;

    protected Rigidbody ownerRb;
    protected IAttackEffect attackEffect;
    protected IAttackAuthority attackAuthority;

    // Gizmo ?쒓컖?붿슜
    private Vector3 lastAttackOrigin;
    private Vector3 lastAttackForward;
    private float lastAttackRadius;
    private float lastAttackAngle;

    protected override void OnInitialize()
    {
        ownerRb = owner.GetComponent<Rigidbody>();
        // ?뚯쑀?먯쓽 ????곕씪 ?寃??덉씠???먮룞 ?ㅼ젙
        targetLayer = GameConstants.GetTargetLayerForOwner(owner.gameObject.layer);
        attackEffect = GetComponentInChildren<IAttackEffect>();

        // 怨듦꺽 ?먯젙 ?대떦??珥덇린??(由ъ뒯 ?쒕쾭 援ъ“)
        attackAuthority = GetComponent<IAttackAuthority>();
        if (attackAuthority == null)
            attackAuthority = gameObject.AddComponent<ListenServerAttackAuthority>();
    }

    protected virtual void FixedUpdate()
    {
        if (isDashing)
            UpdateDash();

        UpdateWeaponCooldowns(Time.fixedDeltaTime);

        // 怨듦꺽 ??대㉧ 媛깆떊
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
    }

    // ?? 怨듦꺽 ?곹깭 愿由??????????????????????????

    public override bool IsPrimaryAttacking => isPrimaryAttacking;
    public override bool IsSecondaryAttacking => isSecondaryAttacking;
    public override bool CanMoveWhileSecondaryAttacking => canMoveWhileSecondaryAttacking;

    protected bool CanPrimaryAttack => !isPrimaryAttacking && CanUsePrimary;
    protected bool CanSecondaryAttack => !isSecondaryAttacking && CanUseSecondary;

    protected void StartPrimaryAttack(float duration)
    {
        isPrimaryAttacking = true;
        primaryAttackTimer = duration;
        primaryAttackDirection = transform.forward;  // weapon ?먯떊??forward ?ъ슜 (owner媛 ?뚯쟾?섏? ?딆쑝誘濡?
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

    // ?? 洹쇱젒 怨듦꺽 ?먯젙 ?????????????????????????

    protected void ExecuteMeleeAttack(float damage, float radius, float angle, float duration)
    {
        Vector3 origin = owner.transform.position;
        Vector3 forward = isSecondaryAttacking ? secondaryAttackDirection : primaryAttackDirection;

        DLog.Combat($"[MeleeWeapon] ExecuteMeleeAttack - forward: {forward}, angle: {Mathf.Atan2(forward.x, forward.z) * Mathf.Rad2Deg}째");

        // 怨듦꺽 ?먯젙??attackAuthority???꾩엫 (由ъ뒯 ?쒕쾭 援ъ“)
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

        // Gizmo?????
        lastAttackOrigin = origin;
        lastAttackForward = forward;
        lastAttackRadius = radius;
        lastAttackAngle = angle;
    }

    // ?? ???怨듯넻 ?????????????????????????????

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
            // ?먮뵒?? ?꾩옱 ?곗씠?곕줈 ?쒓컖??
            if (data != null)
            {
                Vector3 origin = transform.position;
                Vector3 forward = transform.forward;
                DrawAttackGizmos(origin, forward, data.primaryRadius, data.primaryAngle, Color.yellow);
            }
        }
        else if (isPrimaryAttacking)
        {
            // ?고??? 怨듦꺽 以묒씪 ????λ맂 諛⑺뼢?쇰줈 ?쒓컖??
            DrawAttackGizmos(lastAttackOrigin, primaryAttackDirection, lastAttackRadius, lastAttackAngle, Color.red);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (Application.isPlaying && !isPrimaryAttacking)
        {
            // ?고??? 怨듦꺽 以묒씠 ?꾨땺 ?뚮쭔 留덉?留?怨듦꺽 踰붿쐞 ?쒓컖??
            DrawAttackGizmos(lastAttackOrigin, lastAttackForward, lastAttackRadius, lastAttackAngle, Color.red);
        }
    }

    private void DrawAttackGizmos(Vector3 origin, Vector3 forward, float radius, float angle, Color color)
    {
        // 援?(?쇨꺽 踰붿쐞)
        Gizmos.color = new Color(color.r, color.g, color.b, 0.2f);
        Gizmos.DrawWireSphere(origin, radius);

        // 遺梨꾧섦 (媛곷룄 踰붿쐞)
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

        // ?앹젏 (醫뚯륫)
        Vector3 leftDir = Quaternion.AngleAxis(-angle * 0.5f, Vector3.up) * forward;
        Vector3 leftPoint = origin + leftDir * radius;
        Gizmos.DrawLine(origin, leftPoint);
    }

    // ?? ?????????????????????????????????????

    public override void Dash(Vector2 direction)
    {
        // ?????吏꾪뻾 以묒씤 怨듦꺽 痍⑥냼
        if (isPrimaryAttacking || isSecondaryAttacking)
        {
            isPrimaryAttacking = false;
            isSecondaryAttacking = false;
            primaryAttackTimer = 0f;
            secondaryAttackTimer = 0f;
            DLog.Info($"[{System.DateTime.Now:HH:mm:ss.fff}] [MeleeWeapon] Dash used - Attack cancelled");
            weaponAnimator?.PlayIdle();
        }

        StartDash(direction);
    }
}

