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
    public const string FOLDER_WEAPONS = "Assets/Resources/Weapons";
    public const string FOLDER_SKILLS = "Assets/Resources/Skills";
    public const string FOLDER_PROJECTILES = "Assets/Resources/Projectiles";
    public const string FOLDER_EFFECTS = "Assets/Resources/Effects";
    public const string FOLDER_ENTITY_STATS = "Assets/Resources/EntityStats";
    public const string FOLDER_CHARACTERS = "Assets/Resources/Characters";

    // ===== Resource Paths (Runtime) =====
    // Weapons
    public const string PATH_WEAPON_SWORD_SHIELD = "Weapons/SwordShield";
    public const string PATH_WEAPON_GREATSWORD = "Weapons/Greatsword";
    public const string PATH_WEAPON_SPEAR = "Weapons/Spear";
    public const string PATH_WEAPON_BOW = "Weapons/Bow";

    // Entity Stats
    public const string PATH_STAT_PLAYER = "EntityStats/Player";
    public const string PATH_STAT_GOBLIN = "EntityStats/Goblin";
    public const string PATH_STAT_ORC = "EntityStats/Orc";
    public const string PATH_STAT_TROLL = "EntityStats/Troll";
    public const string PATH_STAT_BOSS = "EntityStats/Boss";

    // Tables
    public const string PATH_WEAPON_TABLE = "GameData/Weapons/WeaponTable";
    public const string PATH_SKILL_TABLE = "GameData/Skills/SkillTable";
    public const string PATH_ENTITY_STATS_TABLE = "GameData/EntityStats/EntityStatsTable";

    // Projectiles
    public const string PATH_PROJECTILE_SKILL = "Projectiles/SkillProjectile";
    public const string PATH_PROJECTILE_ARROW = "Projectiles/ArrowProjectile";
    public const string PATH_PROJECTILE_MONSTER = "Projectiles/MonsterProjectile";
    public const string PATH_PROJECTILE_BOSS = "Projectiles/BossProjectile";

    // Effects
    public const string PATH_EFFECT_FIRE = "Effects/FireGround";
    public const string PATH_EFFECT_POISON = "Effects/PoisonGround";
    public const string PATH_EFFECT_ICE = "Effects/IceGround";

    // Characters
    public const string PATH_CHARACTER_MINION = "Characters/Minion";
    public const string PATH_CHARACTER_PLAYER = "Characters/Player";

    // ===== Convenience Methods =====
    public static LayerMask GetTeamMask(int teamNumber)
    {
        return teamNumber == 1 ? MASK_TEAM1 : MASK_TEAM2;
    }

    public static int GetTeamLayer(int teamNumber)
    {
        return teamNumber == 1 ? LAYER_TEAM1_INT : LAYER_TEAM2_INT;
    }

    // 소유자의 팀에 따라 반대 팀을 타겟 레이어로 반환
    public static LayerMask GetTargetLayerForOwner(int ownerLayer)
    {
        return ownerLayer == LAYER_TEAM1_INT ? MASK_TEAM2 : MASK_TEAM1;
    }

    // Path builders
    public static string GetWeaponPath(string weaponName)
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
}
