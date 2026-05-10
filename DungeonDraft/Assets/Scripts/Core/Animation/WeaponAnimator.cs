using UnityEngine;

public class WeaponAnimator : MonoBehaviour, IWeaponAnimator
{
    [SerializeField] private Animation ani;
    [SerializeField] private float attackAnimationSpeed = 1.5f;

    [SerializeField] private AnimationClip idleClip;
    [SerializeField] private AnimationClip attackPrimaryClip;
    [SerializeField] private AnimationClip attackSecondaryClip;
    [SerializeField] private AnimationClip dashClip;

    protected virtual void Awake()
    {
        if (ani == null)
        {
            if (!TryGetComponent<Animation>(out ani))
                ani = GetComponentInChildren<Animation>();

            if (ani == null)
                DLog.Warning($"[WeaponAnimator] {gameObject.name} Animation 컴포넌트 없음");
        }

        // 클립들을 동적으로 추가
        if (ani != null)
        {
            if (idleClip != null)
                ani.AddClip(idleClip, "Idle");
            if (attackPrimaryClip != null)
                ani.AddClip(attackPrimaryClip, "AttackPrimary");
            if (attackSecondaryClip != null)
                ani.AddClip(attackSecondaryClip, "AttackSecondary");
            if (dashClip != null)
                ani.AddClip(dashClip, "Dash");
        }
    }

    public virtual void SetMovement(Vector2 input)
    {
        // Movement handled by code state management, not animation blending
    }

    public virtual void SetAim(Vector2 aimDir)
    {
        if (aimDir == Vector2.zero) return;
        Vector3 lookDir = new Vector3(aimDir.x, 0f, aimDir.y);
        transform.rotation = Quaternion.LookRotation(lookDir);
    }

    public virtual void TriggerAttackPrimary()
    {
        PlayAnimation("AttackPrimary");
    }

    public virtual void TriggerAttackSecondary()
    {
        PlayAnimation("AttackSecondary");
    }

    public void TriggerDash()
    {
        PlayAnimation("Dash");
    }

    public void PlayIdle()
    {
        PlayAnimation("Idle");
    }

    protected void PlayAnimation(string clipName)
    {
        if (ani == null)
        {
            DLog.Warning($"[WeaponAnimator] {gameObject.name} Animation 컴포넌트 없음");
            return;
        }

        if (string.IsNullOrEmpty(clipName))
        {
            DLog.Warning($"[WeaponAnimator] {gameObject.name} 클립명이 설정되지 않음");
            return;
        }

        if (ani[clipName] == null)
        {
            DLog.Warning($"[WeaponAnimator] {gameObject.name} '{clipName}' 클립을 찾을 수 없음. " +
                           $"Animation 컴포넌트의 Animations 리스트에 해당 클립이 등록되어 있는지 확인하세요.");
            return;
        }

        // 공격 애니메이션에만 배속 적용 (AttackPrimary, AttackSecondary, AttackPrimary1~3 등 포함)
        if (clipName.StartsWith("Attack"))
        {
            ani[clipName].speed = attackAnimationSpeed;
        }
        else
        {
            ani[clipName].speed = 1f;
        }

        DLog.Info($"[{System.DateTime.Now:HH:mm:ss.fff}] [WeaponAnimator] {gameObject.name} Play Animation: '{clipName}' (speed: {ani[clipName].speed})");
        ani.Play(clipName, PlayMode.StopSameLayer);
    }
}
