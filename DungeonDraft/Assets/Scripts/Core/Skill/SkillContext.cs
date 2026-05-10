using UnityEngine;

public class SkillContext
{
    public BaseEntity Owner;
    public Transform SpawnPoint;   // 시전 위치/방향
    public StatSystem StatSystem;   // 스탯 참조
    public LayerMask TargetLayer;  // 타겟 레이어
    public EffectPlayer EffectPlayer; // 연출
}

public class EffectPlayer : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    // 이펙트 Prefab 스폰
    public GameObject PlayEffect(GameObject prefab, Vector3 position, Quaternion rotation)
    {
        if (prefab == null) return null;
        return Instantiate(prefab, position, rotation);
    }

    // 이펙트 스폰 (시전자 위치 기준)
    public GameObject PlayEffect(GameObject prefab)
    {
        if (prefab == null) return null;
        return Instantiate(prefab, transform.position, transform.rotation);
    }

    // 사운드 재생 (1회)
    public void PlaySfx(AudioClip clip)
    {
        if (clip == null || audioSource == null) return;
        audioSource.PlayOneShot(clip);
    }

    // 사운드 재생 (위치 기반)
    public void PlaySfxAtPoint(AudioClip clip, Vector3 position)
    {
        if (clip == null) return;
        AudioSource.PlayClipAtPoint(clip, position);
    }

    // 이펙트 + 사운드 동시 재생
    public GameObject PlayEffectWithSfx(GameObject prefab, AudioClip clip,
        Vector3 position, Quaternion rotation)
    {
        PlaySfx(clip);
        return PlayEffect(prefab, position, rotation);
    }
}
