using UnityEngine;

/// <summary>
/// 공격 범위 시각화 (AttackRangeRenderer에 위임)
///
/// 역할:
/// - IAttackEffect 인터페이스 구현
/// - Show() 호출 시 AttackRangeRenderer에 등록
/// - OnDisable 시 자동 해제 (풀 반환 시)
/// </summary>
public class RuntimeAttackEffect : MonoBehaviour, IAttackEffect
{
    private int registeredId = -1;

    public void Show(AttackEffectData data)
    {
        // 기존 등록이 있으면 해제
        if (registeredId >= 0)
            AttackRangeRenderer.Instance?.Unregister(registeredId);

        // AttackRangeRenderer에 등록
        registeredId = AttackRangeRenderer.Instance?.Register(data) ?? -1;
    }

    private void OnDisable()
    {
        // 이 프리팹이 풀에 반환(SetActive false)될 때 자동 해제
        if (registeredId < 0) return;

        AttackRangeRenderer.Instance?.Unregister(registeredId);
        registeredId = -1;
    }
}
