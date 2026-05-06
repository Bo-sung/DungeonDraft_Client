using UnityEditor;
using UnityEngine;

/// <summary>
/// EnemySpawn 필드를 Inspector에서 드롭다운으로 표시하는 PropertyDrawer
///
/// 역할:
/// - int enemyId를 EnemyTable에서 동적으로 가져온 이름으로 드롭다운 표시
/// - statMultiplier를 같은 행 오른쪽에 표시
/// - Enemy 추가 시 자동으로 드롭다운에 반영
/// </summary>
[CustomPropertyDrawer(typeof(EnemySpawn))]
public class EnemySpawnDrawer : PropertyDrawer
{
    private string[] _cachedEnemyNames;

    private string[] GetEnemyNames()
    {
        if (_cachedEnemyNames != null) return _cachedEnemyNames;

        var enemyTable = Resources.Load<EnemyTable>(GameConstants.PATH_ENEMY_TABLE);
        if (enemyTable == null)
        {
            _cachedEnemyNames = new[] { "[No EnemyTable]" };
            return _cachedEnemyNames;
        }

        var enemies = enemyTable.GetAllEnemies();
        if (enemies == null || enemies.Length == 0)
        {
            _cachedEnemyNames = new[] { "[No Enemies]" };
            return _cachedEnemyNames;
        }

        _cachedEnemyNames = System.Array.ConvertAll(enemies, e => e?.enemyName ?? "Unknown");
        return _cachedEnemyNames;
    }

    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        EditorGUI.BeginProperty(position, label, property);

        var idProp = property.FindPropertyRelative("enemyId");
        var multiplierProp = property.FindPropertyRelative("statMultiplier");
        var enemyNames = GetEnemyNames();

        float lineH = EditorGUIUtility.singleLineHeight;
        float labelWidth = EditorGUIUtility.labelWidth;

        // 전체 렉트 분할
        var labelRect = new Rect(position.x, position.y, labelWidth, lineH);
        var dropRect = new Rect(position.x + labelWidth, position.y, position.width * 0.35f, lineH);
        var multLabelRect = new Rect(position.x + labelWidth + position.width * 0.37f, position.y, 40f, lineH);
        var multRect = new Rect(position.x + labelWidth + position.width * 0.38f + 40f, position.y, position.width * 0.25f - 40f, lineH);

        // 라벨
        EditorGUI.LabelField(labelRect, label);

        // 적 이름 드롭다운
        int currentId = idProp.intValue;
        int clampedId = Mathf.Clamp(currentId, 0, enemyNames.Length - 1);
        int newIndex = EditorGUI.Popup(dropRect, clampedId, enemyNames);

        if (newIndex != clampedId)
            idProp.intValue = newIndex;

        // 스텟 배수 라벨 + 필드
        EditorGUI.LabelField(multLabelRect, "x");
        EditorGUI.PropertyField(multRect, multiplierProp, GUIContent.none);

        EditorGUI.EndProperty();
    }
}
