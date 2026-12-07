using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.UI
{
    /// <summary>
    /// Sinh sprite trang bị mặc trực tiếp lên nhân vật (32x32 khớp 1:1 với PlayerController2D & HeroAvatar).
    /// Từng món bám sát tên vật phẩm và có hiệu ứng viền/hào quang nâng cấp theo Rarity.
    /// </summary>
    public static class WearableGearArt
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        private static Sprite _rarityGlowSprite;

        public static Sprite GetWearableSprite(string templateId, string itemName, EquipmentSlot slot, Rarity rarity)
        {
            string id = (templateId ?? "").ToLowerInvariant();
            string nm = (itemName ?? "").ToLowerInvariant();
            string cacheKey = $"{slot}_{id}_{rarity}";
            if (Cache.TryGetValue(cacheKey, out var cached) && cached != null) return cached;

            var tex = MakeTex(32, 32);
            string full = id + " " + nm;

            switch (slot)
            {
                case EquipmentSlot.HEAD:
                    DrawHead(tex, full, rarity);
                    break;
                case EquipmentSlot.CHEST:
                    DrawChest(tex, full, rarity);
                    break;
                case EquipmentSlot.BOOTS:
                    DrawBoots(tex, full, rarity);
                    break;
                case EquipmentSlot.ACCESSORY:
                    DrawRingAura(tex, full, rarity);
                    break;
            }

            ApplyRaritySparkle(tex, slot, rarity);
            tex.Apply();

            var sp = Sprite.Create(tex, new Rect(0, 0, 32, 32), new Vector2(0.5f, 0.5f), 16f);
            sp.name = cacheKey;
            Cache[cacheKey] = sp;
            return sp;
        }

        public static Sprite GetRarityGlowSprite()
        {
            if (_rarityGlowSprite != null) return _rarityGlowSprite;
            int s = 24;
            var t = MakeTex(s, s);
            float c = (s - 1) * 0.5f;
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / c;
                    float a = Mathf.Clamp01(1f - d);
                    t.SetPixel(x, y, new Color(1f, 1f, 1f, a * a * 0.55f));
                }
            t.Apply();
            _rarityGlowSprite = Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 16f);
            return _rarityGlowSprite;
        }

        public static Color GetRarityAccent(Rarity r)
        {
            switch (r)
            {
                case Rarity.UNCOMMON:  return Hex(0x4ADE80);
                case Rarity.RARE:      return Hex(0x38BDF8);
                case Rarity.EPIC:      return Hex(0xC084FC);
                case Rarity.LEGENDARY: return Hex(0xFACC15);
                default:               return Hex(0xCBD5E1);
            }
        }

        // =====================================================================
        // MŨ / NÓN / KÍNH / VƯƠNG MIỆN (đội vừa khít vùng đầu y=21..29, x=10..21)
        // =====================================================================
        private static void DrawHead(Texture2D t, string k, Rarity r)
        {
            Color rim = GetRarityAccent(r);
            Color outl = Hex(0x111827);

            // 1. Kính bảo hộ / Kính tương lai (ngang mắt y=20..22)
            if (k.Contains("glass") || k.Contains("goggle") || k.Contains("kính"))
            {
                bool isCyber = k.Contains("future") || k.Contains("tương lai");
                Color frame = isCyber ? Hex(0x334155) : Hex(0x78350F);
                Color lens = isCyber ? Hex(0x22D3EE) : Hex(0xF59E0B);
                Color glare = Color.white;
                FillRect(t, 10, 20, 21, 22, frame);
                FillRect(t, 11, 20, 14, 21, lens);
                FillRect(t, 17, 20, 20, 21, lens);
                t.SetPixel(12, 21, glare); t.SetPixel(18, 21, glare);
                HLine(t, 15, 16, 21, r >= Rarity.RARE ? rim : Hex(0x94A3B8));
                return;
            }

            // 2. Vương miện (Vua Băng, Công Chúa Lửa, Pha Lê, Ác Quỷ)
            if (k.Contains("crown") || k.Contains("tiara") || k.Contains("vương miện"))
            {
                Color body = Hex(0xF59E0B), hi = Hex(0xFEF08A), gem = Hex(0xEF4444);
                if (k.Contains("ice") || k.Contains("băng") || k.Contains("crystal") || k.Contains("pha lê"))
                {
                    body = Hex(0x0284C7); hi = Hex(0xBAE6FD); gem = Hex(0x38BDF8);
                }
                else if (k.Contains("demon") || k.Contains("ác quỷ"))
                {
                    body = Hex(0x7F1D1D); hi = Hex(0xF87171); gem = Hex(0xFACC15);
                }
                else if (k.Contains("flame") || k.Contains("lửa"))
                {
                    body = Hex(0xEA580C); hi = Hex(0xFDE047); gem = Hex(0xF43F5E);
                }

                // Đai vương miện trên trán (y=24..25) + 3 chóp (y=26..28)
                HLine(t, 11, 20, 24, outl);
                HLine(t, 11, 20, 25, body);
                HLine(t, 12, 19, 26, hi);
                FillRect(t, 11, 26, 12, 28, body); t.SetPixel(11, 28, hi);
                FillRect(t, 15, 26, 16, 29, body); t.SetPixel(15, 29, hi);
                FillRect(t, 19, 26, 20, 28, body); t.SetPixel(20, 28, hi);
                t.SetPixel(15, 25, gem); t.SetPixel(16, 25, gem);
                if (r >= Rarity.EPIC) { t.SetPixel(12, 25, rim); t.SetPixel(19, 25, rim); }
                return;
            }

            // 3. Mũ rơm Marceline (vành rộng che nắng)
            if (k.Contains("marceline") || k.Contains("sun_hat") || k.Contains("mũ rơm"))
            {
                Color straw = Hex(0xD97706), strawHi = Hex(0xFCD34D), ribbon = Hex(0x7F1D1D);
                HLine(t, 7, 24, 24, outl);
                HLine(t, 8, 23, 25, straw);
                FillRect(t, 11, 26, 20, 28, strawHi);
                HLine(t, 11, 20, 26, ribbon);
                return;
            }

            // 4. Mũ trùm vải / Sát thủ / Bóng ma (ôm đỉnh & 2 bên đầu, chừa mặt & mắt)
            if (k.Contains("hood") || k.Contains("cowl") || k.Contains("trùm") || k.Contains("bóng ma"))
            {
                Color main = Hex(0x475569), hi = Hex(0x94A3B8), dk = Hex(0x1E293B);
                if (k.Contains("assassin") || k.Contains("sát thủ"))
                {
                    main = Hex(0x312E81); hi = Hex(0x6366F1); dk = Hex(0x0F172A);
                }
                else if (k.Contains("shadow") || k.Contains("bóng ma"))
                {
                    main = Hex(0x4C1D95); hi = Hex(0xA855F7); dk = Hex(0x1E1B4B);
                }
                else if (k.Contains("cloth") || k.Contains("vải"))
                {
                    main = Hex(0x78350F); hi = Hex(0xB45309); dk = Hex(0x451A03);
                }
                // Đỉnh mũ y=24..28, hai bên má x=10..11 và x=20..21 (KHÔNG che mắt x=12..19, y=19..23!)
                FillRect(t, 10, 24, 21, 27, main);
                HLine(t, 11, 20, 28, hi);
                HLine(t, 11, 20, 24, dk);
                FillRect(t, 10, 19, 11, 24, dk);
                FillRect(t, 20, 19, 21, 24, dk);
                if (r >= Rarity.RARE) HLine(t, 12, 19, 25, rim);
                return;
            }

            // 5. Mũ giáp sắt / Hiệp sĩ / Chiến binh (mặc định cho Helmet)
            Color metal = Hex(0x64748B), metalHi = Hex(0xCBD5E1), metalDk = Hex(0x334155);
            Color crest = (r >= Rarity.EPIC) ? rim : Hex(0xEF4444);
            // Đỉnh mũ bo gọn trên đầu (y=24..28), má sắt 2 bên (x=10..11, 20..21), chừa khe mắt sáng!
            FillRect(t, 10, 24, 21, 27, metal);
            HLine(t, 11, 20, 28, metalHi);
            HLine(t, 10, 21, 24, metalDk);
            FillRect(t, 10, 19, 11, 24, metal);
            FillRect(t, 20, 19, 21, 24, metal);
            // Sống mũi mỏng giữa 2 mắt (không che mắt!)
            VLine(t, 15, 22, 24, metalHi);
            VLine(t, 16, 22, 24, metalDk);
            // Sừng hoặc chỏm lông hiệp sĩ tùy tên
            if (k.Contains("highland") || k.Contains("cao nguyên") || k.Contains("chiến binh"))
            {
                t.SetPixel(9, 26, metalHi); t.SetPixel(8, 27, metalHi); t.SetPixel(8, 28, Color.white);
                t.SetPixel(22, 26, metalHi); t.SetPixel(23, 27, metalHi); t.SetPixel(23, 28, Color.white);
            }
            else
            {
                // Chỏm lông hiệp sĩ trên đỉnh
                FillRect(t, 14, 28, 17, 30, crest);
                HLine(t, 14, 17, 30, Color.white);
            }
            if (r >= Rarity.RARE) HLine(t, 11, 20, 26, rim);
        }

        // =====================================================================
        // GIÁP THÂN (ôm gọn thân x=10..21, y=9..16 + cầu vai x=8..10 & 21..23)
        // =====================================================================
        private static void DrawChest(Texture2D t, string k, Rarity r)
        {
            Color rim = GetRarityAccent(r);
            Color main = Hex(0x64748B), hi = Hex(0xCBD5E1), dk = Hex(0x334155), belt = Hex(0x92400E);

            if (k.Contains("leather") || k.Contains("da") || k.Contains("dexterity"))
            {
                main = Hex(0x92400E); hi = Hex(0xD97706); dk = Hex(0x451A03); belt = Hex(0xF59E0B);
            }
            else if (k.Contains("scarab") || k.Contains("carapace") || k.Contains("gai"))
            {
                main = Hex(0x15803D); hi = Hex(0x4ADE80); dk = Hex(0x052E16); belt = Hex(0xA3E635);
            }
            else if (k.Contains("dragon") || k.Contains("rồng") || k.Contains("executioner") || k.Contains("đao phủ"))
            {
                main = Hex(0x991B1B); hi = Hex(0xEF4444); dk = Hex(0x450A0A); belt = Hex(0xF59E0B);
            }
            else if (k.Contains("golden") || k.Contains("hoàng kim") || k.Contains("paladin") || k.Contains("aegis") || k.Contains("thánh"))
            {
                main = Hex(0xD97706); hi = Hex(0xFEF08A); dk = Hex(0x78350F); belt = Hex(0x38BDF8);
            }
            else if (k.Contains("cloak") || k.Contains("phantom") || k.Contains("void") || k.Contains("hư không") || k.Contains("u hồn") || k.Contains("robe"))
            {
                main = Hex(0x4C1D95); hi = Hex(0xA855F7); dk = Hex(0x1E1B4B); belt = Hex(0xC084FC);
            }

            // Thân áo giáp (x=11..20, y=9..16)
            FillRect(t, 11, 9, 20, 16, main);
            HLine(t, 11, 20, 16, hi);
            HLine(t, 11, 20, 9, dk);
            // Cổ áo chữ V
            t.SetPixel(15, 16, Color.clear); t.SetPixel(16, 16, Color.clear);
            // Cầu vai gọn hai bên (x=8..10 và x=21..23, y=14..16)
            FillRect(t, 8, 14, 10, 16, main); HLine(t, 8, 10, 16, hi);
            FillRect(t, 21, 14, 23, 16, main); HLine(t, 21, 23, 16, hi);
            // Đai lưng & huy hiệu giữa ngực
            HLine(t, 11, 20, 10, belt);
            FillRect(t, 15, 12, 16, 14, r >= Rarity.RARE ? rim : hi);
            if (r >= Rarity.EPIC)
            {
                t.SetPixel(9, 15, rim);
                t.SetPixel(22, 15, rim);
            }
        }

        // =====================================================================
        // GIÀY / ỦNG (ôm gọn 2 chân x=11..14 & x=17..20, y=2..5)
        // =====================================================================
        private static void DrawBoots(Texture2D t, string k, Rarity r)
        {
            Color rim = GetRarityAccent(r);
            Color main = Hex(0x78350F), hi = Hex(0xD97706), sole = Hex(0x1F2937);

            if (k.Contains("iron") || k.Contains("mercury") || k.Contains("thiết") || k.Contains("winged"))
            {
                main = Hex(0x64748B); hi = Hex(0xE2E8F0); sole = Hex(0x1E293B);
            }
            else if (k.Contains("volcanic") || k.Contains("ember") || k.Contains("lửa") || k.Contains("berserker"))
            {
                main = Hex(0x991B1B); hi = Hex(0xFB923C); sole = Hex(0xFACC15);
            }
            else if (k.Contains("alchemist") || k.Contains("độc"))
            {
                main = Hex(0x15803D); hi = Hex(0x84CC16); sole = Hex(0x052E16);
            }
            else if (k.Contains("void") || k.Contains("hư không"))
            {
                main = Hex(0x581C87); hi = Hex(0xC084FC); sole = Hex(0x1E1B4B);
            }
            else if (k.Contains("sandal") || k.Contains("straw"))
            {
                main = Hex(0xCA8A04); hi = Hex(0xFDE047); sole = Hex(0x713F12);
            }

            // Giày trái (x=11..14, y=2..5) & giày phải (x=17..20, y=2..5)
            FillRect(t, 11, 3, 14, 5, main);
            HLine(t, 11, 14, 5, hi);
            HLine(t, 10, 14, 2, sole);

            FillRect(t, 17, 3, 20, 5, main);
            HLine(t, 17, 20, 5, hi);
            HLine(t, 17, 21, 2, sole);

            if (k.Contains("winged") || k.Contains("hayabusa") || k.Contains("tật phong") || r >= Rarity.EPIC)
            {
                Color wing = r >= Rarity.RARE ? rim : Color.white;
                t.SetPixel(10, 4, wing); t.SetPixel(9, 5, wing);
                t.SetPixel(21, 4, wing); t.SetPixel(22, 5, wing);
            }
        }

        // =====================================================================
        // HÀO QUANG NHẪN / BÙA DƯỚI CHÂN (y=1..4)
        // =====================================================================
        private static void DrawRingAura(Texture2D t, string k, Rarity r)
        {
            Color rim = GetRarityAccent(r);
            if (k.Contains("blood") || k.Contains("huyết") || k.Contains("corrupted")) rim = Hex(0xF43F5E);
            else if (k.Contains("serpent") || k.Contains("xà")) rim = Hex(0x22C55E);
            else if (k.Contains("lion") || k.Contains("sư tử") || k.Contains("angel")) rim = Hex(0xFACC15);

            for (int y = 0; y <= 6; y++)
            {
                for (int x = 6; x <= 25; x++)
                {
                    float dx = (x - 15.5f) / 9f;
                    float dy = (y - 3f) / 2.5f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d >= 0.72f && d <= 1.02f)
                        t.SetPixel(x, y, new Color(rim.r, rim.g, rim.b, 0.78f));
                }
            }
        }

        private static void ApplyRaritySparkle(Texture2D t, EquipmentSlot slot, Rarity r)
        {
            if (r < Rarity.EPIC) return;
            Color sp = r == Rarity.LEGENDARY ? Hex(0xFEF08A) : Hex(0xE9D5FF);
            if (slot == EquipmentSlot.HEAD)
            {
                t.SetPixel(9, 28, sp);
                if (r == Rarity.LEGENDARY) t.SetPixel(22, 28, sp);
            }
            else if (slot == EquipmentSlot.CHEST)
            {
                t.SetPixel(8, 17, sp);
                if (r == Rarity.LEGENDARY) t.SetPixel(23, 17, sp);
            }
            else if (slot == EquipmentSlot.BOOTS)
            {
                t.SetPixel(9, 3, sp);
                if (r == Rarity.LEGENDARY) t.SetPixel(22, 3, sp);
            }
        }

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
