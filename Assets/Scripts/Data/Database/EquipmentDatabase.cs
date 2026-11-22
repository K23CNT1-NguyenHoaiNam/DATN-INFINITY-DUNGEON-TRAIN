using System;
using System.Collections.Generic;
using System.Linq;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.Data.Database
{
    public static class EquipmentDatabase
    {
        public struct EquipmentTemplate
        {
            public string id;
            public string name;
            public EquipmentSlot slot;
            public Rarity rarity;
            public string description;
            public EquipmentModifier modifiers;
            public ActiveSkillData activeSkill;
            public PassiveSkillData passiveSkill;
        }

        public static readonly Dictionary<string, EquipmentTemplate> Templates = new Dictionary<string, EquipmentTemplate>
        {
            // === HEAD ===
            ["cloth_hood"] = new EquipmentTemplate
            {
                id = "cloth_hood", name = "Cloth Hood", slot = EquipmentSlot.HEAD, rarity = Rarity.COMMON,
                description = "+15 Max HP", modifiers = new EquipmentModifier { modMaxHp = 15 }
            },
            ["iron_helm"] = new EquipmentTemplate
            {
                id = "iron_helm", name = "Iron Helmet", slot = EquipmentSlot.HEAD, rarity = Rarity.UNCOMMON,
                description = "+30 Max HP", modifiers = new EquipmentModifier { modMaxHp = 30 }
            },
            ["future_glasses"] = new EquipmentTemplate
            {
                id = "future_glasses", name = "Future Glasses", slot = EquipmentSlot.HEAD, rarity = Rarity.RARE,
                description = "+18% Crit Chance", modifiers = new EquipmentModifier { modCritChance = 0.18f }
            },
            ["crystal_crown"] = new EquipmentTemplate
            {
                id = "crystal_crown", name = "Crystal Crown", slot = EquipmentSlot.HEAD, rarity = Rarity.EPIC,
                description = "+50 Max HP, +10% Crit Chance", modifiers = new EquipmentModifier { modMaxHp = 50, modCritChance = 0.10f }
            },
            ["demon_crown"] = new EquipmentTemplate
            {
                id = "demon_crown", name = "Demon Crown", slot = EquipmentSlot.HEAD, rarity = Rarity.LEGENDARY,
                description = "+50% Damage, -20 Max HP. [BỊ ĐỘNG]: Ma Khí Cuồng Nộ. [ACTIVE 1]: Demonic Frenzy",
                modifiers = new EquipmentModifier { modDamage = 0.50f, modMaxHp = -20 },
                activeSkill = new ActiveSkillData { id = "demon_frenzy", name = "Demonic Frenzy", description = "+80% Damage & +40 Speed for 6s", cooldown = 20000f, duration = 6000f },
                passiveSkill = new PassiveSkillData { id = "demonic_fury", name = "Ma Khí Cuồng Nộ", description = "Khi nhận sát thương, bộc phát ma khí tăng 35% tốc độ tấn công trong 3s" }
            },
            // [Dead Cells Theme]
            ["assassins_cowl"] = new EquipmentTemplate
            {
                id = "assassins_cowl", name = "Mũ Trùm Sát Thủ Cấm Vực", slot = EquipmentSlot.HEAD, rarity = Rarity.RARE,
                description = "+25 Max HP, +15% Tỷ lệ bạo kích, +10% Sát thương",
                modifiers = new EquipmentModifier { modMaxHp = 25, modCritChance = 0.15f, modDamage = 0.10f }
            },
            // [Soul Knight Theme]
            ["knight_visage"] = new EquipmentTemplate
            {
                id = "knight_visage", name = "Mặt Nạ Hiệp Sĩ Cổ Ngữ", slot = EquipmentSlot.HEAD, rarity = Rarity.UNCOMMON,
                description = "+35 Max HP, +1 Giáp bảo hộ",
                modifiers = new EquipmentModifier { modMaxHp = 35, modArmor = 1 }
            },
            // [Archero Theme]
            ["shadow_hood"] = new EquipmentTemplate
            {
                id = "shadow_hood", name = "Mũ Ảo Ảnh Bóng Ma", slot = EquipmentSlot.HEAD, rarity = Rarity.EPIC,
                description = "+60 Max HP, +12% Tỷ lệ bạo kích, +8% Sát thương",
                modifiers = new EquipmentModifier { modMaxHp = 60, modCritChance = 0.12f, modDamage = 0.08f }
            },
            // [Minecraft Dungeons Theme]
            ["highland_helm"] = new EquipmentTemplate
            {
                id = "highland_helm", name = "Mũ Chiến Binh Cao Nguyên", slot = EquipmentSlot.HEAD, rarity = Rarity.RARE,
                description = "+45 Max HP, +8% Sát thương, +1 Giáp",
                modifiers = new EquipmentModifier { modMaxHp = 45, modDamage = 0.08f, modArmor = 1 }
            },

            // === CHEST ===
            ["leather_vest"] = new EquipmentTemplate
            {
                id = "leather_vest", name = "Leather Vest", slot = EquipmentSlot.CHEST, rarity = Rarity.COMMON,
                description = "+15 Max HP, +5 Speed", modifiers = new EquipmentModifier { modMaxHp = 15, modSpeed = 5f }
            },
            ["scarab_shell"] = new EquipmentTemplate
            {
                id = "scarab_shell", name = "Scarab Shell", slot = EquipmentSlot.CHEST, rarity = Rarity.UNCOMMON,
                description = "+30 Max HP, -8 Speed", modifiers = new EquipmentModifier { modMaxHp = 30, modSpeed = -8f }
            },
            ["chainmail"] = new EquipmentTemplate
            {
                id = "chainmail", name = "Chainmail Armor", slot = EquipmentSlot.CHEST, rarity = Rarity.RARE,
                description = "+45 Max HP, +1 Armor", modifiers = new EquipmentModifier { modMaxHp = 45, modArmor = 1 }
            },
            ["dragon_scale_armor"] = new EquipmentTemplate
            {
                id = "dragon_scale_armor", name = "Dragon Scale Armor", slot = EquipmentSlot.CHEST, rarity = Rarity.EPIC,
                description = "+70 Max HP, +15% Damage", modifiers = new EquipmentModifier { modMaxHp = 70, modDamage = 0.15f }
            },
            ["aegis_chestplate"] = new EquipmentTemplate
            {
                id = "aegis_chestplate", name = "Aegis Chestplate", slot = EquipmentSlot.CHEST, rarity = Rarity.LEGENDARY,
                description = "+100 Max HP. [BỊ ĐỘNG]: Hộ Mệnh Thánh Khiên. [ACTIVE 2]: Aegis Shield (Bất tử 3.5s)",
                modifiers = new EquipmentModifier { modMaxHp = 100 },
                activeSkill = new ActiveSkillData { id = "aegis_shield", name = "Aegis Shield", description = "Immunity to all damage for 3.5 seconds", cooldown = 22000f, duration = 3500f },
                passiveSkill = new PassiveSkillData { id = "aegis_bastion", name = "Hộ Mệnh Thánh Khiên", description = "Giảm trực tiếp 3 sát thương nhận vào từ mọi nguồn và miễn nhiễm đẩy lùi" }
            },
            // [Dead Cells Theme]
            ["mutated_carapace"] = new EquipmentTemplate
            {
                id = "mutated_carapace", name = "Giáp Gai Quái Dị Vực Sâu", slot = EquipmentSlot.CHEST, rarity = Rarity.EPIC,
                description = "+80 Max HP, +2 Giáp, +10% Hút máu",
                modifiers = new EquipmentModifier { modMaxHp = 80, modArmor = 2, modLifeSteal = 0.10f }
            },
            // [Soul Knight Theme]
            ["paladin_mantle"] = new EquipmentTemplate
            {
                id = "paladin_mantle", name = "Áo Choàng Thánh Hiệp Sĩ", slot = EquipmentSlot.CHEST, rarity = Rarity.LEGENDARY,
                description = "+120 Max HP, +40 Giáp, -1.0s Thời gian hồi giáp. [BỊ ĐỘNG]: Hào Quang Thánh Giáp. [ACTIVE 2]: Khiên Thánh Vực Thẳm",
                modifiers = new EquipmentModifier { modMaxHp = 120, modArmor = 40, modArmorRegenReduction = 1.0f, modArmorRegenAmount = 1 },
                activeSkill = new ActiveSkillData { id = "sacred_barrier", name = "Khiên Thánh Vực Thẳm", description = "Tạo kết giới hấp thụ 200 sát thương trong 5s", cooldown = 20000f, duration = 5000f },
                passiveSkill = new PassiveSkillData { id = "holy_aura", name = "Hào Quang Thánh Giáp", description = "Mỗi 4 giây tự động hồi phục 4 HP và giảm 25% sát thương hiệu ứng xấu" }
            },
            // [Archero Theme]
            ["phantom_cloak"] = new EquipmentTemplate
            {
                id = "phantom_cloak", name = "Áo Choàng U Hồn", slot = EquipmentSlot.CHEST, rarity = Rarity.RARE,
                description = "+50 Max HP, +15 Tốc độ, +1 Giáp",
                modifiers = new EquipmentModifier { modMaxHp = 50, modSpeed = 15f, modArmor = 1 }
            },
            // [Minecraft Dungeons Theme]
            ["titan_shroud"] = new EquipmentTemplate
            {
                id = "titan_shroud", name = "Giáp Hộ Mệnh Khổng Lồ", slot = EquipmentSlot.CHEST, rarity = Rarity.EPIC,
                description = "+95 Max HP, +2 Giáp, +5% Sát thương",
                modifiers = new EquipmentModifier { modMaxHp = 95, modArmor = 2, modDamage = 0.05f }
            },

            // === BOOTS ===
            ["sandals"] = new EquipmentTemplate
            {
                id = "sandals", name = "Straw Sandals", slot = EquipmentSlot.BOOTS, rarity = Rarity.COMMON,
                description = "+10 Speed", modifiers = new EquipmentModifier { modSpeed = 10f }
            },
            ["leather_boots"] = new EquipmentTemplate
            {
                id = "leather_boots", name = "Leather Boots", slot = EquipmentSlot.BOOTS, rarity = Rarity.UNCOMMON,
                description = "+20 Speed", modifiers = new EquipmentModifier { modSpeed = 20f }
            },
            ["winged_boots"] = new EquipmentTemplate
            {
                id = "winged_boots", name = "Winged Boots", slot = EquipmentSlot.BOOTS, rarity = Rarity.RARE,
                description = "+35 Speed, +5% Crit Chance", modifiers = new EquipmentModifier { modSpeed = 35f, modCritChance = 0.05f }
            },
            ["mercury_greaves"] = new EquipmentTemplate
            {
                id = "mercury_greaves", name = "Mercury Greaves", slot = EquipmentSlot.BOOTS, rarity = Rarity.EPIC,
                description = "+50 Speed, +15% Attack Speed", modifiers = new EquipmentModifier { modSpeed = 50f, modAttackSpeed = 0.15f }
            },
            ["volcanic_treads"] = new EquipmentTemplate
            {
                id = "volcanic_treads", name = "Volcanic Treads", slot = EquipmentSlot.BOOTS, rarity = Rarity.LEGENDARY,
                description = "+40 Speed. [BỊ ĐỘNG]: Dấu Chân Tro Tàn. [ACTIVE 3]: Volcanic Dash (Lướt lửa thiêu đốt)",
                modifiers = new EquipmentModifier { modSpeed = 40f },
                activeSkill = new ActiveSkillData { id = "volcanic_dash", name = "Volcanic Dash", description = "Dashes forward erupting fiery blast burning foes", cooldown = 12000f },
                passiveSkill = new PassiveSkillData { id = "ash_trail", name = "Dấu Chân Tro Tàn", description = "Để lại vệt tàn lửa hỏa ngục thiêu đốt quái vật dẫm phải gây sát thương liên tục" }
            },
            // [Dead Cells Theme]
            ["hayabusa_boots"] = new EquipmentTemplate
            {
                id = "hayabusa_boots", name = "Chiến Ủng Tật Phong Hayabusa", slot = EquipmentSlot.BOOTS, rarity = Rarity.EPIC,
                description = "+55 Tốc độ, +12% Tốc độ đánh, +8% Tỷ lệ bạo kích",
                modifiers = new EquipmentModifier { modSpeed = 55f, modAttackSpeed = 0.12f, modCritChance = 0.08f }
            },
            // [Soul Knight Theme]
            ["alchemist_boots"] = new EquipmentTemplate
            {
                id = "alchemist_boots", name = "Ủng Dược Sĩ Độc Linh", slot = EquipmentSlot.BOOTS, rarity = Rarity.RARE,
                description = "+30 Tốc độ, +20 Max HP, +5% Hút máu",
                modifiers = new EquipmentModifier { modSpeed = 30f, modMaxHp = 20, modLifeSteal = 0.05f }
            },
            // [Archero Theme]
            ["void_stride"] = new EquipmentTemplate
            {
                id = "void_stride", name = "Hư Không Du Hành Giày", slot = EquipmentSlot.BOOTS, rarity = Rarity.COMMON,
                description = "+15 Tốc độ, +10 Max HP",
                modifiers = new EquipmentModifier { modSpeed = 15f, modMaxHp = 10 }
            },
            // [Minecraft Dungeons Theme]
            ["ember_greaves"] = new EquipmentTemplate
            {
                id = "ember_greaves", name = "Ủng Lửa Hỏa Ngục", slot = EquipmentSlot.BOOTS, rarity = Rarity.UNCOMMON,
                description = "+25 Tốc độ, +15 Max HP, +5% Sát thương",
                modifiers = new EquipmentModifier { modSpeed = 25f, modMaxHp = 15, modDamage = 0.05f }
            },

            // === ACCESSORY ===
            ["copper_ring"] = new EquipmentTemplate
            {
                id = "copper_ring", name = "Copper Ring", slot = EquipmentSlot.ACCESSORY, rarity = Rarity.COMMON,
                description = "+8% Damage", modifiers = new EquipmentModifier { modDamage = 0.08f }
            },
            ["silver_amulet"] = new EquipmentTemplate
            {
                id = "silver_amulet", name = "Silver Amulet", slot = EquipmentSlot.ACCESSORY, rarity = Rarity.UNCOMMON,
                description = "+15% Damage, +5% Crit", modifiers = new EquipmentModifier { modDamage = 0.15f, modCritChance = 0.05f }
            },
            ["vampire_fang"] = new EquipmentTemplate
            {
                id = "vampire_fang", name = "Vampire Fang", slot = EquipmentSlot.ACCESSORY, rarity = Rarity.RARE,
                description = "+12% Life Steal", modifiers = new EquipmentModifier { modLifeSteal = 0.12f }
            },
            ["soul_pendant"] = new EquipmentTemplate
            {
                id = "soul_pendant", name = "Soul Pendant", slot = EquipmentSlot.ACCESSORY, rarity = Rarity.EPIC,
                description = "+25% Damage, +10% Life Steal", modifiers = new EquipmentModifier { modDamage = 0.25f, modLifeSteal = 0.10f }
            },
            ["blood_rush_talisman"] = new EquipmentTemplate
            {
                id = "blood_rush_talisman", name = "Blood Rush Talisman", slot = EquipmentSlot.ACCESSORY, rarity = Rarity.LEGENDARY,
                description = "+20% Damage. [BỊ ĐỘNG]: Khát Máu Vô Tận. [ACTIVE 4]: Blood Rush (+50% Atk Spd, +25% Lifesteal)",
                modifiers = new EquipmentModifier { modDamage = 0.20f },
                activeSkill = new ActiveSkillData { id = "blood_rush", name = "Blood Rush", description = "+50% Attack Speed & +25% Lifesteal for 5s", cooldown = 18000f, duration = 5000f },
                passiveSkill = new PassiveSkillData { id = "endless_thirst", name = "Khát Máu Vô Tận", description = "Mỗi đòn đánh bạo kích hồi 5 HP và tăng 10% tốc độ chạy trong 2s" }
            },
            // [Dead Cells Theme]
            ["corrupted_heart"] = new EquipmentTemplate
            {
                id = "corrupted_heart", name = "Trái Tim Sa Đọa Ma Tộc", slot = EquipmentSlot.ACCESSORY, rarity = Rarity.LEGENDARY,
                description = "+40% Sát thương, +15% Hút máu, -15 HP. [BỊ ĐỘNG]: Tế Bào Sa Đọa. [ACTIVE 4]: Cuồng Bạo Sa Đọa",
                modifiers = new EquipmentModifier { modDamage = 0.40f, modLifeSteal = 0.15f, modMaxHp = -15 },
                activeSkill = new ActiveSkillData { id = "corrupted_surge", name = "Cuồng Bạo Sa Đọa", description = "+60% Sát thương & +20% Hút máu trong 6s", cooldown = 24000f, duration = 6000f },
                passiveSkill = new PassiveSkillData { id = "corrupted_cell", name = "Tế Bào Sa Đọa", description = "Máu người chơi càng thấp sát thương càng cao, tối đa tăng thêm 60% sát thương" }
            },
            // [Soul Knight Theme]
            ["one_punch_glove"] = new EquipmentTemplate
            {
                id = "one_punch_glove", name = "Găng Tay Hủy Diệt Nhất Kích", slot = EquipmentSlot.ACCESSORY, rarity = Rarity.LEGENDARY,
                description = "+35% Sát thương, +10% Bạo kích. [BỊ ĐỘNG]: Kình Lực Nhất Kích. [ACTIVE 4]: Nhất Kích Tất Sát",
                modifiers = new EquipmentModifier { modDamage = 0.35f, modCritChance = 0.10f },
                activeSkill = new ActiveSkillData { id = "one_punch_slam", name = "Nhất Kích Tất Sát", description = "Tung cú đấm ngàn cân hủy diệt mọi quái vật xung quanh", cooldown = 30000f, radius = 90f, damageMultiplier = 5.0f },
                passiveSkill = new PassiveSkillData { id = "one_hit_wonder", name = "Kình Lực Nhất Kích", description = "Đòn đánh đầu tiên trúng mỗi mục tiêu luôn bạo kích và gây thêm 150% sát thương" }
            },
            // [Archero Theme]
            ["serpent_ring"] = new EquipmentTemplate
            {
                id = "serpent_ring", name = "Nhẫn Mãng Xà Độc Linh", slot = EquipmentSlot.ACCESSORY, rarity = Rarity.UNCOMMON,
                description = "+12% Sát thương, +8% Tỷ lệ bạo kích",
                modifiers = new EquipmentModifier { modDamage = 0.12f, modCritChance = 0.08f }
            },
            // [Minecraft Dungeons Theme]
            ["totem_of_regeneration"] = new EquipmentTemplate
            {
                id = "totem_of_regeneration", name = "Vật Tổ Tái Sinh Cổ Ngữ", slot = EquipmentSlot.ACCESSORY, rarity = Rarity.EPIC,
                description = "+40 Max HP, +14% Hút máu, +10% Sát thương",
                modifiers = new EquipmentModifier { modMaxHp = 40, modLifeSteal = 0.14f, modDamage = 0.10f }
            }
,
            // ==========================================
            // [ADVENTURE TIME THEME EQUIPMENTS]
            // ==========================================
            ["jake_shield"] = new EquipmentTemplate
            {
                id = "jake_shield", name = "Khiên Sống Jake (Jake Living Shield)", slot = EquipmentSlot.ACCESSORY,
                description = "+35 Max HP, +25 Giáp bảo hộ, -0.8s Hồi giáp",
                modifiers = new EquipmentModifier { modMaxHp = 35, modArmor = 25, modArmorRegenReduction = 0.8f, modArmorRegenAmount = 1 }
            },
            ["ice_king_crown"] = new EquipmentTemplate
            {
                id = "ice_king_crown", name = "Vương Miện Băng Giá Vua Băng", slot = EquipmentSlot.HEAD,
                description = "+40 Max HP, +20 Giáp, -0.5s Hồi giáp, làm chậm quái xung quanh",
                modifiers = new EquipmentModifier { modMaxHp = 40, modArmor = 20, modSpeed = 5f, modArmorRegenReduction = 0.5f }
            },
            ["marceline_sun_hat"] = new EquipmentTemplate
            {
                id = "marceline_sun_hat", name = "Mũ Rơm Che Nắng Marceline", slot = EquipmentSlot.HEAD,
                description = "+30 Max HP, +12% Tốc độ di chuyển, +8% Hút máu",
                modifiers = new EquipmentModifier { modMaxHp = 30, modSpeed = 16f, modLifeSteal = 0.08f }
            },
            ["flame_princess_tiara"] = new EquipmentTemplate
            {
                id = "flame_princess_tiara", name = "Vương Miện Công Chúa Lửa", slot = EquipmentSlot.HEAD,
                description = "+25 Max HP, +15% Sát thương hỏa thiêu đốt kẻ thù",
                modifiers = new EquipmentModifier { modMaxHp = 25, modDamage = 0.15f }
            },
            ["bmo_battery_charm"] = new EquipmentTemplate
            {
                id = "bmo_battery_charm", name = "Pin Năng Lượng BMO", slot = EquipmentSlot.ACCESSORY,
                description = "+30 Max HP, +15% Tốc độ đánh, giảm 15% hồi chiêu",
                modifiers = new EquipmentModifier { modMaxHp = 30, modAttackSpeed = 0.15f }
            },
            ["enchiridion_amulet"] = new EquipmentTemplate
            {
                id = "enchiridion_amulet", name = "Bùa Hộ Mệnh Cổ Đại Enchiridion", slot = EquipmentSlot.ACCESSORY,
                description = "+45 Max HP, +8% Chí mạng, +15 Giáp, -0.6s Hồi giáp",
                modifiers = new EquipmentModifier { modMaxHp = 45, modCritChance = 0.08f, modArmor = 15, modArmorRegenReduction = 0.6f }
            },

            // ==========================================
            // [DEAD CELLS THEME EQUIPMENTS]
            // ==========================================
            ["dc_rampart_shield"] = new EquipmentTemplate
            {
                id = "dc_rampart_shield", name = "Khiên Thành Trì Rampart", slot = EquipmentSlot.ACCESSORY,
                description = "+55 Max HP, +35 Giáp bảo hộ, -1.2s Hồi giáp, +2 Giáp hồi mỗi chu kỳ",
                modifiers = new EquipmentModifier { modMaxHp = 55, modArmor = 35, modArmorRegenReduction = 1.2f, modArmorRegenAmount = 2 }
            },
            ["dc_bloodthirsty_shield"] = new EquipmentTemplate
            {
                id = "dc_bloodthirsty_shield", name = "Khiên Khát Máu (Bloodthirsty Shield)", slot = EquipmentSlot.ACCESSORY,
                description = "+40 Max HP, +5 Giáp, +10% Hút máu khi chiến đấu",
                modifiers = new EquipmentModifier { modMaxHp = 40, modArmor = 5, modLifeSteal = 0.10f }
            },
            ["dc_executioner_armor"] = new EquipmentTemplate
            {
                id = "dc_executioner_armor", name = "Thiết Giáp Đao Phủ (Executioner Armor)", slot = EquipmentSlot.CHEST,
                description = "+65 Max HP, +7 Giáp, +12% Sát thương cận chiến",
                modifiers = new EquipmentModifier { modMaxHp = 65, modArmor = 7, modDamage = 0.12f }
            },
            ["dc_serenade_cloak"] = new EquipmentTemplate
            {
                id = "dc_serenade_cloak", name = "Áo Choàng Tình Ca (Serenade Cloak)", slot = EquipmentSlot.CHEST,
                description = "+45 Max HP, +4 Giáp, +15% Tốc độ di chuyển linh hoạt",
                modifiers = new EquipmentModifier { modMaxHp = 45, modArmor = 4, modSpeed = 18f }
            },
            ["dc_giant_whistle"] = new EquipmentTemplate
            {
                id = "dc_giant_whistle", name = "Còi Hiệu Khổng Lồ (Giant's Whistle)", slot = EquipmentSlot.ACCESSORY,
                description = "+50 Max HP, +15% Sát thương bạo kích, +3 Giáp",
                modifiers = new EquipmentModifier { modMaxHp = 50, modDamage = 0.15f, modArmor = 3 }
            },

            // ==========================================
            // [SOUL KNIGHT THEME EQUIPMENTS]
            // ==========================================
            ["sk_knight_helm"] = new EquipmentTemplate
            {
                id = "sk_knight_helm", name = "Mũ Chiến Binh Hiệp Sĩ", slot = EquipmentSlot.HEAD,
                description = "+40 Max HP, +5 Giáp bảo hộ, +10% Tốc đánh",
                modifiers = new EquipmentModifier { modMaxHp = 40, modArmor = 5, modAttackSpeed = 0.10f }
            },
            ["sk_paladin_shield"] = new EquipmentTemplate
            {
                id = "sk_paladin_shield", name = "Thánh Khiên Hộ Quốc Paladin", slot = EquipmentSlot.ACCESSORY,
                description = "+60 Max HP, +40 Giáp bảo hộ tối thượng, -1.2s Hồi giáp",
                modifiers = new EquipmentModifier { modMaxHp = 60, modArmor = 40, modArmorRegenReduction = 1.2f, modArmorRegenAmount = 1 }
            },
            ["sk_alchemist_flask"] = new EquipmentTemplate
            {
                id = "sk_alchemist_flask", name = "Bình Độc Giả Kim Thuật", slot = EquipmentSlot.ACCESSORY,
                description = "+35 Max HP, đòn đánh tẩm độc làm suy kiệt kẻ thù",
                modifiers = new EquipmentModifier { modMaxHp = 35, modDamage = 0.10f }
            },
            ["sk_vampire_chalice"] = new EquipmentTemplate
            {
                id = "sk_vampire_chalice", name = "Chén Thánh Ma Cà Rồng", slot = EquipmentSlot.ACCESSORY,
                description = "+30 Max HP, +14% Hút máu, tăng khả năng hồi phục",
                modifiers = new EquipmentModifier { modMaxHp = 30, modLifeSteal = 0.14f }
            },
            ["sk_engineer_goggles"] = new EquipmentTemplate
            {
                id = "sk_engineer_goggles", name = "Kính Bảo Hộ Kỹ Sư Cơ Khí", slot = EquipmentSlot.HEAD,
                description = "+30 Max HP, +20% Sát thương tầm xa và đạn nổ",
                modifiers = new EquipmentModifier { modMaxHp = 30, modDamage = 0.20f }
            },
            ["sk_berserker_boots"] = new EquipmentTemplate
            {
                id = "sk_berserker_boots", name = "Chiến Hài Cuồng Chiến Binh", slot = EquipmentSlot.BOOTS,
                description = "+35 Max HP, +20% Tốc chạy, +15 Giáp bảo hộ",
                modifiers = new EquipmentModifier { modMaxHp = 35, modSpeed = 22f, modArmor = 15 }
            },

            // ==========================================
            // [ARCHERO THEME EQUIPMENTS]
            // ==========================================
            ["arch_golden_chestplate"] = new EquipmentTemplate
            {
                id = "arch_golden_chestplate", name = "Hoàng Kim Chiến Giáp (Golden Chestplate)", slot = EquipmentSlot.CHEST,
                description = "+75 Max HP, +35 Giáp bảo hộ, -0.8s Hồi giáp",
                modifiers = new EquipmentModifier { modMaxHp = 75, modArmor = 35, modArmorRegenReduction = 0.8f }
            },
            ["arch_vest_dexterity"] = new EquipmentTemplate
            {
                id = "arch_vest_dexterity", name = "Áo Giáp Nhanh Nhẹn (Vest of Dexterity)", slot = EquipmentSlot.CHEST,
                description = "+45 Max HP, +20 Giáp, -0.6s Hồi giáp, +15% Tốc chạy",
                modifiers = new EquipmentModifier { modMaxHp = 45, modArmor = 20, modSpeed = 18f, modArmorRegenReduction = 0.6f }
            },
            ["arch_phantom_cloak"] = new EquipmentTemplate
            {
                id = "arch_phantom_cloak", name = "Áo Choàng Huyễn Ảnh (Phantom Cloak)", slot = EquipmentSlot.CHEST,
                description = "+50 Max HP, +25 Giáp, -0.8s Hồi giáp, làm lạnh kẻ địch",
                modifiers = new EquipmentModifier { modMaxHp = 50, modArmor = 25, modArmorRegenReduction = 0.8f }
            },
            ["arch_void_robe"] = new EquipmentTemplate
            {
                id = "arch_void_robe", name = "Trường Bào Hư Không (Void Robe)", slot = EquipmentSlot.CHEST,
                description = "+55 Max HP, +4 Giáp, đầu độc toàn bộ quái vật",
                modifiers = new EquipmentModifier { modMaxHp = 55, modArmor = 4, modDamage = 0.08f }
            },
            ["arch_lion_ring"] = new EquipmentTemplate
            {
                id = "arch_lion_ring", name = "Nhẫn Sư Tử Chiến Ý (Lion Ring)", slot = EquipmentSlot.ACCESSORY,
                description = "+25 Max HP, +15% Sát thương lên Boss, +8% Chí mạng",
                modifiers = new EquipmentModifier { modMaxHp = 25, modDamage = 0.15f, modCritChance = 0.08f }
            },
            ["arch_bull_ring"] = new EquipmentTemplate
            {
                id = "arch_bull_ring", name = "Nhẫn Kim Ngưu Thiết Bích (Bull Ring)", slot = EquipmentSlot.ACCESSORY,
                description = "+35 Max HP, +6 Giáp bảo hộ, giảm sát thương quái nhỏ",
                modifiers = new EquipmentModifier { modMaxHp = 35, modArmor = 6 }
            },
            ["arch_serpent_ring"] = new EquipmentTemplate
            {
                id = "arch_serpent_ring", name = "Nhẫn Lam Xà Né Tránh (Serpent Ring)", slot = EquipmentSlot.ACCESSORY,
                description = "+20 Max HP, +12% Tốc chạy, +8% Né đòn",
                modifiers = new EquipmentModifier { modMaxHp = 20, modSpeed = 15f }
            },
            ["arch_agile_locket"] = new EquipmentTemplate
            {
                id = "arch_agile_locket", name = "Dây Chuyền Linh Hoạt (Agile Locket)", slot = EquipmentSlot.ACCESSORY,
                description = "+30 Max HP, +3 Giáp, tăng né tránh khi máu yếu",
                modifiers = new EquipmentModifier { modMaxHp = 30, modArmor = 3 }
            },
            ["arch_angel_locket"] = new EquipmentTemplate
            {
                id = "arch_angel_locket", name = "Dây Chuyền Thiên Sứ Hộ Mệnh", slot = EquipmentSlot.ACCESSORY,
                description = "+40 Max HP, +4 Giáp, tăng tỷ lệ sinh tồn",
                modifiers = new EquipmentModifier { modMaxHp = 40, modArmor = 4 }
            },
            ["arch_iron_boots"] = new EquipmentTemplate
            {
                id = "arch_iron_boots", name = "Chiến Hài Thiết Bích (Iron Boots)", slot = EquipmentSlot.BOOTS,
                description = "+40 Max HP, +4 Giáp bảo hộ, +16% Tốc chạy",
                modifiers = new EquipmentModifier { modMaxHp = 40, modArmor = 4, modSpeed = 16f }
            }
        };

        public static readonly Dictionary<string, BagData> Bags = new Dictionary<string, BagData>
        {
            ["linen_sack"] = new BagData
            {
                id = "linen_sack",
                name = "Túi Vải Gai Thô",
                rarity = Rarity.COMMON,
                capacity = 10,
                description = "Túi thô may bằng sợi lanh gia cố, giúp cơi nới sức chứa hành lý cơ bản.",
                buffDesc = "+2 Ô chứa (Tổng 10 ô), +15 Máu tối đa",
                bonusHp = 15,
                bonusSpeed = 0f
            },
            ["small_pouch"] = new BagData // Alias giữ nguyên hỗ trợ tương thích ngược
            {
                id = "small_pouch",
                name = "Túi Vải Gai Thô",
                rarity = Rarity.COMMON,
                capacity = 10,
                description = "Túi thô may bằng sợi lanh gia cố, giúp cơi nới sức chứa hành lý cơ bản.",
                buffDesc = "+2 Ô chứa (Tổng 10 ô), +15 Máu tối đa",
                bonusHp = 15,
                bonusSpeed = 0f
            },
            ["adventurer_pack"] = new BagData
            {
                id = "adventurer_pack",
                name = "Bao Da Du Hiệp Cổ",
                rarity = Rarity.UNCOMMON,
                capacity = 12,
                description = "Làm từ da thú săn dẻo dai, có nhiều ngăn thắt lưng cho nhà thám hiểm.",
                buffDesc = "+4 Ô chứa (Tổng 12 ô), +30 Máu, +5 Tốc độ",
                bonusHp = 30,
                bonusSpeed = 5f
            },
            ["void_pouch"] = new BagData
            {
                id = "void_pouch",
                name = "Túi Hư Không Hắc Ám",
                rarity = Rarity.RARE,
                capacity = 14,
                description = "Dệt từ tơ tằm bóng đêm tẩm tinh thể Hư Không, không gian bên trong sâu rộng kỳ dị.",
                buffDesc = "+6 Ô chứa (Tổng 14 ô), +50 Máu, +8 Tốc độ",
                bonusHp = 50,
                bonusSpeed = 8f
            },
            ["dimensional_satchel"] = new BagData
            {
                id = "dimensional_satchel",
                name = "Túi Càn Khôn Vực Thẳm",
                rarity = Rarity.EPIC,
                capacity = 16,
                description = "Phong ấn một mảnh không gian đa chiều của cổ thần, chứa đựng vô số cổ vật nhẹ tựa lông hồng.",
                buffDesc = "+8 Ô chứa (Tổng 16 ô), +80 Máu, +12 Tốc độ",
                bonusHp = 80,
                bonusSpeed = 12f
            },
            ["dimensional_chest"] = new BagData // Alias giữ nguyên hỗ trợ tương thích ngược
            {
                id = "dimensional_chest",
                name = "Túi Càn Khôn Vực Thẳm",
                rarity = Rarity.EPIC,
                capacity = 16,
                description = "Phong ấn một mảnh không gian đa chiều của cổ thần, chứa đựng vô số cổ vật nhẹ tựa lông hồng.",
                buffDesc = "+8 Ô chứa (Tổng 16 ô), +80 Máu, +12 Tốc độ",
                bonusHp = 80,
                bonusSpeed = 12f
            },
            ["astral_abyss_pack"] = new BagData
            {
                id = "astral_abyss_pack",
                name = "Túi Hỗn Mang Vô Cực",
                rarity = Rarity.LEGENDARY,
                capacity = 20,
                description = "Cực phẩm truyền thuyết ngưng tụ từ tâm hạch lỗ đen, bóp méo quy luật dung tích hầm ngục.",
                buffDesc = "+12 Ô chứa (Tổng 20 ô), +120 Máu, +18 Tốc độ",
                bonusHp = 120,
                bonusSpeed = 18f
            }
        };

        public static EquipmentItemInstance CreateEquipmentItem(string id, Rarity? targetRarity = null)
        {
            if (!Templates.TryGetValue(id, out var tpl))
            {
                tpl = Templates["cloth_hood"];
            }

            Rarity rarity = targetRarity ?? tpl.rarity;
            int baseDurability = GameConstants.GetGearBaseDurability(rarity);

            var mods = tpl.modifiers.Clone();
            if (targetRarity.HasValue && targetRarity.Value != tpl.rarity)
            {
                float mult = 1f + ((int)rarity * 0.35f);
                mods.modMaxHp = (int)Math.Round(mods.modMaxHp * mult);
                mods.modDamage *= mult;
                mods.modAttackSpeed *= mult;
                mods.modSpeed = (float)Math.Round(mods.modSpeed * (1f + (int)rarity * 0.15f));
            }

            return new EquipmentItemInstance
            {
                templateId = tpl.id,
                equipmentName = InventoryItemInstance.StripRarityTags(tpl.name),
                slot = tpl.slot,
                rarity = rarity,
                durability = baseDurability,
                maxDurability = baseDurability,
                socketedRunes = new List<RuneItemInstance>(),
                modifiers = mods,
                activeSkill = rarity == Rarity.LEGENDARY ? tpl.activeSkill : null,
                passiveSkill = rarity == Rarity.LEGENDARY ? tpl.passiveSkill : null
            };
        }

        public static bool CanFuseEquipment(EquipmentItemInstance g1, EquipmentItemInstance g2)
        {
            if (g1 == null || g2 == null) return false;
            if (g1.uid == g2.uid) return false;
            if (g1.rarity != g2.rarity) return false;
            if (g1.rarity == Rarity.LEGENDARY) return false;

            string n1 = InventoryItemInstance.StripRarityTags(g1.equipmentName);
            string n2 = InventoryItemInstance.StripRarityTags(g2.equipmentName);
            // Có thể dung hợp nếu cùng loại ô trang bị (Giày, Giáp, Mũ, Nhẫn), cùng template hoặc cùng tên gốc!
            return (g1.slot == g2.slot) || (g1.templateId == g2.templateId) || (n1 == n2);
        }

        public class EquipmentFusionResult
        {
            public EquipmentItemInstance newGear;
            public List<RuneItemInstance> leftoverRunes = new List<RuneItemInstance>();
        }

        public static EquipmentFusionResult FuseEquipment(EquipmentItemInstance g1, EquipmentItemInstance g2)
        {
            if (!CanFuseEquipment(g1, g2)) return null;
            var nextRarity = WeaponDatabase.GetNextRarity(g1.rarity);
            if (!nextRarity.HasValue) return null;

            string targetTemplateId = (g1.templateId == g2.templateId) ? g1.templateId : g2.templateId;
            var newG = CreateEquipmentItem(targetTemplateId, nextRarity.Value);
            newG.equipmentName = InventoryItemInstance.StripRarityTags(newG.equipmentName);

            int capacity = GameConstants.GetMaxRuneSockets(nextRarity.Value);
            var combinedRunes = new List<RuneItemInstance>();
            if (g1.socketedRunes != null) combinedRunes.AddRange(g1.socketedRunes);
            if (g2.socketedRunes != null) combinedRunes.AddRange(g2.socketedRunes);

            var result = new EquipmentFusionResult { newGear = newG };
            for (int i = 0; i < combinedRunes.Count; i++)
            {
                if (i < capacity)
                {
                    newG.socketedRunes.Add(combinedRunes[i].Clone());
                }
                else
                {
                    result.leftoverRunes.Add(combinedRunes[i].Clone());
                }
            }

            return result;
        }

        public static bool CanFuseBags(BagData b1, BagData b2)
        {
            if (b1 == null || b2 == null) return false;
            if (b1.rarity != b2.rarity) return false;
            if (b1.rarity == Rarity.LEGENDARY) return false;
            return true;
        }

        public static BagData FuseBags(BagData b1, BagData b2)
        {
            if (!CanFuseBags(b1, b2)) return null;
            var nextRarity = WeaponDatabase.GetNextRarity(b1.rarity);
            if (!nextRarity.HasValue) return null;
            return RollBagOfRarity(new Random(), nextRarity.Value);
        }

        /// <summary>
        /// Tỷ lệ phẩm cấp từ Rương báu: Trắng 40%, Xanh lá 30%, Xanh lam 15%, Tím 10%, Vàng 5%
        /// </summary>
        public static Rarity RollRarityForChest(Random rng)
        {
            double roll = rng.NextDouble() * 100.0;
            if (roll < 40.0) return Rarity.COMMON;        // 40%
            if (roll < 70.0) return Rarity.UNCOMMON;      // 30%
            if (roll < 85.0) return Rarity.RARE;          // 15%
            if (roll < 95.0) return Rarity.EPIC;          // 10%
            return Rarity.LEGENDARY;                      // 5%
        }

        /// <summary>
        /// Tỷ lệ phẩm cấp từ Quái thường: Trắng 60%, Xanh lá 30%, Xanh lam 20% (Tổng trọng số 110). Tím 0%, Vàng 0%.
        /// </summary>
        public static Rarity RollRarityForMob(Random rng)
        {
            double roll = rng.NextDouble() * 110.0;
            if (roll < 60.0) return Rarity.COMMON;        // 60/110 (~54.5%)
            if (roll < 90.0) return Rarity.UNCOMMON;      // 30/110 (~27.3%)
            return Rarity.RARE;                           // 20/110 (~18.2%)
        }

        public static EquipmentItemInstance RollEquipmentForChest(Random rng)
        {
            Rarity r = RollRarityForChest(rng);
            return RollEquipmentOfRarity(rng, r);
        }

        public static EquipmentItemInstance RollEquipmentForMob(Random rng)
        {
            Rarity r = RollRarityForMob(rng);
            return RollEquipmentOfRarity(rng, r);
        }

        public static EquipmentItemInstance RollEquipmentDrop(Random rng, int carriage)
        {
            float bonus = Math.Min(carriage * 0.4f, 4f);
            float wCommon = Math.Max(5f, 60f - bonus * 12f);
            float wUncommon = 25f + bonus * 4f;
            float wRare = 10f + bonus * 5f;
            float wEpic = 4f + bonus * 3f;
            // Reduced legendary drop weight:
            float wLegendary = Math.Max(0.1f, 0.4f + bonus * 0.1f);

            float total = wCommon + wUncommon + wRare + wEpic + wLegendary;
            double roll = rng.NextDouble() * total;

            Rarity rarity = Rarity.COMMON;
            if (roll < wCommon) rarity = Rarity.COMMON;
            else if (roll < wCommon + wUncommon) rarity = Rarity.UNCOMMON;
            else if (roll < wCommon + wUncommon + wRare) rarity = Rarity.RARE;
            else if (roll < wCommon + wUncommon + wRare + wEpic) rarity = Rarity.EPIC;
            else rarity = Rarity.LEGENDARY;

            var matching = Templates.Values.Where(t => t.rarity == rarity).ToList();
            if (matching.Count == 0) matching = Templates.Values.ToList();

            var picked = matching[rng.Next(matching.Count)];
            return CreateEquipmentItem(picked.id);
        }

        /// <summary>
        /// Roll trang bị phẩm cấp COMMON (Đồ trắng yếu nhất) dành riêng cho quái thường rơi đồ.
        /// </summary>
        public static EquipmentItemInstance RollCommonEquipment(Random rng)
        {
            var commonList = Templates.Values.Where(t => t.rarity == Rarity.COMMON).ToList();
            if (commonList.Count == 0) commonList = Templates.Values.ToList();
            var picked = commonList[rng.Next(commonList.Count)];
            return CreateEquipmentItem(picked.id);
        }

        /// <summary>
        /// Roll trang bị với phẩm cấp chỉ định chính xác (ví dụ LEGENDARY cho Boss).
        /// </summary>
        public static EquipmentItemInstance RollEquipmentOfRarity(Random rng, Rarity rarity)
        {
            var matching = Templates.Values.Where(t => t.rarity == rarity).ToList();
            if (matching.Count == 0) matching = Templates.Values.ToList();
            var picked = matching[rng.Next(matching.Count)];
            return CreateEquipmentItem(picked.id);
        }

        /// <summary>
        /// Roll rơi Túi Đồ (Backpack / Bag) theo tỉ lệ phẩm cấp phù hợp với toa tàu.
        /// </summary>
        public static BagData RollBagDrop(Random rng, int carriage)
        {
            float bonus = Math.Min(carriage * 0.4f, 4f);
            float wCommon = Math.Max(10f, 60f - bonus * 10f);
            float wUncommon = 25f + bonus * 4f;
            float wRare = 10f + bonus * 4f;
            float wEpic = 4f + bonus * 2f;
            float wLegendary = Math.Max(0.2f, 0.5f + bonus * 0.15f);

            float total = wCommon + wUncommon + wRare + wEpic + wLegendary;
            double roll = rng.NextDouble() * total;

            Rarity rarity = Rarity.COMMON;
            if (roll < wCommon) rarity = Rarity.COMMON;
            else if (roll < wCommon + wUncommon) rarity = Rarity.UNCOMMON;
            else if (roll < wCommon + wUncommon + wRare) rarity = Rarity.RARE;
            else if (roll < wCommon + wUncommon + wRare + wEpic) rarity = Rarity.EPIC;
            else rarity = Rarity.LEGENDARY;

            return RollBagOfRarity(rng, rarity);
        }

        public static BagData RollBagOfRarity(Random rng, Rarity rarity)
        {
            var matching = Bags.Values.Where(b => b.rarity == rarity).ToList();
            if (matching.Count == 0) matching = Bags.Values.ToList();
            return matching[rng.Next(matching.Count)];
        }

        /// <summary>
        /// Đồng bộ sprite trang bị chính xác giữa Túi đồ (Inventory) và Chiến đấu ngoài bản đồ (Combat).
        /// </summary>
        public static UnityEngine.Sprite GetGearSprite(string templateId, EquipmentSlot slot)
        {
            if (!string.IsNullOrEmpty(templateId))
            {
                var s = UnityEngine.Resources.Load<UnityEngine.Sprite>($"Sprites/{templateId}");
                if (s != null) return s;
            }
            switch (slot)
            {
                case EquipmentSlot.HEAD: return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/gear_head");
                case EquipmentSlot.CHEST: return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/gear_chest");
                case EquipmentSlot.BOOTS: return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/gear_boots");
                case EquipmentSlot.ACCESSORY: return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/gear_ring");
                default: return null;
            }
        }
    }
}
