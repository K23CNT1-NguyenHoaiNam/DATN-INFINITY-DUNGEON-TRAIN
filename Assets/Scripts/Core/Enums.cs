namespace InfiniteDungeon.Core
{
    public enum Rarity
    {
        COMMON,
        UNCOMMON,
        RARE,
        EPIC,
        LEGENDARY
    }

    public enum EnemyType
    {
        // Normal Enemies
        CRAWLER,
        DART_BEETLE,
        CHARGER,
        WISP,
        GUARD,
        SHAMAN,
        ARCHER,
        BARRICADE_GOLEM,
        SLIME_SPLITTER,
        BONE_MAGE,
        BAT_SWARM,
        MINI_GOLEM,

        // === 1. Jungle Biome Minions (Người Đá, Thổ Dân, Sói Rừng, Thằn Lằn Độc) ===
        JUNGLE_TRIBESMAN,    // Thổ dân phi lao rừng xanh
        DIRE_WOLF,           // Sói rừng hoang dã
        TOXIC_LIZARD,        // Kỳ giông gai độc
        JUNGLE_GOLEM,        // Người đá rêu xanh
        HEADMAN,             // Tù trưởng

        // === 2. Beach Biome Minions (Hải Tặc, Cua Sắt, Cá Nóc Biển) ===
        PIRATE_SAILOR,       // Thủy thủ hải tặc móc sắt
        ARMORED_CRAB,        // Cua bọc thép càng sắt
        POISON_PUFFERFISH,   // Cá nóc biển bắn gai độc

        // === 3. Frozen Biome Minions (Người Tuyết, Sói Băng, Bọ Tinh Thể) ===
        SNOW_APE,            // Người tuyết tuyết trắng ném cầu băng
        FROST_WOLF,          // Sói tuyết vĩnh cửu
        CRYSTAL_BEETLE,      // Bọ gai tinh thể băng

        // === 4. Halloween Biome Minions (Bí Ngô, Dơi Quỷ, Kỵ Sĩ Xương) ===
        PUMPKIN_HEAD,        // Quái đầu bí ngô ma quái
        SKELETON_WARRIOR,    // Kỵ sĩ xương nghĩa địa
        SHADOW_SPECTER,      // Hồn ma bóng tối

        // === 5. Hell Biome Minions (Quỷ Lửa, Slime Magma, Bọ Dung Nham) ===
        HELL_IMP,            // Quỷ lửa đinh ba địa ngục
        MAGMA_SLIME,         // Khối dung nham sống
        FIRE_BEETLE,         // Bọ cánh cứng hỏa ngục

        // Bosses
        GOLEM,
        SLIME_KING,
        NECROMANCER,
        VAMPIRE_LORD,
        SPIDER_QUEEN,
        PHANTOM_KNIGHT,
        VOID_CULTIST,
        SHADOW_ASSASSIN,
        GOBLIN_KING
    }

    public enum EnemyRole
    {
        MELEE_DPS,       // Lao vào áp sát, gây sát thương cận chiến cao
        RANGED_SNIPER,   // Giữ cự ly xa, bắn tỉa đường đạn chính xác
        CASTER_AOE,      // Niệm phép khu vực, gọi mưa sao băng/vòng độc
        SUMMONER,        // Triệu hồi quái nhỏ gây rối loạn
        TANK_SHIELD,     // Đỡ đòn, HP cao, tạo lá chắn che chắn đồng đội
        BUFFER_SUPPORT   // Tăng tốc độ/hồi phục/tăng công cho quái xung quanh
    }

    public enum WeaponKind
    {
        SWORD,
        BOW,
        STAFF,
        DAGGER,
        AXE,
        WAND,
        SPEAR,
        CROSSBOW,
        MACE,
        SCYTHE,
        TOME,
        HAMMER,
        WHIP,
        GREATSWORD
    }

    public enum EquipmentSlot
    {
        WEAPON,
        HEAD,
        CHEST,
        BOOTS,
        ACCESSORY,
        BAG,
        PET
    }

    public enum RoomType
    {
        NORMAL,
        ELITE,
        BOSS,
        TREASURE,
        SHOP,
        REST_SANCTUARY // Toa nghỉ ngơi đặc biệt giữa toa 5 và 6
    }

    public enum RuneType
    {
        RUBY,       // Damage / Strength
        SAPPHIRE,   // Attack Speed / Cooldown
        EMERALD,    // Max HP / Durability
        TOPAZ,      // Move Speed
        AMETHYST,   // Crit Chance
        OPAL,       // Life Steal
        DIAMOND,    // Projectiles
        OBSIDIAN    // Piercing
    }

    public enum PetType
    {
        BABY_DRAGON,
        GHOST_WISP,
        SKELETON_HOUND,
        GOLEM_CUB,
        PHOENIX_CHICK,
        SHADOW_CAT,
        VOID_RAVEN,
        FROST_WOLF,
        GOLDEN_SCARAB,
        IRON_GARGOYLE
    }

    public enum PetRole
    {
        BUFF_PLAYER,        // Hỗ trợ hồi phục / tăng chỉ số cho người chơi
        DEBUFF_ENEMY,       // Giảm giáp / làm chậm / suy yếu kẻ địch
        PROJECTILE_ATTACK   // Tự động bắn đường đạn phụ hỗ trợ tấn công
    }

    public enum StatusEffectType
    {
        NONE,
        BURN,
        POISON,
        FREEZE,
        STUN,
        BLEED,
        WEAKNESS
    }

    public enum ItemKind
    {
        WEAPON,
        GEAR,
        BAG,
        RUNE,
        PET,
        PET_FOOD,
        CRAFT_MATERIAL
    }

    public enum BiomeTheme
    {
        JUNGLE = 0,    // Rừng rậm
        BEACH = 1,     // Bãi biển
        FROZEN = 2,    // Băng giá
        HALLOWEEN = 3, // Halloween
        HELL = 4       // Địa ngục
    }
}
