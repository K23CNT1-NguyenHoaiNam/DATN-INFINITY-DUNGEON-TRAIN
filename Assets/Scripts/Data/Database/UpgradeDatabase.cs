using System.Collections.Generic;

namespace InfiniteDungeon.Data.Database
{
    public static class UpgradeDatabase
    {
        public struct UpgradeDefinition
        {
            public string id;
            public string name;
            public string description;
            public string theme; // ARCHERO, DEAD CELLS, SOUL KNIGHT, MINECRAFT, CƠ BẢN
            public string themeColor; // Mã màu HEX
            public string iconSprite; // Resources sprite name
            public bool isMilestoneBuff; // Thẻ cột mốc huyền thoại mỗi 5 cấp độ
            public int maxStacks;
            public float bonusDamage;
            public float bonusAttackSpeed;
            public float bonusSpeed;
            public int bonusMaxHp;
            public float bonusCritChance;
            public float bonusLifeSteal;
            public int bonusProjectiles;
            public int bonusPiercing;
            public int bonusArmor;
            public float bonusArmorRegenReduction; // Giảm thời gian hồi giáp (giây)
            public int bonusArmorRegenAmount;       // Tăng lượng giáp hồi mỗi chu kỳ
        }

        // =========================================================================
        // 1. THẺ NÂNG CẤP TIÊU CHUẨN (STANDARD UPGRADES - TỪNG CẤP ĐỘ)
        // =========================================================================
        public static readonly List<UpgradeDefinition> StandardUpgrades = new List<UpgradeDefinition>
        {
            // --- [ARCHERO THEME] ---
            new UpgradeDefinition
            {
                id = "archero_multishot",
                name = "Song Tiễn Liên Hoàn",
                description = "+1 Đường đạn xuất chiêu, +10% Tốc độ xuất chiêu",
                theme = "ARCHERO",
                themeColor = "#22C55E",
                iconSprite = "Sprites/projectile_arrow",
                maxStacks = 2,
                bonusProjectiles = 1,
                bonusAttackSpeed = 0.10f
            },
            new UpgradeDefinition
            {
                id = "archero_iron_armor",
                name = "Thiết Giáp Bảo Hộ",
                description = "+15 Giáp tối đa, -0.5s Thời gian hồi giáp",
                theme = "ARCHERO",
                themeColor = "#22C55E",
                iconSprite = "Sprites/gear_chest",
                maxStacks = 4,
                bonusArmor = 15,
                bonusArmorRegenReduction = 0.5f
            },
            new UpgradeDefinition
            {
                id = "sk_shield_buff",
                name = "Thánh Khiên Hộ Thể",
                description = "+25 Giáp tối đa, +15 Máu tối đa",
                theme = "SOUL KNIGHT",
                themeColor = "#3B82F6",
                iconSprite = "Sprites/gear_chest",
                maxStacks = 3,
                bonusArmor = 25,
                bonusMaxHp = 15
            },
            new UpgradeDefinition
            {
                id = "sk_fast_shield_recovery",
                name = "Tái Tạo Giáp Cấp Tốc",
                description = "-1.0s Thời gian hồi giáp (hồi mỗi 4s thay vì 5s), +20 Giáp tối đa",
                theme = "SOUL KNIGHT",
                themeColor = "#3B82F6",
                iconSprite = "Sprites/gear_chest",
                maxStacks = 3,
                bonusArmor = 20,
                bonusArmorRegenReduction = 1.0f
            },
            new UpgradeDefinition
            {
                id = "dc_armored_skin",
                name = "Lớp Da Bọc Thép",
                description = "+30 Giáp tối đa, tăng cường khả năng chống đỡ đòn đánh",
                theme = "DEAD CELLS",
                themeColor = "#EF4444",
                iconSprite = "Sprites/gear_chest",
                maxStacks = 3,
                bonusArmor = 30
            },
            new UpgradeDefinition
            {
                id = "dc_emergency_repair",
                name = "Tuần Hoàn Huyết Giáp",
                description = "-0.8s Thời gian hồi giáp, +2 Giáp hồi mỗi chu kỳ",
                theme = "DEAD CELLS",
                themeColor = "#EF4444",
                iconSprite = "Sprites/gear_chest",
                maxStacks = 3,
                bonusArmorRegenReduction = 0.8f,
                bonusArmorRegenAmount = 2
            },
            new UpgradeDefinition
            {
                id = "at_nano_shield",
                name = "Giáp Sinh Học Vương Quốc Ooo",
                description = "-1.2s Thời gian hồi giáp, +25 Giáp tối đa",
                theme = "ADVENTURE TIME",
                themeColor = "#FBBF24",
                iconSprite = "Sprites/gear_chest",
                maxStacks = 2,
                bonusArmor = 25,
                bonusArmorRegenReduction = 1.2f
            },
            new UpgradeDefinition
            {
                id = "archero_shield_overclock",
                name = "Quang Giáp Hộ Mệnh",
                description = "-0.7s Thời gian hồi giáp, +25 Máu tối đa",
                theme = "ARCHERO",
                themeColor = "#22C55E",
                iconSprite = "Sprites/gear_chest",
                maxStacks = 3,
                bonusArmorRegenReduction = 0.7f,
                bonusMaxHp = 25
            },
            new UpgradeDefinition
            {
                id = "archero_blaze",
                name = "Hỏa Tiễn Bùng Cháy",
                description = "+12% Sát thương, đòn đánh thiêu đốt quái vật gây sát thương lửa trong 3s",
                theme = "ARCHERO",
                themeColor = "#22C55E",
                iconSprite = "Sprites/projectile_spirit_flame",
                maxStacks = 3,
                bonusDamage = 0.12f
            },
            new UpgradeDefinition
            {
                id = "archero_frost",
                name = "Băng Tiễn Tê Liệt",
                description = "Đòn đánh đóng băng làm chậm 45% tốc độ di chuyển và tấn công của quái vật",
                theme = "ARCHERO",
                themeColor = "#22C55E",
                iconSprite = "Sprites/pet_frost_wolf",
                maxStacks = 3,
                bonusDamage = 0.08f
            },
            new UpgradeDefinition
            {
                id = "archero_bloodthirst",
                name = "Khát Máu Sinh Tồn",
                description = "+6% Hút máu, hạ gục mỗi quái vật lập tức hồi 3 máu",
                theme = "ARCHERO",
                themeColor = "#22C55E",
                iconSprite = "Sprites/pickup_health",
                maxStacks = 3,
                bonusLifeSteal = 0.06f
            },

            // --- [DEAD CELLS THEME] ---
            new UpgradeDefinition
            {
                id = "dc_point_blank",
                name = "Áp Sát Trảm Sát",
                description = "+25% Sát thương lên mục tiêu cự ly gần (<3m), +10% Tỉ lệ bạo kích",
                theme = "DEAD CELLS",
                themeColor = "#EF4444",
                iconSprite = "Sprites/saw_blade",
                maxStacks = 3,
                bonusDamage = 0.15f,
                bonusCritChance = 0.10f
            },
            new UpgradeDefinition
            {
                id = "dc_necromancy",
                name = "Thuật Chiêu Hồn",
                description = "+35 Máu tối đa, hạ gục quái vật hồi phục ngay 4 máu",
                theme = "DEAD CELLS",
                themeColor = "#EF4444",
                iconSprite = "Sprites/projectile_dark_skull",
                maxStacks = 3,
                bonusMaxHp = 35
            },
            new UpgradeDefinition
            {
                id = "dc_brutality",
                name = "Bạo Tàn Cuồng Sát",
                description = "+20% Tổng sát thương, +15% Tốc độ xuất chiêu",
                theme = "DEAD CELLS",
                themeColor = "#EF4444",
                iconSprite = "Sprites/cursed_axe",
                maxStacks = 4,
                bonusDamage = 0.20f,
                bonusAttackSpeed = 0.15f
            },

            // --- [SOUL KNIGHT THEME] ---
            new UpgradeDefinition
            {
                id = "sk_shotgun_buff",
                name = "Bão Đạn Tán Xạ",
                description = "+2 Tia đạn xuất chiêu, tăng lực đẩy lùi và diện bao phủ",
                theme = "SOUL KNIGHT",
                themeColor = "#06B6D4",
                iconSprite = "Sprites/bad_pistol",
                maxStacks = 2,
                bonusProjectiles = 2
            },
            new UpgradeDefinition
            {
                id = "sk_elemental_crit",
                name = "Bạo Kích Nguyên Tố",
                description = "+12% Tỉ lệ bạo kích, đòn bạo kích kích hoạt đồng thời hiệu ứng Lửa và Độc",
                theme = "SOUL KNIGHT",
                themeColor = "#06B6D4",
                iconSprite = "Sprites/soul_calibre",
                maxStacks = 3,
                bonusCritChance = 0.12f
            },

            // --- [MINECRAFT THEME] ---
            new UpgradeDefinition
            {
                id = "mc_sharpness",
                name = "Sắc Bén V Cực Hạn",
                description = "+22% Tổng sát thương, +2 Xuyên thấu mục tiêu",
                theme = "MINECRAFT",
                themeColor = "#EAB308",
                iconSprite = "Sprites/weapon_sword",
                maxStacks = 5,
                bonusDamage = 0.22f,
                bonusPiercing = 2
            },
            new UpgradeDefinition
            {
                id = "mc_echo",
                name = "Âm Vang Chiến Hồn",
                description = "+18% Tốc độ xuất chiêu, 25% cơ hội mỗi đòn đánh lập tức tung thêm một đòn phụ",
                theme = "MINECRAFT",
                themeColor = "#EAB308",
                iconSprite = "Sprites/titan_shroud",
                maxStacks = 2,
                bonusAttackSpeed = 0.18f
            },

            // --- [CƠ BẢN / CLASSIC FUNDAMENTALS] ---
            new UpgradeDefinition
            {
                id = "damage_up",
                name = "Tăng Sức Mạnh",
                description = "+15% Tổng sát thương cơ bản",
                theme = "CƠ BẢN",
                themeColor = "#60A5FA",
                iconSprite = "Sprites/weapon_sword",
                maxStacks = 5,
                bonusDamage = 0.15f
            },
            new UpgradeDefinition
            {
                id = "attack_speed_up",
                name = "Tốc Độ Đánh",
                description = "+18% Tốc độ xuất chiêu của vũ khí",
                theme = "CƠ BẢN",
                themeColor = "#60A5FA",
                iconSprite = "Sprites/weapon_wand",
                maxStacks = 5,
                bonusAttackSpeed = 0.18f
            },
            new UpgradeDefinition
            {
                id = "speed_up",
                name = "Bước Chân Thần Tốc",
                description = "+12.5 Tốc độ di chuyển (giảm 50% hiệu lực)",
                theme = "CƠ BẢN",
                themeColor = "#60A5FA",
                iconSprite = "Sprites/gear_boots",
                maxStacks = 4,
                bonusSpeed = 25f // RunState áp dụng * 0.5f = +12.5f tốc độ
            },
            new UpgradeDefinition
            {
                id = "health_up",
                name = "Tăng Sinh Lực",
                description = "+35 Máu tối đa",
                theme = "CƠ BẢN",
                themeColor = "#60A5FA",
                iconSprite = "Sprites/pickup_health",
                maxStacks = 5,
                bonusMaxHp = 35
            },
            new UpgradeDefinition
            {
                id = "crit_chance_up",
                name = "Đòn Trí Mạng",
                description = "+8% Tỉ lệ bạo kích",
                theme = "CƠ BẢN",
                themeColor = "#60A5FA",
                iconSprite = "Sprites/gear_ring",
                maxStacks = 4,
                bonusCritChance = 0.08f
            },
            new UpgradeDefinition
            {
                id = "lifesteal_up",
                name = "Hút Huyết",
                description = "+5% Hút máu khi đánh trúng kẻ địch",
                theme = "CƠ BẢN",
                themeColor = "#60A5FA",
                iconSprite = "Sprites/blood_sword",
                maxStacks = 3,
                bonusLifeSteal = 0.05f
            },
            new UpgradeDefinition
            {
                id = "projectile_up",
                name = "Tăng Đường Đạn",
                description = "+1 Đường đạn bắn thêm",
                theme = "CƠ BẢN",
                themeColor = "#60A5FA",
                iconSprite = "Sprites/projectile_pulse",
                maxStacks = 2,
                bonusProjectiles = 1
            },
            new UpgradeDefinition
            {
                id = "piercing_up",
                name = "Xuyên Giáp Sâu",
                description = "+2 Xuyên thấu mục tiêu",
                theme = "CƠ BẢN",
                themeColor = "#60A5FA",
                iconSprite = "Sprites/projectile_arrow",
                maxStacks = 3,
                bonusPiercing = 2
            }
        };

