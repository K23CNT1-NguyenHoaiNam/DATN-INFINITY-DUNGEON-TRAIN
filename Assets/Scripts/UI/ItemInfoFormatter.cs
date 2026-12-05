using System.Text;
using UnityEngine;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.UI
{
    /// <summary>
    /// Dựng nội dung mô tả vật phẩm (đặc tính ẩn, mô tả, chỉ số) dùng chung cho tooltip Túi Đồ,
    /// thẻ thông tin khi rê chuột vào vật phẩm dưới sàn và bục hàng của Thương Nhân.
    /// Tên vật phẩm luôn giữ ngắn gọn; phần mô tả chỉ xuất hiện khi rê chuột.
    /// </summary>
    public static class ItemInfoFormatter
    {
        public static string RarityHex(Rarity r)
        {
            switch (r)
            {
                case Rarity.UNCOMMON: return "#4ADE80";
                case Rarity.RARE: return "#60A5FA";
                case Rarity.EPIC: return "#C084FC";
                case Rarity.LEGENDARY: return "#FBBF24";
                default: return "#F1F5F9";
            }
        }

        public static Color RarityColor(Rarity r)
        {
            if (ColorUtility.TryParseHtmlString(RarityHex(r), out var c)) return c;
            return Color.white;
        }

        public static string RarityLabel(Rarity r)
        {
            switch (r)
            {
                case Rarity.UNCOMMON: return "Phẩm chất: Xanh lá";
                case Rarity.RARE: return "Phẩm chất: Xanh lam";
                case Rarity.EPIC: return "Phẩm chất: Tím";
                case Rarity.LEGENDARY: return "Phẩm chất: Vàng huyền thoại";
                default: return "Phẩm chất: Thường";
            }
        }

        public static string KindLabel(InventoryItemInstance item)
        {
            switch (item.kind)
            {
                case ItemKind.WEAPON: return "Vũ khí";
                case ItemKind.GEAR:
                    if (item.gear == null) return "Trang bị";
                    switch (item.gear.slot)
                    {
                        case EquipmentSlot.HEAD: return "Mũ";
                        case EquipmentSlot.CHEST: return "Giáp";
                        case EquipmentSlot.BOOTS: return "Giày";
                        case EquipmentSlot.ACCESSORY: return "Phụ kiện";
                        default: return "Trang bị";
                    }
                case ItemKind.BAG: return "Túi đồ";
                case ItemKind.RUNE: return "Cổ ngữ";
                case ItemKind.PET: return "Thú cưng";
                case ItemKind.PET_FOOD: return "Thức ăn thú cưng";
                case ItemKind.CRAFT_MATERIAL: return "Nguyên liệu rèn";
                default: return "Vật phẩm";
            }
        }

        /// <summary>Dòng tiêu đề: tên màu theo độ hiếm + loại + phẩm chất.</summary>
        public static string BuildTitle(InventoryItemInstance item)
        {
            if (item == null) return "";
            Rarity r = item.GetRarity();
            return $"<color={RarityHex(r)}>{item.GetName()}</color>\n<size=72%><color=#94A3B8>{KindLabel(item)}  -  {RarityLabel(r)}</color></size>";
        }

        public static string GetTemplateDescription(InventoryItemInstance item)
        {
            if (item == null) return "";
            switch (item.kind)
            {
                case ItemKind.WEAPON:
                    if (item.weapon != null && WeaponDatabase.Templates.TryGetValue(item.weapon.templateId ?? "", out var wt)) return wt.description;
                    break;
                case ItemKind.GEAR:
                    if (item.gear != null && EquipmentDatabase.Templates.TryGetValue(item.gear.templateId ?? "", out var et)) return et.description;
                    break;
                case ItemKind.BAG: return item.bag != null ? item.bag.description : "";
                case ItemKind.RUNE: return item.rune != null ? item.rune.description : "";
                case ItemKind.PET: return item.pet != null ? item.pet.description : "";
                case ItemKind.PET_FOOD: return item.petFood != null ? item.petFood.description : "";
                case ItemKind.CRAFT_MATERIAL: return item.craftMaterial != null ? item.craftMaterial.description : "";
            }
            return "";
        }

        public static string BuildBody(InventoryItemInstance item)
        {
            if (item == null) return "";
            var sb = new StringBuilder(256);

            string note = item.GetNote();
            if (!string.IsNullOrEmpty(note))
                sb.Append("<color=#FCD34D><b>Đặc tính:</b></color> ").Append(note).Append('\n');

            string desc = GetTemplateDescription(item);
            if (!string.IsNullOrEmpty(desc))
                sb.Append("<color=#A8B3C7>").Append(desc).Append("</color>\n");

            switch (item.kind)
            {
                case ItemKind.WEAPON:
                    if (item.weapon != null)
                    {
                        var w = item.weapon;
                        float aps = w.stats.cooldown > 0f ? 1000f / w.stats.cooldown : 1f;
                        sb.Append('\n');
                        sb.Append($"<color=#F87171>Sát thương:</color> {w.stats.damage}    <color=#34D399>Tốc đánh:</color> {aps:0.0}/s\n");
                        sb.Append($"<color=#FBBF24>Tầm:</color> {w.stats.range:0}    <color=#FDE047>Bạo kích:</color> {Mathf.RoundToInt(w.stats.critChance * 100f)}%\n");
                        sb.Append($"<color=#60A5FA>Độ bền:</color> {w.durability}/{w.maxDurability}    <color=#C084FC>Rune:</color> {w.socketedRunes.Count}/{GameConstants.GetMaxRuneSockets(w.rarity)}");
                        if (w.rarity == Rarity.LEGENDARY && w.activeSkill != null)
                            sb.Append($"\n<color=#FCD34D>[Chuột Phải] {w.activeSkill.name}:</color> {w.activeSkill.description}");
                        if (w.rarity == Rarity.LEGENDARY && w.passiveSkill != null)
                            sb.Append($"\n<color=#A7F3D0>[Nội tại] {w.passiveSkill.name}:</color> {w.passiveSkill.description}");
                    }
                    break;

                case ItemKind.GEAR:
                    if (item.gear != null)
                    {
                        var g = item.gear;
                        sb.Append('\n');
                        AppendMods(sb, g.modifiers);
                        sb.Append($"<color=#60A5FA>Độ bền:</color> {g.durability}/{g.maxDurability}    <color=#C084FC>Rune:</color> {g.socketedRunes.Count}/{GameConstants.GetMaxRuneSockets(g.rarity)}");
                        if (g.rarity == Rarity.LEGENDARY && g.passiveSkill != null)
                            sb.Append($"\n<color=#A7F3D0>[Bị động] {g.passiveSkill.name}:</color> {g.passiveSkill.description}");
                        if (g.rarity == Rarity.LEGENDARY && g.activeSkill != null)
                            sb.Append($"\n<color=#FCD34D>[Kích hoạt] {g.activeSkill.name}:</color> {g.activeSkill.description}");
                    }
                    break;

                case ItemKind.BAG:
                    if (item.bag != null)
                        sb.Append($"\n<color=#FBBF24>Dung tích:</color> {item.bag.capacity} ô    {item.bag.buffDesc}");
                    break;

                case ItemKind.RUNE:
                    if (item.rune != null)
                        sb.Append($"\n<color=#94A3B8>Số lượng:</color> {item.rune.count}/10");
                    break;

                case ItemKind.PET_FOOD:
                    if (item.petFood != null)
                        sb.Append($"\n<color=#94A3B8>Số lượng:</color> {item.petFood.count}/10");
                    break;

                case ItemKind.PET:
                    if (item.pet != null)
                        sb.Append($"\n<color=#94A3B8>Vai trò:</color> {PetRoleLabel(item.pet.role)}");
                    break;
            }

            return sb.ToString().TrimEnd('\n', ' ');
        }

        /// <summary>Phiên bản rút gọn cho thẻ rê chuột ngoài sàn (không có kỹ năng dài dòng).</summary>
        public static string BuildFull(InventoryItemInstance item)
        {
            return BuildTitle(item) + "\n" + BuildBody(item);
        }

        private static void AppendMods(StringBuilder sb, EquipmentModifier m)
        {
            if (m == null) return;
            int count = 0;
            void Line(string text)
            {
                sb.Append(text);
                count++;
                sb.Append(count % 2 == 0 ? "\n" : "    ");
            }
            if (m.modMaxHp != 0) Line($"<color=#10B981>Máu:</color> {Sign(m.modMaxHp)}");
            if (m.modArmor != 0) Line($"<color=#38BDF8>Giáp:</color> {Sign(m.modArmor)}");
            if (m.modDamage != 0f) Line($"<color=#F87171>Sát thương:</color> {SignPct(m.modDamage)}");
            if (m.modAttackSpeed != 0f) Line($"<color=#34D399>Tốc đánh:</color> {SignPct(m.modAttackSpeed)}");
            if (m.modSpeed != 0f) Line($"<color=#7DD3FC>Tốc chạy:</color> {Sign(Mathf.RoundToInt(m.modSpeed))}");
            if (m.modCritChance != 0f) Line($"<color=#FDE047>Bạo kích:</color> {SignPct(m.modCritChance)}");
            if (m.modLifeSteal != 0f) Line($"<color=#FB7185>Hút máu:</color> {SignPct(m.modLifeSteal)}");
            if (m.modArmorRegenReduction != 0f) Line($"<color=#7DD3FC>Hồi giáp:</color> -{m.modArmorRegenReduction:0.#}s");
            if (count % 2 == 1) sb.Append('\n');
        }

        private static string PetRoleLabel(PetRole role)
        {
            switch (role)
            {
                case PetRole.PROJECTILE_ATTACK: return "Tấn công tầm xa";
                case PetRole.DEBUFF_ENEMY: return "Làm yếu kẻ địch";
                case PetRole.BUFF_PLAYER: return "Hỗ trợ chủ nhân";
                default: return role.ToString();
            }
        }

        private static string Sign(int v) => v > 0 ? "+" + v : v.ToString();
        private static string SignPct(float v)
        {
            int p = Mathf.RoundToInt(v * 100f);
            return (p > 0 ? "+" : "") + p + "%";
        }
    }
}
