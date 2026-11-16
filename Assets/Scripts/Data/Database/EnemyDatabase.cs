using System;
using System.Collections.Generic;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data.Database
{
    public static class EnemyDatabase
    {
        public static readonly Dictionary<EnemyType, EnemyStats> Definitions = new Dictionary<EnemyType, EnemyStats>
        {
            // === NORMAL / ELITE MOBS (Tăng sát thương quái cận chiến, tăng sát thương chung 10%) ===
            [EnemyType.CRAWLER] = new EnemyStats
            {
                id = "crawler", name = "Crawler", type = EnemyType.CRAWLER, role = EnemyRole.MELEE_DPS,
                hp = 30, contactDamage = 8, speed = 65f, xpValue = 5, attackRange = 25f
            },
            [EnemyType.DART_BEETLE] = new EnemyStats
            {
                id = "dart_beetle", name = "Dart Beetle", type = EnemyType.DART_BEETLE, role = EnemyRole.RANGED_SNIPER,
                hp = 25, contactDamage = 3, speed = 80f, xpValue = 7, attackRange = 160f, attackCooldown = 1800f
            },
            [EnemyType.CHARGER] = new EnemyStats
            {
                id = "charger", name = "Iron Charger", type = EnemyType.CHARGER, role = EnemyRole.TANK_SHIELD,
                hp = 85, contactDamage = 13, speed = 45f, xpValue = 14, attackRange = 30f
            },
            [EnemyType.WISP] = new EnemyStats
            {
                id = "wisp", name = "Shadow Wisp", type = EnemyType.WISP, role = EnemyRole.CASTER_AOE,
                hp = 22, contactDamage = 4, speed = 90f, xpValue = 8, attackRange = 140f, attackCooldown = 2200f
            },
            [EnemyType.GUARD] = new EnemyStats
            {
                id = "guard", name = "Dungeon Guard", type = EnemyType.GUARD, role = EnemyRole.TANK_SHIELD,
                hp = 110, contactDamage = 12, speed = 40f, xpValue = 18, attackRange = 35f
            },
            [EnemyType.SHAMAN] = new EnemyStats
            {
                id = "shaman", name = "Goblin Shaman", type = EnemyType.SHAMAN, role = EnemyRole.BUFFER_SUPPORT,
                hp = 45, contactDamage = 3, speed = 55f, xpValue = 15, attackRange = 120f, attackCooldown = 3000f
            },
            [EnemyType.ARCHER] = new EnemyStats
            {
                id = "archer", name = "Skeleton Archer", type = EnemyType.ARCHER, role = EnemyRole.RANGED_SNIPER,
                hp = 35, contactDamage = 4, speed = 50f, xpValue = 10, attackRange = 190f, attackCooldown = 1600f
            },
            [EnemyType.BARRICADE_GOLEM] = new EnemyStats
            {
                id = "barricade_golem", name = "Barricade Golem", type = EnemyType.BARRICADE_GOLEM, role = EnemyRole.TANK_SHIELD,
                hp = 160, contactDamage = 14, speed = 30f, xpValue = 25, attackRange = 40f
            },
            [EnemyType.SLIME_SPLITTER] = new EnemyStats
            {
                id = "slime_splitter", name = "Slime Splitter", type = EnemyType.SLIME_SPLITTER, role = EnemyRole.SUMMONER,
                hp = 50, contactDamage = 9, speed = 60f, xpValue = 12, attackRange = 30f
            },
            [EnemyType.BONE_MAGE] = new EnemyStats
            {
                id = "bone_mage", name = "Bone Mage", type = EnemyType.BONE_MAGE, role = EnemyRole.CASTER_AOE,
                hp = 40, contactDamage = 4, speed = 48f, xpValue = 16, attackRange = 150f, attackCooldown = 2400f
            },
            [EnemyType.BAT_SWARM] = new EnemyStats
            {
                id = "bat_swarm", name = "Bat Swarm", type = EnemyType.BAT_SWARM, role = EnemyRole.MELEE_DPS,
                hp = 18, contactDamage = 6, speed = 105f, xpValue = 4, attackRange = 20f
            },
            [EnemyType.MINI_GOLEM] = new EnemyStats
            {
                id = "mini_golem", name = "Mini Golem", type = EnemyType.MINI_GOLEM, role = EnemyRole.TANK_SHIELD,
                hp = 60, contactDamage = 10, speed = 40f, xpValue = 10, attackRange = 30f
            },

            // === BOSSES (Giảm 50% sát thương cơ bản) ===
            [EnemyType.GOLEM] = new EnemyStats
            {
                id = "boss_golem", name = "Earth Titan Golem", type = EnemyType.GOLEM, role = EnemyRole.TANK_SHIELD,
                hp = 650, contactDamage = 14, speed = 38f, xpValue = 120, isBoss = true, attackRange = 70f
            },
            [EnemyType.SLIME_KING] = new EnemyStats
            {
                id = "boss_slime_king", name = "Slime King", type = EnemyType.SLIME_KING, role = EnemyRole.SUMMONER,
                hp = 520, contactDamage = 11, speed = 48f, xpValue = 110, isBoss = true, attackRange = 60f
            },
            [EnemyType.NECROMANCER] = new EnemyStats
            {
                id = "boss_necromancer", name = "High Necromancer", type = EnemyType.NECROMANCER, role = EnemyRole.SUMMONER,
                hp = 480, contactDamage = 10, speed = 45f, xpValue = 130, isBoss = true, attackRange = 170f
            },
            [EnemyType.VAMPIRE_LORD] = new EnemyStats
            {
                id = "boss_vampire_lord", name = "Vampire Lord", type = EnemyType.VAMPIRE_LORD, role = EnemyRole.MELEE_DPS,
                hp = 580, contactDamage = 13, speed = 75f, xpValue = 140, isBoss = true, attackRange = 55f
            },
            [EnemyType.SPIDER_QUEEN] = new EnemyStats
            {
                id = "boss_spider_queen", name = "Broodmother Queen", type = EnemyType.SPIDER_QUEEN, role = EnemyRole.CASTER_AOE,
                hp = 540, contactDamage = 12, speed = 55f, xpValue = 125, isBoss = true, attackRange = 130f
            },
            [EnemyType.PHANTOM_KNIGHT] = new EnemyStats
            {
                id = "boss_phantom_knight", name = "Phantom Dread Knight", type = EnemyType.PHANTOM_KNIGHT, role = EnemyRole.MELEE_DPS,
                hp = 680, contactDamage = 16, speed = 65f, xpValue = 160, isBoss = true, attackRange = 65f
            },
            [EnemyType.VOID_CULTIST] = new EnemyStats
            {
                id = "boss_void_cultist", name = "Void Cultist Archmage", type = EnemyType.VOID_CULTIST, role = EnemyRole.CASTER_AOE,
                hp = 510, contactDamage = 11, speed = 50f, xpValue = 135, isBoss = true, attackRange = 160f
            },
            [EnemyType.SHADOW_ASSASSIN] = new EnemyStats
            {
                id = "boss_shadow_assassin", name = "Grand Shadow Assassin", type = EnemyType.SHADOW_ASSASSIN, role = EnemyRole.MELEE_DPS,
                hp = 460, contactDamage = 17, speed = 88f, xpValue = 150, isBoss = true, attackRange = 50f
            },
            [EnemyType.GOBLIN_KING] = new EnemyStats
            {
                id = "boss_goblin_king", name = "Greedy Goblin King", type = EnemyType.GOBLIN_KING, role = EnemyRole.BUFFER_SUPPORT,
                hp = 600, contactDamage = 12, speed = 60f, xpValue = 145, isBoss = true, attackRange = 60f
            }
        };

        public static EnemyStats GetScaledStats(EnemyType type, int carriage, int wave = 1)
        {
            if (!Definitions.TryGetValue(type, out var baseStats))
            {
                baseStats = Definitions[EnemyType.CRAWLER];
            }

            // Tăng tiến sát thương và máu sau mỗi toa (+10% sát thương mỗi toa) và đợt quái (+3% mỗi đợt)
            // Cân bằng: Tăng 10% sát thương từ quái và boss
            float dmgMultiplier = (1f + Math.Max(0, carriage - 1) * 0.10f + Math.Max(0, wave - 1) * 0.03f) * 1.10f;
            float hpMultiplier = 1f + Math.Max(0, carriage - 1) * 0.18f + Math.Max(0, wave - 1) * 0.06f;

            // Cân bằng mới: Giảm sát thương quái thường đi 30% (vẫn giữ nguyên sự tăng tiến chỉ số theo toa tàu)
            if (!baseStats.isBoss)
            {
                dmgMultiplier *= 0.70f;
            }
            // Cân bằng: Giảm sát thương từ Boss đi 70% (giữ lại 30% sát thương để trận đấu cân bằng)
            else
            {
                dmgMultiplier *= 0.30f;
            }

            return new EnemyStats
            {
                id = baseStats.id,
                name = baseStats.name,
                type = baseStats.type,
                role = baseStats.role,
                hp = Math.Max(10, (int)Math.Round(baseStats.hp * hpMultiplier)),
                contactDamage = Math.Max(1, (int)Math.Round(baseStats.contactDamage * dmgMultiplier)),
                speed = baseStats.speed,
                xpValue = (int)Math.Round(baseStats.xpValue * (1f + (carriage - 1) * 0.12f)),
                attackRange = baseStats.attackRange,
                attackCooldown = baseStats.attackCooldown,
                isBoss = baseStats.isBoss
            };
        }
    }
}
