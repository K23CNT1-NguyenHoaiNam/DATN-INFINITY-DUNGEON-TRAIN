using System.Collections.Generic;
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
    public class MerchantShopStation2D : MonoBehaviour
    {
        public struct ShopItem
        {
            public InventoryItemInstance item;
            public int price;
            public bool isSold;
        }

        private List<ShopItem> _wares = new List<ShopItem>();
        private TextMeshPro _promptTmp;
        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;
        private SpriteRenderer _sr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null && _sr.sprite == null)
            {
                Texture2D tex = new Texture2D(32, 24);
                Color wood = new Color(0.45f, 0.28f, 0.12f);
                Color cloth = new Color(0.85f, 0.2f, 0.2f);
                for (int y = 0; y < 24; y++)
                {
                    for (int x = 0; x < 32; x++)
                    {
                        tex.SetPixel(x, y, y > 16 ? cloth : wood);
                    }
                }
                tex.Apply();
                _sr.sprite = Sprite.Create(tex, new Rect(0, 0, 32, 24), new Vector2(0.5f, 0.5f), 16f);
                _sr.sortingOrder = 2;
            }
        }

        private void Start()
        {
            GenerateWares();

            var promptObj = new GameObject("ShopPrompt");
            promptObj.transform.SetParent(transform, false);
            promptObj.transform.localPosition = new Vector3(0, 1.4f, 0);

            _promptTmp = promptObj.AddComponent<TextMeshPro>();
            _promptTmp.enableWordWrapping = false;
            _promptTmp.alignment = TextAlignmentOptions.Center;
            _promptTmp.fontSize = UIFontConfig.WORLD_CHEST_PROMPT_FONT_SIZE;
            if (GameFontManager.VietnameseFont != null) _promptTmp.font = GameFontManager.VietnameseFont;
            _promptTmp.sortingOrder = 15;
            _promptTmp.outlineColor = Color.black;
            _promptTmp.outlineWidth = 0.25f;

            UpdatePrompt();
        }

        private void GenerateWares()
        {
            _wares.Clear();
            var rng = new System.Random();

            // Món 1: Vũ khí ngẫu nhiên (Giá: 15 - 30 Vàng)
            var wpn = WeaponDatabase.RollWeaponOfRarity(rng, Rarity.RARE);
            _wares.Add(new ShopItem { item = InventoryItemInstance.CreateWeapon(wpn), price = 20, isSold = false });

            // Món 2: Trang bị giáp ngẫu nhiên (Giá: 12 - 25 Vàng)
            var gear = EquipmentDatabase.RollEquipmentOfRarity(rng, Rarity.RARE);
            _wares.Add(new ShopItem { item = InventoryItemInstance.CreateGear(gear), price = 15, isSold = false });

            // Món 3: Cổ vật / Trang bị Sử Thi (Giá: 35 Vàng)
            var epicGear = EquipmentDatabase.RollEquipmentOfRarity(rng, Rarity.EPIC);
            _wares.Add(new ShopItem { item = InventoryItemInstance.CreateGear(epicGear), price = 35, isSold = false });
        }

        private void UpdatePrompt()
        {
            if (_promptTmp == null) return;

            string text = "<color=#FBBF24><b>CỬA HÀNG THƯƠNG NHÂN TOA TÀU</b></color>\n";
            int availableCount = 0;
            for (int i = 0; i < _wares.Count; i++)
            {
                var w = _wares[i];
                if (!w.isSold)
                {
                    availableCount++;
                    text += $"<size=10>[Phím {i + 1}] {w.item.GetName()} ({w.price} Vàng)</size>\n";
                }
            }

            if (availableCount == 0)
            {
                text += "<size=10><color=#9CA3AF>Đã bán hết hàng!</color></size>";
            }

            _promptTmp.text = text.TrimEnd();
        }

        private void Update()
        {
            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1)) TryBuy(0);
                if (Input.GetKeyDown(KeyCode.Alpha2)) TryBuy(1);
                if (Input.GetKeyDown(KeyCode.Alpha3)) TryBuy(2);
                if (Input.GetKeyDown(KeyCode.F)) TryBuyFirstAvailable();
            }
        }

        private void TryBuyFirstAvailable()
        {
            for (int i = 0; i < _wares.Count; i++)
            {
                if (!_wares[i].isSold)
                {
                    TryBuy(i);
                    return;
                }
            }
        }

        private void TryBuy(int index)
        {
            if (index < 0 || index >= _wares.Count) return;
            var ware = _wares[index];
            if (ware.isSold)
            {
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "MÓN NÀY ĐÃ ĐƯỢC BÁN!", Color.gray);
                return;
            }

            var run = _nearbyPlayer?.Run;
            if (run == null) return;

            if (run.gold < ware.price)
            {
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, $"KHÔNG ĐỦ VÀNG! (CẦN {ware.price} VÀNG)", Color.red);
                return;
            }

            if (!run.AddToInventory(ware.item))
            {
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "TÚI ĐỒ ĐÃ ĐẦY!", Color.yellow);
                return;
            }

            // Thanh toán
            run.SpendGold(ware.price);
            ware.isSold = true;
            _wares[index] = ware;

            FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position + Vector3.up * 0.5f, $"ĐÃ MUA: {ware.item.GetName()}!", Color.green);
            HUDManager.Instance?.ShowWaveBanner($"MUA THÀNH CÔNG: {ware.item.GetName()} (-{ware.price} VÀNG)");
            UpdatePrompt();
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
