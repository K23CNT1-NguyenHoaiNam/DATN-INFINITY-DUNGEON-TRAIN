using System.Collections.Generic;
using UnityEngine;

namespace InfiniteDungeon.Core
{
    /// <summary>
    /// Sprite pixel-art procedural cho thế giới trong toa tàu: vật cản theo từng quần xã (Biome),
    /// vòng cảnh báo đòn đánh, hào quang Boss và hậu xử lý viền cho model quái vật.
    /// </summary>
    public static class PixelArtWorldVisuals
    {
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();
        private static readonly Color Ink = new Color(0.06f, 0.07f, 0.11f, 1f);

        private struct Palette
        {
            public Color wood, woodDark, woodLight, accent, accent2, stone, stoneDark, stoneLight, metal;
        }

        private static Color H(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out var c) ? c : Color.magenta;
        }

        private static Palette GetPalette(string biome)
        {
            var p = new Palette();
            switch (biome)
            {
                case "BEACH":
                    p.wood = H("#C79A5B"); p.woodDark = H("#8A6234"); p.woodLight = H("#E9C98E");
                    p.accent = H("#2DD4BF"); p.accent2 = H("#F97316");
                    p.stone = H("#D6C6A0"); p.stoneDark = H("#A39168"); p.stoneLight = H("#F1E6C8"); p.metal = H("#94A3B8");
                    break;
                case "FROZEN":
                    p.wood = H("#8FB3C9"); p.woodDark = H("#4F7490"); p.woodLight = H("#CFE9F7");
                    p.accent = H("#F8FAFC"); p.accent2 = H("#38BDF8");
                    p.stone = H("#A5C6DD"); p.stoneDark = H("#5C86A3"); p.stoneLight = H("#E0F2FE"); p.metal = H("#CBD5E1");
                    break;
                case "HALLOWEEN":
                    p.wood = H("#5B3A6B"); p.woodDark = H("#33203F"); p.woodLight = H("#8B5FA0");
                    p.accent = H("#F97316"); p.accent2 = H("#A3E635");
                    p.stone = H("#5E5772"); p.stoneDark = H("#352F46"); p.stoneLight = H("#8D86A3"); p.metal = H("#6B7280");
                    break;
                case "HELL":
                    p.wood = H("#3B2A2A"); p.woodDark = H("#1E1414"); p.woodLight = H("#6B4545");
                    p.accent = H("#F97316"); p.accent2 = H("#FACC15");
                    p.stone = H("#4A3A3A"); p.stoneDark = H("#241A1A"); p.stoneLight = H("#7A5A52"); p.metal = H("#52525B");
                    break;
                default: // JUNGLE
                    p.wood = H("#8B5A2B"); p.woodDark = H("#5A3818"); p.woodLight = H("#B98050");
                    p.accent = H("#4ADE80"); p.accent2 = H("#16A34A");
                    p.stone = H("#7C8A74"); p.stoneDark = H("#4C5846"); p.stoneLight = H("#A8B79F"); p.metal = H("#8B95A1");
                    break;
            }
            return p;
        }

        /// <summary>kind: crate, barrel, pot, barricade, pillar, steel, spike, warning_light</summary>
        public static Sprite GetObstacleSprite(string kind, string biome)
        {
            string key = "obs_" + kind + "_" + biome;
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            var c = new PixelArtIconRegistry.PixCanvas(32, 32);
            var p = GetPalette(biome);

            switch (kind)
            {
                case "crate": DrawCrate(c, p, biome); break;
                case "barrel": DrawBarrel(c, p, biome); break;
                case "pot": DrawPot(c, p, biome); break;
                case "barricade": DrawBarricade(c, p, biome); break;
                case "pillar": DrawPillar(c, p, biome); break;
                case "steel": DrawSteel(c, p); break;
                case "spike": DrawSpike(c, p, biome); break;
                default: DrawWarningLight(c, p, biome); break;
            }

            c.ApplyOutline(Ink);
            var spr = c.ToSprite(key, 32f);
            _cache[key] = spr;
            return spr;
        }

