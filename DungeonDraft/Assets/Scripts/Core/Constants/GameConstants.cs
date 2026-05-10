using UnityEngine;

/// <summary>
/// 게임 전역 상수 (중앙화 관리)
///
/// 스트링 키, 레이어, 태그 등을 한 곳에서 관리하여
/// 오타 방지 및 유지보수 용이
/// </summary>
public static class GameConstants
{
    // ===== Layers =====
    public const string LAYER_TEAM1 = "Team1";
    public const string LAYER_TEAM2 = "Team2";

    public static readonly int LAYER_TEAM1_INT = LayerMask.NameToLayer(LAYER_TEAM1);
    public static readonly int LAYER_TEAM2_INT = LayerMask.NameToLayer(LAYER_TEAM2);

    public static readonly LayerMask MASK_TEAM1 = LayerMask.GetMask(LAYER_TEAM1);
    public static readonly LayerMask MASK_TEAM2 = LayerMask.GetMask(LAYER_TEAM2);

    // ===== Tags =====
    public const string TAG_PLAYER = "Player";
    public const string TAG_ENEMY = "Enemy";
    public const string TAG_GAME_MANAGER = "GameManager";

    // ===== Resource Folders (Editor) =====
    // 데이터 저장 폴더 (GameDataGenerator에서 사용)
    public const string FOLDER_GAMEDATA = "Assets/Resources/GameData";

    // Weapons
    public const string FOLDER_WEAPONS = "Assets/Resources/GameData/Weapons";
    public const string FOLDER_WEAPONS_ELEMENTS = "Assets/Resources/GameData/Weapons/Elements";
    public const string FOLDER_WEAPONS_PREFABS = "Assets/Resources/Prefabs/Weapons";

    // Skills
    public const string FOLDER_SKILLS = "Assets/Resources/GameData/Skills";
    public const string FOLDER_SKILLS_ELEMENTS = "Assets/Resources/GameData/Skills/Elements";

    // Entity Stats
    public const string FOLDER_ENTITY_STATS = "Assets/Resources/GameData/EntityStats";
    public const string FOLDER_ENTITY_STATS_ELEMENTS = "Assets/Resources/GameData/EntityStats/Elements";

    // Enemies
    public const string FOLDER_ENEMIES = "Assets/Resources/GameData/Enemies";

    // Projectiles
    public const string FOLDER_PROJECTILES = "Assets/Resources/GameData/Projectiles";
    public const string FOLDER_PROJECTILES_PREFABS = "Assets/Resources/Prefabs/Projectiles";

    // Ground Effects
    public const string FOLDER_EFFECTS = "Assets/Resources/GameData/GroundEffects";
    public const string FOLDER_EFFECTS_PREFABS = "Assets/Resources/Prefabs/GroundEffects";

    // Characters
    public const string FOLDER_CHARACTERS = "Assets/Resources/Prefabs/Characters";

    // ===== Resource Paths (Runtime) =====
    // Weapons (Elements 폴더)
    public const string PATH_WEAPON_SWORD_SHIELD = "GameData/Weapons/Elements/SwordShield";
    public const string PATH_WEAPON_GREATSWORD = "GameData/Weapons/Elements/Greatsword";
    public const string PATH_WEAPON_SPEAR = "GameData/Weapons/Elements/Spear";
    public const string PATH_WEAPON_BOW = "GameData/Weapons/Elements/Bow";

    // Entity Stats (Elements 폴더)
    public const string PATH_STAT_PLAYER = "GameData/EntityStats/Elements/Player";
    public const string PATH_STAT_GOBLIN = "GameData/EntityStats/Elements/Goblin";
    public const string PATH_STAT_ORC = "GameData/EntityStats/Elements/Orc";
    public const string PATH_STAT_TROLL = "GameData/EntityStats/Elements/Troll";
    public const string PATH_STAT_BOSS = "GameData/EntityStats/Elements/Boss";

    // Tables
    public const string PATH_WEAPON_TABLE = "GameData/Weapons/WeaponTable";
    public const string PATH_SKILL_TABLE = "GameData/Skills/SkillTable";
    public const string PATH_ENTITY_STATS_TABLE = "GameData/EntityStats/EntityStatsTable";
    public const string PATH_ENEMY_TABLE = "GameData/Enemies/EnemyTable";
    public const string PATH_STAGE_TABLE = "GameData/Stages/StageTable";

    // Projectiles
    public const string PATH_PROJECTILE_SKILL = "Prefabs/Projectiles/SkillProjectile";
    public const string PATH_PROJECTILE_ARROW = "Prefabs/Projectiles/ArrowProjectile";
    public const string PATH_PROJECTILE_MONSTER = "Prefabs/Projectiles/MonsterProjectile";
    public const string PATH_PROJECTILE_BOSS = "Prefabs/Projectiles/BossProjectile";

    // Effects
    public const string PATH_EFFECT_FIRE = "Prefabs/GroundEffects/FireGround";
    public const string PATH_EFFECT_POISON = "Prefabs/GroundEffects/PoisonGround";
    public const string PATH_EFFECT_ICE = "Prefabs/GroundEffects/IceGround";

    // Characters
    public const string PATH_CHARACTER_MINION = "Prefabs/Characters/Minion";
    public const string PATH_CHARACTER_PLAYER = "Prefabs/Characters/Player";

    // ===== Convenience Methods =====
    public static LayerMask GetTeamMask(int teamNumber)
    {
        return teamNumber == 1 ? MASK_TEAM1 : MASK_TEAM2;
    }

    public static int GetTeamLayer(int teamNumber)
    {
        return teamNumber == 1 ? LAYER_TEAM1_INT : LAYER_TEAM2_INT;
    }

    public static LayerMask GetTargetLayerForOwner(int ownerLayer)
    {
        return ownerLayer == LAYER_TEAM1_INT ? MASK_TEAM2 : MASK_TEAM1;
    }

    // Path builders
    public static string GetWeaponPath(string prefabName)
    {
        return $"Prefabs/Weapons/{prefabName}";
    }

    public static string GetWeaponDataPath(string weaponName)
    {
        return $"GameData/Weapons/Elements/{weaponName}";
    }

    public static string GetEntityStatPath(string entityName)
    {
        return $"GameData/EntityStats/Elements/{entityName}";
    }

    public static string GetProjectilePath(string projectileName)
    {
        return $"Prefabs/Projectiles/{projectileName}";
    }

    public static string GetEffectPath(string effectName)
    {
        return $"Prefabs/GroundEffects/{effectName}";
    }

    public static string GetMinionPath(string enemyName)
    {
        return $"Prefabs/Characters/{enemyName}";
    }
}
