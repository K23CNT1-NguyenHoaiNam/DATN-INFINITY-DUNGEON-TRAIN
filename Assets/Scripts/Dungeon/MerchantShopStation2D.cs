using System.Collections.Generic;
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
    /// <summary>
    /// Cửa Hàng Thương Nhân Toa Nghỉ mô phỏng chuẩn Soul Knight (Image 3):
    /// NPC Thương nhân áo choàng xanh mòng két, mũ chóp tím nụ cười trắng bí ẩn,
    /// phía trước có 3 bục trưng bày thảm đỏ kèm bong bóng hiển thị giá tiền!
    /// </summary>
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

        private GameObject[] _pedestalObjs = new GameObject[3];
        private TextMeshPro[] _priceTags = new TextMeshPro[3];
        private SpriteRenderer[] _itemSrs = new SpriteRenderer[3];

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null)
            {
                _sr.sprite = RestCarriageVisuals.GetMerchantSprite();
                _sr.sortingOrder = 3;
            }
        }

        private void Start()
        {
            GenerateWares();
            BuildShopPedestals();

            var promptObj = new GameObject("ShopHeaderPrompt");
            promptObj.transform.SetParent(transform, false);
            promptObj.transform.localPosition = new Vector3(0, 2.35f, 0);

            _promptTmp = promptObj.AddComponent<TextMeshPro>();
            _promptTmp.enableWordWrapping = false;
            _promptTmp.alignment = TextAlignmentOptions.Center;
            _promptTmp.fontSize = 3.2f;
            _promptTmp.lineSpacing = 10f;
            if (GameFontManager.VietnameseFont != null) _promptTmp.font = GameFontManager.VietnameseFont;
            _promptTmp.sortingOrder = 15;
            _promptTmp.outlineColor = Color.black;
            _promptTmp.outlineWidth = 0.25f;
            _promptTmp.text = "<color=#C084FC><b>CỬA HÀNG THƯƠNG NHÂN BÍ ẨN</b></color>\n<size=2.0><color=#FCD34D>[E / F]</color> Xem Chi Tiết Cửa Hàng | <color=#93C5FD>[1] [2] [3]</color> Mua Nhanh</size>";

            UpdatePedestalsUI();
        }

        public List<ShopItem> GetWares() => _wares;

        private void GenerateWares()
        {
            _wares.Clear();
            var rng = new System.Random();

            // Món 1: Vũ khí ngẫu nhiên (Giá: 20 Vàng)
            var wpn = WeaponDatabase.RollWeaponOfRarity(rng, Rarity.RARE);
            _wares.Add(new ShopItem { item = InventoryItemInstance.CreateWeapon(wpn), price = 20, isSold = false });

            // Món 2: Trang bị giáp ngẫu nhiên (Giá: 15 Vàng)
            var gear = EquipmentDatabase.RollEquipmentOfRarity(rng, Rarity.RARE);
            _wares.Add(new ShopItem { item = InventoryItemInstance.CreateGear(gear), price = 15, isSold = false });

            // Món 3: Cổ vật / Trang bị Sử Thi (Giá: 35 Vàng)
            var epicGear = EquipmentDatabase.RollEquipmentOfRarity(rng, Rarity.EPIC);
            _wares.Add(new ShopItem { item = InventoryItemInstance.CreateGear(epicGear), price = 35, isSold = false });
        }

        private void BuildShopPedestals()
        {
            // Bố trí 3 bục phía trước mặt Thương Nhân: Trái (-2.1), Giữa (0), Phải (2.1)
            float[] xOffsets = { -2.1f, 0f, 2.1f };

            for (int i = 0; i < 3; i++)
            {
                var ped = new GameObject($"Pedestal_{i}");
                ped.transform.SetParent(transform, false);
                ped.transform.localPosition = new Vector3(xOffsets[i], -1.15f, 0f);

                var pedSr = ped.AddComponent<SpriteRenderer>();
                pedSr.sprite = RestCarriageVisuals.GetPedestalSprite();
                pedSr.sortingOrder = 4;
                _pedestalObjs[i] = ped;

                // Vật phẩm đặt trên bục
                var itemIconGo = new GameObject("DisplayItem");
                itemIconGo.transform.SetParent(ped.transform, false);
                itemIconGo.transform.localPosition = new Vector3(0, 0.40f, 0);
                var itemSr = itemIconGo.AddComponent<SpriteRenderer>();
                itemSr.sortingOrder = 6;
                itemIconGo.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
                _itemSrs[i] = itemSr;

                // Bảng thông tin vật phẩm và giá tiền nhỏ gọn, căn giữa, không bị che/đè chữ
                var priceGo = new GameObject("PriceTagBubble");
                priceGo.transform.SetParent(ped.transform, false);
                priceGo.transform.localPosition = new Vector3(0, 0.85f, 0);
                var priceTmp = priceGo.AddComponent<TextMeshPro>();
                priceTmp.rectTransform.sizeDelta = new Vector2(1.95f, 1.4f);
                priceTmp.rectTransform.pivot = new Vector2(0.5f, 0f);
                priceTmp.enableWordWrapping = true;
                priceTmp.alignment = TextAlignmentOptions.Top;
                priceTmp.fontSize = 1.35f;
                priceTmp.lineSpacing = -5f;
                if (GameFontManager.VietnameseFont != null) priceTmp.font = GameFontManager.VietnameseFont;
                priceTmp.sortingOrder = 16;
                priceTmp.outlineColor = Color.black;
                priceTmp.outlineWidth = 0.25f;
                _priceTags[i] = priceTmp;
            }
        }

        private void UpdatePedestalsUI()
        {
            for (int i = 0; i < _wares.Count && i < 3; i++)
            {
                var ware = _wares[i];
                if (_itemSrs[i] != null)
                {
                    _itemSrs[i].sprite = ware.item?.GetIcon();
                    _itemSrs[i].color = ware.isSold ? new Color(0.4f, 0.4f, 0.4f, 0.4f) : Color.white;
                }

                if (_priceTags[i] != null)
                {
                    if (ware.isSold)
                    {
                        _priceTags[i].text = "<color=#9CA3AF><b>[ĐÃ BÁN]</b></color>";
                    }
                    else if (ware.item != null)
                    {
                        string rHex = ColorUtility.ToHtmlStringRGB(GetRarityColor(ware.item.GetRarity()));
                        string statBrief = "";
                        if (ware.item.kind == ItemKind.WEAPON && ware.item.weapon != null)
                        {
                            statBrief = $"ST: <color=#EF4444>{ware.item.weapon.stats.damage}</color> | Bền: {ware.item.weapon.durability}";
                        }
                        else if (ware.item.kind == ItemKind.GEAR && ware.item.gear != null)
                        {
                            if (ware.item.gear.modifiers != null && ware.item.gear.modifiers.modArmor > 0)
                                statBrief = $"Giáp: <color=#38BDF8>+{ware.item.gear.modifiers.modArmor}</color>";
                            else if (ware.item.gear.modifiers != null && ware.item.gear.modifiers.modMaxHp > 0)
                                statBrief = $"Máu: <color=#10B981>+{ware.item.gear.modifiers.modMaxHp}</color>";
                            else
                                statBrief = "Trang Bị";
                        }

                        _priceTags[i].text = $"<color=#{rHex}><b>{ware.item.GetName()}</b></color>\n" +
                                             $"<size=1.1><color=#CBD5E1>{statBrief}</color></size>\n" +
                                             $"<size=1.25><color=#FACC15>💰 <b>{ware.price} Vàng</b></color></size>\n" +
                                             $"<size=1.0><color=#93C5FD>[Phím {i + 1}]</color></size>";
                    }
                }
            }
        }

        private Color GetRarityColor(Rarity r)
        {
            switch (r)
            {
                case Rarity.UNCOMMON: return new Color(0.25f, 0.95f, 0.35f);
                case Rarity.RARE: return new Color(0.25f, 0.65f, 1f);
                case Rarity.EPIC: return new Color(0.75f, 0.3f, 1f);
                case Rarity.LEGENDARY: return new Color(1f, 0.65f, 0.15f);
                default: return Color.white;
            }
        }

        private void Update()
        {
            if (MerchantShopUI.Instance != null && MerchantShopUI.Instance.IsOpen) return;

            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1)) TryBuy(0);
                if (Input.GetKeyDown(KeyCode.Alpha2)) TryBuy(1);
                if (Input.GetKeyDown(KeyCode.Alpha3)) TryBuy(2);
                if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.E))
                {
                    MerchantShopUI.Instance?.OpenShop(this);
                }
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

        public void TryBuy(int index)
        {
            if (index < 0 || index >= _wares.Count) return;
            var ware = _wares[index];
            if (ware.isSold)
            {
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "MÓN NÀY ĐÃ ĐƯỢC BÁN!", Color.gray);
                return;
            }

            var run = _nearbyPlayer != null ? _nearbyPlayer.Run : PlayerController2D.Instance?.Run;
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

            AudioManager.Instance?.PlayCoinPickup();
            FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position + Vector3.up * 0.5f, $"ĐÃ MUA: {ware.item.GetName()}!", Color.green);
            HUDManager.Instance?.ShowWaveBanner($"MUA THÀNH CÔNG: {ware.item.GetName()} (-{ware.price} VÀNG)");
            UpdatePedestalsUI();
            MerchantShopUI.Instance?.RefreshShop();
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
                if (MerchantShopUI.Instance != null && MerchantShopUI.Instance.IsOpen)
                {
                    MerchantShopUI.Instance.CloseShop();
                }
            }
        }
    }
}
