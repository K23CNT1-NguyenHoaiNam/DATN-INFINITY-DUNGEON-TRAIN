using System;
using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data.Database
{
    public enum RoomType
    {
        STANDARD,
        ELITE,
        BOSS,
        TREASURE,
        REST
    }

    public enum DecorationType
    {
        CRATE,            // Thùng gỗ có thể phá hủy
        BARREL,           // Thùng phuy có thể phá hủy
        POT,              // Bình gốm có thể phá hủy
        BARRICADE,        // Rào chắn gỗ có thể phá hủy
        PILLAR,           // Trụ đá kiên cố không thể phá hủy
        STEEL_BARRIER,    // Rào chắn thép không thể phá hủy
        SPIKE_BLOCK,      // Khối đá tảng không thể phá hủy
        WARNING_LIGHT     // Đèn báo hiệu tường
    }

    [Serializable]
    public struct DecorationSlot
    {
        public int x;
        public int y;
        public DecorationType type;

        public DecorationSlot(int x, int y, DecorationType type)
        {
            this.x = x;
            this.y = y;
            this.type = type;
        }
    }

    [Serializable]
    public class RoomTemplate
    {
        public string id;
        public string name;
        public RoomType type;
        public int width;
        public int height;
        public Vector2Int[] enemySlots;
        public DecorationSlot[] decorationSlots;
        public Vector2Int entryPoint;
        public Vector2Int exitPoint;
    }

    public static class RoomDatabase
    {
        // 1. Toa tiêu chuẩn A: Kho thùng gỗ tiếp tế
        public static readonly RoomTemplate Standard1 = new RoomTemplate
        {
            id = "carriage_standard_1",
            name = "Kho Tiếp Tế Cũ",
            type = RoomType.STANDARD,
            width = 16,
            height = 36,
            enemySlots = new Vector2Int[]
            {
                new Vector2Int(8, 25), new Vector2Int(5, 20),
                new Vector2Int(11, 20), new Vector2Int(8, 15),
                new Vector2Int(5, 10), new Vector2Int(11, 10)
            },
            decorationSlots = new DecorationSlot[]
            {
                new DecorationSlot(3, 28, DecorationType.CRATE),
                new DecorationSlot(12, 28, DecorationType.CRATE),
                new DecorationSlot(4, 16, DecorationType.BARREL),
                new DecorationSlot(11, 16, DecorationType.BARREL),
                new DecorationSlot(8, 22, DecorationType.POT)
            },
            entryPoint = new Vector2Int(8, 34),
            exitPoint = new Vector2Int(8, 0)
        };

        // 2. Toa tiêu chuẩn B: Trụ đá đôi kiên cố
        public static readonly RoomTemplate Standard2 = new RoomTemplate
        {
            id = "carriage_standard_2",
            name = "Sảnh Trụ Đá Đôi",
            type = RoomType.STANDARD,
            width = 16,
            height = 40,
            enemySlots = new Vector2Int[]
            {
                new Vector2Int(5, 30), new Vector2Int(11, 30),
                new Vector2Int(5, 22), new Vector2Int(11, 22),
                new Vector2Int(8, 14), new Vector2Int(8, 8)
            },
            decorationSlots = new DecorationSlot[]
            {
                new DecorationSlot(8, 26, DecorationType.PILLAR),
                new DecorationSlot(8, 16, DecorationType.PILLAR),
                new DecorationSlot(3, 22, DecorationType.CRATE),
                new DecorationSlot(12, 22, DecorationType.CRATE)
            },
            entryPoint = new Vector2Int(8, 38),
            exitPoint = new Vector2Int(8, 0)
        };

        // 3. Toa hành lang hẹp chiến thuật với hàng rào gỗ phá hủy được
        public static readonly RoomTemplate StandardNarrowCorridor = new RoomTemplate
        {
            id = "carriage_corridor",
            name = "Hành Lang Rào Chắn",
            type = RoomType.STANDARD,
            width = 15,
            height = 42,
            enemySlots = new Vector2Int[]
            {
                new Vector2Int(7, 30), new Vector2Int(5, 24), new Vector2Int(9, 24),
                new Vector2Int(7, 16), new Vector2Int(5, 10), new Vector2Int(9, 10)
            },
            decorationSlots = new DecorationSlot[]
            {
                new DecorationSlot(5, 28, DecorationType.BARRICADE),
                new DecorationSlot(9, 28, DecorationType.BARRICADE),
                new DecorationSlot(7, 20, DecorationType.BARRICADE),
                new DecorationSlot(3, 14, DecorationType.POT),
                new DecorationSlot(11, 14, DecorationType.POT),
                new DecorationSlot(7, 8, DecorationType.CRATE)
            },
            entryPoint = new Vector2Int(7, 40),
            exitPoint = new Vector2Int(7, 0)
        };

        // 4. Toa đại sảnh 4 cột đá cổ đan xen thùng phuy và bình gốm
        public static readonly RoomTemplate StandardPillarHall = new RoomTemplate
        {
            id = "carriage_pillar_hall",
            name = "Đại Sảnh Tứ Trụ",
            type = RoomType.STANDARD,
            width = 17,
            height = 40,
            enemySlots = new Vector2Int[]
            {
                new Vector2Int(8, 32), new Vector2Int(4, 25), new Vector2Int(12, 25),
                new Vector2Int(8, 18), new Vector2Int(4, 12), new Vector2Int(12, 12)
            },
            decorationSlots = new DecorationSlot[]
            {
                new DecorationSlot(4, 28, DecorationType.PILLAR),
                new DecorationSlot(12, 28, DecorationType.PILLAR),
                new DecorationSlot(4, 16, DecorationType.PILLAR),
                new DecorationSlot(12, 16, DecorationType.PILLAR),
                new DecorationSlot(8, 22, DecorationType.CRATE),
                new DecorationSlot(3, 22, DecorationType.POT),
                new DecorationSlot(13, 22, DecorationType.POT)
            },
            entryPoint = new Vector2Int(8, 38),
            exitPoint = new Vector2Int(8, 0)
        };

        // 5. Toa đấu trường chữ X với rào chắn thép không thể phá hủy
        public static readonly RoomTemplate StandardArena = new RoomTemplate
        {
            id = "carriage_arena",
            name = "Đấu Trường Thép Kiên Cố",
            type = RoomType.STANDARD,
            width = 17,
            height = 42,
            enemySlots = new Vector2Int[]
            {
                new Vector2Int(5, 30), new Vector2Int(11, 30),
                new Vector2Int(8, 22),
                new Vector2Int(5, 14), new Vector2Int(11, 14)
            },
            decorationSlots = new DecorationSlot[]
            {
                new DecorationSlot(5, 24, DecorationType.STEEL_BARRIER),
                new DecorationSlot(11, 24, DecorationType.STEEL_BARRIER),
                new DecorationSlot(8, 30, DecorationType.CRATE),
                new DecorationSlot(8, 12, DecorationType.CRATE),
                new DecorationSlot(3, 18, DecorationType.BARREL),
                new DecorationSlot(13, 18, DecorationType.BARREL)
            },
            entryPoint = new Vector2Int(8, 40),
            exitPoint = new Vector2Int(8, 0)
        };

        // 6. Toa tàn tích đổ nát
        public static readonly RoomTemplate StandardRuins = new RoomTemplate
        {
            id = "carriage_ruins",
            name = "Tàn Tích Đổ Nát",
            type = RoomType.STANDARD,
            width = 16,
            height = 38,
            enemySlots = new Vector2Int[]
            {
                new Vector2Int(8, 28), new Vector2Int(4, 20), new Vector2Int(12, 20),
                new Vector2Int(8, 12)
            },
            decorationSlots = new DecorationSlot[]
            {
                new DecorationSlot(5, 26, DecorationType.SPIKE_BLOCK),
                new DecorationSlot(11, 26, DecorationType.SPIKE_BLOCK),
                new DecorationSlot(8, 18, DecorationType.BARRICADE),
                new DecorationSlot(4, 14, DecorationType.POT),
                new DecorationSlot(12, 14, DecorationType.POT),
                new DecorationSlot(8, 8, DecorationType.CRATE)
            },
            entryPoint = new Vector2Int(8, 36),
            exitPoint = new Vector2Int(8, 0)
        };

        public static readonly RoomTemplate Elite = new RoomTemplate
        {
            id = "carriage_elite",
            name = "Toa Tinh Anh Nguy Hiểm",
            type = RoomType.ELITE,
            width = 16,
            height = 40,
            enemySlots = new Vector2Int[]
            {
                new Vector2Int(8, 25),
                new Vector2Int(4, 20), new Vector2Int(12, 20),
                new Vector2Int(4, 10), new Vector2Int(12, 10)
            },
            decorationSlots = new DecorationSlot[]
            {
                new DecorationSlot(2, 25, DecorationType.WARNING_LIGHT),
                new DecorationSlot(13, 25, DecorationType.WARNING_LIGHT),
                new DecorationSlot(2, 15, DecorationType.WARNING_LIGHT),
                new DecorationSlot(13, 15, DecorationType.WARNING_LIGHT),
                new DecorationSlot(5, 20, DecorationType.STEEL_BARRIER),
                new DecorationSlot(11, 20, DecorationType.STEEL_BARRIER),
                new DecorationSlot(8, 15, DecorationType.CRATE)
            },
            entryPoint = new Vector2Int(8, 38),
            exitPoint = new Vector2Int(8, 0)
        };

        public static readonly RoomTemplate Boss = new RoomTemplate
        {
            id = "carriage_boss",
            name = "Đại Sảnh Trùm Cuối (Boss Arena)",
            type = RoomType.BOSS,
            width = 18,
            height = 44,
            enemySlots = new Vector2Int[]
            {
                new Vector2Int(9, 15)
            },
            decorationSlots = new DecorationSlot[]
            {
                new DecorationSlot(3, 22, DecorationType.PILLAR),
                new DecorationSlot(14, 22, DecorationType.PILLAR),
                new DecorationSlot(3, 12, DecorationType.PILLAR),
                new DecorationSlot(14, 12, DecorationType.PILLAR),
                new DecorationSlot(2, 32, DecorationType.CRATE),
                new DecorationSlot(15, 32, DecorationType.CRATE),
                new DecorationSlot(2, 6, DecorationType.CRATE),
                new DecorationSlot(15, 6, DecorationType.CRATE)
            },
            entryPoint = new Vector2Int(9, 42),
            exitPoint = new Vector2Int(9, 0)
        };

        public static readonly RoomTemplate RestRoom = new RoomTemplate
        {
            id = "carriage_rest",
            name = "Toa Nghỉ Dưỡng An Toàn (Safe Haven)",
            type = RoomType.REST,
            width = 18,
            height = 36,
            enemySlots = new Vector2Int[0], // Hoàn toàn an toàn, 0 quái vật!
            decorationSlots = new DecorationSlot[]
            {
                new DecorationSlot(2, 30, DecorationType.POT),
                new DecorationSlot(2, 28, DecorationType.POT),
                new DecorationSlot(15, 30, DecorationType.POT),
                new DecorationSlot(15, 28, DecorationType.POT),
                new DecorationSlot(2, 12, DecorationType.POT),
                new DecorationSlot(15, 12, DecorationType.POT),
                new DecorationSlot(2, 10, DecorationType.POT),
                new DecorationSlot(15, 10, DecorationType.POT),
                new DecorationSlot(2, 20, DecorationType.PILLAR),
                new DecorationSlot(15, 20, DecorationType.PILLAR)
            },
            entryPoint = new Vector2Int(9, 34),
            exitPoint = new Vector2Int(9, 0)
        };

        public static RoomTemplate SelectRoomTemplate(int carriage, System.Random rng = null)
        {
            if (rng == null) rng = new System.Random();

            if (carriage % BalancingDatabase.BOSS_INTERVAL == 0)
            {
                return Boss;
            }

            var diff = BalancingDatabase.GetDifficultyForCarriage(carriage);
            if (rng.NextDouble() < diff.eliteChance && carriage >= 3)
            {
                return Elite;
            }

            RoomTemplate[] standardPool = {
                Standard1, Standard2, StandardNarrowCorridor,
                StandardPillarHall, StandardArena, StandardRuins
            };

            return standardPool[rng.Next(0, standardPool.Length)];
        }
    }
}
