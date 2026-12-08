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
    /// Kho model pixel art đa trạng thái (Idle / Chase / Attack / Death) cho TOÀN BỘ quái & Boss.
    /// - Quái thường/Tinh anh: 32x32 sắc nét, bám sát tên gọi và biome.
    /// - Boss: 48x48 đồ sộ, uy nghi, không bao giờ dùng chung model quái nhỏ.
    /// </summary>
    public static class EnemyModelAtlas
    {
        private static readonly Dictionary<string, EnemyModelSet> Cache = new Dictionary<string, EnemyModelSet>();

        public static EnemyModelSet GetModelSet(EnemyType type, BiomeTheme biome)
        {
            string key = IsBiomeDependent(type) ? $"{type}_{biome}" : $"{type}";
            if (Cache.TryGetValue(key, out var set) && set.idle != null) return set;

            set = new EnemyModelSet
            {
                idle = BuildSprite(type, biome, EnemyAnimState.Idle),
                chase = BuildSprite(type, biome, EnemyAnimState.Chase),
                attack = BuildSprite(type, biome, EnemyAnimState.Attack),
                death = BuildSprite(type, biome, EnemyAnimState.Death)
            };
            Cache[key] = set;
            return set;
        }

        public static bool IsBossType(EnemyType t)
        {
            return t == EnemyType.GOLEM || t == EnemyType.SLIME_KING || t == EnemyType.NECROMANCER ||
                   t == EnemyType.VAMPIRE_LORD || t == EnemyType.SPIDER_QUEEN || t == EnemyType.PHANTOM_KNIGHT ||
                   t == EnemyType.VOID_CULTIST || t == EnemyType.SHADOW_ASSASSIN || t == EnemyType.GOBLIN_KING;
        }

        private static bool IsBiomeDependent(EnemyType t) => t == EnemyType.GOLEM;

        private static Sprite BuildSprite(EnemyType type, BiomeTheme biome, EnemyAnimState state)
        {
            if (IsBossType(type)) return BuildBossSprite(type, biome, state);
            return BuildMobSprite(type, state);
        }

        // =====================================================================
        // QUÁI THƯỜNG & TINH ANH (32x32, ppu=16)
        // =====================================================================
        private static Sprite BuildMobSprite(EnemyType type, EnemyAnimState state)
        {
            int w = 32, h = 32;
            var t = MakeTex(w, h);

            if (state == EnemyAnimState.Death)
            {
                DrawMobDeath(t, type);
                t.Apply();
                return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
            }

            int dy = state == EnemyAnimState.Chase ? 1 : 0;
            int atk = state == EnemyAnimState.Attack ? 1 : 0;

            switch (type)
            {
                case EnemyType.CRAWLER:
                    DrawSpiderMob(t, Hex(0x581C87), Hex(0xA855F7), Hex(0xEF4444), dy, atk);
                    break;
                case EnemyType.DART_BEETLE:
                    DrawBeetleMob(t, Hex(0x14532D), Hex(0x22C55E), Hex(0xBEF264), dy, atk);
                    break;
                case EnemyType.CRYSTAL_BEETLE:
                    DrawBeetleMob(t, Hex(0x0C4A6E), Hex(0x38BDF8), Hex(0xE0F2FE), dy, atk);
                    break;
                case EnemyType.FIRE_BEETLE:
                    DrawBeetleMob(t, Hex(0x7C2D12), Hex(0xEA580C), Hex(0xFDE047), dy, atk);
                    break;
                case EnemyType.CHARGER:
                    DrawHornedKnightMob(t, Hex(0x475569), Hex(0x94A3B8), Hex(0xF59E0B), dy, atk);
                    break;
                case EnemyType.WISP:
                    DrawWispMob(t, Hex(0x0284C7), Hex(0x67E8F9), dy, atk);
                    break;
                case EnemyType.SHADOW_SPECTER:
                    DrawGhostMob(t, Hex(0xCBD5E1), Hex(0xF8FAFC), Hex(0xFACC15), dy, atk);
                    break;
                case EnemyType.GUARD:
                    DrawKnightMob(t, Hex(0x64748B), Hex(0xDC2626), Hex(0xCBD5E1), true, dy, atk);
                    break;
                case EnemyType.SKELETON_WARRIOR:
                    DrawKnightMob(t, Hex(0xCBD5E1), Hex(0x475569), Hex(0xE2E8F0), false, dy, atk);
                    break;
                case EnemyType.SHAMAN:
                    DrawShamanMob(t, Hex(0x15803D), Hex(0xD97706), Hex(0xF97316), dy, atk);
                    break;
                case EnemyType.HEADMAN:
                    DrawShamanMob(t, Hex(0x78350F), Hex(0xEF4444), Hex(0x22D3EE), dy, atk);
                    break;
                case EnemyType.ARCHER:
                    DrawArcherMob(t, Hex(0xE2E8F0), Hex(0x475569), Hex(0x92400E), dy, atk);
                    break;
                case EnemyType.BONE_MAGE:
                    DrawMageMob(t, Hex(0x581C87), Hex(0xC084FC), Hex(0xEC4899), dy, atk);
                    break;
                case EnemyType.BAT_SWARM:
                    DrawBatMob(t, Hex(0x312E81), Hex(0x6366F1), Hex(0xF43F5E), dy, atk);
                    break;
                case EnemyType.SLIME_SPLITTER:
                    DrawSlimeMob(t, Hex(0x16A34A), Hex(0x86EFAC), dy, atk);
                    break;
                case EnemyType.MAGMA_SLIME:
                    DrawSlimeMob(t, Hex(0xDC2626), Hex(0xFACC15), dy, atk);
                    break;
                case EnemyType.MINI_GOLEM:
                    DrawGolemMob(t, Hex(0x475569), Hex(0x94A3B8), Hex(0xFB923C), dy, atk);
                    break;
                case EnemyType.BARRICADE_GOLEM:
                    DrawGolemMob(t, Hex(0x450A0A), Hex(0x7F1D1D), Hex(0xF97316), dy, atk);
                    break;
                case EnemyType.JUNGLE_GOLEM:
                    DrawGolemMob(t, Hex(0x3F6212), Hex(0x65A30D), Hex(0x34D399), dy, atk);
                    break;
                case EnemyType.SNOW_APE:
                    DrawApeMob(t, Hex(0xCBD5E1), Hex(0xF8FAFC), Hex(0x1D4ED8), dy, atk);
                    break;
                case EnemyType.JUNGLE_TRIBESMAN:
                    DrawTribesmanMob(t, dy, atk);
                    break;
                case EnemyType.DIRE_WOLF:
                    DrawWolfMob(t, Hex(0x573E2B), Hex(0x8B684B), Hex(0xFACC15), dy, atk);
                    break;
                case EnemyType.FROST_WOLF:
                    DrawWolfMob(t, Hex(0x64748B), Hex(0xE0F2FE), Hex(0x38BDF8), dy, atk);
                    break;
                case EnemyType.TOXIC_LIZARD:
                    DrawLizardMob(t, Hex(0x15803D), Hex(0xA3E635), dy, atk);
                    break;
                case EnemyType.PIRATE_SAILOR:
                    DrawPirateMob(t, dy, atk);
                    break;
                case EnemyType.ARMORED_CRAB:
                    DrawCrabMob(t, dy, atk);
                    break;
                case EnemyType.POISON_PUFFERFISH:
                    DrawPufferMob(t, dy, atk);
                    break;
                case EnemyType.PUMPKIN_HEAD:
                    DrawPumpkinMob(t, dy, atk);
                    break;
                case EnemyType.HELL_IMP:
                    DrawImpMob(t, dy, atk);
                    break;
                default:
                    DrawSpiderMob(t, Hex(0x475569), Hex(0x94A3B8), Hex(0xF43F5E), dy, atk);
                    break;
            }

            AddOutline(t, Hex(0x0B0F19));
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
        }

        // =====================================================================
        // BOSSES (48x48 ĐỒ SỘ, ppu=16 -> 3x3 world units trước khi nhân scale!)
        // =====================================================================
        private static Sprite BuildBossSprite(EnemyType type, BiomeTheme biome, EnemyAnimState state)
        {
            int w = 48, h = 48;
            var t = MakeTex(w, h);

            if (state == EnemyAnimState.Death)
            {
                DrawBossDeath(t, type, biome);
                AddOutline(t, Hex(0x090B12));
                t.Apply();
                return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
            }

            int dy = state == EnemyAnimState.Chase ? 2 : 0;
            int atk = state == EnemyAnimState.Attack ? 1 : 0;

            switch (type)
            {
                case EnemyType.GOLEM:
                    DrawBossGolem(t, biome, dy, atk);
                    break;
                case EnemyType.SLIME_KING:
                    DrawBossSlimeKing(t, dy, atk);
                    break;
                case EnemyType.NECROMANCER:
                    DrawBossNecromancer(t, dy, atk);
                    break;
                case EnemyType.VAMPIRE_LORD:
                    DrawBossVampireLord(t, dy, atk);
                    break;
                case EnemyType.SPIDER_QUEEN:
                    DrawBossSpiderQueen(t, dy, atk);
                    break;
                case EnemyType.PHANTOM_KNIGHT:
                    DrawBossPhantomKnight(t, dy, atk);
                    break;
                case EnemyType.VOID_CULTIST:
                    DrawBossVoidCultist(t, dy, atk);
                    break;
                case EnemyType.SHADOW_ASSASSIN:
                    DrawBossShadowAssassin(t, dy, atk);
                    break;
                case EnemyType.GOBLIN_KING:
                    DrawBossGoblinKing(t, dy, atk);
                    break;
            }

            AddOutline(t, Hex(0x090B12));
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
        }

        // ---------------------------------------------------------------------
        // BOSS 1: EARTH TITAN GOLEM (Khổng lồ đá cổ ngữ + vòng hào quang vai)
        // ---------------------------------------------------------------------
        private static void DrawBossGolem(Texture2D t, BiomeTheme biome, int dy, int atk)
        {
            Color dk = Hex(0x334155), md = Hex(0x475569), hi = Hex(0x94A3B8), core = Hex(0xF59E0B), eye = Hex(0xFDE047);
            if (biome == BiomeTheme.FROZEN) { dk = Hex(0x0C4A6E); md = Hex(0x0284C7); hi = Hex(0xBAE6FD); core = Hex(0x38BDF8); eye = Color.white; }
            else if (biome == BiomeTheme.HELL) { dk = Hex(0x450A0A); md = Hex(0x7F1D1D); hi = Hex(0xDC2626); core = Hex(0xFB923C); eye = Hex(0xFEF08A); }
            else if (biome == BiomeTheme.JUNGLE) { dk = Hex(0x1E293B); md = Hex(0x3F6212); hi = Hex(0x84CC16); core = Hex(0x10B981); eye = Hex(0xA7F3D0); }

            // Hào quang cổ ngữ sau lưng khi tấn công/chờ
            for (int a = 0; a < 180; a += 10)
            {
                float rad = a * Mathf.Deg2Rad;
                int rx = Mathf.RoundToInt(24 + Mathf.Cos(rad) * (16 + atk * 2));
                int ry = Mathf.RoundToInt(26 + Mathf.Sin(rad) * (15 + atk * 2));
                Plot(t, rx, ry, atk > 0 ? Color.white : core);
                Plot(t, rx, ry + 1, core);
            }

            // Chân cột đá
            FillRect(t, 12, 3, 19, 12, dk);
            FillRect(t, 28, 3, 35, 12, dk);
            // Thân giáp đá khổng lồ
            FillRect(t, 11, 11 + dy, 36, 31 + dy, dk);
            FillRect(t, 13, 13 + dy, 34, 29 + dy, md);
            FillRect(t, 15, 22 + dy, 32, 28 + dy, hi);
            // Lõi năng lượng giữa ngực
            FillCircle(t, 24, 19 + dy, atk > 0 ? 5 : 4, core);
            FillCircle(t, 24, 19 + dy, 2, Color.white);
            // Đầu titan sừng vàng
            FillRect(t, 17, 30 + dy, 30, 39 + dy, md);
            HLine(t, 18, 29, 39 + dy, hi);
            FillRect(t, 19, 33 + dy, 22, 35 + dy, eye);
            FillRect(t, 25, 33 + dy, 28, 35 + dy, eye);
            // 2 cánh tay khổng lồ giơ lên khi attack
            int armY = atk > 0 ? 18 : 8 + dy;
            FillRect(t, 3, armY, 10, armY + 15, md);
            FillRect(t, 4, armY + 1, 9, armY + 4, core);
            FillRect(t, 37, armY, 44, armY + 15, md);
            FillRect(t, 38, armY + 1, 43, armY + 4, core);
        }

        // ---------------------------------------------------------------------
        // BOSS 2: SLIME KING (Vua Slime khổng lồ đội vương miện vàng)
        // ---------------------------------------------------------------------
        private static void DrawBossSlimeKing(Texture2D t, int dy, int atk)
        {
            Color dk = Hex(0x0369A1), md = Hex(0x0EA5E9), hi = Hex(0x7DD3FC), gold = Hex(0xFACC15), ruby = Hex(0xEF4444);
            int squish = atk > 0 ? 3 : 0;
            // Thân slime khổng lồ
            FillEllipse(t, 24, 16 + dy, 18 + squish, 14 - squish / 2, dk);
            FillEllipse(t, 24, 17 + dy, 16 + squish, 12 - squish / 2, md);
            FillEllipse(t, 19, 22 + dy, 7, 5, hi);
            // Lõi phép thuật vàng bên trong
            FillCircle(t, 24, 16 + dy, 4, gold);
            // Mắt & Miệng bá vương
            FillRect(t, 15, 19 + dy, 18, 22 + dy, Color.white); Plot(t, 17, 20 + dy, Hex(0x0F172A));
            FillRect(t, 29, 19 + dy, 32, 22 + dy, Color.white); Plot(t, 30, 20 + dy, Hex(0x0F172A));
            FillRect(t, 19, 11 + dy, 28, 14 + dy, Hex(0x7F1D1D));
            HLine(t, 20, 27, 14 + dy, Color.white);
            // Vương miện vàng khổng lồ trên đỉnh
            int cy = 29 + dy - squish;
            FillRect(t, 15, cy, 32, cy + 4, gold);
            FillRect(t, 15, cy + 4, 18, cy + 9, gold);
            FillRect(t, 22, cy + 4, 25, cy + 11, gold);
            FillRect(t, 29, cy + 4, 32, cy + 9, gold);
            FillRect(t, 22, cy + 1, 25, cy + 3, ruby);
            Plot(t, 16, cy + 8, Color.white); Plot(t, 23, cy + 10, Color.white); Plot(t, 31, cy + 8, Color.white);
        }

        // ---------------------------------------------------------------------
        // BOSS 3: HIGH NECROMANCER (Tử Thần Đại Lưỡi Hái 2 đầu như ảnh Dead Cells)
        // ---------------------------------------------------------------------
        private static void DrawBossNecromancer(Texture2D t, int dy, int atk)
        {
            Color cloakDk = Hex(0x2E1065), cloak = Hex(0x581C87), cloakHi = Hex(0x9333EA);
            Color bone = Hex(0xE2E8F0), blade = Hex(0x5EEAD4), bladeHi = Color.white;
            // Áo choàng rách tua tủa bên dưới
            FillRect(t, 14, 7 + dy, 33, 28 + dy, cloakDk);
            FillRect(t, 16, 12 + dy, 31, 27 + dy, cloak);
            for (int x = 12; x <= 35; x += 3) FillRect(t, x, 4 + (x % 2) * 2, x + 1, 10, cloakDk);
            // Xương sườn lộ ngực
            for (int y = 17; y <= 24; y += 2) HLine(t, 19, 28, y + dy, bone);
            VLine(t, 23, 15 + dy, 26 + dy, bone);
            // Mũ chóp nhọn & đầu lâu mắt đỏ rực
            FillRect(t, 19, 28 + dy, 28, 35 + dy, bone);
            FillRect(t, 17, 34 + dy, 30, 38 + dy, cloak);
            FillRect(t, 20, 38 + dy, 27, 42 + dy, cloak);
            FillRect(t, 22, 42 + dy, 25, 46 + dy, cloakHi);
            Plot(t, 21, 31 + dy, Hex(0xEF4444)); Plot(t, 26, 31 + dy, Hex(0xEF4444));
            // Đại lưỡi hái 2 đầu vắt chéo / vung lên khi tấn công
            int shift = atk > 0 ? 4 : 0;
            for (int i = 0; i < 36; i++)
            {
                int sx = 6 + i;
                int sy = (atk > 0 ? 36 - i / 2 : 8 + i);
                Plot(t, sx, sy, Hex(0xCBD5E1));
                Plot(t, sx, sy + 1, Hex(0x64748B));
            }
            // Lưỡi hái cong phát sáng ngọc lam
            FillEllipse(t, 10, (atk > 0 ? 36 : 12) + shift, 6, 3, blade);
            FillEllipse(t, 38, (atk > 0 ? 20 : 40), 7, 3, blade);
            Plot(t, 39, atk > 0 ? 20 : 41, bladeHi);
        }

        // ---------------------------------------------------------------------
        // BOSS 4: VAMPIRE LORD (Bá tước Ma Cà Rồng cánh dơi khổng lồ & huyết kiếm)
        // ---------------------------------------------------------------------
        private static void DrawBossVampireLord(Texture2D t, int dy, int atk)
        {
            Color wingDk = Hex(0x1E1B4B), wing = Hex(0x450A0A), crimson = Hex(0xDC2626), skin = Hex(0xE2E8F0), gold = Hex(0xFACC15);
            // Đôi cánh dơi khổng lồ giang rộng 2 bên
            int flap = atk > 0 ? 4 : 0;
            for (int i = 0; i < 14; i++)
            {
                FillRect(t, 2 + i, 18 + dy + flap - i / 3, 4 + i, 33 + dy + flap - i / 2, wingDk);
                FillRect(t, 43 - i, 18 + dy + flap - i / 3, 45 - i, 33 + dy + flap - i / 2, wingDk);
            }
            HLine(t, 2, 16, 32 + dy + flap, wing); HLine(t, 31, 45, 32 + dy + flap, wing);
            // Thân giáp đen viền vàng & áo choàng đỏ
            FillRect(t, 16, 6 + dy, 31, 28 + dy, Hex(0x111827));
            FillRect(t, 18, 12 + dy, 29, 27 + dy, crimson);
            HLine(t, 18, 29, 15 + dy, gold);
            // Cổ áo cao & đầu bá tước mắt đỏ
            FillRect(t, 14, 28 + dy, 17, 37 + dy, wing);
            FillRect(t, 30, 28 + dy, 33, 37 + dy, wing);
            FillRect(t, 19, 28 + dy, 28, 37 + dy, skin);
            FillRect(t, 19, 35 + dy, 28, 39 + dy, Hex(0x111827)); // tóc đen vuốt ngược
            Plot(t, 21, 32 + dy, Hex(0xEF4444)); Plot(t, 26, 32 + dy, Hex(0xEF4444));
            Plot(t, 22, 29 + dy, Color.white); Plot(t, 25, 29 + dy, Color.white); // nanh trắng
            // Huyết kiếm cầm tay
            FillRect(t, 34, 14 + dy, 36, 34 + dy + atk * 4, crimson);
            VLine(t, 35, 16 + dy, 33 + dy + atk * 4, Color.white);
            HLine(t, 32, 38, 15 + dy, gold);
        }

        // ---------------------------------------------------------------------
        // BOSS 5: BROODMOTHER SPIDER QUEEN (Quái Nhện Chúa mắt khổng lồ như ảnh)
        // ---------------------------------------------------------------------
        private static void DrawBossSpiderQueen(Texture2D t, int dy, int atk)
        {
            Color body = Hex(0x0D9488), bodyDk = Hex(0x1E3A8A), purple = Hex(0x7E22CE), neon = Hex(0x2DD4BF), fang = Hex(0xFACC15);
            // 6 chân nhện khổng lồ sắc nhọn
            int step = dy;
            for (int k = 0; k < 3; k++)
            {
                int ly = 10 + k * 7 + (k % 2 == 0 ? step : -step);
                FillRect(t, 2, ly, 12, ly + 2, purple);
                FillRect(t, 2, ly - 5, 4, ly, Hex(0xA3E635));
                FillRect(t, 35, ly, 45, ly + 2, purple);
                FillRect(t, 43, ly - 5, 45, ly, Hex(0xA3E635));
            }
            // Thân nhện chúa & vòng gai tím
            FillEllipse(t, 24, 21 + dy, 14, 13, bodyDk);
            FillEllipse(t, 24, 22 + dy, 12, 11, body);
            FillRect(t, 17, 32 + dy, 30, 38 + dy, purple);
            // Con mắt khổng lồ hồng-tím ở giữa như ảnh Dead Cells Conjunctivius!
            FillCircle(t, 24, 22 + dy, 6, Hex(0x1E1B4B));
            FillCircle(t, 23, 22 + dy, 4, Hex(0xEC4899));
            Plot(t, 23, 22 + dy, Color.black);
            Plot(t, 25, 24 + dy, Color.white);
            // Miệng nanh & túi độc
            FillRect(t, 18, 9 + dy, 29, 13 + dy, purple);
            HLine(t, 19, 28, 11 + dy, fang);
            FillCircle(t, 14, 27 + dy, 2, neon); FillCircle(t, 33, 27 + dy, 2, neon);
            if (atk > 0) { Plot(t, 24, 8, Hex(0xA3E635)); Plot(t, 23, 7, Hex(0xA3E635)); }
        }

        // ---------------------------------------------------------------------
        // BOSS 6: PHANTOM DREAD KNIGHT (Đại Kỵ Sĩ Giáp Sắt Khiên & Đại Kiếm như ảnh)
        // ---------------------------------------------------------------------
        private static void DrawBossPhantomKnight(Texture2D t, int dy, int atk)
        {
            Color steel = Hex(0x64748B), steelHi = Hex(0xE2E8F0), dk = Hex(0x1E293B), red = Hex(0xDC2626), cyan = Hex(0x38BDF8);
            // Thân giáp nặng & áo choàng
            FillRect(t, 14, 5, 20, 13, dk);
            FillRect(t, 27, 5, 33, 13, dk);
            FillRect(t, 13, 12 + dy, 34, 28 + dy, steel);
            FillRect(t, 16, 14 + dy, 31, 26 + dy, dk);
            // Chữ thập đỏ/lam giữa ngực
            VLine(t, 23, 16 + dy, 25 + dy, cyan); HLine(t, 19, 27, 21 + dy, cyan);
            // Mũ giáp Grand Knight + chỏm lông đỏ tung bay
            FillRect(t, 16, 28 + dy, 31, 39 + dy, steel);
            HLine(t, 17, 30, 39 + dy, steelHi);
            FillRect(t, 19, 31 + dy, 28, 34 + dy, Hex(0x090B12));
            Plot(t, 21, 32 + dy, red); Plot(t, 26, 32 + dy, red);
            FillRect(t, 19, 40 + dy, 28, 45 + dy, red);
            // Khiên tháp khổng lồ tay trái
            FillRect(t, 4, 10 + dy, 13, 29 + dy, dk);
            FillRect(t, 5, 11 + dy, 12, 28 + dy, steelHi);
            FillRect(t, 7, 14 + dy, 10, 25 + dy, red);
            // Đại kiếm bản to tay phải (vung cao khi attack)
            int swY = atk > 0 ? 22 : 10 + dy;
            FillRect(t, 36, swY, 41, swY + 24, steelHi);
            VLine(t, 38, swY + 1, swY + 23, Color.white);
            HLine(t, 34, 43, swY, Hex(0xFACC15));
        }

        // ---------------------------------------------------------------------
        // BOSS 7: VOID CULTIST ARCHMAGE (Anubis / Pháp sư Hư Vô Pharaoh như ảnh)
        // ---------------------------------------------------------------------
        private static void DrawBossVoidCultist(Texture2D t, int dy, int atk)
        {
            Color robe = Hex(0x1E1B4B), gold = Hex(0xF59E0B), goldHi = Hex(0xFDE047), teal = Hex(0x0284C7), eye = Hex(0xEF4444);
            // Cánh giáp vàng Ai Cập 2 bên như ảnh Anubis!
            for (int k = 0; k < 4; k++)
            {
                FillRect(t, 6 + k * 2, 14 + k * 3 + dy, 14, 16 + k * 3 + dy, gold);
                FillRect(t, 33, 14 + k * 3 + dy, 41 - k * 2, 16 + k * 3 + dy, gold);
            }
            // Áo choàng tối + dây đeo vàng
            FillRect(t, 15, 6 + dy, 32, 29 + dy, robe);
            FillRect(t, 18, 18 + dy, 29, 25 + dy, teal);
            FillRect(t, 22, 19 + dy, 25, 22 + dy, eye);
            // Mũ Pharaoh sọc vàng-lam + tai Anubis nhọn
            FillRect(t, 15, 28 + dy, 32, 38 + dy, gold);
            for (int y = 29; y <= 37; y += 2) HLine(t, 16, 31, y + dy, teal);
            FillRect(t, 18, 38 + dy, 21, 45 + dy, Hex(0x0F172A));
            FillRect(t, 26, 38 + dy, 29, 45 + dy, Hex(0x0F172A));
            FillRect(t, 19, 28 + dy, 28, 35 + dy, Hex(0x27130C));
            Plot(t, 21, 32 + dy, eye); Plot(t, 26, 32 + dy, eye);
            // Quyền trượng thần Ai Cập tay phải phát sáng ngọc đỏ
            VLine(t, 9, 6 + dy, 34 + dy + atk * 3, gold);
            VLine(t, 10, 6 + dy, 34 + dy + atk * 3, goldHi);
            FillCircle(t, 9, 36 + dy + atk * 3, 3, eye);
            Plot(t, 9, 36 + dy + atk * 3, Color.white);
        }

        // ---------------------------------------------------------------------
        // BOSS 8: GRAND SHADOW ASSASSIN (Chiến binh Bóng Tối Song Kiếm như ảnh)
        // ---------------------------------------------------------------------
        private static void DrawBossShadowAssassin(Texture2D t, int dy, int atk)
        {
            Color cloth = Hex(0x312E81), gold = Hex(0xF59E0B), crimson = Hex(0xF43F5E), bladeA = Hex(0xFDE047), bladeB = Hex(0xFB7185);
            // Thế đứng tấn rộng linh hoạt
            FillRect(t, 13, 4, 18, 14, cloth);
            FillRect(t, 29, 4, 34, 14, cloth);
            FillRect(t, 17, 13 + dy, 30, 27 + dy, cloth);
            HLine(t, 17, 30, 17 + dy, gold);
            // Cầu vai vàng to & khăn quàng bay
            FillCircle(t, 15, 26 + dy, 4, gold);
            FillCircle(t, 32, 26 + dy, 4, gold);
            FillRect(t, 19, 28 + dy, 28, 36 + dy, Hex(0x0F172A));
            FillRect(t, 17, 35 + dy, 30, 39 + dy, Hex(0xE2E8F0)); // tóc trắng tung bay
            Plot(t, 21, 32 + dy, crimson); Plot(t, 26, 32 + dy, crimson);
            // Song kiếm khổng lồ 2 tay: 1 kiếm vác vai vàng sáng, 1 kiếm huyết sắc hướng tới trước!
            for (int i = 0; i < 18; i++)
            {
                Plot(t, 4 + i, 30 + i / 3 + dy, bladeA);
                Plot(t, 4 + i, 31 + i / 3 + dy, Color.white);
                Plot(t, 30 + i, 18 - i / 2 + dy + atk * 6, bladeB);
                Plot(t, 30 + i, 19 - i / 2 + dy + atk * 6, Color.white);
            }
        }

        // ---------------------------------------------------------------------
        // BOSS 9: GREEDY GOBLIN KING (Vua Yêu Tinh khổng lồ sừng & trượng vàng)
        // ---------------------------------------------------------------------
        private static void DrawBossGoblinKing(Texture2D t, int dy, int atk)
        {
            Color skin = Hex(0x4D7C0F), skinHi = Hex(0x84CC16), cloak = Hex(0x991B1B), gold = Hex(0xFACC15), fur = Hex(0xD97706);
            // Thân vạm vỡ đồ sộ
            FillRect(t, 14, 4, 21, 12, Hex(0x451A03));
            FillRect(t, 26, 4, 33, 12, Hex(0x451A03));
            FillRect(t, 11, 11 + dy, 36, 28 + dy, cloak);
            FillRect(t, 14, 14 + dy, 33, 27 + dy, skin);
            FillRect(t, 13, 24 + dy, 34, 28 + dy, fur); // cổ áo lông thú
            HLine(t, 14, 33, 14 + dy, gold); // đai vàng bụng phệ
            // Đầu Goblin King có sừng & vương miện
            FillRect(t, 16, 28 + dy, 31, 38 + dy, skinHi);
            FillRect(t, 13, 33 + dy, 16, 41 + dy, Hex(0xFEF3C7)); // sừng trái
            FillRect(t, 31, 33 + dy, 34, 41 + dy, Hex(0xFEF3C7)); // sừng phải
            FillRect(t, 18, 38 + dy, 29, 42 + dy, gold); // vương miện vàng
            Plot(t, 20, 33 + dy, Hex(0xEF4444)); Plot(t, 27, 33 + dy, Hex(0xEF4444));
            FillRect(t, 20, 29 + dy, 27, 31 + dy, Color.white); // nanh lớn
            // Chùy vàng khổng lồ
            FillRect(t, 38, 12 + dy + atk * 4, 41, 33 + dy + atk * 4, Hex(0x78350F));
            FillCircle(t, 40, 35 + dy + atk * 4, 5, gold);
            Plot(t, 39, 36 + dy + atk * 4, Color.white);
        }

        // ---------------------------------------------------------------------
        // CÁC MẪU QUÁI THƯỜNG 32x32 ĐẶC TRƯNG TỪNG LOÀI
        // ---------------------------------------------------------------------
        private static void DrawSpiderMob(Texture2D t, Color dk, Color md, Color eye, int dy, int atk)
        {
            for (int k = 0; k < 3; k++)
            {
                FillRect(t, 4, 8 + k * 5 + dy, 10, 9 + k * 5 + dy, dk);
                FillRect(t, 21, 8 + k * 5 + dy, 27, 9 + k * 5 + dy, dk);
            }
            FillCircle(t, 16, 16 + dy, 7, dk);
            FillCircle(t, 16, 17 + dy, 5, md);
            Plot(t, 13, 15 + dy, eye); Plot(t, 18, 15 + dy, eye);
            if (atk > 0) { Plot(t, 14, 11, Color.white); Plot(t, 17, 11, Color.white); }
        }

        private static void DrawBeetleMob(Texture2D t, Color dk, Color shell, Color glow, int dy, int atk)
        {
            for (int k = 0; k < 3; k++)
            {
                HLine(t, 5, 9, 9 + k * 5 + dy, dk);
                HLine(t, 22, 26, 9 + k * 5 + dy, dk);
            }
            FillEllipse(t, 16, 16 + dy, 7, 9, dk);
            FillEllipse(t, 16, 16 + dy, 5, 7, shell);
            VLine(t, 16, 10 + dy, 23 + dy, dk);
            Plot(t, 13, 23 + dy, glow); Plot(t, 19, 23 + dy, glow);
            if (atk > 0) FillCircle(t, 16, 26 + dy, 2, glow);
        }

        private static void DrawHornedKnightMob(Texture2D t, Color dk, Color md, Color horn, int dy, int atk)
        {
            FillRect(t, 9, 5, 13, 10, dk); FillRect(t, 18, 5, 22, 10, dk);
            FillRect(t, 8, 10 + dy, 23, 24 + dy, md);
            FillRect(t, 11, 13 + dy, 20, 21 + dy, dk);
            FillRect(t, 6, 22 + dy, 9, 27 + dy, horn);
            FillRect(t, 22, 22 + dy, 25, 27 + dy, horn);
            Plot(t, 13, 18 + dy, Hex(0xEF4444)); Plot(t, 18, 18 + dy, Hex(0xEF4444));
            if (atk > 0) HLine(t, 11, 20, 24 + dy, horn);
        }

        private static void DrawWispMob(Texture2D t, Color outer, Color core, int dy, int atk)
        {
            FillCircle(t, 16, 17 + dy, 7 + atk, outer);
            FillCircle(t, 16, 17 + dy, 4, core);
            FillCircle(t, 16, 18 + dy, 2, Color.white);
            Plot(t, 13, 16 + dy, Hex(0x0F172A)); Plot(t, 19, 16 + dy, Hex(0x0F172A));
        }

        private static void DrawGhostMob(Texture2D t, Color dk, Color body, Color crown, int dy, int atk)
        {
            FillEllipse(t, 16, 15 + dy, 8, 9, dk);
            FillEllipse(t, 16, 16 + dy, 7, 8, body);
            for (int x = 10; x <= 22; x += 4) FillRect(t, x, 5 + dy, x + 2, 8 + dy, body);
            FillRect(t, 12, 23 + dy, 19, 27 + dy, crown);
            Plot(t, 13, 17 + dy, Hex(0xEF4444)); Plot(t, 18, 17 + dy, Hex(0xEF4444));
            if (atk > 0) HLine(t, 13, 18, 13 + dy, Color.black);
        }

        private static void DrawKnightMob(Texture2D t, Color armor, Color plume, Color weapon, bool shield, int dy, int atk)
        {
            FillRect(t, 11, 5, 14, 10, Hex(0x1E293B)); FillRect(t, 17, 5, 20, 10, Hex(0x1E293B));
            FillRect(t, 10, 10 + dy, 21, 22 + dy, armor);
            FillRect(t, 11, 21 + dy, 20, 27 + dy, armor);
            FillRect(t, 13, 27 + dy, 18, 30 + dy, plume);
            FillRect(t, 13, 22 + dy, 18, 24 + dy, Color.black);
            Plot(t, 14, 23 + dy, Hex(0xEF4444)); Plot(t, 17, 23 + dy, Hex(0xEF4444));
            if (shield) FillRect(t, 6, 11 + dy, 9, 20 + dy, plume);
            FillRect(t, 23, 12 + dy + atk * 4, 25, 25 + dy + atk * 4, weapon);
        }

        private static void DrawShamanMob(Texture2D t, Color skin, Color mask, Color gem, int dy, int atk)
        {
            FillRect(t, 11, 6 + dy, 20, 19 + dy, Hex(0x78350F));
            FillRect(t, 10, 18 + dy, 21, 27 + dy, mask);
            FillRect(t, 12, 16 + dy, 19, 20 + dy, skin);
            Plot(t, 13, 22 + dy, Color.red); Plot(t, 18, 22 + dy, Color.red);
            VLine(t, 24, 6 + dy, 26 + dy + atk * 3, Hex(0x92400E));
            FillCircle(t, 24, 27 + dy + atk * 3, 2, gem);
        }

        private static void DrawArcherMob(Texture2D t, Color bone, Color hood, Color bow, int dy, int atk)
        {
            FillRect(t, 11, 6 + dy, 20, 18 + dy, hood);
            FillRect(t, 12, 19 + dy, 19, 26 + dy, bone);
            FillRect(t, 11, 25 + dy, 20, 28 + dy, hood);
            Plot(t, 14, 22 + dy, Color.red); Plot(t, 17, 22 + dy, Color.red);
            for (int y = 10; y <= 22; y++) Plot(t, 24 + (Mathf.Abs(y - 16) < 4 ? 1 : 0), y + dy, bow);
            if (atk > 0) HLine(t, 22, 28, 16 + dy, Color.white);
        }

        private static void DrawMageMob(Texture2D t, Color dk, Color hi, Color staffGem, int dy, int atk)
        {
            FillRect(t, 10, 6 + dy, 21, 25 + dy, dk);
            FillRect(t, 12, 19 + dy, 19, 24 + dy, Color.black);
            HLine(t, 11, 20, 26 + dy, hi);
            Plot(t, 14, 21 + dy, staffGem); Plot(t, 17, 21 + dy, staffGem);
            VLine(t, 24, 6 + dy, 24 + dy + atk * 3, Hex(0x92400E));
            FillCircle(t, 24, 26 + dy + atk * 3, 3, staffGem);
        }

        private static void DrawBatMob(Texture2D t, Color dk, Color hi, Color eye, int dy, int atk)
        {
            int flap = dy * 2 - atk * 2;
            FillRect(t, 3, 15 + flap, 11, 22 + flap, dk);
            FillRect(t, 20, 15 + flap, 28, 22 + flap, dk);
            FillCircle(t, 16, 16, 5, hi);
            Plot(t, 14, 17, eye); Plot(t, 18, 17, eye);
            Plot(t, 14, 21, hi); Plot(t, 18, 21, hi);
        }

        private static void DrawSlimeMob(Texture2D t, Color dk, Color hi, int dy, int atk)
        {
            FillEllipse(t, 16, 13 + dy, 9 + atk, 7 - atk, dk);
            FillEllipse(t, 16, 14 + dy, 7 + atk, 5 - atk, hi);
            Plot(t, 13, 15 + dy, Color.black); Plot(t, 19, 15 + dy, Color.black);
            Plot(t, 12, 17 + dy, Color.white);
        }

        private static void DrawGolemMob(Texture2D t, Color dk, Color md, Color core, int dy, int atk)
        {
            FillRect(t, 9, 4, 14, 10, dk); FillRect(t, 17, 4, 22, 10, dk);
            FillRect(t, 8, 9 + dy, 23, 21 + dy, md);
            FillRect(t, 11, 21 + dy, 20, 27 + dy, md);
            FillCircle(t, 16, 15 + dy, 2, core);
            Plot(t, 13, 24 + dy, core); Plot(t, 18, 24 + dy, core);
            FillRect(t, 4, 10 + dy + atk * 5, 7, 19 + dy + atk * 5, dk);
            FillRect(t, 24, 10 + dy + atk * 5, 27, 19 + dy + atk * 5, dk);
        }

        private static void DrawApeMob(Texture2D t, Color md, Color hi, Color face, int dy, int atk)
        {
            FillEllipse(t, 16, 14 + dy, 9, 8, hi);
            FillRect(t, 5, 7 + dy + atk * 4, 10, 16 + dy + atk * 4, md);
            FillRect(t, 21, 7 + dy + atk * 4, 26, 16 + dy + atk * 4, md);
            FillCircle(t, 16, 22 + dy, 5, hi);
            FillRect(t, 13, 19 + dy, 18, 23 + dy, face);
            Plot(t, 14, 21 + dy, Hex(0xEF4444)); Plot(t, 17, 21 + dy, Hex(0xEF4444));
            Plot(t, 16, 25 + dy, Hex(0xF59E0B));
        }

        private static void DrawTribesmanMob(Texture2D t, int dy, int atk)
        {
            FillRect(t, 11, 5 + dy, 20, 17 + dy, Hex(0xB45309));
            FillRect(t, 11, 5 + dy, 20, 9 + dy, Hex(0x15803D));
            FillCircle(t, 16, 21 + dy, 5, Hex(0xD97706));
            FillRect(t, 14, 26 + dy, 17, 30 + dy, Hex(0x22C55E));
            Plot(t, 14, 21 + dy, Color.black); Plot(t, 18, 21 + dy, Color.black);
            VLine(t, 24, 4 + dy + atk * 4, 26 + dy + atk * 4, Hex(0x78350F));
            FillRect(t, 23, 27 + dy + atk * 4, 25, 30 + dy + atk * 4, Color.white);
        }

        private static void DrawWolfMob(Texture2D t, Color dk, Color hi, Color eye, int dy, int atk)
        {
            FillRect(t, 7, 6, 10, 10, dk); FillRect(t, 20, 6, 23, 10, dk);
            FillRect(t, 7, 10 + dy, 22, 18 + dy, dk);
            FillRect(t, 9, 12 + dy, 20, 16 + dy, hi);
            FillRect(t, 18, 17 + dy, 27, 24 + dy, hi);
            Plot(t, 19, 25 + dy, dk); Plot(t, 23, 25 + dy, dk);
            Plot(t, 22, 21 + dy, eye);
            if (atk > 0) HLine(t, 23, 27, 18 + dy, Color.white);
        }

        private static void DrawLizardMob(Texture2D t, Color dk, Color spine, int dy, int atk)
        {
            FillEllipse(t, 16, 14 + dy, 7, 8, dk);
            VLine(t, 16, 10 + dy, 25 + dy, spine);
            Plot(t, 13, 21 + dy, Hex(0xFACC15)); Plot(t, 19, 21 + dy, Hex(0xFACC15));
            if (atk > 0) FillCircle(t, 16, 25 + dy, 2, spine);
        }

        private static void DrawPirateMob(Texture2D t, int dy, int atk)
        {
            FillRect(t, 11, 5 + dy, 20, 18 + dy, Hex(0x1E3A8A));
            FillCircle(t, 16, 22 + dy, 5, Hex(0xFDBA74));
            FillRect(t, 11, 24 + dy, 20, 27 + dy, Hex(0xDC2626)); // khăn hải tặc
            Plot(t, 14, 21 + dy, Color.black); Plot(t, 18, 21 + dy, Color.black);
            FillRect(t, 22, 14 + dy + atk * 4, 26, 22 + dy + atk * 4, Hex(0xCBD5E1)); // kiếm/móc sắt
        }

        private static void DrawCrabMob(Texture2D t, int dy, int atk)
        {
            FillEllipse(t, 16, 13 + dy, 8, 6, Hex(0xDC2626));
            FillEllipse(t, 16, 14 + dy, 6, 4, Hex(0xF97316));
            FillCircle(t, 6, 18 + dy + atk * 3, 4, Hex(0x94A3B8));
            FillCircle(t, 26, 18 + dy + atk * 3, 4, Hex(0x94A3B8));
            Plot(t, 13, 18 + dy, Color.white); Plot(t, 19, 18 + dy, Color.white);
        }

        private static void DrawPufferMob(Texture2D t, int dy, int atk)
        {
            int r = 7 + atk * 2;
            FillCircle(t, 16, 16 + dy, r, Hex(0x0284C7));
            FillCircle(t, 16, 15 + dy, r - 2, Hex(0x7DD3FC));
            Plot(t, 13, 17 + dy, Color.black); Plot(t, 19, 17 + dy, Color.black);
            Plot(t, 16, 16 + r + dy, Hex(0xA3E635)); Plot(t, 16, 16 - r + dy, Hex(0xA3E635));
            Plot(t, 16 - r, 16 + dy, Hex(0xA3E635)); Plot(t, 16 + r, 16 + dy, Hex(0xA3E635));
        }

        private static void DrawPumpkinMob(Texture2D t, int dy, int atk)
        {
            FillRect(t, 11, 5 + dy, 20, 14 + dy, Hex(0x312E81));
            FillEllipse(t, 16, 20 + dy, 7, 6, Hex(0xEA580C));
            FillRect(t, 15, 26 + dy, 17, 29 + dy, Hex(0x15803D));
            Plot(t, 13, 21 + dy, Hex(0xFEF08A)); Plot(t, 19, 21 + dy, Hex(0xFEF08A));
            HLine(t, 13, 19, 17 + dy, Hex(0xFEF08A));
            if (atk > 0) FillCircle(t, 16, 20 + dy, 2, Hex(0xFACC15));
        }

        private static void DrawImpMob(Texture2D t, int dy, int atk)
        {
            FillRect(t, 11, 6 + dy, 20, 23 + dy, Hex(0xDC2626));
            Plot(t, 12, 25 + dy, Hex(0xFACC15)); Plot(t, 19, 25 + dy, Hex(0xFACC15));
            Plot(t, 14, 20 + dy, Hex(0xFEF08A)); Plot(t, 17, 20 + dy, Hex(0xFEF08A));
            VLine(t, 24, 6 + dy + atk * 4, 26 + dy + atk * 4, Hex(0xF97316));
            HLine(t, 22, 26, 26 + dy + atk * 4, Hex(0xFDE047));
        }

        // =====================================================================
        // MODEL KHI CHẾT (Đổ gục / vỡ vụn theo từng loài)
        // =====================================================================
        private static void DrawMobDeath(Texture2D t, EnemyType type)
        {
            Color bone = Hex(0xCBD5E1), dk = Hex(0x334155), ash = Hex(0x475569);
            if (type == EnemyType.SLIME_SPLITTER || type == EnemyType.MAGMA_SLIME)
            {
                Color puddle = type == EnemyType.MAGMA_SLIME ? Hex(0xEA580C) : Hex(0x22C55E);
                FillEllipse(t, 16, 8, 11, 3, puddle);
                FillCircle(t, 9, 10, 2, puddle); FillCircle(t, 24, 9, 2, puddle);
                return;
            }
            if (type == EnemyType.ARCHER || type == EnemyType.SKELETON_WARRIOR || type == EnemyType.BONE_MAGE)
            {
                FillEllipse(t, 16, 8, 9, 3, Hex(0x1E293B));
                FillCircle(t, 12, 10, 3, bone); Plot(t, 11, 10, Color.black);
                HLine(t, 16, 24, 8, bone); HLine(t, 18, 23, 10, bone);
                return;
            }
            if (type == EnemyType.JUNGLE_GOLEM || type == EnemyType.BARRICADE_GOLEM || type == EnemyType.MINI_GOLEM)
            {
                Color rubble = type == EnemyType.BARRICADE_GOLEM ? Hex(0x7F1D1D) : Hex(0x475569);
                FillRect(t, 7, 5, 13, 10, rubble);
                FillRect(t, 15, 6, 21, 11, rubble);
                FillRect(t, 20, 5, 25, 8, dk);
                return;
            }
            FillEllipse(t, 16, 9, 10, 4, ash);
            FillRect(t, 9, 8, 22, 11, dk);
            Plot(t, 12, 11, Hex(0xEF4444));
        }

        private static void DrawBossDeath(Texture2D t, EnemyType type, BiomeTheme biome)
        {
            Color rubble = Hex(0x475569), gold = Hex(0xFACC15);
            if (type == EnemyType.SLIME_KING)
            {
                FillEllipse(t, 24, 11, 18, 5, Hex(0x0284C7));
                FillRect(t, 19, 13, 29, 18, gold); // vương miện rơi giữa vũng slime
                Plot(t, 24, 15, Hex(0xEF4444));
                return;
            }
            if (type == EnemyType.GOLEM)
            {
                Color rock = biome == BiomeTheme.FROZEN ? Hex(0x0284C7) : (biome == BiomeTheme.HELL ? Hex(0x7F1D1D) : rubble);
                FillRect(t, 8, 6, 20, 14, rock);
                FillRect(t, 22, 7, 36, 15, rock);
                FillCircle(t, 24, 12, 3, Hex(0x475569)); // lõi tắt
                return;
            }
            // Các Boss khác: áo choàng/giáp đổ gục + vũ khí/vương miện gãy nằm cạnh
            FillEllipse(t, 24, 10, 16, 5, Hex(0x1E293B));
            FillRect(t, 12, 9, 34, 15, Hex(0x334155));
            HLine(t, 14, 32, 12, gold);
            FillCircle(t, 35, 12, 3, Hex(0xCBD5E1));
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
