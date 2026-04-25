using System;
using UnityEngine;

public class MinionEntity : PlayerEntity
{
    [SerializeField] private float detectRange = 8f;
    [SerializeField] private float attackRange = 1.5f;

    private AIController aiController;

    protected override void Awake()
    {
        base.Awake();
        aiController = GetComponent<AIController>();
    }

    private void Start()
    {
        SetController(aiController);

        // GameManager에서 가장 가까운 플레이어 참조 (또는 직접 찾기)
        var targetPlayer = GameManager.Instance?.GetNearestPlayer(transform.position);
        if (targetPlayer == null)
            targetPlayer = FindFirstObjectByType<PlayerEntity>();

        if (targetPlayer == null)
        {
            Debug.LogWarning("[MinionEntity] 타겟 플레이어를 찾을 수 없음");
            return;
        }

        aiController.Initialize(targetPlayer.transform);
        aiController.ChangeState(new MinionIdleState(aiController, aiController, detectRange, attackRange));
    }

    protected override void Die()
    {
        aiController?.ChangeState(new MinionDeadState(aiController, aiController));
        base.Die();
        Debug.Log("[MinionEntity] 쫄몹 사망");
    }
}
