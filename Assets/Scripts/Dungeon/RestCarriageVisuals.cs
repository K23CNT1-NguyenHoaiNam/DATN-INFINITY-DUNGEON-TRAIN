using System.Collections.Generic;
using UnityEngine;

namespace InfiniteDungeon.Dungeon
{
    /// <summary>
    /// Bộ sinh tài nguyên hình ảnh Pixel-Art độc quyền cho Toa Nghỉ (Safe Haven Carriage)
    /// mô phỏng chuẩn xác phong cách Soul Knight: Thương nhân bí ẩn, Lò rèn Người Lùn,
    /// Giếng nước ước nguyện bát giác, Cổng cổ đại và Thảm trải sàn theo khu vực.
    /// </summary>
    public static class RestCarriageVisuals
    {
        private static Sprite _merchantSprite;
        private static Sprite _blacksmithSprite;
        private static Sprite _wishingWellSprite;
        private static Sprite _portalSprite;
        private static Sprite _pedestalSprite;
        private static Sprite _forgeFireSprite;
        private static Sprite _purpleCarpetSprite;
        private static Sprite _smithyCarpetSprite;
        private static Sprite _runeCarpetSprite;
        private static Sprite _vaseSprite;
        private static Sprite _luxuryFloorSprite;
        private static Sprite _luxuryWallSprite;
        private static Sprite _luxuryRailSprite;
        private static Sprite _luxuryWindowSprite;
        private static Sprite _luxuryDoorLockedSprite;
        private static Sprite _luxuryDoorOpenSprite;
        private static Sprite _luxuryRunnerCarpetSprite;
        private static Sprite _luxuryVaseSprite;
        private static Sprite _luxurySconceSprite;

        // =========================================================================
        // 1. SPRITE THƯƠNG NHÂN SOUL KNIGHT (IMAGE 3)
        // Mũ chóp tím viền vàng, khăn quàng tím, áo choàng xanh ngọc, mặt đen cười trắng, tủ sách sau lưng
        // =========================================================================
        public static Sprite GetMerchantSprite()
        {
            if (true) return RestCarriageArt.GetMerchantStall();
            if (_merchantSprite != null) return _merchantSprite;

            int w = 54, h = 54;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            // Palette Soul Knight Merchant
            Color woodDark = new Color(0.12f, 0.15f, 0.22f); // #1E293B
            Color woodLight = new Color(0.20f, 0.25f, 0.35f);
            Color bookRed = new Color(0.85f, 0.20f, 0.25f);
            Color bookBlue = new Color(0.20f, 0.60f, 0.90f);
            Color bookGold = new Color(0.95f, 0.75f, 0.15f);
            Color bookGreen = new Color(0.15f, 0.75f, 0.35f);
            Color hatPurple = new Color(0.55f, 0.18f, 0.82f); // #8B5CF6 / #7E22CE
            Color hatRibbon = new Color(0.98f, 0.80f, 0.12f); // #FACC15
            Color cloakTeal = new Color(0.08f, 0.65f, 0.60f); // #14B8A6
            Color cloakShadow = new Color(0.05f, 0.45f, 0.42f);
            Color scarfDeep = new Color(0.38f, 0.12f, 0.58f);
            Color faceBlack = new Color(0.06f, 0.08f, 0.12f);
            Color faceWhite = Color.white;

            // 1. Tủ sách / Kệ kho hàng phía sau (y = 20 đến 50, x = 6 đến 48)
            for (int y = 20; y < 50; y++)
            {
                for (int x = 6; x < 48; x++)
                {
                    bool isBorder = (x == 6 || x == 47 || y == 20 || y == 49 || y == 34);
                    pixels[y * w + x] = isBorder ? woodDark : woodLight;

                    // Các cuốn sách trên kệ
                    if (!isBorder && y > 21 && y < 33)
                    {
                        int bookIdx = (x / 3) % 4;
                        Color c = bookIdx == 0 ? bookRed : (bookIdx == 1 ? bookBlue : (bookIdx == 2 ? bookGold : bookGreen));
                        pixels[y * w + x] = c;
                    }
                    if (!isBorder && y > 35 && y < 48)
                    {
                        int bookIdx = ((x + 2) / 3) % 4;
                        Color c = bookIdx == 0 ? bookBlue : (bookIdx == 1 ? bookRed : (bookIdx == 2 ? bookGreen : bookGold));
                        pixels[y * w + x] = c;
                    }
                }
            }

            // 2. Thân & Áo Choàng Xanh Ngọc (y = 4 đến 22, x = 16 đến 38)
            for (int y = 4; y < 22; y++)
            {
                for (int x = 16; x < 38; x++)
                {
                    float dx = Mathf.Abs(x - 27);
                    float maxDx = Mathf.Lerp(10f, 4f, (y - 4f) / 18f);
                    if (dx <= maxDx)
                    {
                        pixels[y * w + x] = (dx > maxDx - 1.5f || y < 6) ? cloakShadow : cloakTeal;
                    }
                }
            }

            // 3. Khăn quàng cổ tím (y = 18 đến 24, x = 20 đến 34)
            for (int y = 18; y < 24; y++)
            {
                for (int x = 21; x < 33; x++)
                {
                    if (Mathf.Abs(x - 27) <= 5) pixels[y * w + x] = scarfDeep;
                }
            }

            // 4. Khuôn mặt bóng tối (y = 23 đến 33, x = 20 đến 34)
            for (int y = 23; y < 33; y++)
            {
                for (int x = 20; x < 34; x++)
                {
                    if (Vector2.Distance(new Vector2(x, y), new Vector2(27, 28)) <= 5.5f)
                    {
                        pixels[y * w + x] = faceBlack;
                    }
                }
            }

            // Đôi mắt tròn trắng & Nụ cười ngoác miệng Soul Knight đặc trưng
            pixels[29 * w + 24] = faceWhite; pixels[29 * w + 25] = faceWhite;
            pixels[29 * w + 29] = faceWhite; pixels[29 * w + 30] = faceWhite;
            // Nụ cười trắng tươi
            pixels[26 * w + 24] = faceWhite;
            pixels[25 * w + 25] = faceWhite; pixels[25 * w + 26] = faceWhite; pixels[25 * w + 27] = faceWhite; pixels[25 * w + 28] = faceWhite;
            pixels[26 * w + 29] = faceWhite;

            // 5. Mũ chóp cao màu tím (y = 31 đến 48, x = 16 đến 38)
            // Vành mũ rộng (Brim)
            for (int x = 16; x < 38; x++)
            {
                pixels[32 * w + x] = hatPurple;
                pixels[33 * w + x] = hatPurple;
            }
            // Dải ruy băng vàng óng
            for (int x = 20; x < 34; x++)
            {
                pixels[34 * w + x] = hatRibbon;
                pixels[35 * w + x] = hatRibbon;
            }
            // Thân mũ chóp cao
            for (int y = 36; y < 48; y++)
            {
                float slant = (y - 36) * 0.35f; // Hơi nghiêng lệch
                for (int x = 21; x < 33; x++)
                {
                    int px = x + (int)slant;
                    if (px < w) pixels[y * w + px] = hatPurple;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _merchantSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.2f), 16f);
            return _merchantSprite;
        }

