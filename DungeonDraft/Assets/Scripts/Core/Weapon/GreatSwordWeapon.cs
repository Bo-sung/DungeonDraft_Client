using UnityEngine;

public class GreatSwordWeapon : MeleeWeaponBase
{
    private float chargeTime;

    protected override void OnInitialize()
    {
        base.OnInitialize();
        // 李⑥? 怨듦꺽? ?먮━ 怨좎젙
        canMoveWhileSecondaryAttacking = false;
        canRotateWhileSecondaryAttacking = false;
    }

    // ?? Primary (媛뺥?) ?????????????????????????

    public override void PrimaryAttack()
    {
        if (!CanPrimaryAttack) return;

        StartPrimaryAttack(data.primaryDuration);
        weaponAnimator?.TriggerAttackPrimary();
        ExecuteMeleeAttack(data.primaryDamage, data.primaryRadius, data.primaryAngle, data.primaryDuration);
        DLog.Info("[Greatsword] 媛뺥?");
    }

    public override void PrimaryAttackHeld(float holdTime) { }
    public override void PrimaryAttackRelease(float holdTime) { }

    // ?? Secondary (李⑥? 怨듦꺽) ??????????????????

    public override void SecondaryAttack()
    {
        chargeTime = 0f;
        DLog.Info("[Greatsword] 李⑥? ?쒖옉");
    }

    public override void SecondaryAttackHeld(float holdTime)
    {
        chargeTime = holdTime;
    }

    public override void SecondaryAttackRelease(float holdTime)
    {
        if (!CanSecondaryAttack) return;

        StartSecondaryAttack(data.secondaryDuration);
        weaponAnimator?.TriggerAttackSecondary();

        float damageMultiplier = Mathf.Clamp(holdTime, 1f, 3f);
        ExecuteMeleeAttack(
            data.secondaryDamage * damageMultiplier,
            data.secondaryRadius,
            data.secondaryAngle,
            data.secondaryDuration);
        DLog.Info($"[Greatsword] 李⑥? 怨듦꺽 / 諛곗쑉: {damageMultiplier}");
    }

    // ?? Dash (留됯퀬 ?ㅻ줈 ?ㅽ뀦) ??????????????????

    public override void Dash(Vector2 direction)
    {
        if (isDashing) return;

        // 怨듦꺽 以묒씠硫?痍⑥냼
        if (isPrimaryAttacking || isSecondaryAttacking)
        {
            isPrimaryAttacking = false;
            isSecondaryAttacking = false;
            primaryAttackTimer = 0f;
            secondaryAttackTimer = 0f;
            chargeTime = 0f;
            weaponAnimator?.PlayIdle();
            DLog.Info("[Greatsword] ???- 怨듦꺽 痍⑥냼");
        }

        StartDash(-direction); // ?ㅻ줈 ?대룞
        DLog.Info("[Greatsword] ?ㅻ줈 ?ㅽ뀦");
    }
}

