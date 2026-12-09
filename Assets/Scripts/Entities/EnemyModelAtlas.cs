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
    /// Động cơ Pixel-Art Thế Hệ Mới (80x80 Quái & 128x128 Boss):
    /// ngôn ngữ Soul Knight / Dead Cells / Minecraft Dungeons với thắt eo giáp vai, nếp gấp vải, lông xù,
    /// cánh dơi có màng, rãnh kiếm phản quang, hạt ma thuật và tách biệt TUYỆT ĐỐI theo cờ isBoss.
    /// </summary>
    public static class EnemyModelAtlas
    {
        private static readonly Dictionary<string, EnemyModelSet> Cache = new Dictionary<string, EnemyModelSet>();
        private static readonly Color InkDark = ColorRamp.Hex(0x100A1C);
        private static readonly ColorRamp InkRamp = new ColorRamp(0x06040C, 0x090710, 0x100A1C, 0x1E1B4B);
        private static readonly ColorRamp GoldRamp = new ColorRamp(0x451A03, 0xB45309, 0xF59E0B, 0xFDE047, 0xFEF9C3);
        private static readonly ColorRamp SteelRamp = new ColorRamp(0x0F172A, 0x334155, 0x64748B, 0xCBD5E1, 0xF8FAFC);
        private static readonly ColorRamp BoneRamp = new ColorRamp(0x334155, 0x64748B, 0xCBD5E1, 0xF1F5F9, 0xFFFFFF);
        private static readonly ColorRamp LeatherRamp = new ColorRamp(0x1C0F08, 0x451A03, 0x78350F, 0xB45309, 0xD97706);

        public static EnemyModelSet GetModelSet(EnemyType type, bool isBoss, BiomeTheme biome)
        {
            string key = isBoss
                ? (type == EnemyType.GOLEM ? $"B128_{type}_{biome}" : $"B128_{type}")
                : $"M80_{type}";

            if (Cache.TryGetValue(key, out var set) && set.idle != null) return set;

            set = new EnemyModelSet
            {
                idle = isBoss ? BuildBoss128(type, biome, EnemyAnimState.Idle) : BuildMob80(type, EnemyAnimState.Idle),
                chase = isBoss ? BuildBoss128(type, biome, EnemyAnimState.Chase) : BuildMob80(type, EnemyAnimState.Chase),
                attack = isBoss ? BuildBoss128(type, biome, EnemyAnimState.Attack) : BuildMob80(type, EnemyAnimState.Attack),
                death = isBoss ? BuildBoss128(type, biome, EnemyAnimState.Death) : BuildMob80(type, EnemyAnimState.Death)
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

        // =====================================================================
        // MOBS 80x80 (ppu = 36 -> 2.22 world units base, 6.25x pixel 32x32)
        // =====================================================================
        private static Sprite BuildMob80(EnemyType type, EnemyAnimState state)
        {
            var c = new PixelArtCanvas(80, 80);
            if (state == EnemyAnimState.Death)
            {
                DrawMobDeath80(c, type);
                c.FinalizeOutline(InkDark, true);
                return c.ToSprite(36f);
            }

            int stride = state == EnemyAnimState.Chase ? 3 : 0;
            int atk = state == EnemyAnimState.Attack ? 1 : 0;

            switch (type)
            {
                case EnemyType.JUNGLE_TRIBESMAN: DrawTribesman80(c, new ColorRamp(0x451A03, 0x7C3F18, 0xB46328, 0xDF8C4A, 0xF5B77E), new ColorRamp(0x083344, 0x0E7490, 0x06B6D4, 0x67E8F9, 0xCFFAFE), new ColorRamp(0x052E16, 0x15803D, 0x22C55E, 0x86EFAC, 0xDCFCE7), 0, stride, atk); break;
                case EnemyType.SHAMAN:           DrawTribesman80(c, new ColorRamp(0x052E16, 0x14532D, 0x22C55E, 0x4ADE80, 0xBBF7D0), new ColorRamp(0x450A0A, 0x991B1B, 0xDC2626, 0xF87171, 0xFECACA), new ColorRamp(0x7C2D12, 0xEA580C, 0xF97316, 0xFDBA74, 0xFEF08A), 1, stride, atk); break;
                case EnemyType.HEADMAN:          DrawTribesman80(c, new ColorRamp(0x451A03, 0x9A3412, 0xC2410C, 0xFB923C, 0xFED7AA), new ColorRamp(0x1E1B4B, 0x1E3A8A, 0x0284C7, 0x38BDF8, 0xE0F2FE), new ColorRamp(0x3B0764, 0x6B21A8, 0x9333EA, 0xC084FC, 0xF3E8FF), 2, stride, atk); break;
                case EnemyType.DIRE_WOLF:        DrawBeast80(c, new ColorRamp(0x27150D, 0x4A2B1D, 0x6D4C41, 0x8D6E63, 0xD7CCC8), new ColorRamp(0x451A03, 0x9A3412, 0xEA580C, 0xF59E0B, 0xFDE047), ColorRamp.Hex(0xFACC15), false, stride, atk); break;
                case EnemyType.FROST_WOLF:       DrawBeast80(c, new ColorRamp(0x1E293B, 0x334155, 0x64748B, 0xCBD5E1, 0xF8FAFC), new ColorRamp(0x0C4A6E, 0x0284C7, 0x38BDF8, 0xBAE6FD, 0xFFFFFF), ColorRamp.Hex(0x38BDF8), true, stride, atk); break;
                case EnemyType.SNOW_APE:         DrawSnowApe80(c, stride, atk); break;
                case EnemyType.CRYSTAL_BEETLE:   DrawBeetle80(c, new ColorRamp(0x0F172A, 0x1E1B4B, 0x334155, 0x475569, 0x94A3B8), new ColorRamp(0x0C4A6E, 0x0369A1, 0x0EA5E9, 0x7DD3FC, 0xFFFFFF), true, stride, atk); break;
                case EnemyType.DART_BEETLE:      DrawBeetle80(c, new ColorRamp(0x022C22, 0x064E3B, 0x15803D, 0x22C55E, 0x86EFAC), new ColorRamp(0x1A2E05, 0x365314, 0x84CC16, 0xD9F99D, 0xFFFFFF), false, stride, atk); break;
                case EnemyType.FIRE_BEETLE:      DrawBeetle80(c, new ColorRamp(0x2B0909, 0x450A0A, 0x991B1B, 0xDC2626, 0xFCA5A5), new ColorRamp(0x7C2D12, 0x9A3412, 0xF97316, 0xFACC15, 0xFEF9C3), true, stride, atk); break;
                case EnemyType.CRAWLER:          DrawSpider80(c, new ColorRamp(0x1E1038, 0x3B0764, 0x6B21A8, 0x9333EA, 0xE9D5FF), ColorRamp.Hex(0xEF4444), stride, atk); break;
                case EnemyType.TOXIC_LIZARD:     DrawLizard80(c, stride, atk); break;
                case EnemyType.GUARD:            DrawKnight80(c, SteelRamp, new ColorRamp(0x450A0A, 0x7F1D1D, 0xDC2626, 0xF87171, 0xFECACA), true, false, stride, atk); break;
                case EnemyType.PHANTOM_KNIGHT:   DrawKnight80(c, new ColorRamp(0x0F172A, 0x1E3A8A, 0x0284C7, 0x7DD3FC, 0xE0F2FE), new ColorRamp(0x1E1B4B, 0x312E81, 0x6366F1, 0xA5B4FC, 0xFFFFFF), true, true, stride, atk); break;
                case EnemyType.SKELETON_WARRIOR: DrawSkeletonWarrior80(c, stride, atk); break;
                case EnemyType.CHARGER:          DrawCharger80(c, stride, atk); break;
                case EnemyType.ARCHER:           DrawArcher80(c, stride, atk); break;
                case EnemyType.BONE_MAGE:        DrawCultistMob80(c, new ColorRamp(0x1E1038, 0x3B0764, 0x6B21A8, 0xA855F7, 0xE9D5FF), new ColorRamp(0x831843, 0xBE185D, 0xEC4899, 0xF9A8D4, 0xFFFFFF), false, stride, atk); break;
                case EnemyType.VOID_CULTIST:     DrawCultistMob80(c, new ColorRamp(0x2B0909, 0x450A0A, 0x991B1B, 0xDC2626, 0xFCA5A5), new ColorRamp(0x7C2D12, 0xC2410C, 0xF97316, 0xFACC15, 0xFEF08A), true, stride, atk); break;
                case EnemyType.PIRATE_SAILOR:    DrawPirate80(c, stride, atk); break;
                case EnemyType.ARMORED_CRAB:     DrawCrab80(c, stride, atk); break;
                case EnemyType.POISON_PUFFERFISH:DrawPuffer80(c, stride, atk); break;
                case EnemyType.WISP:             DrawWisp80(c, new ColorRamp(0x0C4A6E, 0x0369A1, 0x0EA5E9, 0x67E8F9, 0xFFFFFF), stride, atk); break;
                case EnemyType.SHADOW_SPECTER:   DrawSpecter80(c, stride, atk); break;
                case EnemyType.PUMPKIN_HEAD:     DrawPumpkin80(c, stride, atk); break;
                case EnemyType.BAT_SWARM:        DrawBat80(c, stride, atk); break;
                case EnemyType.SLIME_SPLITTER:   DrawSlime80(c, new ColorRamp(0x052E16, 0x14532D, 0x16A34A, 0x4ADE80, 0xDCFCE7), ColorRamp.Hex(0x14532D), false, stride, atk); break;
                case EnemyType.MAGMA_SLIME:      DrawSlime80(c, new ColorRamp(0x450A0A, 0x991B1B, 0xEA580C, 0xF97316, 0xFEF08A), ColorRamp.Hex(0xFEF08A), true, stride, atk); break;
                case EnemyType.JUNGLE_GOLEM:     DrawGolemMob80(c, new ColorRamp(0x1A2E05, 0x365314, 0x4D7C0F, 0x84CC16, 0xBEF264), new ColorRamp(0x064E3B, 0x15803D, 0x22C55E, 0x4ADE80, 0xBBF7D0), 0, stride, atk); break;
                case EnemyType.BARRICADE_GOLEM:  DrawGolemMob80(c, new ColorRamp(0x1F0909, 0x450A0A, 0x7F1D1D, 0xB91C1C, 0xEF4444), new ColorRamp(0x9A3412, 0xEA580C, 0xF97316, 0xFACC15, 0xFFFFFF), 1, stride, atk); break;
                case EnemyType.MINI_GOLEM:       DrawGolemMob80(c, SteelRamp, GoldRamp, 2, stride, atk); break;
                case EnemyType.HELL_IMP:         DrawImp80(c, stride, atk); break;
                default:                         DrawSpider80(c, SteelRamp, ColorRamp.Hex(0xF43F5E), stride, atk); break;
            }

            c.FinalizeOutline(InkDark, true);
            return c.ToSprite(36f);
        }

        // =====================================================================
        // BOSSES 128x128 (ppu = 28 -> 4.57u base, 16x mật độ pixel so với 32x32!)
        // =====================================================================
        private static Sprite BuildBoss128(EnemyType type, BiomeTheme biome, EnemyAnimState state)
        {
            var c = new PixelArtCanvas(128, 128);
            if (state == EnemyAnimState.Death)
            {
                DrawBossDeath128(c, type);
                c.FinalizeOutline(InkDark, true);
                return c.ToSprite(28f);
            }

            int dy = state == EnemyAnimState.Chase ? 4 : 0;
            int atk = state == EnemyAnimState.Attack ? 1 : 0;

            switch (type)
            {
                case EnemyType.GOLEM:           DrawBossColossus128(c, biome, dy, atk); break;
                case EnemyType.SLIME_KING:      DrawBossGrandSlime128(c, dy, atk); break;
                case EnemyType.NECROMANCER:     DrawBossDeath128(c, dy, atk); break;
                case EnemyType.VAMPIRE_LORD:    DrawBossVampire128(c, dy, atk); break;
                case EnemyType.SPIDER_QUEEN:    DrawBossConjunctivius128(c, dy, atk); break;
                case EnemyType.PHANTOM_KNIGHT:  DrawBossGrandKnight128(c, dy, atk); break;
                case EnemyType.VOID_CULTIST:    DrawBossAnubis128(c, dy, atk); break;
                case EnemyType.SHADOW_ASSASSIN: DrawBossDualBlade128(c, dy, atk); break;
                case EnemyType.GOBLIN_KING:     DrawBossGoblinChief128(c, dy, atk); break;
                default:                        DrawBossColossus128(c, biome, dy, atk); break;
            }

            c.FinalizeOutline(InkDark, true);
            return c.ToSprite(28f);
        }

        // =====================================================================
        // MOBS 80x80 CHI TIẾT CAO
        // =====================================================================
        private static void DrawTribesman80(PixelArtCanvas c, ColorRamp skin, ColorRamp paint, ColorRamp feather, int mode, int stride, int atk)
        {
            var cloak = new ColorRamp(0x111827, 0x1E293B, 0x334155, 0x475569, 0x64748B);
            c.DrawChibiFeet(40, 10, 7, 7, 7, LeatherRamp, GoldRamp, stride, 1);
            c.FillSculptedTorso(40, 16 + stride, 36 + stride, 10, 14, mode > 0 ? cloak : LeatherRamp, 2, true);
            c.DrawBeltAndBuckle(40, 21 + stride, 11, LeatherRamp, GoldRamp, 3);
            if (mode == 1) c.FillBevelBox(40, 29 + stride, 4.5f, 4.5f, 1, BoneRamp, 3);
            // Cầu vai lá / xương
            c.FillEllipseShaded(26, 33 + stride, 5, 4, feather, 3);
            c.FillEllipseShaded(54, 33 + stride, 5, 4, feather, 3);
            // Đầu bộ lạc có mặt nạ khắc rãnh
            c.FillChibiDome(40, 46 + stride, 14, 13, skin, 4);
            c.FillSculptedTorso(40, 35 + stride, 57 + stride, 3.5f, 4.5f, paint, 5);
            if (mode == 2) c.FillRectShaded(27, 53 + stride, 53, 57 + stride, GoldRamp, 5);
            else if (mode == 1) c.FillRectShaded(28, 49 + stride, 52, 52 + stride, BoneRamp, 5);
            c.DrawExpressiveEye(31, 44 + stride, 4, 3, 1, ColorRamp.Hex(0xFEF08A), InkDark);
            c.DrawExpressiveEye(45, 44 + stride, 4, 3, -1, ColorRamp.Hex(0xFEF08A), InkDark);
            // Lông chim 5 nhánh xòe quạt
            for (int i = -2; i <= 2; i++)
                c.DrawCrystalSpike(40 + i * 5, 57 + stride, 40 + i * 8, 72 + stride - Mathf.Abs(i) * 2, 3.2f, feather, 6);
            int ay = atk * 7;
            c.DrawCapsule(58, 13 + ay, 66, 56 + ay, 1.8f, 1.5f, LeatherRamp, 7);
            if (mode == 0)
                c.DrawOrnateSword(new Vector2(65, 52 + ay), new Vector2(69, 69 + ay), 2.8f, SteelRamp, GoldRamp, 8);
            else
            {
                c.FillEllipseShaded(66, 58 + ay, 6, 6, feather, 8, true);
                c.AddMagicMote(72, 65 + ay, Color.white, feather.midHi);
            }
        }

        private static void DrawBeast80(PixelArtCanvas c, ColorRamp fur, ColorRamp mane, Color eyeCol, bool frost, int stride, int atk)
        {
            int[] lx = { 21 - stride, 31 + stride, 48 - stride, 57 + stride };
            foreach (int x in lx) c.DrawChibiFeet(x, 12, 0, 5, 7, fur, mane, 0, 1);
            c.FillSculptedTorso(37, 19 + stride, 39 + stride, 18, 20, fur, 2);
            c.FillChibiDome(37, 29 + stride, 20, 12, fur, 2, true);
            for (int i = 0; i < 5; i++) c.DrawCrystalSpike(20 + i * 7, 38 + stride, 16 + i * 7, 51 + stride, 3.8f, mane, 3);
            c.FillChibiDome(55, 34 + stride, 12, 11, fur, 4, true);
            c.DrawCrystalSpike(48, 43 + stride, 44, 57 + stride, 3.2f, fur, 5);
            c.DrawCrystalSpike(57, 43 + stride, 61, 57 + stride, 3.2f, fur, 5);
            c.DrawExpressiveEye(54, 34 + stride, 5, 3, -1, eyeCol, InkDark);
            c.DrawQuadraticBlade(new Vector2(59, 25 + stride), new Vector2(68, 25 + stride), new Vector2(72 + atk * 4, 36 + stride), 2.4f, 0.5f, BoneRamp, 6, 16);
            if (frost) { c.ApplySurfaceTexture(2, ColorRamp.Hex(0x0369A1), Color.white, 15); c.AddMagicMote(62, 50, Color.white, eyeCol); }
        }

        private static void DrawSnowApe80(PixelArtCanvas c, int stride, int atk)
        {
            var white = new ColorRamp(0x475569, 0x94A3B8, 0xCBD5E1, 0xF1F5F9, 0xFFFFFF);
            var face = new ColorRamp(0x1E1B4B, 0x1E3A8A, 0x1D4ED8, 0x3B82F6, 0x93C5FD);
            var ice = new ColorRamp(0x0C4A6E, 0x0284C7, 0x38BDF8, 0xBAE6FD, 0xFFFFFF);
            c.DrawChibiFeet(40, 10, 10, 9, 7, face, white, stride, 1);
            c.FillSculptedTorso(40, 17 + stride, 43 + stride, 15, 20, white, 2);
            c.FillChibiDome(40, 31 + stride, 17, 13, white, 2, true);
            // Vai gai băng + tay khỉ khổng lồ vươn nắm đấm
            c.DrawCrystalSpike(24, 42 + stride, 15, 55 + stride, 4.0f, ice, 2);
            c.DrawCrystalSpike(56, 42 + stride, 65, 55 + stride, 4.0f, ice, 2);
            c.DrawCapsule(21, 38 + stride, 12, 16 + stride + atk * 8, 6.0f, 5.2f, white, 3);
            c.DrawCapsule(59, 38 + stride, 68, 16 + stride + atk * 8, 6.0f, 5.2f, white, 3);
            c.FillBevelBox(12, 14 + stride + atk * 8, 6, 4.5f, 2, face, 4);
            c.FillBevelBox(68, 14 + stride + atk * 8, 6, 4.5f, 2, face, 4);
            c.FillChibiDome(40, 52 + stride, 14, 13, white, 4, true);
            c.FillBevelBox(40, 48 + stride, 10.5f, 7.5f, 3, face, 5);
            c.DrawExpressiveEye(33, 48 + stride, 4, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(43, 48 + stride, 4, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            c.FillRectShaded(36, 41 + stride, 44, 43 + stride, BoneRamp, 6);
            c.DrawCrystalSpike(40, 61 + stride, 40, 71 + stride, 3.2f, GoldRamp, 6);
        }

        private static void DrawBeetle80(PixelArtCanvas c, ColorRamp body, ColorRamp spikes, bool hasCrystals, int stride, int atk)
        {
            for (int k = 0; k < 3; k++)
            {
                float y = 19 + k * 9 + stride;
                c.DrawCapsule(26, y, 13, y + 4, 2.5f, 1.6f, body, 1);
                c.DrawCapsule(13, y + 4, 8, y - 6, 1.6f, 0.9f, body, 1);
                c.DrawCapsule(54, y, 67, y + 4, 2.5f, 1.6f, body, 1);
                c.DrawCapsule(67, y + 4, 72, y - 6, 1.6f, 0.9f, body, 1);
            }
            c.FillChibiDome(40, 29 + stride, 18, 14, body, 2);
            c.ApplySurfaceTexture(2, body.deep, spikes.midHi, 23);
            if (hasCrystals)
            {
                c.DrawCrystalSpike(24, 38 + stride, 13, 63 + stride, 5.0f, spikes, 3);
                c.DrawCrystalSpike(35, 41 + stride, 33, 70 + stride, 5.8f, spikes, 3);
                c.DrawCrystalSpike(46, 40 + stride, 55, 65 + stride, 5.2f, spikes, 3);
                c.DrawCrystalSpike(55, 34 + stride, 68, 53 + stride, 4.4f, spikes, 3);
                c.AddMagicMote(28, 68 + stride, Color.white, spikes.midHi);
            }
            else
                c.FillEllipseShaded(40, 33 + stride, 12, 8, spikes, 3, true);
            c.DrawExpressiveEye(30, 22 + stride, 4, 3, 1, spikes.spec, InkDark);
            c.DrawExpressiveEye(46, 22 + stride, 4, 3, -1, spikes.spec, InkDark);
            if (atk > 0) c.DrawCrystalSpike(40, 15, 40, 5, 3.0f, spikes, 5);
        }

        private static void DrawSpider80(PixelArtCanvas c, ColorRamp body, Color eye, int stride, int atk)
        {
            for (int k = 0; k < 4; k++)
            {
                float sy = 20 + k * 9 + (k % 2 == 0 ? stride : -stride);
                c.DrawCapsule(27, sy, 13, sy + 7, 2.4f, 1.8f, body, 1);
                c.DrawCapsule(13, sy + 7, 7, sy - 6, 1.8f, 1.0f, body, 1);
                c.DrawCapsule(53, sy, 67, sy + 7, 2.4f, 1.8f, body, 1);
                c.DrawCapsule(67, sy + 7, 73, sy - 6, 1.8f, 1.0f, body, 1);
            }
            c.FillEllipseShaded(40, 44 + stride, 16, 14, body, 2, true);
            c.ApplySurfaceTexture(2, body.deep, body.spec, 21);
            c.FillBevelBox(40, 27 + stride, 11, 8, 4, body, 3);
            c.DrawExpressiveEye(32, 25 + stride, 4, 3, 1, eye, InkDark);
            c.DrawExpressiveEye(44, 25 + stride, 4, 3, -1, eye, InkDark);
            c.DrawExpressiveEye(38, 29 + stride, 3, 2, 1, ColorRamp.Hex(0xFDE047), Color.clear);
            if (atk > 0) { c.DrawCrystalSpike(35, 19, 33, 9, 2.2f, BoneRamp, 4); c.DrawCrystalSpike(45, 19, 47, 9, 2.2f, BoneRamp, 4); }
        }

        private static void DrawLizard80(PixelArtCanvas c, int stride, int atk)
        {
            var scales = new ColorRamp(0x052E16, 0x14532D, 0x16A34A, 0x4ADE80, 0xBBF7D0);
            var spine = new ColorRamp(0x1A2E05, 0x3F6212, 0x84CC16, 0xBEF264, 0xFFFFFF);
            c.DrawChibiFeet(37, 10, 9, 7, 6, scales, spine, stride, 1);
            c.DrawQuadraticBlade(new Vector2(28, 22 + stride), new Vector2(12, 18 + stride), new Vector2(7, 35 + stride), 4.8f, 1.1f, scales, 1, 16);
            c.FillEllipseShaded(36, 27 + stride, 14, 12, scales, 2, true);
            c.FillEllipseShaded(38, 25 + stride, 8, 6, spine, 2);
            c.ApplySurfaceTexture(2, scales.deep, spine.midHi, 19);
            // Đầu thằn lằn chồm về trước + mõm há nanh sắc
            c.FillChibiDome(48, 45 + stride, 13, 11, scales, 3);
            c.FillBevelBox(59, 43 + stride, 9, 6, 3, scales, 3);
            c.FillRectShaded(53, 38 + stride, 67, 42 + stride, InkRamp, 4);
            c.DrawCrystalSpike(63, 42 + stride, 63, 38 + stride, 1.5f, BoneRamp, 4);
            for (int i = 0; i < 4; i++)
                c.DrawCrystalSpike(28 + i * 5, 34 + i * 4 + stride, 17 + i * 5, 42 + i * 5 + stride, 3.4f, spine, 4);
            c.DrawExpressiveEye(46, 46 + stride, 4, 3, -1, ColorRamp.Hex(0xFACC15), InkDark);
            if (atk > 0) { c.FillEllipseShaded(69, 40, 5, 4, spine, 5, true); c.AddMagicMote(74, 44, Color.white, spine.midHi); }
        }

        private static void DrawKnight80(PixelArtCanvas c, ColorRamp steel, ColorRamp plume, bool hasShield, bool spectral, int stride, int atk)
        {
            var dk = new ColorRamp(0x090710, 0x0F172A, 0x1E293B, 0x334155, 0x475569);
            c.DrawChibiFeet(40, 10, 8, 8, 6, dk, steel, stride, 1);
            c.FillSculptedTorso(40, 16 + stride, 37 + stride, 12, 16, steel, 2);
            c.DrawBeltAndBuckle(40, 21 + stride, 13, LeatherRamp, GoldRamp, 3);
            c.FillEllipseShaded(24, 34 + stride, 5, 4, steel, 3);
            c.FillEllipseShaded(56, 34 + stride, 5, 4, steel, 3);
            // Mũ giáp sắt tròn + khe mắt + mào lông cong
            c.FillChibiDome(40, 48 + stride, 14, 13, steel, 4);
            c.DrawQuadraticBlade(new Vector2(40, 60 + stride), new Vector2(34, 72 + stride), new Vector2(21, 69 + stride), 5.2f, 1.5f, plume, 5, 16);
            c.FillRectShaded(30, 41 + stride, 50, 46 + stride, dk, 6);
            Color eyeCol = spectral ? ColorRamp.Hex(0x38BDF8) : ColorRamp.Hex(0xEF4444);
            c.DrawExpressiveEye(33, 42 + stride, 3, 3, 1, eyeCol, Color.clear);
            c.DrawExpressiveEye(44, 42 + stride, 3, 3, -1, eyeCol, Color.clear);
            if (hasShield)
            {
                c.FillBevelBox(17, 29 + stride, 7, 11, 2, steel, 7);
                c.FillBevelBox(17, 29 + stride, 5, 8, 1, plume, 7);
                c.FillRectShaded(12, 28 + stride, 22, 30 + stride, GoldRamp, 7);
            }
            int ay = atk * 7;
            c.DrawOrnateSword(new Vector2(58, 20 + ay), new Vector2(69, 60 + ay), 3.4f, spectral ? plume : SteelRamp, GoldRamp, 8);
            if (spectral) c.AddMagicMote(68, 62 + ay, Color.white, eyeCol);
        }

        private static void DrawSkeletonWarrior80(PixelArtCanvas c, int stride, int atk)
        {
            var iron = new ColorRamp(0x090710, 0x1E293B, 0x334155, 0x475569, 0x64748B);
            c.DrawChibiFeet(40, 10, 8, 6, 6, BoneRamp, iron, stride, 1);
            c.FillSculptedTorso(40, 16 + stride, 37 + stride, 10, 15, iron, 2, true);
            for (int y = 24; y <= 34; y += 5) c.DrawCapsule(32, y + stride, 48, y + stride, 1.8f, 1.8f, BoneRamp, 3);
            c.DrawBeltAndBuckle(40, 20 + stride, 11, LeatherRamp, SteelRamp, 3);
            c.FillEllipseShaded(24, 34 + stride, 5, 4, iron, 3);
            c.FillEllipseShaded(56, 34 + stride, 5, 4, iron, 3);
            // Hộp sọ trần lộ hốc mũi & hàm răng + mũ sắt sừng nhỏ
            c.FillChibiDome(40, 47 + stride, 12, 12, BoneRamp, 4);
            c.FillRectShaded(35, 37 + stride, 45, 41 + stride, BoneRamp, 4);
            c.FillPoly(new[] { new Vector2(27, 51 + stride), new Vector2(53, 51 + stride), new Vector2(49, 61 + stride), new Vector2(31, 61 + stride) }, iron, 5);
            c.DrawCrystalSpike(30, 56 + stride, 20, 67 + stride, 3.0f, SteelRamp, 5);
            c.DrawCrystalSpike(50, 56 + stride, 60, 67 + stride, 3.0f, SteelRamp, 5);
            c.DrawExpressiveEye(33, 45 + stride, 4, 4, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(43, 45 + stride, 4, 4, -1, ColorRamp.Hex(0xEF4444), InkDark);
            c.Plot(40, 43 + stride, InkDark, 6);
            c.Plot(38, 39 + stride, InkDark, 6); c.Plot(42, 39 + stride, InkDark, 6);
            int ay = atk * 7;
            c.DrawOrnateSword(new Vector2(58, 22 + ay), new Vector2(69, 61 + ay), 3.8f, SteelRamp, LeatherRamp, 7);
        }

        private static void DrawCharger80(PixelArtCanvas c, int stride, int atk)
        {
            var armor = SteelRamp;
            var red = new ColorRamp(0x450A0A, 0x7F1D1D, 0xDC2626, 0xEF4444, 0xFCA5A5);
            c.DrawChibiFeet(40, 10, 10, 9, 7, armor, GoldRamp, stride, 1);
            c.FillSculptedTorso(40, 17 + stride, 41 + stride, 17, 22, armor, 2);
            c.FillRectShaded(37, 22 + stride, 43, 40 + stride, red, 3);
            c.FillRectShaded(24, 30 + stride, 56, 35 + stride, GoldRamp, 3);
            c.DrawBeltAndBuckle(40, 22 + stride, 18, LeatherRamp, GoldRamp, 3);
            c.FillEllipseShaded(20, 37 + stride, 6, 6, armor, 3, true);
            c.FillEllipseShaded(60, 37 + stride, 6, 6, armor, 3, true);
            c.FillChibiDome(40, 50 + stride, 14, 11, armor, 4);
            c.FillRectShaded(32, 43 + stride, 48, 48 + stride, new ColorRamp(0x090710, 0x0F172A, 0x1E293B, 0x1E293B), 5);
            c.DrawQuadraticBlade(new Vector2(26, 52 + stride), new Vector2(13, 55 + stride), new Vector2(11, 71 + stride), 4.6f, 1.0f, GoldRamp, 5, 16);
            c.DrawQuadraticBlade(new Vector2(54, 52 + stride), new Vector2(67, 55 + stride), new Vector2(69, 71 + stride), 4.6f, 1.0f, GoldRamp, 5, 16);
            c.DrawExpressiveEye(32, 45 + stride, 4, 3, 1, ColorRamp.Hex(0xEF4444), Color.clear);
            c.DrawExpressiveEye(44, 45 + stride, 4, 3, -1, ColorRamp.Hex(0xEF4444), Color.clear);
            if (atk > 0) c.AddMagicMote(40, 28, GoldRamp.spec, ColorRamp.Hex(0xF97316));
        }

        private static void DrawArcher80(PixelArtCanvas c, int stride, int atk)
        {
            var cloak = new ColorRamp(0x090D16, 0x1E293B, 0x334155, 0x475569, 0x64748B);
            c.DrawCapsule(26, 26 + stride, 21, 50 + stride, 3.2f, 2.5f, LeatherRamp, 1);
            c.FillRectShaded(19, 49 + stride, 24, 53 + stride, BoneRamp, 1);
            c.DrawChibiFeet(40, 10, 6, 6, 6, cloak, SteelRamp, stride, 1);
            c.FillSculptedTorso(40, 16 + stride, 37 + stride, 11, 14, cloak, 2, true);
            c.DrawBeltAndBuckle(40, 21 + stride, 11, LeatherRamp, SteelRamp, 3);
            c.FillChibiDome(40, 46 + stride, 12, 11, BoneRamp, 4);
            c.FillPoly(new[] { new Vector2(26, 47 + stride), new Vector2(40, 65 + stride), new Vector2(54, 47 + stride), new Vector2(48, 51 + stride), new Vector2(32, 51 + stride) }, cloak, 5);
            c.DrawExpressiveEye(33, 44 + stride, 4, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(43, 44 + stride, 4, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawQuadraticBlade(new Vector2(58, 19 + stride), new Vector2(70, 34 + stride), new Vector2(58, 49 + stride), 2.2f, 2.2f, LeatherRamp, 6, 16);
            c.DrawCapsule(58, 19 + stride, 58, 49 + stride, 0.5f, 0.5f, BoneRamp, 6);
            if (atk > 0) c.DrawCapsule(49, 34 + stride, 72, 34 + stride, 1.2f, 0.6f, BoneRamp, 7);
        }

        private static void DrawCultistMob80(PixelArtCanvas c, ColorRamp cloak, ColorRamp magic, bool emberCenser, int stride, int atk)
        {
            c.FillSculptedTorso(40, 10 + stride, 40 + stride, 16, 13, cloak, 1, true);
            c.DrawBeltAndBuckle(40, 23 + stride, 13, LeatherRamp, GoldRamp, 2);
            c.FillPoly(new[] { new Vector2(24, 41 + stride), new Vector2(40, 67 + stride), new Vector2(56, 41 + stride) }, cloak, 3, true);
            c.FillChibiDome(40, 44 + stride, 10, 8, new ColorRamp(0x06040C, 0x090710, 0x090710, 0x090710), 4);
            c.DrawExpressiveEye(33, 43 + stride, 3, 4, 1, magic.midHi, Color.clear);
            c.DrawExpressiveEye(44, 43 + stride, 3, 4, -1, magic.midHi, Color.clear);
            int ay = atk * 6;
            c.DrawCapsule(58, 15 + stride, 63, 48 + stride + ay, 1.8f, 1.6f, LeatherRamp, 5);
            if (emberCenser)
                c.FillEllipseShaded(64, 38 + ay, 6, 7, magic, 6, true);
            else
                c.DrawCrystalSpike(63, 46 + stride + ay, 65, 64 + stride + ay, 5.0f, magic, 6);
            c.AddMagicMote(68, 56 + ay, Color.white, magic.midHi);
        }

        private static void DrawPirate80(PixelArtCanvas c, int stride, int atk)
        {
            var shirt = new ColorRamp(0x1E1B4B, 0x1E3A8A, 0x1D4ED8, 0x3B82F6, 0x93C5FD);
            var bandana = new ColorRamp(0x450A0A, 0x7F1D1D, 0xDC2626, 0xEF4444, 0xFCA5A5);
            var skin = new ColorRamp(0x7C2D12, 0xB45309, 0xF59E0B, 0xFDBA74, 0xFED7AA);
            c.DrawChibiFeet(40, 10, 7, 7, 6, LeatherRamp, GoldRamp, stride, 1);
            c.FillSculptedTorso(40, 16 + stride, 36 + stride, 11, 14, shirt, 2, true);
            c.FillRectShaded(30, 26 + stride, 50, 29 + stride, BoneRamp, 2);
            c.FillRectShaded(31, 32 + stride, 49, 34 + stride, BoneRamp, 2);
            c.DrawBeltAndBuckle(40, 21 + stride, 12, LeatherRamp, GoldRamp, 3);
            c.DrawQuadraticBlade(new Vector2(24, 30 + stride), new Vector2(14, 24 + stride), new Vector2(18, 16 + stride), 2.5f, 1.0f, SteelRamp, 3, 12);
            c.FillChibiDome(40, 47 + stride, 13, 11, skin, 4);
            c.FillBevelBox(40, 56 + stride, 14, 5, 3, bandana, 5);
            c.DrawQuadraticBlade(new Vector2(28, 55 + stride), new Vector2(20, 50 + stride), new Vector2(18, 41 + stride), 3.0f, 1.0f, bandana, 5, 10);
            c.DrawExpressiveEye(32, 46 + stride, 4, 3, 1, Color.black, InkDark);
            c.FillBevelBox(46, 47 + stride, 4, 3, 1, new ColorRamp(0x090710, 0x0F172A, 0x1E293B, 0x334155), 6);
            c.DrawQuadraticBlade(new Vector2(56, 22 + stride + atk * 6), new Vector2(67, 36 + stride + atk * 6), new Vector2(70, 56 + stride + atk * 6), 4.2f, 1.2f, SteelRamp, 7, 16);
            c.FillEllipseShaded(57, 22 + stride + atk * 6, 4, 4, GoldRamp, 8, true);
        }

        private static void DrawCrab80(PixelArtCanvas c, int stride, int atk)
        {
            var shell = new ColorRamp(0x450A0A, 0x7F1D1D, 0xDC2626, 0xF97316, 0xFDBA74);
            for (int k = 0; k < 3; k++)
            {
                c.DrawCapsule(24, 17 + k * 5, 10, 12 + k * 5 + stride, 2.5f, 1.3f, shell, 1);
                c.DrawCapsule(56, 17 + k * 5, 70, 12 + k * 5 + stride, 2.5f, 1.3f, shell, 1);
            }
            c.FillChibiDome(40, 29 + stride, 20, 13, shell, 2);
            c.ApplySurfaceTexture(2, shell.deep, GoldRamp.midHi, 25);
            // Càng cua cong sắc bén kiểu Dead Cells / Soul Knight
            int ay = atk * 6;
            c.DrawCapsule(24, 35 + stride, 16, 43 + stride + ay, 3.0f, 3.0f, shell, 3);
            c.DrawQuadraticBlade(new Vector2(17, 43 + stride + ay), new Vector2(7, 49 + stride + ay), new Vector2(14, 60 + stride + ay), 4.8f, 1.1f, shell, 3, 14);
            c.DrawQuadraticBlade(new Vector2(17, 43 + stride + ay), new Vector2(21, 51 + stride + ay), new Vector2(16, 59 + stride + ay), 3.4f, 0.9f, GoldRamp, 3, 12);
            c.DrawCapsule(56, 35 + stride, 64, 43 + stride + ay, 3.0f, 3.0f, shell, 3);
            c.DrawQuadraticBlade(new Vector2(63, 43 + stride + ay), new Vector2(73, 49 + stride + ay), new Vector2(66, 60 + stride + ay), 4.8f, 1.1f, shell, 3, 14);
            c.DrawQuadraticBlade(new Vector2(63, 43 + stride + ay), new Vector2(59, 51 + stride + ay), new Vector2(64, 59 + stride + ay), 3.4f, 0.9f, GoldRamp, 3, 12);
            c.DrawExpressiveEye(31, 39 + stride, 4, 4, 1, ColorRamp.Hex(0xFACC15), InkDark);
            c.DrawExpressiveEye(45, 39 + stride, 4, 4, -1, ColorRamp.Hex(0xFACC15), InkDark);
        }

        private static void DrawPuffer80(PixelArtCanvas c, int stride, int atk)
        {
            var body = new ColorRamp(0x0C4A6E, 0x0369A1, 0x0EA5E9, 0x7DD3FC, 0xFFFFFF);
            var spine = new ColorRamp(0x1A2E05, 0x365314, 0x65A30D, 0xBEF264, 0xFFFFFF);
            float r = 16 + atk * 3;
            for (int a = 0; a < 360; a += 45)
            {
                float rad = a * Mathf.Deg2Rad;
                c.DrawCrystalSpike(40 + Mathf.Cos(rad) * (r - 2), 35 + stride + Mathf.Sin(rad) * (r - 2),
                                   40 + Mathf.Cos(rad) * (r + 11), 35 + stride + Mathf.Sin(rad) * (r + 11), 3.4f, spine, 1);
            }
            c.FillEllipseShaded(40, 35 + stride, r, r - 1, body, 2, true);
            c.DrawExpressiveEye(31, 36 + stride, 4, 3, 1, ColorRamp.Hex(0xFEF08A), InkDark);
            c.DrawExpressiveEye(45, 36 + stride, 4, 3, -1, ColorRamp.Hex(0xFEF08A), InkDark);
        }

        private static void DrawWisp80(PixelArtCanvas c, ColorRamp fire, int stride, int atk)
        {
            c.DrawCrystalSpike(40, 28 + stride, 40, 70 + stride, 16f, fire, 1);
            c.FillEllipseShaded(40, 35 + stride, 15 + atk * 2, 15 + atk * 2, fire, 2, true);
            c.DrawExpressiveEye(32, 35 + stride, 4, 5, 1, ColorRamp.Hex(0x090D16), Color.clear);
            c.DrawExpressiveEye(44, 35 + stride, 4, 5, -1, ColorRamp.Hex(0x090D16), Color.clear);
            c.AddMagicMote(16, 44 - stride, Color.white, fire.midHi);
            c.AddMagicMote(64, 32 + stride, Color.white, fire.midHi);
        }

        private static void DrawSpecter80(PixelArtCanvas c, int stride, int atk)
        {
            var ghost = new ColorRamp(0x475569, 0x64748B, 0xCBD5E1, 0xF8FAFC, 0xFFFFFF);
            c.FillPoly(new[] {
                new Vector2(20, 16 + stride), new Vector2(28, 9 + stride), new Vector2(35, 18 + stride),
                new Vector2(40, 9 + stride), new Vector2(45, 18 + stride), new Vector2(52, 9 + stride),
                new Vector2(60, 16 + stride), new Vector2(56, 48 + stride), new Vector2(24, 48 + stride)
            }, ghost, 1, true);
            c.FillChibiDome(40, 48 + stride, 16, 16, ghost, 1);
            c.DrawExpressiveEye(31, 46 + stride, 4, 5, 1, ColorRamp.Hex(0xEF4444), Color.clear);
            c.DrawExpressiveEye(45, 46 + stride, 4, 5, -1, ColorRamp.Hex(0xEF4444), Color.clear);
            c.FillRectShaded(35, 34 + stride, 45, 38 + stride, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 3);
        }

        private static void DrawPumpkin80(PixelArtCanvas c, int stride, int atk)
        {
            var cloak = new ColorRamp(0x0F172A, 0x1E1B4B, 0x312E81, 0x4338CA, 0x6366F1);
            var pump = new ColorRamp(0x7C2D12, 0x9A3412, 0xEA580C, 0xFB923C, 0xFDE047);
            var scarf = new ColorRamp(0x450A0A, 0x7F1D1D, 0xDC2626, 0xF87171, 0xFECACA);
            c.FillSculptedTorso(40, 10 + stride, 40 + stride, 17, 13, cloak, 1, true);
            c.DrawBeltAndBuckle(40, 22 + stride, 14, LeatherRamp, GoldRamp, 2);
            c.FillBevelBox(40, 38 + stride, 15, 4, 2, scarf, 2);
            c.DrawQuadraticBlade(new Vector2(28, 38 + stride), new Vector2(18, 30 + stride), new Vector2(15, 19 + stride), 3.2f, 1.2f, scarf, 2, 10);
            c.FillChibiDome(40, 49 + stride, 16, 13, pump, 3);
            c.DrawCapsule(33, 39 + stride, 33, 59 + stride, 1.1f, 0.8f, new ColorRamp(0x7C2D12, 0x7C2D12, 0x9A3412, 0x9A3412), 3);
            c.DrawCapsule(47, 39 + stride, 47, 59 + stride, 1.1f, 0.8f, new ColorRamp(0x7C2D12, 0x7C2D12, 0x9A3412, 0x9A3412), 3);
            c.DrawCrystalSpike(40, 60 + stride, 44, 71 + stride, 3.5f, new ColorRamp(0x052E16, 0x14532D, 0x16A34A, 0x4ADE80, 0x86EFAC), 4);
            c.DrawExpressiveEye(31, 49 + stride, 5, 4, 1, ColorRamp.Hex(0xFEF08A), Color.clear);
            c.DrawExpressiveEye(44, 49 + stride, 5, 4, -1, ColorRamp.Hex(0xFEF08A), Color.clear);
            c.FillRectShaded(31, 39 + stride, 49, 43 + stride, new ColorRamp(0xFEF08A, 0xFEF08A, 0xFFFFFF, 0xFFFFFF), 5);
            c.Plot(35, 40 + stride, InkDark, 6); c.Plot(40, 42 + stride, InkDark, 6); c.Plot(45, 40 + stride, InkDark, 6);
            if (atk > 0) c.DrawQuadraticBlade(new Vector2(58, 20), new Vector2(67, 46), new Vector2(56, 65), 2.8f, 0.9f, SteelRamp, 6, 16);
        }

        private static void DrawBat80(PixelArtCanvas c, int stride, int atk)
        {
            var wing = new ColorRamp(0x0F172A, 0x1E1B4B, 0x4338CA, 0x818CF8, 0xC7D2FE);
            int flap = stride * 3 - atk * 5;
            c.DrawBatWing(34, 39, 6, 51 + flap, 37 + flap, wing, wing, 1);
            c.DrawBatWing(46, 39, 74, 51 + flap, 37 + flap, wing, wing, 1);
            c.FillChibiDome(40, 36, 10, 11, wing, 2, true);
            c.DrawCrystalSpike(33, 45, 30, 58, 2.8f, wing, 3);
            c.DrawCrystalSpike(47, 45, 50, 58, 2.8f, wing, 3);
            c.DrawExpressiveEye(33, 36, 4, 3, 1, ColorRamp.Hex(0xF43F5E), InkDark);
            c.DrawExpressiveEye(43, 36, 4, 3, -1, ColorRamp.Hex(0xF43F5E), InkDark);
        }

        private static void DrawSlime80(PixelArtCanvas c, ColorRamp jelly, Color core, bool magma, int stride, int atk)
        {
            float sx = 22 + atk * 4, sy = 16 - atk * 2;
            c.FillChibiDome(40, 28 + stride, sx, sy, jelly, 1);
            c.FillEllipseShaded(28, 35 + stride, 6, 4, new ColorRamp(jelly.midHi, Color.white, Color.white, Color.white), 2);
            c.FillEllipseShaded(40, 26 + stride, 5, 5, new ColorRamp(core, core, Color.white, Color.white), 2);
            c.DrawExpressiveEye(30, 30 + stride, 5, 4, 1, magma ? ColorRamp.Hex(0xFEF08A) : Color.black, InkDark);
            c.DrawExpressiveEye(45, 30 + stride, 5, 4, -1, magma ? ColorRamp.Hex(0xFEF08A) : Color.black, InkDark);
        }

        private static void DrawGolemMob80(PixelArtCanvas c, ColorRamp stone, ColorRamp core, int variant, int stride, int atk)
        {
            var leaf = new ColorRamp(0x052E16, 0x15803D, 0x22C55E, 0x4ADE80, 0xBBF7D0);
            c.DrawChibiFeet(40, 10, 10, 9, 8, stone, core, stride, 1);
            c.FillSculptedTorso(40, 18 + stride, 44 + stride, 16, 20, stone, 2);
            c.ApplySurfaceTexture(2, stone.deep, variant == 0 ? ColorRamp.Hex(0x4ADE80) : core.midHi, 13);
            if (variant == 1)
            {
                // Barricade Golem: khiên thép chằng đinh tán trước ngực
                c.FillBevelBox(40, 31 + stride, 13, 10, 3, SteelRamp, 3);
                c.FillRectShaded(28, 30 + stride, 52, 33 + stride, core, 3);
            }
            c.FillChibiDome(40, 53 + stride, 13, 10, stone, 3);
            if (variant == 0)
            {
                // Jungle Golem: tán lá xanh phủ đầu & dây leo vai
                c.FillChibiDome(40, 61 + stride, 14, 6, leaf, 4, true);
                c.DrawCrystalSpike(24, 42 + stride, 16, 53 + stride, 3.6f, stone, 4);
                c.DrawCrystalSpike(56, 42 + stride, 64, 53 + stride, 3.6f, stone, 4);
            }
            else if (variant == 2)
            {
                // Mini Automaton Golem: ăng-ten + mắt cyclops phát sáng
                c.DrawCapsule(40, 61 + stride, 40, 71 + stride, 1.5f, 1.2f, GoldRamp, 4);
                c.AddMagicMote(40, 72 + stride, Color.white, GoldRamp.midHi);
            }
            c.FillEllipseShaded(40, 31 + stride, 5, 5, core, 4, true);
            c.FillRectShaded(30, 49 + stride, 50, 54 + stride, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 4);
            if (variant == 2)
                c.FillEllipseShaded(40, 51 + stride, 5, 3, core, 5, true);
            else
            {
                c.DrawExpressiveEye(32, 50 + stride, 5, 3, 1, core.spec, Color.clear);
                c.DrawExpressiveEye(43, 50 + stride, 5, 3, -1, core.spec, Color.clear);
            }
            c.FillBevelBox(14, 27 + stride + atk * 8, 6, 11, 2, stone, 5);
            c.FillBevelBox(66, 27 + stride + atk * 8, 6, 11, 2, stone, 5);
            if (variant == 1)
            {
                c.DrawCrystalSpike(10, 27 + stride + atk * 8, 4, 27 + stride + atk * 8, 2.5f, SteelRamp, 6);
                c.DrawCrystalSpike(70, 27 + stride + atk * 8, 76, 27 + stride + atk * 8, 2.5f, SteelRamp, 6);
            }
        }

        private static void DrawImp80(PixelArtCanvas c, int stride, int atk)
        {
            var skin = new ColorRamp(0x450A0A, 0x7F1D1D, 0xDC2626, 0xEF4444, 0xFCA5A5);
            c.DrawChibiFeet(40, 10, 7, 6, 6, skin, GoldRamp, stride, 1);
            c.FillSculptedTorso(40, 16 + stride, 36 + stride, 9, 13, skin, 2);
            c.DrawBeltAndBuckle(40, 21 + stride, 10, LeatherRamp, GoldRamp, 3);
            c.FillChibiDome(40, 47 + stride, 12, 11, skin, 4);
            c.DrawQuadraticBlade(new Vector2(30, 55 + stride), new Vector2(22, 61 + stride), new Vector2(20, 71 + stride), 3.2f, 0.8f, GoldRamp, 5, 12);
            c.DrawQuadraticBlade(new Vector2(50, 55 + stride), new Vector2(58, 61 + stride), new Vector2(60, 71 + stride), 3.2f, 0.8f, GoldRamp, 5, 12);
            c.DrawExpressiveEye(32, 46 + stride, 4, 3, 1, ColorRamp.Hex(0xFEF08A), InkDark);
            c.DrawExpressiveEye(44, 46 + stride, 4, 3, -1, ColorRamp.Hex(0xFEF08A), InkDark);
            int ay = atk * 7;
            c.DrawCapsule(60, 14 + ay, 65, 56 + ay, 1.8f, 1.6f, GoldRamp, 6);
            c.DrawCrystalSpike(59, 54 + ay, 56, 67 + ay, 2.2f, GoldRamp, 6);
            c.DrawCrystalSpike(65, 56 + ay, 65, 70 + ay, 2.4f, GoldRamp, 6);
            c.DrawCrystalSpike(69, 54 + ay, 73, 66 + ay, 2.2f, GoldRamp, 6);
        }

        // =====================================================================
        // 9 BOSS ĐỘC BẢN 128x128 (Ngôn ngữ Soul Knight / Dead Cells hiện đại!)
        // =====================================================================
        private static void DrawBossColossus128(PixelArtCanvas c, BiomeTheme biome, int dy, int atk)
        {
            var stone = SteelRamp;
            var core = new ColorRamp(0x0C4A6E, 0x0369A1, 0x0EA5E9, 0x7DD3FC, 0xFFFFFF);
            if (biome == BiomeTheme.FROZEN) { stone = new ColorRamp(0x082F49, 0x0C4A6E, 0x0284C7, 0x38BDF8, 0xE0F2FE); core = GoldRamp; }
            else if (biome == BiomeTheme.HELL) { stone = new ColorRamp(0x1F0909, 0x450A0A, 0x7F1D1D, 0xB91C1C, 0xEF4444); core = new ColorRamp(0x9A3412, 0xEA580C, 0xF97316, 0xFACC15, 0xFFFFFF); }
            else if (biome == BiomeTheme.JUNGLE) { stone = new ColorRamp(0x1A2E05, 0x273022, 0x4B5940, 0x71855E, 0xA3B88C); core = new ColorRamp(0x052E16, 0x15803D, 0x22C55E, 0x4ADE80, 0xBBF7D0); }

            // Vòng cổ ngữ Zulan Colossus chạm khắc + 2 vệ tinh nổi
            for (int a = -12; a <= 192; a += 3)
            {
                float rad = a * Mathf.Deg2Rad;
                c.FillBevelBox(64 + Mathf.Cos(rad) * (48 + atk * 4), 68 + Mathf.Sin(rad) * (45 + atk * 4), 3.0f, 3.0f, 1, GoldRamp, 1);
            }
            c.DrawCrystalSpike(18, 92 + dy, 18, 108 + dy, 5f, core, 1);
            c.DrawCrystalSpike(110, 92 + dy, 110, 108 + dy, 5f, core, 1);
            c.DrawChibiFeet(64, 10, 20, 15, 14, stone, GoldRamp, 0, 1);
            c.FillSculptedTorso(64, 24 + dy, 74 + dy, 25, 33, stone, 2);
            c.ApplySurfaceTexture(2, stone.deep, GoldRamp.midHi, 17);
            // Khe nứt năng lượng cổ đại tỏa từ lõi ngực
            c.DrawCapsule(64, 51 + dy, 43, 66 + dy, 1.5f, 0.8f, core, 3);
            c.DrawCapsule(64, 51 + dy, 85, 66 + dy, 1.5f, 0.8f, core, 3);
            c.DrawCapsule(64, 51 + dy, 47, 33 + dy, 1.5f, 0.8f, core, 3);
            c.DrawCapsule(64, 51 + dy, 81, 33 + dy, 1.5f, 0.8f, core, 3);
            c.FillBevelBox(34, 72 + dy, 13, 9, 4, GoldRamp, 3);
            c.FillBevelBox(94, 72 + dy, 13, 9, 4, GoldRamp, 3);
            c.FillEllipseShaded(64, 51 + dy, 11 + atk * 2, 11 + atk * 2, core, 4, true);
            c.AddMagicMote(64, 51 + dy, Color.white, core.midHi);
            // Đầu giáp nặng có mào cổ đại & hốc mắt rune
            c.FillBevelBox(64, 86 + dy, 16, 14, 5, stone, 5);
            c.DrawCrystalSpike(64, 96 + dy, 64, 111 + dy, 4.5f, GoldRamp, 5);
            c.FillRectShaded(52, 80 + dy, 76, 87 + dy, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 6);
            c.DrawExpressiveEye(54, 82 + dy, 6, 3, 1, core.spec, Color.clear);
            c.DrawExpressiveEye(68, 82 + dy, 6, 3, -1, core.spec, Color.clear);
            // Đôi nắm đấm khổng lồ chạm khắc rune
            c.FillBevelBox(17, 40 + dy + atk * 22, 11, 18, 4, stone, 7);
            c.FillBevelBox(111, 40 + dy + atk * 22, 11, 18, 4, stone, 7);
            c.FillRectShaded(10, 29 + dy + atk * 22, 24, 34 + dy + atk * 22, core, 7);
            c.FillRectShaded(104, 29 + dy + atk * 22, 118, 34 + dy + atk * 22, core, 7);
        }

        private static void DrawBossGrandSlime128(PixelArtCanvas c, int dy, int atk)
        {
            var jelly = new ColorRamp(0x450A0A, 0x7F1D1D, 0xDC2626, 0xF87171, 0xFEE2E2);
            var gem = new ColorRamp(0x0284C7, 0x38BDF8, 0xBAE6FD, 0xFFFFFF);
            int sq = atk * 6;
            c.FillChibiDome(64, 44 + dy, 45 + sq, 34 - sq / 2, jelly, 1);
            // Vệt bóng sáng nội tại theo độ cong khối thạch (cùng grp=1 để không bị viền)
            c.DrawCapsule(33, 56 + dy, 43, 66 + dy, 2.8f, 1.8f, new ColorRamp(jelly.midHi, jelly.spec, Color.white, Color.white), 1);
            // Bong bóng & hộp sọ lơ lửng sâu bên trong khối thạch
            c.FillEllipseShaded(91, 46 + dy, 4, 4, new ColorRamp(0x991B1B, 0xF87171, 0xFFFFFF, 0xFFFFFF), 1);
            c.FillChibiDome(29, 43 + dy, 4.5f, 3.5f, BoneRamp, 1);
            c.DrawExpressiveEye(41, 52 + dy, 10, 6, 1, ColorRamp.Hex(0xFACC15), InkDark);
            c.DrawExpressiveEye(77, 52 + dy, 10, 6, -1, ColorRamp.Hex(0xFACC15), InkDark);
            c.FillBevelBox(64, 27 + dy, 25, 8, 4, new ColorRamp(0x1E0808, 0x2B0909, 0x2B0909, 0x2B0909), 4);
            for (int x = 44; x <= 84; x += 8) c.DrawCrystalSpike(x, 34 + dy, x, 25 + dy, 2.8f, BoneRamp, 5);
            int cy = 77 + dy - sq;
            c.FillBevelBox(64, cy + 4, 28, 5, 2, GoldRamp, 6);
            c.DrawCrystalSpike(41, cy + 8, 36, cy + 28, 6f, GoldRamp, 6);
            c.DrawCrystalSpike(53, cy + 8, 51, cy + 25, 4.5f, GoldRamp, 6);
            c.DrawCrystalSpike(64, cy + 8, 64, cy + 34, 7f, GoldRamp, 6);
            c.DrawCrystalSpike(75, cy + 8, 77, cy + 25, 4.5f, GoldRamp, 6);
            c.DrawCrystalSpike(87, cy + 8, 92, cy + 28, 6f, GoldRamp, 6);
            c.FillEllipseShaded(48, cy + 4, 3, 3, gem, 7, true);
            c.FillEllipseShaded(64, cy + 5, 4.5f, 4.5f, gem, 7, true);
            c.FillEllipseShaded(80, cy + 4, 3, 3, gem, 7, true);
        }

        private static void DrawBossDeath128(PixelArtCanvas c, int dy, int atk)
        {
            var cloak = new ColorRamp(0x0F071E, 0x2E1065, 0x581C87, 0x9333EA, 0xC084FC);
            var blade = new ColorRamp(0x0F766E, 0x0D9488, 0x2DD4BF, 0x99F6E4, 0xFFFFFF);
            // Tà áo choàng rách tự nhiên nhiều độ dài (thay cho hàng rào răng cưa đều)
            c.FillPoly(new[] {
                new Vector2(28, 12 + dy), new Vector2(39, 21 + dy), new Vector2(49, 7 + dy),
                new Vector2(58, 19 + dy), new Vector2(67, 9 + dy), new Vector2(78, 22 + dy),
                new Vector2(90, 8 + dy), new Vector2(101, 17 + dy),
                new Vector2(83, 76 + dy), new Vector2(45, 76 + dy)
            }, cloak, 1, true);
            c.DrawCapsule(64, 29 + dy, 64, 72 + dy, 3.2f, 3.2f, BoneRamp, 2);
            for (int y = 37; y <= 63; y += 6) c.DrawCapsule(49, y + dy, 79, y + dy, 2.8f, 2.8f, BoneRamp, 2);
            c.FillEllipseShaded(49, 73 + dy, 5, 4, GoldRamp, 3, true);
            c.FillEllipseShaded(79, 73 + dy, 5, 4, GoldRamp, 3, true);
            // Mũ trùm rũ cong kiểu Tử Thần che bóng hốc mắt + cặp sừng xương
            c.FillChibiDome(64, 83 + dy, 13, 12, BoneRamp, 3);
            c.FillChibiDome(64, 92 + dy, 19, 13, cloak, 4);
            c.DrawQuadraticBlade(new Vector2(64, 102 + dy), new Vector2(67, 117 + dy), new Vector2(84, 111 + dy), 8.2f, 1.4f, cloak, 4, 14);
            c.DrawCrystalSpike(47, 89 + dy, 35, 105 + dy, 3.5f, BoneRamp, 5);
            c.DrawCrystalSpike(81, 89 + dy, 93, 105 + dy, 3.5f, BoneRamp, 5);
            c.DrawExpressiveEye(54, 82 + dy, 5, 4, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(69, 82 + dy, 5, 4, -1, ColorRamp.Hex(0xEF4444), InkDark);
            // Đại lưỡi hái 2 đầu khổng lồ + ma lửa hồn
            int ay = atk * 18;
            c.DrawCapsule(18, 22 + ay, 105, 96 - ay / 2, 2.8f, 2.8f, BoneRamp, 5);
            c.DrawQuadraticBlade(new Vector2(102, 93 - ay / 2), new Vector2(118, 112 - ay / 2), new Vector2(64, 119 - ay / 2), 8.2f, 1.2f, blade, 6, 32);
            c.DrawQuadraticBlade(new Vector2(21, 24 + ay), new Vector2(8, 12 + ay), new Vector2(43, 8 + ay), 6.8f, 1.1f, blade, 6, 28);
            c.AddMagicMote(96, 112 - ay / 2, Color.white, blade.midHi);
            c.AddMagicMote(27, 45 - dy, Color.white, blade.midHi);
        }

        private static void DrawBossVampire128(PixelArtCanvas c, int dy, int atk)
        {
            var wingWeb = new ColorRamp(0x09050E, 0x18181B, 0x450A0A, 0x7F1D1D, 0xDC2626);
            var coat = new ColorRamp(0x090710, 0x18181B, 0x27272A, 0x3F3F46, 0x52525B);
            var crimson = new ColorRamp(0x2B0909, 0x450A0A, 0x991B1B, 0xEF4444, 0xFCA5A5);
            int flap = atk * 10;
            c.DrawBatWing(48, 64 + dy, 7, 94 + dy + flap, 52 + dy, GoldRamp, wingWeb, 1);
            c.DrawBatWing(80, 64 + dy, 121, 94 + dy + flap, 52 + dy, GoldRamp, wingWeb, 1);
            c.DrawChibiFeet(64, 10, 12, 11, 10, SteelRamp, GoldRamp, 0, 1);
            // Áo khoác quý tộc tối màu + áo gi-lê đỏ thẫm hình chữ V + cổ áo dơi dựng đứng
            c.FillSculptedTorso(64, 19 + dy, 72 + dy, 19, 25, coat, 2, true);
            c.FillPoly(new[] { new Vector2(64, 38 + dy), new Vector2(51, 70 + dy), new Vector2(77, 70 + dy) }, crimson, 3, true);
            c.FillEllipseShaded(64, 67 + dy, 4, 5, GoldRamp, 4, true);
            c.DrawBeltAndBuckle(64, 34 + dy, 20, LeatherRamp, GoldRamp, 4);
            c.DrawQuadraticBlade(new Vector2(44, 67 + dy), new Vector2(36, 79 + dy), new Vector2(28, 93 + dy), 5.8f, 1.5f, crimson, 4, 14);
            c.DrawQuadraticBlade(new Vector2(84, 67 + dy), new Vector2(92, 79 + dy), new Vector2(100, 93 + dy), 5.8f, 1.5f, crimson, 4, 14);
            c.FillChibiDome(64, 81 + dy, 13, 12, BoneRamp, 4);
            c.FillPoly(new[] { new Vector2(49, 86 + dy), new Vector2(64, 101 + dy), new Vector2(79, 86 + dy), new Vector2(69, 91 + dy), new Vector2(64, 86 + dy), new Vector2(59, 91 + dy) }, coat, 5);
            c.DrawExpressiveEye(55, 80 + dy, 5, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(68, 80 + dy, 5, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            c.Plot(59, 73 + dy, BoneRamp.spec, 6); c.Plot(69, 73 + dy, BoneRamp.spec, 6);
            c.DrawOrnateSword(new Vector2(97, 30 + dy + atk * 12), new Vector2(101, 104 + dy + atk * 12), 5.2f, crimson, GoldRamp, 7);
        }

        private static void DrawBossConjunctivius128(PixelArtCanvas c, int dy, int atk)
        {
            var body = new ColorRamp(0x1E1B4B, 0x0F766E, 0x0D9488, 0x2DD4BF, 0x99F6E4);
            var purp = new ColorRamp(0x2E1065, 0x581C87, 0x9333EA, 0xC084FC, 0xF3E8FF);
            var toxic = new ColorRamp(0x1A2E05, 0x365314, 0x84CC16, 0xBEF264, 0xFFFFFF);
            for (int k = 0; k < 3; k++)
            {
                float y = 32 + k * 19 + (k % 2 == 0 ? dy : -dy);
                c.DrawCapsule(35, y, 15, y + 13, 4.2f, 3.0f, purp, 1);
                c.DrawCapsule(15, y + 13, 6, y - 12, 3.0f, 1.4f, toxic, 1);
                c.DrawCapsule(93, y, 113, y + 13, 4.2f, 3.0f, purp, 1);
                c.DrawCapsule(113, y + 13, 122, y - 12, 3.0f, 1.4f, toxic, 1);
            }
            c.FillEllipseShaded(64, 60 + dy, 35, 31, body, 2, true);
            c.ApplySurfaceTexture(2, body.deep, purp.midHi, 23);
            c.DrawCrystalSpike(50, 85 + dy, 41, 107 + dy, 6.8f, purp, 3);
            c.DrawCrystalSpike(64, 87 + dy, 64, 115 + dy, 6.0f, SteelRamp, 3);
            c.DrawCrystalSpike(78, 85 + dy, 87, 107 + dy, 6.8f, purp, 3);
            // Đại Nhãn Cầu khổng lồ Conjunctivius + gờ giáp chân mày & nanh hàm dưới
            c.FillEllipseShaded(64, 60 + dy, 18, 16, new ColorRamp(0x1E1B4B, 0x3B0764, 0x581C87, 0x581C87), 4);
            c.FillEllipseShaded(61, 60 + dy, 12, 12, new ColorRamp(0x831843, 0xDB2777, 0xEC4899, 0xF9A8D4, 0xFFFFFF), 5, true);
            c.FillEllipseShaded(61, 60 + dy, 4, 7, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 6);
            c.FillEllipseShaded(68, 65 + dy, 4, 3, new ColorRamp(0xFFFFFF, 0xFFFFFF, 0xFFFFFF, 0xFFFFFF), 7);
            c.DrawQuadraticBlade(new Vector2(46, 68 + dy), new Vector2(64, 77 + dy), new Vector2(82, 68 + dy), 3.6f, 2.6f, purp, 7, 16);
            c.DrawQuadraticBlade(new Vector2(36, 40 + dy), new Vector2(41, 24 + dy), new Vector2(52, 23 + dy - atk * 3), 4.0f, 1.0f, purp, 8, 12);
            c.DrawQuadraticBlade(new Vector2(92, 40 + dy), new Vector2(87, 24 + dy), new Vector2(76, 23 + dy - atk * 3), 4.0f, 1.0f, purp, 8, 12);
            for (int x = 49; x <= 79; x += 7) c.DrawCrystalSpike(x, 35 + dy - atk * 3, x, 26 + dy - atk * 3, 2.6f, toxic, 8);
        }

        private static void DrawBossGrandKnight128(PixelArtCanvas c, int dy, int atk)
        {
            var red = new ColorRamp(0x450A0A, 0x7F1D1D, 0xDC2626, 0xF87171, 0xFECACA);
            c.FillPoly(new[] { new Vector2(36, 20 + dy), new Vector2(92, 20 + dy), new Vector2(86, 76 + dy), new Vector2(42, 76 + dy) }, red, 1, true);
            c.DrawChibiFeet(64, 10, 16, 14, 13, SteelRamp, GoldRamp, 0, 1);
            c.FillSculptedTorso(64, 24 + dy, 74 + dy, 24, 30, SteelRamp, 2);
            c.FillRectShaded(59, 32 + dy, 69, 71 + dy, red, 3);
            c.FillRectShaded(44, 50 + dy, 84, 57 + dy, red, 3);
            c.FillEllipseShaded(35, 69 + dy, 10, 8, GoldRamp, 3, true);
            c.FillEllipseShaded(93, 69 + dy, 10, 8, GoldRamp, 3, true);
            c.DrawBeltAndBuckle(64, 35 + dy, 25, LeatherRamp, GoldRamp, 3);
            c.FillChibiDome(64, 86 + dy, 21, 18, SteelRamp, 4);
            c.DrawQuadraticBlade(new Vector2(64, 102 + dy), new Vector2(56, 119 + dy), new Vector2(36, 116 + dy), 9.5f, 2.8f, red, 5, 18);
            c.FillRectShaded(49, 76 + dy, 79, 84 + dy, new ColorRamp(0x090710, 0x090710, 0x090710, 0x090710), 6);
            c.DrawExpressiveEye(52, 78 + dy, 6, 3, 1, ColorRamp.Hex(0xEF4444), Color.clear);
            c.DrawExpressiveEye(70, 78 + dy, 6, 3, -1, ColorRamp.Hex(0xEF4444), Color.clear);
            // Khe thông khí thẳng đứng trên hàm mũ hiệp sĩ
            for (int x = 54; x <= 74; x += 5) c.FillRectShaded(x, 69 + dy, x + 2, 73 + dy, new ColorRamp(0x090710, 0x090710, 0x1E293B, 0x1E293B), 6);
            c.FillBevelBox(22, 49 + dy, 11, 24, 4, SteelRamp, 7);
            c.FillBevelBox(22, 49 + dy, 7, 17, 2, red, 7);
            c.FillRectShaded(14, 47 + dy, 30, 51 + dy, GoldRamp, 7);
            int ay = atk * 18;
            c.DrawOrnateSword(new Vector2(101, 30 + ay), new Vector2(102, 115 + ay), 6.2f, SteelRamp, GoldRamp, 8);
        }

        private static void DrawBossAnubis128(PixelArtCanvas c, int dy, int atk)
        {
            var lapis = new ColorRamp(0x0F172A, 0x1E3A8A, 0x0284C7, 0x38BDF8, 0xBAE6FD);
            var robe = new ColorRamp(0x090512, 0x1E1B4B, 0x312E81, 0x4338CA, 0x6366F1);
            for (int k = 0; k < 4; k++)
            {
                float yBase = 34 + k * 10 + dy;
                c.DrawQuadraticBlade(new Vector2(42, yBase), new Vector2(23 + k * 3, yBase + 6), new Vector2(8 + k * 2, yBase + 13 + k * 2), 5.2f, 1.4f, GoldRamp, 1, 16);
                c.DrawQuadraticBlade(new Vector2(86, yBase), new Vector2(105 - k * 3, yBase + 6), new Vector2(120 - k * 2, yBase + 13 + k * 2), 5.2f, 1.4f, GoldRamp, 1, 16);
            }
            c.FillSculptedTorso(64, 12 + dy, 74 + dy, 26, 22, robe, 2, true);
            c.DrawBeltAndBuckle(64, 34 + dy, 24, lapis, GoldRamp, 3);
            c.FillBevelBox(64, 58 + dy, 17, 10, 4, GoldRamp, 3);
            c.FillEllipseShaded(64, 58 + dy, 5, 5, new ColorRamp(0x7F1D1D, 0xEF4444, 0xFCA5A5, 0xFFFFFF), 4, true);
            c.FillBevelBox(64, 83 + dy, 22, 17, 6, GoldRamp, 5);
            for (int y = 72; y <= 96; y += 6) c.FillRectShaded(44, y + dy, 84, y + 3 + dy, lapis, 5);
            c.DrawCrystalSpike(50, 96 + dy, 46, 122 + dy, 5.8f, SteelRamp, 6);
            c.DrawCrystalSpike(78, 96 + dy, 82, 122 + dy, 5.8f, SteelRamp, 6);
            c.FillBevelBox(64, 79 + dy, 12, 10, 4, new ColorRamp(0x1C100B, 0x3E2723, 0x5D4037, 0x5D4037), 6);
            c.FillBevelBox(64, 72 + dy, 7, 5, 2, new ColorRamp(0x090710, 0x1C100B, 0x3E2723, 0x5D4037), 7);
            c.FillRectShaded(62, 72 + dy, 66, 85 + dy, GoldRamp, 7);
            c.DrawExpressiveEye(55, 81 + dy, 5, 3, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(68, 81 + dy, 5, 3, -1, ColorRamp.Hex(0xEF4444), InkDark);
            int ay = atk * 9;
            c.DrawCapsule(23, 15 + dy, 23, 88 + dy + ay, 3.0f, 3.0f, GoldRamp, 7);
            c.FillEllipseShaded(23, 95 + dy + ay, 8, 8, new ColorRamp(0x7F1D1D, 0xEF4444, 0xFCA5A5, 0xFFFFFF), 8, true);
            c.AddMagicMote(13, 104 + dy + ay, Color.white, GoldRamp.midHi);
        }

        private static void DrawBossDualBlade128(PixelArtCanvas c, int dy, int atk)
        {
            var suit = new ColorRamp(0x0F0D2E, 0x1E1B4B, 0x312E81, 0x4F46E5, 0x818CF8);
            var blood = new ColorRamp(0x450A0A, 0x7F1D1D, 0xE11D48, 0xFB7185, 0xFFFFFF);
            c.DrawChibiFeet(64, 10, 14, 12, 14, suit, GoldRamp, 2, 1);
            c.FillPoly(new[] { new Vector2(28, 24 + dy), new Vector2(64, 69 + dy), new Vector2(15, 62 + dy) }, blood, 1, true);
            c.DrawQuadraticBlade(new Vector2(65, 72 + dy), new Vector2(92, 77 + dy), new Vector2(117, 68 + dy), 5.0f, 1.4f, blood, 1, 14);
            c.FillSculptedTorso(64, 24 + dy, 72 + dy, 18, 22, suit, 2);
            c.DrawBeltAndBuckle(64, 38 + dy, 20, LeatherRamp, GoldRamp, 3);
            c.FillEllipseShaded(42, 67 + dy, 10, 8, GoldRamp, 3, true);
            c.FillEllipseShaded(86, 67 + dy, 10, 8, GoldRamp, 3, true);
            c.FillChibiDome(64, 85 + dy, 14, 13, SteelRamp, 4);
            c.DrawCrystalSpike(57, 95 + dy, 42, 114 + dy, 6f, BoneRamp, 5);
            c.DrawCrystalSpike(69, 95 + dy, 60, 117 + dy, 6f, BoneRamp, 5);
            c.DrawExpressiveEye(55, 82 + dy, 5, 3, 1, ColorRamp.Hex(0xF43F5E), InkDark);
            c.DrawExpressiveEye(68, 82 + dy, 5, 3, -1, ColorRamp.Hex(0xF43F5E), InkDark);
            c.DrawOrnateSword(new Vector2(49, 69 + dy), new Vector2(8, 102 + dy), 5.0f, GoldRamp, SteelRamp, 6);
            c.DrawOrnateSword(new Vector2(78, 48 + dy), new Vector2(121, 24 + atk * 28), 5.2f, blood, GoldRamp, 7);
        }

        private static void DrawBossGoblinChief128(PixelArtCanvas c, int dy, int atk)
        {
            var skin = new ColorRamp(0x1A2E05, 0x365314, 0x4D7C0F, 0x84CC16, 0xBEF264);
            var cloak = new ColorRamp(0x2B0909, 0x450A0A, 0x991B1B, 0xDC2626, 0xF87171);
            c.DrawChibiFeet(64, 10, 16, 14, 13, LeatherRamp, GoldRamp, 0, 1);
            // Áo choàng thủ lĩnh rộng phủ sau + ngực cơ bắp chằng dây da chữ X
            c.FillPoly(new[] { new Vector2(28, 17 + dy), new Vector2(100, 17 + dy), new Vector2(89, 75 + dy), new Vector2(39, 75 + dy) }, cloak, 1, true);
            c.FillSculptedTorso(64, 24 + dy, 72 + dy, 21, 27, skin, 2);
            c.DrawCapsule(42, 67 + dy, 84, 34 + dy, 3.0f, 3.0f, LeatherRamp, 3);
            c.DrawCapsule(86, 67 + dy, 44, 34 + dy, 3.0f, 3.0f, LeatherRamp, 3);
            c.FillChibiDome(64, 70 + dy, 27, 8, GoldRamp, 4, true);
            c.DrawBeltAndBuckle(64, 34 + dy, 23, LeatherRamp, GoldRamp, 4);
            // Mũ sọ quái thú chạm hốc mắt, sống mũi, nanh & sừng cong
            c.FillChibiDome(64, 83 + dy, 17, 14, skin, 5);
            c.FillBevelBox(64, 92 + dy, 19, 11, 5, BoneRamp, 6);
            c.FillRectShaded(61, 83 + dy, 67, 88 + dy, InkRamp, 6);
            c.DrawCrystalSpike(51, 86 + dy, 51, 79 + dy, 2.2f, BoneRamp, 7);
            c.DrawCrystalSpike(77, 86 + dy, 77, 79 + dy, 2.2f, BoneRamp, 7);
            c.DrawQuadraticBlade(new Vector2(45, 92 + dy), new Vector2(28, 99 + dy), new Vector2(22, 119 + dy), 6.2f, 1.3f, BoneRamp, 6, 16);
            c.DrawQuadraticBlade(new Vector2(83, 92 + dy), new Vector2(100, 99 + dy), new Vector2(106, 119 + dy), 6.2f, 1.3f, BoneRamp, 6, 16);
            c.DrawExpressiveEye(54, 80 + dy, 6, 4, 1, ColorRamp.Hex(0xEF4444), InkDark);
            c.DrawExpressiveEye(68, 80 + dy, 6, 4, -1, ColorRamp.Hex(0xEF4444), InkDark);
            // Quyền trượng đại búa chiến khắc totem vàng (tách gọn khỏi sừng phải)
            int ay = atk * 15;
            c.DrawCapsule(108, 16 + dy + ay, 110, 86 + dy + ay, 3.6f, 3.6f, LeatherRamp, 7);
            c.DrawQuadraticBlade(new Vector2(109, 68 + dy + ay), new Vector2(88, 72 + dy + ay), new Vector2(89, 86 + dy + ay), 6.2f, 2.8f, SteelRamp, 8, 14);
            c.FillBevelBox(110, 76 + dy + ay, 9, 10, 3, GoldRamp, 8);
            c.DrawCrystalSpike(118, 76 + dy + ay, 125, 79 + dy + ay, 3.8f, BoneRamp, 8);
        }

        private static void DrawMobDeath80(PixelArtCanvas c, EnemyType type)
        {
            if (type == EnemyType.SLIME_SPLITTER || type == EnemyType.MAGMA_SLIME)
            {
                var p = type == EnemyType.MAGMA_SLIME
                    ? new ColorRamp(0x450A0A, 0x991B1B, 0xEA580C, 0xF97316, 0xFEF08A)
                    : new ColorRamp(0x052E16, 0x14532D, 0x16A34A, 0x4ADE80, 0xBBF7D0);
                c.FillEllipseShaded(40, 20, 27, 9, p, 1, true);
                return;
            }
            c.FillEllipseShaded(40, 20, 25, 9, SteelRamp, 1);
            c.FillChibiDome(26, 24, 8, 7, BoneRamp, 2);
            c.DrawCapsule(38, 17, 60, 21, 3.0f, 2.4f, BoneRamp, 3);
        }

        private static void DrawBossDeath128(PixelArtCanvas c, EnemyType type)
        {
            if (type == EnemyType.SLIME_KING)
            {
                c.FillEllipseShaded(64, 28, 45, 14, new ColorRamp(0x450A0A, 0x7F1D1D, 0xDC2626, 0xF87171, 0xFEE2E2), 1, true);
                c.FillBevelBox(64, 38, 18, 6, 2, GoldRamp, 2);
                c.DrawCrystalSpike(52, 43, 49, 55, 4f, GoldRamp, 2);
                c.DrawCrystalSpike(64, 43, 64, 58, 4.5f, GoldRamp, 2);
                c.DrawCrystalSpike(76, 43, 79, 55, 4f, GoldRamp, 2);
                return;
            }
            if (type == EnemyType.NECROMANCER)
            {
                var cloak = new ColorRamp(0x0F071E, 0x2E1065, 0x581C87, 0x9333EA, 0xC084FC);
                c.FillEllipseShaded(64, 26, 42, 12, cloak, 1, true);
                c.FillChibiDome(46, 33, 12, 10, BoneRamp, 2);
                c.DrawQuadraticBlade(new Vector2(58, 28), new Vector2(96, 34), new Vector2(106, 52), 5.5f, 1.2f, new ColorRamp(0x0F766E, 0x0D9488, 0x2DD4BF, 0x99F6E4, 0xFFFFFF), 3, 18);
                return;
            }
            if (type == EnemyType.GOBLIN_KING)
            {
                c.FillEllipseShaded(64, 26, 42, 12, new ColorRamp(0x2B0909, 0x450A0A, 0x991B1B, 0xDC2626, 0xF87171), 1, true);
                c.FillBevelBox(54, 34, 15, 9, 4, BoneRamp, 2);
                c.DrawCapsule(72, 24, 104, 36, 3.2f, 3.2f, GoldRamp, 3);
                return;
            }
            if (type == EnemyType.SPIDER_QUEEN)
            {
                var purp = new ColorRamp(0x2E1065, 0x581C87, 0x9333EA, 0xC084FC, 0xF3E8FF);
                c.FillEllipseShaded(64, 28, 42, 13, new ColorRamp(0x1E1B4B, 0x0F766E, 0x0D9488, 0x2DD4BF, 0x99F6E4), 1, true);
                c.FillEllipseShaded(64, 33, 12, 10, new ColorRamp(0x831843, 0xDB2777, 0xEC4899, 0xF9A8D4, 0xFFFFFF), 2, true);
                c.DrawCapsule(24, 20, 42, 34, 3.0f, 2.2f, purp, 3);
                c.DrawCapsule(104, 20, 86, 34, 3.0f, 2.2f, purp, 3);
                return;
            }
            if (type == EnemyType.VAMPIRE_LORD || type == EnemyType.SHADOW_ASSASSIN)
            {
                var crimson = new ColorRamp(0x2B0909, 0x450A0A, 0x991B1B, 0xEF4444, 0xFCA5A5);
                c.FillEllipseShaded(64, 27, 44, 13, new ColorRamp(0x090710, 0x18181B, 0x27272A, 0x3F3F46), 1, true);
                c.DrawOrnateSword(new Vector2(36, 22), new Vector2(96, 46), 4.2f, crimson, GoldRamp, 2);
                return;
            }
            if (type == EnemyType.VOID_CULTIST || type == EnemyType.GOLEM)
            {
                var lapis = new ColorRamp(0x0F172A, 0x1E3A8A, 0x0284C7, 0x38BDF8, 0xBAE6FD);
                c.FillEllipseShaded(64, 27, 43, 13, SteelRamp, 1, true);
                c.FillBevelBox(50, 34, 14, 10, 4, GoldRamp, 2);
                c.FillEllipseShaded(84, 35, 8, 8, lapis, 3, true);
                return;
            }
            c.FillEllipseShaded(64, 29, 42, 14, SteelRamp, 1);
            c.DrawCapsule(29, 26, 99, 32, 6.5f, 3.8f, GoldRamp, 2);
            c.FillBevelBox(64, 33, 13, 9, 4, BoneRamp, 3);
        }
    }
}