        private static void BiomeTopDecor(PixelArtIconRegistry.PixCanvas c, Palette p, string biome, int x0, int x1, int y)
        {
            switch (biome)
            {
                case "JUNGLE": // rêu & dây leo
                    for (int x = x0; x <= x1; x += 3) { c.Plot(x, y, p.accent); c.Plot(x + 1, y - 1, p.accent2); }
                    c.Plot(x0, y - 2, p.accent2); c.Plot(x1, y - 3, p.accent);
                    break;
                case "BEACH": // dây thừng + vỏ sò
                    c.Plot(x0 + 2, y, p.accent); c.Plot(x1 - 3, y, p.accent2);
                    break;
                case "FROZEN": // tuyết phủ
                    for (int x = x0; x <= x1; x++) { c.Plot(x, y, p.accent); if ((x & 1) == 0) c.Plot(x, y + 1, p.accent); }
                    break;
                case "HALLOWEEN": // mạng nhện
                    c.Line(x0, y, x0 + 4, y - 4, p.stoneLight); c.Line(x0, y - 2, x0 + 3, y - 2, p.stoneLight);
                    c.Plot(x1 - 2, y, p.accent2);
                    break;
                default: // HELL: khe dung nham
                    c.Line(x0 + 2, y, x0 + 5, y - 3, p.accent); c.Plot(x1 - 3, y - 1, p.accent2);
                    break;
            }
        }

        private static void DrawCrate(PixelArtIconRegistry.PixCanvas c, Palette p, string biome)
        {
            c.FillRect(3, 3, 26, 24, p.woodDark);
            c.FillRect(4, 4, 24, 22, p.wood);
            for (int y = 8; y < 26; y += 6) c.Line(4, y, 27, y, p.woodDark); // khe ván
            c.FillRect(3, 3, 26, 3, p.woodDark);                              // thanh ngang dưới
            c.FillRect(3, 24, 26, 3, p.woodDark);                             // thanh ngang trên
            c.FillRect(3, 3, 3, 24, p.woodDark);
            c.FillRect(26, 3, 3, 24, p.woodDark);
            c.Line(6, 6, 25, 23, p.woodLight);                                // thanh chéo
            c.Line(6, 23, 25, 6, p.woodLight);
            c.Line(5, 25, 26, 25, p.woodLight);
            foreach (var pt in new[] { new Vector2Int(5, 5), new Vector2Int(26, 5), new Vector2Int(5, 25), new Vector2Int(26, 25) })
                c.Plot(pt.x, pt.y, p.metal);                                  // đinh tán
            BiomeTopDecor(c, p, biome, 5, 26, 26);
        }

        private static void DrawBarrel(PixelArtIconRegistry.PixCanvas c, Palette p, string biome)
        {
            c.FillEllipse(16, 15, 11, 13, p.woodDark);
            c.FillEllipse(16, 15, 10, 12, p.wood);
            c.FillEllipse(13, 17, 5, 8, p.woodLight);
            for (int x = 8; x <= 24; x += 4) c.Line(x, 5, x, 26, p.woodDark);  // ván đứng
            for (int by = 0; by < 2; by++)                                     // đai sắt bám theo đường cong thùng
            {
                int yy = by == 0 ? 8 : 20;
                for (int row = yy; row < yy + 2; row++)
                {
                    float ny = (row - 15f) / 12f;
                    int half = Mathf.FloorToInt(10f * Mathf.Sqrt(Mathf.Max(0f, 1f - ny * ny)));
                    for (int xx = 16 - half; xx <= 16 + half; xx++) c.Plot(xx, row, p.metal);
                }
            }
            c.FillEllipse(16, 26, 8, 2, p.woodLight);                          // nắp
            c.FillRect(10, 25, 12, 1, p.accent2);
            BiomeTopDecor(c, p, biome, 9, 23, 26);
        }

