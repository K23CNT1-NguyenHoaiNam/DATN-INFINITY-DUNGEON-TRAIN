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
    /// Động cơ sinh Pixel-Art độ phân giải cao (Quái: 48x48 ppu=24, Boss: 64x64 ppu=18).
    /// Thiết kế theo ngôn ngữ Soul Knight / Dead Cells / Minecraft Dungeons:
    /// đa sắc độ, viền đậm rõ khối, tách biệt TUYỆT ĐỐI giữa quái thường (isBoss=false) và Boss (isBoss=true).
    /// </summary>
    public static class EnemyModelAtlas
    {
        private static readonly Dictionary<string, EnemyModelSet> Cache = new Dictionary<string, EnemyModelSet>();

        public static EnemyModelSet GetModelSet(EnemyType type, bool isBoss, BiomeTheme biome)
        {
            string key = isBoss
                ? (type == EnemyType.GOLEM ? $"BOSS_{type}_{biome}" : $"BOSS_{type}")
                : $"MOB_{type}";

            if (Cache.TryGetValue(key, out var set) && set.idle != null) return set;

            set = new EnemyModelSet
            {
                idle = isBoss ? BuildBossSprite(type, biome, EnemyAnimState.Idle) : BuildMobSprite(type, EnemyAnimState.Idle),
                chase = isBoss ? BuildBossSprite(type, biome, EnemyAnimState.Chase) : BuildMobSprite(type, EnemyAnimState.Chase),
                attack = isBoss ? BuildBossSprite(type, biome, EnemyAnimState.Attack) : BuildMobSprite(type, EnemyAnimState.Attack),
                death = isBoss ? BuildBossSprite(type, biome, EnemyAnimState.Death) : BuildMobSprite(type, EnemyAnimState.Death)
            };
            Cache[key] = set;
            return set;
        }

        // Overload giữ tương thích nếu caller cũ truyền (EnemyType, BiomeTheme)
        public static EnemyModelSet GetModelSet(EnemyType type, BiomeTheme biome)
            => GetModelSet(type, IsBossType(type), biome);

        public static bool IsBossType(EnemyType t)
        {
            return t == EnemyType.GOLEM || t == EnemyType.SLIME_KING || t == EnemyType.NECROMANCER ||
                   t == EnemyType.VAMPIRE_LORD || t == EnemyType.SPIDER_QUEEN || t == EnemyType.PHANTOM_KNIGHT ||
                   t == EnemyType.GOBLIN_KING;
        }

        // =====================================================================
        // QUÁI THƯỜNG & TINH ANH (48x48, ppu = 24 -> độ chi tiết gấp 2.25x 32x32)
        // =====================================================================
        private static Sprite BuildMobSprite(EnemyType type, EnemyAnimState state)
        {
            int w = 48, h = 48;
            var t = MakeTex(w, h);

            if (state == EnemyAnimState.Death)
            {
                DrawMobDeath48(t, type);
                AddOutline(t, Hex(0x0D0A14));
                t.Apply();
                return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 24f);
            }

            int stride = state == EnemyAnimState.Chase ? 2 : 0;
            int atk = state == EnemyAnimState.Attack ? 1 : 0;

            switch (type)
            {
                case EnemyType.JUNGLE_TRIBESMAN:
                    DrawForestTribesman48(t, Hex(0xB45309), Hex(0xD97706), Hex(0x16A34A), true, false, stride, atk);
                    break;
                case EnemyType.SHAMAN:
                    DrawForestTribesman48(t, Hex(0x15803D), Hex(0xB91C1C), Hex(0xFACC15), false, true, stride, atk);
                    break;
                case EnemyType.HEADMAN:
                    DrawForestTribesman48(t, Hex(0x9A3412), Hex(0x0EA5E9), Hex(0xF97316), true, true, stride, atk);
                    break;
                case EnemyType.DIRE_WOLF:
                    DrawBeast48(t, Hex(0x573E2B), Hex(0x8C6239), Hex(0xD97706), Hex(0xFACC15), false, stride, atk);
                    break;
                case EnemyType.FROST_WOLF:
                    DrawBeast48(t, Hex(0x475569), Hex(0xBAE6FD), Hex(0xF8FAFC), Hex(0x38BDF8), true, stride, atk);
                    break;
                case EnemyType.SNOW_APE:
                    DrawSnowApe48(t, stride, atk);
                    break;
                case EnemyType.CRYSTAL_BEETLE:
                    DrawSpikedBeetle48(t, Hex(0x1E293B), Hex(0x0284C7), Hex(0x7DD3FC), true, stride, atk);
                    break;
                case EnemyType.DART_BEETLE:
                    DrawSpikedBeetle48(t, Hex(0x14532D), Hex(0x16A34A), Hex(0xA3E635), false, stride, atk);
                    break;
                case EnemyType.FIRE_BEETLE:
                    DrawSpikedBeetle48(t, Hex(0x450A0A), Hex(0xDC2626), Hex(0xFACC15), false, stride, atk);
                    break;
                case EnemyType.CRAWLER:
                    DrawSpiderCrawler48(t, Hex(0x3B0764), Hex(0x7E22CE), Hex(0xEF4444), stride, atk);
                    break;
                case EnemyType.TOXIC_LIZARD:
                    DrawLizard48(t, stride, atk);
                    break;
                case EnemyType.GUARD:
                case EnemyType.PHANTOM_KNIGHT:
                    DrawArmoredKnight48(t, Hex(0x475569), Hex(0x94A3B8), Hex(0xDC2626), true, stride, atk);
                    break;
                case EnemyType.SKELETON_WARRIOR:
                    DrawArmoredKnight48(t, Hex(0x334155), Hex(0xCBD5E1), Hex(0x0284C7), false, stride, atk);
                    break;
                case EnemyType.CHARGER:
                    DrawChargerBull48(t, stride, atk);
                    break;
                case EnemyType.ARCHER:
                    DrawSkeletonArcher48(t, stride, atk);
                    break;
                case EnemyType.BONE_MAGE:
                    DrawHoodedMage48(t, Hex(0x4C1D95), Hex(0x9333EA), Hex(0xEC4899), false, stride, atk);
                    break;
                case EnemyType.VOID_CULTIST:
                    // Giáo sĩ Hắc Hỏa trong toa quái thường: tu sĩ trùm mũ cầm lư hương lửa, KHÁC HOÀN TOÀN Boss Anubis!
                    DrawHoodedMage48(t, Hex(0x7F1D1D), Hex(0xDC2626), Hex(0xFB923C), true, stride, atk);
                    break;
                case EnemyType.PIRATE_SAILOR:
                    DrawPirate48(t, stride, atk);
                    break;
                case EnemyType.ARMORED_CRAB:
                    DrawArmoredCrab48(t, stride, atk);
                    break;
                case EnemyType.POISON_PUFFERFISH:
                    DrawPufferfish48(t, stride, atk);
                    break;
                case EnemyType.WISP:
                    DrawElementalWisp48(t, Hex(0x0284C7), Hex(0x67E8F9), stride, atk);
                    break;
                case EnemyType.SHADOW_SPECTER:
                    DrawSpecter48(t, stride, atk);
                    break;
                case EnemyType.PUMPKIN_HEAD:
                    DrawPumpkin48(t, stride, atk);
                    break;
                case EnemyType.BAT_SWARM:
                    DrawBatSwarm48(t, stride, atk);
                    break;
                case EnemyType.SLIME_SPLITTER:
                    DrawSlime48(t, Hex(0x15803D), Hex(0x4ADE80), Hex(0xBBF7D0), false, stride, atk);
                    break;
                case EnemyType.MAGMA_SLIME:
                    DrawSlime48(t, Hex(0x991B1B), Hex(0xEA580C), Hex(0xFEF08A), true, stride, atk);
                    break;
                case EnemyType.JUNGLE_GOLEM:
                    DrawSmallGolem48(t, Hex(0x365314), Hex(0x65A30D), Hex(0x34D399), true, stride, atk);
                    break;
                case EnemyType.BARRICADE_GOLEM:
                    DrawSmallGolem48(t, Hex(0x450A0A), Hex(0x7F1D1D), Hex(0xF97316), false, stride, atk);
                    break;
                case EnemyType.MINI_GOLEM:
                    DrawSmallGolem48(t, Hex(0x334155), Hex(0x64748B), Hex(0xFACC15), false, stride, atk);
                    break;
                case EnemyType.HELL_IMP:
                    DrawHellImp48(t, stride, atk);
                    break;
                default:
                    DrawSpiderCrawler48(t, Hex(0x334155), Hex(0x64748B), Hex(0xF43F5E), stride, atk);
                    break;
            }

            AddOutline(t, Hex(0x0D0A14));
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 24f);
        }

        // =====================================================================
        // BOSS ĐỘC BẢN (64x64, ppu = 18 -> ĐỒ SỘ & SẮC NÉT VƯỢT TRỘI)
        // =====================================================================
        private static Sprite BuildBossSprite(EnemyType type, BiomeTheme biome, EnemyAnimState state)
        {
            int w = 64, h = 64;
            var t = MakeTex(w, h);

            if (state == EnemyAnimState.Death)
            {
                DrawBossDeath64(t, type, biome);
                AddOutline(t, Hex(0x08060E));
                t.Apply();
                return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 18f);
            }

            int dy = state == EnemyAnimState.Chase ? 2 : 0;
            int atk = state == EnemyAnimState.Attack ? 1 : 0;

            switch (type)
            {
                case EnemyType.GOLEM:           DrawBossColossus64(t, biome, dy, atk); break;
                case EnemyType.SLIME_KING:      DrawBossSlimeKing64(t, dy, atk); break;
                case EnemyType.NECROMANCER:     DrawBossDeathReaper64(t, dy, atk); break;
                case EnemyType.VAMPIRE_LORD:    DrawBossDemonVampire64(t, dy, atk); break;
                case EnemyType.SPIDER_QUEEN:    DrawBossConjunctivius64(t, dy, atk); break;
                case EnemyType.PHANTOM_KNIGHT:  DrawBossGrandKnight64(t, dy, atk); break;
                case EnemyType.VOID_CULTIST:    DrawBossAnubis64(t, dy, atk); break;
                case EnemyType.SHADOW_ASSASSIN: DrawBossTimeKeeper64(t, dy, atk); break;
                case EnemyType.GOBLIN_KING:     DrawBossWarChief64(t, dy, atk); break;
                default:                        DrawBossColossus64(t, biome, dy, atk); break;
            }

            AddOutline(t, Hex(0x08060E));
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 18f);
        }

        // =====================================================================
        // CHI TIẾT MODEL BOSS 64x64 (Lấy cảm hứng từ Soul Knight & Dead Cells)
        // =====================================================================
        private static void DrawBossColossus64(Texture2D t, BiomeTheme biome, int dy, int atk)
        {
            Color dk = Hex(0x1E293B), md = Hex(0x475569), hi = Hex(0x94A3B8), core = Hex(0xF59E0B), eye = Hex(0x38BDF8);
            if (biome == BiomeTheme.FROZEN) { dk = Hex(0x0C4A6E); md = Hex(0x0284C7); hi = Hex(0xBAE6FD); core = Hex(0x38BDF8); eye = Color.white; }
            else if (biome == BiomeTheme.HELL) { dk = Hex(0x450A0A); md = Hex(0x7F1D1D); hi = Hex(0xEF4444); core = Hex(0xFB923C); eye = Hex(0xFEF08A); }
            else if (biome == BiomeTheme.JUNGLE) { dk = Hex(0x1A2E05); md = Hex(0x3F6212); hi = Hex(0x84CC16); core = Hex(0x10B981); eye = Hex(0xA7F3D0); }

            // Vòng hào quang Zulan Colossus trên lưng
            for (int a = -15; a <= 195; a += 5)
            {
                float rad = a * Mathf.Deg2Rad;
                int r = 24 + atk * 2;
                FillCircle(t, Mathf.RoundToInt(32 + Mathf.Cos(rad) * r), Mathf.RoundToInt(34 + Mathf.Sin(rad) * r), 1, atk > 0 ? Color.white : Hex(0xFACC15));
            }
            // Chân cột cổ đại
            FillRect(t, 16, 4, 25, 16, dk); FillRect(t, 18, 6, 23, 14, md);
            FillRect(t, 38, 4, 47, 16, dk); FillRect(t, 40, 6, 45, 14, md);
            // Thân Titan đồ sộ + cầu vai khắc cổ ngữ
            FillRect(t, 15, 15 + dy, 48, 39 + dy, dk);
            FillRect(t, 18, 18 + dy, 45, 37 + dy, md);
            FillRect(t, 20, 29 + dy, 43, 36 + dy, hi);
            // Lõi năng lượng lớn giữa ngực
            FillCircle(t, 32, 24 + dy, 6 + atk, core);
            FillCircle(t, 32, 24 + dy, 3, Color.white);
            // Đầu giáp nặng có vương miện đá
            FillRect(t, 23, 38 + dy, 40, 51 + dy, md);
            HLine(t, 24, 39, 51 + dy, hi);
            FillRect(t, 25, 42 + dy, 38, 46 + dy, Hex(0x090D16));
            FillRect(t, 27, 43 + dy, 30, 45 + dy, eye);
            FillRect(t, 33, 43 + dy, 36, 45 + dy, eye);
            // Đôi nắm đấm khổng lồ giơ lên khi attack
            int ay = atk > 0 ? 25 : 10 + dy;
            FillRect(t, 4, ay, 14, ay + 21, md); FillRect(t, 6, ay + 2, 12, ay + 7, core);
            FillRect(t, 49, ay, 59, ay + 21, md); FillRect(t, 51, ay + 2, 57, ay + 7, core);
        }

        private static void DrawBossSlimeKing64(Texture2D t, int dy, int atk)
        {
            Color dk = Hex(0x991B1B), md = Hex(0xEF4444), hi = Hex(0xFCA5A5), eye = Hex(0xFACC15), gold = Hex(0xFACC15);
            int sq = atk > 0 ? 4 : 0;
            // Thân Grand Slime đỏ rực nung nấu với vương miện vàng khổng lồ
            FillEllipse(t, 32, 22 + dy, 24 + sq, 18 - sq / 2, dk);
            FillEllipse(t, 32, 23 + dy, 21 + sq, 15 - sq / 2, md);
            FillEllipse(t, 24, 30 + dy, 9, 6, hi);
            FillCircle(t, 42, 18 + dy, 3, hi);
            // Đôi mắt quỷ & miệng răng cưa (tham khảo Grand Slime Soul Knight!)
            FillEllipse(t, 23, 27 + dy, 4, 3, eye); Plot(t, 24, 27 + dy, Color.black);
            FillEllipse(t, 41, 27 + dy, 4, 3, eye); Plot(t, 40, 27 + dy, Color.black);
            FillRect(t, 19, 13 + dy, 45, 19 + dy, Hex(0x2B0909));
            for (int x = 21; x <= 43; x += 4) FillRect(t, x, 17 + dy, x + 1, 19 + dy, Color.white);
            // Vương miện vàng nạm ngọc lam
            int cy = 39 + dy - sq;
            FillRect(t, 19, cy, 44, cy + 5, gold);
            FillRect(t, 19, cy + 5, 23, cy + 12, gold);
            FillRect(t, 29, cy + 5, 34, cy + 14, gold);
            FillRect(t, 40, cy + 5, 44, cy + 12, gold);
            FillCircle(t, 32, cy + 3, 2, Hex(0x38BDF8));
        }

        private static void DrawBossDeathReaper64(Texture2D t, int dy, int atk)
        {
            Color dk = Hex(0x1E1B4B), md = Hex(0x4C1D95), hi = Hex(0x9333EA), bone = Hex(0xE2E8F0), blade = Hex(0x2DD4BF);
            // Áo choàng Tử Thần dài rách tua tủa
            FillRect(t, 18, 10 + dy, 45, 40 + dy, dk);
            FillRect(t, 21, 16 + dy, 42, 38 + dy, md);
            for (int x = 15; x <= 48; x += 4) FillRect(t, x, 4 + (x % 3) * 2, x + 2, 13, dk);
            // Xương sườn & cột sống phát sáng
            VLine(t, 31, 18 + dy, 36 + dy, bone); VLine(t, 32, 18 + dy, 36 + dy, bone);
            for (int y = 21; y <= 33; y += 3) FillRect(t, 24, y + dy, 39, y + 1 + dy, bone);
            // Đầu lâu & mũ chóp nhọn Tử Thần
            FillRect(t, 26, 38 + dy, 37, 47 + dy, bone);
            FillRect(t, 23, 46 + dy, 40, 51 + dy, md);
            FillRect(t, 26, 51 + dy, 37, 56 + dy, md);
            FillRect(t, 29, 56 + dy, 34, 61 + dy, hi);
            FillRect(t, 28, 41 + dy, 30, 43 + dy, Hex(0xEF4444));
            FillRect(t, 33, 41 + dy, 35, 43 + dy, Hex(0xEF4444));
            // Đại lưỡi hái 2 đầu vắt chéo toàn khung 64x64 (như ảnh Dead Cells Death!)
            for (int i = 0; i < 50; i++)
            {
                int sx = 7 + i;
                int sy = atk > 0 ? 48 - i / 2 : 9 + i;
                FillRect(t, sx, sy, sx + 1, sy + 1, Hex(0xCBD5E1));
            }
            FillEllipse(t, 12, atk > 0 ? 49 : 14, 9, 4, blade);
            FillEllipse(t, 52, atk > 0 ? 25 : 53, 10, 4, blade);
            HLine(t, 47, 58, atk > 0 ? 27 : 55, Color.white);
        }

        private static void DrawBossDemonVampire64(Texture2D t, int dy, int atk)
        {
            Color wingDk = Hex(0x18181B), wing = Hex(0x7F1D1D), skin = Hex(0xE2E8F0), gold = Hex(0xFACC15), crim = Hex(0xDC2626);
            int flap = atk > 0 ? 6 : 0;
            // Đôi cánh dơi khổng lồ vươn rộng 60px
            for (int i = 0; i < 20; i++)
            {
                FillRect(t, 2 + i, 24 + dy + flap - i / 3, 4 + i, 45 + dy + flap - i / 2, wingDk);
                FillRect(t, 59 - i, 24 + dy + flap - i / 3, 61 - i, 45 + dy + flap - i / 2, wingDk);
            }
            HLine(t, 2, 22, 44 + dy + flap, wing); HLine(t, 41, 61, 44 + dy + flap, wing);
            // Giáp huyết tộc & áo choàng cao cổ
            FillRect(t, 22, 7 + dy, 41, 38 + dy, Hex(0x0F172A));
            FillRect(t, 25, 16 + dy, 38, 36 + dy, crim);
            HLine(t, 23, 40, 21 + dy, gold);
            FillRect(t, 18, 37 + dy, 23, 48 + dy, wing);
            FillRect(t, 40, 37 + dy, 45, 48 + dy, wing);
            // Đầu bá tước sừng vàng mắt đỏ rực
            FillRect(t, 25, 38 + dy, 38, 49 + dy, skin);
            FillRect(t, 25, 47 + dy, 38, 52 + dy, Hex(0x0F172A));
            FillRect(t, 21, 49 + dy, 24, 57 + dy, gold);
            FillRect(t, 39, 49 + dy, 42, 57 + dy, gold);
            FillRect(t, 27, 42 + dy, 29, 44 + dy, Hex(0xEF4444));
            FillRect(t, 34, 42 + dy, 36, 44 + dy, Hex(0xEF4444));
            Plot(t, 29, 39 + dy, Color.white); Plot(t, 34, 39 + dy, Color.white);
            // Huyết kiếm khổng lồ
            FillRect(t, 46, 16 + dy + atk * 5, 49, 46 + dy + atk * 5, crim);
            VLine(t, 47, 18 + dy + atk * 5, 45 + dy + atk * 5, Color.white);
            HLine(t, 43, 52, 18 + dy + atk * 5, gold);
        }

        private static void DrawBossConjunctivius64(Texture2D t, int dy, int atk)
        {
            Color dk = Hex(0x1E1B4B), teal = Hex(0x0D9488), hi = Hex(0x2DD4BF), purp = Hex(0x9333EA), eyeRim = Hex(0xEC4899);
            // 6 chân nhện khổng lồ có gai độc
            for (int k = 0; k < 3; k++)
            {
                int ly = 12 + k * 10 + (k % 2 == 0 ? dy : -dy);
                FillRect(t, 2, ly, 16, ly + 3, purp);
                FillRect(t, 2, ly - 7, 5, ly, Hex(0xA3E635));
                FillRect(t, 47, ly, 61, ly + 3, purp);
                FillRect(t, 58, ly - 7, 61, ly, Hex(0xA3E635));
            }
            // Thân quái mắt khổng lồ Conjunctivius (như ảnh #9!)
            FillEllipse(t, 32, 29 + dy, 19, 17, dk);
            FillEllipse(t, 32, 30 + dy, 17, 15, teal);
            FillEllipse(t, 32, 33 + dy, 13, 10, hi);
            FillRect(t, 23, 44 + dy, 40, 52 + dy, purp);
            FillRect(t, 30, 52 + dy, 33, 59 + dy, Hex(0x94A3B8)); // sừng chóp thép trên đỉnh!
            // Nhãn cầu khổng lồ giữa thân
            FillCircle(t, 32, 30 + dy, 9, Hex(0x2E1065));
            FillCircle(t, 30, 30 + dy, 6, eyeRim);
            FillCircle(t, 30, 30 + dy, 2, Color.black);
            FillCircle(t, 33, 33 + dy, 2, Color.white);
            // Hàm răng nanh & đốm tím quanh thân
            FillRect(t, 23, 14 + dy, 40, 18 + dy, Hex(0x581C87));
            for (int x = 25; x <= 39; x += 3) Plot(t, x, 17 + dy, Color.white);
            FillCircle(t, 19, 34 + dy, 3, purp); FillCircle(t, 45, 34 + dy, 3, purp);
            if (atk > 0) FillCircle(t, 32, 11, 3, Hex(0xA3E635));
        }

        private static void DrawBossGrandKnight64(Texture2D t, int dy, int atk)
        {
            Color dk = Hex(0x1E293B), steel = Hex(0x64748B), hi = Hex(0xE2E8F0), red = Hex(0xDC2626), gold = Hex(0xFACC15);
            // Chân giáp nặng
            FillRect(t, 19, 5, 27, 16, dk); FillRect(t, 36, 5, 44, 16, dk);
            // Thân giáp Grand Knight có chữ thập đỏ & áo choàng
            FillRect(t, 18, 15 + dy, 45, 39 + dy, steel);
            FillRect(t, 21, 17 + dy, 42, 37 + dy, dk);
            FillRect(t, 30, 19 + dy, 33, 35 + dy, red);
            FillRect(t, 23, 25 + dy, 40, 28 + dy, red);
            // Mũ giáp sắt tròn + chỏm lông đỏ bay phất phới (ảnh Grand Knight!)
            FillRect(t, 22, 39 + dy, 41, 52 + dy, steel);
            HLine(t, 23, 40, 52 + dy, hi);
            FillRect(t, 24, 42 + dy, 39, 46 + dy, Hex(0x090B12));
            FillRect(t, 26, 43 + dy, 29, 45 + dy, red);
            FillRect(t, 34, 43 + dy, 37, 45 + dy, red);
            FillRect(t, 25, 53 + dy, 38, 60 + dy, red);
            // Khiên Tháp khổng lồ bên trái
            FillRect(t, 5, 13 + dy, 17, 39 + dy, dk);
            FillRect(t, 7, 15 + dy, 15, 37 + dy, hi);
            FillRect(t, 9, 19 + dy, 13, 33 + dy, red);
            HLine(t, 7, 15, 26 + dy, gold);
            // Đại Kiếm khổng lồ bên phải
            int sy = atk > 0 ? 28 : 12 + dy;
            FillRect(t, 48, sy, 55, sy + 32, hi);
            VLine(t, 51, sy + 1, sy + 31, Color.white); VLine(t, 52, sy + 1, sy + 31, Color.white);
            HLine(t, 45, 58, sy, gold);
        }

        private static void DrawBossAnubis64(Texture2D t, int dy, int atk)
        {
            Color robe = Hex(0x1E1B4B), gold = Hex(0xF59E0B), goldHi = Hex(0xFDE047), teal = Hex(0x0284C7), eye = Hex(0xEF4444);
            // 3 đôi cánh vàng Ai Cập xòe rộng như ảnh Anubis!
            for (int k = 0; k < 4; k++)
            {
                FillRect(t, 6 + k * 3, 18 + k * 4 + dy, 19, 21 + k * 4 + dy, gold);
                FillRect(t, 44, 18 + k * 4 + dy, 57 - k * 3, 21 + k * 4 + dy, gold);
                HLine(t, 6 + k * 3, 19, 20 + k * 4 + dy, teal);
                HLine(t, 44, 57 - k * 3, 20 + k * 4 + dy, teal);
            }
            // Áo choàng Pharaoh + ngọc ngực
            FillRect(t, 20, 7 + dy, 43, 39 + dy, robe);
            FillRect(t, 24, 24 + dy, 39, 34 + dy, gold);
            FillCircle(t, 32, 27 + dy, 3, eye);
            // Mũ Pharaoh sọc vàng-lam + tai Anubis cao vút
            FillRect(t, 20, 38 + dy, 43, 50 + dy, gold);
            for (int y = 39; y <= 49; y += 2) HLine(t, 21, 42, y + dy, teal);
            FillRect(t, 24, 50 + dy, 28, 60 + dy, Hex(0x0F172A));
            FillRect(t, 35, 50 + dy, 39, 60 + dy, Hex(0x0F172A));
            FillRect(t, 25, 39 + dy, 38, 47 + dy, Hex(0x27130C));
            FillRect(t, 27, 42 + dy, 29, 44 + dy, eye); FillRect(t, 34, 42 + dy, 36, 44 + dy, eye);
            // Quyền trượng mặt trời khổng lồ bên trái
            VLine(t, 12, 8 + dy, 46 + dy + atk * 4, gold);
            VLine(t, 13, 8 + dy, 46 + dy + atk * 4, goldHi);
            FillCircle(t, 12, 48 + dy + atk * 4, 4, eye);
            Plot(t, 12, 48 + dy + atk * 4, Color.white);
        }

        private static void DrawBossTimeKeeper64(Texture2D t, int dy, int atk)
        {
            Color cloth = Hex(0x312E81), gold = Hex(0xF59E0B), crim = Hex(0xF43F5E), bladeA = Hex(0xFDE047), bladeB = Hex(0xFB7185);
            // Dáng đứng chiến binh song kiếm khổng lồ (ảnh #10!)
            FillRect(t, 17, 5, 24, 19, cloth); FillRect(t, 39, 5, 46, 19, cloth);
            FillRect(t, 22, 18 + dy, 41, 38 + dy, cloth);
            HLine(t, 22, 41, 24 + dy, gold);
            // Cầu vai vàng đồ sộ & khăn choàng bay
            FillCircle(t, 20, 36 + dy, 5, gold); FillCircle(t, 43, 36 + dy, 5, gold);
            FillRect(t, 26, 38 + dy, 37, 49 + dy, Hex(0x0F172A));
            FillRect(t, 23, 48 + dy, 40, 54 + dy, Hex(0xE2E8F0));
            FillRect(t, 28, 42 + dy, 30, 44 + dy, crim); FillRect(t, 33, 42 + dy, 35, 44 + dy, crim);
            // Song Đại Kiếm (thanh vàng vác vai + thanh huyết đỏ lao tới)
            for (int i = 0; i < 24; i++)
            {
                FillRect(t, 4 + i, 40 + i / 3 + dy, 6 + i, 43 + i / 3 + dy, bladeA);
                Plot(t, 5 + i, 42 + i / 3 + dy, Color.white);
                FillRect(t, 38 + i, 24 - i / 2 + dy + atk * 8, 40 + i, 26 - i / 2 + dy + atk * 8, bladeB);
                Plot(t, 39 + i, 25 - i / 2 + dy + atk * 8, Color.white);
            }
        }

        private static void DrawBossWarChief64(Texture2D t, int dy, int atk)
        {
            Color skin = Hex(0x3F6212), skinHi = Hex(0x84CC16), cloak = Hex(0x991B1B), fur = Hex(0xD97706), bone = Hex(0xFEF3C7), gold = Hex(0xFACC15);
            FillRect(t, 18, 5, 27, 16, Hex(0x451A03)); FillRect(t, 36, 5, 45, 16, Hex(0x451A03));
            // Thân to lớn bọc áo choàng lông thú
            FillRect(t, 14, 15 + dy, 49, 39 + dy, cloak);
            FillRect(t, 19, 18 + dy, 44, 37 + dy, skin);
            FillRect(t, 17, 32 + dy, 46, 39 + dy, fur);
            HLine(t, 19, 44, 19 + dy, gold);
            // Mũ sọ thú có cặp sừng khổng lồ như ảnh Boss bộ lạc!
            FillRect(t, 21, 38 + dy, 42, 52 + dy, skinHi);
            FillRect(t, 21, 43 + dy, 42, 52 + dy, bone);
            FillRect(t, 15, 46 + dy, 20, 58 + dy, bone);
            FillRect(t, 43, 46 + dy, 48, 58 + dy, bone);
            FillRect(t, 26, 41 + dy, 29, 44 + dy, Hex(0xEF4444));
            FillRect(t, 34, 41 + dy, 37, 44 + dy, Hex(0xEF4444));
            // Chùy vàng nạm gai khổng lồ
            FillRect(t, 50, 14 + dy + atk * 5, 54, 44 + dy + atk * 5, Hex(0x78350F));
            FillCircle(t, 52, 47 + dy + atk * 5, 7, gold);
            FillCircle(t, 52, 47 + dy + atk * 5, 3, Hex(0xEF4444));
        }

        // =====================================================================
        // CHI TIẾT QUÁI 48x48 (Soul Knight style - ĐA DẠNG & CHI TIẾT GẤP 2.25x)
        // =====================================================================
        private static void DrawForestTribesman48(Texture2D t, Color skin, Color paint, Color plume, bool spear, bool shamanMask, int dy, int atk)
        {
            Color dk = Hex(0x451A03), skirt = Hex(0x166534);
            FillRect(t, 17, 6, 21, 13, dk); FillRect(t, 26, 6, 30, 13, dk);
            FillRect(t, 15, 13 + dy, 32, 26 + dy, skirt);
            FillRect(t, 17, 17 + dy, 30, 27 + dy, skin);
            // Đầu bộ lạc có mặt nạ vẽ sọc
            FillRect(t, 15, 25 + dy, 32, 37 + dy, shamanMask ? paint : skin);
            VLine(t, 21, 27 + dy, 36 + dy, paint); VLine(t, 26, 27 + dy, 36 + dy, paint);
            FillRect(t, 19, 29 + dy, 21, 31 + dy, Color.black); FillRect(t, 26, 29 + dy, 28, 31 + dy, Color.black);
            Plot(t, 20, 30 + dy, Color.white); Plot(t, 27, 30 + dy, Color.white);
            // Lông vũ trên đầu
            FillRect(t, 19, 37 + dy, 22, 43 + dy, plume);
            FillRect(t, 24, 38 + dy, 27, 44 + dy, Color.Lerp(plume, Color.white, 0.35f));
            // Vũ khí: giáo tre hoặc trượng đầu lâu
            int wy = dy + atk * 4;
            VLine(t, 36, 6 + wy, 36 + wy, Hex(0x92400E)); VLine(t, 37, 6 + wy, 36 + wy, Hex(0xD97706));
            if (spear) { FillRect(t, 35, 37 + wy, 38, 42 + wy, Color.white); }
            else { FillCircle(t, 36, 38 + wy, 4, plume); Plot(t, 36, 38 + wy, Color.white); }
        }

        private static void DrawBeast48(Texture2D t, Color dk, Color md, Color mane, Color eye, bool iceSpikes, int dy, int atk)
        {
            // 4 chân chạy
            FillRect(t, 9, 6, 13, 14, dk); FillRect(t, 16, 6, 20, 14, dk);
            FillRect(t, 28, 6, 32, 14, dk); FillRect(t, 35, 6, 39, 14, dk);
            // Thân sói/lợn lòi bờm xù
            FillEllipse(t, 23, 19 + dy, 14, 9, dk);
            FillEllipse(t, 23, 20 + dy, 12, 7, md);
            FillRect(t, 12, 24 + dy, 29, 29 + dy, mane);
            if (iceSpikes) { FillRect(t, 15, 29 + dy, 18, 34 + dy, Hex(0x7DD3FC)); FillRect(t, 23, 29 + dy, 26, 34 + dy, Hex(0x7DD3FC)); }
            // Đầu dữ tợn hướng phải + nanh trắng
            FillRect(t, 28, 21 + dy, 42, 33 + dy, md);
            FillRect(t, 30, 33 + dy, 33, 38 + dy, dk); FillRect(t, 36, 33 + dy, 39, 38 + dy, dk);
            FillRect(t, 34, 26 + dy, 37, 29 + dy, eye);
            FillRect(t, 35, 19 + dy, 43, 22 + dy, Color.white); // nanh
            if (atk > 0) FillCircle(t, 44, 21 + dy, 2, Hex(0xEF4444));
        }

        private static void DrawSnowApe48(Texture2D t, int dy, int atk)
        {
            Color white = Hex(0xF8FAFC), fur = Hex(0xCBD5E1), skin = Hex(0x1E3A8A), red = Hex(0xEF4444);
            FillEllipse(t, 24, 19 + dy, 14, 12, white);
            FillEllipse(t, 24, 18 + dy, 11, 9, fur);
            FillRect(t, 5, 10 + dy + atk * 5, 13, 24 + dy + atk * 5, white);
            FillRect(t, 35, 10 + dy + atk * 5, 43, 24 + dy + atk * 5, white);
            FillCircle(t, 24, 33 + dy, 8, white);
            FillRect(t, 18, 27 + dy, 30, 35 + dy, skin);
            FillRect(t, 20, 30 + dy, 22, 32 + dy, red); FillRect(t, 26, 30 + dy, 28, 32 + dy, red);
            FillRect(t, 23, 36 + dy, 25, 39 + dy, Hex(0xF59E0B)); // ngọc trán
        }

        private static void DrawSpikedBeetle48(Texture2D t, Color dk, Color shell, Color glow, bool crystalSpikes, int dy, int atk)
        {
            for (int k = 0; k < 3; k++)
            {
                FillRect(t, 7, 12 + k * 7 + dy, 14, 14 + k * 7 + dy, dk);
                FillRect(t, 33, 12 + k * 7 + dy, 40, 14 + k * 7 + dy, dk);
            }
            FillEllipse(t, 24, 23 + dy, 12, 13, dk);
            FillEllipse(t, 24, 23 + dy, 10, 11, shell);
            VLine(t, 24, 13 + dy, 34 + dy, dk);
            if (crystalSpikes)
            {
                FillRect(t, 16, 31 + dy, 20, 40 + dy, glow);
                FillRect(t, 23, 33 + dy, 26, 43 + dy, Color.white);
                FillRect(t, 28, 31 + dy, 32, 40 + dy, glow);
            }
            FillRect(t, 19, 17 + dy, 21, 19 + dy, glow); FillRect(t, 27, 17 + dy, 29, 19 + dy, glow);
            if (atk > 0) FillCircle(t, 24, 37 + dy, 3, glow);
        }

        private static void DrawSpiderCrawler48(Texture2D t, Color dk, Color md, Color eye, int dy, int atk)
        {
            for (int k = 0; k < 4; k++)
            {
                FillRect(t, 5, 11 + k * 6 + dy, 14, 13 + k * 6 + dy, dk);
                FillRect(t, 33, 11 + k * 6 + dy, 42, 13 + k * 6 + dy, dk);
            }
            FillCircle(t, 24, 23 + dy, 11, dk);
            FillCircle(t, 24, 24 + dy, 8, md);
            FillCircle(t, 20, 21 + dy, 2, eye); FillCircle(t, 28, 21 + dy, 2, eye);
            Plot(t, 24, 23 + dy, eye);
            if (atk > 0) { FillRect(t, 20, 11, 22, 14, Color.white); FillRect(t, 26, 11, 28, 14, Color.white); }
        }

        private static void DrawLizard48(Texture2D t, int dy, int atk)
        {
            Color dk = Hex(0x14532D), md = Hex(0x16A34A), spine = Hex(0xA3E635);
            FillRect(t, 15, 6, 19, 14, dk); FillRect(t, 29, 6, 33, 14, dk);
            FillEllipse(t, 24, 22 + dy, 11, 12, dk);
            FillEllipse(t, 24, 23 + dy, 9, 10, md);
            for (int y = 26; y <= 38; y += 3) FillRect(t, 22, y + dy, 26, y + 1 + dy, spine);
            FillCircle(t, 20, 31 + dy, 2, Hex(0xFACC15)); FillCircle(t, 28, 31 + dy, 2, Hex(0xFACC15));
            if (atk > 0) FillCircle(t, 24, 39 + dy, 3, spine);
        }

        private static void DrawArmoredKnight48(Texture2D t, Color dk, Color steel, Color plume, bool shield, int dy, int atk)
        {
            FillRect(t, 16, 6, 21, 14, dk); FillRect(t, 27, 6, 32, 14, dk);
            FillRect(t, 15, 14 + dy, 33, 30 + dy, steel);
            FillRect(t, 18, 17 + dy, 30, 28 + dy, dk);
            FillRect(t, 17, 29 + dy, 31, 39 + dy, steel);
            FillRect(t, 20, 39 + dy, 28, 44 + dy, plume);
            FillRect(t, 20, 32 + dy, 28, 35 + dy, Color.black);
            Plot(t, 22, 33 + dy, Hex(0xEF4444)); Plot(t, 26, 33 + dy, Hex(0xEF4444));
            if (shield) { FillRect(t, 8, 15 + dy, 14, 29 + dy, plume); HLine(t, 9, 13, 22 + dy, Color.white); }
            FillRect(t, 35, 15 + dy + atk * 5, 39, 34 + dy + atk * 5, Color.white);
            HLine(t, 33, 41, 16 + dy + atk * 5, Hex(0xF59E0B));
        }

        private static void DrawChargerBull48(Texture2D t, int dy, int atk)
        {
            Color dk = Hex(0x334155), md = Hex(0x64748B), horn = Hex(0xF59E0B);
            FillRect(t, 14, 6, 20, 14, dk); FillRect(t, 28, 6, 34, 14, dk);
            FillRect(t, 12, 13 + dy, 36, 33 + dy, md);
            FillRect(t, 16, 17 + dy, 32, 29 + dy, dk);
            FillRect(t, 7, 30 + dy, 13, 39 + dy, horn);
            FillRect(t, 35, 30 + dy, 41, 39 + dy, horn);
            FillRect(t, 19, 25 + dy, 22, 27 + dy, Hex(0xEF4444));
            FillRect(t, 26, 25 + dy, 29, 27 + dy, Hex(0xEF4444));
            if (atk > 0) HLine(t, 14, 34, 34 + dy, horn);
        }

        private static void DrawSkeletonArcher48(Texture2D t, int dy, int atk)
        {
            Color hood = Hex(0x334155), bone = Hex(0xE2E8F0), bow = Hex(0x92400E);
            FillRect(t, 17, 6 + dy, 30, 26 + dy, hood);
            FillRect(t, 18, 26 + dy, 29, 36 + dy, bone);
            FillRect(t, 16, 35 + dy, 31, 41 + dy, hood);
            Plot(t, 21, 30 + dy, Hex(0xEF4444)); Plot(t, 27, 30 + dy, Hex(0xEF4444));
            for (int y = 14; y <= 32; y++) Plot(t, 35 + (Mathf.Abs(y - 23) < 6 ? 2 : 0), y + dy, bow);
            if (atk > 0) HLine(t, 32, 43, 23 + dy, Color.white);
        }

        private static void DrawHoodedMage48(Texture2D t, Color dk, Color hi, Color orb, bool censer, int dy, int atk)
        {
            FillRect(t, 16, 6 + dy, 32, 29 + dy, dk);
            FillRect(t, 17, 29 + dy, 31, 40 + dy, hi);
            FillRect(t, 19, 28 + dy, 29, 35 + dy, Color.black);
            Plot(t, 21, 31 + dy, orb); Plot(t, 27, 31 + dy, orb);
            int wy = dy + atk * 4;
            VLine(t, 37, 8 + wy, 32 + wy, Hex(0x78350F));
            FillCircle(t, 37, 35 + wy, censer ? 3 : 4, orb);
            Plot(t, 37, 35 + wy, Color.white);
        }

        private static void DrawPirate48(Texture2D t, int dy, int atk)
        {
            FillRect(t, 16, 6 + dy, 31, 26 + dy, Hex(0x1E3A8A));
            FillCircle(t, 24, 32 + dy, 7, Hex(0xFDBA74));
            FillRect(t, 16, 35 + dy, 32, 40 + dy, Hex(0xDC2626));
            Plot(t, 21, 31 + dy, Color.black); Plot(t, 27, 31 + dy, Color.black);
            FillRect(t, 34, 18 + dy + atk * 4, 41, 29 + dy + atk * 4, Hex(0xCBD5E1));
        }

        private static void DrawArmoredCrab48(Texture2D t, int dy, int atk)
        {
            FillEllipse(t, 24, 19 + dy, 13, 9, Hex(0xDC2626));
            FillEllipse(t, 24, 21 + dy, 10, 6, Hex(0xF97316));
            FillCircle(t, 9, 27 + dy + atk * 4, 6, Hex(0x94A3B8));
            FillCircle(t, 39, 27 + dy + atk * 4, 6, Hex(0x94A3B8));
            FillRect(t, 19, 27 + dy, 21, 30 + dy, Color.white); FillRect(t, 27, 27 + dy, 29, 30 + dy, Color.white);
        }

        private static void DrawPufferfish48(Texture2D t, int dy, int atk)
        {
            int r = 11 + atk * 2;
            FillCircle(t, 24, 23 + dy, r, Hex(0x0284C7));
            FillCircle(t, 24, 21 + dy, r - 3, Hex(0x7DD3FC));
            FillRect(t, 19, 24 + dy, 21, 26 + dy, Color.black); FillRect(t, 27, 24 + dy, 29, 26 + dy, Color.black);
            FillRect(t, 23, 23 + r + dy, 25, 26 + r + dy, Hex(0xA3E635));
            FillRect(t, 23, 20 - r + dy, 25, 23 - r + dy, Hex(0xA3E635));
        }

        private static void DrawElementalWisp48(Texture2D t, Color outer, Color core, int dy, int atk)
        {
            FillCircle(t, 24, 25 + dy, 11 + atk * 2, outer);
            FillCircle(t, 24, 25 + dy, 7, core);
            FillCircle(t, 24, 26 + dy, 3, Color.white);
            Plot(t, 19, 23 + dy, Color.black); Plot(t, 29, 23 + dy, Color.black);
        }

        private static void DrawSpecter48(Texture2D t, int dy, int atk)
        {
            FillEllipse(t, 24, 23 + dy, 12, 13, Hex(0xCBD5E1));
            FillEllipse(t, 24, 25 + dy, 10, 11, Hex(0xF8FAFC));
            for (int x = 14; x <= 34; x += 6) FillRect(t, x, 7 + dy, x + 3, 12 + dy, Hex(0xE2E8F0));
            FillRect(t, 19, 26 + dy, 21, 29 + dy, Hex(0xEF4444)); FillRect(t, 27, 26 + dy, 29, 29 + dy, Hex(0xEF4444));
            if (atk > 0) HLine(t, 20, 28, 20 + dy, Color.black);
        }

        private static void DrawPumpkin48(Texture2D t, int dy, int atk)
        {
            FillRect(t, 16, 7 + dy, 31, 22 + dy, Hex(0x312E81));
            FillEllipse(t, 24, 30 + dy, 11, 9, Hex(0xEA580C));
            FillRect(t, 22, 39 + dy, 26, 43 + dy, Hex(0x15803D));
            FillRect(t, 19, 31 + dy, 22, 34 + dy, Hex(0xFEF08A)); FillRect(t, 26, 31 + dy, 29, 34 + dy, Hex(0xFEF08A));
            HLine(t, 19, 29, 25 + dy, Hex(0xFEF08A));
            if (atk > 0) FillCircle(t, 24, 30 + dy, 3, Hex(0xFACC15));
        }

        private static void DrawBatSwarm48(Texture2D t, int dy, int atk)
        {
            int flap = dy * 2 - atk * 3;
            FillRect(t, 5, 22 + flap, 17, 33 + flap, Hex(0x312E81));
            FillRect(t, 30, 22 + flap, 42, 33 + flap, Hex(0x312E81));
            FillCircle(t, 24, 24, 8, Hex(0x6366F1));
            FillRect(t, 20, 25, 22, 27, Hex(0xF43F5E)); FillRect(t, 26, 25, 28, 27, Hex(0xF43F5E));
        }

        private static void DrawSlime48(Texture2D t, Color dk, Color md, Color hi, bool magma, int dy, int atk)
        {
            FillEllipse(t, 24, 20 + dy, 14 + atk * 2, 11 - atk, dk);
            FillEllipse(t, 24, 21 + dy, 12 + atk * 2, 9 - atk, md);
            FillCircle(t, 18, 26 + dy, 4, hi);
            FillRect(t, 18, 21 + dy, 20, 24 + dy, magma ? Hex(0xFACC15) : Color.black);
            FillRect(t, 28, 21 + dy, 30, 24 + dy, magma ? Hex(0xFACC15) : Color.black);
        }

        private static void DrawSmallGolem48(Texture2D t, Color dk, Color md, Color core, bool moss, int dy, int atk)
        {
            FillRect(t, 14, 6, 21, 14, dk); FillRect(t, 27, 6, 34, 14, dk);
            FillRect(t, 13, 14 + dy, 35, 31 + dy, md);
            FillRect(t, 17, 31 + dy, 31, 40 + dy, md);
            FillCircle(t, 24, 22 + dy, 3, core);
            Plot(t, 20, 35 + dy, core); Plot(t, 27, 35 + dy, core);
            if (moss) FillRect(t, 17, 39 + dy, 31, 42 + dy, Hex(0x22C55E));
            FillRect(t, 7, 15 + dy + atk * 5, 12, 27 + dy + atk * 5, dk);
            FillRect(t, 36, 15 + dy + atk * 5, 41, 27 + dy + atk * 5, dk);
        }

        private static void DrawHellImp48(Texture2D t, int dy, int atk)
        {
            FillRect(t, 16, 8 + dy, 31, 34 + dy, Hex(0xDC2626));
            FillRect(t, 17, 34 + dy, 20, 39 + dy, Hex(0xFACC15));
            FillRect(t, 28, 34 + dy, 31, 39 + dy, Hex(0xFACC15));
            FillRect(t, 20, 28 + dy, 22, 30 + dy, Hex(0xFEF08A)); FillRect(t, 26, 28 + dy, 28, 30 + dy, Hex(0xFEF08A));
            int wy = dy + atk * 5;
            VLine(t, 36, 8 + wy, 36 + wy, Hex(0xF97316));
            HLine(t, 33, 39, 36 + wy, Hex(0xFDE047));
        }

        private static void DrawMobDeath48(Texture2D t, EnemyType type)
        {
            if (type == EnemyType.SLIME_SPLITTER || type == EnemyType.MAGMA_SLIME)
            {
                Color p = type == EnemyType.MAGMA_SLIME ? Hex(0xEA580C) : Hex(0x22C55E);
                FillEllipse(t, 24, 12, 16, 5, p);
                return;
            }
            if (type == EnemyType.ARCHER || type == EnemyType.SKELETON_WARRIOR || type == EnemyType.BONE_MAGE)
            {
                FillEllipse(t, 24, 11, 14, 4, Hex(0x1E293B));
                FillCircle(t, 18, 14, 4, Hex(0xE2E8F0));
                HLine(t, 24, 36, 11, Hex(0xCBD5E1));
                return;
            }
            FillEllipse(t, 24, 12, 14, 5, Hex(0x334155));
            FillRect(t, 14, 11, 34, 16, Hex(0x475569));
        }

        private static void DrawBossDeath64(Texture2D t, EnemyType type, BiomeTheme biome)
        {
            if (type == EnemyType.SLIME_KING)
            {
                FillEllipse(t, 32, 15, 24, 7, Hex(0xEF4444));
                FillRect(t, 25, 18, 39, 25, Hex(0xFACC15));
                return;
            }
            FillEllipse(t, 32, 14, 22, 7, Hex(0x1E293B));
            FillRect(t, 16, 13, 46, 21, Hex(0x334155));
            HLine(t, 18, 44, 17, Hex(0xFACC15));
        }

        // =====================================================================
        // HELPERS
        // =====================================================================
        private static Texture2D MakeTex(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            t.SetPixels(new Color[w * h]);
            return t;
        }

        private static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }

        private static void Plot(Texture2D t, int x, int y, Color c)
        {
            if (x >= 0 && x < t.width && y >= 0 && y < t.height) t.SetPixel(x, y, c);
        }

        private static void FillRect(Texture2D t, int x0, int y0, int x1, int y1, Color c)
        {
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    Plot(t, x, y, c);
        }

        private static void HLine(Texture2D t, int x0, int x1, int y, Color c) => FillRect(t, x0, y, x1, y, c);
        private static void VLine(Texture2D t, int x, int y0, int y1, Color c) => FillRect(t, x, y0, x, y1, c);

        private static void FillCircle(Texture2D t, int cx, int cy, int r, Color c)
        {
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r) Plot(t, x, y, c);
        }

        private static void FillEllipse(Texture2D t, int cx, int cy, int rx, int ry, Color c)
        {
            if (rx <= 0 || ry <= 0) return;
            for (int y = cy - ry; y <= cy + ry; y++)
                for (int x = cx - rx; x <= cx + rx; x++)
                {
                    float nx = (x - cx) / (float)rx;
                    float ny = (y - cy) / (float)ry;
                    if (nx * nx + ny * ny <= 1f) Plot(t, x, y, c);
                }
        }

        private static void AddOutline(Texture2D t, Color outl)
        {
            int w = t.width, h = t.height;
            Color[] src = t.GetPixels();
            Color[] dst = (Color[])src.Clone();
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (src[y * w + x].a > 0.1f) continue;
                    for (int k = 0; k < 4; k++)
                    {
                        int nx = x + dx[k], ny = y + dy[k];
                        if (nx >= 0 && nx < w && ny >= 0 && ny < h && src[ny * w + nx].a > 0.1f)
                        {
                            dst[y * w + x] = outl;
                            break;
                        }
                    }
                }
            t.SetPixels(dst);
        }
    }
}
