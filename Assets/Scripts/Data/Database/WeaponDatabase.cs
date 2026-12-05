using System;
using System.Collections.Generic;
using System.Linq;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;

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
                id = "iron_sword", name = "Kiếm Hiệp Sĩ Tiêu Chuẩn", kind = WeaponKind.SWORD,
                description = "Kiếm hiệp sĩ tiêu chuẩn: Tầm đánh hình quạt trung bình, tốc độ vung chuẩn xác và ổn định.",
                baseDamage = 20, cooldown = 400f, range = 75f, critChance = 0.08f, piercingCount = 1, knockback = 50f,
                activeSkill = new ActiveSkillData { id = "blade_storm", name = "Blade Storm", description = "Swings in a 360 whirlwind dealing 300% damage", cooldown = 8000f, radius = 90f },
                passiveSkill = new PassiveSkillData { id = "keen_edge", name = "Keen Edge", description = "15% chance on hit to trigger bleeding" }
            },
            ["hunters_bow"] = new WeaponTemplate
            {
                id = "hunters_bow", name = "Cung Săn Bắn Tiêu Chuẩn", kind = WeaponKind.BOW,
                description = "Cung săn tầm xa kinh điển: Tầm bắn xa vượt trội, tốc độ bắn chậm hơn kiếm.",
                baseDamage = 18, cooldown = 540f, range = 220f, critChance = 0.16f, piercingCount = 0, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "arrow_rain", name = "Arrow Rain", description = "Fires a barrage of arrows over a targeted area", cooldown = 10000f, radius = 80f },
                passiveSkill = new PassiveSkillData { id = "eagle_eye", name = "Eagle Eye", description = "Increases projectile velocity by 30%" }
            },
            ["oak_wand"] = new WeaponTemplate
            {
                id = "oak_wand", name = "Gậy Phép Sồi Cổ (Đạn Ma Pháp To, Hitbox Lớn)", kind = WeaponKind.WAND,
                description = "Gậy phép gỗ sồi: Tầm đánh và tốc đánh thấp hơn cung, hitbox cầu ma pháp cực to, sát thương cân bằng (-70%).",
                baseDamage = 8, cooldown = 620f, range = 140f, critChance = 0.08f, piercingCount = 1, knockback = 45f,
                activeSkill = new ActiveSkillData { id = "arcane_burst", name = "Arcane Burst", description = "Explodes with arcane power knocking back nearby foes", cooldown = 7500f, radius = 75f }
            },
            ["silver_dagger"] = new WeaponTemplate
            {
                id = "silver_dagger", name = "Dao Ngắn Ám Sát (Ẩn: Siêu Tốc Đánh, +20% ST Quái Bắn Xa)", kind = WeaponKind.DAGGER,
                description = "Dao găm cận chiến: Tầm đánh nhỏ hình quạt, siêu tốc độ xuất chiêu, sát thương bằng 25% kiếm.",
                baseDamage = 5, cooldown = 170f, range = 50f, critChance = 0.22f, piercingCount = 0, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "shadow_step", name = "Shadow Step", description = "Dashes behind target delivering a guaranteed critical strike", cooldown = 6000f }
            },
            ["battle_axe"] = new WeaponTemplate
            {
                id = "battle_axe", name = "Rìu Chiến Bổ Đôi (Ẩn: +25% ST Quái Tank/Hộ Vệ)", kind = WeaponKind.AXE,
                description = "Rìu chiến to bản: Tầm đánh hình quạt lớn hơn kiếm, sát thương cực lớn, tốc độ đánh chậm hơn kiếm 50%.",
                baseDamage = 38, cooldown = 600f, range = 80f, critChance = 0.06f, piercingCount = 2, knockback = 90f,
                activeSkill = new ActiveSkillData { id = "ground_cleave", name = "Ground Cleave", description = "Slams the ground sending a shockwave that stuns foes", cooldown = 9000f, radius = 85f }
            },
            ["crystal_staff"] = new WeaponTemplate
            {
                id = "crystal_staff", name = "Pháp Trượng Tinh Thể (Hitbox Siêu To, ST Cân Bằng)", kind = WeaponKind.STAFF,
                description = "Trượng pháp tinh thể: Hitbox cầu năng lượng siêu lớn, sát thương cân bằng (-70%), tốc đánh chậm hơn cung.",
                baseDamage = 9, cooldown = 640f, range = 150f, critChance = 0.14f, piercingCount = 3, knockback = 45f,
                activeSkill = new ActiveSkillData { id = "chain_lightning", name = "Chain Lightning", description = "Shoots lightning zapping up to 8 enemies", cooldown = 8500f }
            },
            ["war_spear"] = new WeaponTemplate
            {
                id = "war_spear", name = "Chiến Giáo Kỵ Sĩ (Ẩn: Cận Chiến Tầm Xa, +15% ST Quái Cận Chiến)", kind = WeaponKind.SPEAR,
                description = "Chiến giáo đâm thẳng: Tầm đánh xa cận chiến, tốc độ cao, sát thương bằng kiếm, hitbox trúng quái hẹp nhắm thẳng.",
                baseDamage = 20, cooldown = 320f, range = 110f, critChance = 0.10f, piercingCount = 2, knockback = 65f,
                activeSkill = new ActiveSkillData { id = "sonic_thrust", name = "Sonic Thrust", description = "Pierces through all enemies in a straight line", cooldown = 7000f }
            },
            ["heavy_crossbow"] = new WeaponTemplate
            {
                id = "heavy_crossbow", name = "Nỏ Sắt Công Thành (Ẩn: +25% ST Quái Tank/Hộ Vệ)", kind = WeaponKind.CROSSBOW,
                description = "Nỏ hạng nặng công thành: Bắn tên xuyên phá cực xa, sát thương mạnh mẽ.",
                baseDamage = 32, cooldown = 700f, range = 240f, critChance = 0.15f, piercingCount = 4, knockback = 80f,
                activeSkill = new ActiveSkillData { id = "piercing_ballista", name = "Ballista Shot", description = "Fires a giant bolt piercing all obstacles and enemies", cooldown = 11000f }
            },
            ["iron_mace"] = new WeaponTemplate
            {
                id = "iron_mace", name = "Chùy Sắt Gai Đập Nát (Ẩn: +25% ST Quái Tank)", kind = WeaponKind.MACE,
                description = "Vũ khí nghiền nát: Tầm đánh quạt rộng, sát thương cao, tốc độ vung chậm hơn kiếm 50%.",
                baseDamage = 36, cooldown = 600f, range = 75f, critChance = 0.08f, piercingCount = 1, knockback = 85f,
                activeSkill = new ActiveSkillData { id = "skull_bash", name = "Skull Bash", description = "Heavy overhead smash stunning enemies for 2.5s", cooldown = 8000f }
            },
            ["grim_scythe"] = new WeaponTemplate
            {
                id = "grim_scythe", name = "Lưỡi Hái Tử Thần (Ẩn: Trảm Sát Quái Yếu Máu)", kind = WeaponKind.SCYTHE,
                description = "Lưỡi hái quét rộng: Thu hoạch sinh linh, gây sát thương diện rộng hình bán nguyệt.",
                baseDamage = 30, cooldown = 550f, range = 90f, critChance = 0.16f, piercingCount = 3, knockback = 60f,
                activeSkill = new ActiveSkillData { id = "reapers_harvest", name = "Reaper's Harvest", description = "Reaps souls, instantly executing foes below 20% HP", cooldown = 12000f, radius = 95f }
            },
            ["ancient_tome"] = new WeaponTemplate
            {
                id = "ancient_tome", name = "Cổ Thư Huyền Bí (Ma Pháp Vực Thẳm)", kind = WeaponKind.TOME,
                description = "Sách thần chú cổ: Triệu hồi cầu hư không xoay quanh và đè bẹp kẻ thù.",
                baseDamage = 26, cooldown = 600f, range = 130f, critChance = 0.18f, piercingCount = 2, knockback = 35f,
                activeSkill = new ActiveSkillData { id = "forbidden_blackhole", name = "Gravity Well", description = "Creates a vortex pulling all enemies together", cooldown = 13000f, radius = 100f }
            },
            ["war_hammer"] = new WeaponTemplate
            {
                id = "war_hammer", name = "Búa Tạ Sấm Sét (Ẩn: +25% ST Quái Tank/Hộ Vệ)", kind = WeaponKind.HAMMER,
                description = "Búa tạ khổng lồ: Tầm đánh quạt cực lớn, sát thương đập đất cực mạnh, tốc độ đánh chậm hơn kiếm 50%.",
                baseDamage = 38, cooldown = 600f, range = 85f, critChance = 0.07f, piercingCount = 2, knockback = 120f,
                activeSkill = new ActiveSkillData { id = "earthquake_slam", name = "Earthquake Slam", description = "Slams the ground shaking earth and stunning nearby foes", cooldown = 10000f, radius = 90f },
                passiveSkill = new PassiveSkillData { id = "shockwave", name = "Shockwave Ring", description = "Generates a secondary kinetic pulse on hit" }
            },
            ["leather_whip"] = new WeaponTemplate
            {
                id = "leather_whip", name = "Roi Da Gai Gai Góc (Ẩn: Tốc +50%, ST 50%)", kind = WeaponKind.WHIP,
                description = "Roi da gai: Tốc độ đánh cao hơn kiếm 50%, sát thương bằng 50% kiếm, quất tầm trung linh hoạt.",
                baseDamage = 10, cooldown = 267f, range = 85f, critChance = 0.12f, piercingCount = 1, knockback = 30f,
                activeSkill = new ActiveSkillData { id = "whip_crack", name = "Lôi Tiễn Roi Da", description = "Vung roi quất mạnh làm choáng quái vật trong 1.5 giây", cooldown = 6000f, radius = 80f }
            },

            // ========================================================
            // [DEAD CELLS THEME - SÁT THƯƠNG CHÍ MẠNG & HUYẾT TỘC ĐOẠT MỆNH]
            // ========================================================
            ["blood_sword"] = new WeaponTemplate
            {
                id = "blood_sword", name = "Huyết Kiếm Đoạt Mệnh (Ẩn: +20% ST Quái Dưới 50% HP)", kind = WeaponKind.SWORD,
                description = "Thanh kiếm rỉ máu từ hầm ngục Dead Cells, chém ngọt và găm lại vết thương rỉ máu liên hồi.",
                baseDamage = 20, cooldown = 400f, range = 75f, critChance = 0.14f, piercingCount = 1, knockback = 40f,
                activeSkill = new ActiveSkillData { id = "crimson_slash", name = "Nhát Chém Đoạt Hồn", description = "Vung kiếm đoạt mạng gây 280% sát thương diện rộng và rỉ máu", cooldown = 7500f, radius = 80f },
                passiveSkill = new PassiveSkillData { id = "hemorrhage", name = "Vết Thương Tê Liệt", description = "Mỗi đòn đánh khiến mục tiêu chảy máu liên tục trong 3s" }
            },
            ["heavy_broadsword"] = new WeaponTemplate
            {
                id = "heavy_broadsword", name = "Đại Đao To Bản (Ẩn: +25% ST Quái Tank/Hộ Vệ)", kind = WeaponKind.GREATSWORD,
                description = "Cự kiếm khổng lồ nặng tựa nghìn cân, vung chém chậm nhưng quét sạch quái vật trong góc rộng.",
                baseDamage = 40, cooldown = 600f, range = 90f, critChance = 0.18f, piercingCount = 3, knockback = 110f,
                activeSkill = new ActiveSkillData { id = "cataclysm_cleave", name = "Trảm Kích Hủy Diệt", description = "Bổ nhát chém cuồng nộ gây 450% sát thương và hất văng mọi kẻ thù", cooldown = 10000f, radius = 100f },
                passiveSkill = new PassiveSkillData { id = "colossus_strike", name = "Kình Lực Bất Bại", description = "Tăng 100% lực đẩy lùi và làm choáng kẻ địch 1 giây" }
            },
            ["electric_whip"] = new WeaponTemplate
            {
                id = "electric_whip", name = "Roi Da Lôi Đình (Ẩn: Tốc +50%, ST 50%, Giật Lan)", kind = WeaponKind.WHIP,
                description = "Roi năng lượng phóng ra chuỗi tia sét ma thuật: Tốc độ đánh cao hơn kiếm 50%, sát thương bằng 50% kiếm.",
                baseDamage = 10, cooldown = 267f, range = 85f, critChance = 0.12f, piercingCount = 2, knockback = 25f,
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
                id = "soul_calibre", name = "Hồn Phách Thần Xạ (Ẩn: +25% ST Quái Tank)", kind = WeaponKind.CROSSBOW,
                description = "Vũ khí bắn tỉa huyền thoại của Soul Knight, bắn phát nào là xuyên nát linh hồn và giáp trụ kẻ thù.",
                baseDamage = 48, cooldown = 1000f, range = 280f, critChance = 0.32f, piercingCount = 6, knockback = 120f,
                activeSkill = new ActiveSkillData { id = "phantom_snipe", name = "Xạ Kích Xuyên Linh", description = "Bắn phát đạn hủy diệt xuyên thấu mọi vật cản gây 500% sát thương", cooldown = 12000f },
                passiveSkill = new PassiveSkillData { id = "soul_piercer", name = "Bách Phát Bách Trúng", description = "Bỏ qua 50% chỉ số giáp của đối thủ" }
            },
            ["magic_bow"] = new WeaponTemplate
            {
                id = "magic_bow", name = "Cung Ma Thuật Diệt Quái (Ẩn: +15% ST Phi-Pháp Sư)", kind = WeaponKind.BOW,
                description = "Cung ma đạo bắn ra chùm mũi tên ánh sáng: Thuộc tính ẩn tăng thêm 15% sát thương lên quái không phải Pháp Sư.",
                baseDamage = 18, cooldown = 540f, range = 220f, critChance = 0.20f, piercingCount = 2, knockback = 35f,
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
                description = "Quyền trượng u tối phóng ra những quả cầu hư không uốn lượn truy đuổi kẻ thù gắt gao (sát thương -70%).",
                baseDamage = 7, cooldown = 460f, range = 170f, critChance = 0.15f, piercingCount = 2, knockback = 40f,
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
                id = "dc_broadsword", name = "Đại Đao Trảm Sát Dead Cells (Ẩn: +25% ST Quái Tank)", kind = WeaponKind.GREATSWORD,
                description = "Thanh kiếm khổng lồ nặng nề, quét hình quạt cực rộng gây sát thương nghiền nát giáp trụ.",
                baseDamage = 40, cooldown = 600f, range = 95f, critChance = 0.16f, piercingCount = 4, knockback = 110f,
                activeSkill = new ActiveSkillData { id = "cleave_finisher", name = "Nhát Chém Đoạt Mạng", description = "Bổ kiếm sấm sét gây 400% sát thương diện rộng", cooldown = 9500f, radius = 100f }
            },
            ["dc_assassin_dagger"] = new WeaponTemplate
            {
                id = "dc_assassin_dagger", name = "Đoản Kiếm Sát Thủ (Ẩn: Siêu Tốc, +20% ST Quái Bắn Xa)", kind = WeaponKind.DAGGER,
                description = "Lưỡi dao găm sắc bén của sát thủ ngục tối: Tầm đánh nhỏ hình quạt, siêu tốc độ xuất chiêu.",
                baseDamage = 5, cooldown = 170f, range = 50f, critChance = 0.40f, piercingCount = 0, knockback = 15f,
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
                baseDamage = 8, cooldown = 200f, range = 55f, critChance = 0.15f, piercingCount = 1, knockback = 140f,
                activeSkill = new ActiveSkillData { id = "spartan_kick", name = "Cú Đạp Spartan", description = "Đá văng mục tiêu bay xa 10 mét, va vào tường chịu thêm 300% sát thương", cooldown = 4000f }
            },
            ["dc_hayabusa_boots"] = new WeaponTemplate
            {
                id = "dc_hayabusa_boots", name = "Chiến Hài Hayabusa (Hayabusa Boots)", kind = WeaponKind.DAGGER,
                description = "Giày võ thuật cho phép tung ra chuỗi liên hoàn cước nhanh như chớp giật.",
                baseDamage = 6, cooldown = 150f, range = 58f, critChance = 0.28f, piercingCount = 1, knockback = 35f,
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
                id = "sk_magic_bow", name = "Cung Ma Thuật Tầm Nhiệt (Ẩn: +15% ST Phi-Pháp Sư)", kind = WeaponKind.BOW,
                description = "Cung thần bắn ra mũi tên ma pháp tự động uốn lượn: Thuộc tính ẩn tăng 15% sát thương lên quái không phải Pháp Sư.",
                baseDamage = 18, cooldown = 540f, range = 240f, critChance = 0.25f, piercingCount = 2, knockback = 40f,
                activeSkill = new ActiveSkillData { id = "magic_arrow_barrage", name = "Mưa Tiễn Tầm Nhiệt", description = "Phóng 7 mũi tên ma thuật tự tìm diệt quái vật khắp màn chơi", cooldown = 8500f, radius = 150f }
            },
            ["sk_caliburn"] = new WeaponTemplate
            {
                id = "sk_caliburn", name = "Thánh Đại Kiếm Caliburn (Ẩn: +25% ST Quái Tank)", kind = WeaponKind.GREATSWORD,
                description = "Vũ khí hoàng gia tối thượng, quét quạt rộng và chém ra vệt sóng kiếm khí xanh biếc xuyên thủng mọi hàng phòng ngự.",
                baseDamage = 42, cooldown = 600f, range = 110f, critChance = 0.20f, piercingCount = 6, knockback = 90f,
                activeSkill = new ActiveSkillData { id = "holy_blade_wave", name = "Sóng Kiếm Khổng Lồ", description = "Tụ lực quét một vệt kiếm khí khổng lồ bay xuyên toàn bộ toa tàu", cooldown = 10000f, radius = 180f }
            },
            ["sk_meat"] = new WeaponTemplate
            {
                id = "sk_meat", name = "Tảng Thịt Phòng Ngự (Meat)", kind = WeaponKind.DAGGER,
                description = "Miếng thịt tươi có tốc độ vung chém nhanh nhất game, vừa tấn công vừa đập tan đạn quái vật.",
                baseDamage = 6, cooldown = 110f, range = 50f, critChance = 0.10f, piercingCount = 1, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "meat_shield", name = "Khiên Thịt Bất Hoại", description = "Xoay tít tảng thịt phản hồi toàn bộ đạn bắn của kẻ thù trong 2.5s", cooldown = 5000f, radius = 60f }
            },
            ["sk_laser_fish"] = new WeaponTemplate
            {
                id = "sk_laser_fish", name = "Cá Bắn Laser (Laser Fish)", kind = WeaponKind.WAND,
                description = "Chú cá biển ngộ nghĩnh phát ra tia laser lạnh buốt đóng băng kẻ thù liên tục.",
                baseDamage = 10, cooldown = 100f, range = 160f, critChance = 0.18f, piercingCount = 3, knockback = 10f,
                activeSkill = new ActiveSkillData { id = "arctic_freeze_beam", name = "Tia Băng Hàn Tuyệt", description = "Bắn chùm tia cực đại đóng băng toàn bộ kẻ địch trên đường thẳng", cooldown = 6500f }
            },
            ["sk_illusion"] = new WeaponTemplate
            {
                id = "sk_illusion", name = "Pháp Trượng Ảo Ảnh (Illusion)", kind = WeaponKind.STAFF,
                description = "Phóng ra chùm tia laser liên tục, duy trì bắn càng lâu sát thương tăng dần theo cấp số nhân (sát thương -70%).",
                baseDamage = 5, cooldown = 140f, range = 170f, critChance = 0.22f, piercingCount = 2, knockback = 15f,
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
                id = "sk_one_punch", name = "Găng Đấm Phát Chết Luôn (One Punch)", kind = WeaponKind.HAMMER,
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
            ["sk_soul_calibre"] = new WeaponTemplate
            {
                id = "sk_soul_calibre", name = "Súng Bắn Tỉa Hồn Phách (Soul Calibre - Ẩn: +25% ST Quái Tank)", kind = WeaponKind.CROSSBOW,
                description = "Khẩu súng ngắm huyền thoại trong Soul Knight, uy lực kinh hoàng, bắn phát nào là xuyên nát linh hồn và khiên giáp kẻ thù.",
                baseDamage = 52, cooldown = 950f, range = 280f, critChance = 0.35f, piercingCount = 6, knockback = 130f,
                activeSkill = new ActiveSkillData { id = "phantom_snipe", name = "Xạ Kích Xuyên Linh", description = "Bắn phát đạn hủy diệt xuyên thấu mọi vật cản gây 550% sát thương", cooldown = 11000f },
                passiveSkill = new PassiveSkillData { id = "soul_piercer", name = "Bách Phát Bách Trúng", description = "Đạn bắn bỏ qua giáp và tăng 50% sát thương chí mạng" }
            },
            ["sk_blood_blade"] = new WeaponTemplate
            {
                id = "sk_blood_blade", name = "Huyết Kiếm Sát Thủ (Blood Blade - Ẩn: +20% ST Quái Dưới 50% HP)", kind = WeaponKind.SWORD,
                description = "Bảo kiếm gia truyền của sát thủ Soul Knight, chém ngọt ngào và khắc sâu vết thương rỉ máu liên hồi lên kẻ địch.",
                baseDamage = 24, cooldown = 360f, range = 80f, critChance = 0.25f, piercingCount = 2, knockback = 50f,
                activeSkill = new ActiveSkillData { id = "crimson_dash_slash", name = "Bóng Ma Huyết Kiếm", description = "Lướt tới vung 3 đường kiếm đỏ rực gây 320% sát thương diện rộng và rỉ máu", cooldown = 7000f, radius = 85f },
                passiveSkill = new PassiveSkillData { id = "assassin_instinct", name = "Huyết Lệ Đoạt Mệnh", description = "Mỗi đòn đánh khiến mục tiêu chảy máu liên tục trong 3 giây" }
            },
            ["sk_broadsword"] = new WeaponTemplate
            {
                id = "sk_broadsword", name = "Đại Kiếm Hiệp Sĩ (Knight Broadsword - Ẩn: +25% ST Quái Tank)", kind = WeaponKind.GREATSWORD,
                description = "Đại kiếm to bản biểu tượng của Hiệp Sĩ trong Soul Knight, tầm chém quạt cực rộng, sát thương nghiền nát và hất tung kẻ địch.",
                baseDamage = 44, cooldown = 620f, range = 105f, critChance = 0.18f, piercingCount = 4, knockback = 120f,
                activeSkill = new ActiveSkillData { id = "cataclysm_cleave", name = "Trảm Kích Hủy Diệt", description = "Bổ nhát chém cuồng nộ gây 450% sát thương và hất văng mọi kẻ thù", cooldown = 9500f, radius = 105f },
                passiveSkill = new PassiveSkillData { id = "knight_resolve", name = "Hộ Vệ Bất Bại", description = "Đòn đánh làm choáng kẻ địch 1 giây và hất lùi cực mạnh" }
            },
            ["sk_laser_sword_green"] = new WeaponTemplate
            {
                id = "sk_laser_sword_green", name = "Kiếm Laser Lục Bảo (Green Lightsaber)", kind = WeaponKind.SWORD,
                description = "Thanh kiếm năng lượng lục bảo trứ danh trong Soul Knight, tốc độ chém bão táp, có khả năng chém đứt và phản hồi đạn quái vật.",
                baseDamage = 22, cooldown = 270f, range = 75f, critChance = 0.22f, piercingCount = 2, knockback = 45f,
                activeSkill = new ActiveSkillData { id = "green_laser_spin", name = "Lốc Xoáy Tia Xanh", description = "Xoay kiếm 360 độ tạo vách ngăn laser phản hồi toàn bộ đạn xung quanh", cooldown = 6500f, radius = 80f },
                passiveSkill = new PassiveSkillData { id = "energy_deflection", name = "Chém Đạn Năng Lượng", description = "25% tỷ lệ mỗi cú chém làm biến mất viên đạn bay đến" }
            },
            ["sk_laser_sword_yellow"] = new WeaponTemplate
            {
                id = "sk_laser_sword_yellow", name = "Kiếm Laser Hoàng Kim (Yellow Lightsaber - Ẩn: +25% ST Quái Tank)", kind = WeaponKind.GREATSWORD,
                description = "Kiếm laser hoàng kim rực sáng uy lực vô song, vung quét bán nguyệt cực lớn và thiêu rụi kẻ địch bằng nhiệt độ plasma.",
                baseDamage = 38, cooldown = 520f, range = 95f, critChance = 0.24f, piercingCount = 3, knockback = 70f,
                activeSkill = new ActiveSkillData { id = "solar_beam_slash", name = "Trảm Kích Thái Dương", description = "Chém luồng ánh sáng plasma cực đại đốt cháy toàn bộ kẻ thù phía trước", cooldown = 8000f, radius = 110f },
                passiveSkill = new PassiveSkillData { id = "radiant_burn", name = "Nhiệt Hạch Plasma", description = "Kẻ địch trúng đòn bị thiêu đốt 12 sát thương mỗi giây trong 3 giây" }
            },
            ["sk_christmas_tree"] = new WeaponTemplate
            {
                id = "sk_christmas_tree", name = "Cây Thông Ma Thuật (Agitated Trunk - Ẩn: +15% ST Quái Cận Chiến)", kind = WeaponKind.SPEAR,
                description = "Cây thông Noel hoang dã húc ủi điên cuồng về phía trước, tầm đánh dọc xa, hitbox húc đẩy lùi toàn bộ quái vật cản đường.",
                baseDamage = 28, cooldown = 260f, range = 125f, critChance = 0.18f, piercingCount = 4, knockback = 130f,
                activeSkill = new ActiveSkillData { id = "trunk_stampede", name = "Cuồng Nộ Rừng Cây", description = "Lao vút về phía trước ủi bay và làm choáng toàn bộ quái vật trên đường thẳng", cooldown = 6000f, radius = 90f },
                passiveSkill = new PassiveSkillData { id = "spiky_needles", name = "Mưa Gai Nhọn", description = "Phóng chùm gai thông sắc nhọn sang 2 bên khi húc trúng kẻ thù" }
            },
            ["sk_shield"] = new WeaponTemplate
            {
                id = "sk_shield", name = "Khiên Thánh Hiệp Sĩ (Paladin's Sacred Shield)", kind = WeaponKind.MACE,
                description = "Tấm khiên thần thánh của Paladin trong Soul Knight, đập choáng kẻ áp sát và kích hoạt vầng hào quang miễn nhiễm mọi sát thương.",
                baseDamage = 20, cooldown = 440f, range = 70f, critChance = 0.12f, piercingCount = 2, knockback = 95f,
                activeSkill = new ActiveSkillData { id = "divine_barrier", name = "Hào Quang Thánh Khiên", description = "Tạo lá chắn năng lượng bao bọc bản thân, triệt tiêu mọi sát thương trong 3.5 giây", cooldown = 11000f, radius = 70f },
                passiveSkill = new PassiveSkillData { id = "sacred_retaliation", name = "Thánh Quang Phản Hồi", description = "Mỗi cú đập có 25% cơ hội hồi 5 HP cho bản thân" }
            },
            ["sk_shark_gun"] = new WeaponTemplate
            {
                id = "sk_shark_gun", name = "Đại Bác Cá Mập (Shark Cannon - Ẩn: +25% ST Quái Tank)", kind = WeaponKind.CROSSBOW,
                description = "Khẩu pháo cơ khí hình cá mập hung tợn trong Soul Knight, bắn ra ngư lôi cá mập bơi nhanh và phát nổ khi va chạm.",
                baseDamage = 44, cooldown = 820f, range = 240f, critChance = 0.22f, piercingCount = 3, knockback = 110f,
                activeSkill = new ActiveSkillData { id = "shark_torpedo_cluster", name = "Ngư Lôi Cá Mập", description = "Bắn phát đại ngư lôi phát nổ tạo sóng xung kích cực lớn cắn xé quái vật", cooldown = 9500f },
                passiveSkill = new PassiveSkillData { id = "predator_bite", name = "Cắn Xé Chảy Máu", description = "Vụ nổ gây hiệu ứng chảy máu và làm chậm 30% tốc chạy của kẻ địch" }
            },
            ["sk_rapier"] = new WeaponTemplate
            {
                id = "sk_rapier", name = "Kiếm Liễu Quý Tộc (Rapier - Ẩn: +15% ST Quái Cận Chiến)", kind = WeaponKind.SPEAR,
                description = "Kiếm liễu quý tộc thanh mảnh trong Soul Knight, tầm đâm xa, xuất kiếm cực nhanh với hitbox thẳng chuẩn xác, xuyên thủng mọi sơ hở của đối phương.",
                baseDamage = 22, cooldown = 220f, range = 130f, critChance = 0.32f, piercingCount = 2, knockback = 35f,
                activeSkill = new ActiveSkillData { id = "rapier_frenzy_thrust", name = "Liên Hoàn Đâm Xuyên", description = "Tung chuỗi 6 nhát đâm chớp nhoáng với 100% tỷ lệ bạo kích", cooldown = 5500f },
                passiveSkill = new PassiveSkillData { id = "duelist_precision", name = "Kỹ Nghệ Đấu Sĩ", description = "Đòn đánh trực diện xuyên thủng hàng phòng thủ gây thêm 40% sát thương chí mạng" }
            },
            ["sk_morning_star"] = new WeaponTemplate
            {
                id = "sk_morning_star", name = "Chùy Gai Hắc Tinh (Morning Star - Ẩn: +25% ST Quái Tank)", kind = WeaponKind.HAMMER,
                description = "Khối chùy sắt gai đen khổng lồ nặng tựa thiên thạch, mỗi cú đập nghiền nát giáp trụ và làm nứt toác mặt đất.",
                baseDamage = 40, cooldown = 650f, range = 88f, critChance = 0.16f, piercingCount = 3, knockback = 140f,
                activeSkill = new ActiveSkillData { id = "wrecking_smash", name = "Địa Chấn Vỡ Vụn", description = "Nện mạnh chùy gai xuống sàn tạo sóng chấn động làm choáng mọi kẻ thù trong 2s", cooldown = 9000f, radius = 95f },
                passiveSkill = new PassiveSkillData { id = "crushing_weight", name = "Trọng Lực Đè Nén", description = "Làm giảm 50% tốc độ di chuyển của mọi quái vật trúng đòn" }
            },
            ["sk_death_scythe"] = new WeaponTemplate
            {
                id = "sk_death_scythe", name = "Lưỡi Hái Tử Thần (Death Scythe)", kind = WeaponKind.SCYTHE,
                description = "Lưỡi hái đen tuyền của Tử Thần trong Soul Knight, quét bán nguyệt cực rộng, lập tức trảm sát kẻ thù sắp chết.",
                baseDamage = 36, cooldown = 600f, range = 120f, critChance = 0.20f, piercingCount = 3, knockback = 105f,
                activeSkill = new ActiveSkillData { id = "soul_harvest_vortex", name = "Vũ Điệu Đoạt Mạng", description = "Lập tức xử tử mọi quái vật thường có máu dưới 30% trong tầm vung", cooldown = 10000f, radius = 95f },
                passiveSkill = new PassiveSkillData { id = "reaper_momentum", name = "Khát Máu Tử Thần", description = "Mỗi khi trảm sát quái vật, tăng 30% tốc độ đánh trong 3 giây" }
            },
            ["sk_butterfly_staff"] = new WeaponTemplate
            {
                id = "sk_butterfly_staff", name = "Pháp Trượng Cánh Bướm (Butterfly Staff)", kind = WeaponKind.STAFF,
                description = "Quyền trượng thần tiên phóng ra đàn bướm ảo ảnh rực rỡ lượn lờ săn tìm và tiêu diệt quái vật khắp toa tàu (sát thương -70%).",
                baseDamage = 8, cooldown = 480f, range = 180f, critChance = 0.22f, piercingCount = 2, knockback = 30f,
                activeSkill = new ActiveSkillData { id = "butterfly_swarm", name = "Vũ Điệu Đàn Bướm", description = "Triệu hồi 6 cánh bướm ma pháp xoay tròn quanh người rồi lao vào kẻ thù", cooldown = 8000f, radius = 90f },
                passiveSkill = new PassiveSkillData { id = "flutter_strike", name = "Huyễn Ảnh Phân Tách", description = "Đạn bắn có 30% cơ hội nhân đôi thành 2 luồng bướm nhỏ" }
            },
            ["sk_scissors"] = new WeaponTemplate
            {
                id = "sk_scissors", name = "Song Kéo Băng Tinh (Crystal Scissors - Ẩn: +20% ST Quái Bắn Xa)", kind = WeaponKind.DAGGER,
                description = "Cặp kéo pha lê sắc ngọt trong Soul Knight, xuất chiêu siêu tốc hình quạt nhỏ, cắt nát giáp trụ và làm đông cứng vết thương.",
                baseDamage = 6, cooldown = 125f, range = 52f, critChance = 0.35f, piercingCount = 1, knockback = 20f,
                activeSkill = new ActiveSkillData { id = "scissor_guillotine", name = "Kéo Cắt Đoạt Mạng", description = "Kẹp chặt mục tiêu gây 380% sát thương bạo kích và làm tê liệt 1.5s", cooldown = 5000f },
                passiveSkill = new PassiveSkillData { id = "frost_shears", name = "Băng Tinh Hàn Khí", description = "Mỗi nhát cắt làm chậm 40% tốc đánh và tốc chạy của địch trong 3s" }
            },
            ["sk_spellbook"] = new WeaponTemplate
            {
                id = "sk_spellbook", name = "Cổ Thư Ma Pháp (Grimoire of the Abyss)", kind = WeaponKind.TOME,
                description = "Cuốn ma pháp thư cổ đại triệu hồi các quả cầu vực thẳm và vòng xoáy ma thuật đè bẹp kẻ thù.",
                baseDamage = 27, cooldown = 580f, range = 140f, critChance = 0.20f, piercingCount = 3, knockback = 40f,
                activeSkill = new ActiveSkillData { id = "abyssal_vortex", name = "Xoáy Nước Vực Thẳm", description = "Tạo hố đen ma thuật hút toàn bộ quái vật vào tâm điểm và bóp nghẹt chúng", cooldown = 11000f, radius = 100f },
                passiveSkill = new PassiveSkillData { id = "arcane_amplification", name = "Bí Thuật Cộng Hưởng", description = "Mỗi 3 đòn đánh kích hoạt sóng năng lượng ma pháp gây sát thương lan" }
            },

            // ==========================================
            // [ARCHERO THEME WEAPONS]
            // ==========================================
            ["arch_brave_bow"] = new WeaponTemplate
            {
                id = "arch_brave_bow", name = "Dũng Giả Chi Cung (Cung Chuẩn Archero)", kind = WeaponKind.BOW,
                description = "Cung tên kinh điển của Archero, tầm xa vượt bậc, tốc độ bắn cân bằng và tăng vọt sát thương chí mạng.",
                baseDamage = 18, cooldown = 540f, range = 220f, critChance = 0.25f, piercingCount = 0, knockback = 25f,
                activeSkill = new ActiveSkillData { id = "piercing_shot", name = "Mũi Tên Xuyên Phá", description = "Bắn mũi tên cực đại xuyên qua toàn bộ kẻ thù trên đường thẳng", cooldown = 6000f },
                passiveSkill = new PassiveSkillData { id = "crit_boost", name = "Tập Trung Bạo Kích", description = "Tăng thêm +50% sát thương khi đòn đánh nổ chí mạng" }
            },
            ["arch_saw_blade"] = new WeaponTemplate
            {
                id = "arch_saw_blade", name = "Phi Đao Lưỡi Cưa (Ẩn: Siêu Tốc, ST 25% Kiếm)", kind = WeaponKind.DAGGER,
                description = "Phi đao có tốc độ xuất chiêu siêu nhanh, sát thương bằng 25% kiếm.",
                baseDamage = 5, cooldown = 150f, range = 60f, critChance = 0.18f, piercingCount = 0, knockback = 12f,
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
                id = "arch_brightspear", name = "Quang Minh Thần Thương (Ẩn: +15% ST Quái Cận Chiến)", kind = WeaponKind.SPEAR,
                description = "Phóng ra tia thương ánh sáng cự ly xa, tốc độ cao, sát thương bằng kiếm, hitbox thẳng hẹp.",
                baseDamage = 20, cooldown = 320f, range = 230f, critChance = 0.20f, piercingCount = 1, knockback = 30f,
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
                id = "arch_stalker_staff", name = "Pháp Trượng Tầm Nhiệt (Hitbox Siêu To, ST Cân Bằng)", kind = WeaponKind.STAFF,
                description = "Phóng ra các quả cầu năng lượng khổng lồ tự động bẻ cong quỹ đạo lao vào mục tiêu gần nhất (sát thương -70%).",
                baseDamage = 9, cooldown = 620f, range = 180f, critChance = 0.24f, piercingCount = 1, knockback = 25f,
                activeSkill = new ActiveSkillData { id = "orbital_orbs", name = "Cầu Năng Lượng Quanh Thân", description = "Tạo 4 quả cầu bay vòng quanh bảo vệ và tấn công kẻ áp sát", cooldown = 7500f, radius = 70f }
            },
            ["arch_demon_blade"] = new WeaponTemplate
            {
                id = "arch_demon_blade", name = "Ma Nhận Thần Vũ (Demon Blade Rain)", kind = WeaponKind.SWORD,
                description = "Bảo kiếm đa năng: Phóng kiếm khí khi ở tầm xa và tự chuyển sang chém cận chiến uy lực khi áp sát.",
                baseDamage = 30, cooldown = 380f, range = 130f, critChance = 0.32f, piercingCount = 2, knockback = 60f,
                activeSkill = new ActiveSkillData { id = "demon_slash_storm", name = "Ma Nhận Bão Táp", description = "Lướt tới chém liên hoàn 5 nhát cực mạnh xung quanh", cooldown = 6500f, radius = 95f },
                passiveSkill = new PassiveSkillData { id = "melee_range_adapt", name = "Thích Ứng Cận Tầm", description = "Chém cận chiến dưới 1.5m được tăng thêm 50% sát thương" }
            }
        };

        public static float GetWeaponTraitDamageMultiplier(WeaponItemInstance weapon, EnemyController2D enemy, out string traitPopup)
        {
            traitPopup = null;
            if (weapon == null || enemy == null) return 1.0f;

            string id = weapon.templateId ?? "";
            string name = weapon.weaponName ?? "";

            // 1. Cung Ma Thuật / Magic Bow: +15% ST lên quái không phải Pháp Sư (CASTER_AOE)
            if (id.Contains("magic_bow") || name.Contains("Cung Ma Thuật"))
            {
                if (enemy.enemyRole != EnemyRole.CASTER_AOE)
                {
                    traitPopup = "DIỆT QUÁI (+15%)!";
                    return 1.15f;
                }
            }
            // 2. Búa Tạ / Đại Đao / Rìu / Chùy / Nỏ Công Thành / Soul Calibre / Cá Mập: +25% ST lên quái Tank / Hộ Vệ (TANK_SHIELD)
            else if (weapon.kind == WeaponKind.HAMMER || weapon.kind == WeaponKind.GREATSWORD || weapon.kind == WeaponKind.AXE ||
                     id.Contains("hammer") || id.Contains("broadsword") || id.Contains("axe") || id.Contains("crossbow") ||
                     id.Contains("caliburn") || id.Contains("soul_calibre") || id.Contains("shark_gun") || id.Contains("morning_star") || id.Contains("laser_sword_yellow"))
            {
                if (enemy.enemyRole == EnemyRole.TANK_SHIELD)
                {
                    traitPopup = "PHÁ GIÁP (+25%)!";
                    return 1.25f;
                }
            }
            // 3. Chiến Giáo / Kiếm Liễu / Cây Thông / Spear: +15% ST lên quái Cận Chiến (MELEE_DPS)
            else if (weapon.kind == WeaponKind.SPEAR || id.Contains("spear") || id.Contains("rapier") || id.Contains("christmas_tree"))
            {
                if (enemy.enemyRole == EnemyRole.MELEE_DPS)
                {
                    traitPopup = "CẢN BƯỚC (+15%)!";
                    return 1.15f;
                }
            }
            // 4. Dao Ngắn / Đoản Đao / Tảng Thịt / Song Kéo / Dagger: +20% ST lên quái Đánh Xa / Xạ Thủ / Pháp Sư (RANGED_SNIPER / CASTER_AOE)
            else if (weapon.kind == WeaponKind.DAGGER || id.Contains("dagger") || id.Contains("saw_blade") || id.Contains("meat") || id.Contains("scissors"))
            {
                if (enemy.enemyRole == EnemyRole.RANGED_SNIPER || enemy.enemyRole == EnemyRole.CASTER_AOE)
                {
                    traitPopup = "ÁM SÁT (+20%)!";
                    return 1.20f;
                }
            }
            // 5. Huyết Kiếm / Blood Sword / Blood Blade: +20% ST khi quái dưới 50% HP
            else if (id.Contains("blood_sword") || id.Contains("blood_blade") || id.Contains("demon_blood"))
            {
                if (enemy.currentHp < enemy.maxHp * 0.5f)
                {
                    traitPopup = "ĐOẠT MỆNH (+20%)!";
                    return 1.20f;
                }
            }

            return 1.0f;
        }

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

        /// <summary>
        /// Đồng bộ sprite vũ khí chính xác 1:1 giữa Túi đồ (Inventory) và Chiến đấu ngoài bản đồ (Combat).
        /// </summary>
        public static UnityEngine.Sprite GetWeaponSprite(string templateId, WeaponKind kind)
        {
            return PixelArtIconRegistry.GetWeaponSprite(templateId, kind);
        }

        private static UnityEngine.Sprite GetWeaponSpriteLegacy(string templateId, WeaponKind kind)
        {
            if (!string.IsNullOrEmpty(templateId))
            {
                var s = UnityEngine.Resources.Load<UnityEngine.Sprite>($"Sprites/{templateId}");
                if (s != null) return s;

                s = UnityEngine.Resources.Load<UnityEngine.Sprite>($"Sprites/sk_{templateId}");
                if (s != null) return s;

                // Alias mapping cho các vũ khí tương đồng với 20 model Soul Knight pixel-art
                switch (templateId)
                {
                    case "hunters_bow":
                    case "hunter_bow":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_magic_bow") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/weapon_bow");
                    case "oak_wand":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_butterfly_staff") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/weapon_wand");
                    case "silver_dagger":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_rapier") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/weapon_sword");
                    case "battle_axe":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/cursed_axe") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_broadsword");
                    case "crystal_staff":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_butterfly_staff") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/weapon_wand");
                    case "war_spear":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_morning_star") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/weapon_sword");
                    case "heavy_crossbow":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_magic_bow") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/weapon_bow");
                    case "iron_mace":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_morning_star");
                    case "grim_scythe":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_death_scythe");
                    case "ancient_tome":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_spellbook");
                    case "war_hammer":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_broadsword");
                    case "leather_whip":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/electric_whip");
                    case "dc_broadsword":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_broadsword");
                    case "dc_assassin_dagger":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_rapier");
                    case "dc_cursed_sword":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_laser_sword_green");
                    case "arch_brave_bow":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_magic_bow");
                    case "arch_stalker_staff":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/stalker_staff");
                    case "arch_demon_blade":
                        return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_blood_blade");
                }
            }

            // Fallback theo chủng loại (WeaponKind)
            switch (kind)
            {
                case WeaponKind.BOW:
                case WeaponKind.CROSSBOW:
                    return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_magic_bow") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/weapon_bow");
                case WeaponKind.WAND:
                case WeaponKind.STAFF:
                    return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_butterfly_staff") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/weapon_wand");
                default:
                    return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/sk_iron_sword") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/weapon_sword");
            }
        }
    }
}