        private static void DrawPot(PixelArtIconRegistry.PixCanvas c, Palette p, string biome)
        {
            Color clay = biome == "FROZEN" ? H("#9FC3E0") : biome == "HELL" ? H("#6B3A2A") : H("#C2693A");
            Color clayDark = Color.Lerp(clay, Color.black, 0.35f);
            Color clayLight = Color.Lerp(clay, Color.white, 0.35f);
            c.FillEllipse(16, 12, 9, 9, clayDark);
            c.FillEllipse(16, 12, 8, 8, clay);
            c.FillEllipse(13, 14, 3, 5, clayLight);
            c.FillRect(11, 19, 10, 4, clay);                                    // cổ bình
            c.FillRect(9, 23, 14, 3, clayDark);                                 // miệng bình
            c.FillRect(10, 24, 12, 1, clayLight);
            c.FillRect(8, 10, 17, 2, p.accent);                                 // dải hoa văn
            for (int x = 9; x <= 24; x += 3) c.Plot(x, 11, p.accent2);
            c.FillRect(11, 3, 10, 2, clayDark);                                 // đế
        }

        private static void DrawBarricade(PixelArtIconRegistry.PixCanvas c, Palette p, string biome)
        {
            c.FillRect(2, 7, 28, 5, p.woodDark);
            c.FillRect(3, 8, 26, 3, p.wood);
            c.FillRect(2, 15, 28, 5, p.woodDark);
            c.FillRect(3, 16, 26, 3, p.woodLight);
            c.FillRect(5, 3, 4, 24, p.woodDark);
            c.FillRect(23, 3, 4, 24, p.woodDark);
            c.FillRect(6, 4, 2, 22, p.wood);
            c.FillRect(24, 4, 2, 22, p.wood);
            // mũi nhọn trên đầu cọc
            c.FillTriangle(5, 27, 9, 27, 7, 31, p.woodLight);
            c.FillTriangle(23, 27, 27, 27, 25, 31, p.woodLight);
            c.Plot(7, 9, p.metal); c.Plot(25, 9, p.metal); c.Plot(7, 17, p.metal); c.Plot(25, 17, p.metal);
            BiomeTopDecor(c, p, biome, 10, 22, 21);
        }

        private static void DrawPillar(PixelArtIconRegistry.PixCanvas c, Palette p, string biome)
        {
            c.FillRect(6, 2, 20, 4, p.stoneDark);                               // bệ
            c.FillRect(7, 3, 18, 2, p.stone);
            c.FillRect(10, 6, 12, 19, p.stone);                                 // thân cột
            c.FillRect(10, 6, 3, 19, p.stoneDark);
            c.FillRect(18, 6, 4, 19, p.stoneLight);
            c.FillRect(5, 25, 22, 4, p.stoneDark);                              // đầu cột
            c.FillRect(6, 26, 20, 2, p.stoneLight);
            c.Line(14, 12, 16, 16, p.stoneDark); c.Line(16, 16, 15, 20, p.stoneDark); // vết nứt
            switch (biome)
            {
                case "JUNGLE": c.Line(11, 8, 11, 22, p.accent2); c.Plot(12, 12, p.accent); c.Plot(12, 18, p.accent); break;
                case "FROZEN": c.FillTriangle(18, 6, 22, 6, 20, 1, p.accent2); c.Plot(12, 20, p.accent); break;
                case "HELL": c.Line(15, 7, 17, 14, p.accent); c.Plot(17, 15, p.accent2); break;
                case "HALLOWEEN": c.Plot(14, 22, p.accent); c.Plot(18, 10, p.accent2); break;
                default: c.Plot(13, 21, p.accent); break;
            }
        }

        private static void DrawSteel(PixelArtIconRegistry.PixCanvas c, Palette p)
        {
            Color yellow = H("#FACC15"), black = H("#1F2937");
            c.FillRect(2, 5, 28, 20, p.metal);
            c.FillRect(3, 6, 26, 18, Color.Lerp(p.metal, Color.white, 0.18f));
            c.FillRect(2, 5, 28, 3, Color.Lerp(p.metal, Color.black, 0.4f));
            for (int x = 4; x < 28; x += 8)                                     // sọc nguy hiểm vàng-đen
            {
                for (int i = 0; i < 4; i++) c.Line(x + i, 10, x + i + 6, 20, i < 2 ? yellow : black);
            }
            c.FillRect(2, 21, 28, 4, Color.Lerp(p.metal, Color.black, 0.5f));
            foreach (var x in new[] { 4, 14, 24, 28 }) c.Plot(x, 23, p.metal);   // đinh tán
        }

