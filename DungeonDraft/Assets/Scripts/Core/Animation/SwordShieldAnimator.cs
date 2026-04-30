using System.Collections;
using UnityEngine;

public class SwordShieldAnimator : WeaponAnimator
{
    [SerializeField] public Transform swordBone;
    [SerializeField] public Transform shieldBone;

    [Header("공격 애니메이션")]
    [SerializeField] private float animationSpeed = 1.0f;
    private float primaryAttackDuration = 0.5f;
    private float secondaryAttackDuration = 0.6f;
    private float returnDuration = 0.3f;

    private Quaternion swordIdleRot;
    private Quaternion shieldIdleRot;

    private Coroutine currentAttackCoroutine;

    private void Awake()
    {
        CacheIdleRotations();
        // animationSpeed에 따라 Duration 조정
        primaryAttackDuration = 0.5f / animationSpeed;
        secondaryAttackDuration = 0.6f / animationSpeed;
        returnDuration = 0.3f / animationSpeed;
    }

    public void CacheIdleRotations()
    {
        if (swordBone != null)
            swordIdleRot = swordBone.localRotation;
        else
            Debug.LogError("[SwordShieldAnimator] Sword Bone 미연결!");

        if (shieldBone != null)
            shieldIdleRot = shieldBone.localRotation;
        else
            Debug.LogError("[SwordShieldAnimator] Shield Bone 미연결!");
    }

    public override void TriggerAttackPrimary()
    {
        Debug.Log("[SwordShieldAnimator] Primary Attack 시작");
        base.TriggerAttackPrimary();
        StopCurrentAttack();
        currentAttackCoroutine = StartCoroutine(PlayPrimaryAttack());
    }

    public override void TriggerAttackSecondary()
    {
        base.TriggerAttackSecondary();
        StopCurrentAttack();
        currentAttackCoroutine = StartCoroutine(PlaySecondaryAttack());
    }

    private IEnumerator PlayPrimaryAttack()
    {
        Debug.Log("[SwordShieldAnimator] PlayPrimaryAttack 코루틴 시작");
        Debug.Log($"[SwordShieldAnimator] swordBone: {swordBone}, idle rot: {swordIdleRot}");

        // 우상단에서 좌하단으로 휘두르기
        Quaternion startRot = swordIdleRot;
        Quaternion endRot = Quaternion.Euler(45f, -45f, 0f);

        float elapsed = 0f;
        while (elapsed < primaryAttackDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / primaryAttackDuration);

            Debug.Log($"[SwordShieldAnimator] 회전 중: t={t}, rot={swordBone.localRotation}");
            swordBone.localRotation = Quaternion.Lerp(startRot, endRot, t);
            yield return null;
        }

        swordBone.localRotation = endRot;

        // 복귀 애니메이션
        yield return new WaitForSeconds(0.1f);
        yield return StartCoroutine(ReturnToIdle(swordBone, endRot, swordIdleRot));
    }

    private IEnumerator PlaySecondaryAttack()
    {
        // 칼을 아래로 내리고 방패를 정면으로 내미는 모션
        Quaternion swordDown = Quaternion.Euler(90f, 0f, 0f);
        Quaternion shieldForward = Quaternion.identity;

        float elapsed = 0f;
        while (elapsed < secondaryAttackDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / secondaryAttackDuration);

            swordBone.localRotation = Quaternion.Lerp(swordIdleRot, swordDown, t);
            shieldBone.localRotation = Quaternion.Lerp(shieldIdleRot, shieldForward, t);
            yield return null;
        }

        swordBone.localRotation = swordDown;
        shieldBone.localRotation = shieldForward;

        // 복귀 애니메이션
        yield return new WaitForSeconds(0.2f);
        elapsed = 0f;
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / returnDuration);

            swordBone.localRotation = Quaternion.Lerp(swordDown, swordIdleRot, t);
            shieldBone.localRotation = Quaternion.Lerp(shieldForward, shieldIdleRot, t);
            yield return null;
        }

        swordBone.localRotation = swordIdleRot;
        shieldBone.localRotation = shieldIdleRot;
    }

    private IEnumerator ReturnToIdle(Transform bone, Quaternion fromRot, Quaternion toRot)
    {
        float elapsed = 0f;
        while (elapsed < returnDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / returnDuration);
            bone.localRotation = Quaternion.Lerp(fromRot, toRot, t);
            yield return null;
        }
        bone.localRotation = toRot;
    }

    private void StopCurrentAttack()
    {
        if (currentAttackCoroutine != null)
            StopCoroutine(currentAttackCoroutine);
        currentAttackCoroutine = null;
    }
}
