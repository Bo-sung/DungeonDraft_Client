using UnityEngine;

public class MinionEntity : PlayerEntity
{
    [SerializeField] private float detectRange = 8f;
    [SerializeField] private float attackRange = 2.5f;

    private AIController aiController;

    public string EnemyType { get; private set; }

    protected override void Awake()
    {
        base.Awake();
        aiController = GetComponent<AIController>();
    }

    /// <summary>적 데이터로 초기화 - 풀에서 꺼낼 때마다 호출</summary>
    public void InitializeAsEnemy(Enemy enemyData)
    {
        if (enemyData?.entityStatData == null)
        {
            DLog.Error("[MinionEntity] enemyData 또는 entityStatData가 null");
            return;
        }

        EnemyType = enemyData.enemyName;
        SetStatData(enemyData.entityStatData);

        if (enemyData.weaponData == null)
        {
            DLog.Error("[MinionEntity] weaponData가 null");
            return;
        }

        var weaponPrefab = ResourceManager.Instance.LoadWeapon(enemyData.weaponData.weaponName);
        if (weaponPrefab == null)
        {
            DLog.Error($"[MinionEntity] 무기 프리팹을 찾을 수 없음: {enemyData.weaponData.weaponName}");
            return;
        }

        var weapon = Instantiate(weaponPrefab, transform);

        if (weapon.Data == null)
        {
            var weaponData = ResourceManager.Instance.Table.GetWeaponTable().GetWeapon(enemyData.weaponData.weaponName);
            if (weaponData != null)
                weapon.SetWeaponData(weaponData);
        }

        EquipWeapon(weapon);

        // AI 초기화 (Start() 대신 여기서 처리 - 풀 재사용 시에도 동작)
        SetController(aiController);

        var targetPlayer = GameManager.Instance?.GetNearestPlayer(transform.position);
        if (targetPlayer == null)
            targetPlayer = FindFirstObjectByType<PlayerEntity>();

        if (targetPlayer == null)
        {
            DLog.Warning("[MinionEntity] 타겟 플레이어를 찾을 수 없음");
            return;
        }

        aiController.Initialize(targetPlayer.transform);
        aiController.ChangeState(new MinionIdleState(aiController, aiController, detectRange, attackRange));

        DLog.Info($"[MinionEntity] {enemyData.enemyName} 초기화 완료 - 무기: {enemyData.weaponData.weaponName}");
    }

    /// <summary>풀 반환 전 호출 - 상태 초기화</summary>
    public void ResetForPool()
    {
        ResetForPoolBase();
        EnemyType = null;
    }

    protected override void Die()
    {
        aiController?.ChangeState(new MinionDeadState(aiController, aiController));
        base.Die();
        DLog.Info("[MinionEntity] 쫄몹 사망");
    }
}