        private static void DrawSpike(PixelArtIconRegistry.PixCanvas c, Palette p, string biome)
        {
            c.FillRect(3, 3, 26, 14, p.stoneDark);
            c.FillRect(4, 4, 24, 12, p.stone);
            c.FillRect(4, 13, 24, 3, p.stoneLight);
            Color spike = biome == "HELL" ? p.accent : H("#E2E8F0");
            for (int i = 0; i < 4; i++)
            {
                int x = 4 + i * 6;
                c.FillTriangle(x, 17, x + 5, 17, x + 2, 30, spike);
                c.Line(x + 2, 18, x + 2, 28, Color.white);
            }
            c.Plot(8, 8, p.metal); c.Plot(24, 8, p.metal);
        }

        private static void DrawWarningLight(PixelArtIconRegistry.PixCanvas c, Palette p, string biome)
        {
            Color glow = H("#F97316"), glowCore = H("#FEF08A");
            c.FillRect(11, 2, 10, 4, p.metal);                                  // đế
            c.FillRect(14, 6, 4, 10, Color.Lerp(p.metal, Color.black, 0.35f));  // cột
            c.FillRect(10, 16, 12, 3, p.metal);
            c.FillEllipse(16, 23, 6, 6, glow);                                  // chóa đèn
            c.FillEllipse(16, 23, 4, 4, glowCore);
            c.Plot(14, 25, Color.white);
            c.Line(4, 23, 8, 23, new Color(1f, 0.6f, 0.2f, 0.7f));              // tia sáng
            c.Line(24, 23, 28, 23, new Color(1f, 0.6f, 0.2f, 0.7f));
            c.Line(16, 30, 16, 31, new Color(1f, 0.6f, 0.2f, 0.7f));
        }

        // ------------------------------------------------------------------
        // FX sprites
        // ------------------------------------------------------------------

        public static Sprite GetTelegraphRingSprite()
        {
            const string key = "fx_telegraph_ring";
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            int s = 64;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f));
                    if (d <= 30f && d >= 27f) px[y * s + x] = new Color(1f, 0.85f, 0.7f, 1f);
                    else if (d < 27f && d >= 25f) px[y * s + x] = new Color(1f, 0.3f, 0.2f, 0.75f);
                    else if (d < 25f) px[y * s + x] = new Color(1f, 0.25f, 0.15f, 0.13f);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            var spr = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 32f);
            spr.name = key;
            _cache[key] = spr;
            return spr;
        }

        public static Sprite GetBossAuraSprite()
        {
            const string key = "fx_boss_aura";
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            int s = 64;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f)) / 31.5f;
                    if (d <= 1f)
                    {
                        float a = Mathf.Clamp01((d - 0.35f) / 0.65f);
                        a = a * a * 0.55f;
                        // bậc thang (banding) để giữ cảm giác pixel
                        a = Mathf.Round(a * 5f) / 5f;
                        px[y * s + x] = new Color(1f, 0.35f, 0.2f, a);
                    }
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            var spr = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 32f);
            spr.name = key;
            _cache[key] = spr;
            return spr;
        }

        /// <summary>Hậu xử lý model quái: viền mực 1px quanh hình + tô bóng nhẹ phía dưới.</summary>
        public static void OutlinePixels(Color[] px, int w, int h)
        {
            var copy = (Color[])px.Clone();
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    int i = y * w + x;
                    if (copy[i].a > 0.1f)
                    {
                        // Bóng phía dưới: nếu pixel bên dưới trống -> tối đi 25% (viền dưới)
                        if (y > 0 && copy[(y - 1) * w + x].a <= 0.1f)
                            px[i] = Color.Lerp(copy[i], Ink, 0.30f);
                        // Highlight cạnh trên
                        else if (y < h - 1 && copy[(y + 1) * w + x].a <= 0.1f)
                            px[i] = Color.Lerp(copy[i], Color.white, 0.18f);
                        continue;
                    }
                    bool near = (x > 0 && copy[i - 1].a > 0.25f) || (x < w - 1 && copy[i + 1].a > 0.25f)
                             || (y > 0 && copy[i - w].a > 0.25f) || (y < h - 1 && copy[i + w].a > 0.25f);
                    if (near) px[i] = Ink;
                }
            }
        }
    }
}
