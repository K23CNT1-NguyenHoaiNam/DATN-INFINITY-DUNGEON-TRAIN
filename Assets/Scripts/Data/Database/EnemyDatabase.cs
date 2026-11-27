using System;
using System.Collections.Generic;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data.Database
{
    public static class EnemyDatabase
    {
        public static readonly Dictionary<EnemyType, EnemyStats> Definitions = new Dictionary<EnemyType, EnemyStats>
        {
            // === NORMAL / ELITE MOBS (Tướng cận chiến, đỡ đòn tăng tầm theo đuổi, tốc độ đánh nhanh hơn 10%) ===
            [EnemyType.CRAWLER] = new EnemyStats
            {
                id = "crawler", name = "Crawler", type = EnemyType.CRAWLER, role = EnemyRole.MELEE_DPS,
                hp = 30, contactDamage = 8, speed = 65f, xpValue = 5, attackRange = 32f, attackCooldown = 1350f
            },
            [EnemyType.DART_BEETLE] = new EnemyStats
            {
                id = "dart_beetle", name = "Dart Beetle", type = EnemyType.DART_BEETLE, role = EnemyRole.RANGED_SNIPER,
                hp = 25, contactDamage = 3, speed = 80f, xpValue = 7, attackRange = 160f, attackCooldown = 1800f
            },
            [EnemyType.CHARGER] = new EnemyStats
            {
                id = "charger", name = "Iron Charger", type = EnemyType.CHARGER, role = EnemyRole.TANK_SHIELD,
                hp = 85, contactDamage = 13, speed = 45f, xpValue = 14, attackRange = 40f, attackCooldown = 1350f
            },
            [EnemyType.WISP] = new EnemyStats
            {
                id = "wisp", name = "Shadow Wisp", type = EnemyType.WISP, role = EnemyRole.CASTER_AOE,
                hp = 22, contactDamage = 4, speed = 90f, xpValue = 8, attackRange = 140f, attackCooldown = 2200f
            },
            [EnemyType.GUARD] = new EnemyStats
            {
                id = "guard", name = "Dungeon Guard", type = EnemyType.GUARD, role = EnemyRole.TANK_SHIELD,
                hp = 110, contactDamage = 12, speed = 40f, xpValue = 18, attackRange = 45f, attackCooldown = 1350f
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
                id = "barricade_golem", name = "Golem Nham Thạch Núi Lửa", type = EnemyType.BARRICADE_GOLEM, role = EnemyRole.TANK_SHIELD,
                hp = 160, contactDamage = 14, speed = 30f, xpValue = 25, attackRange = 52f, attackCooldown = 1350f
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
                hp = 18, contactDamage = 6, speed = 105f, xpValue = 4, attackRange = 26f, attackCooldown = 1350f
            },
            [EnemyType.MINI_GOLEM] = new EnemyStats
            {
                id = "mini_golem", name = "Mini Golem", type = EnemyType.MINI_GOLEM, role = EnemyRole.TANK_SHIELD,
                hp = 60, contactDamage = 10, speed = 40f, xpValue = 10, attackRange = 40f, attackCooldown = 1350f
            },

            //JUNGLE BIOME MOBS
            [EnemyType.JUNGLE_GOLEM] = new EnemyStats
            {
                id = "jungle_golem", name = "Người Đá Rừng Rêu Xanh", type = EnemyType.JUNGLE_GOLEM, role = EnemyRole.TANK_SHIELD,
                hp = 120, contactDamage = 13, speed = 36f, xpValue = 18, attackRange = 45f, attackCooldown = 1350f
            },
            [EnemyType.JUNGLE_TRIBESMAN] = new EnemyStats
            {
                id = "jungle_tribesman", name = "Thổ Dân Phi Lao", type = EnemyType.JUNGLE_TRIBESMAN, role = EnemyRole.RANGED_SNIPER,
                hp = 35, contactDamage = 8, speed = 68f, xpValue = 8, attackRange = 160f, attackCooldown = 1800f
            },
            [EnemyType.DIRE_WOLF] = new EnemyStats
            {
                id = "dire_wolf", name = "Sói Rừng Hoang Dã", type = EnemyType.DIRE_WOLF, role = EnemyRole.MELEE_DPS,
                hp = 28, contactDamage = 8, speed = 100f, xpValue = 6, attackRange = 30f, attackCooldown = 1350f
            },
            [EnemyType.TOXIC_LIZARD] = new EnemyStats
            {
                id = "toxic_lizard", name = "Kỳ Giông Gai Độc", type = EnemyType.TOXIC_LIZARD, role = EnemyRole.CASTER_AOE,
                hp = 32, contactDamage = 5, speed = 62f, xpValue = 9, attackRange = 145f, attackCooldown = 2000f
            },
            [EnemyType.HEADMAN] = new EnemyStats
            {
                id = "headman", name = "Tù Trưởng", type = EnemyType.HEADMAN, role = EnemyRole.CASTER_AOE,
                hp = 100, contactDamage = 5, speed = 62f, xpValue = 9, attackRange = 145f, attackCooldown = 2000f
            },
            //BEACH BIOME MOBS
            [EnemyType.PIRATE_SAILOR] = new EnemyStats
            {
                id = "pirate_sailor", name = "Thủy Thủ Hải Tặc", type = EnemyType.PIRATE_SAILOR, role = EnemyRole.MELEE_DPS,
                hp = 40, contactDamage = 9, speed = 65f, xpValue = 8, attackRange = 40f, attackCooldown = 1350f
            },
            [EnemyType.ARMORED_CRAB] = new EnemyStats
            {
                id = "armored_crab", name = "Cua Bọc Thép Càng Gai", type = EnemyType.ARMORED_CRAB, role = EnemyRole.TANK_SHIELD,
                hp = 95, contactDamage = 11, speed = 42f, xpValue = 15, attackRange = 42f, attackCooldown = 1350f
            },
            [EnemyType.POISON_PUFFERFISH] = new EnemyStats
            {
                id = "poison_pufferfish", name = "Cá Nóc Bắn Bóng Nước", type = EnemyType.POISON_PUFFERFISH, role = EnemyRole.RANGED_SNIPER,
                hp = 24, contactDamage = 4, speed = 75f, xpValue = 7, attackRange = 150f, attackCooldown = 1800f
            },

            // === 3. FROZEN BIOME MOBS (Vùng Băng Tuyết Vĩnh Cửu) ===
            [EnemyType.SNOW_APE] = new EnemyStats
            {
                id = "snow_ape", name = "Người Tuyết Băng", type = EnemyType.SNOW_APE, role = EnemyRole.TANK_SHIELD,
                hp = 80, contactDamage = 12, speed = 50f, xpValue = 14, attackRange = 45f, attackCooldown = 1350f
            },
            [EnemyType.FROST_WOLF] = new EnemyStats
            {
                id = "frost_wolf", name = "Sói Băng Tuyết Trắng", type = EnemyType.FROST_WOLF, role = EnemyRole.MELEE_DPS,
                hp = 28, contactDamage = 8, speed = 105f, xpValue = 8, attackRange = 32f, attackCooldown = 1350f
            },
            [EnemyType.CRYSTAL_BEETLE] = new EnemyStats
            {
                id = "crystal_beetle", name = "Bọ Tinh Thể Băng", type = EnemyType.CRYSTAL_BEETLE, role = EnemyRole.RANGED_SNIPER,
                hp = 32, contactDamage = 4, speed = 62f, xpValue = 9, attackRange = 170f, attackCooldown = 1700f
            },

            // === 4. HALLOWEEN BIOME MOBS (Nghĩa Trang Halloween) ===
            [EnemyType.PUMPKIN_HEAD] = new EnemyStats
            {
                id = "pumpkin_head", name = "Quái Đầu Bí Ngô", type = EnemyType.PUMPKIN_HEAD, role = EnemyRole.MELEE_DPS,
                hp = 42, contactDamage = 9, speed = 64f, xpValue = 9, attackRange = 36f, attackCooldown = 1350f
            },
            [EnemyType.SKELETON_WARRIOR] = new EnemyStats
            {
                id = "skeleton_warrior", name = "Kỵ Sĩ Xương Nghĩa Địa", type = EnemyType.SKELETON_WARRIOR, role = EnemyRole.TANK_SHIELD,
                hp = 75, contactDamage = 11, speed = 48f, xpValue = 13, attackRange = 45f, attackCooldown = 1350f
            },
            [EnemyType.SHADOW_SPECTER] = new EnemyStats
            {
                id = "shadow_specter", name = "Hồn Ma Bóng Tối", type = EnemyType.SHADOW_SPECTER, role = EnemyRole.CASTER_AOE,
                hp = 30, contactDamage = 5, speed = 78f, xpValue = 11, attackRange = 140f, attackCooldown = 2100f
            },

            // === 5. HELL BIOME MOBS (Vương Quốc Địa Ngục) ===
            [EnemyType.HELL_IMP] = new EnemyStats
            {
                id = "hell_imp", name = "Quỷ Lửa Địa Ngục", type = EnemyType.HELL_IMP, role = EnemyRole.MELEE_DPS,
                hp = 32, contactDamage = 10, speed = 85f, xpValue = 8, attackRange = 36f, attackCooldown = 1350f
            },
            [EnemyType.MAGMA_SLIME] = new EnemyStats
            {
                id = "magma_slime", name = "Khối Dung Nham Sống", type = EnemyType.MAGMA_SLIME, role = EnemyRole.SUMMONER,
                hp = 55, contactDamage = 9, speed = 55f, xpValue = 12, attackRange = 30f
            },
            [EnemyType.FIRE_BEETLE] = new EnemyStats
            {
                id = "fire_beetle", name = "Bọ Cánh Cứng Hỏa Ngục", type = EnemyType.FIRE_BEETLE, role = EnemyRole.RANGED_SNIPER,
                hp = 36, contactDamage = 5, speed = 60f, xpValue = 10, attackRange = 160f, attackCooldown = 1750f
            },

            // === BOSSES (Giảm 50% sát thương cơ bản) ===
            [EnemyType.GOLEM] = new EnemyStats
            {
                id = "boss_golem", name = "Earth Titan Golem", type = EnemyType.GOLEM, role = EnemyRole.TANK_SHIELD,
                hp = 650, contactDamage = 14, speed = 38f, xpValue = 120, isBoss = true, attackRange = 90f, attackCooldown = 1350f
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
                hp = 580, contactDamage = 13, speed = 75f, xpValue = 140, isBoss = true, attackRange = 72f, attackCooldown = 1350f
            },
            [EnemyType.SPIDER_QUEEN] = new EnemyStats
            {
                id = "boss_spider_queen", name = "Broodmother Queen", type = EnemyType.SPIDER_QUEEN, role = EnemyRole.CASTER_AOE,
                hp = 540, contactDamage = 12, speed = 55f, xpValue = 125, isBoss = true, attackRange = 130f
            },
            [EnemyType.PHANTOM_KNIGHT] = new EnemyStats
            {
                id = "boss_phantom_knight", name = "Phantom Dread Knight", type = EnemyType.PHANTOM_KNIGHT, role = EnemyRole.MELEE_DPS,
                hp = 680, contactDamage = 16, speed = 65f, xpValue = 160, isBoss = true, attackRange = 85f, attackCooldown = 1350f
            },
            [EnemyType.VOID_CULTIST] = new EnemyStats
            {
                id = "boss_void_cultist", name = "Void Cultist Archmage", type = EnemyType.VOID_CULTIST, role = EnemyRole.CASTER_AOE,
                hp = 510, contactDamage = 11, speed = 50f, xpValue = 135, isBoss = true, attackRange = 160f
            },
            [EnemyType.SHADOW_ASSASSIN] = new EnemyStats
            {
                id = "boss_shadow_assassin", name = "Grand Shadow Assassin", type = EnemyType.SHADOW_ASSASSIN, role = EnemyRole.MELEE_DPS,
                hp = 460, contactDamage = 17, speed = 88f, xpValue = 150, isBoss = true, attackRange = 65f, attackCooldown = 1350f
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

            float scaledAttackRange = baseStats.attackRange;
            float scaledAttackCooldown = baseStats.attackCooldown;

            // Tướng cận chiến và đỡ đòn: Tầm theo đuổi lớn hơn (+30%) và tốc độ đánh/kỹ năng nhanh hơn 10% (cooldown -10%)
            if (baseStats.role == EnemyRole.MELEE_DPS || baseStats.role == EnemyRole.TANK_SHIELD)
            {
                scaledAttackRange *= 1.30f;
                scaledAttackCooldown *= 0.90f;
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
                attackRange = scaledAttackRange,
                attackCooldown = scaledAttackCooldown,
                isBoss = baseStats.isBoss
            };
        }
    }
}
