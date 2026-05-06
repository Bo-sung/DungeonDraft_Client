using UnityEngine;

/// <summary>
/// 게임 데이터 테이블 관리 (ResourceManager의 하위 매니저)
///
/// 역할:
/// - 모든 테이블(WeaponTable, SkillTable 등) 중앙 관리
/// - 테이블 로드 및 캐싱
/// - 테이블 조회 API 제공
/// </summary>
public class TableManager
{
    private WeaponTable weaponTable;
    private SkillTable skillTable;
    private EntityStatsTable entityStatsTable;
    private EnemyTable enemyTable;
    private StageTable stageTable;

    public TableManager()
    {
        DLog.Info("[TableManager] 인스턴스 생성");
    }

    private T LoadTable<T>(string path) where T : ScriptableObject
    {
        var table = Resources.Load<T>(path);
        if (table != null)
            DLog.Info($"[TableManager] ✓ {typeof(T).Name} 로드 완료");
        else
            DLog.Warning($"[TableManager] ✗ {typeof(T).Name} 로드 실패");
        return table;
    }

    private bool TryLoadTable<T>(string path, out T table) where T : ScriptableObject
    {
        table = Resources.Load<T>(path);

        if (table != null)
        {
            DLog.Info($"[TableManager] ✓ {typeof(T).Name} 로드 완료");
            return true;
        }
        else
        {
            DLog.Warning($"[TableManager] ✗ {typeof(T).Name} 로드 실패");
            return false;
        }
    }

    /// <summary>모든 테이블 로드</summary>
    public void Initialize()
    {
        DLog.Info("[TableManager] 테이블 초기화 중...");

        if (!TryLoadTable(GameConstants.PATH_WEAPON_TABLE, out weaponTable))
            DLog.Error("[TableManager] 무기 테이블 로드 실패");

        if (!TryLoadTable(GameConstants.PATH_SKILL_TABLE, out skillTable))
            DLog.Error("[TableManager] 스킬 테이블 로드 실패");

        if (!TryLoadTable(GameConstants.PATH_ENTITY_STATS_TABLE, out entityStatsTable))
            DLog.Error("[TableManager] 엔티티 스탯 테이블 로드 실패");

        if (!TryLoadTable(GameConstants.PATH_ENEMY_TABLE, out enemyTable))
            DLog.Error("[TableManager] 적 테이블 로드 실패");

        if (!TryLoadTable(GameConstants.PATH_STAGE_TABLE, out stageTable))
            DLog.Error("[TableManager] 스테이지 테이블 로드 실패");

        if (skillTable != null)
            skillTable.Initialize();

        DLog.Info("[TableManager] 테이블 초기화 완료");
    }

    // ── 테이블 조회 ────

    public WeaponTable GetWeaponTable() => weaponTable;
    public SkillTable GetSkillTable() => skillTable;
    public EntityStatsTable GetEntityStatsTable() => entityStatsTable;
    public EnemyTable GetEnemyTable() => enemyTable;
    public StageTable GetStageTable() => stageTable;
}
