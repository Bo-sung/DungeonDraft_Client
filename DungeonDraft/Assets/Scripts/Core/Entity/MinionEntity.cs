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
            DLog.Warning("[MinionEntity] 타겟 플레이어를 찾을 수 없음");
            return;
        }

        aiController.Initialize(targetPlayer.transform);
        aiController.ChangeState(new MinionIdleState(aiController, aiController, detectRange, attackRange));
    }

    /// <summary>적 데이터로 초기화 (RoomManager에서 호출)</summary>
    public void InitializeAsEnemy(Enemy enemyData)
    {
        if (enemyData?.entityStatData == null)
        {
            DLog.Error("[MinionEntity] enemyData 또는 entityStatData가 null");
            return;
        }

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

        // 프리펩 로드 시 데이터가 null인 경우 런타임에 설정
        if (weapon.Data == null)
        {
            var weaponData = ResourceManager.Instance.Table.GetWeaponTable().GetWeapon(enemyData.weaponData.weaponName);
            if (weaponData != null)
                weapon.SetWeaponData(weaponData);
        }

        EquipWeapon(weapon);

        DLog.Info($"[MinionEntity] {enemyData.enemyName} 초기화 완료 - 무기: {enemyData.weaponData.weaponName}");
    }

    protected override void Die()
    {
        aiController?.ChangeState(new MinionDeadState(aiController, aiController));
        base.Die();
        DLog.Info("[MinionEntity] 쫄몹 사망");
    }
}
