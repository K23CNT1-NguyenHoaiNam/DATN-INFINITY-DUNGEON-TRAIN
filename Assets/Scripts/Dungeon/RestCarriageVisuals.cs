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

        // =========================================================================
        // 1. SPRITE THƯƠNG NHÂN SOUL KNIGHT (IMAGE 3)
        // Mũ chóp tím viền vàng, khăn quàng tím, áo choàng xanh ngọc, mặt đen cười trắng, tủ sách sau lưng
        // =========================================================================
        public static Sprite GetMerchantSprite()
        {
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
    }
}
