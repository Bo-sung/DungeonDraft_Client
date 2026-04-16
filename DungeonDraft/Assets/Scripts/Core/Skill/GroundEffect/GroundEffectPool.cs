using System;
using System.Collections.Generic;
using UnityEngine;

namespace DungeonDraft.Skill
{
    /// <summary>
    /// 장판 이펙트 풀 관리자 (제네릭)
    ///
    /// 설명:
    /// - 모든 장판 이펙트 타입의 풀링 관리 (FireGround, PoisonGround, IceGround 등)
    /// - Get<T>()로 객체 요청 → 풀이 비어있으면 자동 생성
    /// - Return()으로 객체 반환 → 풀에 재삽입
    /// - OnSpawn() / OnDespawn() 라이프사이클 자동 관리
    ///
    /// 사용 예시:
    /// var ground = pool.Get<FireGround>();
    /// ground.Init(position, radius, damage, damageInterval, lifetime);
    /// pool.Return(ground); // 또는 자동으로 생명시간 만료 시 반환
    /// </summary>
    public class GroundEffectPool : MonoBehaviour
    {
        // ===== Fields =====

        /// <summary>타입별 풀 (Type -> Queue<GroundEffectBase>)</summary>
        private Dictionary<Type, Queue<GroundEffectBase>> pools = new();

        /// <summary>타입별 프리팹 (Type -> prefab GameObject)</summary>
        private Dictionary<Type, GameObject> prefabs = new();

        /// <summary>현재 활성화된 장판 이펙트들</summary>
        private List<GroundEffectBase> activeEffects = new();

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
        public void RegisterType<T>(GameObject prefab, int initialPoolSize = 10) where T : GroundEffectBase
        {
            Type type = typeof(T);

            if (prefabs.ContainsKey(type))
            {
                Debug.LogWarning($"[GroundEffectPool] Type {type.Name} already registered!");
                return;
            }

            prefabs[type] = prefab;
            pools[type] = new Queue<GroundEffectBase>();
            createdCounts[type] = 0;

            // 초기 풀 생성
            for (int i = 0; i < initialPoolSize; i++)
            {
                var effect = CreateEffect<T>(type);
                pools[type].Enqueue(effect);
            }
        }

        // ===== Get / Return =====

        /// <summary>풀에서 장판 이펙트 꺼내기 (없으면 자동 생성)</summary>
        public T Get<T>() where T : GroundEffectBase
        {
            Type type = typeof(T);

            if (!pools.ContainsKey(type))
            {
                Debug.LogError($"[GroundEffectPool] Type {type.Name} not registered! Call RegisterType<{type.Name}>() first.");
                return null;
            }

            GroundEffectBase effect;

            if (pools[type].Count > 0)
            {
                effect = pools[type].Dequeue();
            }
            else
            {
                // 풀이 비어있으면 새로 생성
                effect = CreateEffect<T>(type);
            }

            // 라이프사이클 콜백
            effect.OnSpawn();
            activeEffects.Add(effect);
            effect.gameObject.SetActive(true);

            return effect as T;
        }

        /// <summary>풀에 장판 이펙트 반환</summary>
        public void Return(GroundEffectBase effect)
        {
            if (effect == null) return;

            Type type = effect.GetType();

            if (!pools.ContainsKey(type))
            {
                Debug.LogWarning($"[GroundEffectPool] Trying to return unregistered type {type.Name}");
                return;
            }

            activeEffects.Remove(effect);
            effect.gameObject.SetActive(false);
            pools[type].Enqueue(effect);
        }

        // ===== Internal Creation =====

        /// <summary>새 장판 이펙트 인스턴스 생성</summary>
        private GroundEffectBase CreateEffect<T>(Type type) where T : GroundEffectBase
        {
            if (!prefabs.ContainsKey(type))
            {
                Debug.LogError($"[GroundEffectPool] No prefab registered for type {type.Name}");
                return null;
            }

            var prefab = prefabs[type];
            var instance = Instantiate(prefab, transform);
            var effect = instance.GetComponent<T>();

            if (effect == null)
            {
                Debug.LogError($"[GroundEffectPool] Prefab doesn't have {type.Name} component!");
                Destroy(instance);
                return null;
            }

            effect.SetPool(this);
            instance.SetActive(false);

            createdCounts[type]++;

            return effect;
        }

        // ===== Update Loop =====

        /// <summary>모든 활성 장판 이펙트 업데이트 (매 프레임 호출)</summary>
        public void UpdateEffects(float dt)
        {
            // 역순으로 순회하며 안전하게 제거
            for (int i = activeEffects.Count - 1; i >= 0; i--)
            {
                if (activeEffects[i] != null)
                {
                    activeEffects[i].UpdateEffect(dt);
                }
            }
        }

        // ===== Monitoring =====

        /// <summary>풀 상태 로깅 (디버깅용)</summary>
        public void LogPoolStatus()
        {
            Debug.Log("[GroundEffectPool] === Pool Status ===");
            foreach (var kvp in pools)
            {
                int pooled = kvp.Value.Count;
                int active = 0;
                foreach (var effect in activeEffects)
                {
                    if (effect.GetType() == kvp.Key)
                        active++;
                }
                int created = createdCounts[kvp.Key];
                Debug.Log($"  {kvp.Key.Name}: Created={created}, Pooled={pooled}, Active={active}");
            }
        }

        public int GetActiveCount() => activeEffects.Count;

        public int GetPooledCount<T>() where T : GroundEffectBase
        {
            Type type = typeof(T);
            return pools.ContainsKey(type) ? pools[type].Count : 0;
        }

        public int GetCreatedCount<T>() where T : GroundEffectBase
        {
            Type type = typeof(T);
            return createdCounts.ContainsKey(type) ? createdCounts[type] : 0;
        }
    }
}
