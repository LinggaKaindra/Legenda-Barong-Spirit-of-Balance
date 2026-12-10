using UnityEngine;

public static class GameAnalyticsEvent
{
    // =========================
    // Player Information
    // =========================

    public static string PlayerId =>
        SystemInfo.deviceUniqueIdentifier;

    public static string PlayerName =>
        PlayerPrefs.GetString("PLAYER_NAME", "Guest");

    // =========================
    // Gameplay Events
    // =========================

    public static string GameStart => "Game Start";

    public static string GameFinish => "Game Finish";

    public static string PlayerMove => "Player Move";

    public static string PlayerJump => "Player Jump";

    public static string PlayerDamaged => "Player Damaged";

    public static string PlayerDied => "Player Died";

    public static string BasicAttack => "Basic Attack";

    public static string Skill1 => "Skill 1";

    public static string Skill2 => "Skill 2";

    public static string Skill3 => "Skill 3";

    // =========================
    // Resources
    // =========================

    public static string GainSpiritEnergy => "Spirit Energy Collected";

    public static string GainSP => "Gain SP";

    public static string UseSP => "Use SP";

    // =========================
    // Enemy
    // =========================

    public static string EnemyKilled => "Enemy Defeated";

    public static string BossAppear => "Boss Appeared";

    public static string BossCharge => "Boss Charge";

    public static string BossKilled => "Boss Defeated";

    // =========================
    // NPC
    // =========================

    public static string TalkNPC => "Talk NPC";

    // =========================
    // Other
    // =========================

    public static string DeadZone => "Dead Zone";

    public static string Respawn => "Respawn";
}