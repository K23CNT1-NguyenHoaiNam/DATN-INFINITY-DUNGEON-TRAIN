using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;
using PC = InfiniteDungeon.Core.PixelArtIconRegistry.PixCanvas;

namespace InfiniteDungeon.Dungeon
{
    /// <summary>
    /// Đồ họa pixel-art cho Toa Nghỉ: sàn gỗ, vách gỗ gụ có cửa sổ nhìn ra ngoài, bàn ghế, đèn,
    /// cùng 3 NPC: Thương Nhân Bí Ẩn, Lò Rèn Người Lùn và Giếng Ước Nguyện.
    /// </summary>
    public static class RestCarriageArt
    {
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();
        private static readonly Color Ink = new Color(0.06f, 0.04f, 0.07f, 1f);

        private static Color H(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
        }

        private static Sprite Cached(string key, int w, int h, float ppu, bool outline, System.Action<PC> draw)
        {
            if (_cache.TryGetValue(key, out var s) && s != null) return s;
            var c = new PC(w, h);
            draw(c);
            if (outline) c.ApplyOutline(Ink);
            s = c.ToSprite(key, ppu);
            _cache[key] = s;
            return s;
        }

        private static bool InOct(int dx, int dy, int r)
        {
            int ax = Mathf.Abs(dx), ay = Mathf.Abs(dy);
            return ax <= r && ay <= r && ax + ay <= (r * 3) / 2;
        }

        // =====================================================================
        // SÀN GỖ: ván dài chạy dọc toa, mỗi ván một tông màu, mối nối so le và đinh
        // =====================================================================
        public static Sprite GetWoodFloor()
        {
            return Cached("rest_wood_floor", 48, 64, 16f, false, c =>
            {
                Color[] tones = { H("#C48A4F"), H("#B97F45"), H("#CF9A60"), H("#BE8449") };
                Color seam = H("#6B4423"), grainDark = H("#A06A38"), grainLight = H("#DCAA72"), hi = H("#E2B882");

                for (int y = 0; y < 64; y++)
                {
                    for (int x = 0; x < 48; x++)
                    {
                        int k = x / 12;
                        int lx = x % 12;
                        int joint1 = (k * 23 + 9) % 64;
                        int joint2 = (joint1 + 32) % 64;
                        bool isJoint = (y == joint1 || y == joint2);
                        bool upper = ((y - joint1 + 64) % 64) < 32;

                        Color col = tones[(k + (upper ? 0 : 1)) % 4];
                        if (lx == 0) col = seam;
                        else if (isJoint) col = seam;
                        else if (lx == 1) col = Color.Lerp(col, hi, 0.55f);
                        else
                        {
                            int g = (x * 5 + y * 3 + k * 11) % 23;
                            if (g == 0) col = grainDark;
                            else if ((y * 7 + x) % 29 == 0) col = grainLight;
                            else if (g == 11 && lx > 3) col = Color.Lerp(col, grainDark, 0.4f);
                        }

                        // đinh mũ ở hai đầu mối nối
                        if (lx == 6 && (Mathf.Abs(((y - joint1 + 64) % 64) - 3) == 0 || Mathf.Abs(((y - joint2 + 64) % 64) - 3) == 0 ||
                                        ((y - joint1 + 64) % 64) == 61 || ((y - joint2 + 64) % 64) == 61))
                            col = H("#4A2B14");

                        c.Plot(x, y, col);
                    }
                }
            });
        }

        // =====================================================================
        // VÁCH GỖ GỤ (lát dọc), mép trong có nẹp vàng + len chân tường
        // =====================================================================
        public static Sprite GetWallPanel()
        {
            return Cached("rest_wall_panel", 32, 32, 16f, false, c =>
            {
                Color m1 = H("#4B2A1D"), m2 = H("#5A3523"), m3 = H("#6A4029"), seam = H("#2A150E");
                Color gold = H("#D6A82C"), goldHi = H("#F8DE7E"), base1 = H("#2A160F"), base2 = H("#3A2015");

                for (int y = 0; y < 32; y++)
                {
                    for (int x = 0; x < 32; x++)
                    {
                        Color col;
                        if (x >= 28)
                        {
                            col = (x == 28) ? base2 : base1;                    // len chân tường (mép trong)
                            if (x == 28) col = Color.Lerp(base2, goldHi, 0.25f);
                        }
                        else if (x == 26 || x == 27)
                        {
                            col = (x == 26) ? goldHi : gold;                    // nẹp vàng
                            if (y % 16 == 8) col = H("#FFF3B0");               // đinh tán đồng
                        }
                        else if (x % 8 == 0) col = seam;
                        else
                        {
                            int p = x / 8;
                            col = (p % 3 == 0) ? m1 : (p % 3 == 1 ? m2 : m3);
                            if ((x * 3 + y * 5 + p * 7) % 17 == 0) col = Color.Lerp(col, seam, 0.5f);
                            if (x % 8 == 1) col = Color.Lerp(col, goldHi, 0.08f);
                        }
                        c.Plot(x, y, col);
                    }
                }
            });
        }

