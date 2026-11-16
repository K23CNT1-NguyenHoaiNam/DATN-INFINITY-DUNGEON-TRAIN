using System;
using System.Collections.Generic;
using System.Linq;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.Data.Database
{
    public static class WeaponDatabase
    {
        public struct WeaponTemplate
        {
            public string id;
            public string name;
            public WeaponKind kind;
            public string description;
            public int baseDamage;
            public float cooldown;
            public float range;
            public float critChance;
            public int piercingCount;
            public float knockback;
            public ActiveSkillData activeSkill;
            public PassiveSkillData passiveSkill;
        }

        public static readonly Dictionary<string, WeaponTemplate> Templates = new Dictionary<string, WeaponTemplate>
        {
            ["iron_sword"] = new WeaponTemplate
            {
                id = "iron_sword", name = "Iron Sword", kind = WeaponKind.SWORD,
                description = "A reliable blade with balanced swing speed.",
                baseDamage = 18, cooldown = 420f, range = 70f, critChance = 0.08f, piercingCount = 1, knockback = 50f,
                activeSkill = new ActiveSkillData { id = "blade_storm", name = "Blade Storm", description = "Swings in a 360 whirlwind dealing 300% damage", cooldown = 8000f, radius = 90f },
                passiveSkill = new PassiveSkillData { id = "keen_edge", name = "Keen Edge", description = "15% chance on hit to trigger bleeding" }
            },
            ["hunters_bow"] = new WeaponTemplate
            {
                id = "hunters_bow", name = "Hunter's Bow", kind = WeaponKind.BOW,
                description = "Quick shooting recurve bow with high velocity arrows.",
                baseDamage = 13, cooldown = 280f, range = 220f, critChance = 0.16f, piercingCount = 0, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "arrow_rain", name = "Arrow Rain", description = "Fires a barrage of arrows over a targeted area", cooldown = 10000f, radius = 80f },
                passiveSkill = new PassiveSkillData { id = "eagle_eye", name = "Eagle Eye", description = "Increases projectile velocity by 30%" }
            },
            ["oak_wand"] = new WeaponTemplate
            {
                id = "oak_wand", name = "Oak Wand", kind = WeaponKind.WAND,
                description = "Fires slow-moving, penetrating arcane energy spheres.",
                baseDamage = 10, cooldown = 480f, range = 130f, critChance = 0.08f, piercingCount = 1, knockback = 45f,
                activeSkill = new ActiveSkillData { id = "arcane_burst", name = "Arcane Burst", description = "Explodes with arcane power knocking back nearby foes", cooldown = 7500f, radius = 75f }
            },
            ["silver_dagger"] = new WeaponTemplate
            {
                id = "silver_dagger", name = "Silver Dagger", kind = WeaponKind.DAGGER,
                description = "Extremely rapid slashes with high critical rate.",
                baseDamage = 11, cooldown = 200f, range = 50f, critChance = 0.22f, piercingCount = 0, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "shadow_step", name = "Shadow Step", description = "Dashes behind target delivering a guaranteed critical strike", cooldown = 6000f }
            },
            ["battle_axe"] = new WeaponTemplate
            {
                id = "battle_axe", name = "Battle Axe", kind = WeaponKind.AXE,
                description = "Heavy cleaving axe with formidable knockback.",
                baseDamage = 26, cooldown = 600f, range = 75f, critChance = 0.06f, piercingCount = 2, knockback = 90f,
                activeSkill = new ActiveSkillData { id = "ground_cleave", name = "Ground Cleave", description = "Slams the ground sending a shockwave that stuns foes", cooldown = 9000f, radius = 85f }
            },
            ["crystal_staff"] = new WeaponTemplate
            {
                id = "crystal_staff", name = "Crystal Staff", kind = WeaponKind.STAFF,
                description = "Channels piercing elemental beams.",
                baseDamage = 22, cooldown = 520f, range = 160f, critChance = 0.14f, piercingCount = 3, knockback = 45f,
                activeSkill = new ActiveSkillData { id = "chain_lightning", name = "Chain Lightning", description = "Shoots lightning zapping up to 8 enemies", cooldown = 8500f }
            },
            ["war_spear"] = new WeaponTemplate
            {
                id = "war_spear", name = "War Spear", kind = WeaponKind.SPEAR,
                description = "Thrusting polearm with superior reach.",
                baseDamage = 20, cooldown = 440f, range = 95f, critChance = 0.10f, piercingCount = 2, knockback = 65f,
                activeSkill = new ActiveSkillData { id = "sonic_thrust", name = "Sonic Thrust", description = "Pierces through all enemies in a straight line", cooldown = 7000f }
            },
            ["heavy_crossbow"] = new WeaponTemplate
            {
                id = "heavy_crossbow", name = "Heavy Crossbow", kind = WeaponKind.CROSSBOW,
                description = "High damage bolts with immense penetration.",
                baseDamage = 32, cooldown = 750f, range = 210f, critChance = 0.15f, piercingCount = 4, knockback = 80f,
                activeSkill = new ActiveSkillData { id = "piercing_ballista", name = "Ballista Shot", description = "Fires a giant bolt piercing all obstacles and enemies", cooldown = 11000f }
            },
            ["iron_mace"] = new WeaponTemplate
            {
                id = "iron_mace", name = "Iron Mace", kind = WeaponKind.MACE,
                description = "Crushing blunt weapon that stuns.",
                baseDamage = 24, cooldown = 550f, range = 65f, critChance = 0.08f, piercingCount = 1, knockback = 85f,
                activeSkill = new ActiveSkillData { id = "skull_bash", name = "Skull Bash", description = "Heavy overhead smash stunning enemies for 2.5s", cooldown = 8000f }
            },
            ["grim_scythe"] = new WeaponTemplate
            {
                id = "grim_scythe", name = "Grim Scythe", kind = WeaponKind.SCYTHE,
                description = "Wide curved blade that reaps enemy life essence.",
                baseDamage = 25, cooldown = 500f, range = 85f, critChance = 0.16f, piercingCount = 3, knockback = 60f,
                activeSkill = new ActiveSkillData { id = "reapers_harvest", name = "Reaper's Harvest", description = "Reaps souls, instantly executing foes below 20% HP", cooldown = 12000f, radius = 95f }
            },
            ["ancient_tome"] = new WeaponTemplate
            {
                id = "ancient_tome", name = "Ancient Tome", kind = WeaponKind.TOME,
                description = "Forbidden grimoire casting orbiting magic projectile runes.",
                baseDamage = 19, cooldown = 460f, range = 130f, critChance = 0.18f, piercingCount = 2, knockback = 35f,
                activeSkill = new ActiveSkillData { id = "forbidden_blackhole", name = "Gravity Well", description = "Creates a vortex pulling all enemies together", cooldown = 13000f, radius = 100f }
            },
            ["war_hammer"] = new WeaponTemplate
            {
                id = "war_hammer", name = "War Hammer", kind = WeaponKind.HAMMER,
                description = "Titan hammer delivering devastating earthquakes.",
                baseDamage = 36, cooldown = 850f, range = 80f, critChance = 0.07f, piercingCount = 2, knockback = 120f,
                activeSkill = new ActiveSkillData { id = "earthquake_slam", name = "Earthquake Slam", description = "Slams the ground shaking earth and stunning nearby foes", cooldown = 10000f, radius = 90f },
                passiveSkill = new PassiveSkillData { id = "shockwave", name = "Shockwave Ring", description = "Generates a secondary kinetic pulse on hit" }
            },

            // ========================================================
            // [DEAD CELLS THEME - SÁT THƯƠNG CHÍ MẠNG & HUYẾT TỘC ĐOẠT MỆNH]
            // ========================================================
            ["blood_sword"] = new WeaponTemplate
            {
                id = "blood_sword", name = "Huyết Kiếm Đoạt Mệnh", kind = WeaponKind.SWORD,
                description = "Thanh kiếm rỉ máu từ hầm ngục Dead Cells, chém ngọt và găm lại vết thương rỉ máu liên hồi.",
                baseDamage = 20, cooldown = 380f, range = 75f, critChance = 0.14f, piercingCount = 1, knockback = 40f,
                activeSkill = new ActiveSkillData { id = "crimson_slash", name = "Nhát Chém Đoạt Hồn", description = "Vung kiếm đoạt mạng gây 280% sát thương diện rộng và rỉ máu", cooldown = 7500f, radius = 80f },
                passiveSkill = new PassiveSkillData { id = "hemorrhage", name = "Vết Thương Tê Liệt", description = "Mỗi đòn đánh khiến mục tiêu chảy máu liên tục trong 3s" }
            },
            ["heavy_broadsword"] = new WeaponTemplate
            {
                id = "heavy_broadsword", name = "Đại Cự Kiếm Tử Thần", kind = WeaponKind.SWORD,
                description = "Cự kiếm khổng lồ nặng tựa nghìn cân, vung chém chậm nhưng quét sạch quái vật trong góc rộng.",
                baseDamage = 42, cooldown = 820f, range = 90f, critChance = 0.18f, piercingCount = 3, knockback = 110f,
                activeSkill = new ActiveSkillData { id = "cataclysm_cleave", name = "Trảm Kích Hủy Diệt", description = "Bổ nhát chém cuồng nộ gây 450% sát thương và hất văng mọi kẻ thù", cooldown = 10000f, radius = 100f },
                passiveSkill = new PassiveSkillData { id = "colossus_strike", name = "Kình Lực Bất Bại", description = "Tăng 100% lực đẩy lùi và làm choáng kẻ địch 1 giây" }
            },
            ["electric_whip"] = new WeaponTemplate
            {
                id = "electric_whip", name = "Roi Lôi Đình Vực Thẳm", kind = WeaponKind.WAND,
                description = "Roi năng lượng phóng ra chuỗi tia sét ma thuật, phóng thẳng và nhảy tia qua kẻ địch kề cận.",
                baseDamage = 16, cooldown = 300f, range = 110f, critChance = 0.12f, piercingCount = 2, knockback = 25f,
                activeSkill = new ActiveSkillData { id = "thunder_surge", name = "Sấm Giật Liên Hoàn", description = "Phóng luồng điện cao thế giật tê liệt toàn bộ quái trong phạm vi", cooldown = 8000f, radius = 85f },
                passiveSkill = new PassiveSkillData { id = "static_charge", name = "Xung Điện Phản Hồi", description = "Đòn đánh lan sang kẻ địch gần nhất gây 60% sát thương" }
            },

            // ========================================================
            // [SOUL KNIGHT THEME - MA ĐẠO CƠ KHÍ & HỎA LỰC XUYÊN THẤU]
            // ========================================================
            ["bad_pistol"] = new WeaponTemplate
            {
                id = "bad_pistol", name = "Súng Hắc Kim Phế Tích", kind = WeaponKind.CROSSBOW,
                description = "Khẩu súng lục cổ lỗ sĩ trứ danh nhưng bắn cực nhanh, hỏa lực ổn định và độ giật thấp.",
                baseDamage = 12, cooldown = 180f, range = 190f, critChance = 0.10f, piercingCount = 1, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "rapid_burst", name = "Hỏa Lực Cuồng Loạn", description = "Xả liên tiếp 6 mũi đạn hắc kim trong chớp mắt", cooldown = 6000f },
                passiveSkill = new PassiveSkillData { id = "overclocked_chamber", name = "Băng Đạn Cổ Khắc", description = "Tăng 25% tốc độ bắn khi máu dưới 50%" }
            },
            ["soul_calibre"] = new WeaponTemplate
            {
                id = "soul_calibre", name = "Hồn Phách Thần Xạ", kind = WeaponKind.CROSSBOW,
                description = "Vũ khí bắn tỉa huyền thoại của Soul Knight, bắn phát nào là xuyên nát linh hồn và giáp trụ kẻ thù.",
                baseDamage = 48, cooldown = 1100f, range = 280f, critChance = 0.32f, piercingCount = 6, knockback = 120f,
                activeSkill = new ActiveSkillData { id = "phantom_snipe", name = "Xạ Kích Xuyên Linh", description = "Bắn phát đạn hủy diệt xuyên thấu mọi vật cản gây 500% sát thương", cooldown = 12000f },
                passiveSkill = new PassiveSkillData { id = "soul_piercer", name = "Bách Phát Bách Trúng", description = "Bỏ qua 50% chỉ số giáp của đối thủ" }
            },
            ["magic_bow"] = new WeaponTemplate
            {
                id = "magic_bow", name = "Cung Ma Thuật Ngũ Tiễn", kind = WeaponKind.BOW,
                description = "Cung ma đạo bắn ra chùm 5 mũi tên ánh sáng lượn vòng tự tìm mục tiêu xung quanh.",
                baseDamage = 15, cooldown = 400f, range = 220f, critChance = 0.20f, piercingCount = 2, knockback = 35f,
                activeSkill = new ActiveSkillData { id = "astral_volley", name = "Ngũ Tiễn Hợp Nhất", description = "Bắn loạt 5 mũi tên sao băng tầm nhiệt rượt đuổi quái vật", cooldown = 8500f },
                passiveSkill = new PassiveSkillData { id = "tracking_essence", name = "Tầm Nhiệt Linh Hồn", description = "Mũi tên có quỹ đạo uốn lượn bám đuổi quái vật" }
            },

            // ========================================================
            // [ARCHERO THEME - TỐC ĐỘ BẠO KÍCH & LƯỠI HÁI TRẢM SÁT]
            // ========================================================
            ["death_scythe"] = new WeaponTemplate
            {
                id = "death_scythe", name = "Lưỡi Hái Thần Chết", kind = WeaponKind.SCYTHE,
                description = "Lưỡi hái đen tuyền chém hình bán nguyệt rộng, có tỷ lệ lập tức trảm sát kẻ thù sắp chết.",
                baseDamage = 34, cooldown = 650f, range = 115f, critChance = 0.16f, piercingCount = 3, knockback = 95f,
                activeSkill = new ActiveSkillData { id = "soul_harvest", name = "Thu Hoạch Linh Hồn", description = "Trảm sát tức thì mọi quái thường có máu dưới 30%", cooldown = 11000f, radius = 90f },
                passiveSkill = new PassiveSkillData { id = "headhunter", name = "Đoạt Mạng Bạo Phát", description = "Hạ gục kẻ địch tăng 25% tốc độ chạy trong 3 giây" }
            },
            ["saw_blade"] = new WeaponTemplate
            {
                id = "saw_blade", name = "Phi Đao Răng Cưa Huyết Nguyệt", kind = WeaponKind.DAGGER,
                description = "Phi đao răng cưa xoay tít với tốc độ xuất chiêu cực nhanh, xé rách da thịt quái vật.",
                baseDamage = 9, cooldown = 140f, range = 60f, critChance = 0.24f, piercingCount = 0, knockback = 15f,
                activeSkill = new ActiveSkillData { id = "bloodthirsty_flurry", name = "Cuồng Phong Lưỡi Dao", description = "Tăng gấp đôi tốc độ đánh liên hoàn trong 4 giây", cooldown = 8000f },
                passiveSkill = new PassiveSkillData { id = "first_strike", name = "Nhát Cắt Sắc Lẹm", description = "Đòn đánh đầu tiên trúng đích luôn gây sát thương bạo kích" }
            },
            ["stalker_staff"] = new WeaponTemplate
            {
                id = "stalker_staff", name = "Quyền Trượng Theo Dấu", kind = WeaponKind.STAFF,
                description = "Quyền trượng u tối phóng ra những quả cầu hư không uốn lượn truy đuổi kẻ thù gắt gao.",
                baseDamage = 23, cooldown = 460f, range = 170f, critChance = 0.15f, piercingCount = 2, knockback = 40f,
                activeSkill = new ActiveSkillData { id = "void_orb_barrage", name = "Mưa Cầu Hư Không", description = "Triệu hồi 4 quả cầu hư không bay vòng quanh tấn công kẻ thù", cooldown = 9500f, radius = 80f },
                passiveSkill = new PassiveSkillData { id = "curved_trajectory", name = "Quỹ Đạo Biến Ảo", description = "Cầu ma pháp tự động chuyển hướng khóa vào kẻ thù gần nhất" }
            },

            // ========================================================
            // [MINECRAFT DUNGEONS THEME - THÁNH QUANG & RÌU XOAY TỬ THẦN]
            // ========================================================
            ["suns_grace"] = new WeaponTemplate
            {
                id = "suns_grace", name = "Chùy Thái Dương Rạng Đông", kind = WeaponKind.MACE,
                description = "Chùy thánh đúc bằng vàng thái dương của Minecraft Dungeons, có hào quang hồi phục sinh mệnh.",
                baseDamage = 27, cooldown = 520f, range = 75f, critChance = 0.12f, piercingCount = 2, knockback = 80f,
                activeSkill = new ActiveSkillData { id = "radiant_burst", name = "Thái Dương Khai Hoa", description = "Bộc phát vầng sáng thánh quang hồi 25 HP và gây sát thương xung quanh", cooldown = 10000f, radius = 85f },
                passiveSkill = new PassiveSkillData { id = "radiance", name = "Thánh Quang Tỏa Rạng", description = "20% cơ hội mỗi đòn đánh hồi lại 6 máu cho bản thân" }
            },
            ["cursed_axe"] = new WeaponTemplate
            {
                id = "cursed_axe", name = "Rìu Nguyền Rủa Hắc Ám", kind = WeaponKind.AXE,
                description = "Rìu chiến hai lưỡi hắc ám mang theo lời nguyền cổ đại, mỗi cú vung tạo cơn lốc trảm sát 360 độ.",
                baseDamage = 32, cooldown = 680f, range = 85f, critChance = 0.14f, piercingCount = 3, knockback = 90f,
                activeSkill = new ActiveSkillData { id = "whirlwind_ruin", name = "Lốc Xoáy Tử Thần", description = "Xoay tít lưỡi rìu chém liên tục 3 vòng quanh thân", cooldown = 9000f, radius = 90f },
                passiveSkill = new PassiveSkillData { id = "exploding_mobs", name = "Nổ Xác Bội Phần", description = "Quái vật bị tiêu diệt phát nổ gây sát thương cho quái vật lân cận" }
            },
            ["nightmares_bite"] = new WeaponTemplate
            {
                id = "nightmares_bite", name = "Song Đao Ác Mộng U Tối", kind = WeaponKind.DAGGER,
                description = "Cặp đao rèn từ nanh vuốt bóng đêm, tẩm kịch độc khiến kẻ thù suy kiệt theo từng giây.",
                baseDamage = 14, cooldown = 220f, range = 55f, critChance = 0.26f, piercingCount = 1, knockback = 25f,
                activeSkill = new ActiveSkillData { id = "venomous_dash", name = "Ám Dạ Độc Vũ", description = "Lướt qua bóng tối đâm trúng mục tiêu và phủ độc cực mạnh", cooldown = 6500f },
                passiveSkill = new PassiveSkillData { id = "lingering_toxin", name = "Nọc Độc Ác Mộng", description = "Mục tiêu trúng đòn chịu 8 sát thương độc mỗi giây trong 4s" }
            }
