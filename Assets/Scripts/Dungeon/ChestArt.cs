using UnityEngine;

namespace InfiniteDungeon.Dungeon
{
    /// <summary>
    /// Sinh sprite pixel art sắc nét cho Rương Thưởng Thường và Rương Thưởng Boss
    /// (đóng, hé mở, bật nắp, đã mở đầy kho báu + hạt lấp lánh).
    /// </summary>
    public static class ChestArt
    {
        private static Sprite[] _normalFrames; // 0: closed, 1: crack, 2: burst, 3: opened
        private static Sprite[] _bossFrames;   // 0: closed, 1: crack, 2: burst, 3: opened
        private static Sprite _sparkleSprite;
        private static Sprite _glowSprite;

        public static Sprite[] GetNormalFrames()
        {
            if (_normalFrames == null)
                _normalFrames = new[] { BuildNormal(0), BuildNormal(1), BuildNormal(2), BuildNormal(3) };
            return _normalFrames;
        }

        public static Sprite[] GetBossFrames()
        {
            if (_bossFrames == null)
                _bossFrames = new[] { BuildBoss(0), BuildBoss(1), BuildBoss(2), BuildBoss(3) };
            return _bossFrames;
        }

        public static Sprite GetSparkleSprite()
        {
            if (_sparkleSprite != null) return _sparkleSprite;
            var tex = MakeTex(9, 9);
            Color w = Color.white;
            Color g = new Color(1f, 0.92f, 0.45f, 0.85f);
            for (int i = 0; i < 9; i++)
            {
                tex.SetPixel(4, i, (i >= 2 && i <= 6) ? w : g);
                tex.SetPixel(i, 4, (i >= 2 && i <= 6) ? w : g);
            }
            tex.SetPixel(3, 3, g); tex.SetPixel(5, 3, g);
            tex.SetPixel(3, 5, g); tex.SetPixel(5, 5, g);
            tex.Apply();
            _sparkleSprite = Sprite.Create(tex, new Rect(0, 0, 9, 9), new Vector2(0.5f, 0.5f), 16f);
            return _sparkleSprite;
        }

