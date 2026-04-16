using UnityEngine;

namespace DungeonDraft.Skill
{
    /// <summary>
    /// 발사체 기본 클래스 (추상)
    ///
    /// 설명:
    /// - 모든 발사체의 부모 클래스 (스킬 발사체, 화살, 몬스터 발사체, 보스 발사체)
    /// - 직선 이동만 지원 (탑뷰 게임이므로 Y축 변화 불필요)
    /// - 자동 풀링 관리: 생명시간 만료 시 자동으로 풀에 반환
    /// - 필수 데이터: 방향, 속도, 피해, 생명시간
    ///
    /// 라이프사이클:
    /// 1. pool.Get<T>() 호출
    /// 2. OnSpawn() 자동 호출
    /// 3. Init(direction, speed, damage, lifetime) 초기화
    /// 4. Update() 루프: Move() → CheckCollision() → CheckLifetime()
    /// 5. 생명시간 만료 → OnDespawn() → pool.Return()
    /// </summary>
    public abstract class ProjectileBase : MonoBehaviour
    {
        // ===== Fields =====
        protected Vector3 direction;
        protected float speed;
        protected float damage;
        protected float lifetime;

        // 내부 상태
        private float elapsedTime = 0f;
        private ProjectilePool pool;
        private bool isActive = false;

        // ===== Lifecycle Callbacks =====

        /// <summary>풀에서 꺼낼 때 호출 (초기화 전)</summary>
        public virtual void OnSpawn()
        {
            isActive = true;
            elapsedTime = 0f;
        }

        /// <summary>풀에 반환될 때 호출 (정리)</summary>
        public virtual void OnDespawn()
        {
            isActive = false;
        }

        // ===== Initialization =====

        /// <summary>발사체 초기화 (풀에서 꺼낸 후 반드시 호출)</summary>
        public virtual void Init(Vector3 spawnPos, Vector3 dir, float spd, float dmg, float lifeTime)
        {
            transform.position = spawnPos;
            direction = dir.normalized;
            speed = spd;
            damage = dmg;
            lifetime = lifeTime;
            elapsedTime = 0f;
        }

        // ===== Movement & Collision =====

        /// <summary>직선 이동 (dt: 델타 타임)</summary>
        protected virtual void Move(float dt)
        {
            transform.position += direction * speed * dt;
        }

        /// <summary>충돌 판정 (추상: 서브클래스에서 구현)</summary>
        protected abstract void CheckCollision();

        /// <summary>생명시간 체크 (만료 시 풀에 반환)</summary>
        private void CheckLifetime(float dt)
        {
            elapsedTime += dt;
            if (elapsedTime >= lifetime)
            {
                OnDespawn();
                pool.Return(this);
            }
        }

        // ===== Update Loop =====

        /// <summary>매 프레임 호출 (움직임, 충돌, 생명시간 체크)</summary>
        public virtual void UpdateProjectile(float dt)
        {
            if (!isActive) return;

            Move(dt);
            CheckCollision();
            CheckLifetime(dt);
        }

        // ===== Internal Methods =====

        /// <summary>풀에 의해 내부적으로 호출 (사용자가 직접 호출하지 않음)</summary>
        internal void SetPool(ProjectilePool projectilePool)
        {
            pool = projectilePool;
        }

        // ===== Properties =====

        public Vector3 Direction => direction;
        public float Speed => speed;
        public float Damage => damage;
        public float Lifetime => lifetime;
        public float ElapsedTime => elapsedTime;
        public bool IsActive => isActive;
    }
}
