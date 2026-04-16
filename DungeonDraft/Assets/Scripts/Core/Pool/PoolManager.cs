using UnityEngine;

namespace DungeonDraft.Skill
{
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

        // ===== Singleton =====

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Debug.LogWarning("[PoolManager] Instance already exists. Destroying duplicate.");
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

            if (projectilePool == null || groundEffectPool == null)
            {
                Debug.LogError("[PoolManager] Missing pool components! Make sure ProjectilePool and GroundEffectPool exist.");
                return;
            }

            InitializePools();
        }

        // ===== Pool Initialization =====

        /// <summary>모든 풀 타입 등록</summary>
        private void InitializePools()
        {
            // Projectile 타입 등록 (프리팹은 Resources에서 로드)
            RegisterProjectileTypes();

            // GroundEffect 타입 등록
            RegisterGroundEffectTypes();

            Debug.Log("[PoolManager] All pools initialized successfully.");
        }

        private void RegisterProjectileTypes()
        {
            // 예시: Resources/Prefabs/ 경로에서 로드
            // 실제 구현 시 정확한 경로 설정 필요

            var skillPrefab = Resources.Load<GameObject>("Prefabs/Projectiles/SkillProjectile");
            if (skillPrefab != null)
                projectilePool.RegisterType<SkillProjectile>(skillPrefab, 20);

            var arrowPrefab = Resources.Load<GameObject>("Prefabs/Projectiles/ArrowProjectile");
            if (arrowPrefab != null)
                projectilePool.RegisterType<ArrowProjectile>(arrowPrefab, 30);

            var monsterPrefab = Resources.Load<GameObject>("Prefabs/Projectiles/MonsterProjectile");
            if (monsterPrefab != null)
                projectilePool.RegisterType<MonsterProjectile>(monsterPrefab, 20);

            var bossPrefab = Resources.Load<GameObject>("Prefabs/Projectiles/BossProjectile");
            if (bossPrefab != null)
                projectilePool.RegisterType<BossProjectile>(bossPrefab, 15);
        }

        private void RegisterGroundEffectTypes()
        {
            var firePrefab = Resources.Load<GameObject>("Prefabs/GroundEffects/FireGround");
            if (firePrefab != null)
                groundEffectPool.RegisterType<FireGround>(firePrefab, 20);

            var poisonPrefab = Resources.Load<GameObject>("Prefabs/GroundEffects/PoisonGround");
            if (poisonPrefab != null)
                groundEffectPool.RegisterType<PoisonGround>(poisonPrefab, 20);

            var icePrefab = Resources.Load<GameObject>("Prefabs/GroundEffects/IceGround");
            if (icePrefab != null)
                groundEffectPool.RegisterType<IceGround>(icePrefab, 20);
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
                    Debug.LogError("[PoolManager] PoolManager not initialized!");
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
                    Debug.LogError("[PoolManager] PoolManager not initialized!");
                    return null;
                }
                return instance.groundEffectPool;
            }
        }

        // ===== Monitoring =====

        public static void LogAllPoolStatus()
        {
            if (instance == null) return;
            instance.projectilePool.LogPoolStatus();
            instance.groundEffectPool.LogPoolStatus();
        }
    }
}