        public static Sprite GetGlowSprite()
        {
            if (_glowSprite != null) return _glowSprite;
            int s = 32;
            var tex = MakeTex(s, s);
            float c = (s - 1) * 0.5f;
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * 0.65f;
                    tex.SetPixel(x, y, new Color(1f, 0.95f, 0.75f, a));
                }
            tex.Apply();
            _glowSprite = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 16f);
            return _glowSprite;
        }

        // =====================================================================
        // RƯƠNG THƯỞNG THƯỜNG (24x24, gỗ sồi ấm + đai vàng/đồng + khóa bạc)
        // =====================================================================
        private static Sprite BuildNormal(int stage)
        {
            int w = 24, h = 24;
            var tex = MakeTex(w, h);

            Color outline = Hex(0x1B120C);
            Color woodDark = Hex(0x4E2814);
            Color woodMid = Hex(0x784020);
            Color woodLight = Hex(0x9C592E);
            Color trimDark = Hex(0xB87314);
            Color trimMid = Hex(0xE8A824);
            Color trimHi = Hex(0xFFE066);
            Color lockDark = Hex(0x5B6876);
            Color lockMid = Hex(0x9BA9B8);
            Color lockHi = Hex(0xDCE6F0);
            Color shadow = new Color(0f, 0f, 0f, 0.34f);

            // Bóng đổ dưới chân rương
            FillRect(tex, 3, 1, 20, 3, shadow);

            // Thân dưới rương (y: 3..11, x: 3..20)
            FillRect(tex, 3, 3, 20, 11, outline);
            FillRect(tex, 4, 4, 19, 10, woodDark);
            FillRect(tex, 5, 5, 18, 9, woodMid);
            // Vân gỗ ngang
            HLine(tex, 5, 18, 7, woodDark);
            HLine(tex, 5, 18, 9, woodLight);

            // Viền vàng thân dưới + 2 đai dọc
            VLine(tex, 4, 4, 10, trimMid);
            VLine(tex, 19, 4, 10, trimMid);
            HLine(tex, 4, 19, 4, trimDark);
            FillRect(tex, 6, 4, 7, 10, trimMid);
            FillRect(tex, 16, 4, 17, 10, trimMid);
            VLine(tex, 6, 5, 9, trimHi);
            VLine(tex, 16, 5, 9, trimHi);

            if (stage == 0 || stage == 1)
            {
                int lift = stage == 1 ? 2 : 0;
                // Khe sáng hé mở khi rung
                if (stage == 1)
                {
                    HLine(tex, 4, 19, 11, Hex(0xFFE66D));
                    HLine(tex, 5, 18, 12, Hex(0xFFF6B3));
                }

                // Nắp rương đóng/hé
                int y0 = 11 + lift;
                int y1 = 19 + lift;
                FillRect(tex, 3, y0, 20, y1, outline);
                FillRect(tex, 5, y0 + 1, 18, y1 - 1, woodMid);
                HLine(tex, 5, 18, y1 - 1, woodLight);
                HLine(tex, 5, 18, y0 + 2, woodDark);
                // Bo góc trên nắp
                tex.SetPixel(3, y1, Color.clear);
                tex.SetPixel(20, y1, Color.clear);
                tex.SetPixel(4, y1, outline);
                tex.SetPixel(19, y1, outline);

                // Đai vàng trên nắp
                FillRect(tex, 6, y0 + 1, 7, y1 - 1, trimMid);
                FillRect(tex, 16, y0 + 1, 17, y1 - 1, trimMid);
                VLine(tex, 7, y0 + 2, y1 - 1, trimHi);
                VLine(tex, 17, y0 + 2, y1 - 1, trimHi);
                HLine(tex, 4, 19, y0 + 1, trimMid);
                HLine(tex, 4, 19, y0, trimDark);

                // Ổ khóa bạc ở giữa
                int ky = 8 + (stage == 1 ? 1 : 0);
                FillRect(tex, 10, ky, 13, ky + 4, outline);
                FillRect(tex, 11, ky + 1, 12, ky + 3, lockMid);
                tex.SetPixel(11, ky + 3, lockHi);
                tex.SetPixel(12, ky + 1, lockDark);
                // Quai khóa
                tex.SetPixel(11, ky + 4, lockHi);
                tex.SetPixel(12, ky + 4, lockHi);
                // Lỗ khóa
                tex.SetPixel(11, ky + 2, outline);
            }
            else
            {
                // Nắp bật ra phía sau (stage 2: bật cao, stage 3: mở hẳn)
                int lidTop = stage == 2 ? 22 : 21;
                FillRect(tex, 3, 13, 20, lidTop, outline);
                FillRect(tex, 4, 14, 19, lidTop - 1, Hex(0x361B0D)); // mặt trong nắp tối
                HLine(tex, 4, 19, lidTop - 1, woodMid);
                HLine(tex, 11, 12, lidTop, trimHi); // chốt khóa trên đỉnh nắp

                // Đống vàng ròng & ngọc tràn ra trong lòng rương
                Color goldDark = Hex(0xC98A12);
                Color goldMid = Hex(0xF6C62E);
                Color goldHi = Hex(0xFFF39C);
                FillRect(tex, 4, 10, 19, 14, goldDark);
                FillRect(tex, 5, 11, 18, 14, goldMid);
                HLine(tex, 6, 17, 13, goldHi);
                HLine(tex, 7, 16, 14, goldHi);

                // Đá quý nhiều màu
                tex.SetPixel(7, 13, Hex(0x34D399)); tex.SetPixel(8, 13, Hex(0xA7F3D0)); // ngọc lục bảo
                tex.SetPixel(12, 14, Hex(0xEF4444)); tex.SetPixel(13, 14, Hex(0xFCA5A5)); // hồng ngọc
                tex.SetPixel(16, 13, Hex(0x38BDF8)); tex.SetPixel(16, 12, Hex(0x0284C7)); // sapphire

                // Vàng rơi vương vãi dưới sàn trước rương
                tex.SetPixel(2, 2, goldMid); tex.SetPixel(3, 2, goldHi);
                tex.SetPixel(9, 2, goldMid); tex.SetPixel(10, 2, goldHi);
                tex.SetPixel(20, 2, goldMid); tex.SetPixel(21, 3, goldHi);
                tex.SetPixel(5, 1, Hex(0x34D399)); // viên ngọc rơi bên trái
                tex.SetPixel(18, 1, Hex(0xA855F7)); // thạch anh tím rơi bên phải

                // Viền miệng rương trước
                HLine(tex, 4, 19, 10, trimMid);
                HLine(tex, 5, 18, 11, trimHi);
                FillRect(tex, 10, 8, 13, 10, lockMid);
                tex.SetPixel(11, 9, outline);

                // Tia sáng lấp lánh khi vừa bật mở (stage 2)
                if (stage == 2)
                {
                    tex.SetPixel(6, 17, Color.white);
                    tex.SetPixel(12, 18, Color.white);
                    tex.SetPixel(17, 17, Color.white);
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.35f), 16f);
        }

        // =====================================================================
        // RƯƠNG THƯỞNG BOSS (28x28, gỗ gụ hoàng gia + vàng ròng + ngọc + kiếm)
        // =====================================================================
        private static Sprite BuildBoss(int stage)
        {
            int w = 28, h = 28;
            var tex = MakeTex(w, h);

            Color outline = Hex(0x160C18);
            Color woodDark = Hex(0x3B1822);
            Color woodMid = Hex(0x5E2432);
            Color woodLight = Hex(0x843648);
            Color goldDark = Hex(0xB4690E);
            Color goldMid = Hex(0xF5B82E);
            Color goldHi = Hex(0xFFF199);
            Color ruby = Hex(0xF43F5E);
            Color rubyHi = Hex(0xFDA4AF);
            Color shadow = new Color(0f, 0f, 0f, 0.38f);

            FillRect(tex, 3, 1, 24, 3, shadow);

            // Thân rương hoàng gia
            FillRect(tex, 3, 3, 24, 12, outline);
            FillRect(tex, 4, 4, 23, 11, woodDark);
            FillRect(tex, 5, 5, 22, 10, woodMid);
            HLine(tex, 5, 22, 8, woodLight);

            // Khung vàng dày + 2 đai vàng chạm ngọc đỏ
            VLine(tex, 4, 4, 11, goldMid);
            VLine(tex, 23, 4, 11, goldMid);
            HLine(tex, 4, 23, 4, goldDark);
            FillRect(tex, 7, 4, 8, 11, goldMid);
            FillRect(tex, 19, 4, 20, 11, goldMid);
            VLine(tex, 7, 5, 10, goldHi);
            VLine(tex, 19, 5, 10, goldHi);
            // Đính ruby 2 bên
            tex.SetPixel(5, 7, ruby); tex.SetPixel(5, 8, rubyHi);
            tex.SetPixel(22, 7, ruby); tex.SetPixel(22, 8, rubyHi);

            if (stage == 0 || stage == 1)
            {
                int lift = stage == 1 ? 2 : 0;
                if (stage == 1)
                {
                    HLine(tex, 4, 23, 12, Hex(0xFDE047));
                    HLine(tex, 5, 22, 13, Color.white);
                }

                int y0 = 12 + lift;
                int y1 = 22 + lift;
                FillRect(tex, 3, y0, 24, y1, outline);
                FillRect(tex, 5, y0 + 1, 22, y1 - 1, woodMid);
                HLine(tex, 5, 22, y1 - 1, woodLight);
                HLine(tex, 5, 22, y0 + 2, woodDark);
                tex.SetPixel(3, y1, Color.clear); tex.SetPixel(24, y1, Color.clear);
                tex.SetPixel(3, y1 - 1, Color.clear); tex.SetPixel(24, y1 - 1, Color.clear);
                tex.SetPixel(4, y1 - 1, outline); tex.SetPixel(23, y1 - 1, outline);

                // Đai vàng nắp
                FillRect(tex, 7, y0 + 1, 8, y1 - 1, goldMid);
                FillRect(tex, 19, y0 + 1, 20, y1 - 1, goldMid);
                VLine(tex, 8, y0 + 2, y1 - 1, goldHi);
                VLine(tex, 20, y0 + 2, y1 - 1, goldHi);
                HLine(tex, 4, 23, y0 + 1, goldMid);
                HLine(tex, 4, 23, y0, goldDark);

                // Vương miện / huy hiệu đỉnh nắp
                FillRect(tex, 11, y1, 16, y1 + 2, goldMid);
                tex.SetPixel(11, y1 + 2, goldHi);
                tex.SetPixel(13, y1 + 3, goldHi);
                tex.SetPixel(14, y1 + 3, goldHi);
                tex.SetPixel(16, y1 + 2, goldHi);
                tex.SetPixel(13, y1 + 1, ruby); tex.SetPixel(14, y1 + 1, rubyHi);

                // Ổ khóa vàng gắn ngọc
                int ky = 8 + (stage == 1 ? 1 : 0);
                FillRect(tex, 11, ky, 16, ky + 5, outline);
                FillRect(tex, 12, ky + 1, 15, ky + 4, goldMid);
                HLine(tex, 12, 15, ky + 4, goldHi);
                tex.SetPixel(13, ky + 2, ruby); tex.SetPixel(14, ky + 2, rubyHi);
            }
            else
            {
                // Nắp rương Boss mở bật ra sau
                int lidTop = stage == 2 ? 26 : 25;
                FillRect(tex, 3, 14, 24, lidTop, outline);
                FillRect(tex, 4, 15, 23, lidTop - 1, Hex(0x280E16));
                HLine(tex, 4, 23, lidTop - 1, woodMid);
                FillRect(tex, 12, lidTop - 1, 15, lidTop, goldHi);

                // Biển vàng ròng tràn miệng rương
                FillRect(tex, 4, 11, 23, 16, goldDark);
                FillRect(tex, 5, 12, 22, 16, goldMid);
                HLine(tex, 6, 21, 15, goldHi);
                HLine(tex, 7, 20, 16, goldHi);

                // Ngọc lục bảo & ruby lớn
                FillRect(tex, 7, 13, 8, 14, Hex(0x10B981));
                tex.SetPixel(7, 14, Hex(0xA7F3D0));
                FillRect(tex, 11, 14, 12, 15, Hex(0x38BDF8));
                tex.SetPixel(11, 15, Color.white);
                FillRect(tex, 18, 13, 19, 14, ruby);
                tex.SetPixel(18, 14, rubyHi);

                // Thanh kiếm pha lê xanh cắm trong đống vàng (giống ảnh #6)
                Color blade = Hex(0x38BDF8);
                Color bladeHi = Hex(0xBAE6FD);
                for (int i = 0; i < 6; i++)
                {
                    tex.SetPixel(14 + i, 15 + i, blade);
                    tex.SetPixel(15 + i, 15 + i, bladeHi);
                }
                // Chuôi kiếm vàng + ngọc xanh ở đốc
                HLine(tex, 19, 22, 20, goldMid);
                VLine(tex, 20, 19, 22, goldHi);
                tex.SetPixel(21, 21, Hex(0x6D4C2F));
                tex.SetPixel(22, 22, bladeHi);

                // Đống vàng vương vãi xung quanh
                FillRect(tex, 1, 2, 3, 3, goldMid); tex.SetPixel(2, 3, goldHi);
                FillRect(tex, 23, 2, 26, 4, goldMid); tex.SetPixel(24, 4, goldHi);
                tex.SetPixel(6, 1, Hex(0x10B981));
                tex.SetPixel(14, 2, goldHi);
                tex.SetPixel(21, 1, ruby);

                // Viền miệng trước
                HLine(tex, 4, 23, 11, goldMid);
                HLine(tex, 5, 22, 12, goldHi);
                FillRect(tex, 12, 8, 15, 11, goldMid);
                tex.SetPixel(13, 9, outline); tex.SetPixel(14, 9, outline);

                if (stage == 2)
                {
                    tex.SetPixel(6, 19, Color.white);
                    tex.SetPixel(13, 21, Color.white);
                    tex.SetPixel(22, 18, Color.white);
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.35f), 16f);
        }

        private static Texture2D MakeTex(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            var px = new Color[w * h];
            tex.SetPixels(px);
            return tex;
        }

        private static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }

        private static void FillRect(Texture2D t, int x0, int y0, int x1, int y1, Color c)
        {
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    if (x >= 0 && x < t.width && y >= 0 && y < t.height) t.SetPixel(x, y, c);
        }

        private static void HLine(Texture2D t, int x0, int x1, int y, Color c) => FillRect(t, x0, y, x1, y, c);
        private static void VLine(Texture2D t, int x, int y0, int y1, Color c) => FillRect(t, x, y0, x, y1, c);
    }
}
