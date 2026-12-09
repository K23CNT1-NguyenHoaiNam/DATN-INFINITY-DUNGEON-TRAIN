using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Dungeon;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.UI
{
    public class MerchantShopUI : MonoBehaviour
    {
        private static MerchantShopUI _instance;
        public static MerchantShopUI Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<MerchantShopUI>(true);
                    if (_instance == null)
                    {
                        var canvas = FindObjectOfType<Canvas>();
                        if (canvas != null)
                        {
                            var go = new GameObject("MerchantShopUI", typeof(RectTransform), typeof(MerchantShopUI));
                            go.transform.SetParent(canvas.transform, false);
                            _instance = go.GetComponent<MerchantShopUI>();
                        }
                    }
                }
                return _instance;
            }
        }

        private GameObject _modalRoot;
        private TextMeshProUGUI _goldText;
        private TextMeshProUGUI _feedbackText;
        private MerchantShopStation2D _shopStation;
        private bool _isOpen = false;

        private GameObject[] _cardGos = new GameObject[3];
        private Image[] _iconImgs = new Image[3];
        private Outline[] _borderOutlines = new Outline[3];
        private TextMeshProUGUI[] _titleTexts = new TextMeshProUGUI[3];
        private TextMeshProUGUI[] _typeTexts = new TextMeshProUGUI[3];
        private TextMeshProUGUI[] _statsTexts = new TextMeshProUGUI[3];
        private TextMeshProUGUI[] _priceTexts = new TextMeshProUGUI[3];
        private Button[] _buyButtons = new Button[3];
        private TextMeshProUGUI[] _buyBtnTexts = new TextMeshProUGUI[3];
        private Image[] _buyBtnBgs = new Image[3];

        public bool IsOpen => _isOpen;
        private int _openFrame = -1;
        public int LastClosedFrame { get; private set; } = -1;
        public static bool IsAnyOpen => _instance != null && _instance._isOpen;
        public static bool WasClosedThisFrame => _instance != null && _instance.LastClosedFrame == Time.frameCount;

        private void Awake()
        {
            if (_instance == null) _instance = this;
        }

        private void Update()
        {
            if (!_isOpen) return;
            if (Time.frameCount == _openFrame) return; // tránh đóng ngay trong khung hình vừa mở bằng cùng phím E/F

            // Phím tắt mua nhanh [1], [2], [3]
            if (Input.GetKeyDown(KeyCode.Alpha1)) OnBuyClicked(0);
            if (Input.GetKeyDown(KeyCode.Alpha2)) OnBuyClicked(1);
            if (Input.GetKeyDown(KeyCode.Alpha3)) OnBuyClicked(2);

            // Phím đóng [ESC], [F], [E]
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.E))
            {
                CloseShop();
            }
        }

        public void OpenShop(MerchantShopStation2D station)
        {
            _shopStation = station;
            EnsureUI();

            _isOpen = true;
            _openFrame = Time.frameCount;
            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();

            Time.timeScale = 0f;
            if (_feedbackText != null) _feedbackText.text = "";
            RefreshShop();
        }

        public void ShowFeedback(string message, Color color)
        {
            if (_feedbackText == null) return;
            _feedbackText.text = message ?? "";
            _feedbackText.color = color;
        }

        public void CloseShop()
        {
            _isOpen = false;
            LastClosedFrame = Time.frameCount;
            if (_modalRoot != null) _modalRoot.SetActive(false);
            Time.timeScale = 1f;
        }

        public void RefreshShop()
        {
            if (_modalRoot == null || !_isOpen || _shopStation == null) return;

            var player = PlayerController2D.Instance;
            int playerGold = player != null && player.Run != null ? player.Run.gold : 0;

            if (_goldText != null)
            {
                _goldText.text = $"Tiền vàng của bạn: <b><color=#FCD34D>{playerGold} Vàng</color></b> | Bấm [1], [2], [3] hoặc nhấp Mua";
            }

            var wares = _shopStation.GetWares();
            for (int i = 0; i < 3; i++)
            {
                if (i >= wares.Count || wares[i].item == null)
                {
                    if (_cardGos[i] != null) _cardGos[i].SetActive(false);
                    continue;
                }

                if (_cardGos[i] != null) _cardGos[i].SetActive(true);
                var ware = wares[i];
                var item = ware.item;
                var rarity = item.GetRarity();
                Color rColor = GetRarityColor(rarity);

                // Icon & Border
                if (_iconImgs[i] != null)
                {
                    _iconImgs[i].sprite = item.GetIcon();
                    _iconImgs[i].color = ware.isSold ? new Color(0.35f, 0.35f, 0.35f, 0.5f) : Color.white;
                }
                if (_borderOutlines[i] != null)
                {
                    _borderOutlines[i].effectColor = ware.isSold ? new Color(0.28f, 0.30f, 0.36f, 0.65f) : rColor;
                }

                // Title & Type
                if (_titleTexts[i] != null)
                {
                    _titleTexts[i].text = item.GetName();
                    _titleTexts[i].color = ware.isSold ? Color.gray : rColor;
                }
                if (_typeTexts[i] != null)
                {
                    string slotStr = "";
                    if (item.kind == ItemKind.WEAPON && item.weapon != null) slotStr = $"Vũ Khí / {item.weapon.kind}";
                    else if (item.kind == ItemKind.GEAR && item.gear != null) slotStr = $"Trang Bị / {item.gear.slot}";
                    else slotStr = item.kind.ToString();
                    _typeTexts[i].text = $"[{rarity}] • {slotStr}";
                }

                // Stats & Description Box
                if (_statsTexts[i] != null)
                {
                    string info = "";
                    if (item.kind == ItemKind.WEAPON && item.weapon != null)
                    {
                        var w = item.weapon;
                        info = $"• Sát thương: <b><color=#EF4444>{w.stats.damage}</color></b>\n" +
                               $"• Tốc đánh: <b><color=#38BDF8>{(1000f / Mathf.Max(100f, w.stats.cooldown)):F1} lần/s</color></b>\n" +
                               $"• Tầm đánh: <b><color=#FBBF24>{w.stats.range:F0}</color></b> | Bạo kích: <b>{(w.stats.critChance * 100):F0}%</b>\n" +
                               $"• Độ bền: <b>{w.durability}/{w.maxDurability}</b>";
                        if (w.activeSkill != null && !string.IsNullOrEmpty(w.activeSkill.description))
                        {
                            info += $"\n<color=#94A3B8><size=10.5>Kỹ năng: {w.activeSkill.description}</size></color>";
                        }
                        else if (w.passiveSkill != null && !string.IsNullOrEmpty(w.passiveSkill.description))
                        {
                            info += $"\n<color=#94A3B8><size=10.5>Nội tại: {w.passiveSkill.description}</size></color>";
                        }
                    }
                    else if (item.kind == ItemKind.GEAR && item.gear != null)
                    {
                        var g = item.gear;
                        info = $"• Độ bền: <b>{g.durability}/{g.maxDurability}</b>";
                        if (g.modifiers != null)
                        {
                            if (g.modifiers.modMaxHp != 0) info += $"\n• Máu tối đa: <b><color=#10B981>+{g.modifiers.modMaxHp}</color></b>";
                            if (g.modifiers.modArmor != 0) info += $"\n• Giáp bảo hộ: <b><color=#38BDF8>+{g.modifiers.modArmor}</color></b>";
                            if (g.modifiers.modDamage != 0) info += $"\n• Sát thương: <b><color=#EF4444>+{g.modifiers.modDamage * 100:F0}%</color></b>";
                            if (g.modifiers.modSpeed != 0) info += $"\n• Tốc chạy: <b>+{g.modifiers.modSpeed * 100:F0}%</b>";
                        }
                        if (g.activeSkill != null && !string.IsNullOrEmpty(g.activeSkill.description))
                        {
                            info += $"\n<color=#94A3B8><size=10.5>Kỹ năng: {g.activeSkill.description}</size></color>";
                        }
                        else if (g.passiveSkill != null && !string.IsNullOrEmpty(g.passiveSkill.description))
                        {
                            info += $"\n<color=#94A3B8><size=10.5>Nội tại: {g.passiveSkill.description}</size></color>";
                        }
                    }
                    _statsTexts[i].text = info;
                }

                // Price Tag
                if (_priceTexts[i] != null)
                {
                    _priceTexts[i].text = $"<b>{ware.price} VÀNG</b>";
                    _priceTexts[i].color = ware.isSold ? Color.gray : (playerGold >= ware.price ? new Color(1f, 0.85f, 0.2f) : new Color(0.9f, 0.4f, 0.4f));
                }

                // Buy Button
                if (_buyButtons[i] != null)
                {
                    if (ware.isSold)
                    {
                        _buyButtons[i].interactable = false;
                        _buyBtnBgs[i].color = new Color(0.2f, 0.2f, 0.25f, 0.6f);
                        _buyBtnTexts[i].text = "ĐÃ BÁN";
                        _buyBtnTexts[i].color = Color.gray;
                    }
                    else if (playerGold < ware.price)
                    {
                        _buyButtons[i].interactable = false;
                        _buyBtnBgs[i].color = new Color(0.45f, 0.18f, 0.18f, 0.8f);
                        _buyBtnTexts[i].text = $"THIẾU VÀNG [{i + 1}]";
                        _buyBtnTexts[i].color = new Color(0.9f, 0.6f, 0.6f);
                    }
                    else
                    {
                        _buyButtons[i].interactable = true;
                        _buyBtnBgs[i].color = new Color(0.12f, 0.62f, 0.35f, 0.95f);
                        _buyBtnTexts[i].text = $"MUA [{i + 1}]";
                        _buyBtnTexts[i].color = Color.white;
                    }
                }
            }
        }

        private void OnBuyClicked(int index)
        {
            if (_shopStation == null) return;
            _shopStation.TryBuy(index);
            RefreshShop();
        }

        private void EnsureUI()
        {
            if (_modalRoot != null) return;

            Transform canvasTr = transform.parent != null && transform.parent.GetComponent<Canvas>() != null ? transform.parent : null;
            if (canvasTr == null)
            {
                var c = FindObjectOfType<Canvas>();
                if (c != null) canvasTr = c.transform;
            }
            if (canvasTr == null) canvasTr = transform;

            // Modal Root - Full screen overlay
            _modalRoot = new GameObject("MerchantShop_ModalRoot", typeof(RectTransform), typeof(Image));
            _modalRoot.transform.SetParent(canvasTr, false);
            var rootRt = _modalRoot.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.sizeDelta = Vector2.zero;

            var bg = _modalRoot.GetComponent<Image>();
            bg.color = new Color(0.02f, 0.04f, 0.07f, 0.85f);
            bg.raycastTarget = true;

            // Main Window (880 x 530) dùng Outline thay vì child Border Image phủ đè nền
            var winGo = new GameObject("ShopWindow", typeof(RectTransform), typeof(Image), typeof(Outline));
            winGo.transform.SetParent(_modalRoot.transform, false);
            var winRt = winGo.GetComponent<RectTransform>();
            winRt.anchorMin = new Vector2(0.5f, 0.5f);
            winRt.anchorMax = new Vector2(0.5f, 0.5f);
            winRt.pivot = new Vector2(0.5f, 0.5f);
            winRt.sizeDelta = new Vector2(880f, 530f);

            var winImg = winGo.GetComponent<Image>();
            winImg.color = new Color(0.07f, 0.09f, 0.14f, 0.98f);

            var winOutline = winGo.GetComponent<Outline>();
            winOutline.effectColor = new Color(0.75f, 0.45f, 0.95f, 0.90f);
            winOutline.effectDistance = new Vector2(3f, -3f);

            // Header Banner
            var headerGo = new GameObject("Header", typeof(RectTransform), typeof(TextMeshProUGUI));
            headerGo.transform.SetParent(winGo.transform, false);
            var hRt = headerGo.GetComponent<RectTransform>();
            hRt.anchorMin = new Vector2(0f, 1f);
            hRt.anchorMax = new Vector2(1f, 1f);
            hRt.pivot = new Vector2(0.5f, 1f);
            hRt.anchoredPosition = new Vector2(0f, -12f);
            hRt.sizeDelta = new Vector2(0f, 36f);

            var hTmp = headerGo.GetComponent<TextMeshProUGUI>();
            hTmp.text = "<b>CỬA HÀNG THƯƠNG NHÂN BÍ ẨN</b>";
            hTmp.fontSize = 20f;
            hTmp.alignment = TextAlignmentOptions.Center;
            hTmp.color = new Color(0.85f, 0.65f, 1f);
            hTmp.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) hTmp.font = GameFontManager.VietnameseFont;

            // Subheader: Tiền vàng
            var goldGo = new GameObject("GoldSubheader", typeof(RectTransform), typeof(TextMeshProUGUI));
            goldGo.transform.SetParent(winGo.transform, false);
            var gRt = goldGo.GetComponent<RectTransform>();
            gRt.anchorMin = new Vector2(0.5f, 1f);
            gRt.anchorMax = new Vector2(0.5f, 1f);
            gRt.pivot = new Vector2(0.5f, 1f);
            gRt.anchoredPosition = new Vector2(0f, -48f);
            gRt.sizeDelta = new Vector2(720f, 26f);
            _goldText = goldGo.GetComponent<TextMeshProUGUI>();
            _goldText.fontSize = 13.5f;
            _goldText.alignment = TextAlignmentOptions.Center;
            _goldText.color = new Color(0.9f, 0.95f, 1f);
            _goldText.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) _goldText.font = GameFontManager.VietnameseFont;

            // Dòng thông báo trạng thái dưới cùng cửa hàng (hiện rõ khi mua thành công / túi đầy / thiếu vàng)
            var fbGo = new GameObject("FeedbackText", typeof(RectTransform), typeof(TextMeshProUGUI));
            fbGo.transform.SetParent(winGo.transform, false);
            var fbRt = fbGo.GetComponent<RectTransform>();
            fbRt.anchorMin = new Vector2(0.5f, 0f);
            fbRt.anchorMax = new Vector2(0.5f, 0f);
            fbRt.pivot = new Vector2(0.5f, 0f);
            fbRt.anchoredPosition = new Vector2(0f, 10f);
            fbRt.sizeDelta = new Vector2(820f, 22f);
            _feedbackText = fbGo.GetComponent<TextMeshProUGUI>();
            _feedbackText.fontSize = 12.5f;
            _feedbackText.fontStyle = FontStyles.Bold;
            _feedbackText.alignment = TextAlignmentOptions.Center;
            _feedbackText.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) _feedbackText.font = GameFontManager.VietnameseFont;

            // Nút Đóng [X]
            var closeGo = new GameObject("BtnClose", typeof(RectTransform), typeof(Image), typeof(Button));
            closeGo.transform.SetParent(winGo.transform, false);
            var cRt = closeGo.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(1f, 1f);
            cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(1f, 1f);
            cRt.anchoredPosition = new Vector2(-12f, -10f);
            cRt.sizeDelta = new Vector2(36f, 36f);
            var cImg = closeGo.GetComponent<Image>();
            cImg.color = new Color(0.8f, 0.2f, 0.2f, 0.95f);
            var closeBtn = closeGo.GetComponent<Button>();
            closeBtn.onClick.AddListener(CloseShop);

            var closeLbl = new GameObject("X", typeof(RectTransform), typeof(TextMeshProUGUI));
            closeLbl.transform.SetParent(closeGo.transform, false);
            var clRt = closeLbl.GetComponent<RectTransform>();
            clRt.anchorMin = Vector2.zero;
            clRt.anchorMax = Vector2.one;
            clRt.sizeDelta = Vector2.zero;
            var clTmp = closeLbl.GetComponent<TextMeshProUGUI>();
            clTmp.text = "X";
            clTmp.fontSize = 18f;
            clTmp.fontStyle = FontStyles.Bold;
            clTmp.alignment = TextAlignmentOptions.Center;
            clTmp.color = Color.white;
            clTmp.raycastTarget = false;

            // ==========================================
            // 3 THẺ VẬT PHẨM (CARDS CONTAINER)
            // ==========================================
            float[] cardX = { -280f, 0f, 280f };

            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var cardGo = new GameObject($"WareCard_{i}", typeof(RectTransform), typeof(Image), typeof(Outline));
                cardGo.transform.SetParent(winGo.transform, false);
                var cdRt = cardGo.GetComponent<RectTransform>();
                cdRt.anchorMin = new Vector2(0.5f, 0.5f);
                cdRt.anchorMax = new Vector2(0.5f, 0.5f);
                cdRt.pivot = new Vector2(0.5f, 0.5f);
                cdRt.anchoredPosition = new Vector2(cardX[i], -18f);
                cdRt.sizeDelta = new Vector2(265f, 396f);

                var cdImg = cardGo.GetComponent<Image>();
                cdImg.color = new Color(0.04f, 0.06f, 0.10f, 0.96f);
                _cardGos[i] = cardGo;

                // Viền Card bằng Outline (không che nền tối của thẻ)
                _borderOutlines[i] = cardGo.GetComponent<Outline>();
                _borderOutlines[i].effectColor = new Color(0.25f, 0.45f, 0.70f, 0.85f);
                _borderOutlines[i].effectDistance = new Vector2(2f, -2f);

                // Icon Box (Kích thước 64x64, viền vuông)
                var iconFrame = new GameObject("IconFrame", typeof(RectTransform), typeof(Image), typeof(Outline));
                iconFrame.transform.SetParent(cardGo.transform, false);
                var ifRt = iconFrame.GetComponent<RectTransform>();
                ifRt.anchorMin = new Vector2(0.5f, 1f);
                ifRt.anchorMax = new Vector2(0.5f, 1f);
                ifRt.pivot = new Vector2(0.5f, 1f);
                ifRt.anchoredPosition = new Vector2(0f, -14f);
                ifRt.sizeDelta = new Vector2(64f, 64f);
                var ifImg = iconFrame.GetComponent<Image>();
                ifImg.color = new Color(0.08f, 0.12f, 0.18f, 0.95f);
                ifImg.raycastTarget = false;
                var ifOut = iconFrame.GetComponent<Outline>();
                ifOut.effectColor = new Color(0.35f, 0.48f, 0.65f, 0.65f);
                ifOut.effectDistance = new Vector2(1.5f, -1.5f);

                var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(iconFrame.transform, false);
                var iRt = iconGo.GetComponent<RectTransform>();
                iRt.anchorMin = Vector2.zero;
                iRt.anchorMax = Vector2.one;
                iRt.sizeDelta = new Vector2(-10f, -10f);
                _iconImgs[i] = iconGo.GetComponent<Image>();
                _iconImgs[i].preserveAspect = true;
                _iconImgs[i].raycastTarget = false;

                // Tên món đồ (auto-size để không bao giờ tràn viền)
                var titleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
                titleGo.transform.SetParent(cardGo.transform, false);
                var tRt = titleGo.GetComponent<RectTransform>();
                tRt.anchorMin = new Vector2(0.5f, 1f);
                tRt.anchorMax = new Vector2(0.5f, 1f);
                tRt.pivot = new Vector2(0.5f, 1f);
                tRt.anchoredPosition = new Vector2(0f, -84f);
                tRt.sizeDelta = new Vector2(245f, 26f);
                _titleTexts[i] = titleGo.GetComponent<TextMeshProUGUI>();
                _titleTexts[i].fontSize = 13.5f;
                _titleTexts[i].fontStyle = FontStyles.Bold;
                _titleTexts[i].alignment = TextAlignmentOptions.Center;
                _titleTexts[i].enableWordWrapping = false;
                _titleTexts[i].enableAutoSizing = true;
                _titleTexts[i].fontSizeMin = 10f;
                _titleTexts[i].fontSizeMax = 13.5f;
                _titleTexts[i].overflowMode = TextOverflowModes.Ellipsis;
                _titleTexts[i].raycastTarget = false;
                if (GameFontManager.VietnameseFont != null) _titleTexts[i].font = GameFontManager.VietnameseFont;

                // Phân loại & Phẩm cấp
                var typeGo = new GameObject("Type", typeof(RectTransform), typeof(TextMeshProUGUI));
                typeGo.transform.SetParent(cardGo.transform, false);
                var tpRt = typeGo.GetComponent<RectTransform>();
                tpRt.anchorMin = new Vector2(0.5f, 1f);
                tpRt.anchorMax = new Vector2(0.5f, 1f);
                tpRt.pivot = new Vector2(0.5f, 1f);
                tpRt.anchoredPosition = new Vector2(0f, -110f);
                tpRt.sizeDelta = new Vector2(245f, 20f);
                _typeTexts[i] = typeGo.GetComponent<TextMeshProUGUI>();
                _typeTexts[i].fontSize = 11f;
                _typeTexts[i].alignment = TextAlignmentOptions.Center;
                _typeTexts[i].color = new Color(0.6f, 0.75f, 0.9f);
                _typeTexts[i].raycastTarget = false;
                if (GameFontManager.VietnameseFont != null) _typeTexts[i].font = GameFontManager.VietnameseFont;

                // Khung chỉ số & mô tả (giới hạn chiều cao để không đè lên giá tiền)
                var statsGo = new GameObject("StatsBox", typeof(RectTransform), typeof(TextMeshProUGUI));
                statsGo.transform.SetParent(cardGo.transform, false);
                var stRt = statsGo.GetComponent<RectTransform>();
                stRt.anchorMin = new Vector2(0.5f, 1f);
                stRt.anchorMax = new Vector2(0.5f, 1f);
                stRt.pivot = new Vector2(0.5f, 1f);
                stRt.anchoredPosition = new Vector2(0f, -135f);
                stRt.sizeDelta = new Vector2(240f, 172f);
                _statsTexts[i] = statsGo.GetComponent<TextMeshProUGUI>();
                _statsTexts[i].fontSize = 11.5f;
                _statsTexts[i].lineSpacing = 3f;
                _statsTexts[i].alignment = TextAlignmentOptions.TopLeft;
                _statsTexts[i].enableWordWrapping = true;
                _statsTexts[i].overflowMode = TextOverflowModes.Truncate;
                _statsTexts[i].color = new Color(0.9f, 0.95f, 1f);
                _statsTexts[i].raycastTarget = false;
                if (GameFontManager.VietnameseFont != null) _statsTexts[i].font = GameFontManager.VietnameseFont;

                // Giá bán
                var priceGo = new GameObject("Price", typeof(RectTransform), typeof(TextMeshProUGUI));
                priceGo.transform.SetParent(cardGo.transform, false);
                var prRt = priceGo.GetComponent<RectTransform>();
                prRt.anchorMin = new Vector2(0.5f, 0f);
                prRt.anchorMax = new Vector2(0.5f, 0f);
                prRt.pivot = new Vector2(0.5f, 0f);
                prRt.anchoredPosition = new Vector2(0f, 52f);
                prRt.sizeDelta = new Vector2(240f, 26f);
                _priceTexts[i] = priceGo.GetComponent<TextMeshProUGUI>();
                _priceTexts[i].fontSize = 14f;
                _priceTexts[i].fontStyle = FontStyles.Bold;
                _priceTexts[i].alignment = TextAlignmentOptions.Center;
                _priceTexts[i].raycastTarget = false;
                if (GameFontManager.VietnameseFont != null) _priceTexts[i].font = GameFontManager.VietnameseFont;

                // Nút Mua
                var buyGo = new GameObject("BtnBuy", typeof(RectTransform), typeof(Image), typeof(Button));
                buyGo.transform.SetParent(cardGo.transform, false);
                var byRt = buyGo.GetComponent<RectTransform>();
                byRt.anchorMin = new Vector2(0.5f, 0f);
                byRt.anchorMax = new Vector2(0.5f, 0f);
                byRt.pivot = new Vector2(0.5f, 0f);
                byRt.anchoredPosition = new Vector2(0f, 10f);
                byRt.sizeDelta = new Vector2(240f, 38f);
                _buyBtnBgs[i] = buyGo.GetComponent<Image>();
                _buyButtons[i] = buyGo.GetComponent<Button>();
                _buyButtons[i].onClick.AddListener(() => OnBuyClicked(idx));

                var buyLbl = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
                buyLbl.transform.SetParent(buyGo.transform, false);
                var blRt = buyLbl.GetComponent<RectTransform>();
                blRt.anchorMin = Vector2.zero;
                blRt.anchorMax = Vector2.one;
                blRt.sizeDelta = Vector2.zero;
                _buyBtnTexts[i] = buyLbl.GetComponent<TextMeshProUGUI>();
                _buyBtnTexts[i].text = "MUA";
                _buyBtnTexts[i].fontSize = 14f;
                _buyBtnTexts[i].fontStyle = FontStyles.Bold;
                _buyBtnTexts[i].alignment = TextAlignmentOptions.Center;
                _buyBtnTexts[i].raycastTarget = false;
                if (GameFontManager.VietnameseFont != null) _buyBtnTexts[i].font = GameFontManager.VietnameseFont;
            }

            _modalRoot.SetActive(false);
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
    }
}
