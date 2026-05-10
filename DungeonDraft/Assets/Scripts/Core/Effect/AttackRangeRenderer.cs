using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// GPU Instancing을 이용한 공격 범위 시각화 중앙 렌더러 (싱글톤)
///
/// 역할:
/// - 모든 판정 이펙트를 중앙에서 배치 렌더링
/// - Raycast로 바닥 Y값 감지 → 그 높이에 시각화
/// - Circle: 1 Draw Call
/// - Cone: 각도별 버킷화로 최소화
/// </summary>
public class AttackRangeRenderer : MonoBehaviour
{
    // ===== Singleton =====
    public static AttackRangeRenderer Instance { get; private set; }

    // ===== Inspector =====
    [SerializeField] private Material effectMaterial;
    [SerializeField] private Color warningColor = new Color(1f, 0f, 0f, 0.5f);
    [SerializeField] private Color preAttackColor = new Color(1f, 0.5f, 0f, 0.7f);
    [SerializeField] private float blinkSpeed = 3f;
    [SerializeField] private LayerMask groundMask;

    // ===== 활성 이펙트 데이터 =====
    private struct EffectEntry
    {
        public AttackEffectType type;
        public Vector3 position;        // 바닥 Y값 반영됨
        public float yRotation;         // Cone/Line의 Y축 회전 (도 단위)
        public float radius;
        public float angle;             // Cone: 도 단위 / Line: 월드 단위 폭
        public float elapsed;
        public float duration;
        public int id;
    }

    private List<EffectEntry> activeEffects = new(128);
    private int nextId = 0;

    // ===== Mesh 캐시 =====
    private Mesh circleMesh;
    private Mesh lineMesh;
    private Dictionary<int, Mesh> coneMeshCache = new();

    private const int CIRCLE_SEGMENTS = 32;
    private const int FAN_SEGMENTS = 20;
    private const float GROUND_OFFSET = 0.01f;

    // ===== DrawMeshInstanced 버퍼 =====
    private Matrix4x4[] matrices = new Matrix4x4[1023];
    private List<Vector4> colorBuffer = new(1023);
    private MaterialPropertyBlock propBlock;

    // ===== Lifecycle =====

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        propBlock = new MaterialPropertyBlock();

        // groundMask가 설정되지 않았으면 Ground 레이어로 설정
        if (groundMask == 0)
            groundMask = LayerMask.GetMask("Ground");

        // 머티리얼이 없으면 런타임에 생성
        if (effectMaterial == null)
        {
            Shader shader = Shader.Find("DungeonDraft/AttackRange");
            if (shader == null)
            {
                DLog.Error("[AttackRangeRenderer] Shader 'DungeonDraft/AttackRange'를 찾을 수 없음");
                return;
            }
            effectMaterial = new Material(shader);
            effectMaterial.enableInstancing = true;
        }

