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
        private WorldPlate _namePlate;
        private WorldPlate _promptPlate;
        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;
        private SpriteRenderer _sr;

        private static int _playersInRangeCount = 0;
        public static bool IsAnyPlayerInRange => _playersInRangeCount > 0;

        private GameObject[] _pedestalObjs = new GameObject[3];
        private WorldPlate[] _priceTags = new WorldPlate[3];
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

            Color purple = new Color(0.75f, 0.45f, 0.95f, 1f);
            _namePlate = WorldPlate.Create(transform, "ShopNamePlate", new Vector3(0f, 2.45f, 0f), 15, 2.0f, 4.6f);
            _namePlate.SetContent("<color=#E9D5FF><b>THƯƠNG NHÂN BÍ ẨN</b></color>", new Color(0.16f, 0.07f, 0.26f, 0.96f), purple);

            _promptPlate = WorldPlate.Create(transform, "ShopPromptPlate", new Vector3(0f, 3.15f, 0f), 15, 1.5f, 5.2f);
            _promptPlate.SetContent("<color=#FCD34D><b>[E]</b></color> Xem cửa hàng     <color=#93C5FD><b>[1] [2] [3]</b></color> Mua nhanh",
                new Color(0.04f, 0.06f, 0.11f, 0.96f), new Color(0.98f, 0.82f, 0.25f, 1f));
            _promptPlate.SetVisible(false);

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

                var hover = ped.AddComponent<PedestalHover>();
                hover.station = this;
                hover.index = i;

                // Vật phẩm đặt trên bục
                var itemIconGo = new GameObject("DisplayItem");
                itemIconGo.transform.SetParent(ped.transform, false);
                itemIconGo.transform.localPosition = new Vector3(0, 0.42f, 0);
                var itemSr = itemIconGo.AddComponent<SpriteRenderer>();
                itemSr.sortingOrder = 6;
                itemIconGo.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
                _itemSrs[i] = itemSr;

                // Bảng giá nằm DƯỚI bục: không che vật phẩm, không đè lên Thương Nhân
                _priceTags[i] = WorldPlate.Create(ped.transform, "PricePlate", new Vector3(0f, -0.95f, 0f), 16, 1.35f, 2.0f);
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

                if (_priceTags[i] == null) continue;

                if (ware.isSold)
                {
                    _priceTags[i].SetContent("<color=#9CA3AF><b>ĐÃ BÁN</b></color>", new Color(0.08f, 0.09f, 0.12f, 0.9f), new Color(0.35f, 0.38f, 0.45f, 1f));
                }
                else if (ware.item != null)
                {
                    Color rc = ItemInfoFormatter.RarityColor(ware.item.GetRarity());
                    string rHex = ColorUtility.ToHtmlStringRGB(rc);
                    _priceTags[i].SetContent(
                        $"<color=#{rHex}><b>{ware.item.GetName()}</b></color>\n<color=#FACC15><b>{ware.price} Vàng</b></color>  <color=#93C5FD>[{i + 1}]</color>",
                        new Color(0.05f, 0.07f, 0.12f, 0.96f), rc);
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

        private bool InteractPressed()
        {
            // Phím E luôn mở cửa hàng. Phím F chỉ mở khi không có vật phẩm dưới sàn trong tầm nhặt (tránh cướp phím nhặt đồ).
            if (Input.GetKeyDown(KeyCode.E)) return true;
            return Input.GetKeyDown(KeyCode.F) && FloorItemPickup2D.InRangeCount == 0;
        }

        private void Update()
        {
            bool shopOpen = MerchantShopUI.IsAnyOpen;
            if (_promptPlate != null) _promptPlate.SetVisible(_isPlayerInRange && !shopOpen && Time.timeScale > 0f);

            if (Time.timeScale <= 0f || shopOpen || MerchantShopUI.WasClosedThisFrame) return;

            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1)) TryBuy(0);
                if (Input.GetKeyDown(KeyCode.Alpha2)) TryBuy(1);
                if (Input.GetKeyDown(KeyCode.Alpha3)) TryBuy(2);
                if (InteractPressed())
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
                AudioManager.Instance?.PlayPlayerHurt(false, true);
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "MÓN NÀY ĐÃ ĐƯỢC BÁN!", Color.gray);
                if (MerchantShopUI.IsAnyOpen) MerchantShopUI.Instance.ShowFeedback("Món hàng này đã được bán!", Color.gray);
                return;
            }

            var run = _nearbyPlayer != null ? _nearbyPlayer.Run : PlayerController2D.Instance?.Run;
            if (run == null) return;

            if (run.gold < ware.price)
            {
                AudioManager.Instance?.PlayPlayerHurt(false, true);
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, $"KHÔNG ĐỦ VÀNG! (CẦN {ware.price} VÀNG)", Color.red);
                if (MerchantShopUI.IsAnyOpen) MerchantShopUI.Instance.ShowFeedback($"KHÔNG ĐỦ VÀNG! (Cần {ware.price} Vàng)", new Color(1f, 0.42f, 0.42f));
                return;
            }

            if (!run.AddToInventory(ware.item))
            {
                AudioManager.Instance?.PlayPlayerHurt(false, true);
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "TÚI ĐỒ ĐÃ ĐẦY!", Color.yellow);
                if (MerchantShopUI.IsAnyOpen) MerchantShopUI.Instance.ShowFeedback("TÚI ĐỒ ĐÃ ĐẦY! Hãy dọn bớt ô trống trong Túi Đồ trước khi mua.", new Color(1f, 0.85f, 0.28f));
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
            if (MerchantShopUI.IsAnyOpen)
            {
                MerchantShopUI.Instance.ShowFeedback($"ĐÃ MUA THÀNH CÔNG: {ware.item.GetName()} (-{ware.price} Vàng)", new Color(0.28f, 0.95f, 0.55f));
                MerchantShopUI.Instance.RefreshShop();
            }
        }

        private void OnDisable()
        {
            if (_isPlayerInRange)
            {
                _isPlayerInRange = false;
                _playersInRangeCount = Mathf.Max(0, _playersInRangeCount - 1);
            }
            _nearbyPlayer = null;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var p = collision.GetComponent<PlayerController2D>();
            if (p != null && p.IsAlive && !_isPlayerInRange)
            {
                _isPlayerInRange = true;
                _nearbyPlayer = p;
                _playersInRangeCount++;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            var p = collision.GetComponent<PlayerController2D>();
            if (p != null && p == _nearbyPlayer && _isPlayerInRange)
            {
                _isPlayerInRange = false;
                _nearbyPlayer = null;
                _playersInRangeCount = Mathf.Max(0, _playersInRangeCount - 1);
                if (MerchantShopUI.IsAnyOpen)
                {
                    MerchantShopUI.Instance.CloseShop();
                }
            }
        }
    }

    /// <summary>Cho phép rê chuột vào bục hàng để xem mô tả vật phẩm.</summary>
    public class PedestalHover : MonoBehaviour, IWorldHoverable
    {
        public MerchantShopStation2D station;
        public int index;

        private void OnEnable() { WorldHover.Register(this); }
        private void OnDisable() { WorldHover.Unregister(this); }

        public Vector3 HoverAnchor => transform.position + Vector3.up * 0.4f;
        public float HoverRadius => 0.85f;
        public InventoryItemInstance HoverItem
        {
            get
            {
                if (station == null) return null;
                var wares = station.GetWares();
                if (index < 0 || index >= wares.Count || wares[index].isSold) return null;
                return wares[index].item;
            }
        }
    }
}