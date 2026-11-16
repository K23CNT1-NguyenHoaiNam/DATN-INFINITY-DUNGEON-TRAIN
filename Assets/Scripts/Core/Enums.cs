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
        HAMMER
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
