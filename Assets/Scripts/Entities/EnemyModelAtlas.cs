using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Entities
{
    public enum EnemyAnimState
    {
        Idle,
        Chase,
        Attack,
        Death
    }

    public struct EnemyModelSet
    {
        public Sprite idle;
        public Sprite chase;
        public Sprite attack;
        public Sprite death;
    }

    /// <summary>
    /// Động cơ Pixel-Art Soul Knight / Dead Cells thế hệ mới:
    /// - Quái thường: 64x64 (ppu=32), đầu chibi biểu cảm, giáp vát cạnh, chân phẳng, vũ khí cong sắc.
    /// - Boss Độc Bản: 96x96 (ppu=24), hình khối đồ sộ, cánh màng, lưỡi hái cong, khiên kiếm chạm khắc.
    /// - Tách biệt TUYỆT ĐỐI theo cờ isBoss.
    /// </summary>
    public static class EnemyModelAtlas
    {
        private static readonly Dictionary<string, EnemyModelSet> Cache = new Dictionary<string, EnemyModelSet>();
        private static readonly Color InkDark = ColorRamp.Hex(0x0D0916);

        public static EnemyModelSet GetModelSet(EnemyType type, bool isBoss, BiomeTheme biome)
        {
            string key = isBoss
                ? (type == EnemyType.GOLEM ? $"B96v2_{type}_{biome}" : $"B96v2_{type}")
                : $"M64v2_{type}";

            if (Cache.TryGetValue(key, out var set) && set.idle != null) return set;

            set = new EnemyModelSet
            {
                idle = isBoss ? BuildBoss96(type, biome, EnemyAnimState.Idle) : BuildMob64(type, EnemyAnimState.Idle),
                chase = isBoss ? BuildBoss96(type, biome, EnemyAnimState.Chase) : BuildMob64(type, EnemyAnimState.Chase),
                attack = isBoss ? BuildBoss96(type, biome, EnemyAnimState.Attack) : BuildMob64(type, EnemyAnimState.Attack),
                death = isBoss ? BuildBoss96(type, biome, EnemyAnimState.Death) : BuildMob64(type, EnemyAnimState.Death)
            };
            Cache[key] = set;
            return set;
        }

        public static EnemyModelSet GetModelSet(EnemyType type, BiomeTheme biome)
            => GetModelSet(type, IsBossType(type), biome);

        public static bool IsBossType(EnemyType t)
        {
            return t == EnemyType.GOLEM || t == EnemyType.SLIME_KING || t == EnemyType.NECROMANCER ||
                   t == EnemyType.VAMPIRE_LORD || t == EnemyType.SPIDER_QUEEN || t == EnemyType.PHANTOM_KNIGHT ||
                   t == EnemyType.GOBLIN_KING;
        }

        private static Sprite BuildMob64(EnemyType type, EnemyAnimState state)
        {
            var c = new PixelArtCanvas(64, 64);
            if (state == EnemyAnimState.Death)
            {
                DrawMobDeath64(c, type);
                c.FinalizeOutline(InkDark, true);
                return c.ToSprite(32f);
            }

            int stride = state == EnemyAnimState.Chase ? 2 : 0;
            int atk = state == EnemyAnimState.Attack ? 1 : 0;

            switch (type)
            {
                case EnemyType.JUNGLE_TRIBESMAN: DrawTribesman64(c, new ColorRamp(0x6B3A18, 0xB46328, 0xDF8C4A, 0xF5B77E), new ColorRamp(0x0E7490, 0x06B6D4, 0x67E8F9, 0xCFFAFE), new ColorRamp(0x14532D, 0x16A34A, 0x4ADE80, 0xBBF7D0), 0, stride, atk); break;
                case EnemyType.SHAMAN:           DrawTribesman64(c, new ColorRamp(0x166534, 0x22C55E, 0x4ADE80, 0xBBF7D0), new ColorRamp(0x7F1D1D, 0xDC2626, 0xF87171, 0xFECACA), new ColorRamp(0x9A3412, 0xF97316, 0xFDBA74, 0xFEF08A), 1, stride, atk); break;
                case EnemyType.HEADMAN:          DrawTribesman64(c, new ColorRamp(0x7C2D12, 0xC2410C, 0xFB923C, 0xFED7AA), new ColorRamp(0x1E3A8A, 0x0284C7, 0x38BDF8, 0xE0F2FE), new ColorRamp(0x581C87, 0x9333EA, 0xC084FC, 0xF3E8FF), 2, stride, atk); break;
                case EnemyType.DIRE_WOLF:        DrawBeast64(c, new ColorRamp(0x3E2723, 0x6D4C41, 0x8D6E63, 0xBCAAA4), new ColorRamp(0x7C2D12, 0xC2410C, 0xF59E0B, 0xFDE047), ColorRamp.Hex(0xFACC15), false, stride, atk); break;
                case EnemyType.FROST_WOLF:       DrawBeast64(c, new ColorRamp(0x334155, 0x64748B, 0xCBD5E1, 0xF8FAFC), new ColorRamp(0x0369A1, 0x38BDF8, 0xBAE6FD, 0xFFFFFF), ColorRamp.Hex(0x38BDF8), true, stride, atk); break;
                case EnemyType.SNOW_APE:         DrawSnowApe64(c, stride, atk); break;
                case EnemyType.CRYSTAL_BEETLE:   DrawBeetle64(c, new ColorRamp(0x1E1B4B, 0x334155, 0x475569, 0x94A3B8), new ColorRamp(0x0369A1, 0x0EA5E9, 0x7DD3FC, 0xFFFFFF), true, stride, atk); break;
                case EnemyType.DART_BEETLE:      DrawBeetle64(c, new ColorRamp(0x052E16, 0x15803D, 0x22C55E, 0x86EFAC), new ColorRamp(0x365314, 0x84CC16, 0xD9F99D, 0xFFFFFF), false, stride, atk); break;
                case EnemyType.FIRE_BEETLE:      DrawBeetle64(c, new ColorRamp(0x450A0A, 0x991B1B, 0xDC2626, 0xFCA5A5), new ColorRamp(0x9A3412, 0xF97316, 0xFACC15, 0xFEF9C3), true, stride, atk); break;
                case EnemyType.CRAWLER:          DrawSpider64(c, new ColorRamp(0x2E1065, 0x581C87, 0x9333EA, 0xD8B4FE), ColorRamp.Hex(0xEF4444), stride, atk); break;
                case EnemyType.TOXIC_LIZARD:     DrawLizard64(c, stride, atk); break;
                case EnemyType.GUARD:            DrawKnight64(c, new ColorRamp(0x334155, 0x64748B, 0xCBD5E1, 0xF8FAFC), new ColorRamp(0x7F1D1D, 0xDC2626, 0xF87171, 0xFECACA), true, false, stride, atk); break;
                case EnemyType.PHANTOM_KNIGHT:   DrawKnight64(c, new ColorRamp(0x1E3A8A, 0x0284C7, 0x7DD3FC, 0xE0F2FE), new ColorRamp(0x312E81, 0x6366F1, 0xA5B4FC, 0xFFFFFF), true, false, stride, atk); break;
                case EnemyType.SKELETON_WARRIOR: DrawKnight64(c, new ColorRamp(0x475569, 0x94A3B8, 0xE2E8F0, 0xFFFFFF), new ColorRamp(0x1E293B, 0x475569, 0x94A3B8, 0xE2E8F0), false, true, stride, atk); break;
                case EnemyType.CHARGER:          DrawCharger64(c, stride, atk); break;
                case EnemyType.ARCHER:           DrawArcher64(c, stride, atk); break;
                case EnemyType.BONE_MAGE:        DrawCultistMob64(c, new ColorRamp(0x2E1065, 0x6B21A8, 0xA855F7, 0xE9D5FF), new ColorRamp(0x9D174D, 0xEC4899, 0xF9A8D4, 0xFFFFFF), false, stride, atk); break;
                case EnemyType.VOID_CULTIST:     DrawCultistMob64(c, new ColorRamp(0x450A0A, 0x991B1B, 0xDC2626, 0xFCA5A5), new ColorRamp(0x9A3412, 0xF97316, 0xFACC15, 0xFEF08A), true, stride, atk); break;
                case EnemyType.PIRATE_SAILOR:    DrawPirate64(c, stride, atk); break;
                case EnemyType.ARMORED_CRAB:     DrawCrab64(c, stride, atk); break;
                case EnemyType.POISON_PUFFERFISH:DrawPuffer64(c, stride, atk); break;
                case EnemyType.WISP:             DrawWisp64(c, new ColorRamp(0x0369A1, 0x0EA5E9, 0x67E8F9, 0xFFFFFF), stride, atk); break;
                case EnemyType.SHADOW_SPECTER:   DrawSpecter64(c, stride, atk); break;
                case EnemyType.PUMPKIN_HEAD:     DrawPumpkin64(c, stride, atk); break;
                case EnemyType.BAT_SWARM:        DrawBat64(c, stride, atk); break;
                case EnemyType.SLIME_SPLITTER:   DrawSlime64(c, new ColorRamp(0x14532D, 0x16A34A, 0x4ADE80, 0xDCFCE7), ColorRamp.Hex(0x166534), false, stride, atk); break;
                case EnemyType.MAGMA_SLIME:      DrawSlime64(c, new ColorRamp(0x7F1D1D, 0xDC2626, 0xF97316, 0xFEF08A), ColorRamp.Hex(0xFEF08A), true, stride, atk); break;
                case EnemyType.JUNGLE_GOLEM:     DrawGolemMob64(c, new ColorRamp(0x2E342B, 0x4E5847, 0x728067, 0xA3B198), new ColorRamp(0x14532D, 0x22C55E, 0x4ADE80, 0xBBF7D0), true, stride, atk); break;
                case EnemyType.BARRICADE_GOLEM:  DrawGolemMob64(c, new ColorRamp(0x2D0F12, 0x5E1F1E, 0x8E3129, 0xC45340), new ColorRamp(0xB91C1C, 0xF97316, 0xFACC15, 0xFFFFFF), false, stride, atk); break;
                case EnemyType.MINI_GOLEM:       DrawGolemMob64(c, new ColorRamp(0x334155, 0x64748B, 0x94A3B8, 0xCBD5E1), new ColorRamp(0xD97706, 0xF59E0B, 0xFDE047, 0xFFFFFF), false, stride, atk); break;
                case EnemyType.HELL_IMP:         DrawImp64(c, stride, atk); break;
                default:                         DrawSpider64(c, new ColorRamp(0x334155, 0x64748B, 0x94A3B8, 0xCBD5E1), ColorRamp.Hex(0xF43F5E), stride, atk); break;
            }

            c.FinalizeOutline(InkDark, true);
            return c.ToSprite(32f);
        }

        private static Sprite BuildBoss96(EnemyType type, BiomeTheme biome, EnemyAnimState state)
        {
            var c = new PixelArtCanvas(96, 96);
            if (state == EnemyAnimState.Death)
            {
                DrawBossDeath96(c, type);
                c.FinalizeOutline(InkDark, true);
                return c.ToSprite(24f);
            }

            int dy = state == EnemyAnimState.Chase ? 3 : 0;
            int atk = state == EnemyAnimState.Attack ? 1 : 0;

            switch (type)
            {
                case EnemyType.GOLEM:           DrawBossColossus96(c, biome, dy, atk); break;
                case EnemyType.SLIME_KING:      DrawBossGrandSlime96(c, dy, atk); break;
                case EnemyType.NECROMANCER:     DrawBossDeath96(c, dy, atk); break;
                case EnemyType.VAMPIRE_LORD:    DrawBossVampire96(c, dy, atk); break;
                case EnemyType.SPIDER_QUEEN:    DrawBossConjunctivius96(c, dy, atk); break;
                case EnemyType.PHANTOM_KNIGHT:  DrawBossGrandKnight96(c, dy, atk); break;
                case EnemyType.VOID_CULTIST:    DrawBossAnubis96(c, dy, atk); break;
                case EnemyType.SHADOW_ASSASSIN: DrawBossDualBlade96(c, dy, atk); break;
                case EnemyType.GOBLIN_KING:     DrawBossGoblinChief96(c, dy, atk); break;
                default:                        DrawBossColossus96(c, biome, dy, atk); break;
            }

            c.FinalizeOutline(InkDark, true);
            return c.ToSprite(24f);
        }

        // =====================================================================
        // MOBS 64x64 (Ngôn ngữ Soul Knight: chân phẳng, giáp vát, mắt biểu cảm)
        // =====================================================================
        private static void DrawTribesman64(PixelArtCanvas c, ColorRamp skin, ColorRamp paint, ColorRamp feather, int mode, int stride, int atk)
        {
            var leather = new ColorRamp(0x2D160B, 0x5C3317, 0x854D27, 0xA16207);
            var wood = new ColorRamp(0x451A03, 0x78350F, 0xB45309, 0xD97706);
            c.DrawChibiFeet(32, 8, 6, 6, 6, leather, stride, 1);
            c.FillBevelBox(32, 19 + stride, 10, 7, 3, mode > 0 ? new ColorRamp(0x1E293B, 0x334155, 0x475569, 0x64748B) : leather, 2);
            // Đầu mặt nạ gỗ góc cạnh kiểu Forest Soul Knight
            c.FillBevelBox(32, 36 + stride, 12, 11, 4, skin, 3);
            c.FillRectShaded(29, 27 + stride, 35, 46 + stride, paint, 4);
            c.DrawExpressiveEye(24, 34 + stride, 4, 3, 1, ColorRamp.Hex(0xFEF08A), InkDark);
            c.DrawExpressiveEye(36, 34 + stride, 4, 3, -1, ColorRamp.Hex(0xFEF08A), InkDark);
            // Búi lông chim
            c.DrawCrystalSpike(24, 46 + stride, 17, 56 + stride, 3.0f, feather, 5);
            c.DrawCrystalSpike(32, 47 + stride, 32, 59 + stride, 3.4f, feather, 5);
            c.DrawCrystalSpike(40, 46 + stride, 47, 56 + stride, 3.0f, feather, 5);
            // Giáo / trượng xương
            int ay = atk * 6;
            c.DrawCapsule(46, 12 + ay, 53, 45 + ay, 1.6f, 1.4f, wood, 6);
            if (mode == 0)
                c.DrawCrystalSpike(53, 43 + ay, 55, 55 + ay, 3.0f, new ColorRamp(0x64748B, 0xCBD5E1, 0xFFFFFF, 0xFFFFFF), 7);
            else
                c.FillEllipseShaded(53, 46 + ay, 5, 5, feather, 7, true);
        }

        private static void DrawBeast64(PixelArtCanvas c, ColorRamp fur, ColorRamp mane, Color eyeCol, bool frost, int stride, int atk)
        {
            // 4 chân lợn lòi / sói rừng thon nhọn góc cạnh (không phải xúc xích!)
            int[] lx = { 16 - stride, 24 + stride, 38 - stride, 46 + stride };
            foreach (int x in lx) c.FillBevelBox(x, 12, 2.5f, 4.5f, 1, fur, 1);
            c.FillBevelBox(29, 24 + stride, 16, 10, 5, fur, 2);
            for (int i = 0; i < 4; i++) c.DrawCrystalSpike(16 + i * 7, 31 + stride, 13 + i * 7, 42 + stride, 3.4f, mane, 3);
            // Đầu dữ + tai nhọn + nanh cong lên
            c.FillBevelBox(43, 29 + stride, 10, 8, 3, fur, 4);
            c.DrawCrystalSpike(37, 36 + stride, 34, 47 + stride, 2.8f, fur, 5);
            c.DrawCrystalSpike(45, 36 + stride, 48, 47 + stride, 2.8f, fur, 5);
            c.DrawExpressiveEye(42, 29 + stride, 4, 3, -1, eyeCol, InkDark);
            var ivory = new ColorRamp(0x94A3B8, 0xE2E8F0, 0xFFFFFF, 0xFFFFFF);
            c.DrawQuadraticBlade(new Vector2(47, 22 + stride), new Vector2(54, 21 + stride), new Vector2(56 + atk * 3, 29 + stride), 2.0f, 0.4f, ivory, 6, 14);
            if (frost) c.ApplySurfaceTexture(2, ColorRamp.Hex(0x0369A1), Color.white, 15);
        }

        private static void DrawSnowApe64(PixelArtCanvas c, int stride, int atk)
        {
            // Tham khảo King Snow Ape Soul Knight: thân rộng vát góc, 2 tay khổng lồ tì đất, mặt xanh lam phẳng!
            var white = new ColorRamp(0x64748B, 0xCBD5E1, 0xF1F5F9, 0xFFFFFF);
            var face = new ColorRamp(0x1E3A8A, 0x1D4ED8, 0x3B82F6, 0x60A5FA);
            c.DrawChibiFeet(32, 8, 8, 7, 5, white, stride, 1);
            c.FillBevelBox(32, 23 + stride, 15, 12, 5, white, 2);
            // Đôi tay tì đất góc cạnh (bên trái + bên phải)
            c.FillBevelBox(12, 18 + stride + atk * 7, 5, 11, 2, white, 3);
            c.FillBevelBox(52, 18 + stride + atk * 7, 5, 11, 2, white, 3);
            // Đầu bờm tuyết xù
            c.FillBevelBox(32, 39 + stride, 12, 10, 4, white, 4);
            c.DrawCrystalSpike(24, 46 + stride, 21, 56 + stride, 3.2f, white, 4);
            c.DrawCrystalSpike(32, 47 + stride, 32, 58 + stride, 3.6f, white, 4);
            c.DrawCrystalSpike(40, 46 + stride, 43, 56 + stride, 3.2f, white, 4);
            c.FillBevelBox(32, 36 + stride, 8, 5, 2, face, 5);
            c.DrawExpressiveEye(26, 36 + stride, 3, 2, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(35, 36 + stride, 3, 2, -1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawCrystalSpike(32, 42 + stride, 32, 49 + stride, 2.5f, new ColorRamp(0xB45309, 0xF59E0B, 0xFEF08A, 0xFFFFFF), 6);
        }

        private static void DrawBeetle64(PixelArtCanvas c, ColorRamp body, ColorRamp spikes, bool hasCrystals, int stride, int atk)
        {
            for (int k = 0; k < 3; k++)
            {
                float y = 15 + k * 7 + stride;
                c.DrawCapsule(21, y, 11, y + 3, 2.0f, 1.4f, body, 1);
                c.DrawCapsule(11, y + 3, 7, y - 4, 1.4f, 0.8f, body, 1);
                c.DrawCapsule(43, y, 53, y + 3, 2.0f, 1.4f, body, 1);
                c.DrawCapsule(53, y + 3, 57, y - 4, 1.4f, 0.8f, body, 1);
            }
            c.FillBevelBox(32, 23 + stride, 14, 11, 5, body, 2);
            if (hasCrystals)
            {
                c.DrawCrystalSpike(20, 31 + stride, 11, 50 + stride, 4.2f, spikes, 3);
                c.DrawCrystalSpike(29, 33 + stride, 28, 56 + stride, 4.8f, spikes, 3);
                c.DrawCrystalSpike(38, 32 + stride, 45, 52 + stride, 4.5f, spikes, 3);
                c.DrawCrystalSpike(44, 28 + stride, 55, 43 + stride, 3.8f, spikes, 3);
            }
            else
                c.FillEllipseShaded(32, 27 + stride, 10, 7, spikes, 3, true);
            c.DrawExpressiveEye(24, 17 + stride, 3, 3, 1, spikes.spec, InkDark);
            c.DrawExpressiveEye(37, 17 + stride, 3, 3, -1, spikes.spec, InkDark);
            if (atk > 0) c.DrawCrystalSpike(32, 12, 32, 4, 2.6f, spikes, 5);
        }

        private static void DrawSpider64(PixelArtCanvas c, ColorRamp body, Color eye, int stride, int atk)
        {
            for (int k = 0; k < 4; k++)
            {
                float sy = 16 + k * 7 + (k % 2 == 0 ? stride : -stride);
                c.DrawCapsule(22, sy, 11, sy + 5, 2.0f, 1.5f, body, 1);
                c.DrawCapsule(11, sy + 5, 6, sy - 4, 1.5f, 0.9f, body, 1);
                c.DrawCapsule(42, sy, 53, sy + 5, 2.0f, 1.5f, body, 1);
                c.DrawCapsule(53, sy + 5, 58, sy - 4, 1.5f, 0.9f, body, 1);
            }
            c.FillEllipseShaded(32, 34 + stride, 13, 11, body, 2, true);
            c.FillBevelBox(32, 22 + stride, 9, 6, 3, body, 3);
            c.DrawExpressiveEye(26, 20 + stride, 3, 2, 1, eye, InkDark);
            c.DrawExpressiveEye(35, 20 + stride, 3, 2, -1, eye, InkDark);
            if (atk > 0) { c.DrawCrystalSpike(28, 15, 27, 8, 2.0f, new ColorRamp(0xCBD5E1, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF), 4); c.DrawCrystalSpike(36, 15, 37, 8, 2.0f, new ColorRamp(0xCBD5E1, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF), 4); }
        }

        private static void DrawLizard64(PixelArtCanvas c, int stride, int atk)
        {
            var scales = new ColorRamp(0x14532D, 0x16A34A, 0x4ADE80, 0xBBF7D0);
            var spine = new ColorRamp(0x3F6212, 0x84CC16, 0xBEF264, 0xFFFFFF);
            c.DrawChibiFeet(32, 8, 7, 5, 5, scales, stride, 1);
            c.DrawQuadraticBlade(new Vector2(22, 16), new Vector2(12, 14), new Vector2(7, 22), 3.2f, 0.8f, scales, 1, 12);
            c.FillBevelBox(32, 23 + stride, 11, 10, 4, scales, 2);
            c.FillBevelBox(34, 37 + stride, 11, 8, 3, scales, 3);
            for (int i = 0; i < 4; i++) c.DrawCrystalSpike(25, 24 + i * 6 + stride, 16, 29 + i * 6 + stride, 2.6f, spine, 4);
            c.DrawExpressiveEye(29, 36 + stride, 3, 3, 1, ColorRamp.Hex(0xFACC15), InkDark);
            c.DrawExpressiveEye(38, 36 + stride, 3, 3, -1, ColorRamp.Hex(0xFACC15), InkDark);
            if (atk > 0) c.FillEllipseShaded(46, 35, 4, 3, spine, 5, true);
        }

        private static void DrawKnight64(PixelArtCanvas c, ColorRamp steel, ColorRamp plume, bool hasShield, bool skull, int stride, int atk)
        {
            var dk = new ColorRamp(0x0F172A, 0x1E293B, 0x334155, 0x475569);
            c.DrawChibiFeet(32, 8, 6, 6, 5, dk, stride, 1);
            c.FillBevelBox(32, 22 + stride, 11, 8, 3, steel, 2);
            // Mũ giáp sắt Soul Knight vát cạnh + lưới khe thở dọc
            c.FillBevelBox(32, 38 + stride, 12, 10, 4, skull ? new ColorRamp(0x64748B, 0xCBD5E1, 0xF8FAFC, 0xFFFFFF) : steel, 3);
            c.DrawQuadraticBlade(new Vector2(32, 48 + stride), new Vector2(28, 57 + stride), new Vector2(19, 55 + stride), 4.5f, 1.5f, plume, 4, 14);
            c.FillRectShaded(25, 32 + stride, 39, 37 + stride, dk, 5);
            c.DrawExpressiveEye(26, 33 + stride, 3, 3, 1, ColorRamp.Hex(0xEF4444), Color.clear);
            c.DrawExpressiveEye(35, 33 + stride, 3, 3, -1, ColorRamp.Hex(0xEF4444), Color.clear);
            if (hasShield)
            {
                c.FillBevelBox(14, 24 + stride, 6, 9, 2, steel, 6);
                c.FillRectShaded(11, 18 + stride, 17, 30 + stride, plume, 6);
            }
            // Kiếm bản vát có chắn kiếm
            int ay = atk * 6;
            c.DrawQuadraticBlade(new Vector2(46, 17 + ay), new Vector2(51, 31 + ay), new Vector2(55, 47 + ay), 2.8f, 1.2f, new ColorRamp(0x64748B, 0xCBD5E1, 0xFFFFFF, 0xFFFFFF), 7, 14);
            c.FillRectShaded(42, 16 + ay, 51, 19 + ay, new ColorRamp(0x92400E, 0xF59E0B, 0xFDE047, 0xFFFFFF), 7);
        }

        private static void DrawCharger64(PixelArtCanvas c, int stride, int atk)
        {
            var armor = new ColorRamp(0x1E293B, 0x475569, 0x64748B, 0xCBD5E1);
            var horn = new ColorRamp(0x92400E, 0xD97706, 0xFACC15, 0xFEF08A);
            c.DrawChibiFeet(32, 8, 8, 7, 6, armor, stride, 1);
            c.FillBevelBox(32, 24 + stride, 16, 12, 5, armor, 2);
            c.FillBevelBox(32, 39 + stride, 12, 9, 4, armor, 3);
            c.DrawQuadraticBlade(new Vector2(21, 41 + stride), new Vector2(11, 43 + stride), new Vector2(10, 56 + stride), 3.8f, 0.9f, horn, 4, 14);
            c.DrawQuadraticBlade(new Vector2(43, 41 + stride), new Vector2(53, 43 + stride), new Vector2(54, 56 + stride), 3.8f, 0.9f, horn, 4, 14);
            c.DrawExpressiveEye(25, 36 + stride, 3, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(36, 36 + stride, 3, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            if (atk > 0) c.FillBevelBox(32, 19, 10, 3, 1, horn, 5);
        }

        private static void DrawArcher64(PixelArtCanvas c, int stride, int atk)
        {
            var hood = new ColorRamp(0x1E293B, 0x334155, 0x475569, 0x64748B);
            var skull = new ColorRamp(0x94A3B8, 0xCBD5E1, 0xF1F5F9, 0xFFFFFF);
            c.DrawChibiFeet(32, 8, 5, 5, 5, hood, stride, 1);
            c.FillPoly(new[] { new Vector2(20, 12), new Vector2(44, 12), new Vector2(39, 32 + stride), new Vector2(25, 32 + stride) }, hood, 1);
            c.FillBevelBox(32, 37 + stride, 10, 9, 3, skull, 2);
            c.FillPoly(new[] { new Vector2(20, 39 + stride), new Vector2(32, 54 + stride), new Vector2(44, 39 + stride), new Vector2(39, 44 + stride), new Vector2(25, 44 + stride) }, hood, 3);
            c.DrawExpressiveEye(26, 35 + stride, 3, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(35, 35 + stride, 3, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            var wood = new ColorRamp(0x451A03, 0x78350F, 0xB45309, 0xF59E0B);
            c.DrawQuadraticBlade(new Vector2(46, 15 + stride), new Vector2(56, 26 + stride), new Vector2(46, 39 + stride), 1.8f, 1.8f, wood, 5, 16);
            c.DrawCapsule(46, 15 + stride, 46, 39 + stride, 0.5f, 0.5f, skull, 5); // dây cung
            if (atk > 0) c.DrawCapsule(40, 27 + stride, 58, 27 + stride, 1.1f, 0.6f, skull, 6);
        }

        private static void DrawCultistMob64(PixelArtCanvas c, ColorRamp cloak, ColorRamp magic, bool emberCenser, int stride, int atk)
        {
            c.FillPoly(new[] { new Vector2(18, 9), new Vector2(46, 9), new Vector2(41, 35 + stride), new Vector2(23, 35 + stride) }, cloak, 1);
            c.FillPoly(new[] { new Vector2(19, 35 + stride), new Vector2(32, 55 + stride), new Vector2(45, 35 + stride) }, cloak, 2);
            c.FillBevelBox(32, 36 + stride, 8, 6, 3, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 3);
            c.DrawExpressiveEye(27, 34 + stride, 2, 4, 1, magic.midHi, Color.clear);
            c.DrawExpressiveEye(35, 34 + stride, 2, 4, -1, magic.midHi, Color.clear);
            int ay = atk * 5;
            c.DrawCapsule(46, 13 + stride, 50, 38 + stride + ay, 1.6f, 1.4f, new ColorRamp(0x451A03, 0x78350F, 0xB45309, 0xD97706), 4);
            if (emberCenser)
                c.FillEllipseShaded(51, 30 + ay, 5, 6, magic, 5, true);
            else
                c.DrawCrystalSpike(50, 36 + stride + ay, 52, 50 + stride + ay, 4.2f, magic, 5);
        }

        private static void DrawPirate64(PixelArtCanvas c, int stride, int atk)
        {
            var pants = new ColorRamp(0x1E293B, 0x334155, 0x475569, 0x64748B);
            var shirt = new ColorRamp(0x1E3A8A, 0x1D4ED8, 0x3B82F6, 0x93C5FD);
            var bandana = new ColorRamp(0x7F1D1D, 0xDC2626, 0xEF4444, 0xFCA5A5);
            var skin = new ColorRamp(0xB45309, 0xF59E0B, 0xFDBA74, 0xFED7AA);
            c.DrawChibiFeet(32, 8, 6, 6, 5, pants, stride, 1);
            c.FillBevelBox(32, 22 + stride, 11, 7, 3, shirt, 2);
            c.FillBevelBox(32, 36 + stride, 11, 9, 4, skin, 3);
            c.FillBevelBox(32, 43 + stride, 12, 4, 2, bandana, 4);
            c.DrawExpressiveEye(26, 35 + stride, 3, 3, 1, Color.black, InkDark);
            c.FillBevelBox(37, 36 + stride, 3, 3, 1, pants, 5);
            c.DrawQuadraticBlade(new Vector2(44, 19 + stride + atk * 4), new Vector2(53, 25 + stride + atk * 4), new Vector2(56, 38 + stride + atk * 4), 2.5f, 0.8f, new ColorRamp(0x64748B, 0xCBD5E1, 0xFFFFFF, 0xFFFFFF), 6, 14);
        }

        private static void DrawCrab64(PixelArtCanvas c, int stride, int atk)
        {
            var shell = new ColorRamp(0x7F1D1D, 0xDC2626, 0xF97316, 0xFDBA74);
            var claw = new ColorRamp(0x334155, 0x64748B, 0xCBD5E1, 0xFFFFFF);
            for (int k = 0; k < 3; k++)
            {
                c.DrawCapsule(20, 14 + k * 4, 9, 10 + k * 4 + stride, 2.0f, 1.1f, shell, 1);
                c.DrawCapsule(44, 14 + k * 4, 55, 10 + k * 4 + stride, 2.0f, 1.1f, shell, 1);
            }
            c.FillBevelBox(32, 24 + stride, 16, 10, 5, shell, 2);
            c.FillBevelBox(12, 33 + stride + atk * 5, 6, 5, 2, claw, 3);
            c.FillBevelBox(52, 33 + stride + atk * 5, 6, 5, 2, claw, 3);
            c.DrawExpressiveEye(25, 31 + stride, 3, 3, 1, ColorRamp.Hex(0xFACC15), InkDark);
            c.DrawExpressiveEye(36, 31 + stride, 3, 3, -1, ColorRamp.Hex(0xFACC15), InkDark);
        }

        private static void DrawPuffer64(PixelArtCanvas c, int stride, int atk)
        {
            var body = new ColorRamp(0x0369A1, 0x0EA5E9, 0x7DD3FC, 0xFFFFFF);
            var spine = new ColorRamp(0x365314, 0x65A30D, 0xBEF264, 0xFFFFFF);
            float r = 13 + atk * 2;
            for (int a = 0; a < 360; a += 45)
            {
                float rad = a * Mathf.Deg2Rad;
                c.DrawCrystalSpike(32 + Mathf.Cos(rad) * (r - 2), 28 + stride + Mathf.Sin(rad) * (r - 2),
                                   32 + Mathf.Cos(rad) * (r + 8), 28 + stride + Mathf.Sin(rad) * (r + 8), 2.8f, spine, 1);
            }
            c.FillEllipseShaded(32, 28 + stride, r, r - 1, body, 2, true);
            c.DrawExpressiveEye(25, 28 + stride, 3, 3, 1, ColorRamp.Hex(0xFEF08A), InkDark);
            c.DrawExpressiveEye(36, 28 + stride, 3, 3, -1, ColorRamp.Hex(0xFEF08A), InkDark);
        }

        private static void DrawWisp64(PixelArtCanvas c, ColorRamp fire, int stride, int atk)
        {
            c.DrawCrystalSpike(32, 22 + stride, 32, 54 + stride, 13f, fire, 1);
            c.FillEllipseShaded(32, 28 + stride, 12 + atk * 2, 12 + atk * 2, fire, 2, true);
            c.DrawExpressiveEye(26, 28 + stride, 3, 4, 1, ColorRamp.Hex(0x090D16), Color.clear);
            c.DrawExpressiveEye(35, 28 + stride, 3, 4, -1, ColorRamp.Hex(0x090D16), Color.clear);
            c.FillEllipseShaded(14, 34 - stride, 3, 3, fire, 3, true);
            c.FillEllipseShaded(50, 26 + stride, 3, 3, fire, 3, true);
        }

        private static void DrawSpecter64(PixelArtCanvas c, int stride, int atk)
        {
            var ghost = new ColorRamp(0x64748B, 0xCBD5E1, 0xF8FAFC, 0xFFFFFF);
            c.FillPoly(new[] {
                new Vector2(16, 13 + stride), new Vector2(23, 8 + stride), new Vector2(28, 14 + stride),
                new Vector2(32, 8 + stride), new Vector2(36, 14 + stride), new Vector2(41, 8 + stride),
                new Vector2(48, 13 + stride), new Vector2(45, 38 + stride), new Vector2(19, 38 + stride)
            }, ghost, 1);
            c.FillChibiDome(32, 38 + stride, 13, 13, ghost, 1);
            c.DrawExpressiveEye(25, 36 + stride, 3, 4, 1, ColorRamp.Hex(0xEF4444), Color.clear);
            c.DrawExpressiveEye(36, 36 + stride, 3, 4, -1, ColorRamp.Hex(0xEF4444), Color.clear);
            c.FillRectShaded(28, 28 + stride, 36, 30 + stride, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 3);
        }

        private static void DrawPumpkin64(PixelArtCanvas c, int stride, int atk)
        {
            var cloak = new ColorRamp(0x1E1B4B, 0x312E81, 0x4338CA, 0x6366F1);
            var pump = new ColorRamp(0x9A3412, 0xEA580C, 0xFB923C, 0xFDE047);
            c.FillPoly(new[] { new Vector2(18, 9), new Vector2(46, 9), new Vector2(39, 30 + stride), new Vector2(25, 30 + stride) }, cloak, 1);
            c.FillBevelBox(32, 38 + stride, 13, 10, 5, pump, 2);
            c.DrawCrystalSpike(32, 47 + stride, 35, 55 + stride, 3.0f, new ColorRamp(0x14532D, 0x16A34A, 0x4ADE80, 0x86EFAC), 3);
            c.DrawExpressiveEye(25, 38 + stride, 4, 3, 1, ColorRamp.Hex(0xFEF08A), Color.clear);
            c.DrawExpressiveEye(36, 38 + stride, 4, 3, -1, ColorRamp.Hex(0xFEF08A), Color.clear);
            c.FillRectShaded(26, 30 + stride, 38, 33 + stride, new ColorRamp(0xFEF08A, 0xFEF08A, 0xFFFFFF, 0xFFFFFF), 4);
            if (atk > 0) c.DrawQuadraticBlade(new Vector2(46, 16), new Vector2(53, 36), new Vector2(45, 50), 2.4f, 0.8f, new ColorRamp(0x94A3B8, 0xE2E8F0, 0xFFFFFF, 0xFFFFFF), 5, 14);
        }

        private static void DrawBat64(PixelArtCanvas c, int stride, int atk)
        {
            var wing = new ColorRamp(0x1E1B4B, 0x4338CA, 0x818CF8, 0xC7D2FE);
            int flap = stride * 3 - atk * 4;
            c.DrawBatWing(27, 31, 6, 40 + flap, 30 + flap, wing, wing, 1);
            c.DrawBatWing(37, 31, 58, 40 + flap, 30 + flap, wing, wing, 1);
            c.FillBevelBox(32, 29, 8, 9, 4, wing, 2);
            c.DrawCrystalSpike(26, 36, 24, 46, 2.4f, wing, 3);
            c.DrawCrystalSpike(38, 36, 40, 46, 2.4f, wing, 3);
            c.DrawExpressiveEye(27, 29, 3, 3, 1, ColorRamp.Hex(0xF43F5E), InkDark);
            c.DrawExpressiveEye(35, 29, 3, 3, -1, ColorRamp.Hex(0xF43F5E), InkDark);
        }

        private static void DrawSlime64(PixelArtCanvas c, ColorRamp jelly, Color core, bool magma, int stride, int atk)
        {
            float sx = 18 + atk * 3;
            float sy = 13 - atk * 2;
            c.FillChibiDome(32, 22 + stride, sx, sy, jelly, 1);
            c.FillEllipseShaded(23, 27 + stride, 5, 3, new ColorRamp(jelly.midHi, Color.white, Color.white, Color.white), 2);
            c.FillEllipseShaded(32, 20 + stride, 4, 4, new ColorRamp(core, core, Color.white, Color.white), 2);
            c.DrawExpressiveEye(24, 24 + stride, 4, 3, 1, magma ? ColorRamp.Hex(0xFEF08A) : Color.black, InkDark);
            c.DrawExpressiveEye(36, 24 + stride, 4, 3, -1, magma ? ColorRamp.Hex(0xFEF08A) : Color.black, InkDark);
        }

        private static void DrawGolemMob64(PixelArtCanvas c, ColorRamp stone, ColorRamp core, bool moss, int stride, int atk)
        {
            c.DrawChibiFeet(32, 8, 8, 8, 6, stone, stride, 1);
            c.FillBevelBox(32, 25 + stride, 15, 11, 4, stone, 2);
            // Đầu Golem vát cạnh + hốc mắt đen sắc nét (không dùng lông mày!)
            c.FillBevelBox(32, 41 + stride, 11, 8, 3, stone, 3);
            c.FillEllipseShaded(32, 24 + stride, 4, 4, core, 4, true);
            c.FillRectShaded(24, 38 + stride, 40, 42 + stride, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 4);
            c.DrawExpressiveEye(26, 39 + stride, 4, 2, 1, core.spec, Color.clear);
            c.DrawExpressiveEye(34, 39 + stride, 4, 2, -1, core.spec, Color.clear);
            if (moss) c.ApplySurfaceTexture(2, ColorRamp.Hex(0x166534), ColorRamp.Hex(0x4ADE80), 11);
            c.FillBevelBox(11, 21 + stride + atk * 7, 4.5f, 9, 2, stone, 5);
            c.FillBevelBox(53, 21 + stride + atk * 7, 4.5f, 9, 2, stone, 5);
        }

        private static void DrawImp64(PixelArtCanvas c, int stride, int atk)
        {
            var skin = new ColorRamp(0x7F1D1D, 0xDC2626, 0xEF4444, 0xFCA5A5);
            var horn = new ColorRamp(0xB45309, 0xF59E0B, 0xFEF08A, 0xFFFFFF);
            c.DrawChibiFeet(32, 8, 6, 5, 5, skin, stride, 1);
            c.FillBevelBox(32, 22 + stride, 9, 7, 3, skin, 2);
            c.FillBevelBox(32, 36 + stride, 10, 9, 4, skin, 3);
            c.DrawQuadraticBlade(new Vector2(24, 43 + stride), new Vector2(18, 48 + stride), new Vector2(17, 56 + stride), 2.5f, 0.7f, horn, 4, 10);
            c.DrawQuadraticBlade(new Vector2(40, 43 + stride), new Vector2(46, 48 + stride), new Vector2(47, 56 + stride), 2.5f, 0.7f, horn, 4, 10);
            c.DrawExpressiveEye(26, 35 + stride, 3, 3, 1, ColorRamp.Hex(0xFEF08A), InkDark);
            c.DrawExpressiveEye(35, 35 + stride, 3, 3, -1, ColorRamp.Hex(0xFEF08A), InkDark);
            int ay = atk * 6;
            c.DrawCapsule(48, 13 + ay, 51, 44 + ay, 1.5f, 1.4f, horn, 5);
            c.DrawCrystalSpike(47, 43 + ay, 45, 53 + ay, 1.8f, horn, 5);
            c.DrawCrystalSpike(51, 44 + ay, 51, 55 + ay, 2.0f, horn, 5);
            c.DrawCrystalSpike(54, 43 + ay, 57, 52 + ay, 1.8f, horn, 5);
        }

        // =====================================================================
        // 9 BOSS ĐỘC BẢN 96x96 (Kiến trúc Boss Soul Knight / Dead Cells!)
        // =====================================================================
        private static void DrawBossColossus96(PixelArtCanvas c, BiomeTheme biome, int dy, int atk)
        {
            var stone = new ColorRamp(0x1E293B, 0x475569, 0x64748B, 0x94A3B8);
            var gold = new ColorRamp(0x92400E, 0xD97706, 0xFACC15, 0xFEF9C3);
            var core = new ColorRamp(0x0369A1, 0x0EA5E9, 0x7DD3FC, 0xFFFFFF);
            if (biome == BiomeTheme.FROZEN) { stone = new ColorRamp(0x0C4A6E, 0x0284C7, 0x38BDF8, 0xE0F2FE); core = new ColorRamp(0x7C2D12, 0xF59E0B, 0xFEF08A, 0xFFFFFF); }
            else if (biome == BiomeTheme.HELL) { stone = new ColorRamp(0x2D0F12, 0x5E1F1E, 0x8E3129, 0xC45340); core = new ColorRamp(0xB91C1C, 0xF97316, 0xFACC15, 0xFFFFFF); }
            else if (biome == BiomeTheme.JUNGLE) { stone = new ColorRamp(0x273022, 0x4B5940, 0x71855E, 0xA3B88C); core = new ColorRamp(0x14532D, 0x22C55E, 0x4ADE80, 0xBBF7D0); }

            // Vòng cổ ngữ Zulan Colossus sau lưng
            for (int a = -12; a <= 192; a += 4)
            {
                float rad = a * Mathf.Deg2Rad;
                c.FillBevelBox(48 + Mathf.Cos(rad) * (36 + atk * 3), 50 + Mathf.Sin(rad) * (34 + atk * 3), 2.5f, 2.5f, 1, gold, 1);
            }
            c.DrawChibiFeet(48, 8, 16, 12, 11, stone, 0, 1);
            // Thân & cầu vai đá tảng vát cạnh
            c.FillBevelBox(48, 39 + dy, 22, 19, 6, stone, 2);
            c.FillBevelBox(25, 53 + dy, 9, 7, 3, gold, 3);
            c.FillBevelBox(71, 53 + dy, 9, 7, 3, gold, 3);
            c.ApplySurfaceTexture(2, stone.shadow, gold.midHi, 17);
            c.FillEllipseShaded(48, 37 + dy, 8 + atk, 8 + atk, core, 4, true);
            // Đầu giáp vuông góc cạnh & khe mắt cổ ngữ
            c.FillBevelBox(48, 63 + dy, 13, 11, 4, stone, 5);
            c.FillRectShaded(39, 59 + dy, 57, 64 + dy, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 6);
            c.DrawExpressiveEye(40, 60 + dy, 5, 3, 1, core.spec, Color.clear);
            c.DrawExpressiveEye(51, 60 + dy, 5, 3, -1, core.spec, Color.clear);
            // Nắm đấm đá vát góc khổng lồ
            c.FillBevelBox(13, 30 + dy + atk * 18, 8, 14, 3, stone, 7);
            c.FillBevelBox(83, 30 + dy + atk * 18, 8, 14, 3, stone, 7);
            c.FillRectShaded(8, 22 + dy + atk * 18, 18, 26 + dy + atk * 18, core, 7);
            c.FillRectShaded(78, 22 + dy + atk * 18, 88, 26 + dy + atk * 18, core, 7);
        }

        private static void DrawBossGrandSlime96(PixelArtCanvas c, int dy, int atk)
        {
            var jelly = new ColorRamp(0x7F1D1D, 0xDC2626, 0xF87171, 0xFEE2E2);
            var gold = new ColorRamp(0x92400E, 0xD97706, 0xFACC15, 0xFEF9C3);
            int sq = atk * 5;
            // Đáy phẳng bám sàn (béo tròn uy nghi như Grand Slime Soul Knight!)
            c.FillChibiDome(48, 33 + dy, 34 + sq, 25 - sq / 2, jelly, 1);
            c.FillEllipseShaded(28, 43 + dy, 9, 5, new ColorRamp(0xFCA5A5, 0xFEE2E2, 0xFFFFFF, 0xFFFFFF), 2);
            c.DrawExpressiveEye(31, 38 + dy, 8, 5, 1, ColorRamp.Hex(0xFACC15), InkDark);
            c.DrawExpressiveEye(57, 38 + dy, 8, 5, -1, ColorRamp.Hex(0xFACC15), InkDark);
            c.FillBevelBox(48, 21 + dy, 19, 6, 3, new ColorRamp(0x1E0808, 0x2B0909, 0x2B0909, 0x2B0909), 4);
            for (int x = 33; x <= 63; x += 6) c.DrawCrystalSpike(x, 26 + dy, x, 19 + dy, 2.2f, new ColorRamp(0xCBD5E1, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF), 5);
            int cy = 57 + dy - sq;
            c.FillRectShaded(28, cy, 68, cy + 7, gold, 6);
            c.DrawCrystalSpike(31, cy + 6, 28, cy + 20, 4.5f, gold, 6);
            c.DrawCrystalSpike(48, cy + 6, 48, cy + 24, 5.5f, gold, 6);
            c.DrawCrystalSpike(65, cy + 6, 68, cy + 20, 4.5f, gold, 6);
            c.FillEllipseShaded(48, cy + 4, 3, 3, new ColorRamp(0x0284C7, 0x38BDF8, 0xBAE6FD, 0xFFFFFF), 7, true);
        }

        private static void DrawBossDeath96(PixelArtCanvas c, int dy, int atk)
        {
            var cloak = new ColorRamp(0x1E1B4B, 0x4C1D95, 0x7E22CE, 0xC084FC);
            var bone = new ColorRamp(0x94A3B8, 0xCBD5E1, 0xF1F5F9, 0xFFFFFF);
            var blade = new ColorRamp(0x0D9488, 0x2DD4BF, 0x99F6E4, 0xFFFFFF);
            // Áo choàng Tử Thần dài rách tua tủa
            c.FillPoly(new[] { new Vector2(25, 13), new Vector2(71, 13), new Vector2(61, 56 + dy), new Vector2(35, 56 + dy) }, cloak, 1);
            for (int x = 23; x <= 73; x += 6) c.DrawCrystalSpike(x, 17 + dy, x + (x % 12 == 0 ? 3 : -3), 5, 3.8f, cloak, 1);
            c.DrawCapsule(48, 22 + dy, 48, 54 + dy, 2.5f, 2.5f, bone, 2);
            for (int y = 29; y <= 47; y += 5) c.DrawCapsule(36, y + dy, 60, y + dy, 2.2f, 2.2f, bone, 2);
            c.FillBevelBox(48, 63 + dy, 9, 8, 3, bone, 3);
            c.FillPoly(new[] { new Vector2(33, 66 + dy), new Vector2(63, 66 + dy), new Vector2(48, 91 + dy) }, cloak, 4);
            c.DrawExpressiveEye(41, 61 + dy, 4, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(51, 61 + dy, 4, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            // Đại lưỡi hái CONG thực thụ theo đường Bezier (hết bị giống cây gậy thẳng!)
            int ay = atk * 14;
            c.DrawCapsule(14, 16 + ay, 78, 72 - ay / 2, 2.2f, 2.2f, bone, 5);
            c.DrawQuadraticBlade(new Vector2(76, 70 - ay / 2), new Vector2(88, 84 - ay / 2), new Vector2(48, 89 - ay / 2), 6.2f, 1.0f, blade, 6, 28);
            c.DrawQuadraticBlade(new Vector2(16, 18 + ay), new Vector2(6, 9 + ay), new Vector2(32, 6 + ay), 5.2f, 0.9f, blade, 6, 24);
        }

        private static void DrawBossVampire96(PixelArtCanvas c, int dy, int atk)
        {
            var wingWeb = new ColorRamp(0x18181B, 0x450A0A, 0x7F1D1D, 0xB91C1C);
            var suit = new ColorRamp(0x0F172A, 0x7F1D1D, 0xDC2626, 0xFCA5A5);
            var gold = new ColorRamp(0x92400E, 0xF59E0B, 0xFEF08A, 0xFFFFFF);
            int flap = atk * 8;
            c.DrawBatWing(36, 48 + dy, 5, 70 + dy + flap, 38 + dy, gold, wingWeb, 1);
            c.DrawBatWing(60, 48 + dy, 91, 70 + dy + flap, 38 + dy, gold, wingWeb, 1);
            c.DrawChibiFeet(48, 8, 9, 8, 8, new ColorRamp(0x0F172A, 0x1E293B, 0x334155, 0x475569), 0, 1);
            c.FillBevelBox(48, 36 + dy, 16, 17, 5, suit, 2);
            c.FillRectShaded(44, 24 + dy, 52, 48 + dy, gold, 3);
            c.DrawCrystalSpike(31, 49 + dy, 24, 67 + dy, 4.5f, suit, 3);
            c.DrawCrystalSpike(65, 49 + dy, 72, 67 + dy, 4.5f, suit, 3);
            // Đầu bá tước có tóc đen vuốt nhọn & tai nhọn (hết bị đầu trọc!)
            c.FillBevelBox(48, 60 + dy, 10, 9, 3, new ColorRamp(0x94A3B8, 0xCBD5E1, 0xF8FAFC, 0xFFFFFF), 4);
            c.FillPoly(new[] { new Vector2(36, 63 + dy), new Vector2(48, 76 + dy), new Vector2(60, 63 + dy), new Vector2(54, 68 + dy), new Vector2(42, 68 + dy) }, new ColorRamp(0x090710, 0x18181B, 0x3F3F46, 0x52525B), 5);
            c.DrawExpressiveEye(41, 59 + dy, 4, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(51, 59 + dy, 4, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            // Huyết kiếm cong có chắn kiếm vàng
            c.DrawQuadraticBlade(new Vector2(73, 24 + dy + atk * 10), new Vector2(76, 48 + dy + atk * 10), new Vector2(73, 76 + dy + atk * 10), 4.2f, 1.2f, suit, 6, 20);
            c.FillRectShaded(65, 22 + dy + atk * 10, 81, 26 + dy + atk * 10, gold, 6);
        }

        private static void DrawBossConjunctivius96(PixelArtCanvas c, int dy, int atk)
        {
            var body = new ColorRamp(0x1E1B4B, 0x0D9488, 0x2DD4BF, 0x99F6E4);
            var purp = new ColorRamp(0x3B0764, 0x7E22CE, 0xC084FC, 0xF3E8FF);
            var toxic = new ColorRamp(0x365314, 0x84CC16, 0xBEF264, 0xFFFFFF);
            for (int k = 0; k < 3; k++)
            {
                float y = 24 + k * 14 + (k % 2 == 0 ? dy : -dy);
                c.DrawCapsule(26, y, 11, y + 10, 3.2f, 2.4f, purp, 1);
                c.DrawCapsule(11, y + 10, 5, y - 9, 2.4f, 1.1f, toxic, 1);
                c.DrawCapsule(70, y, 85, y + 10, 3.2f, 2.4f, purp, 1);
                c.DrawCapsule(85, y + 10, 91, y - 9, 2.4f, 1.1f, toxic, 1);
            }
            c.FillEllipseShaded(48, 45 + dy, 26, 23, body, 2, true);
            c.DrawCrystalSpike(38, 64 + dy, 31, 80 + dy, 5.2f, purp, 3);
            c.DrawCrystalSpike(48, 65 + dy, 48, 86 + dy, 4.5f, new ColorRamp(0x475569, 0x94A3B8, 0xE2E8F0, 0xFFFFFF), 3);
            c.DrawCrystalSpike(58, 64 + dy, 65, 80 + dy, 5.2f, purp, 3);
            c.FillEllipseShaded(48, 45 + dy, 13, 12, new ColorRamp(0x1E1B4B, 0x3B0764, 0x581C87, 0x581C87), 4);
            c.FillEllipseShaded(46, 45 + dy, 9, 9, new ColorRamp(0x9D174D, 0xEC4899, 0xF9A8D4, 0xFFFFFF), 5, true);
            c.FillEllipseShaded(46, 45 + dy, 3, 5, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 6);
            c.FillEllipseShaded(51, 49 + dy, 3, 2, new ColorRamp(0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF), 7);
            for (int x = 35; x <= 61; x += 6) c.DrawCrystalSpike(x, 26 + dy - atk * 2, x, 20 + dy - atk * 2, 2.2f, toxic, 8);
        }

        private static void DrawBossGrandKnight96(PixelArtCanvas c, int dy, int atk)
        {
            var steel = new ColorRamp(0x1E293B, 0x475569, 0x94A3B8, 0xE2E8F0);
            var red = new ColorRamp(0x7F1D1D, 0xDC2626, 0xF87171, 0xFECACA);
            var gold = new ColorRamp(0x92400E, 0xF59E0B, 0xFEF08A, 0xFFFFFF);
            c.DrawChibiFeet(48, 8, 12, 11, 10, steel, 0, 1);
            c.FillBevelBox(48, 39 + dy, 21, 18, 5, steel, 2);
            c.FillRectShaded(45, 25 + dy, 51, 53 + dy, red, 3);
            c.FillRectShaded(34, 38 + dy, 62, 43 + dy, red, 3);
            c.FillBevelBox(48, 63 + dy, 16, 14, 5, steel, 4);
            c.DrawQuadraticBlade(new Vector2(48, 76 + dy), new Vector2(42, 89 + dy), new Vector2(28, 87 + dy), 7.5f, 2.2f, red, 5, 16);
            c.FillRectShaded(37, 56 + dy, 59, 62 + dy, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 6);
            c.DrawExpressiveEye(39, 57 + dy, 5, 3, 1, ColorRamp.Hex(0xEF4444), Color.clear);
            c.DrawExpressiveEye(52, 57 + dy, 5, 3, -1, ColorRamp.Hex(0xEF4444), Color.clear);
            c.FillBevelBox(17, 37 + dy, 8, 18, 3, steel, 7);
            c.FillRectShaded(13, 24 + dy, 21, 50 + dy, red, 7);
            c.FillRectShaded(11, 35 + dy, 23, 39 + dy, gold, 7);
            int ay = atk * 14;
            c.DrawQuadraticBlade(new Vector2(76, 22 + ay), new Vector2(77, 54 + ay), new Vector2(76, 86 + ay), 5.2f, 1.5f, new ColorRamp(0x94A3B8, 0xE2E8F0, 0xFFFFFF, 0xFFFFFF), 8, 18);
            c.FillRectShaded(67, 21 + ay, 85, 26 + ay, gold, 8);
        }

        private static void DrawBossAnubis96(PixelArtCanvas c, int dy, int atk)
        {
            var gold = new ColorRamp(0x92400E, 0xD97706, 0xFACC15, 0xFEF9C3);
            var lapis = new ColorRamp(0x1E3A8A, 0x0284C7, 0x38BDF8, 0xBAE6FD);
            var robe = new ColorRamp(0x0F0B1A, 0x1E1B4B, 0x312E81, 0x4338CA);
            for (int k = 0; k < 3; k++)
            {
                float yBase = 28 + k * 9 + dy;
                c.DrawQuadraticBlade(new Vector2(31, yBase), new Vector2(18 + k * 2, yBase + 4), new Vector2(6 + k * 2, yBase + 10 + k * 2), 4.2f, 1.2f, gold, 1, 14);
                c.DrawQuadraticBlade(new Vector2(65, yBase), new Vector2(78 - k * 2, yBase + 4), new Vector2(90 - k * 2, yBase + 10 + k * 2), 4.2f, 1.2f, gold, 1, 14);
            }
            c.FillPoly(new[] { new Vector2(28, 9), new Vector2(68, 9), new Vector2(62, 55 + dy), new Vector2(34, 55 + dy) }, robe, 2);
            c.FillBevelBox(48, 43 + dy, 13, 8, 4, gold, 3);
            c.FillEllipseShaded(48, 43 + dy, 4, 4, new ColorRamp(0x991B1B, 0xEF4444, 0xFCA5A5, 0xFFFFFF), 4, true);
            c.FillBevelBox(48, 62 + dy, 17, 13, 5, gold, 5);
            for (int y = 54; y <= 72; y += 5) c.FillRectShaded(33, y + dy, 63, y + 2 + dy, lapis, 5);
            c.DrawCrystalSpike(38, 72 + dy, 35, 92 + dy, 4.5f, new ColorRamp(0x090710, 0x1E293B, 0x334155, 0x475569), 6);
            c.DrawCrystalSpike(58, 72 + dy, 61, 92 + dy, 4.5f, new ColorRamp(0x090710, 0x1E293B, 0x334155, 0x475569), 6);
            c.FillBevelBox(48, 59 + dy, 9, 8, 3, new ColorRamp(0x1C100B, 0x3E2723, 0x5D4037, 0x5D4037), 6);
            c.DrawExpressiveEye(41, 59 + dy, 4, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(51, 59 + dy, 4, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            int ay = atk * 7;
            c.DrawCapsule(17, 12 + dy, 17, 66 + dy + ay, 2.4f, 2.4f, gold, 7);
            c.FillEllipseShaded(17, 71 + dy + ay, 6, 6, new ColorRamp(0x991B1B, 0xEF4444, 0xFCA5A5, 0xFFFFFF), 8, true);
        }

        private static void DrawBossDualBlade96(PixelArtCanvas c, int dy, int atk)
        {
            var suit = new ColorRamp(0x1E1B4B, 0x312E81, 0x4F46E5, 0x818CF8);
            var gold = new ColorRamp(0x92400E, 0xF59E0B, 0xFDE047, 0xFFFFFF);
            var blood = new ColorRamp(0x7F1D1D, 0xE11D48, 0xFB7185, 0xFFFFFF);
            // Thế chiến binh song kiếm có giáp đùi nối liền với thân & khăn choàng bay!
            c.FillBevelBox(38, 17, 6, 9, 2, suit, 1);
            c.FillBevelBox(58, 17, 6, 9, 2, suit, 1);
            c.DrawChibiFeet(48, 8, 10, 10, 5, new ColorRamp(0x0F172A, 0x1E293B, 0x334155, 0x475569), 0, 1);
            c.FillPoly(new[] { new Vector2(22, 18 + dy), new Vector2(48, 52 + dy), new Vector2(12, 46 + dy) }, blood, 1);
            c.FillBevelBox(48, 37 + dy, 15, 16, 4, suit, 2);
            c.FillRectShaded(34, 26 + dy, 62, 31 + dy, gold, 3);
            c.FillBevelBox(32, 50 + dy, 7, 6, 2, gold, 3);
            c.FillBevelBox(64, 50 + dy, 7, 6, 2, gold, 3);
            c.FillBevelBox(48, 63 + dy, 11, 10, 4, new ColorRamp(0x090710, 0x1E293B, 0x334155, 0x475569), 4);
            c.DrawCrystalSpike(43, 71 + dy, 32, 85 + dy, 4.5f, new ColorRamp(0x94A3B8, 0xE2E8F0, 0xFFFFFF, 0xFFFFFF), 5);
            c.DrawCrystalSpike(52, 71 + dy, 45, 87 + dy, 4.5f, new ColorRamp(0x94A3B8, 0xE2E8F0, 0xFFFFFF, 0xFFFFFF), 5);
            c.DrawExpressiveEye(41, 61 + dy, 4, 3, 1, ColorRamp.Hex(0xF43F5E), InkDark);
            c.DrawExpressiveEye(51, 61 + dy, 4, 3, -1, ColorRamp.Hex(0xF43F5E), InkDark);
            // Song đại kiếm thực thụ có chắn kiếm
            c.DrawQuadraticBlade(new Vector2(38, 52 + dy), new Vector2(21, 63 + dy), new Vector2(6, 75 + dy), 4.0f, 1.2f, gold, 6, 18);
            c.FillRectShaded(36, 48 + dy, 42, 56 + dy, gold, 6);
            c.DrawQuadraticBlade(new Vector2(58, 36 + dy), new Vector2(74, 28 + atk * 12), new Vector2(91, 18 + atk * 22), 4.2f, 1.1f, blood, 7, 18);
            c.FillRectShaded(55, 32 + dy, 61, 40 + dy, gold, 7);
        }

        private static void DrawBossGoblinChief96(PixelArtCanvas c, int dy, int atk)
        {
            var skin = new ColorRamp(0x365314, 0x4D7C0F, 0x84CC16, 0xBEF264);
            var cloak = new ColorRamp(0x450A0A, 0x991B1B, 0xDC2626, 0xF87171);
            var fur = new ColorRamp(0x78350F, 0xB45309, 0xF59E0B, 0xFDE047);
            var bone = new ColorRamp(0x94A3B8, 0xCBD5E1, 0xFEF3C7, 0xFFFFFF);
            c.DrawChibiFeet(48, 8, 12, 11, 10, fur, 0, 1);
            c.FillBevelBox(48, 37 + dy, 21, 18, 6, cloak, 2);
            c.FillBevelBox(48, 37 + dy, 14, 13, 4, skin, 3);
            c.FillBevelBox(48, 52 + dy, 19, 6, 3, fur, 4);
            // Đầu Goblin xanh đội mũ sọ thú có cặp sừng cong + răng nanh (theo Goblin Priest!)
            c.FillBevelBox(48, 63 + dy, 13, 10, 4, skin, 5);
            c.FillBevelBox(48, 69 + dy, 14, 8, 4, bone, 6);
            c.DrawQuadraticBlade(new Vector2(34, 69 + dy), new Vector2(22, 74 + dy), new Vector2(18, 89 + dy), 4.8f, 1.0f, bone, 6, 16);
            c.DrawQuadraticBlade(new Vector2(62, 69 + dy), new Vector2(74, 74 + dy), new Vector2(78, 89 + dy), 4.8f, 1.0f, bone, 6, 16);
            c.DrawExpressiveEye(40, 60 + dy, 5, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(51, 60 + dy, 5, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            int ay = atk * 12;
            c.DrawCapsule(76, 16 + dy + ay, 78, 68 + dy + ay, 3.0f, 3.0f, fur, 7);
            c.FillBevelBox(78, 71 + dy + ay, 9, 9, 3, new ColorRamp(0x92400E, 0xF59E0B, 0xFACC15, 0xFFFFFF), 8);
            c.DrawCrystalSpike(68, 71 + dy + ay, 58, 74 + dy + ay, 3.2f, bone, 8);
            c.DrawCrystalSpike(88, 71 + dy + ay, 94, 74 + dy + ay, 3.2f, bone, 8);
        }

        private static void DrawMobDeath64(PixelArtCanvas c, EnemyType type)
        {
            if (type == EnemyType.SLIME_SPLITTER || type == EnemyType.MAGMA_SLIME)
            {
                var p = type == EnemyType.MAGMA_SLIME
                    ? new ColorRamp(0x7F1D1D, 0xDC2626, 0xF97316, 0xFEF08A)
                    : new ColorRamp(0x14532D, 0x16A34A, 0x4ADE80, 0xBBF7D0);
                c.FillEllipseShaded(32, 16, 22, 7, p, 1, true);
                return;
            }
            var shadow = new ColorRamp(0x090710, 0x1E293B, 0x334155, 0x475569);
            var bone = new ColorRamp(0x64748B, 0x94A3B8, 0xCBD5E1, 0xF8FAFC);
            c.FillEllipseShaded(32, 16, 20, 7, shadow, 1);
            c.FillBevelBox(21, 19, 6, 5, 2, bone, 2);
            c.DrawCapsule(31, 14, 48, 17, 2.5f, 2.0f, bone, 3);
        }

        private static void DrawBossDeath96(PixelArtCanvas c, EnemyType type)
        {
            var gold = new ColorRamp(0x92400E, 0xF59E0B, 0xFACC15, 0xFFFFFF);
            if (type == EnemyType.SLIME_KING)
            {
                c.FillEllipseShaded(48, 22, 34, 10, new ColorRamp(0x7F1D1D, 0xDC2626, 0xF87171, 0xFEE2E2), 1, true);
                c.FillRectShaded(36, 25, 60, 35, gold, 2);
                return;
            }
            c.FillEllipseShaded(48, 22, 32, 11, new ColorRamp(0x0F172A, 0x1E293B, 0x334155, 0x475569), 1);
            c.DrawCapsule(22, 20, 74, 24, 5.0f, 3.0f, gold, 2);
            c.FillBevelBox(48, 25, 10, 7, 3, new ColorRamp(0x475569, 0x94A3B8, 0xE2E8F0, 0xFFFFFF), 3);
        }
    }
}
