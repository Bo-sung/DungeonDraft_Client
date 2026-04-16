using UnityEngine;

public class MinionEntity : PlayerEntity
{
    [SerializeField] private Transform playerRef;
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
        aiController.Initialize(playerRef.transform);
        aiController.ChangeState(
            new MinionIdleState(aiController, aiController, detectRange, attackRange));
    }

    protected override void Die()
    {
        base.Die();
        aiController?.ChangeState(new MinionDeadState(aiController, aiController));
        Debug.Log("[MinionEntity] 쫄몹 사망");
        // 추후 드롭 / 오브젝트 풀 반환 연결
    }
}