        // =====================================================================
        // CỬA SỔ VÒM NHÌN RA NGOÀI: khung đồng, rèm nhung, trời đêm, trăng, đồi thông, ánh đèn làng
        // =====================================================================
        public static Sprite GetWallWindow()
        {
            return Cached("rest_wall_window", 32, 56, 16f, true, c =>
            {
                Color brass = H("#C9962B"), brassHi = H("#F6DC7A"), brassDk = H("#7A5414");
                Color velvet = H("#8C1230"), velvetHi = H("#C42650"), velvetDk = H("#5A0A1E");
                Color cord = H("#F2C94C"), sill = H("#4A2A1A");

                Vector2 arch = new Vector2(15.5f, 40f);
                float R = 15.2f;

                bool InFrame(int x, int y)
                {
                    if (y < 2 || x < 1 || x > 30) return false;
                    if (y <= 40) return true;
                    return Vector2.Distance(new Vector2(x, y), arch) <= R;
                }
                bool InGlass(int x, int y)
                {
                    if (y < 8 || x < 5 || x > 26) return false;
                    if (y <= 40) return true;
                    return Vector2.Distance(new Vector2(x, y), arch) <= R - 3.2f;
                }

                // khung đồng
                for (int y = 0; y < 56; y++)
                    for (int x = 0; x < 32; x++)
                        if (InFrame(x, y))
                            c.Plot(x, y, (x <= 2 || (y > 40 && x < 12)) ? brassHi : (x >= 29 ? brassDk : brass));

                // bậu cửa
                c.FillRect(0, 2, 32, 4, sill);
                c.FillRect(0, 5, 32, 1, brassHi);
                c.FillRect(0, 2, 32, 1, brassDk);

                // kính + phong cảnh
                for (int y = 6; y < 56; y++)
                {
                    for (int x = 0; x < 32; x++)
                    {
                        if (!InGlass(x, y) || y < 8) continue;
                        float t = Mathf.Clamp01((y - 8f) / 46f);
                        Color sky = Color.Lerp(H("#3B1F6B"), H("#070B1F"), t);
                        if (t < 0.25f) sky = Color.Lerp(H("#7A3D8F"), H("#3B1F6B"), t / 0.25f);   // chân trời tím hồng
                        c.Plot(x, y, sky);
                    }
                }
                // trăng khuyết
                for (int y = 36; y <= 46; y++)
                    for (int x = 14; x <= 24; x++)
                    {
                        if (!InGlass(x, y)) continue;
                        float d1 = Vector2.Distance(new Vector2(x, y), new Vector2(19f, 41f));
                        float d2 = Vector2.Distance(new Vector2(x, y), new Vector2(21.5f, 42f));
                        if (d1 <= 3.6f && d2 > 3.0f) c.Plot(x, y, H("#FFF6B8"));
                    }
                // sao
                int[,] stars = { { 9, 30 }, { 12, 46 }, { 22, 34 }, { 10, 38 }, { 24, 28 }, { 16, 49 }, { 20, 24 }, { 8, 44 } };
                for (int i = 0; i < stars.GetLength(0); i++)
                    if (InGlass(stars[i, 0], stars[i, 1])) c.Plot(stars[i, 0], stars[i, 1], i % 2 == 0 ? Color.white : H("#FDE68A"));

                // đồi xa + hàng thông
                for (int x = 5; x <= 26; x++)
                {
                    int hill = 14 + Mathf.RoundToInt(Mathf.Sin(x * 0.45f) * 2.5f + Mathf.Cos(x * 0.2f) * 2f);
                    for (int y = 8; y <= hill; y++) if (InGlass(x, y)) c.Plot(x, y, H("#241647"));
                    int near = 10 + Mathf.RoundToInt(Mathf.Sin(x * 0.3f + 1f) * 1.5f);
                    for (int y = 8; y <= near; y++) if (InGlass(x, y)) c.Plot(x, y, H("#120B2B"));
                }
                // hàng thông & đồi xa
                int[] pineX = { 8, 13, 19, 24 };
                int[] pineH = { 9, 12, 8, 11 };
                for (int i = 0; i < pineX.Length; i++)
                {
                    int px = pineX[i], ph = pineH[i];
                    for (int j = 0; j < ph; j++)
                    {
                        int half = Mathf.Max(0, (ph - j) / 3);
                        for (int dx = -half; dx <= half; dx++)
                            if (InGlass(px + dx, 10 + j)) c.Plot(px + dx, 10 + j, H("#0B0722"));
                    }
                }
                // đèn làng xa
                c.Plot(11, 13, H("#FDE047")); c.Plot(21, 12, H("#FDBA74")); c.Plot(16, 11, H("#FDE047"));

                // vệt phản chiếu kính
                for (int y = 12; y < 46; y++)
                    for (int x = 6; x < 26; x++)
                        if (InGlass(x, y) && ((x - y) == -20 || (x - y) == -21 || (x - y) == -4))
                            c.Plot(x, y, Color.Lerp(new Color(0.1f, 0.1f, 0.3f), Color.white, 0.18f));

                // thanh chia ô kính
                for (int y = 8; y <= 40; y++) { c.Plot(15, y, brass); c.Plot(16, y, brassDk); }
                for (int x = 5; x <= 26; x++) { c.Plot(x, 27, brass); c.Plot(x, 26, brassDk); }

                // rèm nhung hai bên
                for (int y = 8; y <= 46; y++)
                {
                    int wLeft = (y >= 22 && y <= 28) ? 3 : 5;
                    for (int dx = 0; dx < wLeft; dx++)
                    {
                        int xl = 4 + dx;
                        int xr = 27 - dx;
                        int fold = (dx + y / 3) % 3;
                        Color v = fold == 0 ? velvetHi : (fold == 1 ? velvet : velvetDk);
                        if (InFrame(xl, y) && (y <= 40 || Vector2.Distance(new Vector2(xl, y), arch) <= R - 1.5f)) c.Plot(xl, y, v);
                        if (InFrame(xr, y) && (y <= 40 || Vector2.Distance(new Vector2(xr, y), arch) <= R - 1.5f)) c.Plot(xr, y, v);
                    }
                }
                // dây buộc rèm
                c.FillRect(4, 24, 6, 2, cord); c.FillRect(22, 24, 6, 2, cord);
                c.Plot(4, 24, brassHi); c.Plot(27, 24, brassHi);
            });
        }

