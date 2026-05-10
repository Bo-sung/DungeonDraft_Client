using UnityEngine;

/// <summary>
/// 피해 데이터 구조체
///
/// 설명:
/// - TakeDamage 시 전달되는 모든 정보를 묶음
/// - 넉백(Knockback), 기절(Stun) 등 상태 이상(CC) 파라미터 포함
/// - 기본값(0)으로 설정하면 해당 효과 미적용
///
/// 사용 예시:
/// var context = new DamageContext { damage = 10f, knockbackForce = 20f, stunDuration = 0.5f };
/// entity.TakeDamage(context);
/// </summary>
public struct DamageContext
{
    /// <summary>입력 피해량 (방어력, 블록 등으로 감소됨)</summary>
    public float damage;

    /// <summary>공격 원점 (방패 블록 판정, 넉백 방향 계산에 사용)</summary>
    public Vector3 attackOrigin;

    /// <summary>넉백 강도 (0 = 넉백 없음, > 0 = Impulse 적용)</summary>
    public float knockbackForce;

    /// <summary>기절 지속 시간 (초). 0 = 기절 없음</summary>
    public float stunDuration;

    /// <summary>
    /// 기본 피해 데이터 생성 (CC 효과 없음)
    /// </summary>
    public static DamageContext Basic(float damage, Vector3 origin = default) =>
        new DamageContext
        {
            damage = damage,
            attackOrigin = origin,
            knockbackForce = 0f,
            stunDuration = 0f
        };
}
