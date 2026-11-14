using System;

namespace InfiniteDungeon.Data.Database
{
    /// <summary>
    /// Central balancing database ported directly from src/data/balancing.ts
    /// All difficulty scaling formulas and progression metrics live here.
    /// </summary>
    public static class BalancingDatabase
    {
        // === Difficulty Scaling per Carriage ===
        public const float ENEMY_HP_SCALE_PER_CARRIAGE = 0.14f;
        public const float ENEMY_DAMAGE_SCALE_PER_CARRIAGE = 0.12f;
        public const float ENEMY_SPEED_SCALE_PER_CARRIAGE = 0.025f;
        public const float ENEMY_SPEED_SCALE_CAP = 2.0f;
        public const float ENEMY_COUNT_SCALE_PER_CARRIAGE = 0.10f;
        public const float ELITE_CHANCE_PER_CARRIAGE = 0.03f;
        public const float ELITE_CHANCE_CAP = 0.50f;

        // === Boss Scaling ===
        public const float BOSS_HP_MULTIPLIER = 4.0f; // Máu Boss cân bằng
        public const float BOSS_DAMAGE_MULTIPLIER = 0.825f; // Giảm 70% sát thương từ Boss (2.5f * 1.10f * 0.30f = 0.825f)
        public const int BOSS_INTERVAL = 10; // Boss encounter every 10 carriages!

        // === XP Formula ===
        public const int XP_BASE = 50;
        public const float XP_SCALING = 1.30f;

        public struct DifficultyParams
        {
            public float hpMultiplier;
            public float damageMultiplier;
            public float speedMultiplier;
            public float countMultiplier;
            public float eliteChance;
        }

        public static DifficultyParams GetDifficultyForCarriage(int carriage)
        {
            int c = Math.Max(0, carriage - 1);
            float extraScaling = c > 4 ? (float)(Math.Pow(c - 4, 1.15) * 0.04) : 0f;
            return new DifficultyParams
            {
                hpMultiplier = 1f + c * ENEMY_HP_SCALE_PER_CARRIAGE + extraScaling,
                damageMultiplier = 1f + c * ENEMY_DAMAGE_SCALE_PER_CARRIAGE + extraScaling * 0.8f,
                speedMultiplier = Math.Min(1f + c * ENEMY_SPEED_SCALE_PER_CARRIAGE, ENEMY_SPEED_SCALE_CAP),
                countMultiplier = 1f + c * ENEMY_COUNT_SCALE_PER_CARRIAGE,
                eliteChance = Math.Min(c * ELITE_CHANCE_PER_CARRIAGE, ELITE_CHANCE_CAP)
            };
        }

        public static int XpForLevel(int level)
        {
            int safeLvl = Math.Min(Math.Max(1, level), 50);
            double val = XP_BASE * Math.Pow(XP_SCALING, safeLvl - 1);
            if (val > 1000000) val = 1000000;
            return Math.Max(10, (int)Math.Floor(val));
        }
    }
}
