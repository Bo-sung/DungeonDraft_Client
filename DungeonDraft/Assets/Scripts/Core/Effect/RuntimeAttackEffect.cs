using System.Collections;
using UnityEngine;

public class RuntimeAttackEffect : MonoBehaviour, IAttackEffect
{
    [Header("색상 설정")]
    [Tooltip("경고 색상")]
    public Color WarningColor = new Color(1f, 0f, 0f, 0.5f);

    [Tooltip("공격 직전 색상")]
    public Color PreAttackColor = new Color(1f, 0.5f, 0f, 0.7f);

    [Tooltip("점멸 속도")]
    public float BlinkSpeed = 3f;

    private MeshRenderer meshRenderer;
    private MeshFilter meshFilter;
    private Material meshMaterial;
    private Coroutine displayCoroutine;

    private const int FAN_SEGMENTS = 20;
    private const int CIRCLE_SEGMENTS = 32;

    private float totalDuration = 1f;
    private float elapsedTime = 0f;

    private void Awake()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        meshFilter = GetComponent<MeshFilter>();

        if (meshRenderer == null)
            meshRenderer = gameObject.AddComponent<MeshRenderer>();
        if (meshFilter == null)
            meshFilter = gameObject.AddComponent<MeshFilter>();

        meshMaterial = new Material(Shader.Find("Unlit/Color"));
        meshRenderer.material = meshMaterial;
        meshRenderer.enabled = false;
    }

    public void Show(AttackEffectData data)
    {
        // 기존 이펙트 중단
        if (displayCoroutine != null)
            StopCoroutine(displayCoroutine);

        meshRenderer.enabled = false;
        elapsedTime = 0f;
        totalDuration = data.duration;

        Mesh mesh = new Mesh();
        switch (data.type)
        {
            case AttackEffectType.Cone:
                mesh = CreateFanMesh(data.radius, data.angle);
                break;
            case AttackEffectType.Sphere:
                mesh = CreateCircleMesh(data.radius);
                break;
        }

        meshFilter.mesh = mesh;
        meshRenderer.enabled = true;
        displayCoroutine = StartCoroutine(DisplayWithEffect());
    }

    private Mesh CreateFanMesh(float radius, float angle)
    {
        Mesh mesh = new Mesh();
        System.Collections.Generic.List<Vector3> vertices = new System.Collections.Generic.List<Vector3>();
        System.Collections.Generic.List<int> triangles = new System.Collections.Generic.List<int>();

        vertices.Add(new Vector3(0, 0.01f, 0));
        int centerIdx = 0;

        float angleStep = angle / FAN_SEGMENTS;
        float startAngle = -angle * 0.5f;

        for (int i = 0; i <= FAN_SEGMENTS; i++)
        {
            float currentAngle = (startAngle + angleStep * i) * Mathf.Deg2Rad;
            float x = Mathf.Sin(currentAngle) * radius;
            float z = Mathf.Cos(currentAngle) * radius;
            vertices.Add(new Vector3(x, 0.01f, z));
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

    private Mesh CreateCircleMesh(float radius)
    {
        Mesh mesh = new Mesh();
        System.Collections.Generic.List<Vector3> vertices = new System.Collections.Generic.List<Vector3>();
        System.Collections.Generic.List<int> triangles = new System.Collections.Generic.List<int>();

        vertices.Add(new Vector3(0, 0.01f, 0));
        int centerIdx = 0;

        for (int i = 0; i < CIRCLE_SEGMENTS; i++)
        {
            float angle = (float)i / CIRCLE_SEGMENTS * Mathf.PI * 2;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            vertices.Add(new Vector3(x, 0.01f, z));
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

    private IEnumerator DisplayWithEffect()
    {
        while (elapsedTime < totalDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsedTime / totalDuration);

            Color currentColor = Color.Lerp(WarningColor, PreAttackColor, progress);
            float blink = Mathf.Sin(elapsedTime * BlinkSpeed * Mathf.PI) * 0.5f + 0.5f;
            currentColor.a *= blink;

            meshMaterial.color = currentColor;

            yield return null;
        }

        meshRenderer.enabled = false;
    }
}
