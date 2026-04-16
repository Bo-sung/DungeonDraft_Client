

// ===============================
// MeleeAttackGizmo.cs
// 근접 공격 범위 시각화 (에디터 전용)
// ===============================
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;

#endif

public class MeleeAttackGizmo : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private WeaponData weaponData;

    [Header("표시 옵션")]
    [SerializeField] private bool showPrimary = true;
    [SerializeField] private bool showSecondary = true;

    [Header("색상")]
    [SerializeField] private Color primaryColor = new Color(1f, 0.3f, 0.3f, 0.3f); // 빨강
    [SerializeField] private Color secondaryColor = new Color(0.3f, 0.3f, 1f, 0.3f); // 파랑

#if UNITY_EDITOR
    private void OnDrawGizmosSelected()
    {
        if (weaponData == null) return;

        if (showPrimary)
            DrawAttackArc(
                weaponData.primaryRadius,
                weaponData.primaryAngle,
                primaryColor,
                "Primary");

        if (showSecondary && weaponData.secondaryRadius > 0f)
            DrawAttackArc(
                weaponData.secondaryRadius,
                weaponData.secondaryAngle,
                secondaryColor,
                "Secondary");
    }

    private void DrawAttackArc(float radius, float angle, Color color, string label)
    {
        Vector3 origin = transform.position;
        Vector3 forward = transform.forward;

        // 부채꼴 채우기
        Handles.color = color;
        Handles.DrawSolidArc(
            origin,
            Vector3.up,
            Quaternion.Euler(0f, -angle * 0.5f, 0f) * forward,
            angle,
            radius);

        // 테두리 선
        Handles.color = new Color(color.r, color.g, color.b, 1f);

        // 좌우 경계선
        Vector3 leftDir = Quaternion.Euler(0f, -angle * 0.5f, 0f) * forward;
        Vector3 rightDir = Quaternion.Euler(0f, angle * 0.5f, 0f) * forward;
        Handles.DrawLine(origin, origin + leftDir * radius);
        Handles.DrawLine(origin, origin + rightDir * radius);

        // 호
        Handles.DrawWireArc(
            origin,
            Vector3.up,
            leftDir,
            angle,
            radius);

        // 라벨
        Vector3 labelPos = origin + forward * (radius + 0.2f);
        Handles.Label(labelPos, label);
    }
#endif
}
