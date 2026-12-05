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
                if (itemIcon != null)
                {
                    // Ô trang bị trống: hiện bóng mờ (silhouette) gợi ý loại đồ cần đặt vào
                    if (isEquipmentSlot || isPetSlot)
                    {
                        itemIcon.gameObject.SetActive(true);
                        itemIcon.sprite = isPetSlot ? PixelArtIconRegistry.GetUIIcon("slot_pet") : PixelArtIconRegistry.GetSlotPlaceholderSprite(equipmentSlot);
                        itemIcon.color = Color.white;
                        itemIcon.preserveAspect = true;
                    }
                    else itemIcon.gameObject.SetActive(false);
                }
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

                itemIcon.sprite = item.GetIcon();
                itemIcon.color = Color.white;
                itemIcon.preserveAspect = true;
            }

            // Set rarity border color
            if (borderImage != null)
            {
                borderImage.color = GetRarityColor(item.GetRarity());
                var bo = borderImage.GetComponent<Outline>();
                if (bo == null) bo = borderImage.gameObject.AddComponent<Outline>();
                bo.effectColor = new Color(0.04f, 0.05f, 0.09f, 1f);
                bo.effectDistance = new Vector2(1.5f, -1.5f);
            }

            // Durability bar for weapons & gear
            if (durabilitySlider != null)
            {
                if (item.kind == ItemKind.WEAPON && item.weapon != null)
                {
                    durabilitySlider.gameObject.SetActive(true);
                    durabilitySlider.value = (float)item.weapon.durability / Mathf.Max(1, item.weapon.maxDurability);
                    TintDurability(durabilitySlider.value);
                }
                else if (item.kind == ItemKind.GEAR && item.gear != null)
                {
                    durabilitySlider.gameObject.SetActive(true);
                    durabilitySlider.value = (float)item.gear.durability / Mathf.Max(1, item.gear.maxDurability);
                    TintDurability(durabilitySlider.value);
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

        private void TintDurability(float v)
        {
            if (durabilitySlider == null || durabilitySlider.fillRect == null) return;
            var fi = durabilitySlider.fillRect.GetComponent<Image>();
            if (fi != null) fi.color = v > 0.5f ? new Color(0.25f, 0.85f, 0.4f) : (v > 0.25f ? new Color(0.98f, 0.8f, 0.2f) : new Color(0.95f, 0.25f, 0.25f));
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
