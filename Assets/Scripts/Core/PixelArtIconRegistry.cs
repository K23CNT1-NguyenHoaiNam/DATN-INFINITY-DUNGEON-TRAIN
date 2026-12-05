using System.Collections.Generic;
using UnityEngine;

namespace InfiniteDungeon.Core
{
    /// <summary>
    /// Thư viện sinh và lưu đệm (cache) toàn bộ Sprite Pixel-Art 32x32 / 24x24 sắc nét
    /// theo phong cách Soul Knight / Soul Knight Prequel (FilterMode.Point + viền đen 1px + đổ bóng 3 sắc độ).
    /// Đảm bảo 100% Vũ khí, Trang bị, Túi đồ, Cổ ngữ, Thức ăn Pet, Nguyên liệu rèn và Icon UI
    /// đều có hình ảnh riêng biệt bám sát tên gọi và mô tả, đồng bộ 1:1 giữa Túi Đồ, Sàn Tàu, Lò Rèn, Cửa Hàng và Chiến Đấu.
    /// </summary>
    public static class PixelArtIconRegistry
    {
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>(160);
        private static readonly Color OutlineCol = new Color(0.07f, 0.09f, 0.14f, 1f);

        // =========================================================================
        // PUBLIC LOOKUP APIS (UNIFIED 1:1 ACROSS ALL GAME SYSTEMS)
        // =========================================================================

        public static Sprite GetWeaponSprite(string templateId, WeaponKind fallbackKind)
        {
            if (!string.IsNullOrEmpty(templateId))
            {
                if (templateId == "hunter_bow") templateId = "hunters_bow";

                // 1. Ưu tiên sprite .png chuyên biệt sẵn có đúng tên templateId trong Resources/Sprites
                var exactRes = Resources.Load<Sprite>($"Sprites/{templateId}");
                if (exactRes != null) return exactRes;

                // 2. Nếu có bản sk_ chính danh trùng khớp hoàn toàn (ví dụ death_scythe -> sk_death_scythe)
                if (templateId == "grim_scythe")
                {
                    var sc = Resources.Load<Sprite>("Sprites/sk_death_scythe");
                    if (sc != null) return sc;
                }

                // 3. Sinh Sprite Pixel-Art 32x32 độc bản bám sát tên & mô tả của từng vũ khí
                string key = "wpn_" + templateId;
                if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

                Sprite generated = GenerateWeaponSprite(templateId, fallbackKind);
                if (generated != null)
                {
                    _cache[key] = generated;
                    return generated;
                }
            }

            string fbKey = "wpn_kind_" + fallbackKind;
            if (_cache.TryGetValue(fbKey, out var fbSpr) && fbSpr != null) return fbSpr;
            var createdFb = GenerateWeaponFallback(fallbackKind);
            _cache[fbKey] = createdFb;
            return createdFb;
        }

        public static Sprite GetEquipmentSprite(string templateId, EquipmentSlot slot)
        {
            if (!string.IsNullOrEmpty(templateId))
            {
                // 1. Ưu tiên file .png chuyên biệt sẵn có đúng tên templateId
                var exactRes = Resources.Load<Sprite>($"Sprites/{templateId}");
                if (exactRes != null) return exactRes;

                // 2. Sinh Sprite Pixel-Art 32x32 độc bản bám sát tên & mô tả của từng món trang bị
                string key = "gear_" + templateId;
                if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

                Sprite generated = GenerateEquipmentSprite(templateId, slot);
                if (generated != null)
                {
                    _cache[key] = generated;
                    return generated;
                }
            }

            return GetSlotPlaceholderSprite(slot);
        }

        public static Sprite GetBagSprite(string bagId, Rarity rarity = Rarity.COMMON)
        {
            string id = string.IsNullOrEmpty(bagId) ? "linen_sack" : bagId;
            string key = "bag_" + id + "_" + rarity;
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            Sprite spr = GenerateBagSprite(id, rarity);
            _cache[key] = spr;
            return spr;
        }

        public static Sprite GetRuneSprite(RuneType runeType, string runeId = null)
        {
            string key = "rune_" + runeType;
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            Sprite spr = GenerateRuneSprite(runeType);
            _cache[key] = spr;
            return spr;
        }

        public static Sprite GetPetFoodSprite(string foodId)
        {
            string id = string.IsNullOrEmpty(foodId) ? "food_meat" : foodId;
            string key = "food_" + id;
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            Sprite spr = GeneratePetFoodSprite(id);
            _cache[key] = spr;
            return spr;
        }

        public static Sprite GetCraftMaterialSprite(string matId)
        {
            string id = string.IsNullOrEmpty(matId) ? "iron_scrap" : matId;
            string key = "mat_" + id;
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            Sprite spr = GenerateCraftMaterialSprite(id);
            _cache[key] = spr;
            return spr;
        }

        public static Sprite GetPetSprite(string petId)
        {
            if (!string.IsNullOrEmpty(petId))
            {
                var res = Resources.Load<Sprite>($"Sprites/{petId}");
                if (res != null) return res;
            }
            return Resources.Load<Sprite>("Sprites/companion_pet") ?? GetUIIcon("pet");
        }

        public static Sprite GetUIIcon(string iconName)
        {
            string key = "ui_" + iconName;
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            Sprite spr = GenerateUIIcon(iconName);
            _cache[key] = spr;
            return spr;
        }

        public static Sprite GetSlotPlaceholderSprite(EquipmentSlot slot)
        {
            switch (slot)
            {
                case EquipmentSlot.WEAPON:    return GetUIIcon("slot_weapon");
                case EquipmentSlot.HEAD:      return GetUIIcon("slot_head");
                case EquipmentSlot.CHEST:     return GetUIIcon("slot_chest");
                case EquipmentSlot.BOOTS:     return GetUIIcon("slot_boots");
                case EquipmentSlot.ACCESSORY: return GetUIIcon("slot_ring");
                case EquipmentSlot.BAG:       return GetUIIcon("slot_bag");
                default:                      return GetUIIcon("slot_chest");
            }
        }

        public static Sprite GetEntityGroundShadow()
        {
            const string key = "fx_entity_ground_shadow";
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            int w = 32, h = 16;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float nx = (x - 15.5f) / 13.5f;
                    float ny = (y - 7.5f) / 5.5f;
                    float d = nx * nx + ny * ny;
                    if (d <= 0.45f)
                        px[y * w + x] = new Color(0.02f, 0.03f, 0.06f, 0.52f);
                    else if (d <= 0.85f)
                        px[y * w + x] = new Color(0.02f, 0.03f, 0.06f, 0.34f);
                    else if (d <= 1.05f)
                        px[y * w + x] = new Color(0.02f, 0.03f, 0.06f, 0.16f);
                    else
                        px[y * w + x] = Color.clear;
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            var spr = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 24f);
            spr.name = key;
            _cache[key] = spr;
            return spr;
        }

        public static void AttachGroundShadow(Transform parent, float localY, float width)
        {
            if (parent == null) return;
            var existing = parent.Find("GroundShadow");
            GameObject go;
            if (existing != null) go = existing.gameObject;
            else
            {
                go = new GameObject("GroundShadow");
                go.transform.SetParent(parent, false);
                go.AddComponent<SpriteRenderer>();
            }
            go.transform.localPosition = new Vector3(0f, localY, 0f);
            go.transform.localScale = new Vector3(width, width * 0.9f, 1f);
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = GetEntityGroundShadow();
            sr.sortingOrder = 2;
        }

