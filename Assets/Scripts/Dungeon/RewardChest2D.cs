using UnityEngine;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(Collider2D))]
    public class RewardChest2D : MonoBehaviour
    {
        public Sprite closedSprite;
        public Sprite openSprite;

        private SpriteRenderer _sr;
        private bool _isOpened = false;

        private TMPro.TextMeshPro _promptTmp;
        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (closedSprite == null) closedSprite = Resources.Load<Sprite>("Sprites/chest_closed");
            if (openSprite == null) openSprite = Resources.Load<Sprite>("Sprites/chest_open");
            if (closedSprite != null && _sr != null)
            {
                _sr.sprite = closedSprite;
                _sr.color = Color.white;
                _sr.sortingOrder = 3;
            }
        }

        private void Start()
        {
            if (_promptTmp == null)
            {
                var promptObj = new GameObject("ChestPrompt");
                promptObj.transform.SetParent(transform, false);
                promptObj.transform.localPosition = new Vector3(0, 0.95f, 0);

                _promptTmp = promptObj.AddComponent<TMPro.TextMeshPro>();
                _promptTmp.enableWordWrapping = false;
                _promptTmp.overflowMode = TMPro.TextOverflowModes.Overflow;
                var rt = promptObj.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.sizeDelta = new Vector2(20f, 2f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                }
                if (UI.GameFontManager.VietnameseFont != null) _promptTmp.font = UI.GameFontManager.VietnameseFont;
                _promptTmp.text = "<color=#FCD34D><b>[F]</b></color> Mở Rương Báu";
                _promptTmp.fontSize = UI.UIFontConfig.WORLD_CHEST_PROMPT_FONT_SIZE;
                _promptTmp.alignment = TMPro.TextAlignmentOptions.Center;
                _promptTmp.sortingOrder = 15;
                _promptTmp.outlineColor = Color.black;
                _promptTmp.outlineWidth = 0.25f;

                // Khung viền nền tối nổi bật ôm sát chữ
                var bgObj = new GameObject("PromptBg");
                bgObj.transform.SetParent(promptObj.transform, false);
                var bgSr = bgObj.AddComponent<SpriteRenderer>();
                bgSr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
                bgSr.color = new Color(0.04f, 0.07f, 0.12f, 0.88f);
                bgSr.sortingOrder = 14;

                _promptTmp.ForceMeshUpdate();
                float textW = _promptTmp.preferredWidth;
                float textH = _promptTmp.preferredHeight;
                bgObj.transform.localPosition = new Vector3(0f, 0f, 0.05f);
                bgObj.transform.localScale = new Vector3(Mathf.Max(1.0f, textW + 0.40f), Mathf.Max(0.35f, textH + 0.16f), 1f);

                promptObj.SetActive(false);
            }
        }

        private void Update()
        {
            if (_isOpened || Time.timeScale <= 0f) return;

            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (Input.GetKeyDown(KeyCode.F))
                {
                    OpenChest(_nearbyPlayer);
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (_isOpened) return;
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player.IsAlive)
            {
                _isPlayerInRange = true;
                _nearbyPlayer = player;
                if (_promptTmp != null) _promptTmp.gameObject.SetActive(true);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player == _nearbyPlayer)
            {
                _isPlayerInRange = false;
                _nearbyPlayer = null;
                if (_promptTmp != null) _promptTmp.gameObject.SetActive(false);
            }
        }

        public void OpenChest(PlayerController2D player)
        {
            if (_isOpened) return;
            _isOpened = true;
            if (_promptTmp != null) _promptTmp.gameObject.SetActive(false);

            AudioManager.Instance?.PlayChestOpen();

            if (_sr != null)
            {
                if (openSprite == null) openSprite = Resources.Load<Sprite>("Sprites/chest_open");
                if (openSprite != null) _sr.sprite = openSprite;
                _sr.color = Color.white;
            }

            var run = player.Run;
            int carriage = CarriageManager.Instance != null ? CarriageManager.Instance.currentCarriage : 1;
            var rng = new System.Random();

            // Kiểm tra quy tắc: Ưu tiên rơi ra vũ khí từ rương nếu vũ khí trên người chơi đang sử dụng còn <= 50% độ bền
            bool weaponLowDurability = false;
            if (run != null)
            {
                if (run.equippedWeapon == null)
                {
                    weaponLowDurability = true;
                }
                else if (run.equippedWeapon.durability <= run.equippedWeapon.maxDurability * 0.5f)
                {
                    weaponLowDurability = true;
                }
            }

            // Số lượng vật phẩm rơi từ rương: từ 0 đến 5 vật phẩm
            // Tỷ lệ phẩm cấp vũ khí/trang bị: Trắng 40%, Xanh lá 30%, Xanh lam 15%, Tím 10%, Vàng 5%
            int maxChestItems = rng.Next(2, 6); // Rơi 2 đến 5 vật phẩm
            int currentDropped = 0;

            // 1. Rơi vũ khí (chắc chắn rơi nếu vũ khí hỏng, bình thường theo xác suất)
            float weaponDropChance = weaponLowDurability ? 1.0f : 0.50f;
            if (currentDropped < maxChestItems && Random.value < weaponDropChance)
            {
                var weapon = WeaponDatabase.RollWeaponForChest(rng);
                Vector2 dropOffset = new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItem((Vector2)transform.position + dropOffset, InventoryItemInstance.CreateWeapon(weapon));
                currentDropped++;
            }

            // 2. Rơi trang bị (giáp, mũ, giày, nhẫn) theo tỷ lệ 40% Trắng / 30% Xanh lá / 15% Lam / 10% Tím / 5% Vàng
            if (currentDropped < maxChestItems)
            {
                var gear = EquipmentDatabase.RollEquipmentForChest(rng);
                Vector2 gearOffset = new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItem((Vector2)transform.position + gearOffset, InventoryItemInstance.CreateGear(gear));
                currentDropped++;
            }

            // 3. Rơi Túi Đồ (Bag / Balo mở rộng sức chứa hành trang)
            bool needsBagUpgrade = run == null || run.equippedBag == null || run.equippedBag.rarity < Rarity.RARE;
            float bagDropChance = needsBagUpgrade ? 0.40f : 0.20f;
            if (currentDropped < maxChestItems && Random.value < bagDropChance)
            {
                var bag = EquipmentDatabase.RollBagDrop(rng, carriage);
                if (bag != null)
                {
                    Vector2 bagOffset = new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 0.5f));
                    LootDropManager.Instance?.SpawnFloorItem((Vector2)transform.position + bagOffset, InventoryItemInstance.CreateBag(bag));
                    currentDropped++;
                }
            }

            // 4. Rơi Rune ngẫu nhiên
            if (currentDropped < maxChestItems && Random.value < 0.70f)
            {
                var rune = RuneDatabase.RollRuneDrop(rng, carriage);
                Vector2 runeOffset = new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItem((Vector2)transform.position + runeOffset, InventoryItemInstance.CreateRune(rune));
                currentDropped++;
            }

            // 4b. Rơi Đồng Vàng từ rương báu: ~10, 15 đồng / 50% tỉ lệ ra
            if (Random.value < 0.50f)
            {
                int chestGold = Random.Range(10, 16); // 10 đến 15 đồng vàng
                Vector2 goldOffset = new Vector2(Random.Range(-0.8f, 0.8f), -0.6f);
                LootDropManager.Instance?.SpawnGold((Vector2)transform.position + goldOffset, chestGold);
            }

            // 5. Rơi Thức ăn cho Pet
            if (currentDropped < maxChestItems && Random.value < 0.60f)
            {
                var food = PetDatabase.RollPetFoodDrop(rng);
                Vector2 foodOffset = new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItem((Vector2)transform.position + foodOffset, InventoryItemInstance.CreatePetFood(food));
                currentDropped++;
            }

            // 6. Rơi Pet đồng hành nếu may mắn
            if (currentDropped < maxChestItems && Random.value < 0.25f)
            {
                var pet = PetDatabase.RollPetDrop(rng, carriage);
                Vector2 petOffset = new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(-1.5f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItem((Vector2)transform.position + petOffset, InventoryItemInstance.CreatePet(pet));
                currentDropped++;
            }

            // 7. Rơi tinh thể XP và Máu bổ trợ
            for (int i = 0; i < 4; i++)
            {
                Vector2 xpOffset = new Vector2(Random.Range(-1.8f, 1.8f), Random.Range(-1.8f, 0.8f));
                LootDropManager.Instance?.DropEnemyLoot((Vector2)transform.position + xpOffset, 15, false);
            }
        }
    }
}