        // =========================================================================
        // 2. SPRITE THỢ RÈN NGƯỜI LÙN SOUL KNIGHT (IMAGE 2)
        // Mũ bảo hộ kính xanh neon, râu cam hổ phách, đe rèn kim loại, vũ khí đang rèn
        // =========================================================================
        public static Sprite GetBlacksmithSprite()
        {
            if (true) return RestCarriageArt.GetForge();
            if (_blacksmithSprite != null) return _blacksmithSprite;

            int w = 54, h = 54;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            Color helmDark = new Color(0.20f, 0.24f, 0.30f); // #334155
            Color helmLight = new Color(0.35f, 0.40f, 0.48f);
            Color visorNeon = new Color(0.0f, 0.95f, 0.98f);  // #00F5FF kính xanh neon
            Color orangeBeard = new Color(0.95f, 0.55f, 0.10f); // #F97316
            Color orangeDark = new Color(0.80f, 0.38f, 0.05f);
            Color anvilGrey = new Color(0.22f, 0.25f, 0.30f);
            Color anvilEdge = new Color(0.45f, 0.52f, 0.60f);
            Color weaponRed = new Color(0.90f, 0.20f, 0.20f);
            Color weaponIce = new Color(0.40f, 0.85f, 1.0f);
            Color weaponGold = new Color(0.98f, 0.80f, 0.12f);

            // 1. Thân người lùn & Giáp Cam Hổ Phách (y = 12 đến 32, x = 16 đến 38)
            for (int y = 12; y < 32; y++)
            {
                for (int x = 16; x < 38; x++)
                {
                    if (Mathf.Abs(x - 27) <= 9)
                    {
                        pixels[y * w + x] = (y < 24) ? orangeBeard : orangeDark;
                    }
                }
            }

            // 2. Mũ bảo hộ thợ rèn / hiệp sĩ (y = 28 đến 47, x = 18 đến 36)
            for (int y = 28; y < 47; y++)
            {
                for (int x = 18; x < 36; x++)
                {
                    if (Vector2.Distance(new Vector2(x, y), new Vector2(27, 36)) <= 8.5f)
                    {
                        pixels[y * w + x] = (x > 27) ? helmLight : helmDark;
                    }
                }
            }

            // 3. Kính che mặt phát sáng xanh Neon (Visor Slit: y = 33 đến 36, x = 21 đến 33)
            for (int y = 33; y <= 36; y++)
            {
                for (int x = 21; x <= 33; x++)
                {
                    // Các rãnh lưới phát sáng
                    if (x % 3 != 0) pixels[y * w + x] = visorNeon;
                    else pixels[y * w + x] = helmDark;
                }
            }

            // 4. Đe Rèn & Bàn Gia Công Kim Loại Phía Trước (y = 2 đến 16, x = 8 đến 46)
            for (int y = 2; y < 16; y++)
            {
                for (int x = 8; x < 46; x++)
                {
                    bool isTop = (y >= 13);
                    bool isEdge = (x == 8 || x == 45 || y == 2 || y == 15);
                    pixels[y * w + x] = isEdge ? anvilEdge : (isTop ? anvilEdge : anvilGrey);
                }
            }

            // 5. Các vũ khí đang được tôi luyện trên mặt bàn rèn (Image 2)
            // Kiếm băng xanh
            pixels[14 * w + 12] = weaponIce; pixels[14 * w + 13] = weaponIce; pixels[15 * w + 14] = weaponIce;
            // Phi tiêu shuriken đỏ
            pixels[15 * w + 24] = weaponRed; pixels[14 * w + 25] = weaponRed; pixels[15 * w + 26] = weaponRed;
            // Khiên đồng vàng
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    pixels[(14 + dy) * w + (36 + dx)] = weaponGold;

            tex.SetPixels(pixels);
            tex.Apply();
            _blacksmithSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.2f), 16f);
            return _blacksmithSprite;
        }

        // =========================================================================
        // 3. SPRITE GIẾNG ƯỚC NGUYỆN SOUL KNIGHT (IMAGE 4)
        // Bể đá bát giác, nước ma thuật xanh lam ngọc, tượng thần linh / thiên thần ở trung tâm
        // =========================================================================
        public static Sprite GetWishingWellSprite()
        {
            if (true) return RestCarriageArt.GetWell();
            if (_wishingWellSprite != null) return _wishingWellSprite;

            int w = 58, h = 58;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            Color stoneDark = new Color(0.25f, 0.28f, 0.35f);  // #3F4453
            Color stoneMid = new Color(0.40f, 0.45f, 0.55f);   // #66738C
            Color stoneLight = new Color(0.60f, 0.65f, 0.75f); // #99A6BF
            Color waterDeep = new Color(0.08f, 0.55f, 0.85f, 0.95f);
            Color waterGlow = new Color(0.20f, 0.85f, 0.98f, 0.98f); // #33D6FA
            Color waterFoam = new Color(0.85f, 0.95f, 1.0f, 0.95f);
            Color statueStone = new Color(0.50f, 0.55f, 0.62f);
            Color statueHighlight = new Color(0.75f, 0.80f, 0.88f);

            Vector2 center = new Vector2(28.5f, 28.5f);

            // 1. Bể giếng hình Bát Giác (Octagonal Pool Rim & Water)
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float dx = Mathf.Abs(x - center.x);
                    float dy = Mathf.Abs(y - center.y);
                    // Bát giác: max(dx, dy) và (dx + dy) * 0.707
                    float octDist = Mathf.Max(Mathf.Max(dx, dy), (dx + dy) * 0.72f);

                    if (octDist <= 27f)
                    {
                        if (octDist >= 22f)
                        {
                            // Viền thành giếng đá
                            pixels[y * w + x] = (dx > dy) ? stoneMid : stoneDark;
                            if (octDist >= 25.5f) pixels[y * w + x] = stoneLight;
                        }
                        else
                        {
                            // Lòng hồ nước ma thuật xanh biếc
                            float wave = Mathf.Sin(x * 0.5f) * Mathf.Cos(y * 0.5f);
                            pixels[y * w + x] = (wave > 0.3f) ? waterGlow : waterDeep;

                            // Bọt sóng lấp lánh quanh viền
                            if (octDist >= 19.5f && (x + y) % 4 == 0) pixels[y * w + x] = waterFoam;
                        }
                    }
                }
            }

            // 2. Tượng Thần Đá / Thiên Thần Đứng Giữa Lòng Giếng (y = 18 đến 46, x = 22 đến 35)
            for (int y = 18; y < 46; y++)
            {
                for (int x = 22; x < 35; x++)
                {
                    float dx = Mathf.Abs(x - 28.5f);

                    // Đài sen đá dưới chân tượng
                    if (y >= 18 && y <= 22 && dx <= 5.5f)
                    {
                        pixels[y * w + x] = stoneLight;
                    }
                    // Thân mình & áo choàng tượng thần
                    else if (y > 22 && y <= 35 && dx <= 4.0f)
                    {
                        pixels[y * w + x] = (x > 28) ? statueHighlight : statueStone;
                    }
                    // Cánh thiên thần dang rộng
                    else if (y >= 26 && y <= 40 && dx > 4.0f && dx <= 6.5f)
                    {
                        pixels[y * w + x] = statueHighlight;
                    }
                    // Đầu & Vương miện tượng đá
                    else if (y > 35 && y <= 44 && dx <= 3.0f)
                    {
                        pixels[y * w + x] = (y >= 42) ? stoneLight : statueHighlight;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _wishingWellSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.4f), 16f);
            return _wishingWellSprite;
        }

        // =========================================================================
        // 4. SPRITE CỔNG CỔ ĐẠI (ANCIENT PORTAL - IMAGE 1)
        // =========================================================================
        public static Sprite GetAncientPortalSprite()
        {
            if (_portalSprite != null) return _portalSprite;

            int w = 50, h = 54;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            Color archStone = new Color(0.35f, 0.40f, 0.48f);
            Color archEdge = new Color(0.55f, 0.62f, 0.72f);
            Color vortexOuter = new Color(0.20f, 0.85f, 0.98f);
            Color vortexMid = new Color(0.45f, 0.20f, 0.85f);
            Color vortexCore = new Color(0.04f, 0.04f, 0.08f);

            Vector2 center = new Vector2(24.5f, 26f);

            for (int y = 4; y < h; y++)
            {
                for (int x = 6; x < w - 6; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), center);

                    // Vòm đá cổ đại bao quanh
                    if (dist >= 14f && dist <= 22f && y >= 14)
                    {
                        pixels[y * w + x] = (dist >= 19f) ? archEdge : archStone;
                    }
                    // Chân đế cổng đá
                    else if (y < 14 && dist <= 22f && (x <= 14 || x >= 35))
                    {
                        pixels[y * w + x] = archStone;
                    }
                    // Lỗ xoáy ma thuật thời không (Portal Vortex)
                    else if (dist < 14f)
                    {
                        if (dist >= 11f) pixels[y * w + x] = vortexOuter;
                        else if (dist >= 6f) pixels[y * w + x] = vortexMid;
                        else pixels[y * w + x] = vortexCore;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _portalSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.3f), 16f);
            return _portalSprite;
        }

        // =========================================================================
        // 5. BỤC TRƯNG BÀY MÓN HÀNG CỬA HÀNG (PEDESTAL WITH CRIMSON CLOTH)
        // =========================================================================
        public static Sprite GetPedestalSprite()
        {
            if (true) return RestCarriageArt.GetPedestal();
            if (_pedestalSprite != null) return _pedestalSprite;

            int w = 24, h = 20;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            Color stone = new Color(0.22f, 0.25f, 0.32f);
            Color redCloth = new Color(0.75f, 0.15f, 0.20f);
            Color cyanTrim = new Color(0.10f, 0.85f, 0.88f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 2; x < w - 2; x++)
                {
                    if (y <= 5) pixels[y * w + x] = stone; // Chân bục đá
                    else if (y <= 16) pixels[y * w + x] = redCloth; // Khăn trải thảm đỏ
                    else pixels[y * w + x] = (x == 2 || x == w - 3) ? cyanTrim : stone; // Mặt bục
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _pedestalSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.3f), 16f);
            return _pedestalSprite;
        }

        // =========================================================================
        // 6. THẢM TRẢI SÀN THEO KHU VỰC (CARPET RUGS FOR ZONES)
        // =========================================================================
        public static Sprite GetPurpleCarpetSprite()
        {
            if (_purpleCarpetSprite != null) return _purpleCarpetSprite;
            _purpleCarpetSprite = CreateCarpetSprite(
                new Color(0.22f, 0.14f, 0.35f, 0.85f),
                new Color(0.65f, 0.25f, 0.85f, 0.95f),
                new Color(0.95f, 0.75f, 0.15f, 0.95f), 64, 48);
            return _purpleCarpetSprite;
        }

        public static Sprite GetSmithyCarpetSprite()
        {
            if (_smithyCarpetSprite != null) return _smithyCarpetSprite;
            _smithyCarpetSprite = CreateCarpetSprite(
                new Color(0.18f, 0.20f, 0.25f, 0.90f),
                new Color(0.85f, 0.40f, 0.10f, 0.95f),
                new Color(0.40f, 0.45f, 0.55f, 0.95f), 64, 48);
            return _smithyCarpetSprite;
        }

        public static Sprite GetRuneCarpetSprite()
        {
            if (_runeCarpetSprite != null) return _runeCarpetSprite;
            _runeCarpetSprite = CreateCarpetSprite(
                new Color(0.12f, 0.24f, 0.35f, 0.85f),
                new Color(0.15f, 0.75f, 0.95f, 0.95f),
                new Color(0.60f, 0.90f, 1.0f, 0.95f), 60, 60);
            return _runeCarpetSprite;
        }

        private static Sprite CreateCarpetSprite(Color inner, Color border, Color accent, int w, int h)
        {
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color[] pixels = new Color[w * h];

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool isBorder = (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3);
                    bool isAccent = (x == 4 || x == w - 5 || y == 4 || y == h - 5);
                    if (isBorder) pixels[y * w + x] = border;
                    else if (isAccent) pixels[y * w + x] = accent;
                    else pixels[y * w + x] = inner;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
        }

        // =========================================================================
        // 7. SÀN GỖ NÂU NHẠT THƯỢNG LƯU (LUXURY LIGHT BROWN HARDWOOD PARQUET)
        // Không dùng lại sàn các toa khác, thiết kế chuyên biệt cho Toa Nghỉ thượng lưu
        // =========================================================================
        public static Sprite GetLuxuryFloorSprite()
        {
            if (true) return RestCarriageArt.GetWoodFloor();
            if (_luxuryFloorSprite != null) return _luxuryFloorSprite;

            int w = 64, h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color[] pixels = new Color[w * h];

            Color woodLight = new Color(0.867f, 0.722f, 0.573f);     // #D9B892 Gỗ sồi vàng nhạt
            Color woodMid = new Color(0.773f, 0.620f, 0.459f);       // #C59E75 Nâu nhạt ấm
            Color woodDark = new Color(0.682f, 0.522f, 0.361f);      // #AE855C Nâu gỗ bóng
            Color woodSeam = new Color(0.478f, 0.341f, 0.220f);      // #7A5738 Rãnh khe ván sàn
            Color woodHighlight = new Color(0.933f, 0.843f, 0.737f); // #EBD1AE Vệt bóng vecni

            for (int y = 0; y < h; y++)
            {
                int row = y / 8; // Mỗi thanh ván cao 8px
                int yInPlank = y % 8;

                for (int x = 0; x < w; x++)
                {
                    // Hàng so le lệch nhau 16px
                    int xShifted = (x + (row % 2) * 16) % w;
                    int xInPlank = xShifted % 32;

                    // Đường rãnh mép ghép ván sàn gỗ
                    if (yInPlank == 0 || xInPlank == 0)
                    {
                        pixels[y * w + x] = woodSeam;
                    }
                    // Mép trên phản chiếu ánh sáng bóng vecni
                    else if (yInPlank == 1)
                    {
                        pixels[y * w + x] = woodHighlight;
                    }
                    // Vân gỗ tự nhiên tinh xảo
                    else
                    {
                        int grain = (x * 7 + y * 3 + (row * 13)) % 17;
                        if (grain == 0 || grain == 5) pixels[y * w + x] = woodLight;
                        else if (grain == 2 || grain == 8) pixels[y * w + x] = woodDark;
                        else pixels[y * w + x] = woodMid;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _luxuryFloorSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
            return _luxuryFloorSprite;
        }

        // =========================================================================
        // 8. VÁCH TƯỜNG GỖ GỤ HOÀNG GIA NẸP CHỈ VÀNG (LUXURY MAHOGANY & BRASS WALL)
        // =========================================================================
        public static Sprite GetLuxuryWallSprite()
        {
            if (true) return RestCarriageArt.GetWallPanel();
            if (_luxuryWallSprite != null) return _luxuryWallSprite;

            int w = 64, h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color[] pixels = new Color[w * h];

            Color mahoDark = new Color(0.24f, 0.14f, 0.10f);   // #3E241A Gỗ gụ sẫm
            Color mahoMid = new Color(0.35f, 0.21f, 0.15f);    // #593526
            Color mahoLight = new Color(0.48f, 0.30f, 0.22f);  // #7A4D38
            Color goldTrim = new Color(0.85f, 0.68f, 0.20f);   // #D9AD33 Chỉ đồng vàng
            Color goldHi = new Color(0.98f, 0.88f, 0.45f);     // #FAE073 Ánh kim

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Viền khung nẹp tường hoàng gia
                    bool isMouldingBorder = (x <= 3 || x >= w - 4 || y <= 3 || y >= h - 4);
                    bool isGoldInlay = (x == 5 || x == w - 6 || y == 5 || y == h - 6);
                    bool isInnerPanel = (x >= 8 && x <= w - 9 && y >= 8 && y <= h - 9);

                    if (isMouldingBorder)
                    {
                        pixels[y * w + x] = (x <= 1 || y <= 1) ? mahoLight : mahoDark;
                    }
                    else if (isGoldInlay)
                    {
                        pixels[y * w + x] = (x == 5 || y == 5) ? goldHi : goldTrim;
                    }
                    else if (isInnerPanel)
                    {
                        // Mặt pano gỗ đánh bóng
                        int grain = (x * 3 + y * 5) % 13;
                        pixels[y * w + x] = (grain < 3) ? mahoLight : mahoMid;
                    }
                    else
                    {
                        pixels[y * w + x] = mahoDark;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _luxuryWallSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
            return _luxuryWallSprite;
        }

        // =========================================================================
        // 9. CỬA SỔ TOA TÀU CAO CẤP NHÌN RA NGOÀI TRỜI (LUXURY SCENIC WINDOW MODEL)
        // Là model độc quyền có khung vòm đồng, rèm nhung đỏ, kính trong suốt và khung cảnh đêm trăng sao bên ngoài
        // =========================================================================
        public static Sprite GetLuxuryWindowSprite()
        {
            if (true) return RestCarriageArt.GetWallWindow();
            if (_luxuryWindowSprite != null) return _luxuryWindowSprite;

            int w = 48, h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            // Palette Cửa sổ Thượng lưu
            Color brassShadow = new Color(0.65f, 0.45f, 0.10f); // #A67319
            Color brassMid = new Color(0.85f, 0.68f, 0.20f);    // #D9AD33
            Color brassHi = new Color(0.98f, 0.88f, 0.45f);     // #FAE073
            Color woodSill = new Color(0.38f, 0.22f, 0.14f);    // Bậu cửa gỗ bóng
            Color velvetDark = new Color(0.48f, 0.06f, 0.15f);  // #7A0F26 Rèm nhung đỏ ruby
            Color velvetMid = new Color(0.65f, 0.10f, 0.22f);   // #A61A38
            Color velvetHi = new Color(0.82f, 0.18f, 0.32f);    // #D12E52
            Color goldCord = new Color(0.95f, 0.75f, 0.15f);    // Dây buộc rèm vàng óng
            Color skyNightTop = new Color(0.06f, 0.05f, 0.14f); // Bầu trời đêm sâu thẳm
            Color skyNightMid = new Color(0.12f, 0.10f, 0.28f);
            Color skyNightLow = new Color(0.18f, 0.08f, 0.38f);
            Color mountainDark = new Color(0.10f, 0.08f, 0.24f); // Rặng núi xa xăm
            Color mountainEdge = new Color(0.25f, 0.22f, 0.50f);
            Color starWhite = Color.white;
            Color starYellow = new Color(1.0f, 0.95f, 0.55f);
            Color moonGlow = new Color(1.0f, 0.98f, 0.75f);
            Color glassShine = new Color(0.90f, 0.96f, 1.0f, 0.28f);

            Vector2 archCenter = new Vector2(23.5f, 44f);
            float archRadius = 19.5f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // 1. Kiểm tra hình dáng khung cửa (hình chữ nhật có vòm cung cong ở trên)
                    bool inArch = true;
                    if (y >= 44)
                    {
                        float dist = Vector2.Distance(new Vector2(x, y), archCenter);
                        if (dist > archRadius) inArch = false;
                    }

                    if (!inArch || x < 3 || x > 44 || y < 2) continue;

                    // 2. Bậu cửa sổ gỗ phía dưới (Sill: y = 2 đến 7)
                    if (y <= 7)
                    {
                        pixels[y * w + x] = (y == 7) ? brassHi : (y == 2 ? brassShadow : woodSill);
                        continue;
                    }

                    // 3. Khung viền kim loại đồng mạ vàng (Outer Brass Frame)
                    bool isOuterRim = (x <= 6 || x >= 41 || (y >= 44 && Vector2.Distance(new Vector2(x, y), archCenter) >= archRadius - 3.5f));
                    if (isOuterRim)
                    {
                        pixels[y * w + x] = (x <= 5 || y >= 58) ? brassHi : brassMid;
                        continue;
                    }

                    // 4. Rèm nhung đỏ hai bên cửa sổ (Velvet Drapes)
                    bool isLeftDrape = (x >= 7 && x <= 13);
                    bool isRightDrape = (x >= 34 && x <= 40);

                    // Dây thắt eo rèm cửa (y = 22 đến 25)
                    bool isTieBack = (y >= 22 && y <= 25) && (isLeftDrape || isRightDrape);

                    if (isTieBack)
                    {
                        pixels[y * w + x] = (y == 23 || y == 24) ? goldCord : brassShadow;
                        continue;
                    }

                    if (isLeftDrape)
                    {
                        // Uốn lượn thắt eo rèm
                        int drapeW = (y >= 20 && y <= 28) ? 10 : 13;
                        if (x <= drapeW)
                        {
                            int fold = (x + y / 4) % 3;
                            pixels[y * w + x] = fold == 0 ? velvetHi : (fold == 1 ? velvetMid : velvetDark);
                            continue;
                        }
                    }
                    else if (isRightDrape)
                    {
                        int drapeStart = (y >= 20 && y <= 28) ? 37 : 34;
                        if (x >= drapeStart)
                        {
                            int fold = (x + y / 4) % 3;
                            pixels[y * w + x] = fold == 0 ? velvetHi : (fold == 1 ? velvetMid : velvetDark);
                            continue;
                        }
                    }

                    // 5. MẶT KÍNH NHÌN RA KHUNG CẢNH BÊN NGOÀI TOA TÀU (OUTSIDE SCENIC SKY & MOUNTAINS)
                    float skyProg = (y - 8f) / 52f;
                    Color skyColor = skyProg > 0.6f ? Color.Lerp(skyNightMid, skyNightTop, (skyProg - 0.6f) / 0.4f)
                                                    : Color.Lerp(skyNightLow, skyNightMid, skyProg / 0.6f);

                    // Dãy núi uốn lượn phía chân trời ngoài cửa sổ (y = 8 đến 20)
                    float mountainHeight = 12f + Mathf.Sin((x - 14) * 0.35f) * 4f + Mathf.Cos((x - 14) * 0.18f) * 2f;
                    if (y <= mountainHeight)
                    {
                        pixels[y * w + x] = (Mathf.Abs(y - mountainHeight) <= 1.0f) ? mountainEdge : mountainDark;
                    }
                    else
                    {
                        pixels[y * w + x] = skyColor;

                        // Vầng trăng khuyết ngoài trời (Góc trên bên phải: x = 28..32, y = 46..50)
                        float moonDist = Vector2.Distance(new Vector2(x, y), new Vector2(30f, 48f));
                        float moonCutter = Vector2.Distance(new Vector2(x, y), new Vector2(32f, 49f));
                        if (moonDist <= 3.8f && moonCutter > 3.0f)
                        {
                            pixels[y * w + x] = moonGlow;
                        }

                        // Các vì sao lấp lánh li ti trên bầu trời đêm
                        if ((x == 17 && y == 45) || (x == 23 && y == 52) || (x == 20 && y == 35) ||
                            (x == 26 && y == 38) || (x == 16 && y == 28) || (x == 33 && y == 32) || (x == 22 && y == 25))
                        {
                            pixels[y * w + x] = starWhite;
                        }
                        else if ((x == 21 && y == 48) || (x == 28 && y == 41) || (x == 18 && y == 39) || (x == 31 && y == 26))
                        {
                            pixels[y * w + x] = starYellow;
                        }
                    }

                    // 6. Vệt bóng kính phản quang góc nghiêng (Diagonal glass shine streaks)
                    int diag = x - y;
                    if (diag == -10 || diag == -11 || diag == 6 || diag == 7)
                    {
                        // Hòa trộn kính thủy tinh phản chiếu
                        pixels[y * w + x] = Color.Lerp(pixels[y * w + x], glassShine, 0.42f);
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _luxuryWindowSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
            return _luxuryWindowSprite;
        }

        // =========================================================================
        // 10. ĐƯỜNG RAY VIP CRÔM BÓNG & TÀ VẸT GỖ SỒI TOA NGHỈ (LUXURY CHROME RAILS)
        // =========================================================================
        public static Sprite GetLuxuryRailSprite()
        {
            if (_luxuryRailSprite != null) return _luxuryRailSprite;

            int w = 32, h = 32;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color[] pixels = new Color[w * h];

            Color ballast = new Color(0.12f, 0.16f, 0.22f); // Đá ballast xanh đen sạch sẽ
            Color oakTie = new Color(0.35f, 0.20f, 0.12f);  // Tà vẹt gỗ sồi cao cấp
            Color oakEdge = new Color(0.50f, 0.30f, 0.18f);
            Color chromeHi = new Color(0.95f, 0.98f, 1.0f); // Ray thép mạ crôm bóng loáng
            Color chromeMid = new Color(0.72f, 0.80f, 0.90f);
            Color chromeShadow = new Color(0.40f, 0.48f, 0.58f);
            Color goldRivet = new Color(0.98f, 0.80f, 0.12f); // Đinh tán mạ vàng

            for (int y = 0; y < h; y++)
            {
                bool isTie = (y >= 10 && y <= 22); // Thanh tà vẹt gỗ sồi

                for (int x = 0; x < w; x++)
                {
                    // Nền sỏi đệm
                    Color c = ballast;
                    if (isTie)
                    {
                        c = (y == 10 || y == 22) ? oakEdge : oakTie;
                    }

                    // 2 thanh ray thép chạy dọc: Ray Trái (x = 5..9), Ray Phải (x = 22..26)
                    bool isLeftRail = (x >= 5 && x <= 9);
                    bool isRightRail = (x >= 22 && x <= 26);

                    if (isLeftRail)
                    {
                        if (x == 7) c = chromeHi;
                        else if (x == 6 || x == 8) c = chromeMid;
                        else c = chromeShadow;
                    }
                    else if (isRightRail)
                    {
                        if (x == 24) c = chromeHi;
                        else if (x == 23 || x == 25) c = chromeMid;
                        else c = chromeShadow;
                    }

                    // Đinh tán vàng ở điểm giao giữa ray và tà vẹt
                    if (isTie && (y == 15 || y == 16) && (x == 4 || x == 10 || x == 21 || x == 27))
                    {
                        c = goldRivet;
                    }

                    pixels[y * w + x] = c;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _luxuryRailSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
            return _luxuryRailSprite;
        }

        // =========================================================================
        // 11. BÌNH GỐM HOA HOÀNG GIA (LUXURY ROYAL VASE & RED ROSES)
        // =========================================================================
        public static Sprite GetLuxuryVaseSprite()
        {
            if (_luxuryVaseSprite != null) return _luxuryVaseSprite;

            int w = 32, h = 42;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            Color vasePorcelain = new Color(0.95f, 0.98f, 1.0f);
            Color vaseBlue = new Color(0.12f, 0.35f, 0.85f); // Hoa văn men lam hoàng gia
            Color vaseGold = new Color(0.95f, 0.75f, 0.15f);
            Color roseRed = new Color(0.85f, 0.10f, 0.25f);
            Color roseLight = new Color(1.0f, 0.30f, 0.45f);
            Color leafGreen = new Color(0.10f, 0.65f, 0.35f);

            // 1. Bình sứ (y = 2 đến 24, x = 8 đến 24)
            for (int y = 2; y <= 24; y++)
            {
                float dxMax = Mathf.Sin((y - 2f) / 22f * Mathf.PI) * 7.5f + 2.5f;
                for (int x = 8; x <= 24; x++)
                {
                    float dx = Mathf.Abs(x - 16f);
                    if (dx <= dxMax)
                    {
                        pixels[y * w + x] = (y == 2 || y == 24 || Mathf.Abs(dx - dxMax) < 1.0f) ? vaseGold
                                            : ((dx < 3f && y > 8 && y < 18) ? vaseBlue : vasePorcelain);
                    }
                }
            }

            // 2. Bó hoa hồng nhung nở rộ (y = 24 đến 40)
            for (int y = 24; y < 40; y++)
            {
                for (int x = 7; x <= 25; x++)
                {
                    float dist = Vector2.Distance(new Vector2(x, y), new Vector2(16f, 32f));
                    if (dist <= 8.5f)
                    {
                        int pattern = (x * 3 + y * 7) % 7;
                        if (pattern < 3) pixels[y * w + x] = roseRed;
                        else if (pattern == 3) pixels[y * w + x] = roseLight;
                        else pixels[y * w + x] = leafGreen;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _luxuryVaseSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.15f), 16f);
            return _luxuryVaseSprite;
        }

        // =========================================================================
        // 12. ĐÈN TƯỜNG ĐỒNG CỔ ĐIỂN TỎA HÀO QUANG ẤM ÁP (LUXURY WALL SCONCE)
        // =========================================================================
        public static Sprite GetLuxurySconceSprite()
        {
            if (_luxurySconceSprite != null) return _luxurySconceSprite;

            int w = 24, h = 32;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            Color brass = new Color(0.85f, 0.65f, 0.18f);
            Color brassHi = new Color(1.0f, 0.90f, 0.45f);
            Color flameInner = new Color(1.0f, 1.0f, 0.85f);
            Color flameMid = new Color(1.0f, 0.75f, 0.20f);
            Color flameGlow = new Color(1.0f, 0.60f, 0.10f, 0.45f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    // Chân đế gắn tường (y = 4..14, x = 9..15)
                    if (y >= 4 && y <= 14 && Mathf.Abs(x - 12) <= 3)
                    {
                        pixels[y * w + x] = (x == 12 || y == 4 || y == 14) ? brassHi : brass;
                    }
                    // Bát nến bằng đồng (y = 15..18, x = 6..18)
                    else if (y >= 15 && y <= 18 && Mathf.Abs(x - 12) <= 6)
                    {
                        pixels[y * w + x] = (y == 18) ? brassHi : brass;
                    }
                    // Quầng lửa phát sáng (y = 19..29, x = 7..17)
                    else if (y >= 19 && y <= 29)
                    {
                        float dist = Vector2.Distance(new Vector2(x, y), new Vector2(12f, 23f));
                        if (dist <= 2.2f) pixels[y * w + x] = flameInner;
                        else if (dist <= 4.5f) pixels[y * w + x] = flameMid;
                        else if (dist <= 6.5f) pixels[y * w + x] = flameGlow;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _luxurySconceSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.3f), 16f);
            return _luxurySconceSprite;
        }

        // =========================================================================
        // 13. CỬA TRƯỢT GỖ HOÀNG GIA (LUXURY SLIDING DOOR)
        // =========================================================================
        public static Sprite GetLuxuryDoorSprite(bool isOpen)
        {
            if (isOpen && _luxuryDoorOpenSprite != null) return _luxuryDoorOpenSprite;
            if (!isOpen && _luxuryDoorLockedSprite != null) return _luxuryDoorLockedSprite;

            int w = 48, h = 32;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            Color wood = new Color(0.38f, 0.22f, 0.14f);
            Color woodHi = new Color(0.55f, 0.35f, 0.22f);
            Color brass = new Color(0.90f, 0.75f, 0.20f);
            Color glassFrosted = new Color(0.85f, 0.92f, 0.98f, 0.75f);
            Color carpetRed = new Color(0.65f, 0.10f, 0.20f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    if (isOpen)
                    {
                        // Cửa mở trượt sang 2 bên, để lộ lối đi thảm nhung đỏ thẫm
                        if (x < 10 || x >= w - 10)
                        {
                            pixels[y * w + x] = (x == 9 || x == w - 10) ? brass : wood;
                        }
                        else
                        {
                            // Lối đi thảm đỏ giữa cửa
                            pixels[y * w + x] = (x == 10 || x == w - 11) ? brass : carpetRed;
                        }
                    }
                    else
                    {
                        // Cửa đóng kín 2 cánh gỗ viền đồng hoa văn kính mờ
                        bool isBorder = (x <= 2 || x >= w - 3 || y <= 2 || y >= h - 3 || Mathf.Abs(x - 24) <= 1);
                        bool isGlass = (y >= 8 && y <= 24 && ((x >= 6 && x <= 20) || (x >= 28 && x <= 42)));
                        bool isHandle = (y >= 14 && y <= 18 && (x == 21 || x == 26));

                        if (isHandle || isBorder) pixels[y * w + x] = brass;
                        else if (isGlass) pixels[y * w + x] = glassFrosted;
                        else pixels[y * w + x] = (y >= h - 5) ? woodHi : wood;
                    }
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            var sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
            if (isOpen) _luxuryDoorOpenSprite = sprite;
            else _luxuryDoorLockedSprite = sprite;
            return sprite;
        }

        // =========================================================================
        // 14. THẢM NHUNG ĐỎ HOÀNG GIA CHẠY DỌC HÀNH LANG (ROYAL RUNNER CARPET)
        // =========================================================================
        public static Sprite GetLuxuryRunnerCarpetSprite()
        {
            if (_luxuryRunnerCarpetSprite != null) return _luxuryRunnerCarpetSprite;

            int w = 48, h = 64;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color[] pixels = new Color[w * h];

            Color crimson = new Color(0.55f, 0.06f, 0.15f);   // #8C0F26 Nhung đỏ thẫm
            Color crimsonHi = new Color(0.70f, 0.12f, 0.22f); // #B21F38
            Color goldTrim = new Color(0.92f, 0.75f, 0.20f);  // #EBBF33 Viền thêu vàng kim
            Color goldHi = new Color(1.0f, 0.90f, 0.45f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    bool isEdge = (x <= 2 || x >= w - 3);
                    bool isGoldLine = (x == 4 || x == w - 5);
                    bool isDiamond = Mathf.Abs((x - 24)) + Mathf.Abs((y % 32) - 16) <= 6;

                    if (isEdge) pixels[y * w + x] = goldTrim;
                    else if (isGoldLine) pixels[y * w + x] = (y % 4 == 0) ? goldHi : goldTrim;
                    else if (isDiamond) pixels[y * w + x] = goldTrim;
                    else pixels[y * w + x] = ((x + y) % 6 == 0) ? crimsonHi : crimson;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _luxuryRunnerCarpetSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
            return _luxuryRunnerCarpetSprite;
        }
    }
}
