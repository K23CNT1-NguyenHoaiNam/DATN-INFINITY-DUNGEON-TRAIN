using System;
using System.Collections.Generic;
using System.Linq;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.Data.Database
{
    public static class RuneDatabase
    {
        public struct RuneTemplate
        {
            public string id;
            public string name;
            public RuneType type;
            public Rarity rarity;
            public string statType;
            public float statValue;
            public string description;
        }

        public static readonly Dictionary<string, RuneTemplate> Templates = new Dictionary<string, RuneTemplate>
        {
            ["rune_ruby"] = new RuneTemplate
            {
                id = "rune_ruby", name = "Ruby of Might", type = RuneType.RUBY, rarity = Rarity.UNCOMMON,
                statType = "damage", statValue = 0.12f, description = "+12% Sát thương (Cộng dồn tối đa 10)"
            },
            ["rune_sapphire"] = new RuneTemplate
            {
                id = "rune_sapphire", name = "Sapphire of Swiftness", type = RuneType.SAPPHIRE, rarity = Rarity.UNCOMMON,
                statType = "attackSpeed", statValue = 0.15f, description = "+15% Tốc độ đánh (Cộng dồn tối đa 10)"
            },
            ["rune_emerald"] = new RuneTemplate
            {
                id = "rune_emerald", name = "Emerald of Resilience", type = RuneType.EMERALD, rarity = Rarity.RARE,
                statType = "durability", statValue = 40f, description = "+40 Độ bền tối đa cho trang bị/vũ khí"
            },
            ["rune_topaz"] = new RuneTemplate
            {
                id = "rune_topaz", name = "Topaz of Celerity", type = RuneType.TOPAZ, rarity = Rarity.COMMON,
                statType = "speed", statValue = 18f, description = "+18 Tốc độ di chuyển"
            },
            ["rune_amethyst"] = new RuneTemplate
            {
                id = "rune_amethyst", name = "Amethyst of Ruin", type = RuneType.AMETHYST, rarity = Rarity.RARE,
                statType = "critChance", statValue = 0.08f, description = "+8% Tỉ lệ bạo kích"
            },
            ["rune_opal"] = new RuneTemplate
            {
                id = "rune_opal", name = "Opal of Vampirism", type = RuneType.OPAL, rarity = Rarity.RARE,
                statType = "lifeSteal", statValue = 0.06f, description = "+6% Hút máu khi đánh trúng"
            },
            ["rune_diamond"] = new RuneTemplate
            {
                id = "rune_diamond", name = "Diamond of Volley", type = RuneType.DIAMOND, rarity = Rarity.EPIC,
                statType = "projectiles", statValue = 1f, description = "+1 Đường đạn bắn thêm"
            },
            ["rune_obsidian"] = new RuneTemplate
            {
                id = "rune_obsidian", name = "Obsidian of Penetration", type = RuneType.OBSIDIAN, rarity = Rarity.EPIC,
                statType = "piercing", statValue = 2f, description = "+2 Khả năng xuyên thấu mục tiêu"
            }
        };

        public static RuneItemInstance CreateRuneItem(string id)
        {
            if (!Templates.TryGetValue(id, out var tpl))
            {
                tpl = Templates["rune_ruby"];
            }

            return new RuneItemInstance
            {
                id = tpl.id,
                runeName = tpl.name,
                runeType = tpl.type,
                rarity = tpl.rarity,
                statType = tpl.statType,
                statValue = tpl.statValue,
                description = tpl.description,
                count = 1
            };
        }

        public static RuneItemInstance RollRuneDrop(Random rng, int carriage)
        {
            var keys = new List<string>(Templates.Keys);
            string chosenKey = keys[rng.Next(0, keys.Count)];
            return CreateRuneItem(chosenKey);
        }

        /// <summary>
        /// Roll Rune có phẩm cấp từ Xanh Dương (RARE) trở xuống (COMMON, UNCOMMON, RARE).
        /// Không rơi Rune bậc EPIC (Tím) hay LEGENDARY (Vàng) từ quái thường.
        /// </summary>
        public static RuneItemInstance RollRuneDropMaxRare(Random rng)
        {
            var allowed = Templates.Values
                .Where(r => r.rarity == Rarity.COMMON || r.rarity == Rarity.UNCOMMON || r.rarity == Rarity.RARE)
                .ToList();
            if (allowed.Count == 0) allowed = Templates.Values.ToList();
            var picked = allowed[rng.Next(allowed.Count)];
            return CreateRuneItem(picked.id);
        }
    }
}
