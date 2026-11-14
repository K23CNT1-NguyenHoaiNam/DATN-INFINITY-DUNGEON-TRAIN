using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.UI
{
    public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
    {
        public Image itemIcon;
        public Image borderImage;
        public Slider durabilitySlider;
        public TextMeshProUGUI stackText;

        public int slotIndex = -1;
        public EquipmentSlot equipmentSlot = EquipmentSlot.WEAPON;
        public bool isEquipmentSlot = false;
        public bool isPetSlot = false;
        public int petSlotIndex = 0;

        private InventoryItemInstance _currentItem;

        public InventoryItemInstance CurrentItem => _currentItem;

        public void SetItem(InventoryItemInstance item)
        {
            _currentItem = item;
            if (item == null)
            {
                if (itemIcon != null) itemIcon.gameObject.SetActive(false);
                if (durabilitySlider != null) durabilitySlider.gameObject.SetActive(false);
                if (stackText != null) stackText.gameObject.SetActive(false);
                if (borderImage != null) borderImage.color = new Color(0.2f, 0.2f, 0.25f);
                return;
            }

            if (itemIcon != null)
            {
                itemIcon.gameObject.SetActive(true);
                if (itemIcon.sprite == null)
                {
                    itemIcon.sprite = Resources.Load<Sprite>("Sprites/pickup_item");
                }

                switch (item.kind)
                {
                    case ItemKind.WEAPON:
                        if (item.weapon != null)
                        {
                            var customSpr = Resources.Load<Sprite>($"Sprites/{item.weapon.templateId}");
                            if (customSpr != null)
                                itemIcon.sprite = customSpr;
                            else if (item.weapon.kind == WeaponKind.BOW || item.weapon.kind == WeaponKind.CROSSBOW)
                                itemIcon.sprite = Resources.Load<Sprite>("Sprites/weapon_bow");
                            else if (item.weapon.kind == WeaponKind.WAND || item.weapon.kind == WeaponKind.STAFF)
                                itemIcon.sprite = Resources.Load<Sprite>("Sprites/weapon_wand");
                            else
                                itemIcon.sprite = Resources.Load<Sprite>("Sprites/weapon_sword");
                        }
                        else
                        {
                            itemIcon.sprite = Resources.Load<Sprite>("Sprites/weapon_sword");
                        }
                        itemIcon.color = Color.white;
                        break;
                    case ItemKind.GEAR:
                        if (item.gear != null)
                        {
                            var customSpr = Resources.Load<Sprite>($"Sprites/{item.gear.templateId}");
                            if (customSpr != null)
                            {
                                itemIcon.sprite = customSpr;
                            }
                            else
                            {
                                switch (item.gear.slot)
                                {
                                    case EquipmentSlot.HEAD: itemIcon.sprite = Resources.Load<Sprite>("Sprites/gear_head"); break;
                                    case EquipmentSlot.CHEST: itemIcon.sprite = Resources.Load<Sprite>("Sprites/gear_chest"); break;
                                    case EquipmentSlot.BOOTS: itemIcon.sprite = Resources.Load<Sprite>("Sprites/gear_boots"); break;
                                    case EquipmentSlot.ACCESSORY: itemIcon.sprite = Resources.Load<Sprite>("Sprites/gear_ring"); break;
                                    default: itemIcon.sprite = Resources.Load<Sprite>("Sprites/gear_chest"); break;
                                }
                            }
                        }
                        else
                        {
                            itemIcon.sprite = Resources.Load<Sprite>("Sprites/gear_chest");
                        }
                        itemIcon.color = Color.white;
                        break;
                    case ItemKind.RUNE:
                        itemIcon.sprite = Resources.Load<Sprite>("Sprites/pickup_xp");
                        itemIcon.color = Color.white;
                        break;
                    case ItemKind.PET:
                        if (item.pet != null)
                        {
                            var ps = Resources.Load<Sprite>($"Sprites/{item.pet.id}");
                            itemIcon.sprite = ps ?? Resources.Load<Sprite>("Sprites/companion_pet");
                        }
                        else
                        {
                            itemIcon.sprite = Resources.Load<Sprite>("Sprites/companion_pet");
                        }
                        itemIcon.color = Color.white;
                        break;
                    case ItemKind.BAG:
                        itemIcon.sprite = Resources.Load<Sprite>("Sprites/chest_closed");
                        itemIcon.color = Color.white;
                        break;
                    case ItemKind.PET_FOOD:
                        itemIcon.sprite = Resources.Load<Sprite>("Sprites/pickup_health") ?? itemIcon.sprite;
                        itemIcon.color = Color.white;
                        break;
                    default:
                        itemIcon.sprite = Resources.Load<Sprite>("Sprites/pickup_item");
                        itemIcon.color = Color.white;
                        break;
                }
            }

            // Set rarity border color
            if (borderImage != null)
            {
                borderImage.color = GetRarityColor(item.GetRarity());
            }

            // Durability bar for weapons & gear
            if (durabilitySlider != null)
            {
                if (item.kind == ItemKind.WEAPON && item.weapon != null)
                {
                    durabilitySlider.gameObject.SetActive(true);
                    durabilitySlider.value = (float)item.weapon.durability / Mathf.Max(1, item.weapon.maxDurability);
                }
                else if (item.kind == ItemKind.GEAR && item.gear != null)
                {
                    durabilitySlider.gameObject.SetActive(true);
                    durabilitySlider.value = (float)item.gear.durability / Mathf.Max(1, item.gear.maxDurability);
                }
                else
                {
                    durabilitySlider.gameObject.SetActive(false);
                }
            }

            // Stack text badge for Runes & Pet Foods
            if (stackText != null)
            {
                int count = item.GetStackCount();
                if (count > 1)
                {
                    stackText.gameObject.SetActive(true);
                    stackText.text = $"x{count}";
                }
                else
                {
                    stackText.gameObject.SetActive(false);
                }
            }
        }

        private Color GetRarityColor(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.UNCOMMON: return new Color(0.25f, 0.95f, 0.35f);
                case Rarity.RARE: return new Color(0.25f, 0.65f, 1f);
                case Rarity.EPIC: return new Color(0.75f, 0.3f, 1f);
                case Rarity.LEGENDARY: return new Color(1f, 0.65f, 0.15f);
                default: return Color.white;
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_currentItem == null) return;
            InventoryUI.Instance?.StartDragging(this);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_currentItem == null) return;
            InventoryUI.Instance?.UpdateDragging(eventData.position);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_currentItem == null) return;
            InventoryUI.Instance?.EndDragging(eventData);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Right)
            {
                InventoryUI.Instance?.OnRightClickSlot(this);
            }
            else if (eventData.button == PointerEventData.InputButton.Left)
            {
                InventoryUI.Instance?.OnLeftClickSlot(this);
            }
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (_currentItem != null)
            {
                InventoryUI.Instance?.ShowTooltip(_currentItem);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            InventoryUI.Instance?.HideTooltip();
        }
    }
}