        // =====================================================================
        // NỘI THẤT: BÀN, GHẾ, ĐÈN, QUẦNG SÁNG
        // =====================================================================
        public static Sprite GetTable()
        {
            return Cached("rest_table", 40, 28, 16f, true, c =>
            {
                Color top = H("#C98A4B"), topHi = H("#E8B573"), edge = H("#7C4A1F"), leg = H("#5A3416");
                Color cloth = H("#B91C1C"), clothHi = H("#EF4444"), gold = H("#F2C94C");

                c.FillRect(4, 1, 4, 9, leg);                 // chân bàn
                c.FillRect(32, 1, 4, 9, leg);
                c.FillRect(2, 8, 36, 4, edge);               // thành bàn phía trước
                c.FillRect(2, 12, 36, 12, top);              // mặt bàn
                c.FillRect(2, 22, 36, 2, topHi);
                c.FillRect(2, 12, 36, 1, edge);
                for (int x = 6; x < 36; x += 7) c.Line(x, 14, x + 3, 21, Color.Lerp(top, edge, 0.35f)); // vân gỗ

                c.FillRect(14, 12, 12, 12, cloth);           // khăn trải bàn đỏ ở giữa
                c.FillRect(14, 12, 12, 1, gold);
                c.FillRect(14, 23, 12, 1, gold);
                c.FillRect(15, 18, 10, 1, clothHi);

                // đĩa + tách trà
                c.FillEllipse(32, 18, 3, 2, H("#F1F5F9"));
                c.Plot(32, 18, H("#CBD5E1"));
                c.FillRect(7, 17, 4, 3, H("#F8FAFC"));       // tách
                c.Plot(11, 18, H("#F8FAFC"));
                c.Plot(8, 20, H("#FDE68A"));
            });
        }

        public static Sprite GetChair()
        {
            // Hướng nhìn sang phải (lưng ghế bên trái); lật flipX khi cần
            return Cached("rest_chair", 16, 24, 16f, true, c =>
            {
                Color wood = H("#6B3A1C"), woodHi = H("#8E5A32"), vel = H("#9B1B30"), velHi = H("#D43A55"), gold = H("#F2C94C");

                c.FillRect(2, 1, 2, 7, wood);      // chân sau
                c.FillRect(11, 1, 2, 6, wood);     // chân trước
                c.FillRect(2, 6, 12, 3, wood);     // khung dưới ghế
                c.FillRect(3, 9, 11, 3, vel);      // đệm ngồi
                c.FillRect(3, 11, 11, 1, velHi);
                c.FillRect(1, 9, 4, 14, wood);     // lưng ghế
                c.FillRect(2, 11, 2, 10, vel);     // đệm lưng
                c.FillRect(2, 19, 2, 2, velHi);
                c.FillRect(1, 22, 4, 1, woodHi);
                c.Plot(2, 15, gold); c.Plot(2, 18, gold);   // đinh vàng
            });
        }

        public static Sprite GetStandingLamp()
        {
            return Cached("rest_standing_lamp", 14, 38, 16f, true, c =>
            {
                Color brass = H("#C9962B"), brassHi = H("#F6DC7A"), brassDk = H("#7A5414");
                Color shade = H("#FDE68A"), shadeHi = H("#FFFBEB"), shadeDk = H("#F2B84B");

                c.FillRect(3, 1, 8, 3, brassDk);                 // đế
                c.FillRect(4, 3, 6, 2, brass);
                c.FillRect(6, 5, 2, 20, brass);                  // thân
                c.FillRect(6, 5, 1, 20, brassHi);
                c.FillTriangle(1, 25, 12, 25, 6, 28, shadeDk);   // viền dưới chao
                c.FillRect(2, 26, 10, 9, shade);                 // chao đèn phát sáng
                c.FillRect(3, 28, 4, 5, shadeHi);
                c.FillTriangle(2, 35, 11, 35, 6, 37, shadeDk);   // nắp chao
                c.Plot(6, 36, brassHi);
            });
        }

        public static Sprite GetTableLamp()
        {
            return Cached("rest_table_lamp", 10, 14, 16f, true, c =>
            {
                Color brass = H("#C9962B"), brassHi = H("#F6DC7A"), shade = H("#FDE68A"), shadeHi = H("#FFFBEB");
                c.FillRect(3, 1, 4, 2, brass);
                c.FillRect(4, 3, 2, 4, brassHi);
                c.FillRect(1, 7, 8, 5, shade);
                c.FillRect(2, 8, 3, 3, shadeHi);
                c.Plot(4, 12, brass); c.Plot(5, 12, brass);
            });
        }

