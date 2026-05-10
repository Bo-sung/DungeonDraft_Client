public interface IAttackAuthority
{
    // 공격 범위 이펙트 즉시 표시 (데미지 판정 없음)
    void ShowEffect(AttackRequest request);
    // 데미지 판정만 실행 (이펙트 없음)
    void RequestAttack(AttackRequest request);
}
