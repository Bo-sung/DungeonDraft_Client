using UnityEngine;

public class ListenServerAttackAuthority : MonoBehaviour, IAttackAuthority
{
    private IAttackEffect attackEffect;

    private void Awake()
    {
        attackEffect = GetComponentInChildren<IAttackEffect>();
    }

    public void ShowEffect(AttackRequest request)
    {
        DLog.Info($"[ListenServer] ShowEffect - forward: {request.forward}, yRot: {Mathf.Atan2(request.forward.x, request.forward.z) * Mathf.Rad2Deg}°");
        attackEffect?.Show(new AttackEffectData
        {
            type = AttackEffectType.Cone,
            origin = request.origin,
            forward = request.forward,
            radius = request.radius,
            angle = request.angle,
            duration = request.duration
        });
    }

    public void RequestAttack(AttackRequest request)
    {
        // 현재: 로컬에서 직접 실행 (싱글플레이). 이펙트는 ShowEffect()에서 이미 표시됨.
        ExecuteDamageLocally(request);

        // 미래: isHost 체크
        // if (isHost)
        // {
        //     ExecuteDamageLocally(request);
        //     RpcManager.InvokeOnAll("OnAttackExecuted", request);
        // }
        // else
        // {
        //     RpcManager.InvokeOnHost("HostExecuteAttack", request);
        // }
    }

    private void ExecuteDamageLocally(AttackRequest request)
    {
        Vector3 origin = request.origin;
        var targets = AttackHitDetector.DetectDamageablesInSphere(origin, request.radius, request.targetLayer);

        foreach (var target in targets)
        {
            var targetEntity = (target as BaseEntity);
            if (targetEntity == null) continue;

            Vector3 dir = (targetEntity.transform.position - origin).normalized;
            float hitAngle = Vector3.Angle(request.forward, dir);

            if (hitAngle <= request.angle * 0.5f)
                target.TakeDamage(request.damage, origin);
        }
    }
}