        public static Sprite GetLampHalo()
        {
            if (_cache.TryGetValue("rest_lamp_halo", out var cached) && cached != null) return cached;
            int s = 64;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)) / 31.5f;
                    if (d > 1f) continue;
                    float a = Mathf.Pow(1f - d, 2f) * 0.55f;
                    a = Mathf.Round(a * 6f) / 6f;
                    px[y * s + x] = new Color(1f, 0.82f, 0.45f, a);
                }
            tex.SetPixels(px);
            tex.Apply();
            var spr = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 16f);
            spr.name = "rest_lamp_halo";
            _cache["rest_lamp_halo"] = spr;
            return spr;
        }

        public static Sprite GetPedestal()
        {
            return Cached("rest_pedestal", 28, 24, 16f, true, c =>
            {
                Color stone = H("#94A3B8"), stoneHi = H("#CBD5E1"), stoneDk = H("#475569");
                Color cushion = H("#B91C1C"), cushionHi = H("#F05252"), gold = H("#F2C94C");

                c.FillRect(2, 1, 24, 4, stoneDk);
                c.FillRect(4, 5, 20, 8, stone);
                c.FillRect(4, 5, 3, 8, stoneHi);
                c.FillRect(22, 5, 2, 8, stoneDk);
                c.FillRect(2, 13, 24, 2, gold);               // viền vàng
                c.FillRect(3, 15, 22, 6, cushion);            // nệm đỏ
                c.FillRect(3, 19, 22, 2, cushionHi);
                c.Plot(3, 17, gold); c.Plot(24, 17, gold);
            });
        }

        // =====================================================================
        // NPC 1: THƯƠNG NHÂN BÍ ẨN (quầy hàng mái hiên sọc, kệ thuốc, đèn lồng xanh, mặt nạ cười)
        // =====================================================================
        public static Sprite GetMerchantStall()
        {
            return Cached("rest_merchant_stall", 64, 64, 16f, true, c =>
            {
                Color wood = H("#8B5A2B"), woodDk = H("#4E2F14"), woodLt = H("#D08B3F");
                Color shelfBack = H("#241512");
                Color purple = H("#7E22CE"), purpleLt = H("#A855F7"), cream = H("#FEF3C7");
                Color teal = H("#0F766E"), tealLt = H("#2DD4BF"), cloth = H("#0E7490"), clothLt = H("#22D3EE");
                Color gold = H("#F2C94C");

                // --- kệ hàng phía sau
                c.FillRect(6, 30, 52, 23, woodDk);
                c.FillRect(8, 32, 48, 19, shelfBack);
                c.FillRect(8, 41, 48, 2, wood);
                c.FillRect(8, 41, 48, 1, woodLt);

                void Potion(int x, int y, Color body)
                {
                    c.FillRect(x, y, 4, 5, body);
                    c.FillRect(x + 1, y + 5, 2, 2, H("#BAE6FD"));
                    c.Plot(x + 1, y + 7, H("#92400E"));
                    c.Plot(x, y + 3, Color.Lerp(body, Color.white, 0.5f));
                }
                Potion(11, 43, H("#EF4444")); Potion(17, 43, H("#3B82F6")); Potion(23, 43, H("#22C55E"));
                Potion(46, 43, H("#A855F7")); Potion(51, 43, H("#F59E0B"));
                // sách
                c.FillRect(30, 43, 3, 7, H("#B91C1C")); c.FillRect(33, 43, 3, 8, H("#1D4ED8")); c.FillRect(36, 43, 3, 6, H("#15803D"));
                c.Plot(31, 47, gold); c.Plot(34, 48, gold);
                // lọ thủy tinh hàng dưới + đầu lâu nhỏ
                c.FillRect(11, 33, 5, 6, H("#0EA5E9")); c.FillRect(12, 34, 3, 3, H("#BAE6FD"));
                c.FillRect(45, 33, 5, 6, H("#84CC16")); c.FillRect(46, 34, 3, 3, H("#D9F99D"));
                c.FillCircle(52, 36, 2, H("#F1F5F9")); c.Plot(51, 36, H("#111827")); c.Plot(53, 36, H("#111827"));

                // --- mái hiên sọc tím - kem, mép lượn sóng
                for (int x = 4; x < 60; x++)
                {
                    Color s = ((x - 4) / 6) % 2 == 0 ? purple : cream;
                    c.FillRect(x, 53, 1, 8, s);
                    if (s == purple) c.Plot(x, 59, purpleLt);
                }
                for (int x0 = 4; x0 < 58; x0 += 6)
                {
                    Color s = ((x0 - 4) / 6) % 2 == 0 ? purple : cream;
                    c.FillEllipse(x0 + 3, 53, 3, 2, s);
                }
                c.FillRect(4, 60, 56, 1, gold);

                // --- đèn lồng xanh ngọc phát sáng bên trái
                c.FillCircle(7, 44, 8, new Color(0.2f, 0.9f, 1f, 0.22f));
                c.Line(7, 52, 7, 49, H("#94A3B8"));
                c.FillRect(4, 40, 7, 9, H("#0E7490"));
                c.FillRect(5, 41, 5, 7, clothLt);
                c.FillRect(6, 43, 3, 3, Color.white);
                c.FillRect(4, 49, 7, 1, gold); c.FillRect(4, 39, 7, 1, gold);

                // --- thương nhân: áo choàng xanh mòng két, mặt tối, mắt trắng và nụ cười bí ẩn
                c.FillRect(24, 30, 16, 11, teal);
                c.FillRect(26, 32, 4, 8, tealLt);
                c.FillRect(22, 30, 3, 6, teal); c.FillRect(39, 30, 3, 6, teal);
                c.FillRect(27, 41, 10, 7, H("#0B1020"));                     // khuôn mặt tối
                c.FillRect(29, 45, 2, 2, Color.white); c.FillRect(34, 45, 2, 2, Color.white);
                c.Line(29, 43, 35, 43, Color.white);                         // miệng cười
                c.Plot(28, 44, Color.white); c.Plot(36, 44, Color.white);
                c.FillEllipse(32, 48, 10, 2, H("#5B21B6"));                  // vành mũ
                c.FillTriangle(25, 49, 39, 49, 32, 63, purple);              // chóp mũ
                c.FillTriangle(27, 49, 31, 49, 30, 58, purpleLt);
                c.FillRect(26, 49, 12, 2, gold);                             // dải mũ vàng
                c.Plot(32, 62, gold);

                // --- quầy: mặt bàn, thân gỗ, khăn phủ xanh viền vàng
                c.FillRect(2, 27, 60, 4, woodLt);
                c.FillRect(2, 27, 60, 1, woodDk);
                c.FillRect(2, 8, 60, 19, wood);
                for (int x = 9; x < 60; x += 7) c.Line(x, 9, x, 26, woodDk);
                c.FillRect(12, 8, 40, 19, cloth);
                c.FillRect(12, 8, 40, 2, gold);
                for (int i = 0; i < 5; i++) c.FillDiamond(18 + i * 7, 17, 3, clothLt);
                for (int x = 12; x < 52; x += 4) c.Plot(x, 10, H("#FFF3B0"));
                c.FillRect(2, 4, 6, 5, woodDk); c.FillRect(56, 4, 6, 5, woodDk);

                // --- hàng trên quầy: xu vàng, cuộn giấy, pha lê
                c.FillEllipse(10, 32, 3, 1, gold); c.FillEllipse(10, 34, 3, 1, H("#FACC15")); c.Plot(9, 35, Color.white);
                c.FillRect(44, 31, 7, 2, H("#FDE68A")); c.FillRect(44, 31, 1, 3, H("#B45309"));
                c.FillDiamond(56, 34, 3, H("#38BDF8")); c.Plot(56, 35, Color.white);
            });
        }

        // =====================================================================
        // NPC 2: LÒ RÈN NGƯỜI LÙN (bàn rèn cam công nghiệp, cánh tay robot, búa lớn, thợ rèn râu lửa)
        // =====================================================================
        public static Sprite GetForge()
        {
            return Cached("rest_dwarf_forge", 64, 64, 16f, true, c =>
            {
                Color orange = H("#E8741A"), orangeDk = H("#A8480C"), orangeLt = H("#FDBA74");
                Color steel = H("#64748B"), steelDk = H("#334155"), steelLt = H("#CBD5E1");
                Color cyan = H("#22D3EE"), cyanDk = H("#0E7490");
                Color brown = H("#78350F");

                // --- thân bàn rèn
                c.FillRect(4, 5, 56, 6, steelDk);
                c.FillRect(4, 11, 56, 19, orange);
                c.FillRect(4, 26, 56, 4, orangeLt);
                c.FillRect(4, 11, 56, 2, orangeDk);
                c.FillRect(2, 30, 60, 4, steel);
                c.FillRect(2, 33, 60, 1, steelLt);
                c.FillRect(2, 30, 60, 1, steelDk);
                c.Line(24, 12, 24, 25, orangeDk); c.Line(42, 12, 42, 25, orangeDk);
                foreach (var x in new[] { 6, 22, 26, 40, 44, 58 }) { c.Plot(x, 13, steelLt); c.Plot(x, 24, steelLt); }

                // --- cửa lò lửa
                c.FillRect(7, 13, 15, 12, H("#0B1020"));
                c.FillRect(8, 14, 13, 10, H("#B91C1C"));
                c.FillRect(9, 14, 11, 7, H("#F97316"));
                c.FillRect(11, 14, 7, 4, H("#FACC15"));
                c.FillRect(13, 14, 3, 2, Color.white);
                c.Plot(10, 22, H("#FACC15")); c.Plot(18, 20, H("#FDE68A")); c.Plot(14, 23, H("#F97316"));

                // --- đèn tín hiệu xanh + lưới thông gió
                foreach (var lx in new[] { 28, 33, 38 }) { c.FillRect(lx, 19, 3, 3, cyan); c.Plot(lx + 1, 20, Color.white); }
                c.FillRect(27, 15, 14, 2, cyanDk);
                for (int y = 14; y <= 23; y += 3) c.Line(46, y, 57, y, steelDk);

                // --- búa lớn dựng bên phải
                c.FillRect(50, 34, 3, 15, brown);
                c.FillRect(50, 34, 1, 15, H("#A5551A"));
                c.FillRect(42, 48, 18, 9, steel);
                c.FillRect(42, 52, 18, 2, orange);
                c.FillRect(42, 55, 18, 2, steelLt);
                c.FillRect(40, 49, 3, 7, steelDk); c.FillRect(59, 49, 3, 7, steelDk);
                c.FillRect(45, 50, 2, 2, cyan); c.FillRect(55, 50, 2, 2, cyan);

                // --- cánh tay robot bên trái
                c.FillRect(6, 34, 9, 4, steelDk);
                c.FillCircle(10, 40, 3, orange); c.Plot(10, 40, cyan);
                c.ThickLine(10, 40, 15, 54, 1, steel);
                c.FillCircle(15, 54, 3, orange); c.Plot(15, 54, cyan);
                c.ThickLine(15, 54, 23, 50, 1, steel);
                c.FillRect(22, 43, 4, 8, steelDk);
                c.FillRect(23, 41, 2, 3, steelLt);
                c.Plot(23, 40, Color.white); c.Plot(21, 41, H("#FACC15")); c.Plot(26, 41, H("#FDBA74")); c.Plot(24, 39, H("#FACC15"));

                // --- thợ rèn người lùn: vai giáp, râu lửa tết, mũ sừng
                c.FillRect(27, 34, 14, 6, steelDk);
                c.FillRect(28, 38, 12, 2, steel);
                c.FillTriangle(27, 44, 41, 44, 34, 30, H("#C2410C"));          // bộ râu
                c.FillTriangle(30, 44, 34, 44, 32, 33, H("#EA580C"));
                c.Line(34, 43, 34, 33, H("#9A3412"));
                c.FillRect(29, 42, 11, 6, H("#F2B28C"));                        // mặt
                c.FillRect(33, 44, 3, 2, H("#E8A07A"));                         // mũi
                c.Plot(31, 46, H("#1F2937")); c.Plot(37, 46, H("#1F2937"));
                c.FillEllipse(34, 51, 7, 4, steel);                             // mũ giáp
                c.FillRect(28, 49, 13, 2, steelLt);
                c.FillRect(33, 52, 2, 3, orange);
                c.ThickLine(28, 51, 25, 57, 1, H("#FEF3C7"));                   // sừng
                c.ThickLine(40, 51, 43, 57, 1, H("#FEF3C7"));

                // --- tia lửa bay lên
                c.Plot(12, 28, H("#FDBA74")); c.Plot(17, 30, H("#FACC15")); c.Plot(9, 27, H("#F97316"));
            });
        }

        // =====================================================================
        // NPC 3: GIẾNG ƯỚC NGUYỆN (hồ bát giác ánh xanh, trụ đá phun nước, rune sáng)
        // =====================================================================
        public static Sprite GetWell()
        {
            return Cached("rest_wishing_well", 64, 64, 16f, true, c =>
            {
                Color rimDk = H("#1E293B"), rim = H("#475569"), rimHi = H("#7C8DA5"), rimLo = H("#334155");
                Color w0 = H("#DFF6FF"), w1 = H("#7DD3FC"), w2 = H("#38BDF8"), w3 = H("#0284C7"), w4 = H("#075985");

                for (int y = 0; y < 64; y++)
                {
                    for (int x = 0; x < 64; x++)
                    {
                        int dx = x - 32, dy = y - 32;
                        if (!InOct(dx, dy, 30)) continue;

                        if (!InOct(dx, dy, 26))
                        {
                            Color col = rim;
                            if (dy > 14) col = rimHi;
                            else if (dy < -14) col = rimLo;
                            else if (dx < -14) col = Color.Lerp(rim, rimHi, 0.5f);
                            if (!InOct(dx, dy, 29)) col = rimDk;
                            if ((Mathf.Abs(dx) + Mathf.Abs(dy)) % 9 == 0 && InOct(dx, dy, 28)) col = Color.Lerp(col, rimDk, 0.35f); // khe đá
                            c.Plot(x, y, col);
                        }
                        else if (!InOct(dx, dy, 25))
                        {
                            c.Plot(x, y, H("#0F172A"));
                        }
                        else
                        {
                            float d = Mathf.Sqrt(dx * dx + dy * dy) / 25f;
                            Color col = d < 0.32f ? w0 : (d < 0.55f ? w1 : (d < 0.78f ? w2 : (d < 0.92f ? w3 : w4)));
                            if ((d > 0.46f && d < 0.5f) || (d > 0.72f && d < 0.76f)) col = Color.Lerp(col, Color.white, 0.4f);   // sóng gợn
                            c.Plot(x, y, col);
                        }
                    }
                }

                // sóng quanh chân trụ
                c.FillEllipse(32, 27, 11, 4, w1);
                c.FillEllipse(32, 27, 8, 3, w0);

                // trụ đá giữa hồ
                c.FillRect(28, 26, 8, 15, H("#7C8DA5"));
                c.FillRect(28, 26, 3, 15, H("#A8B7CB"));
                c.FillRect(34, 26, 2, 15, H("#475569"));
                c.FillRect(26, 40, 12, 3, H("#A8B7CB"));
                c.FillRect(26, 40, 12, 1, Color.white);
                c.FillRect(30, 30, 4, 2, H("#22D3EE")); c.Plot(31, 31, Color.white);   // rune trên trụ

                // tia nước phun + giọt
                c.Line(32, 43, 32, 51, Color.white);
                c.Line(31, 44, 31, 49, w1); c.Line(33, 44, 33, 49, w1);
                foreach (var p in new[] { new Vector2Int(28, 49), new Vector2Int(36, 50), new Vector2Int(26, 46), new Vector2Int(38, 46), new Vector2Int(30, 54), new Vector2Int(34, 55) })
                    c.Plot(p.x, p.y, Color.white);

                // rune sáng trên vành bát giác
                foreach (var p in new[] { new Vector2Int(4, 32), new Vector2Int(59, 32), new Vector2Int(32, 4), new Vector2Int(32, 59),
                                          new Vector2Int(12, 12), new Vector2Int(51, 12), new Vector2Int(12, 51), new Vector2Int(51, 51) })
                {
                    c.FillRect(p.x - 1, p.y - 1, 3, 3, H("#22D3EE"));
                    c.Plot(p.x, p.y, Color.white);
                }

                // lấp lánh trên mặt nước
                foreach (var p in new[] { new Vector2Int(18, 36), new Vector2Int(44, 40), new Vector2Int(22, 20), new Vector2Int(42, 22) })
                {
                    c.Plot(p.x, p.y, Color.white);
                    c.Plot(p.x - 1, p.y, w0); c.Plot(p.x + 1, p.y, w0); c.Plot(p.x, p.y - 1, w0); c.Plot(p.x, p.y + 1, w0);
                }
            });
        }

        // =====================================================================
        // VÁCH GỖ NGANG (TƯỜNG BẮC / NAM TOA NGHỈ) + CỬA SỔ TOA TÀU NHÌN RA NGOÀI
        // =====================================================================
        public static Sprite GetNorthWallPanel()
        {
            return Cached("rest_north_wall_panel", 32, 32, 16f, false, c =>
            {
                Color m1 = H("#4B2A1D"), m2 = H("#5A3523"), m3 = H("#6A4029"), seam = H("#2A150E");
                Color gold = H("#D6A82C"), goldHi = H("#F8DE7E"), base1 = H("#2A160F"), base2 = H("#3A2015");

                for (int y = 0; y < 32; y++)
                {
                    for (int x = 0; x < 32; x++)
                    {
                        Color col;
                        if (y <= 3)
                        {
                            col = (y == 3) ? Color.Lerp(base2, goldHi, 0.25f) : base1; // len chân tường phía dưới
                        }
                        else if (y == 4 || y == 5)
                        {
                            col = (y == 5) ? goldHi : gold; // nẹp vàng ngang
                            if (x % 16 == 8) col = H("#FFF3B0");
                        }
                        else if (y % 8 == 0) col = seam;
                        else
                        {
                            int p = y / 8;
                            col = (p % 3 == 0) ? m1 : (p % 3 == 1 ? m2 : m3);
                            if ((x * 5 + y * 3 + p * 7) % 17 == 0) col = Color.Lerp(col, seam, 0.5f);
                        }
                        c.Plot(x, y, col);
                    }
                }
            });
        }

        public static Sprite GetNorthWindow()
        {
            return Cached("rest_north_window", 44, 30, 16f, true, c =>
            {
                Color brass = H("#C9962B"), brassHi = H("#F6DC7A"), brassDk = H("#7A5414");
                Color velvet = H("#8C1230"), velvetHi = H("#C42650"), velvetDk = H("#5A0A1E");
                Color sill = H("#4A2A1A");

                // Khung đồng bo vòm nhẹ
                for (int y = 2; y < 29; y++)
                {
                    for (int x = 2; x < 42; x++)
                    {
                        if (y == 28 && (x < 4 || x > 39)) continue;
                        if (y == 27 && (x < 3 || x > 40)) continue;
                        c.Plot(x, y, (y >= 26 || x <= 3) ? brassHi : (x >= 40 ? brassDk : brass));
                    }
                }
                // Bậu cửa gỗ
                c.FillRect(1, 1, 42, 3, sill);
                c.FillRect(1, 3, 42, 1, brassHi);

                // Kính nhìn ra trời đêm, trăng tròn, sao & rặng núi
                for (int y = 5; y < 26; y++)
                {
                    for (int x = 5; x < 39; x++)
                    {
                        if (y == 25 && (x < 7 || x > 36)) continue;
                        float t = Mathf.Clamp01((y - 5f) / 20f);
                        Color sky = Color.Lerp(H("#3B1F6B"), H("#070B1F"), t);
                        if (t < 0.25f) sky = Color.Lerp(H("#7A3D8F"), H("#3B1F6B"), t / 0.25f);
                        c.Plot(x, y, sky);
                    }
                }
                // Trăng tròn sáng dịu
                for (int y = 16; y <= 22; y++)
                    for (int x = 27; x <= 33; x++)
                    {
                        float d = Vector2.Distance(new Vector2(x, y), new Vector2(30f, 19f));
                        if (d <= 2.7f) c.Plot(x, y, d <= 1.8f ? H("#FFF8C9") : H("#FDE68A"));
                    }
                // Sao lấp lánh
                int[,] stars = { { 9, 21 }, { 14, 18 }, { 19, 23 }, { 23, 17 }, { 11, 14 }, { 35, 22 }, { 17, 15 } };
                for (int i = 0; i < stars.GetLength(0); i++)
                    c.Plot(stars[i, 0], stars[i, 1], i % 2 == 0 ? Color.white : H("#FDE68A"));

                // Dãy núi & rừng thông trôi ngoài cửa sổ
                for (int x = 5; x < 39; x++)
                {
                    int hill = 9 + Mathf.RoundToInt(Mathf.Sin(x * 0.35f) * 2.0f + Mathf.Cos(x * 0.18f) * 1.5f);
                    for (int y = 5; y <= hill; y++) c.Plot(x, y, H("#241647"));
                    int near = 7 + Mathf.RoundToInt(Mathf.Sin(x * 0.5f + 1.2f) * 1.2f);
                    for (int y = 5; y <= near; y++) c.Plot(x, y, H("#120B2B"));
                }

                // Rèm nhung đỏ 2 bên mép cửa sổ
                for (int y = 5; y <= 25; y++)
                {
                    int wL = (y > 21) ? 4 : (y < 10 ? 3 : 2);
                    for (int x = 5; x < 5 + wL; x++)
                        c.Plot(x, y, (x == 5) ? velvetDk : (x == 6 ? velvet : velvetHi));
                    for (int x = 39 - wL; x < 39; x++)
                        c.Plot(x, y, (x == 38) ? velvetDk : (x == 37 ? velvet : velvetHi));
                }
                // Vệt phản chiếu kính chéo
                for (int i = 0; i < 6; i++)
                    c.Plot(12 + i, 12 + i * 2, new Color(0.85f, 0.94f, 1f, 0.25f));
            });
        }

        // =====================================================================
        // DỰNG NỘI THẤT TOA NGHỈ: vách gỗ 4 phía + cửa sổ, bàn ghế, đèn, bình hoa
        // =====================================================================
        public static void BuildInterior(Transform root, float halfW, float halfH)
        {
            var interior = new GameObject("RestInterior");
            interior.transform.SetParent(root, false);

            float h = halfH * 2f;
            var panel = GetWallPanel();
            var window = GetWallWindow();
            var northPanel = GetNorthWallPanel();
            var northWin = GetNorthWindow();

            // Tường Bắc & Nam bằng gỗ gụ + dãy cửa sổ toa tàu nhìn thẳng ra ngoài
            float halfDoor = 1.6f;
            float sideSpan = Mathf.Max(2f, halfW - halfDoor);
            for (int side = -1; side <= 1; side += 2)
            {
                float cx = side * (halfDoor + sideSpan * 0.5f);

                // Tường Bắc (trên)
                var nWall = new GameObject(side < 0 ? "WallPanel_North_L" : "WallPanel_North_R");
                nWall.transform.SetParent(interior.transform, false);
                nWall.transform.position = new Vector3(cx, halfH - 1.0f, 0f);
                var nsr = nWall.AddComponent<SpriteRenderer>();
                nsr.sprite = northPanel;
                nsr.drawMode = SpriteDrawMode.Tiled;
                nsr.size = new Vector2(sideSpan, 2.0f);
                nsr.sortingOrder = 1;

                // Cửa sổ toa tàu trên tường Bắc nhìn ra trời đêm
                foreach (float wxOff in new[] { 2.1f, 5.2f })
                {
                    float winX = side * (halfDoor + wxOff);
                    if (Mathf.Abs(winX) > halfW - 1.8f) continue;
                    var nw = new GameObject($"NorthWindow_{(side < 0 ? "L" : "R")}_{wxOff}");
                    nw.transform.SetParent(interior.transform, false);
                    nw.transform.position = new Vector3(winX, halfH - 0.95f, 0f);
                    var nwsr = nw.AddComponent<SpriteRenderer>();
                    nwsr.sprite = northWin;
                    nwsr.sortingOrder = 2;
                    nw.AddComponent<RestWindowShimmer>();
                }

                // Tường Nam (dưới)
                var sWall = new GameObject(side < 0 ? "WallPanel_South_L" : "WallPanel_South_R");
                sWall.transform.SetParent(interior.transform, false);
                sWall.transform.position = new Vector3(cx, -halfH + 0.6f, 0f);
                var ssr = sWall.AddComponent<SpriteRenderer>();
                ssr.sprite = northPanel;
                ssr.drawMode = SpriteDrawMode.Tiled;
                ssr.size = new Vector2(sideSpan, 1.2f);
                ssr.sortingOrder = 1;
            }

            for (int side = -1; side <= 1; side += 2)
            {
                float wx = side * (halfW - 1f);

                // Vách gỗ gụ chạy suốt chiều dài toa (cửa sổ nằm TRONG vách)
                var wall = new GameObject(side < 0 ? "WallPanel_West" : "WallPanel_East");
                wall.transform.SetParent(interior.transform, false);
                wall.transform.position = new Vector3(wx, 0f, 0f);
                var wsr = wall.AddComponent<SpriteRenderer>();
                wsr.sprite = panel;
                wsr.drawMode = SpriteDrawMode.Tiled;
                wsr.size = new Vector2(2f, h);
                wsr.flipX = side > 0;
                wsr.sortingOrder = 1;

                // Dãy cửa sổ vòm nhìn ra ngoài trời đêm
                for (float wy = -12f; wy <= 12.1f; wy += 6f)
                {
                    var win = new GameObject($"Window_{(side < 0 ? "W" : "E")}_{wy}");
                    win.transform.SetParent(interior.transform, false);
                    win.transform.position = new Vector3(wx, wy, 0f);
                    var sr = win.AddComponent<SpriteRenderer>();
                    sr.sprite = window;
                    sr.flipX = side > 0;
                    sr.sortingOrder = 2;
                    win.AddComponent<RestWindowShimmer>();
                }

                // Đèn đứng giữa các cửa sổ
                foreach (float ly in new[] { -9f, -3f, 3f, 9f })
                    SpawnStandingLamp(interior.transform, new Vector3(side * (halfW - 2.35f), ly, 0f));

                // Bàn ghế toa tàu dọc hai bên thảm đỏ (gọn gàng, chừa lối giữa thảm đỏ)
                foreach (float ty in new[] { -12f, -6f, 6f, 12f })
                    SpawnBooth(interior.transform, side, new Vector3(side * 4.9f, ty, 0f));

                // Bình hoa ở góc toa
                foreach (float vy in new[] { -15.4f, 15.4f })
                {
                    var vase = new GameObject("Vase");
                    vase.transform.SetParent(interior.transform, false);
                    vase.transform.position = new Vector3(side * (halfW - 2.2f), vy, 0f);
                    var vsr = vase.AddComponent<SpriteRenderer>();
                    vsr.sprite = RestCarriageVisuals.GetLuxuryVaseSprite();
                    vsr.sortingOrder = 3;
                    PixelArtIconRegistry.AttachGroundShadow(vase.transform, -0.95f, 1.1f);
                }
            }
        }

        private static void SpawnStandingLamp(Transform parent, Vector3 pos)
        {
            var go = new GameObject("StandingLamp");
            go.transform.SetParent(parent, false);
            go.transform.position = pos;

            var halo = new GameObject("Halo");
            halo.transform.SetParent(go.transform, false);
            halo.transform.localPosition = new Vector3(0f, 0.8f, 0f);
            halo.transform.localScale = new Vector3(1.9f, 1.9f, 1f);
            var hsr = halo.AddComponent<SpriteRenderer>();
            hsr.sprite = GetLampHalo();
            hsr.sortingOrder = 2;
            halo.AddComponent<RestLampGlow>();

            var body = new GameObject("Body");
            body.transform.SetParent(go.transform, false);
            var bsr = body.AddComponent<SpriteRenderer>();
            bsr.sprite = GetStandingLamp();
            bsr.sortingOrder = 4;
            PixelArtIconRegistry.AttachGroundShadow(go.transform, -1.1f, 0.7f);
        }

        private static void SpawnBooth(Transform parent, int side, Vector3 pos)
        {
            var table = new GameObject("Table");
            table.transform.SetParent(parent, false);
            table.transform.position = pos;
            var tsr = table.AddComponent<SpriteRenderer>();
            tsr.sprite = GetTable();
            tsr.sortingOrder = 3;
            var col = table.AddComponent<BoxCollider2D>();
            col.size = new Vector2(2.2f, 0.85f);
            col.offset = new Vector2(0f, -0.1f);
            PixelArtIconRegistry.AttachGroundShadow(table.transform, -0.62f, 1.7f);

            // Đèn bàn có quầng sáng
            var lamp = new GameObject("TableLamp");
            lamp.transform.SetParent(table.transform, false);
            lamp.transform.localPosition = new Vector3(0.62f, 0.55f, 0f);
            var lsr = lamp.AddComponent<SpriteRenderer>();
            lsr.sprite = GetTableLamp();
            lsr.sortingOrder = 5;
            var halo = new GameObject("Halo");
            halo.transform.SetParent(lamp.transform, false);
            halo.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            halo.transform.localScale = new Vector3(0.9f, 0.9f, 1f);
            var hsr = halo.AddComponent<SpriteRenderer>();
            hsr.sprite = GetLampHalo();
            hsr.sortingOrder = 4;
            halo.AddComponent<RestLampGlow>();

            // Hai ghế đối diện nhau: ghế phía thảm và ghế phía vách
            SpawnChair(parent, new Vector3(pos.x - side * 1.7f, pos.y - 0.05f, 0f), flip: side < 0 ? true : false);
            SpawnChair(parent, new Vector3(pos.x + side * 1.7f, pos.y - 0.05f, 0f), flip: side < 0 ? false : true);
        }

        private static void SpawnChair(Transform parent, Vector3 pos, bool flip)
        {
            var chair = new GameObject("Chair");
            chair.transform.SetParent(parent, false);
            chair.transform.position = pos;
            var sr = chair.AddComponent<SpriteRenderer>();
            sr.sprite = GetChair();
            sr.flipX = flip;
            sr.sortingOrder = 3;
            PixelArtIconRegistry.AttachGroundShadow(chair.transform, -0.62f, 0.8f);
        }
    }

    /// <summary>Quầng sáng đèn nhấp nháy nhẹ như ngọn lửa.</summary>
    public sealed class RestLampGlow : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private float _seed;
        private float _baseAlpha = 1f;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _seed = Random.Range(0f, 10f);
        }

        private void Update()
        {
            if (_sr == null) return;
            float f = 0.82f + Mathf.Sin(Time.time * 6.5f + _seed) * 0.08f + Mathf.Sin(Time.time * 15f + _seed * 2f) * 0.05f;
            var c = _sr.color;
            c.a = _baseAlpha * f;
            _sr.color = c;
        }
    }

    /// <summary>Hiệu ứng ánh trăng sao & kính cửa sổ toa tàu lấp lánh nhẹ ban đêm.</summary>
    public sealed class RestWindowShimmer : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private float _seed;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _seed = Random.Range(0f, 8f);
        }

        private void Update()
        {
            if (_sr == null) return;
            float b = 0.96f + Mathf.Sin(Time.time * 2.2f + _seed) * 0.04f;
            _sr.color = new Color(b, b, 1f, 1f);
        }
    }
}