,
            // ==========================================
            // [ADVENTURE TIME THEME WEAPONS]
            // ==========================================
            ["finn_sword"] = new WeaponTemplate
            {
                id = "finn_sword", name = "Bảo Kiếm Finn (Finn Sword)", kind = WeaponKind.SWORD,
                description = "Thanh bảo kiếm tinh khiết mang linh hồn của người anh hùng Finn xứ Ooo, tốc độ chém bão táp.",
                baseDamage = 22, cooldown = 320f, range = 78f, critChance = 0.18f, piercingCount = 1, knockback = 55f,
                activeSkill = new ActiveSkillData { id = "hero_slash", name = "Nhát Chém Anh Hùng", description = "Vung kiếm phóng ra sóng kiếm khí hoàng kim chém tan hàng ngũ địch", cooldown = 6500f, radius = 90f },
                passiveSkill = new PassiveSkillData { id = "finn_courage", name = "Dũng Khí Ooo", description = "Mỗi khi tiêu diệt quái vật tăng 10% tốc chạy trong 3s" }
            },
            ["demon_blood_sword"] = new WeaponTemplate
            {
                id = "demon_blood_sword", name = "Huyết Kiếm Ma Tộc (Demon Blood Sword)", kind = WeaponKind.SWORD,
                description = "Rèn từ máu quỷ Kee-Oth, lưỡi kiếm đỏ rực nuốt chửng sinh lực kẻ thù theo từng đòn chém.",
                baseDamage = 28, cooldown = 450f, range = 82f, critChance = 0.20f, piercingCount = 2, knockback = 65f,
                activeSkill = new ActiveSkillData { id = "demon_inferno", name = "Ma Hỏa Liệt Trảm", description = "Giải phóng ngọn lửa địa ngục thiêu rụi khu vực xung quanh", cooldown = 8000f, radius = 100f },
                passiveSkill = new PassiveSkillData { id = "blood_drain", name = "Hút Máu Ma Quỷ", description = "Hồi phục 5% lượng sát thương gây ra thành máu cho bản thân" }
            },
            ["grass_sword"] = new WeaponTemplate
            {
                id = "grass_sword", name = "Kiếm Cỏ Nguyền Rủa (Grass Sword)", kind = WeaponKind.SWORD,
                description = "Lưỡi kiếm cỏ ma thuật tự quấn lấy cổ tay chủ nhân, tốc độ vung chém nhanh như gió lốc.",
                baseDamage = 16, cooldown = 180f, range = 65f, critChance = 0.22f, piercingCount = 1, knockback = 30f,
                activeSkill = new ActiveSkillData { id = "grass_whip", name = "Roi Cỏ Bão Táp", description = "Quất roi cỏ liên hoàn 6 nhát cực nhanh làm choáng mục tiêu", cooldown = 5000f, radius = 75f },
                passiveSkill = new PassiveSkillData { id = "living_blade", name = "Lưỡi Cỏ Sinh Tồn", description = "30% cơ hội mỗi nhát chém tung thêm một tia cỏ phụ trợ" }
            },
            ["scarlet_golden_sword"] = new WeaponTemplate
            {
                id = "scarlet_golden_sword", name = "Hoàng Kim Kiếm Scarlet", kind = WeaponKind.SWORD,
                description = "Thanh kiếm cổ lỗ sứt mẻ đầu tiên của Finn, mộc mạc nhưng ẩn chứa sức mạnh đập tan mọi giáp trụ.",
                baseDamage = 24, cooldown = 380f, range = 72f, critChance = 0.12f, piercingCount = 1, knockback = 70f,
                activeSkill = new ActiveSkillData { id = "scarlet_strike", name = "Cú Bổ Hoàng Kim", description = "Bổ thẳng xuống đất tạo chấn động làm ngã toàn bộ quái vật", cooldown = 7000f, radius = 80f }
            },
            ["night_sword"] = new WeaponTemplate
            {
                id = "night_sword", name = "Dạ Kiếm Hư Không (Night Sword)", kind = WeaponKind.SWORD,
                description = "Được rèn từ bóng đêm của Thế Giới Đêm, hấp thu linh hồn và tăng tiến sát thương trong bóng tối.",
                baseDamage = 26, cooldown = 400f, range = 80f, critChance = 0.25f, piercingCount = 2, knockback = 50f,
                activeSkill = new ActiveSkillData { id = "night_pulse", name = "Xung Lực Màn Đêm", description = "Phóng luồng bóng tối làm mù và suy yếu 40% công kích của quái", cooldown = 7500f, radius = 95f }
            },
            ["marceline_bass_axe"] = new WeaponTemplate
            {
                id = "marceline_bass_axe", name = "Rìu Chiến Đàn Bass Của Marceline", kind = WeaponKind.AXE,
                description = "Vũ khí kết hợp giữa cây đàn bass gia truyền và lưỡi rìu chiến khát máu của Nữ Hoàng Ma Cà Rồng.",
                baseDamage = 34, cooldown = 620f, range = 90f, critChance = 0.15f, piercingCount = 3, knockback = 95f,
                activeSkill = new ActiveSkillData { id = "sonic_shriek", name = "Sóng Âm Gào Thét", description = "Gảy hợp âm hủy diệt đẩy lùi và làm choáng toàn bộ kẻ thù trong toa", cooldown = 9000f, radius = 120f },
                passiveSkill = new PassiveSkillData { id = "vampire_melody", name = "Giai Điệu Ma Cà Rồng", description = "Tiêu diệt kẻ địch hồi lại 8 điểm sinh lực" }
            },

            // ==========================================
            // [DEAD CELLS THEME WEAPONS]
            // ==========================================
            ["dc_vorpan"] = new WeaponTemplate
            {
                id = "dc_vorpan", name = "Chảo Chiên Thần Thánh (Vorpan)", kind = WeaponKind.MACE,
                description = "Chiếc chảo chiên trứng huyền thoại trong Dead Cells, đập trực diện vào mặt luôn luôn bạo kích!",
                baseDamage = 20, cooldown = 260f, range = 60f, critChance = 0.35f, piercingCount = 0, knockback = 45f,
                activeSkill = new ActiveSkillData { id = "sizzling_clack", name = "Tiếng Đập Cháy Khét", description = "Gõ chảo vang dội làm choáng váng quái vật trong 2 giây", cooldown = 5500f, radius = 65f },
                passiveSkill = new PassiveSkillData { id = "front_crit", name = "Bạo Kích Trực Diện", description = "Đòn đánh từ phía trước luôn gây 150% sát thương chí mạng" }
            },
            ["dc_panchaku"] = new WeaponTemplate
            {
                id = "dc_panchaku", name = "Nhị Khúc Côn Chảo (Panchaku)", kind = WeaponKind.MACE,
                description = "Hai chiếc chảo nối với nhau bằng dây xích, vung múa liên hoàn tạo cơn bão kim loại.",
                baseDamage = 17, cooldown = 200f, range = 65f, critChance = 0.24f, piercingCount = 1, knockback = 40f,
                activeSkill = new ActiveSkillData { id = "pan_barrage", name = "Bão Chảo Cuồng Nộ", description = "Múa nhị khúc côn chảo đánh liên tục 8 nhịp làm bay đạn quái", cooldown = 6000f, radius = 70f }
            },
            ["dc_broadsword"] = new WeaponTemplate
            {
                id = "dc_broadsword", name = "Cự Kiếm Trảm Sát (Broadsword)", kind = WeaponKind.SWORD,
                description = "Thanh kiếm khổng lồ nặng nề, combo nhịp 3 giáng xuống với sức mạnh nghiền nát giáp trụ.",
                baseDamage = 38, cooldown = 720f, range = 95f, critChance = 0.16f, piercingCount = 4, knockback = 110f,
                activeSkill = new ActiveSkillData { id = "cleave_finisher", name = "Nhát Chém Đoạt Mạng", description = "Bổ kiếm sấm sét gây 400% sát thương diện rộng", cooldown = 9500f, radius = 100f }
            },
            ["dc_assassin_dagger"] = new WeaponTemplate
            {
                id = "dc_assassin_dagger", name = "Đoản Kiếm Sát Thủ (Assassin's Dagger)", kind = WeaponKind.DAGGER,
                description = "Lưỡi dao găm sắc bén của sát thủ ngục tối, gây chí mạng chết người khi đâm sau lưng kẻ thù.",
                baseDamage = 13, cooldown = 190f, range = 50f, critChance = 0.40f, piercingCount = 0, knockback = 15f,
                activeSkill = new ActiveSkillData { id = "blink_strike", name = "Dịch Chuyển Ám Sát", description = "Lập tức lướt ra sau lưng mục tiêu và đâm nhát chí mạng", cooldown = 4500f }
            },
            ["dc_cursed_sword"] = new WeaponTemplate
            {
                id = "dc_cursed_sword", name = "Tử Thần Ma Kiếm (Cursed Sword)", kind = WeaponKind.SWORD,
                description = "Lưỡi kiếm mang lời nguyền tử vong, sát thương gấp 3 lần bình thường nhưng đòi hỏi né tránh hoàn hảo.",
                baseDamage = 65, cooldown = 350f, range = 85f, critChance = 0.30f, piercingCount = 2, knockback = 75f,
                activeSkill = new ActiveSkillData { id = "curse_blade_dance", name = "Vũ Điệu Tuyệt Mạng", description = "Giải phóng toàn bộ kiếm khí hủy diệt mọi mục tiêu trước mặt", cooldown = 8000f, radius = 110f }
            },
            ["dc_spartan_sandals"] = new WeaponTemplate
            {
                id = "dc_spartan_sandals", name = "Dép Thần Spartan (Spartan Sandals)", kind = WeaponKind.DAGGER,
                description = "Đôi dép chiến binh giáng cú đạp uy lực cực mạnh, đá văng quái vật đập vào tường gây nổ sát thương.",
                baseDamage = 19, cooldown = 280f, range = 55f, critChance = 0.15f, piercingCount = 1, knockback = 140f,
                activeSkill = new ActiveSkillData { id = "spartan_kick", name = "Cú Đạp Spartan", description = "Đá văng mục tiêu bay xa 10 mét, va vào tường chịu thêm 300% sát thương", cooldown = 4000f }
            },
            ["dc_hayabusa_boots"] = new WeaponTemplate
            {
                id = "dc_hayabusa_boots", name = "Chiến Hài Hayabusa (Hayabusa Boots)", kind = WeaponKind.DAGGER,
                description = "Giày võ thuật cho phép tung ra chuỗi liên hoàn cước nhanh như chớp giật.",
                baseDamage = 16, cooldown = 170f, range = 58f, critChance = 0.28f, piercingCount = 1, knockback = 35f,
                activeSkill = new ActiveSkillData { id = "thousand_kicks", name = "Thiên Toái Cước", description = "Đá liên hoàn 10 đòn trong 1 giây đẩy lùi mọi kẻ địch", cooldown = 5500f, radius = 60f }
            },

            // ==========================================
            // [SOUL KNIGHT THEME WEAPONS]
            // ==========================================
            ["sk_bad_pistol"] = new WeaponTemplate
            {
                id = "sk_bad_pistol", name = "Súng Lục Cùi Bắp (Bad Pistol)", kind = WeaponKind.WAND,
                description = "Khẩu súng khởi đầu huyền thoại của Hiệp Sĩ trong Soul Knight, đơn giản, bắn liên thanh đều đặn.",
                baseDamage = 12, cooldown = 240f, range = 180f, critChance = 0.15f, piercingCount = 0, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "dual_wield", name = "Song Thủ Cuồng Hỏa", description = "Nhân đôi nòng súng bắn gấp đôi số đạn trong 4 giây", cooldown = 7000f }
            },
            ["sk_magic_bow"] = new WeaponTemplate
            {
                id = "sk_magic_bow", name = "Cung Tên Ma Thuật (Magic Bow)", kind = WeaponKind.BOW,
                description = "Cung thần bắn ra 3 mũi tên ma pháp tự động uốn lượn bám đuổi (Homing) mục tiêu.",
                baseDamage = 22, cooldown = 480f, range = 240f, critChance = 0.25f, piercingCount = 2, knockback = 40f,
                activeSkill = new ActiveSkillData { id = "magic_arrow_barrage", name = "Mưa Tiễn Tầm Nhiệt", description = "Phóng 7 mũi tên ma thuật tự tìm diệt quái vật khắp màn chơi", cooldown = 8500f, radius = 150f }
            },
            ["sk_caliburn"] = new WeaponTemplate
            {
                id = "sk_caliburn", name = "Thánh Kiếm Caliburn", kind = WeaponKind.SWORD,
                description = "Vũ khí hoàng gia tối thượng, tụ lực chém ra vệt sóng kiếm khí xanh biếc xuyên thủng mọi hàng phòng ngự.",
                baseDamage = 45, cooldown = 750f, range = 110f, critChance = 0.20f, piercingCount = 6, knockback = 90f,
                activeSkill = new ActiveSkillData { id = "holy_blade_wave", name = "Sóng Kiếm Khổng Lồ", description = "Tụ lực quét một vệt kiếm khí khổng lồ bay xuyên toàn bộ toa tàu", cooldown = 10000f, radius = 180f }
            },
            ["sk_meat"] = new WeaponTemplate
            {
                id = "sk_meat", name = "Tảng Thịt Phòng Ngự (Meat)", kind = WeaponKind.MACE,
                description = "Miếng thịt tươi có tốc độ vung chém nhanh nhất game, vừa tấn công vừa đập tan đạn quái vật.",
                baseDamage = 11, cooldown = 110f, range = 50f, critChance = 0.10f, piercingCount = 1, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "meat_shield", name = "Khiên Thịt Bất Hoại", description = "Xoay tít tảng thịt phản hồi toàn bộ đạn bắn của kẻ thù trong 2.5s", cooldown = 5000f, radius = 60f }
            },
            ["sk_laser_fish"] = new WeaponTemplate
            {
                id = "sk_laser_fish", name = "Cá Bắn Laser (Laser Fish)", kind = WeaponKind.WAND,
                description = "Chú cá biển ngộ nghĩnh phát ra tia laser lạnh buốt đóng băng kẻ thù liên tục.",
                baseDamage = 8, cooldown = 90f, range = 160f, critChance = 0.18f, piercingCount = 3, knockback = 10f,
                activeSkill = new ActiveSkillData { id = "arctic_freeze_beam", name = "Tia Băng Hàn Tuyệt", description = "Bắn chùm tia cực đại đóng băng toàn bộ kẻ địch trên đường thẳng", cooldown = 6500f }
            },
            ["sk_illusion"] = new WeaponTemplate
            {
                id = "sk_illusion", name = "Pháp Trượng Ảo Ảnh (Illusion)", kind = WeaponKind.STAFF,
                description = "Phóng ra chùm tia laser liên tục, duy trì bắn càng lâu sát thương tăng dần theo cấp số nhân.",
                baseDamage = 14, cooldown = 120f, range = 170f, critChance = 0.22f, piercingCount = 2, knockback = 15f,
                activeSkill = new ActiveSkillData { id = "hyper_beam", name = "Chùm Tia Cực Hạn", description = "Tia laser bùng nổ độ rộng gấp ba quét sạch chướng ngại vật", cooldown = 7500f }
            },
            ["sk_groundwater"] = new WeaponTemplate
            {
                id = "sk_groundwater", name = "Súng Nước Ngầm (Groundwater)", kind = WeaponKind.WAND,
                description = "Khẩu súng đắt giá nhất Soul Knight! Tốc độ xả đạn phụ thuộc hoàn toàn vào tốc độ nhấp chuột của bạn.",
                baseDamage = 10, cooldown = 80f, range = 190f, critChance = 0.12f, piercingCount = 0, knockback = 15f,
                activeSkill = new ActiveSkillData { id = "full_auto", name = "Xả Đạn Tối Đa", description = "Tự động bắn 20 viên đạn trong 1.5 giây", cooldown = 6000f }
            },
            ["sk_one_punch"] = new WeaponTemplate
            {
                id = "sk_one_punch", name = "Găng Đấm Phát Chết Luôn (One Punch)", kind = WeaponKind.MACE,
                description = "Chiếc găng tay màu đỏ tụ lực cực hạn, tung ra cú đấm 999 sát thương quét sạch mọi sinh vật.",
                baseDamage = 999, cooldown = 3000f, range = 70f, critChance = 1.0f, piercingCount = 10, knockback = 300f,
                activeSkill = new ActiveSkillData { id = "serious_punch", name = "Cú Đấm Nghiêm Túc", description = "Phóng ra luồng khí áp hủy diệt thổi bay mọi vật thể trên màn hình", cooldown = 30000f, radius = 250f }
            },
            ["sk_thunder_sword"] = new WeaponTemplate
            {
                id = "sk_thunder_sword", name = "Lôi Hỏa Thần Kiếm (Thunder Sword)", kind = WeaponKind.SWORD,
                description = "Bảo kiếm dung hợp sấm sét và lửa đỏ, mỗi nhát vung phóng ra sấm sét giật lan 8 mục tiêu.",
                baseDamage = 35, cooldown = 520f, range = 90f, critChance = 0.28f, piercingCount = 4, knockback = 80f,
                activeSkill = new ActiveSkillData { id = "chain_thunder_storm", name = "Bão Sấm Gián Thần", description = "Gọi thiên lôi giáng xuống giật điện liên hoàn toàn bộ quái vật", cooldown = 8500f, radius = 140f },
                passiveSkill = new PassiveSkillData { id = "shock_stun", name = "Điện Giật Tê Liệt", description = "Đòn đánh có 35% tỉ lệ làm tê liệt quái vật trong 1.5 giây" }
            },

            // ==========================================
            // [ARCHERO THEME WEAPONS]
            // ==========================================
            ["arch_brave_bow"] = new WeaponTemplate
            {
                id = "arch_brave_bow", name = "Dũng Giả Chi Cung (Brave Bow)", kind = WeaponKind.BOW,
                description = "Cung tên kinh điển của Archero, tốc độ bắn cân bằng và tăng vọt sát thương chí mạng.",
                baseDamage = 18, cooldown = 320f, range = 210f, critChance = 0.25f, piercingCount = 0, knockback = 25f,
                activeSkill = new ActiveSkillData { id = "piercing_shot", name = "Mũi Tên Xuyên Phá", description = "Bắn mũi tên cực đại xuyên qua toàn bộ kẻ thù trên đường thẳng", cooldown = 6000f },
                passiveSkill = new PassiveSkillData { id = "crit_boost", name = "Tập Trung Bạo Kích", description = "Tăng thêm +50% sát thương khi đòn đánh nổ chí mạng" }
            },
            ["arch_saw_blade"] = new WeaponTemplate
            {
                id = "arch_saw_blade", name = "Phi Đao Lưỡi Cưa (Saw Blade)", kind = WeaponKind.DAGGER,
                description = "Phi đao có tốc độ phóng cực nhanh, khi bước vào toa tàu mới lập tức tăng 50% tốc đánh.",
                baseDamage = 12, cooldown = 140f, range = 180f, critChance = 0.18f, piercingCount = 0, knockback = 12f,
                activeSkill = new ActiveSkillData { id = "blade_frenzy", name = "Cơn Điên Phi Đao", description = "Phóng liên tiếp 8 phi đao theo hình nón quạt phía trước", cooldown = 5000f, radius = 80f }
            },
            ["arch_tornado"] = new WeaponTemplate
            {
                id = "arch_tornado", name = "Phiến Phong Boomerang (Tornado)", kind = WeaponKind.CROSSBOW,
                description = "Vũ khí boomerang bay xuyên qua kẻ địch và gây thêm sát thương khi quay trở về tay.",
                baseDamage = 19, cooldown = 360f, range = 200f, critChance = 0.16f, piercingCount = 5, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "whirlwind_recall", name = "Thu Hồi Lốc Xoáy", description = "Hút quái vật về trung tâm luồng gió boomerang", cooldown = 6500f, radius = 75f }
            },
            ["arch_brightspear"] = new WeaponTemplate
            {
                id = "arch_brightspear", name = "Quang Minh Thần Thương (Brightspear)", kind = WeaponKind.SPEAR,
                description = "Phóng ra tia thương ánh sáng gần như không có độ trễ đường đạn, bách phát bách trúng.",
                baseDamage = 25, cooldown = 380f, range = 230f, critChance = 0.20f, piercingCount = 1, knockback = 30f,
                activeSkill = new ActiveSkillData { id = "light_ray_barrage", name = "Tia Sáng Trùng Điệp", description = "Bắn chùm 3 tia sáng cực mạnh quét qua màn hình", cooldown = 7000f }
            },
            ["arch_death_scythe"] = new WeaponTemplate
            {
                id = "arch_death_scythe", name = "Tử Thần Chi Liềm (Death Scythe)", kind = WeaponKind.SCYTHE,
                description = "Lưỡi hái tử thần có lực đẩy lùi cực mạnh, có tỷ lệ xử tử trực tiếp quái vật dưới 30% máu.",
                baseDamage = 34, cooldown = 560f, range = 190f, critChance = 0.22f, piercingCount = 1, knockback = 90f,
                activeSkill = new ActiveSkillData { id = "headhunter", name = "Trảm Sát Trực Tiếp", description = "Xoay lưỡi hái quét bán kính rộng, quái dưới 30% máu lập tức bị tiêu diệt", cooldown = 9000f, radius = 85f }
            },
            ["arch_stalker_staff"] = new WeaponTemplate
            {
                id = "arch_stalker_staff", name = "Pháp Trượng Tầm Nhiệt (Stalker Staff)", kind = WeaponKind.STAFF,
                description = "Phóng ra các quả cầu năng lượng tự động bẻ cong quỹ đạo lao vào mục tiêu gần nhất.",
                baseDamage = 20, cooldown = 420f, range = 220f, critChance = 0.24f, piercingCount = 1, knockback = 25f,
                activeSkill = new ActiveSkillData { id = "orbital_orbs", name = "Cầu Năng Lượng Quanh Thân", description = "Tạo 4 quả cầu bay vòng quanh bảo vệ và tấn công kẻ áp sát", cooldown = 7500f, radius = 70f }
            },
            ["arch_demon_blade"] = new WeaponTemplate
            {
                id = "arch_demon_blade", name = "Ma Nhận Thần Vũ (Demon Blade Rain)", kind = WeaponKind.SWORD,
                description = "Bảo kiếm đa năng: Phóng kiếm khí khi ở tầm xa và tự chuyển sang chém cận chiến uy lực khi áp sát.",
                baseDamage = 30, cooldown = 300f, range = 130f, critChance = 0.32f, piercingCount = 2, knockback = 60f,
                activeSkill = new ActiveSkillData { id = "demon_slash_storm", name = "Ma Nhận Bão Táp", description = "Lướt tới chém liên hoàn 5 nhát cực mạnh xung quanh", cooldown = 6500f, radius = 95f },
                passiveSkill = new PassiveSkillData { id = "melee_range_adapt", name = "Thích Ứng Cận Tầm", description = "Chém cận chiến dưới 1.5m được tăng thêm 50% sát thương" }
            }
        };

        public static WeaponItemInstance CreateWeaponItem(string templateId, Rarity rarity = Rarity.COMMON)
        {
            if (templateId == "hunter_bow") templateId = "hunters_bow";
            if (!Templates.TryGetValue(templateId, out var tpl))
            {
                tpl = Templates["iron_sword"];
            }

            float multiplier = 1f + ((int)rarity * 0.35f);
            int baseDurability = GameConstants.GetWeaponBaseDurability(rarity);

            var inst = new WeaponItemInstance
            {
                templateId = tpl.id,
                weaponName = InventoryItemInstance.StripRarityTags(tpl.name),
                kind = tpl.kind,
                rarity = rarity,
                durability = baseDurability,
                maxDurability = baseDurability,
                socketedRunes = new List<RuneItemInstance>(),
                stats = new WeaponStats
                {
                    damage = (int)Math.Round(tpl.baseDamage * multiplier),
                    cooldown = Math.Max(120f, tpl.cooldown / (1f + (int)rarity * 0.06f)),
                    range = tpl.range + ((int)rarity * 6f),
                    critChance = tpl.critChance + ((int)rarity * 0.03f),
                    piercingCount = tpl.piercingCount + ((int)rarity >= 3 ? 1 : 0),
                    knockback = tpl.knockback
                }
            };

            // Legendary tier unlocks skills
            if (rarity == Rarity.LEGENDARY)
            {
                inst.activeSkill = tpl.activeSkill;
                inst.passiveSkill = tpl.passiveSkill;
            }
            else
            {
                inst.activeSkill = null;
                inst.passiveSkill = null;
            }

            return inst;
        }

        public static Rarity? GetNextRarity(Rarity r)
        {
            switch (r)
            {
                case Rarity.COMMON: return Rarity.UNCOMMON;
                case Rarity.UNCOMMON: return Rarity.RARE;
                case Rarity.RARE: return Rarity.EPIC;
                case Rarity.EPIC: return Rarity.LEGENDARY;
                default: return null;
            }
        }

        public static bool CanFuseWeapons(WeaponItemInstance w1, WeaponItemInstance w2)
        {
            if (w1 == null || w2 == null) return false;
            if (w1.uid == w2.uid) return false;
            if (w1.rarity != w2.rarity) return false;
            if (w1.rarity == Rarity.LEGENDARY) return false;

            string n1 = InventoryItemInstance.StripRarityTags(w1.weaponName);
            string n2 = InventoryItemInstance.StripRarityTags(w2.weaponName);
            return (w1.templateId == w2.templateId) || (w1.kind == w2.kind) || (n1 == n2);
        }

        public class WeaponFusionResult
        {
            public WeaponItemInstance newWeapon;
            public List<RuneItemInstance> leftoverRunes = new List<RuneItemInstance>();
        }

        public static WeaponFusionResult FuseWeapons(WeaponItemInstance w1, WeaponItemInstance w2)
        {
            if (!CanFuseWeapons(w1, w2)) return null;
            var nextRarity = GetNextRarity(w1.rarity);
            if (!nextRarity.HasValue) return null;

            string targetTemplateId = (w1.templateId == w2.templateId) ? w1.templateId : w2.templateId;
            var newW = CreateWeaponItem(targetTemplateId, nextRarity.Value);
            newW.weaponName = InventoryItemInstance.StripRarityTags(newW.weaponName);
            int capacity = GameConstants.GetMaxRuneSockets(nextRarity.Value);

            var combinedRunes = new List<RuneItemInstance>();
            if (w1.socketedRunes != null) combinedRunes.AddRange(w1.socketedRunes);
            if (w2.socketedRunes != null) combinedRunes.AddRange(w2.socketedRunes);

            var result = new WeaponFusionResult { newWeapon = newW };
            for (int i = 0; i < combinedRunes.Count; i++)
            {
                if (i < capacity)
                {
                    newW.socketedRunes.Add(combinedRunes[i].Clone());
                }
                else
                {
                    result.leftoverRunes.Add(combinedRunes[i].Clone());
                }
            }

            return result;
        }

        /// <summary>
        /// Roll weapon drop with properly tuned, reduced Legendary weight!
        /// </summary>
        public static WeaponItemInstance RollWeaponDrop(Random rng, int carriage)
        {
            float bonus = Math.Min(carriage * 0.4f, 4f);
            float wCommon = Math.Max(5f, 60f - bonus * 12f);
            float wUncommon = 25f + bonus * 4f;
            float wRare = 10f + bonus * 5f;
            float wEpic = 4f + bonus * 3f;
            // Greatly reduced Legendary drop weight:
            float wLegendary = Math.Max(0.1f, 0.4f + bonus * 0.1f);

            float total = wCommon + wUncommon + wRare + wEpic + wLegendary;
            double roll = rng.NextDouble() * total;

            Rarity rarity = Rarity.COMMON;
            if (roll < wCommon) rarity = Rarity.COMMON;
            else if (roll < wCommon + wUncommon) rarity = Rarity.UNCOMMON;
            else if (roll < wCommon + wUncommon + wRare) rarity = Rarity.RARE;
            else if (roll < wCommon + wUncommon + wRare + wEpic) rarity = Rarity.EPIC;
            else rarity = Rarity.LEGENDARY;

            var keys = Templates.Keys.ToList();
            string pickedId = keys[rng.Next(keys.Count)];
            return CreateWeaponItem(pickedId, rarity);
        }

        /// <summary>
        /// Roll vũ khí phẩm cấp COMMON (Đồ trắng yếu nhất) dành riêng cho quái thường rơi đồ.
        /// </summary>
        public static WeaponItemInstance RollCommonWeapon(Random rng)
        {
            var keys = Templates.Keys.ToList();
            string pickedId = keys[rng.Next(keys.Count)];
            return CreateWeaponItem(pickedId, Rarity.COMMON);
        }

        /// <summary>
        /// Roll vũ khí với phẩm cấp chỉ định chính xác (ví dụ LEGENDARY cho Boss).
        /// </summary>
        public static WeaponItemInstance RollWeaponOfRarity(Random rng, Rarity rarity)
        {
            var keys = Templates.Keys.ToList();
            string pickedId = keys[rng.Next(keys.Count)];
            return CreateWeaponItem(pickedId, rarity);
        }

        /// <summary>
        /// Tỷ lệ phẩm cấp vũ khí từ Rương báu: Trắng 40%, Xanh lá 30%, Xanh lam 15%, Tím 10%, Vàng 5%
        /// </summary>
        public static WeaponItemInstance RollWeaponForChest(Random rng)
        {
            Rarity r = EquipmentDatabase.RollRarityForChest(rng);
            return RollWeaponOfRarity(rng, r);
        }

        /// <summary>
        /// Tỷ lệ phẩm cấp vũ khí từ Quái thường: Trắng 60%, Xanh lá 30%, Xanh lam 20%. Tím 0%, Vàng 0%.
        /// </summary>
        public static WeaponItemInstance RollWeaponForMob(Random rng)
        {
            Rarity r = EquipmentDatabase.RollRarityForMob(rng);
            return RollWeaponOfRarity(rng, r);
        }
    }
}
