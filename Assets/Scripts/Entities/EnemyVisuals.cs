using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Entities
{
    /// <summary>
    /// Bộ sinh tài nguyên Pixel-Art theo chủ đề Quần Xã (Biome Themed Visuals Engine)
    /// mô phỏng chuẩn xác phong cách Soul Knight & Archero cho toàn bộ 5 hệ sinh thái:
    /// Jungle (Rừng), Beach (Biển), Frozen (Băng), Halloween (Nghĩa trang), Hell (Địa ngục).
    /// </summary>
    public static class EnemyVisuals
    {
        private static readonly Dictionary<EnemyType, Sprite> _cachedSprites = new Dictionary<EnemyType, Sprite>();

        public static Sprite GetSprite(EnemyType type)
        {
            if (_cachedSprites.TryGetValue(type, out var existing) && existing != null)
            {
                return existing;
            }

            Sprite created = CreateThemedSprite(type);
            _cachedSprites[type] = created;
            return created;
        }

        private static Sprite CreateThemedSprite(EnemyType type)
        {
            int w = 32, h = 32;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color clear = Color.clear;
            Color[] pixels = new Color[w * h];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = clear;

            switch (type)
            {
                // =========================================================================
                // 1. JUNGLE THEME (Rừng Rậm Nguyên Sinh)
                // =========================================================================
                case EnemyType.JUNGLE_GOLEM:
                {
                    // Người đá rừng xanh (Jungle Rock Golem): Khối đá tảng rêu phong, mắt ngọc lục bảo
                    Color stoneDark = new Color(0.28f, 0.30f, 0.26f);
                    Color stoneMid = new Color(0.42f, 0.45f, 0.39f);
                    Color stoneLight = new Color(0.55f, 0.58f, 0.52f);
                    Color mossGreen = new Color(0.22f, 0.75f, 0.28f);
                    Color emeraldEye = new Color(0.15f, 0.98f, 0.45f);

                    // Thân đá vững chắc (Torso)
                    FillRect(pixels, w, 8, 8, 16, 14, stoneDark);
                    FillRect(pixels, w, 10, 10, 12, 10, stoneMid);
                    FillRect(pixels, w, 12, 12, 8, 6, stoneLight);

                    // Chân đá tảng (Legs)
                    FillRect(pixels, w, 8, 2, 6, 6, stoneDark);
                    FillRect(pixels, w, 18, 2, 6, 6, stoneDark);

                    // Cánh tay đá gồ ghề (Heavy stone arms & fists)
                    FillRect(pixels, w, 4, 8, 4, 10, stoneMid);
                    FillRect(pixels, w, 24, 8, 4, 10, stoneMid);

                    // Đầu đá tảng (Head)
                    FillRect(pixels, w, 11, 21, 10, 8, stoneMid);
                    FillRect(pixels, w, 13, 23, 6, 5, stoneLight);

                    // Mắt ngọc lục bảo phát sáng rực rỡ (Glowing emerald eyes)
                    pixels[24 * w + 13] = emeraldEye; pixels[24 * w + 14] = Color.white;
                    pixels[24 * w + 17] = emeraldEye; pixels[24 * w + 18] = Color.white;

                    // Mảng rêu xanh rừng rậm phủ trên vai và đỉnh đầu (Jungle moss patches)
                    FillRect(pixels, w, 10, 28, 12, 3, mossGreen);
                    FillRect(pixels, w, 5, 17, 3, 2, mossGreen);
                    FillRect(pixels, w, 24, 17, 3, 2, mossGreen);
                    FillRect(pixels, w, 11, 15, 4, 2, mossGreen);
                    break;
                }

                case EnemyType.JUNGLE_TRIBESMAN:
                {
                    // Thổ dân phi lao rừng xanh: Da rám nắng, khố lá, lông chim thổ dân, giáo tre
                    Color skin = new Color(0.68f, 0.42f, 0.25f);
                    Color warpaint = Color.white;
                    Color feather = new Color(0.15f, 0.75f, 0.35f);
                    Color spearWood = new Color(0.45f, 0.28f, 0.12f);
                    Color spearTip = new Color(0.85f, 0.85f, 0.90f);
                    Color loincloth = new Color(0.20f, 0.55f, 0.18f);

                    // Thân mình & Chân
                    FillRect(pixels, w, 11, 4, 10, 14, skin);
                    FillRect(pixels, w, 11, 4, 10, 4, loincloth);

                    // Đầu & Lông vũ thổ dân
                    FillCircle(pixels, w, 16, 21, 5, skin);
                    pixels[22 * w + 14] = warpaint; pixels[22 * w + 18] = warpaint; // Vạch vẽ mặt
                    pixels[20 * w + 15] = Color.black; pixels[20 * w + 17] = Color.black; // Mắt
                    // Lông chim trên đỉnh đầu
                    FillRect(pixels, w, 15, 26, 3, 5, feather);
                    pixels[31 * w + 16] = Color.red;

                    // Ngọn giáo tre cầm trên tay
                    FillRect(pixels, w, 24, 2, 2, 26, spearWood);
                    FillRect(pixels, w, 23, 27, 4, 4, spearTip);
                    pixels[31 * w + 24] = spearTip;
                    break;
                }

                case EnemyType.DIRE_WOLF:
                {
                    // Sói rừng hoang dã: Lông xám pha rêu xanh, tai vểnh, mắt đỏ săn mồi
                    Color furDark = new Color(0.35f, 0.38f, 0.32f);
                    Color furLight = new Color(0.55f, 0.58f, 0.50f);
                    Color eyeRed = new Color(0.95f, 0.15f, 0.15f);
                    Color teeth = Color.white;

                    // Thân sói 4 chân
                    FillRect(pixels, w, 7, 7, 18, 11, furDark);
                    FillRect(pixels, w, 9, 9, 14, 7, furLight);

                    // 4 Chân
                    FillRect(pixels, w, 7, 2, 3, 6, furDark);
                    FillRect(pixels, w, 22, 2, 3, 6, furDark);

                    // Đầu & Mõm sói
                    FillRect(pixels, w, 21, 12, 9, 8, furDark);
                    FillRect(pixels, w, 27, 11, 4, 4, furLight);
                    pixels[16 * w + 26] = eyeRed; // Mắt đỏ
                    pixels[11 * w + 28] = teeth;  // Răng nanh

                    // Tai sói vểnh
                    FillRect(pixels, w, 22, 20, 2, 4, furDark);
                    FillRect(pixels, w, 25, 20, 2, 4, furDark);
                    // Đuôi xù
                    FillRect(pixels, w, 4, 13, 4, 6, furLight);
                    break;
                }

                case EnemyType.TOXIC_LIZARD:
                {
                    // Kỳ giông gai độc: Xanh lá chuối neon, sống lưng gai độc vàng, mắt vàng
                    Color bodyGreen = new Color(0.18f, 0.82f, 0.28f);
                    Color belly = new Color(0.75f, 0.95f, 0.35f);
                    Color dorsalSpine = new Color(0.98f, 0.85f, 0.10f);
                    Color eyeYellow = new Color(1.0f, 0.90f, 0.10f);

                    // Thân kỳ giông bò thấp
                    FillRect(pixels, w, 6, 6, 20, 9, bodyGreen);
                    FillRect(pixels, w, 8, 7, 16, 4, belly);

                    // Gai độc nhọn trên sống lưng
                    for (int x = 8; x <= 22; x += 3)
                    {
                        pixels[15 * w + x] = dorsalSpine;
                        pixels[16 * w + x] = dorsalSpine;
                    }

                    // Đầu kỳ giông
                    FillRect(pixels, w, 22, 9, 8, 7, bodyGreen);
                    pixels[13 * w + 26] = eyeYellow;
                    pixels[13 * w + 27] = Color.black; // Con ngươi

                    // Đuôi dài uốn cong
                    FillRect(pixels, w, 2, 10, 5, 4, bodyGreen);
                    pixels[14 * w + 2] = dorsalSpine;
                    break;
                }

                // =========================================================================
                // 2. BEACH THEME (Bờ Biển Hải Tặc)
                // =========================================================================
                case EnemyType.PIRATE_SAILOR:
                {
                    // Thủy thủ hải tặc: Khăn trùm đầu đỏ, áo sọc xanh trắng, tay móc sắt
                    Color skin = new Color(0.85f, 0.65f, 0.50f);
                    Color bandana = new Color(0.85f, 0.15f, 0.20f);
                    Color shirtBlue = new Color(0.15f, 0.45f, 0.85f);
                    Color shirtWhite = Color.white;
                    Color hookMetal = new Color(0.75f, 0.80f, 0.88f);
                    Color pants = new Color(0.35f, 0.25f, 0.18f);

                    // Quần & Chân
                    FillRect(pixels, w, 11, 3, 10, 8, pants);

                    // Áo sọc hải tặc
                    FillRect(pixels, w, 10, 11, 12, 9, shirtBlue);
                    FillRect(pixels, w, 10, 13, 12, 2, shirtWhite);
                    FillRect(pixels, w, 10, 17, 12, 2, shirtWhite);

                    // Đầu & Bịt mắt hải tặc
                    FillCircle(pixels, w, 16, 23, 4, skin);
                    FillRect(pixels, w, 12, 25, 8, 4, bandana);
                    pixels[23 * w + 14] = Color.black; // Mắt chột
                    pixels[23 * w + 18] = Color.white; // Mắt còn lại

                    // Tay phải mang MÓC SẮT
                    FillRect(pixels, w, 22, 8, 3, 6, hookMetal);
                    pixels[7 * w + 23] = hookMetal;
                    pixels[7 * w + 24] = hookMetal;
                    pixels[8 * w + 25] = hookMetal;
                    break;
                }

                case EnemyType.ARMORED_CRAB:
                {
                    // Cua bọc thép càng gai: Mai cua sắt xanh đậm, 2 càng gai lớn đỏ cam
                    Color shellSteel = new Color(0.25f, 0.35f, 0.50f);
                    Color shellEdge = new Color(0.45f, 0.60f, 0.80f);
                    Color clawOrange = new Color(0.95f, 0.40f, 0.15f);
                    Color eyeBlack = Color.black;

                    // Mai cua bát giác
                    FillCircle(pixels, w, 16, 13, 8, shellSteel);
                    DrawCircleOutline(pixels, w, 16, 13, 8, shellEdge);

                    // Mắt ốc nhô lên
                    pixels[22 * w + 14] = Color.white; pixels[23 * w + 14] = eyeBlack;
                    pixels[22 * w + 18] = Color.white; pixels[23 * w + 18] = eyeBlack;

                    // Càng trái & Càng phải to lớn
                    FillCircle(pixels, w, 6, 17, 4, clawOrange);
                    FillCircle(pixels, w, 26, 17, 4, clawOrange);
                    pixels[21 * w + 5] = Color.white; // Đầu gai càng
                    pixels[21 * w + 27] = Color.white;

                    // Chân cua bò
                    for (int x = 9; x <= 23; x += 4)
                    {
                        pixels[4 * w + x] = shellEdge;
                        pixels[3 * w + x] = shellEdge;
                    }
                    break;
                }

                case EnemyType.POISON_PUFFERFISH:
                {
                    // Cá nóc biển: Tròn xoe màu vàng chanh, gai nhọn độc tím neon, mắt to
                    Color fishYellow = new Color(0.95f, 0.82f, 0.18f);
                    Color belly = new Color(0.98f, 0.95f, 0.70f);
                    Color spinePurple = new Color(0.75f, 0.20f, 0.85f);

                    // Thân tròn căng phồng
                    FillCircle(pixels, w, 16, 16, 9, fishYellow);
                    FillCircle(pixels, w, 16, 13, 6, belly);

                    // Gai nhọn nhô 4 phía
                    int[] spineCoords = { 7, 16, 25, 16, 16, 7, 16, 25, 10, 10, 22, 10, 10, 22, 22, 22 };
                    for (int i = 0; i < spineCoords.Length; i += 2)
                    {
                        pixels[spineCoords[i + 1] * w + spineCoords[i]] = spinePurple;
                    }

                    // Mắt to tròn biển cả
                    FillCircle(pixels, w, 20, 18, 2, Color.white);
                    pixels[18 * w + 21] = Color.black;
                    // Đuôi bơi
                    FillRect(pixels, w, 4, 14, 3, 5, fishYellow);
                    break;
                }

                // =========================================================================
                // 3. FROZEN THEME (Vùng Băng Tuyết Vĩnh Cửu)
                // =========================================================================
                case EnemyType.SNOW_APE:
                {
                    // Người tuyết băng (Snow Ape / Yeti): Lông tuyết trắng muốt, mặt xanh băng, cơ bắp tuyết
                    Color furWhite = new Color(0.92f, 0.96f, 1.0f);
                    Color furShadow = new Color(0.70f, 0.82f, 0.95f);
                    Color iceCyan = new Color(0.20f, 0.85f, 0.98f);
                    Color eyes = new Color(0.10f, 0.25f, 0.55f);

                    // Thân hình hộ pháp tuyết
                    FillRect(pixels, w, 9, 6, 14, 16, furWhite);
                    FillRect(pixels, w, 9, 4, 14, 3, furShadow);

                    // Khuôn mặt băng xanh
                    FillRect(pixels, w, 12, 18, 8, 6, iceCyan);
                    pixels[20 * w + 14] = eyes; pixels[20 * w + 18] = eyes;

                    // Tay to cầm khối băng
                    FillRect(pixels, w, 4, 10, 5, 10, furWhite);
                    FillRect(pixels, w, 23, 10, 5, 10, furWhite);
                    FillRect(pixels, w, 24, 7, 4, 4, iceCyan); // Khối băng trên tay
                    break;
                }

                case EnemyType.FROST_WOLF:
                {
                    // Sói băng tuyết trắng: Bộ lông trắng tuyết, viền sương lạnh xanh ngọc, mắt xanh băng
                    Color furSnow = new Color(0.95f, 0.98f, 1.0f);
                    Color auraCyan = new Color(0.40f, 0.90f, 1.0f);
                    Color eyeIce = new Color(0.0f, 0.95f, 1.0f);

                    // Thân sói tuyết
                    FillRect(pixels, w, 7, 7, 18, 11, furSnow);
                    FillRect(pixels, w, 9, 9, 14, 7, auraCyan);

                    // Chân tuyết
                    FillRect(pixels, w, 7, 2, 3, 6, furSnow);
                    FillRect(pixels, w, 22, 2, 3, 6, furSnow);

                    // Đầu & Mắt băng lấp lánh
                    FillRect(pixels, w, 21, 12, 9, 8, furSnow);
                    pixels[16 * w + 26] = eyeIce;

                    // Bờm băng giá trên lưng
                    for (int x = 10; x <= 20; x += 2) pixels[19 * w + x] = auraCyan;
                    break;
                }

                case EnemyType.CRYSTAL_BEETLE:
                {
                    // Bọ tinh thể băng: Mai thạch anh băng đa giác phản chiếu kim cương
                    Color crystalDark = new Color(0.15f, 0.55f, 0.85f);
                    Color crystalMid = new Color(0.40f, 0.80f, 1.0f);
                    Color crystalHi = new Color(0.85f, 0.96f, 1.0f);

                    FillCircle(pixels, w, 16, 15, 8, crystalDark);
                    FillRect(pixels, w, 12, 11, 8, 8, crystalMid);
                    // Vệt phản quang kim cương
                    pixels[19 * w + 14] = crystalHi; pixels[19 * w + 15] = crystalHi;
                    pixels[18 * w + 18] = crystalHi;

                    // Sừng gai băng nhọn phía trước
                    FillRect(pixels, w, 15, 23, 2, 6, crystalHi);
                    pixels[29 * w + 15] = Color.white;
                    break;
                }

                // =========================================================================
                // 4. HALLOWEEN THEME (Nghĩa Trang Halloween)
                // =========================================================================
                case EnemyType.PUMPKIN_HEAD:
                {
                    // Quái đầu bí ngô: Quả bí ngô cam sọc, mắt và nụ cười tam giác rực lửa ma
                    Color pumpkinOrange = new Color(0.95f, 0.45f, 0.08f);
                    Color pumpkinDark = new Color(0.75f, 0.30f, 0.05f);
                    Color fireYellow = new Color(1.0f, 0.95f, 0.20f);
                    Color stemGreen = new Color(0.25f, 0.65f, 0.20f);

                    // Đầu bí ngô tròn múi
                    FillCircle(pixels, w, 16, 16, 10, pumpkinOrange);
                    for (int y = 7; y <= 25; y++)
                    {
                        pixels[y * w + 12] = pumpkinDark;
                        pixels[y * w + 20] = pumpkinDark;
                    }

                    // Cuống bí ngô trên đỉnh
                    FillRect(pixels, w, 15, 26, 3, 4, stemGreen);

                    // Mắt tam giác phát sáng lửa vàng
                    pixels[18 * w + 12] = fireYellow; pixels[19 * w + 13] = fireYellow;
                    pixels[18 * w + 20] = fireYellow; pixels[19 * w + 19] = fireYellow;

                    // Miệng cười nhe răng cưa bí ngô rực lửa
                    for (int x = 11; x <= 21; x++)
                    {
                        if (x % 2 == 1) pixels[13 * w + x] = fireYellow;
                        else pixels[14 * w + x] = fireYellow;
                    }
                    break;
                }

                case EnemyType.SKELETON_WARRIOR:
                {
                    // Kỵ sĩ xương nghĩa địa: Xương trắng ngà, áo giáp sắt gỉ sứt mẻ, khiên rách
                    Color boneWhite = new Color(0.90f, 0.88f, 0.82f);
                    Color boneDark = new Color(0.60f, 0.58f, 0.52f);
                    Color eyeSocket = Color.black;
                    Color rustArmor = new Color(0.45f, 0.35f, 0.30f);

                    // Xương sườn & Thân giáp rỉ
                    FillRect(pixels, w, 11, 6, 10, 11, rustArmor);
                    FillRect(pixels, w, 12, 8, 8, 2, boneWhite);
                    FillRect(pixels, w, 12, 12, 8, 2, boneWhite);

                    // Đầu lâu xương
                    FillCircle(pixels, w, 16, 22, 5, boneWhite);
                    pixels[22 * w + 14] = eyeSocket; pixels[22 * w + 18] = eyeSocket; // Hốc mắt đen
                    pixels[18 * w + 15] = boneDark; pixels[18 * w + 17] = boneDark;   // Răng xương

                    // Thanh kiếm gỉ bên tay
                    FillRect(pixels, w, 24, 6, 2, 18, boneDark);
                    pixels[24 * w + 24] = Color.white;
                    break;
                }

                case EnemyType.SHADOW_SPECTER:
                {
                    // Hồn ma bóng tối: Thân khói tím u linh lơ lửng, mắt xanh ma trơi
                    Color ghostPurple = new Color(0.45f, 0.18f, 0.75f, 0.88f);
                    Color ghostGlow = new Color(0.70f, 0.35f, 0.95f, 0.95f);
                    Color eyeSoul = new Color(0.10f, 0.98f, 0.85f);

                    FillCircle(pixels, w, 16, 18, 8, ghostPurple);
                    FillCircle(pixels, w, 16, 18, 5, ghostGlow);

                    // Đuôi khói u linh uốn lượn
                    for (int y = 4; y <= 11; y++)
                    {
                        int shift = (int)(Mathf.Sin(y * 0.8f) * 3f);
                        pixels[y * w + (16 + shift)] = ghostPurple;
                        pixels[y * w + (15 + shift)] = ghostGlow;
                    }

                    // Đôi mắt ma trơi xanh lơ
                    pixels[20 * w + 14] = eyeSoul; pixels[20 * w + 18] = eyeSoul;
                    break;
                }

                // =========================================================================
                // 5. HELL THEME (Vương Quốc Địa Ngục)
                // =========================================================================
                case EnemyType.HELL_IMP:
                {
                    // Quỷ lửa địa ngục: Da đỏ rực, sừng đen cong, cánh dơi, cầm đinh ba lửa
                    Color impRed = new Color(0.85f, 0.15f, 0.15f);
                    Color hornBlack = new Color(0.15f, 0.12f, 0.15f);
                    Color yellowEye = new Color(1.0f, 0.90f, 0.10f);
                    Color tridentGold = new Color(0.98f, 0.65f, 0.10f);

                    // Thân quỷ đỏ
                    FillRect(pixels, w, 11, 6, 10, 11, impRed);
                    FillCircle(pixels, w, 16, 20, 5, impRed);
                    pixels[20 * w + 14] = yellowEye; pixels[20 * w + 18] = yellowEye;

                    // 2 Chiếc sừng quỷ nhọn trên đầu
                    pixels[25 * w + 12] = hornBlack; pixels[26 * w + 11] = hornBlack;
                    pixels[25 * w + 20] = hornBlack; pixels[26 * w + 21] = hornBlack;

                    // Cây Đinh Ba Hỏa Ngục (Trident)
                    FillRect(pixels, w, 24, 4, 2, 20, tridentGold);
                    FillRect(pixels, w, 22, 24, 6, 2, tridentGold);
                    pixels[26 * w + 22] = Color.red; pixels[26 * w + 24] = Color.red; pixels[26 * w + 26] = Color.red;
                    break;
                }

                case EnemyType.MAGMA_SLIME:
                {
                    // Khối dung nham sống: Thân nham thạch bán lỏng màu cam đỏ nứt nẻ
                    Color magmaCore = new Color(1.0f, 0.65f, 0.10f);
                    Color magmaCrust = new Color(0.35f, 0.12f, 0.08f);
                    Color fireYellow = new Color(1.0f, 0.95f, 0.30f);

                    FillCircle(pixels, w, 16, 14, 9, magmaCrust);
                    FillCircle(pixels, w, 16, 13, 6, magmaCore);

                    // Vết nứt dung nham phát sáng vàng rực
                    pixels[16 * w + 12] = fireYellow; pixels[17 * w + 13] = fireYellow;
                    pixels[15 * w + 17] = fireYellow; pixels[14 * w + 18] = fireYellow;
                    pixels[11 * w + 15] = fireYellow;
                    break;
                }

                case EnemyType.FIRE_BEETLE:
                {
                    // Bọ cánh cứng hỏa ngục: Vỏ đen mun đốm lửa magma, sừng tê giác dung nham
                    Color charredBlack = new Color(0.18f, 0.12f, 0.14f);
                    Color magmaFire = new Color(0.98f, 0.35f, 0.05f);
                    Color fireHorn = new Color(1.0f, 0.75f, 0.10f);

                    FillCircle(pixels, w, 16, 14, 8, charredBlack);
                    FillRect(pixels, w, 13, 11, 6, 6, magmaFire);

                    // Sừng lửa tê giác nhọn
                    FillRect(pixels, w, 15, 22, 2, 7, fireHorn);
                    pixels[29 * w + 15] = Color.white;
                    break;
                }

                case EnemyType.BARRICADE_GOLEM:
                {
                    // Golem Nham Thạch Núi Lửa (Volcanic Magma Golem): Đá bazan đen nứt nẻ, lõi dung nham sôi sục
                    Color basaltDark = new Color(0.20f, 0.14f, 0.16f);
                    Color basaltMid = new Color(0.32f, 0.22f, 0.24f);
                    Color magmaOrange = new Color(1.0f, 0.45f, 0.10f);
                    Color magmaYellow = new Color(1.0f, 0.88f, 0.25f);
                    Color emberGlow = new Color(0.98f, 0.25f, 0.05f);

                    // Thân đá bazan vững chắc (Torso)
                    FillRect(pixels, w, 8, 8, 16, 14, basaltDark);
                    FillRect(pixels, w, 10, 10, 12, 10, basaltMid);

                    // Chân đá nham thạch (Legs)
                    FillRect(pixels, w, 8, 2, 6, 6, basaltDark);
                    FillRect(pixels, w, 18, 2, 6, 6, basaltDark);

                    // Cánh tay đá nham thạch khổng lồ (Heavy magma arms)
                    FillRect(pixels, w, 4, 8, 4, 11, basaltDark);
                    FillRect(pixels, w, 24, 8, 4, 11, basaltDark);

                    // Đầu tảng đá nham thạch (Head)
                    FillRect(pixels, w, 11, 21, 10, 8, basaltMid);

                    // Mắt dung nham rực cháy (Burning magma eyes)
                    pixels[24 * w + 13] = magmaYellow; pixels[24 * w + 14] = Color.white;
                    pixels[24 * w + 17] = magmaYellow; pixels[24 * w + 18] = Color.white;

                    // Các khe nứt dung nham nóng chảy trên thân và ngực (Lava fissures)
                    FillRect(pixels, w, 12, 13, 8, 2, magmaOrange);
                    FillRect(pixels, w, 14, 11, 4, 6, magmaYellow);
                    pixels[16 * w + 13] = emberGlow; pixels[16 * w + 18] = emberGlow;
                    pixels[27 * w + 15] = magmaOrange; pixels[28 * w + 16] = magmaYellow;
                    pixels[12 * w + 5] = magmaOrange; pixels[12 * w + 26] = magmaOrange;
                    break;
                }

                default:
                {
                    FillCircle(pixels, w, 16, 16, 7, Color.red);
                    break;
                }
            }

            InfiniteDungeon.Core.PixelArtWorldVisuals.OutlinePixels(pixels, w, h);
            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
        }

        private static void FillRect(Color[] pixels, int texW, int x, int y, int rw, int rh, Color c)
        {
            for (int dy = 0; dy < rh; dy++)
            {
                int py = y + dy;
                if (py < 0 || py >= 32) continue;
                for (int dx = 0; dx < rw; dx++)
                {
                    int px = x + dx;
                    if (px < 0 || px >= texW) continue;
                    pixels[py * texW + px] = c;
                }
            }
        }

        private static void FillCircle(Color[] pixels, int texW, int cx, int cy, int radius, Color c)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                int py = cy + dy;
                if (py < 0 || py >= 32) continue;
                for (int dx = -radius; dx <= radius; dx++)
                {
                    int px = cx + dx;
                    if (px < 0 || px >= texW) continue;
                    if (dx * dx + dy * dy <= radius * radius)
                    {
                        pixels[py * texW + px] = c;
                    }
                }
            }
        }

        private static void DrawCircleOutline(Color[] pixels, int texW, int cx, int cy, int radius, Color c)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                int py = cy + dy;
                if (py < 0 || py >= 32) continue;
                for (int dx = -radius; dx <= radius; dx++)
                {
                    int px = cx + dx;
                    if (px < 0 || px >= texW) continue;
                    int d2 = dx * dx + dy * dy;
                    if (d2 <= radius * radius && d2 >= (radius - 1) * (radius - 1))
                    {
                        pixels[py * texW + px] = c;
                    }
                }
            }
        }
    }
}
