using UnityEngine;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;
using InfiniteDungeon.UI;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(Collider2D))]
    public class WishingWellStation2D : MonoBehaviour
    {
        public int wishCost = 1; // 1 Đồng Vàng / 1 lượt cầu nguyện
        private TextMeshPro _promptTmp;
        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;
        private SpriteRenderer _sr;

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
            var promptObj = new GameObject("WellPrompt");
            promptObj.transform.SetParent(transform, false);
            promptObj.transform.localPosition = new Vector3(0, 2.1f, 0);

            _promptTmp = promptObj.AddComponent<TextMeshPro>();
            _promptTmp.enableWordWrapping = false;
            _promptTmp.alignment = TextAlignmentOptions.Center;
            _promptTmp.fontSize = UIFontConfig.WORLD_CHEST_PROMPT_FONT_SIZE + 1;
            if (GameFontManager.VietnameseFont != null) _promptTmp.font = GameFontManager.VietnameseFont;
            _promptTmp.sortingOrder = 15;
            _promptTmp.outlineColor = Color.black;
            _promptTmp.outlineWidth = 0.25f;

            UpdatePrompt();
        }

        private void UpdatePrompt()
        {
            if (_promptTmp == null) return;
            _promptTmp.text = "<color=#38BDF8><b>GIẾNG ƯỚC NGUYỆN MA THUẬT</b></color>\n<size=11><color=#FCD34D>[E / F]</color> Thả 1 Đồng Vàng / Lượt Cầu Nguyện</size>";
        }

        private void Update()
        {
            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.E))
                {
                    PerformWish();
                }
            }
        }

        private void PerformWish()
        {
            if (_nearbyPlayer == null || _nearbyPlayer.Run == null) return;

            var run = _nearbyPlayer.Run;
            if (run.gold < wishCost)
            {
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "KHÔNG ĐỦ ĐỒNG VÀNG! (CẦN 1 VÀNG)", Color.red);
                return;
            }

            // Trừ 1 đồng vàng
            run.SpendGold(wishCost);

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

            // Sinh vật phẩm bay lên từ đáy hồ
            Vector2 spawnPos = (Vector2)transform.position + new Vector2(Random.Range(-0.8f, 0.8f), -0.6f);
            LootDropManager.Instance?.SpawnFloorItem(spawnPos, wishItem);

            string rarityColor = wishRarity == Rarity.LEGENDARY ? "#F59E0B" : (wishRarity == Rarity.EPIC ? "#A855F7" : (wishRarity == Rarity.RARE ? "#3B82F6" : "#10B981"));
            FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position + Vector3.up * 0.8f, $"<color={rarityColor}>HỒ NƯỚC BAN TẶNG: {wishItem.GetName()} [{wishRarity}]!</color>", Color.white);
            HUDManager.Instance?.ShowWaveBanner($"CẦU NGUYỆN THÀNH CÔNG: NHẬN {wishItem.GetName()} [{wishRarity}]!");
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
