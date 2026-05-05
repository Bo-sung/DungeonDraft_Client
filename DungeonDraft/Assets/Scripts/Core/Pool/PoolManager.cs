using DungeonDraft.Skill;
using UnityEngine;

/// <summary>
/// 풀 매니저 (마스터)
///
/// 설명:
/// - 모든 풀링 시스템 중앙 관리
/// - 하위 풀: ProjectilePool, GroundEffectPool
/// - Singleton 패턴
/// - 게임 루프에서 모든 풀 Update 호출
///
/// 사용 예시:
/// var projectile = PoolManager.Projectile.Get<SkillProjectile>();
/// var ground = PoolManager.GroundEffect.Get<FireGround>();
/// </summary>
public class PoolManager : MonoBehaviour
{
    private static PoolManager instance;

    [SerializeField] private ProjectilePool projectilePool;
    [SerializeField] private GroundEffectPool groundEffectPool;
    [SerializeField] private MinionEntityPool minionEntityPool;

    private bool minionTypesRegistered = false;

    // ===== Singleton =====

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            DLog.Warning("[PoolManager] Instance already exists. Destroying duplicate.");
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        // 하위 풀 찾기
        if (projectilePool == null)
            projectilePool = GetComponentInChildren<ProjectilePool>();
        if (groundEffectPool == null)
            groundEffectPool = GetComponentInChildren<GroundEffectPool>();
        if (minionEntityPool == null)
            minionEntityPool = GetComponentInChildren<MinionEntityPool>();

        if (projectilePool == null || groundEffectPool == null || minionEntityPool == null)
        {
            DLog.Error("[PoolManager] Missing pool components! Make sure ProjectilePool, GroundEffectPool, and MinionEntityPool exist.");
            return;
        }

        // Projectile과 GroundEffect는 즉시 초기화 (리소스 로드)
        RegisterProjectileTypes();
        RegisterGroundEffectTypes();
        // MinionEntity 풀은 지연 초기화 (TableManager 초기화 후 호출됨)
    }

    // ===== Pool Initialization (지연 초기화) =====

    /// <summary>MinionEntity 풀 초기화 (지연 호출)</summary>
    private void EnsureMinionTypesRegistered()
    {
        if (minionTypesRegistered)
            return;

        DLog.Info("[PoolManager] MinionEntity 풀 초기화 (지연)");
        RegisterMinionEntityTypes();
        minionTypesRegistered = true;
    }

    private void RegisterProjectileTypes()
    {
        var skillPrefab = ResourceManager.Instance.LoadProjectile("SkillProjectile");
        if (skillPrefab != null)
            projectilePool.RegisterType<SkillProjectile>(skillPrefab, 20);

        var arrowPrefab = ResourceManager.Instance.LoadProjectile("ArrowProjectile");
        if (arrowPrefab != null)
            projectilePool.RegisterType<ArrowProjectile>(arrowPrefab, 30);

        var monsterPrefab = ResourceManager.Instance.LoadProjectile("MonsterProjectile");
        if (monsterPrefab != null)
            projectilePool.RegisterType<MonsterProjectile>(monsterPrefab, 20);

        var bossPrefab = ResourceManager.Instance.LoadProjectile("BossProjectile");
        if (bossPrefab != null)
            projectilePool.RegisterType<BossProjectile>(bossPrefab, 15);
    }

    private void RegisterGroundEffectTypes()
    {
        var firePrefab = ResourceManager.Instance.LoadEffect("FireGround");
        if (firePrefab != null)
            groundEffectPool.RegisterType<FireGround>(firePrefab, 20);

        var poisonPrefab = ResourceManager.Instance.LoadEffect("PoisonGround");
        if (poisonPrefab != null)
            groundEffectPool.RegisterType<PoisonGround>(poisonPrefab, 20);

        var icePrefab = ResourceManager.Instance.LoadEffect("IceGround");
        if (icePrefab != null)
            groundEffectPool.RegisterType<IceGround>(icePrefab, 20);
    }

    private void RegisterMinionEntityTypes()
    {
        DLog.Info("[PoolManager] RegisterMinionEntityTypes() 시작");

        var enemyTable = ResourceManager.Instance.Table.GetEnemyTable();
        if (enemyTable == null)
        {
            DLog.Error("[PoolManager] EnemyTable을 로드할 수 없음");
            return;
        }
        DLog.Info("[PoolManager] ✓ EnemyTable 로드 완료");

        var enemies = enemyTable.GetAllEnemies();
        DLog.Info($"[PoolManager] 적 개수: {enemies?.Length ?? 0}");

        if (enemies == null || enemies.Length == 0)
        {
            DLog.Error("[PoolManager] enemies 배열이 null 또는 비어있음");
            return;
        }

        int registeredCount = 0;
        foreach (var enemy in enemies)
        {
            if (enemy == null)
            {
                DLog.Warning("[PoolManager] null enemy 발견");
                continue;
            }

            DLog.Info($"[PoolManager] 검사: {enemy.enemyName}, minionPrefab = {(enemy.minionPrefab != null ? "✓ 있음" : "✗ null")}");

            if (enemy.minionPrefab != null)
            {
                minionEntityPool.RegisterType(enemy.enemyName, enemy.minionPrefab, 3);
                registeredCount++;
                DLog.Info($"[PoolManager] ✓ {enemy.enemyName} 풀 생성 완료");
            }
            else
            {
                DLog.Warning($"[PoolManager] {enemy.enemyName} - minionPrefab이 설정되지 않음");
            }
        }

        DLog.Info($"[PoolManager] MinionEntityPool 초기화 완료: {registeredCount}개 적 등록");
    }

    // ===== Update Loop =====

    private void Update()
    {
        projectilePool.UpdateProjectiles(Time.deltaTime);
        groundEffectPool.UpdateEffects(Time.deltaTime);
    }

    // ===== Static Access =====

    public static ProjectilePool Projectile
    {
        get
        {
            if (instance == null)
            {
                DLog.Error("[PoolManager] PoolManager not initialized!");
                return null;
            }
            return instance.projectilePool;
        }
    }

    public static GroundEffectPool GroundEffect
    {
        get
        {
            if (instance == null)
            {
                DLog.Error("[PoolManager] PoolManager not initialized!");
                return null;
            }
            return instance.groundEffectPool;
        }
    }

    public static MinionEntityPool Minion
    {
        get
        {
            if (instance == null)
            {
                DLog.Error("[PoolManager] PoolManager not initialized!");
                return null;
            }
            instance.EnsureMinionTypesRegistered();
            return instance.minionEntityPool;
        }
    }

    // ===== Monitoring =====

    public static void LogAllPoolStatus()
    {
        if (instance == null) return;
        instance.projectilePool.LogPoolStatus();
        instance.groundEffectPool.LogPoolStatus();
        instance.minionEntityPool.LogPoolStatus();
    }
}
