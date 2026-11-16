using System.Collections.Generic;

namespace InfiniteDungeon.Core
{
    public static class GameConstants
    {
        // Grid & Room Dimensions
        public const int TILE_SIZE = 16;
        public const int ROOM_WIDTH = 24;
        public const int ROOM_HEIGHT = 36;

        // Player Base Configuration
        public const int BASE_PLAYER_HP = 100;
        public const float BASE_PLAYER_SPEED = 140f;
        public const float BASE_DAMAGE_MULTIPLIER = 1.0f;
        public const float BASE_ATTACK_SPEED_MULTIPLIER = 1.0f;
        public const float BASE_CRIT_CHANCE = 0.05f;
        public const float BASE_CRIT_MULTIPLIER = 1.5f;

        // Mechanics & Balances
        public const float HEALING_REDUCTION_FACTOR = 0.50f; // Hồi máu ở mọi nguồn giảm 50%
        public const float ENEMY_WAVE_DAMAGE_INCREMENT = 0.15f; // Sát thương quái tăng 15% mỗi đợt/toa
        public const float ITEM_FLOOR_DESPAWN_TIME = 100f; // Vật phẩm trên sàn tồn tại 100 giây
        public const int MAX_PET_FOOD_STACK = 10; // Đồ ăn pet stack tối đa 10
        public const int MAX_RUNE_STACK = 10; // Rune giống nhau stack tối đa 10
        public const int MAX_CRAFT_MATERIAL_STACK = 10; // Nguyên liệu rèn quái rơi stack tối đa 10
        public const int MAX_EQUIPPED_PETS = 3; // Tối đa 3 pet đồng thời

        // Weapon Durability by Rarity
        public static readonly Dictionary<Rarity, int> WEAPON_BASE_DURABILITY = new Dictionary<Rarity, int>
        {
            { Rarity.COMMON, 100 },
            { Rarity.UNCOMMON, 140 },
            { Rarity.RARE, 200 },
            { Rarity.EPIC, 280 },
            { Rarity.LEGENDARY, 400 }
        };

        // Equipment Durability by Rarity (Mũ, Giáp, Giày, Phụ kiện)
        public static readonly Dictionary<Rarity, int> GEAR_BASE_DURABILITY = new Dictionary<Rarity, int>
        {
            { Rarity.COMMON, 50 },
            { Rarity.UNCOMMON, 80 },
            { Rarity.RARE, 120 },
            { Rarity.EPIC, 170 },
            { Rarity.LEGENDARY, 240 }
        };

        // Maximum Rune Sockets by Rarity
        public static readonly Dictionary<Rarity, int> MAX_RUNE_SOCKETS = new Dictionary<Rarity, int>
        {
            { Rarity.COMMON, 1 },
            { Rarity.UNCOMMON, 2 },
            { Rarity.RARE, 3 },
            { Rarity.EPIC, 4 },
            { Rarity.LEGENDARY, 5 }
        };

        public static int GetMaxRuneSockets(Rarity rarity)
        {
            return MAX_RUNE_SOCKETS.TryGetValue(rarity, out int sockets) ? sockets : 1;
        }

        public static int GetGearBaseDurability(Rarity rarity)
        {
            return GEAR_BASE_DURABILITY.TryGetValue(rarity, out int dur) ? dur : 50;
        }

        public static int GetWeaponBaseDurability(Rarity rarity)
        {
            return WEAPON_BASE_DURABILITY.TryGetValue(rarity, out int dur) ? dur : 100;
        }
    }
}