        // 단위 메시 생성
        circleMesh = CreateUnitCircleMesh();
        lineMesh = CreateUnitBarMesh();
        coneMeshCache = new();
    }

    // ===== Public API =====

    /// <summary>이펙트 등록 (Show 호출 시)</summary>
    public int Register(AttackEffectData data)
    {
        // 1. Raycast로 바닥 Y값 감지 (등록 시 1회만)
        float groundY = GetGroundY(data.origin);

        // 2. EffectEntry 구성
        bool needsYRot = data.type == AttackEffectType.Cone || data.type == AttackEffectType.Line;
        float yRot = needsYRot
            ? Mathf.Atan2(data.forward.x, data.forward.z) * Mathf.Rad2Deg
            : 0f;
        DLog.Info($"[AttackRangeRenderer] Register - forward: {data.forward}, calculated yRot: {yRot}°");

        var entry = new EffectEntry
        {
            type = data.type,
            position = new Vector3(data.origin.x, groundY + GROUND_OFFSET, data.origin.z),
            yRotation = yRot,
            radius = data.radius,
            angle = data.angle,
            elapsed = 0f,
            duration = data.duration,
            id = nextId++,
        };

        activeEffects.Add(entry);
        return entry.id;
    }

    /// <summary>이펙트 위치 업데이트</summary>
    public void UpdatePosition(int id, Vector3 newOrigin)
    {
        for (int i = 0; i < activeEffects.Count; i++)
        {
            if (activeEffects[i].id == id)
            {
                float groundY = GetGroundY(newOrigin);
                var entry = activeEffects[i];
                entry.position = new Vector3(newOrigin.x, groundY + GROUND_OFFSET, newOrigin.z);
                activeEffects[i] = entry;
                return;
            }
        }
    }

    /// <summary>이펙트 위치·방향·반지름 동시 업데이트 (프리뷰 갱신용)</summary>
    public void UpdateEffect(int id, Vector3 newOrigin, Vector3 newForward, float newRadius)
    {
        for (int i = 0; i < activeEffects.Count; i++)
        {
            if (activeEffects[i].id == id)
            {
                float groundY = GetGroundY(newOrigin);
                var entry = activeEffects[i];
                entry.position = new Vector3(newOrigin.x, groundY + GROUND_OFFSET, newOrigin.z);
                entry.yRotation = Mathf.Atan2(newForward.x, newForward.z) * Mathf.Rad2Deg;
                entry.radius = newRadius;
                activeEffects[i] = entry;
                return;
            }
        }
    }

    /// <summary>이펙트 제거</summary>
    public void Unregister(int id)
    {
        activeEffects.RemoveAll(e => e.id == id);
    }

    // ===== 내부 구현 =====

    /// <summary>Raycast로 바닥 Y값 감지</summary>
    private float GetGroundY(Vector3 origin)
    {
        Vector3 from = origin + Vector3.up * 0.5f;
        if (Physics.Raycast(from, Vector3.down, out RaycastHit hit, 10f, groundMask))
            return hit.point.y;
        return origin.y;
    }

    /// <summary>단위 원 메시 생성 (반지름 1)</summary>
    private Mesh CreateUnitCircleMesh()
    {
        Mesh mesh = new Mesh();
        var vertices = new List<Vector3>();
        var triangles = new List<int>();

        vertices.Add(Vector3.zero);
        int centerIdx = 0;

        for (int i = 0; i < CIRCLE_SEGMENTS; i++)
        {
            float angle = (float)i / CIRCLE_SEGMENTS * Mathf.PI * 2;
            float x = Mathf.Cos(angle);
            float z = Mathf.Sin(angle);
            vertices.Add(new Vector3(x, 0, z));
        }

        for (int i = 0; i < CIRCLE_SEGMENTS; i++)
        {
            triangles.Add(centerIdx);
            triangles.Add(i + 1);
            triangles.Add((i + 1) % CIRCLE_SEGMENTS + 1);
        }

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
        return mesh;
    }

    /// <summary>단위 부채꼴 메시 캐싱 (반지름 1, 각도 지정)</summary>
    private Mesh GetConeMesh(int angleDegrees)
    {
        if (!coneMeshCache.TryGetValue(angleDegrees, out Mesh mesh))
        {
            mesh = CreateUnitFanMesh(angleDegrees);
            coneMeshCache[angleDegrees] = mesh;
        }
        return mesh;
    }

    /// <summary>단위 부채꼴 메시 생성 (반지름 1, 각도 도 단위)</summary>
    private Mesh CreateUnitFanMesh(float angleDegrees)
    {
        Mesh mesh = new Mesh();
        var vertices = new List<Vector3>();
        var triangles = new List<int>();

        vertices.Add(Vector3.zero);
        int centerIdx = 0;

        float angleStep = angleDegrees / FAN_SEGMENTS;
        float startAngle = -angleDegrees * 0.5f;

        for (int i = 0; i <= FAN_SEGMENTS; i++)
        {
            float currentAngle = (startAngle + angleStep * i) * Mathf.Deg2Rad;
            float x = Mathf.Sin(currentAngle);
            float z = Mathf.Cos(currentAngle);
            vertices.Add(new Vector3(x, 0, z));
        }

        for (int i = 0; i < FAN_SEGMENTS; i++)
        {
            triangles.Add(centerIdx);
            triangles.Add(i + 1);
            triangles.Add(i + 2);
        }

        mesh.vertices = vertices.ToArray();
        mesh.triangles = triangles.ToArray();
        mesh.RecalculateNormals();
        return mesh;
    }

    // ===== LateUpdate (배치 렌더링) =====

    private void LateUpdate()
    {
        float dt = Time.deltaTime;

        // elapsed 업데이트 + 만료된 항목 제거
        for (int i = activeEffects.Count - 1; i >= 0; i--)
        {
            var e = activeEffects[i];
            e.elapsed += dt;
            if (e.elapsed >= e.duration)
            {
                activeEffects.RemoveAt(i);
            }
            else
            {
                activeEffects[i] = e;
            }
        }

        RenderCircles();
        RenderCones();
        RenderLines();
    }

    /// <summary>Circle 타입 배치 렌더링</summary>
    private void RenderCircles()
    {
        int count = 0;
        colorBuffer.Clear();

        foreach (var e in activeEffects)
        {
            if (e.type != AttackEffectType.Sphere) continue;

            matrices[count] = Matrix4x4.TRS(
                e.position,
                Quaternion.identity,
                new Vector3(e.radius, 1f, e.radius)
            );
            colorBuffer.Add(SampleColor(e));
            count++;

            if (count == 1023)
            {
                Flush(circleMesh, count);
                count = 0;
                colorBuffer.Clear();
            }
        }

        if (count > 0)
            Flush(circleMesh, count);
    }

    /// <summary>Cone 타입을 각도별로 버킷화하여 배치 렌더링</summary>
    private void RenderCones()
    {
        // 각도를 5도 단위로 버킷화 (같은 각도끼리 instancing)
        var groups = new Dictionary<int, List<int>>();  // bucket → entry 인덱스 리스트

        for (int i = 0; i < activeEffects.Count; i++)
        {
            var e = activeEffects[i];
            if (e.type != AttackEffectType.Cone) continue;

            // 각도를 5도 단위로 버킷화
            int bucket = Mathf.RoundToInt(e.angle / 5f) * 5;
            if (!groups.ContainsKey(bucket))
                groups[bucket] = new List<int>();
            groups[bucket].Add(i);
        }

        // 각 버킷별로 DrawMeshInstanced 호출
        foreach (var kv in groups)
        {
            Mesh coneMesh = GetConeMesh(kv.Key);
            int count = 0;
            colorBuffer.Clear();

            foreach (int idx in kv.Value)
            {
                var e = activeEffects[idx];
                matrices[count] = Matrix4x4.TRS(
                    e.position,
                    Quaternion.Euler(0f, e.yRotation, 0f),
                    new Vector3(e.radius, 1f, e.radius)
                );
                colorBuffer.Add(SampleColor(e));
                count++;
            }

            if (count > 0)
                Flush(coneMesh, count);
        }
    }

    /// <summary>Line 타입 배치 렌더링 (angle=폭, radius=길이)</summary>
    private void RenderLines()
    {
        int count = 0;
        colorBuffer.Clear();

        foreach (var e in activeEffects)
        {
            if (e.type != AttackEffectType.Line) continue;

            matrices[count] = Matrix4x4.TRS(
                e.position,
                Quaternion.Euler(0f, e.yRotation, 0f),
                new Vector3(e.angle, 1f, e.radius)
            );
            colorBuffer.Add(SampleColor(e));
            count++;

            if (count == 1023)
            {
                Flush(lineMesh, count);
                count = 0;
                colorBuffer.Clear();
            }
        }

        if (count > 0)
            Flush(lineMesh, count);
    }

    /// <summary>단위 바 메시 생성 (폭 1, 길이 1, 원점에서 +Z 방향으로 뻗음)</summary>
    private Mesh CreateUnitBarMesh()
    {
        Mesh mesh = new Mesh();
        // X: -0.5 ~ +0.5 (폭), Z: 0 ~ 1 (길이, +Z 방향)
        mesh.vertices = new Vector3[]
        {
            new Vector3(-0.5f, 0f, 0f),
            new Vector3( 0.5f, 0f, 0f),
            new Vector3(-0.5f, 0f, 1f),
            new Vector3( 0.5f, 0f, 1f),
        };
        mesh.triangles = new int[] { 0, 1, 3, 0, 3, 2 };
        mesh.RecalculateNormals();
        return mesh;
    }

    /// <summary>색상 샘플링 (점멸 효과 포함)</summary>
    private Vector4 SampleColor(EffectEntry e)
    {
        float t = Mathf.Clamp01(e.elapsed / e.duration);
        Color color = Color.Lerp(warningColor, preAttackColor, t);
        float blink = Mathf.Sin(e.elapsed * blinkSpeed * Mathf.PI) * 0.5f + 0.5f;
        color.a *= blink;
        return new Vector4(color.r, color.g, color.b, color.a);
    }

    /// <summary>배치 렌더링 실행</summary>
    private void Flush(Mesh mesh, int count)
    {
        propBlock.Clear();
        propBlock.SetVectorArray("_Color", colorBuffer.GetRange(0, count));
        Graphics.DrawMeshInstanced(mesh, 0, effectMaterial, matrices, count, propBlock);
    }
}
