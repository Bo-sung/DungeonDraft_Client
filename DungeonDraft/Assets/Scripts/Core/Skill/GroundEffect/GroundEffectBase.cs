using DungeonDraft.Skill;
using UnityEngine;

/// <summary>
/// 장판 이펙트 기본 클래스 (추상)
///
/// 설명:
/// - 지면에 생기는 이펙트 (화염, 독, 얼음 등)
/// - 생명시간 동안 범위 내 대상에게 주기적으로 피해
/// - 자동 풀링 관리: 생명시간 만료 시 자동으로 풀에 반환
/// - 필수 데이터: 위치, 범위, 피해, 피해 주기, 생명시간
///
/// 라이프사이클:
/// 1. pool.Get<T>() 호출
/// 2. OnSpawn() 자동 호출
/// 3. Init(position, radius, damage, damageInterval, lifetime) 초기화
/// 4. UpdateEffect() 루프: ApplyEffect() → CheckDamageInterval() → CheckLifetime()
/// 5. 생명시간 만료 → OnDespawn() → pool.Return()
/// </summary>
public abstract class GroundEffectBase : MonoBehaviour
{
    // ===== Fields =====
    protected Vector3 position;
    protected float radius;
    protected float damage;
    protected float damageInterval;
    protected float lifetime;

    // 내부 상태
    private float elapsedTime = 0f;
    private float lastDamageTime = 0f;
    private GroundEffectPool pool;
    private bool isActive = false;
    private ParticleSystem vfx;

    // ===== Lifecycle Callbacks =====

    /// <summary>풀에서 꺼낼 때 호출 (초기화 전)</summary>
    public virtual void OnSpawn()
    {
        isActive = true;
        elapsedTime = 0f;
        lastDamageTime = 0f;

        if (vfx == null)
            vfx = GetComponentInChildren<ParticleSystem>();

        if (vfx != null)
            vfx.Play();
    }

    /// <summary>풀에 반환될 때 호출 (정리)</summary>
    public virtual void OnDespawn()
    {
        isActive = false;

        if (vfx != null)
            vfx.Stop();
    }

    // ===== Initialization =====

    /// <summary>장판 이펙트 초기화 (풀에서 꺼낸 후 반드시 호출)</summary>
    public virtual void Init(Vector3 pos, float rad, float dmg, float interval, float lifeTime)
    {
        position = pos;
        transform.position = pos;
        radius = rad;
        damage = dmg;
        damageInterval = interval;
        lifetime = lifeTime;
        elapsedTime = 0f;
        lastDamageTime = 0f;

        // 공격 범위 시각화 (프로토타입)
        var effect = GetComponentInChildren<IAttackEffect>();
        effect?.Show(new AttackEffectData
        {
            type = AttackEffectType.Sphere,
            origin = pos,
            radius = rad,
            duration = lifeTime
        });
    }

    // ===== Effect Application =====

    /// <summary>범위 내 대상에게 이펙트 적용 (추상: 서브클래스에서 구현)</summary>
    protected abstract void ApplyEffect();

    /// <summary>피해 주기 체크 (주기마다 ApplyEffect 호출)</summary>
    private void CheckDamageInterval(float dt)
    {
        lastDamageTime += dt;
        if (lastDamageTime >= damageInterval)
        {
            ApplyEffect();
            lastDamageTime = 0f;
        }
    }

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

    /// <summary>매 프레임 호출 (이펙트 적용, 주기 체크, 생명시간 체크)</summary>
    public virtual void UpdateEffect(float dt)
    {
        if (!isActive) return;

        CheckDamageInterval(dt);
        CheckLifetime(dt);
    }

    // ===== Internal Methods =====

    /// <summary>풀에 의해 내부적으로 호출 (사용자가 직접 호출하지 않음)</summary>
    internal void SetPool(GroundEffectPool groundEffectPool)
    {
        pool = groundEffectPool;
    }

    // ===== Properties =====

    public Vector3 Position => position;
    public float Radius => radius;
    public float Damage => damage;
    public float DamageInterval => damageInterval;
    public float Lifetime => lifetime;
    public float ElapsedTime => elapsedTime;
    public bool IsActive => isActive;
}
