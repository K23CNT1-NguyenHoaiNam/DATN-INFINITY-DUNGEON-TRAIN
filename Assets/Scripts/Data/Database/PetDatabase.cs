using System;
using System.Collections.Generic;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.Data.Database
{
    public static class PetDatabase
    {
        public struct PetTemplate
        {
            public string id;
            public string name;
            public PetType type;
            public PetRole role;
            public Rarity rarity;
            public string description;
        }

        public struct PetFoodTemplate
        {
            public string id;
            public string name;
            public string effectType;
            public float effectValue;
            public string description;
        }

        public static readonly Dictionary<string, PetTemplate> Pets = new Dictionary<string, PetTemplate>
        {
            ["pet_baby_dragon"] = new PetTemplate
            {
                id = "pet_baby_dragon", name = "Baby Dragon", type = PetType.BABY_DRAGON,
                role = PetRole.PROJECTILE_ATTACK, rarity = Rarity.UNCOMMON,
                description = "Bắn cầu lửa phụ trợ tấn công kẻ địch tầm xa."
            },
            ["pet_ghost_wisp"] = new PetTemplate
            {
                id = "pet_ghost_wisp", name = "Ghost Wisp", type = PetType.GHOST_WISP,
                role = PetRole.DEBUFF_ENEMY, rarity = Rarity.UNCOMMON,
                description = "Phát ra hào quang làm chậm và suy yếu kẻ địch xung quanh."
            },
            ["pet_skeleton_hound"] = new PetTemplate
            {
                id = "pet_skeleton_hound", name = "Skeleton Hound", type = PetType.SKELETON_HOUND,
                role = PetRole.BUFF_PLAYER, rarity = Rarity.RARE,
                description = "Gầm thét tăng 20% sát thương đòn đánh cho chủ nhân."
            },
            ["pet_golem_cub"] = new PetTemplate
            {
                id = "pet_golem_cub", name = "Golem Cub", type = PetType.GOLEM_CUB,
                role = PetRole.BUFF_PLAYER, rarity = Rarity.RARE,
                description = "Tạo lá chắn hộ thể định kỳ hấp thụ sát thương cho người chơi."
            },
            ["pet_phoenix_chick"] = new PetTemplate
            {
                id = "pet_phoenix_chick", name = "Phoenix Chick", type = PetType.PHOENIX_CHICK,
                role = PetRole.PROJECTILE_ATTACK, rarity = Rarity.EPIC,
                description = "Bắn lông vũ lửa thiêu đốt xuyên qua nhiều mục tiêu."
            },
            ["pet_shadow_cat"] = new PetTemplate
            {
                id = "pet_shadow_cat", name = "Shadow Cat", type = PetType.SHADOW_CAT,
                role = PetRole.DEBUFF_ENEMY, rarity = Rarity.EPIC,
                description = "Gây hiệu ứng phá giáp khiến kẻ địch nhận thêm 30% sát thương."
            },
            ["pet_void_raven"] = new PetTemplate
            {
                id = "pet_void_raven", name = "Quạ Hư Không Cổ Thần", type = PetType.VOID_RAVEN,
                role = PetRole.PROJECTILE_ATTACK, rarity = Rarity.LEGENDARY,
                description = "Phóng lông vũ hư không xuyên thấu 3 kẻ địch và gây nguyền rủa suy yếu đối thủ."
            },
            ["pet_frost_wolf"] = new PetTemplate
            {
                id = "pet_frost_wolf", name = "Băng Lang Bắc Cực", type = PetType.FROST_WOLF,
                role = PetRole.BUFF_PLAYER, rarity = Rarity.EPIC,
                description = "Hú vang tạo kết giới băng giá làm chậm 40% quái vật xung quanh và tăng 2 giáp cho chủ nhân."
            },
            ["pet_golden_scarab"] = new PetTemplate
            {
                id = "pet_golden_scarab", name = "Bọ Hung Hoàng Kim", type = PetType.GOLDEN_SCARAB,
                role = PetRole.BUFF_PLAYER, rarity = Rarity.RARE,
                description = "Thu thập tinh thể kinh nghiệm từ xa và định kỳ hồi phục 4 HP mỗi 6 giây."
            },
            ["pet_iron_gargoyle"] = new PetTemplate
            {
                id = "pet_iron_gargoyle", name = "Dạ Xoa Sa Đọa", type = PetType.IRON_GARGOYLE,
                role = PetRole.DEBUFF_ENEMY, rarity = Rarity.LEGENDARY,
                description = "Phát sóng siêu âm định kỳ gây choáng quái thường và làm giảm 35% tốc độ tấn công của Boss."
            }
        };

        public static readonly Dictionary<string, PetFoodTemplate> Foods = new Dictionary<string, PetFoodTemplate>
        {
            ["food_meat"] = new PetFoodTemplate
            {
                id = "food_meat", name = "Thịt Tươi (Meat)", effectType = "damage", effectValue = 0.20f,
                description = "Tăng vĩnh viễn +20% sát thương cho Pet (Stack tối đa 10)."
            },
            ["food_fish"] = new PetFoodTemplate
            {
                id = "food_fish", name = "Cá Băng (Fish)", effectType = "cooldown", effectValue = 0.15f,
                description = "Giảm 15% thời gian hồi chiêu/tấn công của Pet (Stack tối đa 10)."
            },
            ["food_herb"] = new PetFoodTemplate
            {
                id = "food_herb", name = "Thảo Mộc (Herb)", effectType = "range", effectValue = 30f,
                description = "Mở rộng +30 phạm vi tác động/tầm bắn của Pet (Stack tối đa 10)."
            },
            ["food_berry"] = new PetFoodTemplate
            {
                id = "food_berry", name = "Quả Mọng (Berry)", effectType = "crit", effectValue = 5f,
                description = "Tăng +5% tỉ lệ bạo kích cho Pet (Stack tối đa 10)."
            }
        };

        public static PetItemInstance CreatePetItem(string id)
        {
            if (!Pets.TryGetValue(id, out var tpl))
            {
                tpl = Pets["pet_baby_dragon"];
            }

            return new PetItemInstance
            {
                id = tpl.id,
                petName = tpl.name,
                petType = tpl.type,
                role = tpl.role,
                rarity = tpl.rarity,
                description = tpl.description,
                buffs = new PetBuffs()
            };
        }

        public static PetFoodItemInstance CreatePetFoodItem(string id)
        {
            if (!Foods.TryGetValue(id, out var tpl))
            {
                tpl = Foods["food_meat"];
            }

            return new PetFoodItemInstance
            {
                id = tpl.id,
                foodName = tpl.name,
                effectType = tpl.effectType,
                effectValue = tpl.effectValue,
                description = tpl.description,
                count = 1
            };
        }

        public static bool CanFusePets(PetItemInstance p1, PetItemInstance p2)
        {
            if (p1 == null || p2 == null) return false;
            if (p1.uid == p2.uid) return false;
            if (p1.petType != p2.petType) return false;
            if (p1.rarity != p2.rarity) return false;
            if (p1.rarity == Rarity.LEGENDARY) return false;
            return true;
        }

        public static PetItemInstance FusePets(PetItemInstance p1, PetItemInstance p2)
        {
            if (!CanFusePets(p1, p2)) return null;

            Rarity? nextRarity = WeaponDatabase.GetNextRarity(p1.rarity);
            if (!nextRarity.HasValue) return null;

            var fused = CreatePetItem(p1.id);
            fused.rarity = nextRarity.Value;

            // Chuyển giao 100% thức ăn đã ăn và cộng dồn toàn bộ chỉ số!
            float baseDmg = 1.0f;
            float extraDmg1 = (p1.buffs?.damageMul ?? 1.0f) - baseDmg;
            float extraDmg2 = (p2.buffs?.damageMul ?? 1.0f) - baseDmg;

            float baseCd = 1.0f;
            float extraCd1 = baseCd - (p1.buffs?.cooldownMul ?? 1.0f);
            float extraCd2 = baseCd - (p2.buffs?.cooldownMul ?? 1.0f);

            float extraRange1 = p1.buffs?.rangeBonus ?? 0f;
            float extraRange2 = p2.buffs?.rangeBonus ?? 0f;

            float extraCrit1 = p1.buffs?.critBonus ?? 0f;
            float extraCrit2 = p2.buffs?.critBonus ?? 0f;

            fused.buffs = new PetBuffs
            {
                damageMul = (float)Math.Round(baseDmg + extraDmg1 + extraDmg2, 2),
                cooldownMul = (float)Math.Max(0.25f, Math.Round(baseCd - (extraCd1 + extraCd2), 2)),
                rangeBonus = extraRange1 + extraRange2,
                critBonus = extraCrit1 + extraCrit2
            };

            return fused;
        }

        public static PetFoodItemInstance RollPetFoodDrop(Random rng)
        {
            var keys = new List<string>(Foods.Keys);
            string chosenKey = keys[rng.Next(0, keys.Count)];
            return CreatePetFoodItem(chosenKey);
        }

        public static PetItemInstance RollPetDrop(Random rng, int carriage)
        {
            var keys = new List<string>(Pets.Keys);
            string chosenKey = keys[rng.Next(0, keys.Count)];
            return CreatePetItem(chosenKey);
        }
    }
}
