using UnityEngine;

/// <summary>
/// 권총+방패 전용 애니메이터
///
/// 설명:
/// - WeaponAnimator 상속
/// - 모드 전환 애니메이션 지원
/// - Melee 모드 진입 시: "ModeSwitch" 클립 재생
/// - Ranged 모드 진입 시: "Idle" 플레이
/// </summary>
public class PistolShieldWeaponAnimator : WeaponAnimator
{
    [SerializeField] private AnimationClip modeSwitchClip;

    private void Awake()
    {
        // 기본 WeaponAnimator의 Awake는 호출 안 됨 (여기서 오버라이드)
        if (!TryGetComponent<Animation>(out var ani))
            ani = GetComponentInChildren<Animation>();

        if (ani == null)
        {
            DLog.Warning($"[PistolShieldWeaponAnimator] {gameObject.name} Animation 컴포넌트 없음");
            return;
        }

        // 기본 클립들 추가 (WeaponAnimator 방식 준용)
        if (TryGetComponent<WeaponAnimator>(out var baseAnimator))
        {
            // 리플렉션으로 기본 클립들을 가져올 수도 있지만, 프리펩에서 직접 설정하는 게 낫음
        }

        // 모드 전환 클립 추가
        if (modeSwitchClip != null)
            ani.AddClip(modeSwitchClip, "ModeSwitch");
    }

    /// <summary>
    /// 모드 전환 애니메이션 재생
    /// </summary>
    /// <param name="isMelee">true = Melee 모드 (방패 들기), false = Ranged 모드 (방패 내리기)</param>
    public void PlayModeSwitch(bool isMelee)
    {
        if (isMelee)
        {
            PlayAnimationInternal("ModeSwitch");
            DLog.Info($"[{System.DateTime.Now:HH:mm:ss.fff}] [PistolShieldAnimator] Melee 모드 진입 - ModeSwitch 재생");
        }
        else
        {
            PlayIdle();
            DLog.Info($"[{System.DateTime.Now:HH:mm:ss.fff}] [PistolShieldAnimator] Ranged 모드 진입 - Idle");
        }
    }

    /// <summary>
    /// 내부 애니메이션 재생 (기본 WeaponAnimator PlayAnimation 대신)
    /// </summary>
    private void PlayAnimationInternal(string clipName)
    {
        if (!TryGetComponent<Animation>(out var ani))
        {
            ani = GetComponentInChildren<Animation>();
            if (ani == null)
            {
                DLog.Warning($"[PistolShieldWeaponAnimator] {gameObject.name} Animation 컴포넌트 없음");
                return;
            }
        }

        if (ani[clipName] == null)
        {
            DLog.Warning($"[PistolShieldWeaponAnimator] '{clipName}' 클립을 찾을 수 없음");
            return;
        }

        ani[clipName].speed = 1f;
        ani.Play(clipName, PlayMode.StopSameLayer);
    }
}
