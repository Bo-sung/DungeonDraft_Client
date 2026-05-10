using System;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonDraft.Skill
{
    /// <summary>
    /// 발사체 풀 관리자 (제네릭)
    ///
    /// 설명:
    /// - 모든 발사체 타입의 풀링 관리 (SkillProjectile, ArrowProjectile, MonsterProjectile 등)
    /// - Get<T>()로 객체 요청 → 풀이 비어있으면 자동 생성
    /// - Return()으로 객체 반환 → 풀에 재삽입
    /// - OnSpawn() / OnDespawn() 라이프사이클 자동 관리
    ///
    /// 사용 예시:
    /// var projectile = pool.Get<SkillProjectile>();
    /// projectile.Init(spawnPos, direction, speed, damage, lifetime);
    /// pool.Return(projectile); // 또는 자동으로 생명시간 만료 시 반환
    /// </summary>
    public class ProjectilePool : MonoBehaviour
    {
        // ===== Fields =====

        /// <summary>타입별 풀 (Type -> Queue<ProjectileBase>)</summary>
        private Dictionary<Type, Queue<ProjectileBase>> pools = new();

        /// <summary>타입별 프리팹 (Type -> prefab GameObject)</summary>
        private Dictionary<Type, GameObject> prefabs = new();

        /// <summary>현재 활성화된 발사체들</summary>
        private List<ProjectileBase> activeProjectiles = new();

        /// <summary>타입별로 생성한 총 개수 (모니터링용)</summary>
        private Dictionary<Type, int> createdCounts = new();

        // ===== Configuration =====

        /// <summary>한 번에 미리 생성할 객체 개수</summary>
        public int preloadCount = 10;

        // ===== Initialization =====

        /// <summary>
        /// 특정 타입에 대해 프리팹 등록 및 풀 초기화
        /// 게임 시작 시 한 번만 호출하면 됨
        /// </summary>
        public void RegisterType<T>(GameObject prefab, int initialPoolSize = 10) where T : ProjectileBase
        {
            Type type = typeof(T);

            if (prefabs.ContainsKey(type))
            {
                DLog.Warning($"[ProjectilePool] Type {type.Name} already registered!");
                return;
            }

            prefabs[type] = prefab;
            pools[type] = new Queue<ProjectileBase>();
            createdCounts[type] = 0;

            // 초기 풀 생성
            for (int i = 0; i < initialPoolSize; i++)
            {
                var projectile = CreateProjectile<T>(type);
                if (projectile != null)
                    pools[type].Enqueue(projectile);
            }
        }

        // ===== Get / Return =====

        /// <summary>풀에서 발사체 꺼내기 (없으면 자동 생성)</summary>
        public T Get<T>() where T : ProjectileBase
        {
            Type type = typeof(T);

            if (!pools.ContainsKey(type))
            {
                DLog.Error($"[ProjectilePool] Type {type.Name} not registered! Call RegisterType<{type.Name}>() first.");
                return null;
            }

            ProjectileBase projectile;

            if (pools[type].Count > 0)
            {
                projectile = pools[type].Dequeue();
            }
            else
            {
                // 풀이 비어있으면 새로 생성
                projectile = CreateProjectile<T>(type);
            }

            // 라이프사이클 콜백
            if (projectile == null)
            {
                DLog.Error($"[ProjectilePool] Failed to get {type.Name}: pooled or created instance was null.");
                return null;
            }

            if (activeProjectiles.Contains(projectile))
            {
                DLog.Warning($"[ProjectilePool] Skipping duplicate active instance for {type.Name}.");
                return Get<T>();
            }

            projectile.gameObject.SetActive(true);
            projectile.OnSpawn();
            activeProjectiles.Add(projectile);

            return projectile as T;
        }

        /// <summary>풀에 발사체 반환</summary>
        public void Return(ProjectileBase projectile)
        {
            if (projectile == null) return;

            Type type = projectile.GetType();

            if (!pools.ContainsKey(type))
            {
                DLog.Warning($"[ProjectilePool] Trying to return unregistered type {type.Name}");
                return;
            }

            if (!activeProjectiles.Remove(projectile))
            {
                DLog.Warning($"[ProjectilePool] Ignored duplicate return for {type.Name}.");
                return;
            }

            projectile.OnDespawn();
            projectile.gameObject.SetActive(false);
            pools[type].Enqueue(projectile);
        }

        // ===== Internal Creation =====

        /// <summary>새 발사체 인스턴스 생성</summary>
        private ProjectileBase CreateProjectile<T>(Type type) where T : ProjectileBase
        {
            if (!prefabs.ContainsKey(type))
            {
                DLog.Error($"[ProjectilePool] No prefab registered for type {type.Name}");
                return null;
            }

            var prefab = prefabs[type];
            var instance = Instantiate(prefab, transform);
            var projectile = instance.GetComponent<T>();

            if (projectile == null)
            {
                DLog.Error($"[ProjectilePool] Prefab doesn't have {type.Name} component!");
                Destroy(instance);
                return null;
            }

            projectile.SetPool(this);
            instance.SetActive(false);

            createdCounts[type]++;

            return projectile;
        }

        // ===== Update Loop =====

        /// <summary>모든 활성 발사체 업데이트 (매 프레임 호출)</summary>
        public void UpdateProjectiles(float dt)
        {
            // 역순으로 순회하며 안전하게 제거
            for (int i = activeProjectiles.Count - 1; i >= 0; i--)
            {
                if (activeProjectiles[i] != null)
                {
                    activeProjectiles[i].UpdateProjectile(dt);
                }
            }
        }

        // ===== Monitoring =====

        /// <summary>풀 상태 로깅 (디버깅용)</summary>
        public void LogPoolStatus()
        {
            DLog.Info("[ProjectilePool] === Pool Status ===");
            foreach (var kvp in pools)
            {
                int pooled = kvp.Value.Count;
                int active = 0;
                foreach (var proj in activeProjectiles)
                {
                    if (proj.GetType() == kvp.Key)
                        active++;
                }
                int created = createdCounts[kvp.Key];
                DLog.Info($"  {kvp.Key.Name}: Created={created}, Pooled={pooled}, Active={active}");
            }
        }

        public int GetActiveCount() => activeProjectiles.Count;

        public int GetPooledCount<T>() where T : ProjectileBase
        {
            Type type = typeof(T);
            return pools.ContainsKey(type) ? pools[type].Count : 0;
        }

        public int GetCreatedCount<T>() where T : ProjectileBase
        {
            Type type = typeof(T);
            return createdCounts.ContainsKey(type) ? createdCounts[type] : 0;
        }
    }
}
