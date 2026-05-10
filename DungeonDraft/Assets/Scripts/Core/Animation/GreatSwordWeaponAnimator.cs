using UnityEngine;

public class GreatSwordWeaponAnimator : WeaponAnimator
{
    [Header("3단 콤보 클립")]
    [SerializeField] private AnimationClip attackPrimaryClip1;
    [SerializeField] private AnimationClip attackPrimaryClip2;
    [SerializeField] private AnimationClip attackPrimaryClip3;

    private Animation _ani;
    private int _comboIndex;

    protected override void Awake()
    {
        base.Awake();

        _ani = GetComponent<Animation>();
        if (_ani == null) _ani = GetComponentInChildren<Animation>();

        if (_ani == null)
        {
            DLog.Warning($"[GreatSwordWeaponAnimator] {gameObject.name} Animation 컴포넌트 없음");
            return;
        }

        if (attackPrimaryClip1 != null) _ani.AddClip(attackPrimaryClip1, "AttackPrimary1");
        else DLog.Warning($"[GreatSwordWeaponAnimator] {gameObject.name} attackPrimaryClip1 미설정");

        if (attackPrimaryClip2 != null) _ani.AddClip(attackPrimaryClip2, "AttackPrimary2");
        else DLog.Warning($"[GreatSwordWeaponAnimator] {gameObject.name} attackPrimaryClip2 미설정");

        if (attackPrimaryClip3 != null) _ani.AddClip(attackPrimaryClip3, "AttackPrimary3");
        else DLog.Warning($"[GreatSwordWeaponAnimator] {gameObject.name} attackPrimaryClip3 미설정");
    }

    public override void TriggerAttackPrimary()
    {
        _comboIndex = (_comboIndex % 3) + 1;
        string clipName = $"AttackPrimary{_comboIndex}";

        if (_ani != null && _ani[clipName] == null)
        {
            if (_comboIndex != 1)
            {
                DLog.Warning($"[GreatSwordWeaponAnimator] {clipName} 없음, AttackPrimary1로 fallback");
                _comboIndex = 1;
                clipName = "AttackPrimary1";
            }

            if (_ani["AttackPrimary1"] == null)
            {
                DLog.Warning($"[GreatSwordWeaponAnimator] AttackPrimary1 없음, AttackPrimary로 fallback");
                _comboIndex = 0;
                base.TriggerAttackPrimary();
                return;
            }
        }

        PlayAnimation(clipName);
        DLog.Combat($"[GreatSwordWeaponAnimator] 콤보 {_comboIndex}타 ({clipName})");
    }

    /// <summary>현재 콤보 타수 (1~3). GreatSwordWeapon이 판정 데이터 선택에 사용.</summary>
    public int ComboIndex => _comboIndex;

    public void ResetCombo()
    {
        _comboIndex = 0;
        DLog.Verbose($"[GreatSwordWeaponAnimator] 콤보 리셋");
    }
}