        // =========================================================================
        // 2. THẺ CỘT MỐC HUYỀN THOẠI (MILESTONE LEGENDARY BUFFS - MỖI 5 CẤP ĐỘ)
        // =========================================================================
        public static readonly List<UpgradeDefinition> MilestoneBuffs = new List<UpgradeDefinition>
        {
            // --- [ARCHERO LEGENDARY] ---
            new UpgradeDefinition
            {
                id = "archero_ricochet",
                name = "Tiễn Đạn Nảy Bật (Archero)",
                description = "Đường đạn khi va trúng kẻ địch sẽ tự động nảy bật sang quái vật lân cận tối đa 2 lần.",
                theme = "ARCHERO",
                themeColor = "#22C55E",
                iconSprite = "Sprites/magic_bow",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "archero_rage",
                name = "Huyết Chiến Cuồng Nộ (Archero)",
                description = "Máu người chơi càng thấp sát thương càng cao, tăng tối đa thêm +80% sát thương khi hấp hối.",
                theme = "ARCHERO",
                themeColor = "#22C55E",
                iconSprite = "Sprites/death_scythe",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "archero_invincible_star",
                name = "Ngôi Sao Hộ Mệnh (Archero)",
                description = "Cứ mỗi 12 giây, nhận được 2.5 giây bất tử hoàn toàn trước mọi sát thương và đòn đánh.",
                theme = "ARCHERO",
                themeColor = "#22C55E",
                iconSprite = "Sprites/pickup_xp",
                isMilestoneBuff = true,
                maxStacks = 1
            },

            // --- [DEAD CELLS LEGENDARY] ---
            new UpgradeDefinition
            {
                id = "dc_yodar_revive",
                name = "Sinh Mạng Thứ Hai Ygdar (Dead Cells)",
                description = "Khi chịu sát thương chí tử, lập tức hồi sinh với 50% HP và đóng băng toàn bộ quái vật quanh sàn.",
                theme = "DEAD CELLS",
                themeColor = "#EF4444",
                iconSprite = "Sprites/corrupted_heart",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "dc_vengeance",
                name = "Phục Thù Bạo Liệt (Dead Cells)",
                description = "Sau khi trúng đòn, giảm 50% sát thương nhận vào tiếp theo và tăng +60% sát thương phản đòn trong 4s.",
                theme = "DEAD CELLS",
                themeColor = "#EF4444",
                iconSprite = "Sprites/blood_sword",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "dc_combo",
                name = "Liên Hoàn Trảm Vũ (Dead Cells)",
                description = "Mỗi đòn đánh trúng liên tiếp tăng +12% sát thương (cộng dồn tối đa 5 tầng, kéo dài 2.5 giây).",
                theme = "DEAD CELLS",
                themeColor = "#EF4444",
                iconSprite = "Sprites/heavy_broadsword",
                isMilestoneBuff = true,
                maxStacks = 1
            },

            // --- [SOUL KNIGHT LEGENDARY] ---
            new UpgradeDefinition
            {
                id = "sk_statue_buff",
                name = "Thánh Tượng Hộ Thể (Soul Knight)",
                description = "Mỗi khi sử dụng kỹ năng trang bị/vũ khí sẽ tạo khiên thần thánh cản phá đòn tấn công tiếp theo.",
                theme = "SOUL KNIGHT",
                themeColor = "#06B6D4",
                iconSprite = "Sprites/paladin_mantle",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "sk_reflect_melee",
                name = "Kiếm Khí Phản Đạn (Soul Knight)",
                description = "Đòn đánh cận chiến chém tan hoặc phản xạ đường đạn của kẻ địch ngược trở lại tiêu diệt chúng.",
                theme = "SOUL KNIGHT",
                themeColor = "#06B6D4",
                iconSprite = "Sprites/knight_visage",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "sk_shockwave_shield",
                name = "Sóng Chấn Động Xung Kích (Soul Knight)",
                description = "Khi nhận sát thương, bộc phát sóng xung kích đẩy lùi và làm choáng quái vật xung quanh trong 1.5s.",
                theme = "SOUL KNIGHT",
                themeColor = "#06B6D4",
                iconSprite = "Sprites/one_punch_glove",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "sk_potion_buff",
                name = "Bình Thần Dược Đại Bổ (Soul Knight)",
                description = "Tăng gấp đôi hiệu lực của tất cả bình máu, kỹ năng hồi phục và nhận thêm +40 Máu tối đa.",
                theme = "SOUL KNIGHT",
                themeColor = "#06B6D4",
                iconSprite = "Sprites/pickup_health",
                isMilestoneBuff = true,
                maxStacks = 1,
                bonusMaxHp = 40
            },
            new UpgradeDefinition
            {
                id = "sk_cdr",
                name = "Pháp Thuật Tối Thượng (Soul Knight)",
                description = "Giảm 35% thời gian hồi chiêu của tất cả kỹ năng trang bị và vũ khí trên người.",
                theme = "SOUL KNIGHT",
                themeColor = "#06B6D4",
                iconSprite = "Sprites/stalker_staff",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "sk_fire_immune",
                name = "Kháng Lửa & Kháng Độc (Soul Knight)",
                description = "Miễn nhiễm 70% sát thương từ hiệu ứng thiêu đốt và độc tố từ quái vật hay sàn tàu.",
                theme = "SOUL KNIGHT",
                themeColor = "#06B6D4",
                iconSprite = "Sprites/alchemist_boots",
                isMilestoneBuff = true,
                maxStacks = 1
            },

            // --- [MINECRAFT LEGENDARY] ---
            new UpgradeDefinition
            {
                id = "mc_thorns",
                name = "Gai Nhọn Phản Sát (Minecraft)",
                description = "Phản lại 100% sát thương cận chiến mà quái vật gây ra cho bản thân.",
                theme = "MINECRAFT",
                themeColor = "#EAB308",
                iconSprite = "Sprites/mutated_carapace",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "mc_radiance",
                name = "Thánh Quang Tỏa Rạng (Minecraft Dungeons)",
                description = "20% cơ hội mỗi đòn đánh tạo một vòng thánh quang hồi 15 máu và gây sát thương diện rộng.",
                theme = "MINECRAFT",
                themeColor = "#EAB308",
                iconSprite = "Sprites/suns_grace",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "mc_swirling",
                name = "Lốc Xoáy Kiếm Khí (Minecraft Dungeons)",
                description = "Cứ mỗi đòn đánh thứ 3 vung ra cơn lốc xoáy trảm kích 360 độ quanh thân chém nát quái vật.",
                theme = "MINECRAFT",
                themeColor = "#EAB308",
                iconSprite = "Sprites/cursed_axe",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "mc_gravity",
                name = "Trọng Lực Vực Thẳm (Minecraft Dungeons)",
                description = "Đòn đánh có xác suất tạo hố đen hút gom toàn bộ quái vật xung quanh về một điểm duy nhất.",
                theme = "MINECRAFT",
                themeColor = "#EAB308",
                iconSprite = "Sprites/void_stride",
                isMilestoneBuff = true,
                maxStacks = 1
            },
            new UpgradeDefinition
            {
                id = "mc_chain_reaction",
                name = "Phản Ứng Dây Chuyền (Minecraft Dungeons)",
                description = "Đạn bắn trúng kẻ địch có 35% cơ hội bắn bung ra 4 tia đạn phụ về bốn hướng.",
                theme = "MINECRAFT",
                themeColor = "#EAB308",
                iconSprite = "Sprites/projectile_pulse",
                isMilestoneBuff = true,
                maxStacks = 1
            }
        };

