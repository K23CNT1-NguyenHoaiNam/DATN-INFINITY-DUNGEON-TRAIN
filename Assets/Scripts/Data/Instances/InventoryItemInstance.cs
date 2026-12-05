using System;
using System.Text.RegularExpressions;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data.Instances
{
    [Serializable]
    public class InventoryItemInstance
    {
        public ItemKind kind;
        public WeaponItemInstance weapon;
        public EquipmentItemInstance gear;
        public BagData bag;
        public RuneItemInstance rune;
        public PetItemInstance pet;
        public PetFoodItemInstance petFood;
        public CraftMaterialItemInstance craftMaterial;

        private static readonly Regex RarityTagRegex = new Regex(@"\s*\[(Common|Uncommon|Rare|Epic|Legendary|Trắng|Xanh lá|Xanh lam|Tím|Vàng)\]", RegexOptions.IgnoreCase);

        public static string StripRarityTags(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string cleaned = RarityTagRegex.Replace(raw, "").Trim();
            // In case of repeated nested brackets or residue
            while (cleaned.Contains("[") && cleaned.Contains("]"))
            {
                string next = RarityTagRegex.Replace(cleaned, "").Trim();
                if (next == cleaned) break;
                cleaned = next;
            }
            return cleaned;
        }

        private static readonly Regex TrailingNoteRegex = new Regex(@"\s*\(([^()]*)\)\s*$");

        /// <summary>Bỏ phần ghi chú trong ngoặc ở cuối tên, ví dụ "Kiếm A (Ẩn: +25% ST)" thành "Kiếm A".</summary>
        public static string StripNote(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string cleaned = raw;
            for (int i = 0; i < 4; i++)
            {
                var m = TrailingNoteRegex.Match(cleaned);
                if (!m.Success || m.Index == 0) break;
                cleaned = cleaned.Substring(0, m.Index);
            }
            return cleaned.Trim();
        }

        /// <summary>Lấy đặc tính ẩn từ ghi chú trong ngoặc; bỏ qua phần dịch tiếng Anh thuần túy.</summary>
        public static string ExtractNote(string raw)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string cleaned = StripRarityTags(raw);
            string result = "";
            for (int i = 0; i < 4; i++)
            {
                var m = TrailingNoteRegex.Match(cleaned);
                if (!m.Success || m.Index == 0) break;
                string note = m.Groups[1].Value.Trim();
                cleaned = cleaned.Substring(0, m.Index);

                int hidden = note.IndexOf("Ẩn:", StringComparison.Ordinal);
                if (hidden >= 0) note = note.Substring(hidden + 3).Trim();
                else if (IsPlainAscii(note)) continue;

                result = string.IsNullOrEmpty(result) ? note : note + "; " + result;
            }
            return result;
        }

        private static bool IsPlainAscii(string s)
        {
            foreach (char c in s)
            {
                if (c > 127 || char.IsDigit(c) || c == '%' || c == '+') return false;
            }
            return true;
        }

        public string GetNote()
        {
            switch (kind)
            {
                case ItemKind.WEAPON: return ExtractNote(weapon?.weaponName);
                case ItemKind.GEAR: return ExtractNote(gear?.equipmentName);
                case ItemKind.BAG: return ExtractNote(bag?.name);
                default: return "";
            }
        }

        public static InventoryItemInstance CreateWeapon(WeaponItemInstance w) => new InventoryItemInstance { kind = ItemKind.WEAPON, weapon = w };
        public static InventoryItemInstance CreateGear(EquipmentItemInstance g) => new InventoryItemInstance { kind = ItemKind.GEAR, gear = g };
        public static InventoryItemInstance CreateBag(BagData b) => new InventoryItemInstance { kind = ItemKind.BAG, bag = b };
        public static InventoryItemInstance CreateRune(RuneItemInstance r) => new InventoryItemInstance { kind = ItemKind.RUNE, rune = r };
        public static InventoryItemInstance CreatePet(PetItemInstance p) => new InventoryItemInstance { kind = ItemKind.PET, pet = p };
        public static InventoryItemInstance CreatePetFood(PetFoodItemInstance f) => new InventoryItemInstance { kind = ItemKind.PET_FOOD, petFood = f };
        public static InventoryItemInstance CreateCraftMaterial(CraftMaterialItemInstance m) => new InventoryItemInstance { kind = ItemKind.CRAFT_MATERIAL, craftMaterial = m };

        public string GetName()
        {
            switch (kind)
            {
                case ItemKind.WEAPON: return StripNote(StripRarityTags(weapon?.weaponName));
                case ItemKind.GEAR: return StripNote(StripRarityTags(gear?.equipmentName));
                case ItemKind.BAG: return StripNote(StripRarityTags(bag?.name));
                case ItemKind.RUNE: return StripRarityTags(rune?.runeName) ?? "Rune";
                case ItemKind.PET: return StripRarityTags(pet?.petName) ?? "Pet";
                case ItemKind.PET_FOOD: return StripRarityTags(petFood?.foodName) ?? "Pet Food";
                case ItemKind.CRAFT_MATERIAL: return StripRarityTags(craftMaterial?.materialName) ?? "Nguyên Liệu Rèn";
                default: return "Item";
            }
        }

        public Rarity GetRarity()
        {
            switch (kind)
            {
                case ItemKind.WEAPON: return weapon?.rarity ?? Rarity.COMMON;
                case ItemKind.GEAR: return gear?.rarity ?? Rarity.COMMON;
                case ItemKind.BAG: return bag?.rarity ?? Rarity.COMMON;
                case ItemKind.RUNE: return rune?.rarity ?? Rarity.COMMON;
                case ItemKind.PET: return pet?.rarity ?? Rarity.COMMON;
                case ItemKind.CRAFT_MATERIAL: return craftMaterial?.rarity ?? Rarity.COMMON;
                default: return Rarity.COMMON;
            }
        }

        public int GetStackCount()
        {
            if (kind == ItemKind.RUNE && rune != null) return rune.count;
            if (kind == ItemKind.PET_FOOD && petFood != null) return petFood.count;
            if (kind == ItemKind.CRAFT_MATERIAL && craftMaterial != null) return craftMaterial.count;
            return 1;
        }

        public UnityEngine.Sprite GetIcon()
        {
            switch (kind)
            {
                case ItemKind.WEAPON:
                    if (weapon != null) return PixelArtIconRegistry.GetWeaponSprite(weapon.templateId, weapon.kind);
                    break;
                case ItemKind.GEAR:
                    if (gear != null) return PixelArtIconRegistry.GetEquipmentSprite(gear.templateId, gear.slot);
                    break;
                case ItemKind.BAG:
                    if (bag != null) return PixelArtIconRegistry.GetBagSprite(bag.id, bag.rarity);
                    break;
                case ItemKind.RUNE:
                    if (rune != null) return PixelArtIconRegistry.GetRuneSprite(rune.runeType, rune.id);
                    break;
                case ItemKind.PET:
                    if (pet != null) return PixelArtIconRegistry.GetPetSprite(pet.id);
                    break;
                case ItemKind.PET_FOOD:
                    if (petFood != null) return PixelArtIconRegistry.GetPetFoodSprite(petFood.id);
                    break;
                case ItemKind.CRAFT_MATERIAL:
                    if (craftMaterial != null) return PixelArtIconRegistry.GetCraftMaterialSprite(craftMaterial.id);
                    break;
            }
            return UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/pickup_item") ?? UnityEngine.Resources.Load<UnityEngine.Sprite>("Sprites/pickup_xp");
        }
    }
}