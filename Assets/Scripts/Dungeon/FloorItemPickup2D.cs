using UnityEngine;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;
using InfiniteDungeon.UI;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(Collider2D))]
    public class FloorItemPickup2D : MonoBehaviour
    {
        public InventoryItemInstance itemData;
        private SpriteRenderer _spriteRenderer;
        private TextMeshPro _labelTmp;
        private Transform _bgTransform;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void Initialize(InventoryItemInstance item)
        {
            itemData = item;
            if (item == null) return;

            // Đặt màu tương ứng với phẩm chất (Rarity)
            Color rarityCol = Color.white;
            switch (item.GetRarity())
            {
                case Rarity.COMMON: rarityCol = new Color(0.75f, 0.75f, 0.75f); break;
                case Rarity.UNCOMMON: rarityCol = new Color(0.2f, 0.85f, 0.35f); break;
                case Rarity.RARE: rarityCol = new Color(0.25f, 0.6f, 1f); break;
                case Rarity.EPIC: rarityCol = new Color(0.75f, 0.3f, 1f); break;
                case Rarity.LEGENDARY: rarityCol = new Color(1f, 0.75f, 0.15f); break;
            }

            Sprite itemSprite = null;
            switch (item.kind)
            {
                case ItemKind.WEAPON:
                    if (item.weapon != null)
                    {
                        var customSpr = Resources.Load<Sprite>($"Sprites/{item.weapon.templateId}");
                        if (customSpr != null)
                            itemSprite = customSpr;
                        else if (item.weapon.kind == WeaponKind.BOW || item.weapon.kind == WeaponKind.CROSSBOW)
                            itemSprite = Resources.Load<Sprite>("Sprites/weapon_bow");
                        else if (item.weapon.kind == WeaponKind.WAND || item.weapon.kind == WeaponKind.STAFF)
                            itemSprite = Resources.Load<Sprite>("Sprites/weapon_wand");
                        else
                            itemSprite = Resources.Load<Sprite>("Sprites/weapon_sword");
                    }
                    else
                    {
                        itemSprite = Resources.Load<Sprite>("Sprites/weapon_sword");
                    }
                    break;
                case ItemKind.GEAR:
                    if (item.gear != null)
                    {
                        var customSpr = Resources.Load<Sprite>($"Sprites/{item.gear.templateId}");
                        if (customSpr != null)
                        {
                            itemSprite = customSpr;
                        }
                        else
                        {
                            switch (item.gear.slot)
                            {
                                case EquipmentSlot.HEAD: itemSprite = Resources.Load<Sprite>("Sprites/gear_head"); break;
                                case EquipmentSlot.CHEST: itemSprite = Resources.Load<Sprite>("Sprites/gear_chest"); break;
                                case EquipmentSlot.BOOTS: itemSprite = Resources.Load<Sprite>("Sprites/gear_boots"); break;
                                case EquipmentSlot.ACCESSORY: itemSprite = Resources.Load<Sprite>("Sprites/gear_ring"); break;
                                default: itemSprite = Resources.Load<Sprite>("Sprites/gear_chest"); break;
                            }
                        }
                    }
                    else
                    {
                        itemSprite = Resources.Load<Sprite>("Sprites/gear_chest");
                    }
                    break;
                case ItemKind.PET:
                    if (item.pet != null)
                    {
                        var customPet = Resources.Load<Sprite>($"Sprites/{item.pet.id}");
                        itemSprite = customPet != null ? customPet : Resources.Load<Sprite>("Sprites/companion_pet");
                    }
                    else
                    {
                        itemSprite = Resources.Load<Sprite>("Sprites/companion_pet");
                    }
                    break;
                case ItemKind.PET_FOOD:
                    itemSprite = Resources.Load<Sprite>("Sprites/pickup_health");
                    break;
                case ItemKind.RUNE:
                    itemSprite = Resources.Load<Sprite>("Sprites/pickup_xp");
                    break;
                case ItemKind.BAG:
                    itemSprite = Resources.Load<Sprite>("Sprites/chest_closed");
                    break;
                case ItemKind.CRAFT_MATERIAL:
                    itemSprite = Resources.Load<Sprite>("Sprites/pickup_xp") ?? Resources.Load<Sprite>("Sprites/pickup_item");
                    break;
                default:
                    itemSprite = Resources.Load<Sprite>("Sprites/pickup_item");
                    break;
            }

            if (_spriteRenderer != null)
            {
                if (itemSprite != null) _spriteRenderer.sprite = itemSprite;
                _spriteRenderer.color = Color.white;
                _spriteRenderer.sortingOrder = 3;
            }

            // Tạo nhãn tên vật phẩm nổi trên sàn với font tiếng Việt sắc nét và khung nền tối ôm sát chữ
            var labelObj = new GameObject("PickupLabel");
            labelObj.transform.SetParent(transform, false);
            labelObj.transform.localPosition = new Vector3(0, 0.50f, 0);

            _labelTmp = labelObj.AddComponent<TextMeshPro>();
            _labelTmp.enableWordWrapping = false; // BẮT BUỘC: Ngăn không bao giờ rớt dòng thành cột dọc
            _labelTmp.overflowMode = TextOverflowModes.Overflow;

            var rt = labelObj.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.sizeDelta = new Vector2(25f, 2f); // Bề rộng 25 đơn vị thoải mái cho nhãn nằm ngang
                rt.pivot = new Vector2(0.5f, 0.5f);
            }

            if (GameFontManager.VietnameseFont != null) _labelTmp.font = GameFontManager.VietnameseFont;
            _labelTmp.text = item.GetName();
            _labelTmp.fontSize = UI.UIFontConfig.WORLD_FLOOR_ITEM_FONT_SIZE;
            _labelTmp.alignment = TextAlignmentOptions.Center;
            _labelTmp.color = rarityCol;
            _labelTmp.sortingOrder = 15;
            _labelTmp.outlineColor = Color.black;
            _labelTmp.outlineWidth = 0.25f;

            var bgObj = new GameObject("PickupLabelBg");
            bgObj.transform.SetParent(labelObj.transform, false);
            var bgSr = bgObj.AddComponent<SpriteRenderer>();
            bgSr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
            bgSr.color = new Color(0.04f, 0.06f, 0.10f, 0.88f);
            bgSr.sortingOrder = 14;
            _bgTransform = bgObj.transform;

            UpdateBackgroundBounds();

            // Hiệu ứng văng ra từ nguồn rơi (Drop pop arc)
            var rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                rb.drag = 4f;
            }
            rb.velocity = new Vector2(Random.Range(-1.6f, 1.6f), Random.Range(1.0f, 2.4f));
        }

        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;
        private Vector3 _startPos;
        private float _bobOffset;
        private bool _hasStartPos = false;
        private float _spawnTime = 0f;

        private void Start()
        {
            _spawnTime = Time.time;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f || itemData == null) return;

            var rb = GetComponent<Rigidbody2D>();
            if (rb != null && rb.velocity.sqrMagnitude > 0.04f)
            {
                _startPos = transform.position;
                return;
            }

            if (!_hasStartPos)
            {
                _startPos = transform.position;
                _bobOffset = Random.Range(0f, 6.28f);
                _hasStartPos = true;
                if (rb != null) rb.velocity = Vector2.zero;
            }

            // Subtle bobbing
            transform.position = _startPos + new Vector3(0, Mathf.Sin(Time.time * 3f + _bobOffset) * 0.06f, 0);

            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (Input.GetKeyDown(KeyCode.F))
                {
                    AttemptPickup();
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player.IsAlive)
            {
                _isPlayerInRange = true;
                _nearbyPlayer = player;
                UpdateLabel(true);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player == _nearbyPlayer)
            {
                _isPlayerInRange = false;
                _nearbyPlayer = null;
                UpdateLabel(false);
            }
        }

        private void UpdateLabel(bool showPrompt)
        {
            if (_labelTmp != null && itemData != null)
            {
                _labelTmp.text = showPrompt 
                    ? $"<color=#FFE040>[F]</color> Nhặt {itemData.GetName()}" 
                    : itemData.GetName();
                UpdateBackgroundBounds();
            }
        }

        private void UpdateBackgroundBounds()
        {
            if (_labelTmp == null || _bgTransform == null) return;
            _labelTmp.enableWordWrapping = false;
            _labelTmp.ForceMeshUpdate();
            float textW = _labelTmp.preferredWidth;
            float textH = _labelTmp.preferredHeight;
            _bgTransform.localPosition = new Vector3(0f, 0f, 0.05f);
            _bgTransform.localScale = new Vector3(Mathf.Max(0.8f, textW + 0.40f), Mathf.Max(0.35f, textH + 0.16f), 1f);
        }

        private void AttemptPickup()
        {
            if (_nearbyPlayer == null || _nearbyPlayer.Run == null || itemData == null) return;

            bool added = _nearbyPlayer.Run.AddToInventory(itemData);
            if (added)
            {
                HUDManager.Instance?.ShowWaveBanner($"ĐÃ NHẶT: {itemData.GetName()}!");
                Destroy(gameObject);
            }
            else
            {
                HUDManager.Instance?.ShowWaveBanner("TÚI ĐỒ ĐÃ ĐẦY! (PHÍM B ĐỂ MỞ)");
            }
        }
    }
}