        /// <summary>
        /// Danh sách Thẻ Nâng Cấp Vô Tận (Repeatable Fallback Upgrades):
        /// Đảm bảo khi người chơi lên cấp cao (Cấp 11, Cấp 15+) hoặc khi các thẻ kỹ năng đã đạt max cấp,
        /// hệ thống LUÔN LUÔN có đủ 3 thẻ bài để người chơi lựa chọn, không bao giờ bị lỗi mất thẻ nâng cấp.
        /// </summary>
        public static readonly UpgradeDefinition[] InfiniteUpgrades = new UpgradeDefinition[]
        {
            new UpgradeDefinition
            {
                id = "inf_strength",
                name = "Cường Lực Vô Tận",
                description = "+12% Sát thương toàn diện cho mọi đòn tấn công và kỹ năng.",
                theme = "CƠ BẢN",
                themeColor = "#EF4444",
                iconSprite = "Sprites/weapon_sword",
                maxStacks = 9999,
                bonusDamage = 0.12f
            },
            new UpgradeDefinition
            {
                id = "inf_vitality",
                name = "Thể Lực Bất Diệt",
                description = "+35 Máu tối đa và hồi phục ngay 50 Máu lập tức.",
                theme = "CƠ BẢN",
                themeColor = "#10B981",
                iconSprite = "Sprites/pickup_health",
                maxStacks = 9999,
                bonusMaxHp = 35
            },
            new UpgradeDefinition
            {
                id = "inf_agility",
                name = "Thần Hành Tiễu Tật",
                description = "+8% Tốc độ đánh và +6% Tốc độ di chuyển.",
                theme = "CƠ BẢN",
                themeColor = "#3B82F6",
                iconSprite = "Sprites/gear_boots",
                maxStacks = 9999,
                bonusAttackSpeed = 0.08f,
                bonusSpeed = 0.06f
            },
            new UpgradeDefinition
            {
                id = "inf_fortune",
                name = "Kim Ngân Tài Phú",
                description = "+60 Đồng Vàng vào túi và +5% Tỷ lệ đòn đánh bạo kích.",
                theme = "CƠ BẢN",
                themeColor = "#F59E0B",
                iconSprite = "Sprites/pickup_gold",
                maxStacks = 9999,
                bonusCritChance = 0.05f
            }
        };

        private static Dictionary<string, UpgradeDefinition> _lookup;

        public static UpgradeDefinition? GetUpgrade(string id)
        {
            if (_lookup == null)
            {
                _lookup = new Dictionary<string, UpgradeDefinition>();
                foreach (var u in StandardUpgrades) _lookup[u.id] = u;
                foreach (var u in MilestoneBuffs) _lookup[u.id] = u;
                foreach (var u in InfiniteUpgrades) _lookup[u.id] = u;
            }
            if (_lookup.TryGetValue(id, out var def)) return def;
            return null;
        }
    }
}