        public static Sprite GetSoftSlashArcSprite()
        {
            const string key = "fx_crescent_slash_arc";
            if (_cache.TryGetValue(key, out var cached) && cached != null) return cached;

            int s = 48;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            var px = new Color[s * s];
            Vector2 center = new Vector2(14f, 24f);
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    Vector2 d = new Vector2(x, y) - center;
                    float r = d.magnitude;
                    float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
                    float absA = Mathf.Abs(angle);
                    if (absA <= 68f)
                    {
                        float tAngle = 1f - (absA / 68f);
                        float outerR = 26f;
                        float innerR = Mathf.Lerp(23.5f, 16.5f, tAngle);
                        if (r <= outerR && r >= innerR)
                        {
                            float edge = (r - innerR) / Mathf.Max(0.5f, outerR - innerR);
                            float alpha = Mathf.Clamp01(tAngle * 1.25f) * (edge > 0.55f ? 1f : 0.72f);
                            Color col = edge > 0.68f ? Color.white : new Color(0.85f, 0.94f, 1f, alpha);
                            col.a = alpha;
                            px[y * s + x] = col;
                        }
                    }
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            var spr = Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.3f, 0.5f), 24f);
            spr.name = key;
            _cache[key] = spr;
            return spr;
        }

        // =========================================================================
        // 1. BESPOKE WEAPON PIXEL-ART GENERATOR (32x32, PPU = 24)
        // =========================================================================

        private static Sprite GenerateWeaponSprite(string id, WeaponKind kind)
        {
            var c = new PixCanvas(32, 32);

            switch (id)
            {
                case "silver_dagger":
                {
                    // Dao Ngắn Ám Sát: Lưỡi bạc uốn cong sắc lẹm, cán da đen, ngọc hồng ngọc ở chuôi
                    DrawDiagonalBlade(c, 10, 10, 24, 24, 2, Hex("#E2E8F0"), Hex("#94A3B8"), Color.white);
                    c.Line(8, 12, 12, 8, Hex("#475569")); // chắn tay mảnh
                    c.ThickLine(5, 5, 9, 9, 1, Hex("#334155"));
                    c.Plot(4, 4, Hex("#EF4444"));
                    break;
                }
                case "dc_assassin_dagger":
                {
                    // Đoản Kiếm Sát Thủ: Lưỡi tím đen viền huyết sắc
                    DrawDiagonalBlade(c, 10, 10, 25, 25, 2, Hex("#312E81"), Hex("#EF4444"), Hex("#FCA5A5"));
                    c.ThickLine(8, 13, 13, 8, 1, Hex("#B91C1C"));
                    c.ThickLine(5, 5, 9, 9, 1, Hex("#1E1B4B"));
                    c.Plot(4, 4, Hex("#F43F5E"));
                    break;
                }
                case "battle_axe":
                {
                    // Rìu Chiến Bổ Đôi: Cán gỗ sồi bọc đồng, hai lưỡi rìu thép lớn sáng bóng
                    c.ThickLine(5, 5, 25, 25, 1, Hex("#78350F"));
                    c.Line(6, 6, 24, 24, Hex("#92400E"));
                    // Hai cánh rìu lớn ở đầu trên
                    c.FillCircle(20, 20, 7, Hex("#94A3B8"));
                    c.FillCircle(15, 23, 4, Color.clear);
                    c.FillCircle(23, 15, 4, Color.clear);
                    c.ThickLine(13, 22, 18, 27, 2, Hex("#E2E8F0"));
                    c.ThickLine(22, 13, 27, 18, 2, Hex("#CBD5E1"));
                    c.ThickLine(18, 18, 23, 23, 1, Hex("#F59E0B")); // Khâu vàng giữa rìu
                    break;
                }
                case "crystal_staff":
                {
                    // Pháp Trượng Tinh Thể: Thân bạc ma đạo, đỉnh ngọc pha lê xanh băng tỏa sáng
                    c.ThickLine(5, 5, 21, 21, 1, Hex("#64748B"));
                    c.Line(6, 6, 20, 20, Hex("#CBD5E1"));
                    c.ThickLine(18, 22, 22, 18, 1, Hex("#FBBF24")); // Giá đỡ vàng
                    c.FillDiamond(24, 24, 5, Hex("#06B6D4"));
                    c.FillDiamond(24, 24, 3, Hex("#67E8F9"));
                    c.Plot(24, 25, Color.white);
                    c.Plot(21, 27, Hex("#A5F3FC"));
                    c.Plot(27, 21, Hex("#A5F3FC"));
                    break;
                }
                case "war_spear":
                {
                    // Chiến Giáo Kỵ Sĩ: Cán trường thương dài, mũi giáo bạc nhọn hoắt & tua rua đỏ
                    c.ThickLine(3, 3, 21, 21, 1, Hex("#78350F"));
                    c.Line(4, 4, 20, 20, Hex("#B45309"));
                    // Tua rua đỏ dưới mũi giáo
                    c.ThickLine(17, 20, 15, 23, 1, Hex("#DC2626"));
                    c.ThickLine(20, 17, 23, 15, 1, Hex("#EF4444"));
                    // Mũi giáo kim loại thon nhọn
                    DrawDiagonalBlade(c, 20, 20, 29, 29, 2, Hex("#E2E8F0"), Hex("#94A3B8"), Color.white);
                    c.Plot(19, 19, Hex("#FBBF24"));
                    break;
                }
                case "arch_brightspear":
                {
                    // Quang Minh Thần Thương: Thương ánh sáng vàng kim thánh khiết
                    c.ThickLine(3, 3, 21, 21, 1, Hex("#D97706"));
                    c.Line(4, 4, 20, 20, Hex("#FDE047"));
                    c.ThickLine(17, 21, 21, 17, 1, Hex("#FEF08A"));
                    DrawDiagonalBlade(c, 20, 20, 30, 30, 2, Hex("#FEF9C3"), Hex("#FACC15"), Color.white);
                    c.FillDiamond(19, 19, 2, Hex("#38BDF8"));
                    break;
                }
                case "heavy_crossbow":
                {
                    // Nỏ Sắt Công Thành: Thân gỗ sắt hạng nặng, cánh cung thép xám và mũi tên xuyên phá
                    c.ThickLine(6, 6, 23, 23, 2, Hex("#57534E"));
                    c.Line(7, 7, 22, 22, Hex("#78716C"));
                    // Cánh nỏ thép uốn cong
                    c.ThickLine(12, 25, 20, 21, 1, Hex("#94A3B8"));
                    c.ThickLine(25, 12, 21, 20, 1, Hex("#94A3B8"));
                    c.Line(12, 25, 12, 14, Hex("#E2E8F0")); // Dây nỏ căng
                    c.Line(25, 12, 14, 12, Hex("#E2E8F0"));
                    // Mũi tên thép nạp sẵn
                    c.ThickLine(14, 14, 27, 27, 1, Hex("#38BDF8"));
                    c.FillDiamond(27, 27, 2, Color.white);
                    break;
                }
                case "iron_mace":
                {
                    // Chùy Sắt Gai Đập Nát: Cán sắt bọc da, đầu chùy tròn đầy gai nhọn
                    c.ThickLine(5, 5, 19, 19, 1, Hex("#57534E"));
                    c.FillCircle(22, 22, 5, Hex("#475569"));
                    c.FillCircle(21, 23, 3, Hex("#94A3B8"));
                    c.Plot(22, 29, Hex("#E2E8F0")); c.Plot(22, 28, Hex("#CBD5E1"));
                    c.Plot(29, 22, Hex("#E2E8F0")); c.Plot(28, 22, Hex("#CBD5E1"));
                    c.Plot(16, 26, Hex("#E2E8F0")); c.Plot(26, 16, Hex("#E2E8F0"));
                    c.Plot(27, 27, Color.white);
                    break;
                }
                case "war_hammer":
                {
                    // Búa Tạ Sấm Sét: Đầu búa tạ khối thép khổng lồ khắc tia sét xanh điện quang
                    c.ThickLine(4, 4, 21, 21, 1, Hex("#78350F"));
                    c.Line(5, 5, 20, 20, Hex("#B45309"));
                    // Đầu búa tạ vuông vức chéo góc
                    c.ThickLine(15, 24, 24, 15, 4, Hex("#475569"));
                    c.ThickLine(16, 25, 25, 16, 3, Hex("#94A3B8"));
                    c.Line(14, 23, 23, 14, Hex("#E2E8F0"));
                    // Hoa văn tia sét xanh trên mặt búa
                    c.Line(18, 22, 21, 20, Hex("#38BDF8"));
                    c.Line(20, 21, 23, 19, Color.white);
                    break;
                }
                case "ancient_tome":
                {
                    // Cổ Thư Huyền Bí: Sách phép bìa tím viền vàng, nhãn ma trơi hư không giữa bìa
                    c.FillRect(7, 5, 18, 22, Hex("#4C1D95"));
                    c.FillRect(9, 7, 14, 18, Hex("#6D28D9"));
                    c.FillRect(22, 6, 3, 19, Hex("#FEF3C7")); // Gáy trang giấy vàng cổ
                    // Bốn góc nạm vàng
                    c.FillRect(7, 5, 4, 4, Hex("#FBBF24"));
                    c.FillRect(7, 23, 4, 4, Hex("#FBBF24"));
                    c.FillRect(19, 5, 4, 4, Hex("#FBBF24"));
                    c.FillRect(19, 23, 4, 4, Hex("#FBBF24"));
                    // Con mắt hư không ở tâm
                    c.FillDiamond(15, 16, 4, Hex("#C084FC"));
                    c.FillDiamond(15, 16, 2, Hex("#38BDF8"));
                    c.Plot(15, 16, Color.white);
                    break;
                }
                case "leather_whip":
                {
                    // Roi Da Gai Gai Góc: Cuộn dây roi da nâu có đinh gai bạc
                    c.ThickLine(5, 6, 11, 10, 1, Hex("#451A03")); // Cán roi
                    c.Plot(4, 5, Hex("#FBBF24"));
                    // Thân roi uốn lượn chữ S
                    c.ThickLine(11, 10, 19, 8, 1, Hex("#92400E"));
                    c.ThickLine(19, 8, 24, 15, 1, Hex("#B45309"));
                    c.ThickLine(24, 15, 14, 21, 1, Hex("#92400E"));
                    c.ThickLine(14, 21, 20, 27, 1, Hex("#D97706"));
                    c.Line(20, 27, 26, 25, Hex("#FDE68A"));
                    // Gai bạc dọc dây roi
                    c.Plot(16, 7, Color.white); c.Plot(25, 13, Color.white);
                    c.Plot(13, 22, Color.white); c.Plot(27, 25, Hex("#EF4444"));
                    break;
                }
                case "finn_sword":
                {
                    // Bảo Kiếm Finn: Lưỡi kiếm trắng bạc tinh khiết, chắn tay vàng chữ T và ngọc xanh lam ở tâm!
                    DrawDiagonalBlade(c, 11, 11, 28, 28, 2, Color.white, Hex("#CBD5E1"), Color.white);
                    c.ThickLine(8, 14, 14, 8, 1, Hex("#FACC15"));
                    c.ThickLine(5, 5, 10, 10, 1, Hex("#CA8A04"));
                    c.FillDiamond(11, 11, 2, Hex("#2563EB")); // Ngọc xanh biểu tượng Finn Sword
                    c.Plot(11, 11, Hex("#93C5FD"));
                    c.Plot(4, 4, Hex("#FACC15"));
                    break;
                }
                case "demon_blood_sword":
                {
                    // Huyết Kiếm Ma Tộc: Thanh kiếm chữ thập đỏ rực máu quỷ Kee-Oth
                    DrawDiagonalBlade(c, 11, 11, 29, 29, 2, Hex("#DC2626"), Hex("#7F1D1D"), Hex("#FCA5A5"));
                    c.ThickLine(7, 15, 15, 7, 2, Hex("#B91C1C")); // Chắn chữ thập rộng đặc trưng
                    c.Line(8, 14, 14, 8, Hex("#EF4444"));
                    c.ThickLine(4, 4, 10, 10, 1, Hex("#991B1B"));
                    c.FillDiamond(11, 11, 2, Hex("#450A0A"));
                    c.Plot(11, 11, Hex("#F87171"));
                    break;
                }
                case "grass_sword":
                {
                    // Kiếm Cỏ Nguyền Rủa: Lưỡi katana lá cỏ xanh lục bảo sắc bén, dây cỏ quấn quanh chuôi
                    DrawDiagonalBlade(c, 10, 10, 29, 29, 2, Hex("#22C55E"), Hex("#15803D"), Hex("#86EFAC"));
                    c.ThickLine(8, 12, 12, 8, 1, Hex("#166534"));
                    c.ThickLine(4, 4, 9, 9, 1, Hex("#4ADE80"));
                    c.Line(6, 9, 4, 12, Hex("#22C55E")); // Tua lá cỏ uốn lượn
                    c.Line(9, 6, 12, 4, Hex("#22C55E"));
                    break;
                }
                case "scarlet_golden_sword":
                {
                    // Hoàng Kim Kiếm Scarlet: Lưỡi kiếm vàng cổ sứt mẻ nhẹ, chuôi đen-đỏ nạm ngọc đỏ
                    DrawDiagonalBlade(c, 11, 11, 28, 28, 3, Hex("#FACC15"), Hex("#CA8A04"), Hex("#FEF08A"));
                    c.Plot(21, 23, Color.clear); // Vết mẻ chiến trường đặc trưng của Scarlet
                    c.ThickLine(8, 14, 14, 8, 1, Hex("#94A3B8"));
                    c.ThickLine(5, 5, 10, 10, 1, Hex("#1E293B"));
                    c.FillCircle(4, 4, 2, Hex("#DC2626")); // Ngọc đỏ tròn ở chuôi
                    break;
                }
                case "night_sword":
                {
                    // Dạ Kiếm Hư Không: Lưỡi kiếm răng cưa tím đen Nightosphere + con mắt ma thuật
                    DrawDiagonalBlade(c, 11, 11, 29, 29, 2, Hex("#581C87"), Hex("#3B0764"), Hex("#C084FC"));
                    c.ThickLine(7, 14, 14, 7, 1, Hex("#4C1D95"));
                    c.FillDiamond(11, 11, 2, Hex("#E879F9"));
                    c.Plot(11, 11, Color.white);
                    c.ThickLine(4, 4, 9, 9, 1, Hex("#1E1B4B"));
                    break;
                }
                case "marceline_bass_axe":
                {
                    // Rìu Chiến Đàn Bass Của Marceline: Thân rìu đỏ thẫm 2 sừng + cần đàn đen và dây đàn bạc!
                    // Bầu đàn kiêm lưỡi rìu đôi đỏ rực ở góc dưới-giữa
                    c.FillCircle(13, 13, 7, Hex("#DC2626"));
                    c.FillCircle(11, 15, 5, Hex("#EF4444"));
                    c.Line(7, 16, 15, 21, Hex("#E2E8F0")); // Mép lưỡi rìu bạc sắc bén
                    c.Line(16, 7, 21, 15, Hex("#E2E8F0"));
                    c.FillRect(11, 11, 4, 4, Hex("#1E293B")); // Pickup đàn bass
                    // Cần đàn vươn chéo lên đỉnh phải
                    c.ThickLine(16, 16, 28, 28, 1, Hex("#1E293B"));
                    c.Line(13, 13, 27, 27, Hex("#CBD5E1")); // Dây đàn bạc
                    c.FillRect(26, 26, 4, 4, Hex("#991B1B")); // Đầu khóa đàn
                    break;
                }
                case "dc_vorpan":
                {
                    // Chảo Chiên Thần Thánh (Vorpan): Lòng chảo gang đen bóng + trứng ốp la vàng cam!
                    c.ThickLine(4, 4, 13, 13, 1, Hex("#78350F")); // Cán chảo
                    c.FillCircle(20, 20, 8, Hex("#334155"));
                    c.FillCircle(20, 20, 6, Hex("#1E293B"));
                    // Lòng trắng & lòng đỏ trứng chiên vui nhộn đúng chất Dead Cells
                    c.FillCircle(20, 20, 3, Hex("#F8FAFC"));
                    c.FillCircle(20, 20, 1, Hex("#F59E0B"));
                    c.Line(15, 24, 18, 26, Hex("#94A3B8")); // Ánh kim vành chảo
                    break;
                }
                case "dc_panchaku":
                {
                    // Nhị Khúc Côn Chảo (Panchaku): 2 chiếc chảo nối dây xích bạc
                    c.FillCircle(10, 21, 5, Hex("#334155"));
                    c.FillCircle(10, 21, 3, Hex("#1E293B"));
                    c.ThickLine(5, 16, 8, 19, 1, Hex("#92400E"));

                    c.FillCircle(22, 11, 5, Hex("#475569"));
                    c.FillCircle(22, 11, 3, Hex("#1E293B"));
                    c.ThickLine(17, 6, 20, 9, 1, Hex("#92400E"));

                    // Dây xích bạc nối giữa 2 chảo
                    c.Plot(12, 17, Hex("#E2E8F0"));
                    c.Plot(14, 16, Hex("#94A3B8"));
                    c.Plot(16, 15, Hex("#E2E8F0"));
                    c.Plot(18, 14, Hex("#94A3B8"));
                    break;
                }
                case "dc_broadsword":
                {
                    // Đại Đao Trảm Sát Dead Cells: Đại kiếm to bản viền vàng cam rực lửa
                    DrawDiagonalBlade(c, 10, 10, 29, 29, 4, Hex("#64748B"), Hex("#334155"), Hex("#FBBF24"));
                    c.ThickLine(7, 14, 14, 7, 2, Hex("#D97706"));
                    c.ThickLine(4, 4, 9, 9, 1, Hex("#78350F"));
                    break;
                }
                case "dc_cursed_sword":
                {
                    // Tử Thần Ma Kiếm: Kiếm nguyền rủa tím thẫm phát hào quang đỏ tươi
                    DrawDiagonalBlade(c, 11, 11, 29, 29, 2, Hex("#4C1D95"), Hex("#EF4444"), Hex("#F472B6"));
                    c.ThickLine(7, 15, 15, 7, 1, Hex("#991B1B"));
                    c.FillCircle(11, 11, 2, Hex("#DC2626"));
                    c.Plot(11, 11, Hex("#FEF08A")); // Mắt đầu lâu nguyền rủa
                    c.ThickLine(4, 4, 9, 9, 1, Hex("#312E81"));
                    break;
                }
                case "dc_spartan_sandals":
                {
                    // Dép Thần Spartan: Đôi dép chiến binh đồng vàng có cánh trắng
                    c.FillRect(6, 7, 20, 4, Hex("#92400E")); // Đế dép da dày
                    c.FillRect(7, 11, 16, 3, Hex("#D97706")); // Quai đồng ngang
                    c.FillRect(9, 14, 7, 7, Hex("#B45309"));  // Cổ dép dây đan
                    c.Line(10, 15, 15, 15, Hex("#FDE047"));
                    c.Line(10, 18, 15, 18, Hex("#FDE047"));
                    // Đôi cánh trắng nhỏ bên gót dép
                    c.ThickLine(5, 16, 9, 21, 1, Color.white);
                    c.Line(4, 19, 8, 23, Hex("#BAE6FD"));
                    break;
                }
                case "dc_hayabusa_boots":
                {
                    // Chiến Hài Hayabusa: Giày võ thuật đỏ rực quấn băng trắng + tia gió tốc độ
                    c.FillRect(7, 6, 19, 4, Hex("#1E293B")); // Đế đen
                    c.FillRect(8, 10, 17, 6, Hex("#DC2626")); // Mũi giày đỏ
                    c.FillRect(8, 16, 10, 9, Hex("#B91C1C")); // Cổ giày võ sĩ
                    c.FillRect(8, 18, 10, 2, Color.white);    // Băng quấn cổ chân trắng
                    c.FillRect(8, 22, 10, 2, Color.white);
                    c.Line(3, 14, 6, 14, Hex("#38BDF8"));     // Vệt gió tốc độ
                    c.Line(2, 18, 6, 18, Hex("#7DD3FC"));
                    break;
                }
                case "sk_laser_fish":
                {
                    // Cá Bắn Laser (Laser Fish): Chú cá biển xanh lam mũm mĩm há miệng bắn tia băng cyan!
                    // Đuôi cá
                    c.FillRect(4, 12, 4, 8, Hex("#0284C7"));
                    c.Plot(3, 11, Hex("#38BDF8")); c.Plot(3, 20, Hex("#38BDF8"));
                    // Thân cá mập mạp nằm ngang
                    c.FillEllipse(15, 16, 8, 6, Hex("#0EA5E9"));
                    c.FillEllipse(15, 14, 6, 3, Hex("#BAE6FD")); // Bụng trắng xanh
                    c.FillRect(13, 22, 5, 2, Hex("#0284C7"));    // Vây lưng
                    // Mắt to ngộ nghĩnh
                    c.FillRect(18, 17, 3, 3, Color.white);
                    c.Plot(20, 18, Color.black);
                    // Miệng cá phát sáng tia laser lạnh
                    c.FillRect(22, 14, 7, 4, Hex("#22D3EE"));
                    c.Line(22, 16, 29, 16, Color.white);
                    break;
                }
                case "sk_illusion":
                {
                    // Pháp Trượng Ảo Ảnh (Illusion): Súng/trượng lăng kính tím-vàng bắn laser năng lượng cao
                    c.FillRect(5, 11, 6, 5, Hex("#4C1D95")); // Báng
                    c.FillRect(9, 13, 14, 7, Hex("#7C3AED")); // Thân súng ma đạo
                    c.FillRect(11, 15, 10, 3, Hex("#FACC15")); // Viền vàng kim
                    // Đầu lăng kính pha lê phát sáng hồng-cyan
                    c.FillDiamond(25, 16, 4, Hex("#EC4899"));
                    c.FillDiamond(25, 16, 2, Hex("#22D3EE"));
                    c.Plot(25, 16, Color.white);
                    break;
                }
                case "sk_groundwater":
                {
                    // Súng Nước Ngầm (Groundwater): Khẩu súng tiểu liên Tec-9 xám thép băng đạn thẳng nổi tiếng của Soul Knight!
                    c.FillRect(6, 8, 4, 8, Hex("#334155"));   // Tay cầm sau
                    c.FillRect(15, 6, 3, 9, Hex("#1E293B"));  // Băng đạn thẳng dài phía trước
                    c.FillRect(6, 15, 18, 6, Hex("#64748B")); // Thân súng trên
                    c.FillRect(7, 18, 16, 2, Hex("#CBD5E1")); // Nắp trượt ánh thép
                    c.FillRect(24, 16, 5, 4, Hex("#475569")); // Nòng giảm thanh đục lỗ
                    c.Plot(25, 18, Hex("#0F172A")); c.Plot(27, 18, Hex("#0F172A"));
                    break;
                }
                case "sk_thunder_sword":
                {
                    // Lôi Hỏa Thần Kiếm (Thunder Sword): Kiếm huyền thoại hợp nhất Lửa Đỏ & Sét Xanh Vàng!
                    DrawDiagonalBlade(c, 11, 11, 29, 29, 3, Hex("#38BDF8"), Hex("#F97316"), Color.white);
                    // Tia sét vàng quấn quanh lưỡi kiếm
                    c.Plot(15, 18, Hex("#FACC15")); c.Plot(18, 15, Hex("#EF4444"));
                    c.Plot(20, 23, Hex("#FACC15")); c.Plot(23, 20, Hex("#EF4444"));
                    c.ThickLine(7, 15, 15, 7, 2, Hex("#F59E0B"));
                    c.FillDiamond(11, 11, 2, Hex("#22D3EE"));
                    c.ThickLine(4, 4, 9, 9, 1, Hex("#991B1B"));
                    break;
                }
                case "arch_brave_bow":
                {
                    // Dũng Giả Chi Cung: Cung cánh chim vàng kim ngọc lục bảo chuẩn Archero
                    c.ThickLine(8, 24, 16, 22, 2, Hex("#F59E0B"));
                    c.ThickLine(24, 8, 22, 16, 2, Hex("#F59E0B"));
                    c.ThickLine(16, 22, 22, 16, 2, Hex("#10B981")); // Tay cầm ngọc lục bảo
                    c.Line(8, 24, 24, 8, Hex("#E2E8F0")); // Dây cung
                    c.ThickLine(12, 12, 26, 26, 1, Hex("#FEF08A")); // Mũi tên ánh sáng
                    c.FillDiamond(26, 26, 2, Color.white);
                    break;
                }
                case "arch_saw_blade":
                {
                    // Phi Đao Lưỡi Cưa: Lưỡi cưa phi tiêu 4 cánh bạc sắc ngọt
                    c.FillCircle(16, 16, 8, Hex("#94A3B8"));
                    c.FillCircle(16, 16, 6, Hex("#475569"));
                    c.FillCircle(16, 16, 3, Hex("#DC2626"));
                    c.Plot(16, 16, Color.white);
                    // Răng cưa xoay 4 hướng
                    c.ThickLine(16, 24, 21, 27, 1, Color.white);
                    c.ThickLine(24, 16, 27, 11, 1, Color.white);
                    c.ThickLine(16, 8, 11, 5, 1, Color.white);
                    c.ThickLine(8, 16, 5, 21, 1, Color.white);
                    break;
                }
                case "arch_tornado":
                {
                    // Phiến Phong Boomerang (Tornado): Boomerang chữ V ngọc phong linh xanh lục-vàng
                    c.ThickLine(7, 23, 22, 22, 3, Hex("#10B981"));
                    c.ThickLine(22, 22, 23, 7, 3, Hex("#10B981"));
                    c.Line(8, 23, 21, 22, Hex("#6EE7B7"));
                    c.Line(22, 21, 23, 8, Hex("#6EE7B7"));
                    c.FillDiamond(22, 22, 3, Hex("#FACC15")); // Tâm vàng boomerang
                    c.Plot(22, 22, Color.white);
                    break;
                }
                case "arch_death_scythe":
                {
                    // Tử Thần Chi Liềm: Lưỡi hái tím-đỏ khổng lồ
                    c.ThickLine(5, 5, 23, 23, 1, Hex("#4C1D95"));
                    c.ThickLine(23, 24, 11, 27, 2, Hex("#C084FC"));
                    c.ThickLine(24, 23, 27, 15, 2, Hex("#9333EA"));
                    c.Line(10, 27, 22, 25, Color.white);
                    c.FillDiamond(23, 23, 2, Hex("#EF4444"));
                    break;
                }
                case "arch_stalker_staff":
                {
                    // Pháp Trượng Tầm Nhiệt: Quyền trượng vàng ôm quả cầu tím hồng truy đuổi
                    c.ThickLine(5, 5, 20, 20, 1, Hex("#D97706"));
                    c.ThickLine(18, 23, 23, 18, 1, Hex("#FACC15"));
                    c.FillCircle(24, 24, 5, Hex("#9333EA"));
                    c.FillCircle(23, 25, 3, Hex("#F472B6"));
                    c.Plot(23, 26, Color.white);
                    break;
                }
                case "arch_demon_blade":
                {
                    // Ma Nhận Thần Vũ (Demon Blade): Thanh katana đen-đỏ tỏa ma khí
                    DrawDiagonalBlade(c, 9, 9, 29, 29, 2, Hex("#1E1B4B"), Hex("#EF4444"), Hex("#FCA5A5"));
                    c.ThickLine(7, 11, 11, 7, 1, Hex("#FACC15"));
                    c.ThickLine(4, 4, 8, 8, 1, Hex("#991B1B"));
                    break;
                }
                default:
                    return GenerateWeaponFallback(kind);
            }

            c.ApplyOutline(OutlineCol);
            return c.ToSprite("wpn_" + id, 24f);
        }

        private static Sprite GenerateWeaponFallback(WeaponKind kind)
        {
            var c = new PixCanvas(32, 32);
            switch (kind)
            {
                case WeaponKind.BOW:
                case WeaponKind.CROSSBOW:
                    c.ThickLine(8, 24, 18, 20, 1, Hex("#B45309"));
                    c.ThickLine(24, 8, 20, 18, 1, Hex("#B45309"));
                    c.Line(8, 24, 24, 8, Hex("#E2E8F0"));
                    c.ThickLine(11, 11, 26, 26, 1, Hex("#38BDF8"));
                    break;
                case WeaponKind.WAND:
                case WeaponKind.STAFF:
                case WeaponKind.TOME:
                    c.ThickLine(6, 6, 21, 21, 1, Hex("#92400E"));
                    c.FillDiamond(24, 24, 4, Hex("#A855F7"));
                    c.Plot(24, 25, Color.white);
                    break;
                default:
                    DrawDiagonalBlade(c, 10, 10, 28, 28, 2, Hex("#E2E8F0"), Hex("#94A3B8"), Color.white);
                    c.ThickLine(7, 13, 13, 7, 1, Hex("#F59E0B"));
                    c.ThickLine(4, 4, 9, 9, 1, Hex("#78350F"));
                    break;
            }
            c.ApplyOutline(OutlineCol);
            return c.ToSprite("wpn_fb_" + kind, 24f);
        }

        // =========================================================================
        // 2. BESPOKE EQUIPMENT PIXEL-ART GENERATOR (32x32, PPU = 24)
        // =========================================================================

        private static Sprite GenerateEquipmentSprite(string id, EquipmentSlot slot)
        {
            var c = new PixCanvas(32, 32);

            switch (id)
            {
                // -------------------- HEADGEAR --------------------
                case "cloth_hood":
                    c.FillCircle(16, 16, 9, Hex("#92400E"));
                    c.FillCircle(16, 17, 7, Hex("#B45309"));
                    c.FillRect(11, 9, 10, 9, Hex("#1E293B")); // Hốc mặt tối dưới mũ trùm
                    c.FillRect(9, 7, 14, 3, Hex("#78350F"));  // Cổ khăn choàng
                    break;

                case "iron_helm":
                    c.FillCircle(16, 17, 9, Hex("#94A3B8"));
                    c.FillRect(8, 9, 16, 9, Hex("#64748B"));
                    c.FillRect(10, 19, 12, 4, Hex("#E2E8F0")); // Chóp mũ sắt sáng
                    c.FillRect(10, 13, 12, 2, Hex("#0F172A")); // Khe mắt hiệp sĩ
                    c.FillRect(15, 10, 2, 7, Hex("#CBD5E1"));  // Thanh chắn sống mũi chữ T
                    break;

                case "sk_knight_helm":
                    // Mũ Chiến Binh Hiệp Sĩ Soul Knight: Mũ bạc sáng có mào lông đỏ rực trên đỉnh!
                    c.FillRect(13, 23, 8, 6, Hex("#EF4444"));
                    c.FillRect(15, 25, 7, 3, Hex("#FCA5A5"));
                    c.FillCircle(16, 15, 8, Hex("#CBD5E1"));
                    c.FillRect(9, 8, 14, 8, Hex("#94A3B8"));
                    c.FillRect(10, 12, 12, 3, Hex("#0F172A"));
                    c.FillRect(10, 16, 12, 2, Hex("#FACC15")); // Viền trán vàng
                    break;

                case "future_glasses":
                    // Kính Tương Lai Cyberpunk: Kính visor neon cyan phát sáng ngang mắt
                    c.FillRect(5, 13, 22, 7, Hex("#1E293B"));
                    c.FillRect(7, 14, 18, 5, Hex("#06B6D4"));
                    c.FillRect(8, 17, 7, 1, Color.white);
                    c.FillRect(18, 15, 5, 1, Hex("#A5F3FC"));
                    c.FillRect(4, 15, 2, 3, Hex("#FACC15"));
                    c.FillRect(26, 15, 2, 3, Hex("#FACC15"));
                    break;

                case "sk_engineer_goggles":
                    // Kính Bảo Hộ Kỹ Sư Cơ Khí: Dây da nâu + 2 tròng đồng thau xanh sáng
                    c.FillRect(5, 14, 22, 4, Hex("#78350F"));
                    c.FillCircle(11, 16, 5, Hex("#D97706"));
                    c.FillCircle(21, 16, 5, Hex("#D97706"));
                    c.FillCircle(11, 16, 3, Hex("#38BDF8"));
                    c.FillCircle(21, 16, 3, Hex("#38BDF8"));
                    c.Plot(10, 17, Color.white);
                    c.Plot(20, 17, Color.white);
                    break;

                case "crystal_crown":
                    // Vương Miện Pha Lê: Đế bạc nạm 3 mũi tinh thể băng lam cao vút
                    c.FillRect(7, 9, 18, 5, Hex("#CBD5E1"));
                    c.FillDiamond(10, 16, 3, Hex("#38BDF8"));
                    c.FillDiamond(22, 16, 3, Hex("#38BDF8"));
                    c.FillDiamond(16, 19, 5, Hex("#67E8F9"));
                    c.Plot(16, 21, Color.white);
                    break;

                case "demon_crown":
                    // Vương Miện Ma Tộc: Vương miện hắc kim 2 sừng quỷ cong vút + ngọc máu
                    c.FillRect(8, 9, 16, 6, Hex("#31102F"));
                    c.FillRect(9, 10, 14, 3, Hex("#991B1B"));
                    // Hai sừng quỷ cong hai bên
                    c.ThickLine(8, 14, 5, 23, 2, Hex("#450A0A"));
                    c.Plot(6, 25, Hex("#EF4444"));
                    c.ThickLine(24, 14, 27, 23, 2, Hex("#450A0A"));
                    c.Plot(25, 25, Hex("#EF4444"));
                    c.FillDiamond(16, 14, 3, Hex("#EF4444"));
                    c.Plot(16, 15, Hex("#FEF08A"));
                    break;

                case "ice_king_crown":
                    // Vương Miện Vua Băng: Vương miện vàng cao 3 chóp nhọn gắn 3 viên hồng ngọc đỏ kinh điển!
                    c.FillRect(8, 8, 16, 9, Hex("#FACC15"));
                    c.FillRect(9, 9, 14, 2, Hex("#CA8A04"));
                    // 3 chóp nhọn cao
                    c.FillTriangle(8, 17, 12, 17, 9, 25, Hex("#FACC15"));
                    c.FillTriangle(13, 17, 19, 17, 16, 28, Hex("#FDE047"));
                    c.FillTriangle(20, 17, 24, 17, 23, 25, Hex("#FACC15"));
                    // 3 viên Ruby đỏ của Vua Băng
                    c.FillDiamond(11, 13, 1, Hex("#DC2626"));
                    c.FillDiamond(16, 14, 2, Hex("#EF4444"));
                    c.FillDiamond(21, 13, 1, Hex("#DC2626"));
                    break;

                case "marceline_sun_hat":
                    // Mũ Rơm Che Nắng Marceline: Mũ cói vành rộng thắt ruy-băng đỏ
                    c.FillEllipse(16, 13, 13, 4, Hex("#FDE68A"));
                    c.FillEllipse(16, 18, 7, 5, Hex("#FCD34D"));
                    c.FillRect(9, 14, 14, 3, Hex("#DC2626")); // Dải ruy-băng đỏ
                    c.FillRect(21, 11, 3, 4, Hex("#EF4444")); // Đuôi nơ
                    break;

                case "flame_princess_tiara":
                    // Vương Miện Công Chúa Lửa: Vương miện vàng mảnh mai bốc ngọn lửa cam đỏ ở tâm
                    c.FillRect(7, 10, 18, 4, Hex("#F59E0B"));
                    c.FillRect(8, 11, 16, 2, Hex("#FDE047"));
                    c.FillDiamond(16, 18, 5, Hex("#EA580C"));
                    c.FillDiamond(16, 17, 3, Hex("#FACC15"));
                    c.Plot(16, 17, Color.white);
                    break;

                // -------------------- CHEST ARMOR --------------------
                case "leather_vest":
                    DrawArmorTorso(c, Hex("#92400E"), Hex("#78350F"), Hex("#B45309"), Hex("#FBBF24"));
                    break;

                case "scarab_shell":
                    DrawArmorTorso(c, Hex("#0D9488"), Hex("#115E59"), Hex("#2DD4BF"), Hex("#FACC15"));
                    c.Line(16, 9, 16, 21, Hex("#042F2E")); // Đường rãnh cánh bọ hung
                    break;

                case "chainmail":
                    DrawArmorTorso(c, Hex("#94A3B8"), Hex("#475569"), Hex("#E2E8F0"), Hex("#38BDF8"));
                    for (int y = 10; y <= 20; y += 3)
                        for (int x = 11; x <= 21; x += 3)
                            c.Plot(x, y, Hex("#334155")); // Mắt xích thép
                    break;

                case "dragon_scale_armor":
                    DrawArmorTorso(c, Hex("#DC2626"), Hex("#7F1D1D"), Hex("#F87171"), Hex("#FACC15"));
                    c.FillDiamond(16, 16, 3, Hex("#FACC15")); // Hộ tâm kính vảy rồng vàng
                    break;

                case "aegis_chestplate":
                    DrawArmorTorso(c, Hex("#F8FAFC"), Hex("#CBD5E1"), Color.white, Hex("#FACC15"));
                    c.FillRect(6, 19, 6, 5, Hex("#FACC15"));  // Cầu vai thánh quang vàng
                    c.FillRect(20, 19, 6, 5, Hex("#FACC15"));
                    c.FillDiamond(16, 16, 4, Hex("#38BDF8")); // Biểu tượng Aegis xanh thiên thanh
                    c.Plot(16, 16, Color.white);
                    break;

                case "dc_executioner_armor":
                    DrawArmorTorso(c, Hex("#334155"), Hex("#0F172A"), Hex("#64748B"), Hex("#EF4444"));
                    c.Plot(6, 24, Hex("#E2E8F0")); c.Plot(25, 24, Hex("#E2E8F0")); // Gai vai đao phủ
                    break;

                case "dc_serenade_cloak":
                    // Áo Choàng Tình Ca: Áo choàng lụa hồng tím quý tộc cài trâm bạc
                    c.FillTriangle(6, 6, 26, 6, 16, 26, Hex("#BE185D"));
                    c.FillTriangle(9, 7, 23, 7, 16, 24, Hex("#EC4899"));
                    c.FillRect(10, 21, 12, 4, Hex("#831843"));
                    c.FillDiamond(16, 21, 2, Hex("#FDE047"));
                    break;

                case "arch_golden_chestplate":
                    DrawArmorTorso(c, Hex("#FACC15"), Hex("#B45309"), Hex("#FEF08A"), Hex("#2563EB"));
                    c.FillDiamond(16, 16, 3, Hex("#38BDF8"));
                    break;

                case "arch_vest_dexterity":
                    DrawArmorTorso(c, Hex("#16A34A"), Hex("#14532D"), Hex("#4ADE80"), Hex("#FBBF24"));
                    c.Line(10, 21, 22, 9, Hex("#78350F")); // Dây đai chéo du hiệp
                    break;

                case "arch_phantom_cloak":
                    c.FillTriangle(5, 6, 27, 6, 16, 26, Hex("#312E81"));
                    c.FillTriangle(8, 8, 24, 8, 16, 24, Hex("#6366F1"));
                    c.FillDiamond(16, 20, 2, Hex("#67E8F9"));
                    break;

                case "arch_void_robe":
                    c.FillTriangle(6, 5, 26, 5, 16, 26, Hex("#3B0764"));
                    c.FillRect(11, 7, 10, 17, Hex("#581C87"));
                    c.Line(14, 7, 14, 23, Hex("#C084FC")); // Viền cổ ngữ tím
                    c.Line(18, 7, 18, 23, Hex("#C084FC"));
                    break;

                // -------------------- BOOTS --------------------
                case "sandals":
                    c.FillRect(6, 7, 20, 3, Hex("#D97706"));
                    c.FillRect(8, 10, 15, 3, Hex("#FDE68A"));
                    c.Line(10, 13, 16, 16, Hex("#EF4444")); // Dây buộc cỏ đỏ
                    break;

                case "leather_boots":
                    DrawBootShape(c, Hex("#92400E"), Hex("#78350F"), Hex("#B45309"), Hex("#FBBF24"));
                    break;

                case "winged_boots":
                    DrawBootShape(c, Hex("#0284C7"), Hex("#0369A1"), Hex("#38BDF8"), Hex("#FACC15"));
                    // Đôi cánh thiên thần trắng bên hông giày
                    c.ThickLine(5, 17, 11, 24, 2, Color.white);
                    c.Line(4, 21, 9, 26, Hex("#E0F2FE"));
                    break;

                case "mercury_greaves":
                    DrawBootShape(c, Hex("#CBD5E1"), Hex("#64748B"), Color.white, Hex("#22D3EE"));
                    c.ThickLine(5, 18, 11, 25, 1, Hex("#22D3EE"));
                    break;

                case "volcanic_treads":
                    DrawBootShape(c, Hex("#27272A"), Hex("#18181B"), Hex("#EA580C"), Hex("#FACC15"));
                    c.Line(10, 11, 21, 13, Hex("#F97316")); // Khe dung nham nóng chảy
                    c.Line(11, 17, 16, 21, Hex("#FACC15"));
                    break;

                case "sk_berserker_boots":
                    DrawBootShape(c, Hex("#7F1D1D"), Hex("#450A0A"), Hex("#B91C1C"), Hex("#E2E8F0"));
                    c.FillRect(8, 21, 11, 4, Hex("#FDE68A")); // Viền lông thú cuồng chiến
                    c.Plot(26, 11, Color.white); // Mũi sắt gai
                    break;

                case "arch_iron_boots":
                    DrawBootShape(c, Hex("#64748B"), Hex("#334155"), Hex("#94A3B8"), Hex("#CBD5E1"));
                    break;

                // -------------------- ACCESSORIES (RINGS, SHIELDS, AMULETS, CHALICES, FLASKS) --------------------
                case "copper_ring":
                    DrawRingIcon(c, Hex("#D97706"), Hex("#92400E"), Hex("#FBBF24"), Hex("#F59E0B"));
                    break;

                case "arch_lion_ring":
                    DrawRingIcon(c, Hex("#FACC15"), Hex("#B45309"), Hex("#FEF08A"), Hex("#EF4444"));
                    c.FillRect(12, 20, 8, 5, Hex("#F59E0B")); // Bờm sư tử vàng
                    break;

                case "arch_bull_ring":
                    DrawRingIcon(c, Hex("#78716C"), Hex("#44403C"), Hex("#D6D3D1"), Hex("#F97316"));
                    c.Line(10, 22, 7, 26, Color.white);  // Sừng kim ngưu trái
                    c.Line(22, 22, 25, 26, Color.white); // Sừng kim ngưu phải
                    break;

                case "arch_serpent_ring":
                    DrawRingIcon(c, Hex("#10B981"), Hex("#047857"), Hex("#6EE7B7"), Hex("#38BDF8"));
                    break;

                case "silver_amulet":
                case "arch_agile_locket":
                    c.DrawCircleOutline(16, 19, 7, Hex("#CBD5E1"));
                    c.FillDiamond(16, 11, 5, id == "silver_amulet" ? Hex("#38BDF8") : Hex("#10B981"));
                    c.FillDiamond(16, 11, 2, Color.white);
                    break;

                case "arch_angel_locket":
                    c.DrawCircleOutline(16, 20, 6, Hex("#FACC15"));
                    c.ThickLine(7, 13, 12, 11, 1, Color.white);  // Cánh thiên sứ trái
                    c.ThickLine(25, 13, 20, 11, 1, Color.white); // Cánh thiên sứ phải
                    c.FillCircle(16, 11, 4, Hex("#FEF08A"));
                    c.Plot(16, 12, Color.white);
                    break;

                case "vampire_fang":
                    c.DrawCircleOutline(16, 21, 6, Hex("#7F1D1D"));
                    // Chiếc nanh trắng muốt cong nhọn rỉ giọt máu đỏ
                    c.FillTriangle(13, 17, 19, 17, 16, 6, Hex("#F8FAFC"));
                    c.FillRect(14, 6, 4, 4, Hex("#EF4444"));
                    c.Plot(16, 4, Hex("#DC2626"));
                    break;

                case "soul_pendant":
                    c.DrawCircleOutline(16, 20, 6, Hex("#A855F7"));
                    c.FillCircle(16, 11, 5, Hex("#4C1D95"));
                    c.FillDiamond(16, 11, 3, Hex("#22D3EE"));
                    c.Plot(16, 12, Color.white);
                    break;

                case "blood_rush_talisman":
                    c.FillRect(10, 6, 12, 19, Hex("#991B1B"));
                    c.FillRect(12, 8, 8, 15, Hex("#EF4444"));
                    c.FillDiamond(16, 15, 3, Hex("#FDE047")); // Ấn chú cuồng huyết vàng
                    c.FillRect(14, 25, 4, 3, Hex("#FACC15"));
                    break;

                case "jake_shield":
                    // Khiên Sống Jake: Khiên tròn màu vàng cam có đôi mắt to & mõm chó Jake cực đáng yêu!
                    c.FillCircle(16, 16, 10, Hex("#F59E0B"));
                    c.FillCircle(16, 16, 8, Hex("#FBBF24"));
                    // Hai mắt tròn đen trắng của Jake
                    c.FillCircle(12, 18, 2, Color.black); c.Plot(11, 19, Color.white);
                    c.FillCircle(20, 18, 2, Color.black); c.Plot(19, 19, Color.white);
                    // Mũi & Mõm chữ U ngược của Jake
                    c.FillRect(13, 12, 6, 4, Hex("#D97706"));
                    c.Plot(16, 15, Color.black);
                    break;

                case "bmo_battery_charm":
                    // Pin Năng Lượng BMO: Viên pin màu xanh ngọc BMO có cực vàng và tia chớp xanh lá!
                    c.FillRect(13, 24, 6, 3, Hex("#FACC15")); // Cực dương pin
                    c.FillRect(9, 6, 14, 18, Hex("#0D9488")); // Vỏ xanh BMO
                    c.FillRect(11, 9, 10, 12, Hex("#99F6E4")); // Màn hình BMO sáng
                    c.Line(15, 18, 17, 14, Hex("#16A34A"));
                    c.Line(15, 14, 17, 11, Hex("#16A34A"));
                    break;

                case "enchiridion_amulet":
                    // Bùa Cổ Đại Enchiridion: Sách cổ nâu viền kim loại, biểu tượng thanh kiếm ở bìa
                    c.FillRect(8, 6, 16, 20, Hex("#78350F"));
                    c.FillRect(10, 8, 12, 16, Hex("#92400E"));
                    c.FillCircle(16, 16, 5, Hex("#94A3B8"));
                    c.Line(16, 10, 16, 22, Hex("#FACC15")); // Thanh kiếm vàng khắc giữa sách
                    c.Line(13, 18, 19, 18, Hex("#FACC15"));
                    break;

                case "dc_rampart_shield":
                    // Khiên Thành Trì Rampart: Khiên tháp chữ nhật viền vàng đồng kiên cố
                    c.FillRect(8, 5, 16, 22, Hex("#F59E0B"));
                    c.FillRect(10, 7, 12, 18, Hex("#334155"));
                    c.FillRect(15, 7, 2, 18, Hex("#FBBF24"));
                    c.FillRect(10, 15, 12, 2, Hex("#FBBF24"));
                    break;

                case "dc_bloodthirsty_shield":
                    // Khiên Khát Máu: Khiên tròn đỏ thẫm có gai sắt xung quanh
                    c.FillCircle(16, 16, 9, Hex("#991B1B"));
                    c.FillCircle(16, 16, 6, Hex("#EF4444"));
                    c.FillDiamond(16, 16, 3, Hex("#FEF2F2"));
                    c.Plot(16, 26, Color.white); c.Plot(16, 6, Color.white);
                    c.Plot(6, 16, Color.white);  c.Plot(26, 16, Color.white);
                    break;

                case "dc_giant_whistle":
                    // Còi Hiệu Khổng Lồ: Chiếc còi xương viền vàng cổ đại
                    c.FillCircle(13, 14, 6, Hex("#E2E8F0"));
                    c.FillRect(16, 15, 10, 5, Hex("#CBD5E1"));
                    c.FillRect(23, 15, 3, 5, Hex("#FACC15"));
                    c.Plot(13, 14, Hex("#334155"));
                    break;

                case "sk_paladin_shield":
                    // Thánh Khiên Paladin: Khiên hiệp sĩ bạc viền vàng với chữ thập xanh thiên thanh
                    c.FillRect(8, 10, 16, 16, Hex("#FACC15"));
                    c.FillTriangle(8, 10, 24, 10, 16, 4, Hex("#FACC15"));
                    c.FillRect(10, 11, 12, 13, Hex("#E2E8F0"));
                    c.FillTriangle(10, 11, 22, 11, 16, 6, Hex("#E2E8F0"));
                    c.FillRect(15, 8, 2, 15, Hex("#0EA5E9")); // Chữ thập thánh quang
                    c.FillRect(11, 16, 10, 2, Hex("#0EA5E9"));
                    break;

                case "sk_alchemist_flask":
                    // Bình Độc Giả Kim Thuật: Bình thủy tinh tròn chứa dung dịch độc xanh neon sủi bọt!
                    c.FillRect(14, 24, 4, 3, Hex("#B45309")); // Nút bần
                    c.FillRect(13, 21, 6, 3, Hex("#BAE6FD")); // Cổ bình thủy tinh
                    c.FillCircle(16, 13, 8, Hex("#E0F2FE"));
                    c.FillCircle(16, 12, 6, Hex("#22C55E"));  // Thuốc độc xanh lá neon
                    c.FillRect(11, 16, 10, 3, Hex("#BAE6FD")); // Phần bình rỗng phía trên
                    c.Plot(14, 13, Hex("#BBF7D0"));           // Bọt khí độc
                    c.Plot(18, 11, Color.white);
                    break;

                case "sk_vampire_chalice":
                    // Chén Thánh Ma Cà Rồng: Ly rượu vàng hoàng gia sóng sánh huyết tửu đỏ tươi!
                    c.FillRect(11, 5, 10, 2, Hex("#FACC15")); // Đế ly vàng
                    c.FillRect(15, 7, 2, 7, Hex("#EAB308"));  // Chân ly
                    c.FillRect(10, 14, 12, 10, Hex("#FACC15")); // Bầu ly vàng
                    c.FillRect(11, 16, 10, 7, Hex("#DC2626"));  // Rượu máu đỏ thẫm bên trong
                    c.Line(12, 22, 16, 22, Hex("#FCA5A5"));     // Ánh sáng mặt chất lỏng
                    c.Plot(16, 15, Hex("#EF4444"));             // Hồng ngọc đính thân ly
                    break;

                default:
                    return GetSlotPlaceholderSprite(slot);
            }

            c.ApplyOutline(OutlineCol);
            return c.ToSprite("gear_" + id, 24f);
        }

        private static void DrawArmorTorso(PixCanvas c, Color main, Color dark, Color light, Color trim)
        {
            // Cầu vai trái & phải
            c.FillRect(6, 18, 5, 6, dark);
            c.FillRect(21, 18, 5, 6, dark);
            // Thân giáp chính
            c.FillRect(9, 7, 14, 17, main);
            c.FillRect(11, 14, 10, 8, light);
            // Cổ áo khoét chữ V & đai lưng
            c.FillRect(13, 22, 6, 3, Color.clear);
            c.FillRect(9, 9, 14, 3, dark);
            c.FillRect(14, 9, 4, 3, trim); // Khóa thắt lưng
        }

        private static void DrawBootShape(PixCanvas c, Color main, Color sole, Color highlight, Color cuff)
        {
            c.FillRect(7, 6, 18, 3, sole);      // Đế ủng dày
            c.FillRect(8, 9, 17, 6, main);      // Bàn chân ủng
            c.FillRect(8, 14, 10, 9, main);     // Ống ủng
            c.FillRect(10, 11, 12, 2, highlight);
            c.FillRect(8, 21, 10, 3, cuff);     // Viền cổ ủng
        }

        private static void DrawRingIcon(PixCanvas c, Color band, Color dark, Color highlight, Color gem)
        {
            c.FillCircle(16, 14, 8, band);
            c.FillCircle(16, 14, 5, Color.clear);
            c.Line(12, 20, 15, 21, highlight);
            c.FillDiamond(16, 22, 4, gem);
            c.Plot(16, 23, Color.white);
        }

        // =========================================================================
        // 3. BAGS, RUNES, PET FOOD & CRAFT MATERIALS (32x32, PPU = 24)
        // =========================================================================

        private static Sprite GenerateBagSprite(string id, Rarity rarity)
        {
            var c = new PixCanvas(32, 32);
            Color body = Hex("#B45309");
            Color flap = Hex("#92400E");
            Color trim = Hex("#FBBF24");

            if (id.Contains("linen") || id.Contains("small"))
            {
                // Túi Vải Gai Thô: Túi rút dây vải bố mộc mạc
                c.FillEllipse(16, 13, 9, 8, Hex("#D6B588"));
                c.FillEllipse(15, 14, 6, 5, Hex("#E7CBA4"));
                c.FillRect(12, 20, 8, 2, Hex("#92400E")); // Dây thừng thắt cổ túi
                c.FillTriangle(11, 22, 21, 22, 16, 26, Hex("#D6B588"));
                c.ApplyOutline(OutlineCol);
                return c.ToSprite("bag_" + id, 24f);
            }
            else if (id.Contains("void"))
            {
                body = Hex("#4C1D95"); flap = Hex("#312E81"); trim = Hex("#22D3EE");
            }
            else if (id.Contains("dimensional"))
            {
                body = Hex("#7E22CE"); flap = Hex("#581C87"); trim = Hex("#FACC15");
            }
            else if (id.Contains("astral"))
            {
                body = Hex("#1E1B4B"); flap = Hex("#6D28D9"); trim = Hex("#FDE047");
            }

            // Ba lô phiêu lưu có nắp gập và 2 dây khóa cài
            c.FillRect(7, 6, 18, 16, body);
            c.FillRect(5, 8, 2, 10, flap);  // Túi hông trái
            c.FillRect(25, 8, 2, 10, flap); // Túi hông phải
            c.FillRect(8, 16, 16, 7, flap); // Nắp ba lô trên
            c.FillRect(13, 23, 6, 3, trim); // Quai xách trên đỉnh
            // Hai dây khóa cài dọc
            c.FillRect(11, 10, 2, 10, trim);
            c.FillRect(19, 10, 2, 10, trim);
            if (id.Contains("astral") || id.Contains("dimensional"))
            {
                c.FillDiamond(16, 14, 3, Hex("#38BDF8"));
                c.Plot(16, 14, Color.white);
            }

            c.ApplyOutline(OutlineCol);
            return c.ToSprite("bag_" + id, 24f);
        }

        private static Sprite GenerateRuneSprite(RuneType type)
        {
            var c = new PixCanvas(32, 32);
            Color outer, mid, core;
            switch (type)
            {
                case RuneType.RUBY:     outer = Hex("#991B1B"); mid = Hex("#EF4444"); core = Hex("#FCA5A5"); break;
                case RuneType.SAPPHIRE: outer = Hex("#1E40AF"); mid = Hex("#3B82F6"); core = Hex("#93C5FD"); break;
                case RuneType.EMERALD:  outer = Hex("#065F46"); mid = Hex("#10B981"); core = Hex("#6EE7B7"); break;
                case RuneType.TOPAZ:    outer = Hex("#B45309"); mid = Hex("#F59E0B"); core = Hex("#FDE68A"); break;
                case RuneType.AMETHYST: outer = Hex("#581C87"); mid = Hex("#A855F7"); core = Hex("#E9D5FF"); break;
                case RuneType.OPAL:     outer = Hex("#0E7490"); mid = Hex("#F472B6"); core = Hex("#A5F3FC"); break;
                case RuneType.DIAMOND:  outer = Hex("#0284C7"); mid = Hex("#BAE6FD"); core = Color.white;    break;
                case RuneType.OBSIDIAN:
                default:                outer = Hex("#1E1B4B"); mid = Hex("#4C1D95"); core = Hex("#C084FC"); break;
            }

            // Đá cổ ngữ giác cắt bát giác sang trọng kèm ký tự Rune phát sáng ở giữa
            c.FillRect(10, 7, 12, 18, outer);
            c.FillRect(8, 9, 16, 14, outer);
            c.FillRect(10, 9, 12, 14, mid);
            c.FillDiamond(16, 16, 5, core);
            c.Plot(13, 21, Color.white);
            c.Plot(14, 22, Color.white);
            // Khắc ký hiệu cổ ngữ sáng rực ở tâm viên ngọc
            c.Line(16, 12, 16, 20, Color.white);
            c.Line(14, 17, 18, 15, Color.white);

            c.ApplyOutline(OutlineCol);
            return c.ToSprite("rune_" + type, 24f);
        }

        private static Sprite GeneratePetFoodSprite(string id)
        {
            var c = new PixCanvas(32, 32);
            if (id.Contains("fish"))
            {
                // Cá Băng tươi
                c.FillRect(6, 13, 4, 6, Hex("#0284C7"));
                c.FillEllipse(17, 16, 8, 5, Hex("#38BDF8"));
                c.FillEllipse(17, 15, 6, 3, Hex("#E0F2FE"));
                c.Plot(21, 17, Color.black);
            }
            else if (id.Contains("herb"))
            {
                // Thảo Mộc xanh lục bảo 3 nhánh lá
                c.ThickLine(16, 6, 16, 18, 1, Hex("#15803D"));
                c.FillEllipse(16, 21, 4, 6, Hex("#22C55E"));
                c.FillEllipse(10, 15, 5, 3, Hex("#4ADE80"));
                c.FillEllipse(22, 15, 5, 3, Hex("#4ADE80"));
                c.Plot(16, 23, Hex("#BBF7D0"));
            }
            else if (id.Contains("berry"))
            {
                // Chùm Quả Mọng tím đỏ mọng nước
                c.FillRect(13, 21, 6, 4, Hex("#22C55E"));
                c.FillCircle(13, 15, 5, Hex("#E11D48"));
                c.FillCircle(19, 15, 5, Hex("#BE123C"));
                c.FillCircle(16, 10, 5, Hex("#F43F5E"));
                c.Plot(12, 17, Color.white); c.Plot(15, 12, Color.white);
            }
            else
            {
                // Đùi Thịt Tươi có xương trắng hai đầu
                c.ThickLine(6, 6, 25, 25, 2, Hex("#F8FAFC"));
                c.FillCircle(6, 8, 2, Hex("#F8FAFC")); c.FillCircle(8, 6, 2, Hex("#F8FAFC"));
                c.FillCircle(24, 26, 2, Hex("#F8FAFC")); c.FillCircle(26, 24, 2, Hex("#F8FAFC"));
                c.FillEllipse(16, 16, 8, 6, Hex("#DC2626"));
                c.FillEllipse(15, 18, 5, 3, Hex("#F87171"));
            }

            c.ApplyOutline(OutlineCol);
            return c.ToSprite("food_" + id, 24f);
        }

        private static Sprite GenerateCraftMaterialSprite(string id)
        {
            var c = new PixCanvas(32, 32);
            if (id.Contains("aether"))
            {
                // Lõi Tinh Thể Aether: Khối tinh thể ma năng xanh thiên thanh tỏa hào quang
                c.FillDiamond(16, 16, 10, Hex("#0284C7"));
                c.FillDiamond(16, 16, 7, Hex("#38BDF8"));
                c.FillDiamond(16, 16, 4, Hex("#E0F2FE"));
                c.Plot(16, 16, Color.white);
                c.Plot(9, 22, Hex("#67E8F9")); c.Plot(23, 10, Hex("#67E8F9"));
            }
            else if (id.Contains("forge_rune"))
            {
                // Đá Cổ Ngữ Lò Rèn: Phiến đá đen khắc ấn búa lửa cam tím sử thi
                c.FillRect(8, 6, 16, 20, Hex("#312E81"));
                c.FillRect(10, 8, 12, 16, Hex("#4C1D95"));
                c.FillRect(12, 17, 8, 4, Hex("#F97316")); // Đầu búa rèn phát sáng lửa
                c.FillRect(15, 10, 2, 8, Hex("#FACC15")); // Cán búa vàng
            }
            else
            {
                // Mảnh Sắt Rèn (iron_scrap): 2 thỏi sắt thép xếp chồng ánh kim
                c.FillRect(6, 8, 16, 7, Hex("#64748B"));
                c.FillRect(8, 11, 12, 3, Hex("#CBD5E1"));
                c.FillRect(10, 15, 16, 7, Hex("#94A3B8"));
                c.FillRect(12, 18, 12, 3, Hex("#F1F5F9"));
            }

            c.ApplyOutline(OutlineCol);
            return c.ToSprite("mat_" + id, 24f);
        }

        // =========================================================================
        // 4. UI PIXEL ICONS & SLOT WATERMARK SILHOUETTES (20x20, PPU = 20)
        // =========================================================================

        private static Sprite GenerateUIIcon(string name)
        {
            var c = new PixCanvas(20, 20);
            Color sil = new Color(0.58f, 0.68f, 0.85f, 0.35f);

            switch (name)
            {
                case "close_x":
                    c.ThickLine(4, 4, 15, 15, 1, Color.white);
                    c.ThickLine(4, 15, 15, 4, 1, Color.white);
                    break;

                case "speaker_high":
                    DrawSpeakerBase(c, Hex("#38BDF8"));
                    c.Line(13, 7, 13, 12, Hex("#7DD3FC"));
                    c.Line(16, 5, 16, 14, Color.white);
                    break;

                case "speaker_low":
                    DrawSpeakerBase(c, Hex("#FBBF24"));
                    c.Line(13, 7, 13, 12, Hex("#FDE68A"));
                    break;

                case "speaker_mute":
                    DrawSpeakerBase(c, Hex("#EF4444"));
                    c.Line(13, 7, 17, 12, Hex("#FCA5A5"));
                    c.Line(13, 12, 17, 7, Hex("#FCA5A5"));
                    break;

                case "coin":
                    c.FillCircle(10, 10, 7, Hex("#F59E0B"));
                    c.FillCircle(10, 10, 5, Hex("#FACC15"));
                    c.FillRect(9, 7, 2, 6, Hex("#FEF08A"));
                    c.ApplyOutline(OutlineCol);
                    break;

                case "anvil":
                    c.FillRect(5, 4, 10, 3, Hex("#64748B"));
                    c.FillRect(8, 7, 4, 4, Hex("#94A3B8"));
                    c.FillRect(3, 11, 14, 4, Hex("#CBD5E1"));
                    c.ApplyOutline(OutlineCol);
                    break;

                case "chip":
                    c.FillRect(7, 7, 6, 6, Color.white);
                    break;

                case "lightning":
                    c.ThickLine(12, 17, 7, 10, 1, Hex("#FACC15"));
                    c.Line(7, 10, 12, 10, Color.white);
                    c.ThickLine(12, 10, 7, 3, 1, Hex("#FACC15"));
                    c.ApplyOutline(OutlineCol);
                    break;

                // Subtle Slot Silhouettes (No heavy outline so they sit softly inside empty slots)
                case "slot_weapon":
                    c.ThickLine(4, 4, 15, 15, 1, sil);
                    c.Line(4, 9, 9, 4, sil);
                    return c.ToSprite("ui_" + name, 20f);

                case "slot_head":
                    c.FillCircle(10, 11, 5, sil);
                    c.FillRect(7, 8, 6, 2, Color.clear);
                    return c.ToSprite("ui_" + name, 20f);

                case "slot_chest":
                    c.FillRect(6, 5, 8, 10, sil);
                    c.FillRect(4, 11, 12, 4, sil);
                    return c.ToSprite("ui_" + name, 20f);

                case "slot_boots":
                    c.FillRect(6, 5, 9, 4, sil);
                    c.FillRect(6, 9, 5, 6, sil);
                    return c.ToSprite("ui_" + name, 20f);

                case "slot_ring":
                    c.DrawCircleOutline(10, 9, 4, sil);
                    c.FillDiamond(10, 14, 2, sil);
                    return c.ToSprite("ui_" + name, 20f);

                case "slot_bag":
                    c.FillRect(5, 5, 10, 9, sil);
                    c.FillRect(8, 14, 4, 2, sil);
                    return c.ToSprite("ui_" + name, 20f);

                case "slot_pet":
                    c.FillCircle(10, 8, 3, sil);
                    c.FillCircle(6, 13, 1, sil);
                    c.FillCircle(9, 15, 1, sil);
                    c.FillCircle(12, 15, 1, sil);
                    c.FillCircle(14, 13, 1, sil);
                    return c.ToSprite("ui_" + name, 20f);

                default:
                    c.FillDiamond(10, 10, 6, Hex("#FACC15"));
                    c.ApplyOutline(OutlineCol);
                    break;
            }

            return c.ToSprite("ui_" + name, 20f);
        }

        private static void DrawSpeakerBase(PixCanvas c, Color col)
        {
            c.FillRect(3, 7, 3, 5, col);
            c.FillTriangle(6, 7, 10, 4, 10, 15, col);
            c.FillTriangle(6, 7, 6, 12, 10, 15, col);
        }

        private static void DrawDiagonalBlade(PixCanvas c, int x0, int y0, int x1, int y1, int halfWidth, Color main, Color shadow, Color edge)
        {
            c.ThickLine(x0, y0, x1, y1, halfWidth, shadow);
            c.ThickLine(x0, y0 + 1, x1 - 1, y1, Mathf.Max(1, halfWidth - 1), main);
            c.Line(x0, y0 + halfWidth, x1 - halfWidth, y1, edge);
            c.Plot(x1, y1, edge);
        }

        private static Color Hex(string hex)
        {
            if (ColorUtility.TryParseHtmlString(hex, out var col)) return col;
            return Color.white;
        }

        // =========================================================================
        // MINI PIXEL CANVAS RASTERIZER
        // =========================================================================
        internal sealed class PixCanvas
        {
            public readonly int w;
            public readonly int h;
            public readonly Color[] px;

            public PixCanvas(int width, int height)
            {
                w = width;
                h = height;
                px = new Color[w * h];
            }

            public void Plot(int x, int y, Color col)
            {
                if (x >= 0 && x < w && y >= 0 && y < h)
                    px[y * w + x] = col;
            }

            public void FillRect(int x, int y, int rw, int rh, Color col)
            {
                for (int yy = y; yy < y + rh; yy++)
                    for (int xx = x; xx < x + rw; xx++)
                        Plot(xx, yy, col);
            }

            public void FillCircle(int cx, int cy, int r, Color col)
            {
                int r2 = r * r;
                for (int y = cy - r; y <= cy + r; y++)
                    for (int x = cx - r; x <= cx + r; x++)
                        if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r2)
                            Plot(x, y, col);
            }

            public void DrawCircleOutline(int cx, int cy, int r, Color col)
            {
                for (int y = cy - r - 1; y <= cy + r + 1; y++)
                {
                    for (int x = cx - r - 1; x <= cx + r + 1; x++)
                    {
                        float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));
                        if (Mathf.Abs(d - r) <= 0.85f) Plot(x, y, col);
                    }
                }
            }

            public void FillEllipse(int cx, int cy, int rx, int ry, Color col)
            {
                if (rx <= 0 || ry <= 0) return;
                for (int y = cy - ry; y <= cy + ry; y++)
                {
                    for (int x = cx - rx; x <= cx + rx; x++)
                    {
                        float nx = (float)(x - cx) / (rx + 0.5f);   // +0.5 để cung tròn không bị nhú 1 điểm ở cực
                        float ny = (float)(y - cy) / (ry + 0.5f);
                        if (nx * nx + ny * ny <= 1.0f) Plot(x, y, col);
                    }
                }
            }

            public void FillDiamond(int cx, int cy, int r, Color col)
            {
                for (int y = cy - r; y <= cy + r; y++)
                    for (int x = cx - r; x <= cx + r; x++)
                        if (Mathf.Abs(x - cx) + Mathf.Abs(y - cy) <= r)
                            Plot(x, y, col);
            }

            public void FillTriangle(int x1, int y1, int x2, int y2, int x3, int y3, Color col)
            {
                int minX = Mathf.Min(x1, Mathf.Min(x2, x3));
                int maxX = Mathf.Max(x1, Mathf.Max(x2, x3));
                int minY = Mathf.Min(y1, Mathf.Min(y2, y3));
                int maxY = Mathf.Max(y1, Mathf.Max(y2, y3));

                for (int y = minY; y <= maxY; y++)
                {
                    for (int x = minX; x <= maxX; x++)
                    {
                        float d1 = Sign(x, y, x1, y1, x2, y2);
                        float d2 = Sign(x, y, x2, y2, x3, y3);
                        float d3 = Sign(x, y, x3, y3, x1, y1);
                        bool hasNeg = (d1 < 0) || (d2 < 0) || (d3 < 0);
                        bool hasPos = (d1 > 0) || (d2 > 0) || (d3 > 0);
                        if (!(hasNeg && hasPos)) Plot(x, y, col);
                    }
                }
            }

            private static float Sign(int px, int py, int x1, int y1, int x2, int y2)
            {
                return (px - x2) * (y1 - y2) - (x1 - x2) * (py - y2);
            }

            public void Line(int x0, int y0, int x1, int y1, Color col)
            {
                int dx = Mathf.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1;
                int dy = -Mathf.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1;
                int err = dx + dy;
                while (true)
                {
                    Plot(x0, y0, col);
                    if (x0 == x1 && y0 == y1) break;
                    int e2 = 2 * err;
                    if (e2 >= dy) { err += dy; x0 += sx; }
                    if (e2 <= dx) { err += dx; y0 += sy; }
                }
            }

            public void ThickLine(int x0, int y0, int x1, int y1, int radius, Color col)
            {
                int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0));
                if (steps == 0)
                {
                    FillCircle(x0, y0, radius, col);
                    return;
                }
                for (int i = 0; i <= steps; i++)
                {
                    float t = (float)i / steps;
                    int cx = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
                    int cy = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
                    for (int oy = -radius; oy <= radius; oy++)
                        for (int ox = -radius; ox <= radius; ox++)
                            if (Mathf.Abs(ox) + Mathf.Abs(oy) <= radius + 1)
                                Plot(cx + ox, cy + oy, col);
                }
            }

            public void ApplyOutline(Color outline)
            {
                var copy = (Color[])px.Clone();
                int[] dx = { -1, 1, 0, 0 };
                int[] dy = { 0, 0, -1, 1 };
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        if (copy[y * w + x].a > 0.1f) continue;
                        for (int d = 0; d < 4; d++)
                        {
                            int nx = x + dx[d];
                            int ny = y + dy[d];
                            if (nx >= 0 && nx < w && ny >= 0 && ny < h && copy[ny * w + nx].a > 0.25f)
                            {
                                px[y * w + x] = outline;
                                break;
                            }
                        }
                    }
                }
            }

            public Sprite ToSprite(string name, float ppu)
            {
                var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.SetPixels(px);
                tex.Apply();
                var spr = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), ppu);
                spr.name = name;
                return spr;
            }
        }
    }
}
