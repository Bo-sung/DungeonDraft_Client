using DungeonDraft.Skill;
using UnityEngine;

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
    protected bool canPierce;
    protected bool canRicochet;
    protected int maxRicochetCount;
    private int ricochetCount;

    // 내부 상태
    private float elapsedTime = 0f;
    private ProjectilePool pool;
    private bool isActive = false;
    private ParticleSystem vfx;
    private Collider[] projectileColliders;
    protected BaseEntity ownerEntity;

    // ===== 범위 시각화 =====
    protected float collisionRadius = 0.5f;
    private int rangeVisualizationId = -1;

    // ===== Lifecycle Callbacks =====

    /// <summary>풀에서 꺼낼 때 호출 (초기화 전)</summary>
    public virtual void OnSpawn()
    {
        isActive = true;
        elapsedTime = 0f;
        rangeVisualizationId = -1;

        if (vfx == null)
            vfx = GetComponentInChildren<ParticleSystem>();

        if (vfx != null)
            vfx.Play();

        EnsureTriggerColliders();
    }

    /// <summary>풀에 반환될 때 호출 (정리)</summary>
    public virtual void OnDespawn()
    {
        isActive = false;

        if (vfx != null)
            vfx.Stop();

        // 범위 시각화 해제
        if (rangeVisualizationId >= 0 && AttackRangeRenderer.Instance != null)
        {
            AttackRangeRenderer.Instance.Unregister(rangeVisualizationId);
            rangeVisualizationId = -1;
        }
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
        ownerEntity = null;
        canPierce = false;
        canRicochet = false;
        maxRicochetCount = 0;
        ricochetCount = 0;
    }

    // ===== Movement & Collision =====

    /// <summary>직선 이동 (dt: 델타 타임)</summary>
    protected virtual void Move(float dt)
    {
        //DLog.Combat($"Projectile Move: Direction={direction}, Speed={speed}, DeltaTime={dt}, Current Position={transform.position}");
        transform.position += direction * speed * dt;
        //DLog.Combat($"Projectile New Position: {transform.position}");
    }

    /// <summary>충돌 판정 (추상: 서브클래스에서 구현)</summary>
    protected abstract void CheckCollision();

    /// <summary>생명시간 체크 (만료 시 풀에 반환)</summary>
    private void CheckLifetime(float dt)
    {
        elapsedTime += dt;
        if (elapsedTime >= lifetime)
        {
            DespawnToPool();
        }
    }

    // ===== Update Loop =====

    /// <summary>매 프레임 호출 (움직임, 충돌, 생명시간 체크)</summary>
    public virtual void UpdateProjectile(float dt)
    {
        if (!isActive) return;

        Move(dt);
        UpdateRangeVisualization();
        CheckCollision();
        CheckLifetime(dt);
    }

    // ===== 범위 시각화 =====

    /// <summary>발사체의 충돌 반경 설정</summary>
    public void SetCollisionRadius(float radius)
    {
        collisionRadius = radius;
    }

    /// <summary>범위 시각화 업데이트 (매 프레임)</summary>
    private void UpdateRangeVisualization()
    {
        if (AttackRangeRenderer.Instance == null)
            return;

        // 첫 호출: 범위 시각화 등록
        if (rangeVisualizationId < 0)
        {
            var effectData = new AttackEffectData
            {
                type = AttackEffectType.Sphere,
                origin = transform.position,
                radius = collisionRadius,
                duration = 10f // 발사체가 살아있는 동안 지속
            };
            rangeVisualizationId = AttackRangeRenderer.Instance.Register(effectData);
        }
        else
        {
            // 매 프레임: 위치 업데이트
            AttackRangeRenderer.Instance.UpdatePosition(rangeVisualizationId, transform.position);
        }
    }

    // ===== Internal Methods =====

    /// <summary>풀에 의해 내부적으로 호출 (사용자가 직접 호출하지 않음)</summary>
    internal void SetPool(ProjectilePool projectilePool)
    {
        pool = projectilePool;
    }

    public void SetOwner(BaseEntity owner)
    {
        ownerEntity = owner;
    }

    protected bool IsOwnerTarget(IDamageable target)
    {
        return ownerEntity != null && ReferenceEquals(target, ownerEntity);
    }

    public void SetImpactPolicy(bool pierce, bool ricochet, int ricochetLimit = 1)
    {
        canPierce = pierce;
        canRicochet = ricochet;
        maxRicochetCount = Mathf.Max(0, ricochetLimit);
    }

    protected void ResolveImpact(IDamageable target, Vector3 hitPoint)
    {
        if (canPierce)
            return;

        if (TryRicochet(target, hitPoint))
            return;

        DespawnToPool();
    }

    protected void DespawnToPool()
    {
        if (!isActive)
            return;

        if (pool != null)
            pool.Return(this);
        else
            OnDespawn();
    }

    private bool TryRicochet(IDamageable target, Vector3 hitPoint)
    {
        if (!canRicochet || ricochetCount >= maxRicochetCount)
            return false;

        Vector3 normal = GetRicochetNormal(target, hitPoint);
        direction = Vector3.Reflect(direction, normal).normalized;
        transform.position += direction * Mathf.Max(0.05f, collisionRadius);
        ricochetCount++;
        return true;
    }

    private Vector3 GetRicochetNormal(IDamageable target, Vector3 hitPoint)
    {
        if (target is Component component)
        {
            Vector3 normal = (hitPoint - component.transform.position).normalized;
            if (normal.sqrMagnitude > 0.001f)
                return normal;
        }

        return -direction;
    }

    private void EnsureTriggerColliders()
    {
        projectileColliders ??= GetComponentsInChildren<Collider>();

        foreach (var projectileCollider in projectileColliders)
        {
            if (projectileCollider != null)
                projectileCollider.isTrigger = true;
        }
    }

    // ===== Properties =====

    public Vector3 Direction => direction;
    public float Speed => speed;
    public float Damage => damage;
    public float Lifetime => lifetime;
    public float ElapsedTime => elapsedTime;
    public bool IsActive => isActive;
}
