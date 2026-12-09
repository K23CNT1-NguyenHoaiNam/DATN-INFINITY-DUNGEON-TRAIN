using UnityEngine;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;
using InfiniteDungeon.UI;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(Collider2D))]
    public class WishingWellStation2D : MonoBehaviour
    {
        private int _currentWishCost = 5; // Bắt đầu từ 5 Đồng Vàng, mỗi lần tăng thêm 5 (5, 10, 15, 20...)
        private WorldPlate _namePlate;
        private WorldPlate _promptPlate;
        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;
        private SpriteRenderer _sr;

        public int CurrentWishCost => _currentWishCost;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null)
            {
                _sr.sprite = RestCarriageVisuals.GetWishingWellSprite();
                _sr.sortingOrder = 3;
            }
        }

        private void Start()
        {
            Color cyan = new Color(0.30f, 0.80f, 1f, 1f);
            _namePlate = WorldPlate.Create(transform, "WellNamePlate", new Vector3(0f, 2.45f, 0f), 15, 2.0f, 4.6f);
            _namePlate.SetContent("<color=#BAE6FD><b>GIẾNG ƯỚC NGUYỆN</b></color>", new Color(0.04f, 0.14f, 0.24f, 0.96f), cyan);

            _promptPlate = WorldPlate.Create(transform, "WellPromptPlate", new Vector3(0f, 3.15f, 0f), 15, 1.5f, 5.2f);
            _promptPlate.SetVisible(false);
            UpdatePrompt();
        }

        private void UpdatePrompt()
        {
            if (_promptPlate == null) return;
            _promptPlate.SetContent($"<color=#FCD34D><b>[E]</b></color> Thả <color=#FBBF24><b>{_currentWishCost} Vàng</b></color> để cầu nguyện",
                new Color(0.04f, 0.06f, 0.11f, 0.96f), new Color(0.98f, 0.82f, 0.25f, 1f));
        }

        private bool InteractPressed()
        {
            if (Input.GetKeyDown(KeyCode.E)) return true;
            return Input.GetKeyDown(KeyCode.F) && FloorItemPickup2D.InRangeCount == 0;
        }
        private void Update()
        {
            if (_promptPlate != null) _promptPlate.SetVisible(_isPlayerInRange && Time.timeScale > 0f);
            if (Time.timeScale <= 0f) return;

            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (InteractPressed())
                {
                    PerformWish();
                }
            }
        }

        private void PerformWish()
        {
            if (_nearbyPlayer == null || _nearbyPlayer.Run == null) return;

            var run = _nearbyPlayer.Run;
            if (run.gold < _currentWishCost)
            {
                AudioManager.Instance?.PlayPlayerHurt(false, true);
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, $"KHÔNG ĐỦ ĐỒNG VÀNG! (CẦN {_currentWishCost} VÀNG)", Color.red);
                return;
            }

            int costPaid = _currentWishCost;

            // Trừ vàng theo mức chi phí hiện tại (5, 10, 15, 20...)
            run.SpendGold(costPaid);
            AudioManager.Instance?.PlayCoinPickup();

            // Tăng giá cho lần ước nguyện tiếp theo (+5 Vàng mỗi lần)
            _currentWishCost += 5;
            UpdatePrompt();

            // Tỷ lệ phẩm cấp từ Hồ Nước Cầu Nguyện: 40% Common, 30% Uncommon, 18% Rare, 9% Epic, 3% Legendary
            var rng = new System.Random();
            float roll = Random.value;
            Rarity wishRarity = Rarity.COMMON;
            if (roll < 0.03f) wishRarity = Rarity.LEGENDARY;
            else if (roll < 0.12f) wishRarity = Rarity.EPIC;
            else if (roll < 0.30f) wishRarity = Rarity.RARE;
            else if (roll < 0.60f) wishRarity = Rarity.UNCOMMON;
            else wishRarity = Rarity.COMMON;

            InventoryItemInstance wishItem;
            if (Random.value < 0.50f)
            {
                var wpn = WeaponDatabase.RollWeaponOfRarity(rng, wishRarity);
                wishItem = InventoryItemInstance.CreateWeapon(wpn);
            }
            else
            {
                var gear = EquipmentDatabase.RollEquipmentOfRarity(rng, wishRarity);
                wishItem = InventoryItemInstance.CreateGear(gear);
            }

            // Sinh vật phẩm bay lên từ đáy hồ (giới hạn an toàn trong sàn toa nghỉ)
            Vector2 rawPos = (Vector2)transform.position + new Vector2(Random.Range(-0.8f, 0.8f), -0.6f);
            Vector2 spawnPos = new Vector2(Mathf.Clamp(rawPos.x, -3.8f, 3.8f), Mathf.Clamp(rawPos.y, -4.5f, 4.5f));
            LootDropManager.Instance?.SpawnFloorItem(spawnPos, wishItem);

            string rarityColor = wishRarity == Rarity.LEGENDARY ? "#F59E0B" : (wishRarity == Rarity.EPIC ? "#A855F7" : (wishRarity == Rarity.RARE ? "#3B82F6" : "#10B981"));
            FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position + Vector3.up * 0.8f, $"<color={rarityColor}>{wishItem.GetName()}</color>", Color.white);
            HUDManager.Instance?.ShowWaveBanner($"ƯỚC NGUYỆN -{costPaid} VÀNG\n<color={rarityColor}>{wishItem.GetName()}</color>   <size=70%>Lần sau: {_currentWishCost} Vàng</size>");
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var p = collision.GetComponent<PlayerController2D>();
            if (p != null && p.IsAlive)
            {
                _isPlayerInRange = true;
                _nearbyPlayer = p;
            }
        }

        private void OnDisable()
        {
            _isPlayerInRange = false;
            _nearbyPlayer = null;
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            var p = collision.GetComponent<PlayerController2D>();
            if (p != null && p == _nearbyPlayer)
            {
                _isPlayerInRange = false;
                _nearbyPlayer = null;
            }
        }
    }
}
