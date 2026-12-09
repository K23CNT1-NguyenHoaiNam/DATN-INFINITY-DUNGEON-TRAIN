using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Systems;
using InfiniteDungeon.Audio;
using InfiniteDungeon.Dungeon;

namespace InfiniteDungeon.UI
{
    public class DwarfForgeUI : MonoBehaviour
    {
        private static DwarfForgeUI _instance;
        public static DwarfForgeUI Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<DwarfForgeUI>(true);
                    if (_instance == null)
                    {
                        var canvas = FindObjectOfType<Canvas>();
                        if (canvas != null)
                        {
                            var go = new GameObject("DwarfForgeUI", typeof(RectTransform), typeof(DwarfForgeUI));
                            go.transform.SetParent(canvas.transform, false);
                            _instance = go.GetComponent<DwarfForgeUI>();
                        }
                    }
                }
                return _instance;
            }
        }

        public enum ForgeTab
        {
            CRAFT_FORGE = 0,
            FUSION_UPGRADE = 1
        }

        private GameObject _modalRoot;
        private ForgeTab _currentTab = ForgeTab.CRAFT_FORGE;
        private PlayerController2D _player;

        // Forge slots
        private InventoryItemInstance _ingredient1;
        private int _bagIndex1 = -1;
        private InventoryItemInstance _ingredient2;
        private int _bagIndex2 = -1;
        private InventoryItemInstance _resultItem;

        // UI references - Left Side
        private TextMeshProUGUI _tabCraftBtnText;
        private TextMeshProUGUI _tabFusionBtnText;
        private Image _tabCraftBtnBg;
        private Image _tabFusionBtnBg;

        private TextMeshProUGUI _modeDescText;
        private Image _slot1Icon;
        private Image _slot1Border;
        private TextMeshProUGUI _slot1Label;

        private Image _slot2Icon;
        private Image _slot2Border;
        private TextMeshProUGUI _slot2Label;

        private Image _resultIcon;
        private Image _resultBorder;
        private Outline _resultOutline;
        private TextMeshProUGUI _resultLabel;

        private TextMeshProUGUI _oddsSummaryText;
        private Button _actionBtn;
        private Image _actionBtnImg;
        private TextMeshProUGUI _actionBtnText;
        private RectTransform _winRt;

        // UI references - Right Side (Inventory Grid)
        private Transform _bagGridRoot;
        private List<GameObject> _bagSlotGos = new List<GameObject>();

        // Tooltip
        private GameObject _tooltipGo;
        private TextMeshProUGUI _tooltipTitle;
        private TextMeshProUGUI _tooltipDesc;

        private bool _isOpen = false;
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
            if (Time.frameCount == _openFrame) return;

            // Đóng bằng phím ESC, F hoặc E
            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.E))
            {
                CloseForge();
            }
        }

        public void OpenForge(PlayerController2D player = null)
        {
            _player = player != null ? player : PlayerController2D.Instance;
            if (_player == null || _player.Run == null) return;

            EnsureUI();
            _isOpen = true;
            _openFrame = Time.frameCount;
            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();

            Time.timeScale = 0f;

            // Reset slots (an toàn, không làm mất vật phẩm chưa nhận)
            ReturnIngredientsToBag();
            CollectResult();
            _currentTab = ForgeTab.CRAFT_FORGE;

            RefreshAll();
        }

        public void CloseForge()
        {
            ReturnIngredientsToBag();
            CollectResult();

            _isOpen = false;
            LastClosedFrame = Time.frameCount;
            if (_modalRoot != null) _modalRoot.SetActive(false);
            if (_tooltipGo != null) _tooltipGo.SetActive(false);

            Time.timeScale = 1f;
            PlayerController2D.Instance?.UpdateCombatPaperDoll();
        }

        private void ReturnSingleItemToBagOrFloor(InventoryItemInstance item, int preferredIdx)
        {
            if (item == null || _player == null || _player.Run == null) return;
            var run = _player.Run;

            bool isStackable = item.kind == ItemKind.CRAFT_MATERIAL || item.kind == ItemKind.RUNE || item.kind == ItemKind.PET_FOOD;
            if (isStackable)
            {
                if (run.AddToInventory(item)) return;
            }

            if (preferredIdx >= 0 && preferredIdx < run.inventory.Count && run.inventory[preferredIdx] == null)
            {
                run.inventory[preferredIdx] = item;
                return;
            }

            if (run.AddToInventory(item)) return;

            LootDropManager.Instance?.SpawnFloorItem(_player.transform.position, item);
        }

        private void ReturnIngredientsToBag()
        {
            if (_player == null || _player.Run == null) return;

            if (_ingredient1 != null)
            {
                ReturnSingleItemToBagOrFloor(_ingredient1, _bagIndex1);
            }
            _ingredient1 = null;
            _bagIndex1 = -1;

            if (_ingredient2 != null)
            {
                ReturnSingleItemToBagOrFloor(_ingredient2, _bagIndex2);
            }
            _ingredient2 = null;
            _bagIndex2 = -1;
        }

        private void CollectResult()
        {
            if (_resultItem != null && _player != null && _player.Run != null)
            {
                if (!_player.Run.AddToInventory(_resultItem))
                {
                    // Túi đầy -> rơi trên sàn
                    LootDropManager.Instance?.SpawnFloorItem(_player.transform.position, _resultItem);
                }
                _resultItem = null;
            }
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
            _modalRoot = new GameObject("DwarfForge_ModalRoot", typeof(RectTransform), typeof(Image));
            _modalRoot.transform.SetParent(canvasTr, false);
            var rootRt = _modalRoot.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.sizeDelta = Vector2.zero;

            var bg = _modalRoot.GetComponent<Image>();
            bg.color = new Color(0.02f, 0.04f, 0.07f, 0.85f);
            bg.raycastTarget = true;

            // Main Window Frame (920 x 540)
            var winGo = new GameObject("ForgeWindow", typeof(RectTransform), typeof(Image), typeof(Outline));
            winGo.transform.SetParent(_modalRoot.transform, false);
            var winRt = winGo.GetComponent<RectTransform>();
            _winRt = winRt;
            winRt.anchorMin = new Vector2(0.5f, 0.5f);
            winRt.anchorMax = new Vector2(0.5f, 0.5f);
            winRt.pivot = new Vector2(0.5f, 0.5f);
            winRt.sizeDelta = new Vector2(920f, 540f);

            var winImg = winGo.GetComponent<Image>();
            winImg.color = new Color(0.07f, 0.10f, 0.16f, 0.98f);

            // Viền vàng đồng lò rèn dùng Outline (không phủ đè nền cửa sổ)
            var winOutline = winGo.GetComponent<Outline>();
            winOutline.effectColor = new Color(0.92f, 0.62f, 0.18f, 0.95f);
            winOutline.effectDistance = new Vector2(3f, -3f);

            // Header Banner
            var headerGo = new GameObject("Header", typeof(RectTransform), typeof(TextMeshProUGUI));
            headerGo.transform.SetParent(winGo.transform, false);
            var hRt = headerGo.GetComponent<RectTransform>();
            hRt.anchorMin = new Vector2(0f, 1f);
            hRt.anchorMax = new Vector2(1f, 1f);
            hRt.pivot = new Vector2(0.5f, 1f);
            hRt.anchoredPosition = new Vector2(0f, -12f);
            hRt.sizeDelta = new Vector2(0f, 34f);

            var hTmp = headerGo.GetComponent<TextMeshProUGUI>();
            hTmp.text = "<b>LÒ RÈN BẬC THẦY NGƯỜI LÙN</b>";
            hTmp.fontSize = 20f;
            hTmp.alignment = TextAlignmentOptions.Center;
            hTmp.color = new Color(0.98f, 0.78f, 0.28f);
            hTmp.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) hTmp.font = GameFontManager.VietnameseFont;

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
            cImg.color = new Color(0.80f, 0.20f, 0.22f, 0.95f);
            var closeBtn = closeGo.GetComponent<Button>();
            closeBtn.onClick.AddListener(CloseForge);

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
            // 2 TAB CHỨC NĂNG
            // ==========================================
            var tabsGo = new GameObject("TabBar", typeof(RectTransform));
            tabsGo.transform.SetParent(winGo.transform, false);
            var tabsRt = tabsGo.GetComponent<RectTransform>();
            tabsRt.anchorMin = new Vector2(0f, 1f);
            tabsRt.anchorMax = new Vector2(0f, 1f);
            tabsRt.pivot = new Vector2(0f, 1f);
            tabsRt.anchoredPosition = new Vector2(24f, -52f);
            tabsRt.sizeDelta = new Vector2(468f, 36f);

            // Tab 1: Rèn Vũ Khí / Trang Bị
            var t1Go = new GameObject("Tab_Craft", typeof(RectTransform), typeof(Image), typeof(Button));
            t1Go.transform.SetParent(tabsGo.transform, false);
            var t1Rt = t1Go.GetComponent<RectTransform>();
            t1Rt.anchorMin = new Vector2(0f, 0f);
            t1Rt.anchorMax = new Vector2(0f, 1f);
            t1Rt.pivot = new Vector2(0f, 0.5f);
            t1Rt.anchoredPosition = new Vector2(0f, 0f);
            t1Rt.sizeDelta = new Vector2(230f, 0f);
            _tabCraftBtnBg = t1Go.GetComponent<Image>();
            var t1Btn = t1Go.GetComponent<Button>();
            t1Btn.onClick.AddListener(() => SwitchTab(ForgeTab.CRAFT_FORGE));

            var t1Lbl = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
            t1Lbl.transform.SetParent(t1Go.transform, false);
            var t1lRt = t1Lbl.GetComponent<RectTransform>();
            t1lRt.anchorMin = Vector2.zero;
            t1lRt.anchorMax = Vector2.one;
            t1lRt.offsetMin = new Vector2(6f, 0f);
            t1lRt.offsetMax = new Vector2(-6f, 0f);
            _tabCraftBtnText = t1Lbl.GetComponent<TextMeshProUGUI>();
            _tabCraftBtnText.text = "RÈN TRANG BỊ";
            _tabCraftBtnText.fontSize = 14f;
            _tabCraftBtnText.fontStyle = FontStyles.Bold;
            _tabCraftBtnText.alignment = TextAlignmentOptions.Center;
            _tabCraftBtnText.enableWordWrapping = false;
            _tabCraftBtnText.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) _tabCraftBtnText.font = GameFontManager.VietnameseFont;

            // Tab 2: Dung Hợp Trang Bị
            var t2Go = new GameObject("Tab_Fusion", typeof(RectTransform), typeof(Image), typeof(Button));
            t2Go.transform.SetParent(tabsGo.transform, false);
            var t2Rt = t2Go.GetComponent<RectTransform>();
            t2Rt.anchorMin = new Vector2(0f, 0f);
            t2Rt.anchorMax = new Vector2(0f, 1f);
            t2Rt.pivot = new Vector2(0f, 0.5f);
            t2Rt.anchoredPosition = new Vector2(238f, 0f);
            t2Rt.sizeDelta = new Vector2(230f, 0f);
            _tabFusionBtnBg = t2Go.GetComponent<Image>();
            var t2Btn = t2Go.GetComponent<Button>();
            t2Btn.onClick.AddListener(() => SwitchTab(ForgeTab.FUSION_UPGRADE));

            var t2Lbl = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
            t2Lbl.transform.SetParent(t2Go.transform, false);
            var t2lRt = t2Lbl.GetComponent<RectTransform>();
            t2lRt.anchorMin = Vector2.zero;
            t2lRt.anchorMax = Vector2.one;
            t2lRt.offsetMin = new Vector2(6f, 0f);
            t2lRt.offsetMax = new Vector2(-6f, 0f);
            _tabFusionBtnText = t2Lbl.GetComponent<TextMeshProUGUI>();
            _tabFusionBtnText.text = "DUNG HỢP TRANG BỊ";
            _tabFusionBtnText.fontSize = 14f;
            _tabFusionBtnText.fontStyle = FontStyles.Bold;
            _tabFusionBtnText.alignment = TextAlignmentOptions.Center;
            _tabFusionBtnText.enableWordWrapping = false;
            _tabFusionBtnText.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) _tabFusionBtnText.font = GameFontManager.VietnameseFont;

            // ==========================================
            // CỘT TRÁI (LEFT PANEL): BÀN RÈN / DUNG HỢP
            // ==========================================
            var leftGo = new GameObject("LeftPanel", typeof(RectTransform), typeof(Image), typeof(Outline));
            leftGo.transform.SetParent(winGo.transform, false);
            var lpRt = leftGo.GetComponent<RectTransform>();
            lpRt.anchorMin = new Vector2(0f, 0f);
            lpRt.anchorMax = new Vector2(0f, 1f);
            lpRt.pivot = new Vector2(0f, 0.5f);
            lpRt.offsetMin = new Vector2(24f, 20f);
            lpRt.offsetMax = new Vector2(492f, -94f);
            var lpImg = leftGo.GetComponent<Image>();
            lpImg.color = new Color(0.04f, 0.06f, 0.11f, 0.96f);
            var lpOut = leftGo.GetComponent<Outline>();
            lpOut.effectColor = new Color(0.24f, 0.34f, 0.48f, 0.7f);
            lpOut.effectDistance = new Vector2(1.5f, -1.5f);

            // 1. Mô tả chế độ (đặt phía trên, tách biệt hẳn vùng ô vật phẩm)
            var descGo = new GameObject("ModeDesc", typeof(RectTransform), typeof(TextMeshProUGUI));
            descGo.transform.SetParent(leftGo.transform, false);
            var dRt = descGo.GetComponent<RectTransform>();
            dRt.anchorMin = new Vector2(0.5f, 1f);
            dRt.anchorMax = new Vector2(0.5f, 1f);
            dRt.pivot = new Vector2(0.5f, 1f);
            dRt.anchoredPosition = new Vector2(0f, -14f);
            dRt.sizeDelta = new Vector2(436f, 76f);
            _modeDescText = descGo.GetComponent<TextMeshProUGUI>();
            _modeDescText.fontSize = 12.5f;
            _modeDescText.lineSpacing = 4f;
            _modeDescText.alignment = TextAlignmentOptions.Top;
            _modeDescText.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) _modeDescText.font = GameFontManager.VietnameseFont;

            // Đường phân cách nhẹ giữa mô tả và khu vực ô vật phẩm
            var divGo = new GameObject("Divider", typeof(RectTransform), typeof(Image));
            divGo.transform.SetParent(leftGo.transform, false);
            var divRt = divGo.GetComponent<RectTransform>();
            divRt.anchorMin = new Vector2(0.5f, 1f);
            divRt.anchorMax = new Vector2(0.5f, 1f);
            divRt.pivot = new Vector2(0.5f, 1f);
            divRt.anchoredPosition = new Vector2(0f, -96f);
            divRt.sizeDelta = new Vector2(420f, 2f);
            var divImg = divGo.GetComponent<Image>();
            divImg.color = new Color(0.25f, 0.36f, 0.50f, 0.45f);
            divImg.raycastTarget = false;

            // 2. Khung nền chứa 3 ô đặt NGAY CHÍNH GIỮA khung lò rèn (giữa Divider +115 và OddsSummary -85)
            var trayGo = new GameObject("ForgeSlotTray", typeof(RectTransform), typeof(Image), typeof(Outline));
            trayGo.transform.SetParent(leftGo.transform, false);
            var trayRt = trayGo.GetComponent<RectTransform>();
            trayRt.anchorMin = new Vector2(0.5f, 0.5f);
            trayRt.anchorMax = new Vector2(0.5f, 0.5f);
            trayRt.pivot = new Vector2(0.5f, 0.5f);
            trayRt.anchoredPosition = new Vector2(0f, 14f);
            trayRt.sizeDelta = new Vector2(436f, 152f);
            var trayImg = trayGo.GetComponent<Image>();
            trayImg.color = new Color(0.06f, 0.09f, 0.16f, 0.92f);
            trayImg.raycastTarget = false;
            var trayOut = trayGo.GetComponent<Outline>();
            trayOut.effectColor = new Color(0.32f, 0.45f, 0.62f, 0.55f);
            trayOut.effectDistance = new Vector2(1.5f, -1.5f);

            float slotY = 22f;

            // 2.1. Ô Nguyên Liệu 1
            CreateSlotUI(leftGo.transform, new Vector2(-150f, slotY), "Ô 1", out _slot1Icon, out _slot1Border, out _, out _slot1Label, () => OnClickIngredientSlot(1), () => _ingredient1, 74f);

            // Dấu Cộng (+)
            var plusGo = new GameObject("PlusSign", typeof(RectTransform), typeof(TextMeshProUGUI));
            plusGo.transform.SetParent(leftGo.transform, false);
            var pRt = plusGo.GetComponent<RectTransform>();
            pRt.anchoredPosition = new Vector2(-80f, slotY);
            pRt.sizeDelta = new Vector2(40f, 40f);
            var pTmp = plusGo.GetComponent<TextMeshProUGUI>();
            pTmp.text = "+";
            pTmp.fontSize = 28f;
            pTmp.fontStyle = FontStyles.Bold;
            pTmp.alignment = TextAlignmentOptions.Center;
            pTmp.color = new Color(0.95f, 0.72f, 0.25f);
            pTmp.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) pTmp.font = GameFontManager.VietnameseFont;

            // 2.2. Ô Nguyên Liệu 2
            CreateSlotUI(leftGo.transform, new Vector2(-10f, slotY), "Ô 2", out _slot2Icon, out _slot2Border, out _, out _slot2Label, () => OnClickIngredientSlot(2), () => _ingredient2, 74f);

            // Mũi Tên (>>) - dùng ký tự ASCII đảm bảo hiển thị chuẩn trên mọi font TMP
            var arrowGo = new GameObject("ArrowSign", typeof(RectTransform), typeof(TextMeshProUGUI));
            arrowGo.transform.SetParent(leftGo.transform, false);
            var aRt = arrowGo.GetComponent<RectTransform>();
            aRt.anchoredPosition = new Vector2(64f, slotY);
            aRt.sizeDelta = new Vector2(44f, 40f);
            var aTmp = arrowGo.GetComponent<TextMeshProUGUI>();
            aTmp.text = ">>";
            aTmp.fontSize = 22f;
            aTmp.fontStyle = FontStyles.Bold;
            aTmp.alignment = TextAlignmentOptions.Center;
            aTmp.color = new Color(0.35f, 0.85f, 0.98f);
            aTmp.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) aTmp.font = GameFontManager.VietnameseFont;

            // 2.3. Ô Thành Phẩm (Result Slot)
            CreateSlotUI(leftGo.transform, new Vector2(146f, slotY), "THÀNH PHẨM", out _resultIcon, out _resultBorder, out _resultOutline, out _resultLabel, OnClickResultSlot, () => _resultItem, 84f);

            // 3. Dòng thống kê tỷ lệ / Preview kết quả (nằm gọn dưới 3 ô và trên nút bấm)
            var oddsGo = new GameObject("OddsSummary", typeof(RectTransform), typeof(TextMeshProUGUI));
            oddsGo.transform.SetParent(leftGo.transform, false);
            var oRt = oddsGo.GetComponent<RectTransform>();
            oRt.anchorMin = new Vector2(0.5f, 0f);
            oRt.anchorMax = new Vector2(0.5f, 0f);
            oRt.pivot = new Vector2(0.5f, 0f);
            oRt.anchoredPosition = new Vector2(0f, 74f);
            oRt.sizeDelta = new Vector2(436f, 54f);
            _oddsSummaryText = oddsGo.GetComponent<TextMeshProUGUI>();
            _oddsSummaryText.fontSize = 12.5f;
            _oddsSummaryText.lineSpacing = 3f;
            _oddsSummaryText.alignment = TextAlignmentOptions.Center;
            _oddsSummaryText.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) _oddsSummaryText.font = GameFontManager.VietnameseFont;

            // 4. Nút Thao Tác Lớn (RÈN / DUNG HỢP / NHẬN THÀNH PHẨM)
            var actionGo = new GameObject("BtnAction", typeof(RectTransform), typeof(Image), typeof(Button));
            actionGo.transform.SetParent(leftGo.transform, false);
            var actRt = actionGo.GetComponent<RectTransform>();
            actRt.anchorMin = new Vector2(0.5f, 0f);
            actRt.anchorMax = new Vector2(0.5f, 0f);
            actRt.pivot = new Vector2(0.5f, 0f);
            actRt.anchoredPosition = new Vector2(0f, 16f);
            actRt.sizeDelta = new Vector2(380f, 48f);
            _actionBtnImg = actionGo.GetComponent<Image>();
            _actionBtnImg.color = new Color(0.90f, 0.55f, 0.15f);
            _actionBtn = actionGo.GetComponent<Button>();
            _actionBtn.onClick.AddListener(OnActionButtonClicked);

            var actLbl = new GameObject("Lbl", typeof(RectTransform), typeof(TextMeshProUGUI));
            actLbl.transform.SetParent(actionGo.transform, false);
            var actLblRt = actLbl.GetComponent<RectTransform>();
            actLblRt.anchorMin = Vector2.zero;
            actLblRt.anchorMax = Vector2.one;
            actLblRt.offsetMin = new Vector2(10f, 0f);
            actLblRt.offsetMax = new Vector2(-10f, 0f);
            _actionBtnText = actLbl.GetComponent<TextMeshProUGUI>();
            _actionBtnText.text = "BẮT ĐẦU RÈN TRANG BỊ";
            _actionBtnText.fontSize = 15.5f;
            _actionBtnText.fontStyle = FontStyles.Bold;
            _actionBtnText.alignment = TextAlignmentOptions.Center;
            _actionBtnText.enableWordWrapping = false;
            _actionBtnText.enableAutoSizing = true;
            _actionBtnText.fontSizeMin = 12f;
            _actionBtnText.fontSizeMax = 15.5f;
            _actionBtnText.color = Color.white;
            _actionBtnText.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) _actionBtnText.font = GameFontManager.VietnameseFont;

            // ==========================================
            // CỘT PHẢI (RIGHT PANEL): TÚI ĐỒ NGƯỜI CHƠI
            // ==========================================
            var rightGo = new GameObject("RightPanel", typeof(RectTransform), typeof(Image), typeof(Outline));
            rightGo.transform.SetParent(winGo.transform, false);
            var rpRt = rightGo.GetComponent<RectTransform>();
            rpRt.anchorMin = new Vector2(1f, 0f);
            rpRt.anchorMax = new Vector2(1f, 1f);
            rpRt.pivot = new Vector2(1f, 0.5f);
            rpRt.offsetMin = new Vector2(-414f, 20f);
            rpRt.offsetMax = new Vector2(-24f, -94f);
            var rpImg = rightGo.GetComponent<Image>();
            rpImg.color = new Color(0.04f, 0.06f, 0.11f, 0.96f);
            var rpOut = rightGo.GetComponent<Outline>();
            rpOut.effectColor = new Color(0.24f, 0.34f, 0.48f, 0.7f);
            rpOut.effectDistance = new Vector2(1.5f, -1.5f);

            // Tiêu đề Túi Đồ
            var invHeaderGo = new GameObject("InvHeader", typeof(RectTransform), typeof(TextMeshProUGUI));
            invHeaderGo.transform.SetParent(rightGo.transform, false);
            var ihRt = invHeaderGo.GetComponent<RectTransform>();
            ihRt.anchorMin = new Vector2(0.5f, 1f);
            ihRt.anchorMax = new Vector2(0.5f, 1f);
            ihRt.pivot = new Vector2(0.5f, 1f);
            ihRt.anchoredPosition = new Vector2(0f, -10f);
            ihRt.sizeDelta = new Vector2(360f, 26f);
            var ihTmp = invHeaderGo.GetComponent<TextMeshProUGUI>();
            ihTmp.text = "<b>TÚI ĐỒ CỦA BẠN (NHẤP ĐỂ CHỌN)</b>";
            ihTmp.fontSize = 13.5f;
            ihTmp.alignment = TextAlignmentOptions.Center;
            ihTmp.color = new Color(0.4f, 0.9f, 1f);
            ihTmp.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) ihTmp.font = GameFontManager.VietnameseFont;

            // Scroll Area & Grid cho Túi Đồ
            var scrollGo = new GameObject("ScrollArea", typeof(RectTransform), typeof(ScrollRect), typeof(Image), typeof(Mask));
            scrollGo.transform.SetParent(rightGo.transform, false);
            var sRt = scrollGo.GetComponent<RectTransform>();
            sRt.anchorMin = Vector2.zero;
            sRt.anchorMax = Vector2.one;
            sRt.offsetMin = new Vector2(12f, 12f);
            sRt.offsetMax = new Vector2(-12f, -40f);
            var sImg = scrollGo.GetComponent<Image>();
            sImg.color = new Color(0.03f, 0.05f, 0.08f, 0.85f);
            var sMask = scrollGo.GetComponent<Mask>();
            sMask.showMaskGraphic = true;

            var sr = scrollGo.GetComponent<ScrollRect>();
            sr.horizontal = false;
            sr.vertical = true;
            sr.scrollSensitivity = 25f;

            var gridGo = new GameObject("GridContent", typeof(RectTransform), typeof(GridLayoutGroup), typeof(ContentSizeFitter));
            gridGo.transform.SetParent(scrollGo.transform, false);
            var gRt = gridGo.GetComponent<RectTransform>();
            gRt.anchorMin = new Vector2(0f, 1f);
            gRt.anchorMax = new Vector2(1f, 1f);
            gRt.pivot = new Vector2(0.5f, 1f);
            gRt.anchoredPosition = Vector2.zero;
            gRt.sizeDelta = new Vector2(0f, 0f);

            var glg = gridGo.GetComponent<GridLayoutGroup>();
            glg.cellSize = new Vector2(58f, 58f);
            glg.spacing = new Vector2(8f, 8f);
            glg.padding = new RectOffset(14, 14, 12, 12);
            glg.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            glg.constraintCount = 5;

            var csf = gridGo.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            sr.content = gRt;
            _bagGridRoot = gridGo.transform;

            // ==========================================
            // FLOATING TOOLTIP (raycastTarget = false để không chắn click chuột!)
            // ==========================================
            _tooltipGo = new GameObject("ForgeTooltip", typeof(RectTransform), typeof(Image), typeof(Outline));
            _tooltipGo.transform.SetParent(winGo.transform, false);
            var ttRt = _tooltipGo.GetComponent<RectTransform>();
            ttRt.sizeDelta = new Vector2(260f, 96f);
            var ttImg = _tooltipGo.GetComponent<Image>();
            ttImg.color = new Color(0.04f, 0.07f, 0.12f, 0.98f);
            ttImg.raycastTarget = false;
            var ttOut = _tooltipGo.GetComponent<Outline>();
            ttOut.effectColor = new Color(0.92f, 0.68f, 0.22f, 0.9f);
            ttOut.effectDistance = new Vector2(1.5f, -1.5f);

            var ttTitleGo = new GameObject("Title", typeof(RectTransform), typeof(TextMeshProUGUI));
            ttTitleGo.transform.SetParent(_tooltipGo.transform, false);
            var tttRt = ttTitleGo.GetComponent<RectTransform>();
            tttRt.anchorMin = new Vector2(0f, 1f);
            tttRt.anchorMax = new Vector2(1f, 1f);
            tttRt.pivot = new Vector2(0.5f, 1f);
            tttRt.anchoredPosition = new Vector2(0f, -6f);
            tttRt.sizeDelta = new Vector2(-16f, 22f);
            _tooltipTitle = ttTitleGo.GetComponent<TextMeshProUGUI>();
            _tooltipTitle.fontSize = 12f;
            _tooltipTitle.fontStyle = FontStyles.Bold;
            _tooltipTitle.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) _tooltipTitle.font = GameFontManager.VietnameseFont;

            var ttDescGo = new GameObject("Desc", typeof(RectTransform), typeof(TextMeshProUGUI));
            ttDescGo.transform.SetParent(_tooltipGo.transform, false);
            var ttdRt = ttDescGo.GetComponent<RectTransform>();
            ttdRt.anchorMin = Vector2.zero;
            ttdRt.anchorMax = Vector2.one;
            ttdRt.offsetMin = new Vector2(8f, 6f);
            ttdRt.offsetMax = new Vector2(-8f, -28f);
            _tooltipDesc = ttDescGo.GetComponent<TextMeshProUGUI>();
            _tooltipDesc.fontSize = 10.5f;
            _tooltipDesc.lineSpacing = 2f;
            _tooltipDesc.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) _tooltipDesc.font = GameFontManager.VietnameseFont;

            _tooltipGo.SetActive(false);
            _modalRoot.SetActive(false);
        }

        private void CreateSlotUI(Transform parent, Vector2 pos, string label, out Image icon, out Image border, out Outline slotOutline, out TextMeshProUGUI labelTmp, Action onClick, Func<InventoryItemInstance> getItem, float size = 72f)
        {
            var slotGo = new GameObject("Slot_" + label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
            slotGo.transform.SetParent(parent, false);
            var sRt = slotGo.GetComponent<RectTransform>();
            sRt.anchorMin = new Vector2(0.5f, 0.5f);
            sRt.anchorMax = new Vector2(0.5f, 0.5f);
            sRt.pivot = new Vector2(0.5f, 0.5f);
            sRt.anchoredPosition = pos;
            sRt.sizeDelta = new Vector2(size, size);
            border = slotGo.GetComponent<Image>();
            border.color = new Color(0.18f, 0.25f, 0.36f, 0.92f);

            slotOutline = slotGo.GetComponent<Outline>();
            slotOutline.effectColor = new Color(0.55f, 0.70f, 0.88f, 0.65f);
            slotOutline.effectDistance = new Vector2(2f, -2f);

            var btn = slotGo.GetComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());

            // Hover tooltip cho cả 3 ô nguyên liệu & thành phẩm
            var trigger = slotGo.AddComponent<EventTrigger>();
            var entryEnter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
            entryEnter.callback.AddListener((data) =>
            {
                var cur = getItem != null ? getItem() : null;
                if (cur != null) ShowTooltip(cur);
            });
            trigger.triggers.Add(entryEnter);

            var entryExit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
            entryExit.callback.AddListener((data) => HideTooltip());
            trigger.triggers.Add(entryExit);

            // Icon Image
            var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
            iconGo.transform.SetParent(slotGo.transform, false);
            var iRt = iconGo.GetComponent<RectTransform>();
            iRt.anchorMin = Vector2.zero;
            iRt.anchorMax = Vector2.one;
            iRt.sizeDelta = new Vector2(-12f, -12f);
            icon = iconGo.GetComponent<Image>();
            icon.preserveAspect = true;
            icon.raycastTarget = false;
            icon.gameObject.SetActive(false);

            // Sub-label underneath (raycastTarget = false để không che nút)
            var lblGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            lblGo.transform.SetParent(slotGo.transform, false);
            var lRt = lblGo.GetComponent<RectTransform>();
            lRt.anchorMin = new Vector2(0.5f, 0f);
            lRt.anchorMax = new Vector2(0.5f, 0f);
            lRt.pivot = new Vector2(0.5f, 1f);
            lRt.anchoredPosition = new Vector2(0f, -6f);
            lRt.sizeDelta = new Vector2(size + 34f, 22f);
            labelTmp = lblGo.GetComponent<TextMeshProUGUI>();
            labelTmp.text = label;
            labelTmp.fontSize = 11f;
            labelTmp.alignment = TextAlignmentOptions.Center;
            labelTmp.enableWordWrapping = false;
            labelTmp.color = new Color(0.75f, 0.85f, 0.95f);
            labelTmp.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) labelTmp.font = GameFontManager.VietnameseFont;
        }

        private void SwitchTab(ForgeTab tab)
        {
            _currentTab = tab;
            RefreshAll();
        }

        private void RefreshAll()
        {
            RefreshTabButtons();
            RefreshForgeSlots();
            RefreshInventoryGrid();
        }

        private void RefreshTabButtons()
        {
            if (_tabCraftBtnBg == null) return;

            bool isCraft = _currentTab == ForgeTab.CRAFT_FORGE;

            _tabCraftBtnBg.color = isCraft ? new Color(0.85f, 0.50f, 0.12f, 0.95f) : new Color(0.12f, 0.16f, 0.22f, 0.8f);
            _tabCraftBtnText.color = isCraft ? Color.white : new Color(0.7f, 0.75f, 0.85f);

            _tabFusionBtnBg.color = !isCraft ? new Color(0.20f, 0.65f, 0.85f, 0.95f) : new Color(0.12f, 0.16f, 0.22f, 0.8f);
            _tabFusionBtnText.color = !isCraft ? Color.white : new Color(0.7f, 0.75f, 0.85f);

            if (isCraft)
            {
                _modeDescText.text = "<b>CHẾ ĐỘ: RÈN TRANG BỊ MỚI</b>\n" +
                                     "Đặt 2 vật phẩm vào 2 ô nguyên liệu để rèn trang bị mới ngẫu nhiên.\n" +
                                     "Nguyên liệu cấp càng cao, tỷ lệ ra đồ quý càng lớn! " +
                                     "(<color=#10B981>Thành công: 65%</color> | <color=#EF4444>Thất bại: 35%</color>)";
                _slot1Label.text = "Nguyên Liệu 1";
                _slot2Label.text = "Nguyên Liệu 2";
                _resultLabel.text = "THÀNH PHẨM";
                _actionBtnText.text = "BẮT ĐẦU RÈN TRANG BỊ";
            }
            else
            {
                _modeDescText.text = "<b>CHẾ ĐỘ: DUNG HỢP TRANG BỊ</b>\n" +
                                     "Dung hợp 2 trang bị <b>CÙNG LOẠI & CÙNG PHẨM CẤP</b> để hợp nhất thành 1 trang bị tương tự nhưng <b>TĂNG THÊM +1 BẬC PHẨM CẤP</b>!\n" +
                                     "<color=#10B981>Tỷ lệ thành công: <b>100% HOÀN HẢO</b></color>";
                _slot1Label.text = "Trang Bị 1";
                _slot2Label.text = "Trang Bị 2";
                _resultLabel.text = "ĐỒ CẤP CAO HƠN";
                _actionBtnText.text = "TIẾN HÀNH DUNG HỢP";
            }
        }

        private void RefreshForgeSlots()
        {
            // Slot 1
            UpdateSlotView(_slot1Icon, _slot1Border, _ingredient1);

            // Slot 2
            UpdateSlotView(_slot2Icon, _slot2Border, _ingredient2);

            // Result Slot
            UpdateSlotView(_resultIcon, _resultBorder, _resultItem);

            // Status / Odds Text + Action Button state
            if (_resultItem != null)
            {
                string doneHeader = _currentTab == ForgeTab.CRAFT_FORGE ? "ĐÃ RÈN THÀNH CÔNG!" : "DUNG HỢP HOÀN TẤT!";
                string rHex = GetRarityHex(_resultItem.GetRarity());
                _oddsSummaryText.text = $"<color=#10B981><b>{doneHeader}</b></color> <color={rHex}><b>{_resultItem.GetName()}</b></color>\n<color=#CBD5E1>Nhấp ô Thành Phẩm hoặc nút bên dưới để nhận vào túi đồ.</color>";
                _actionBtn.interactable = true;
                if (_actionBtnImg != null) _actionBtnImg.color = new Color(0.10f, 0.68f, 0.38f);
                if (_actionBtnText != null) _actionBtnText.text = "NHẬN THÀNH PHẨM VÀO TÚI";
                if (_resultOutline != null) _resultOutline.effectColor = new Color(0.20f, 0.95f, 0.52f, 1f);
                if (_resultLabel != null)
                {
                    _resultLabel.text = "NHẤP ĐỂ NHẬN";
                    _resultLabel.color = new Color(0.35f, 0.98f, 0.60f);
                }
                return;
            }

            if (_resultOutline != null) _resultOutline.effectColor = new Color(0.55f, 0.70f, 0.88f, 0.65f);
            if (_resultLabel != null) _resultLabel.color = new Color(0.75f, 0.85f, 0.95f);

            if (_actionBtnImg != null)
            {
                _actionBtnImg.color = _currentTab == ForgeTab.CRAFT_FORGE
                    ? new Color(0.90f, 0.55f, 0.15f)
                    : new Color(0.16f, 0.60f, 0.84f);
            }

            if (_currentTab == ForgeTab.CRAFT_FORGE)
            {
                if (_ingredient1 == null || _ingredient2 == null)
                {
                    _oddsSummaryText.text = "<color=#94A3B8>Hãy nhấp vật phẩm từ túi đồ bên phải để đặt vào 2 ô nguyên liệu.</color>";
                    _actionBtn.interactable = false;
                }
                else
                {
                    var r1 = _ingredient1.GetRarity();
                    var r2 = _ingredient2.GetRarity();
                    string expectedTier = GetCraftExpectedTier(r1, r2);
                    _oddsSummaryText.text = $"Dự kiến thành công: <b><color=#10B981>65%</color></b> ra trang bị <b>{expectedTier}</b> | " +
                                            $"Rủi ro: <b><color=#EF4444>35% Thất Bại</color></b> (Cháy thành tro)";
                    _actionBtn.interactable = true;
                }
            }
            else // FUSION_UPGRADE
            {
                if (_ingredient1 == null || _ingredient2 == null)
                {
                    _oddsSummaryText.text = "<color=#94A3B8>Hãy chọn 2 trang bị cùng loại & cùng phẩm cấp từ túi đồ để dung hợp.</color>";
                    _actionBtn.interactable = false;
                }
                else
                {
                    bool canFuse = CheckCanFuse(_ingredient1, _ingredient2, out string previewName, out Rarity? nextRarity);
                    if (canFuse && nextRarity.HasValue)
                    {
                        string rColor = GetRarityHex(nextRarity.Value);
                        _oddsSummaryText.text = $"<color=#38BDF8><b>HỢP LỆ (100% THÀNH CÔNG)!</b> Sẽ nâng cấp thành:</color> <color={rColor}><b>{previewName} [{nextRarity.Value}]</b></color>";
                        _actionBtn.interactable = true;
                    }
                    else
                    {
                        _oddsSummaryText.text = "<color=#EF4444><b>KHÔNG THỂ DUNG HỢP:</b> 2 món đồ phải cùng loại (hoặc cùng template) và cùng phẩm cấp (chưa đạt Tối Đa)!</color>";
                        _actionBtn.interactable = false;
                    }
                }
            }
        }

        private void UpdateSlotView(Image icon, Image border, InventoryItemInstance item)
        {
            if (icon == null || border == null) return;

            if (item != null)
            {
                icon.gameObject.SetActive(true);
                icon.sprite = item.GetIcon();
                border.color = GetRarityColor(item.GetRarity());
            }
            else
            {
                icon.gameObject.SetActive(false);
                border.color = new Color(0.2f, 0.28f, 0.38f, 0.8f);
            }
        }

        private void RefreshInventoryGrid()
        {
            if (_bagGridRoot == null || _player == null || _player.Run == null) return;
            var run = _player.Run;

            // Dọn dẹp slots cũ
            foreach (var go in _bagSlotGos)
            {
                if (go != null) Destroy(go);
            }
            _bagSlotGos.Clear();

            for (int i = 0; i < run.inventory.Count; i++)
            {
                int slotIdx = i;
                var item = run.inventory[i];

                var slotGo = new GameObject($"BagSlot_{i}", typeof(RectTransform), typeof(Image), typeof(Button));
                slotGo.transform.SetParent(_bagGridRoot, false);
                var sRt = slotGo.GetComponent<RectTransform>();
                sRt.sizeDelta = new Vector2(58f, 58f);

                var sImg = slotGo.GetComponent<Image>();
                sImg.color = item != null ? GetRarityColor(item.GetRarity()) : new Color(0.12f, 0.16f, 0.22f, 0.8f);

                var btn = slotGo.GetComponent<Button>();
                btn.onClick.AddListener(() => OnClickBagSlot(slotIdx));

                // Icon
                if (item != null)
                {
                    var iconGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                    iconGo.transform.SetParent(slotGo.transform, false);
                    var iRt = iconGo.GetComponent<RectTransform>();
                    iRt.anchorMin = Vector2.zero;
                    iRt.anchorMax = Vector2.one;
                    iRt.sizeDelta = new Vector2(-8f, -8f);

                    var iImg = iconGo.GetComponent<Image>();
                    iImg.sprite = item.GetIcon();
                    iImg.preserveAspect = true;
                    iImg.raycastTarget = false;

                    int stackCount = item.GetStackCount();
                    if (stackCount > 1)
                    {
                        var cntGo = new GameObject("StackCount", typeof(RectTransform), typeof(TextMeshProUGUI));
                        cntGo.transform.SetParent(slotGo.transform, false);
                        var cntRt = cntGo.GetComponent<RectTransform>();
                        cntRt.anchorMin = new Vector2(1f, 0f);
                        cntRt.anchorMax = new Vector2(1f, 0f);
                        cntRt.pivot = new Vector2(1f, 0f);
                        cntRt.anchoredPosition = new Vector2(-3f, 2f);
                        cntRt.sizeDelta = new Vector2(36f, 16f);
                        var cntTmp = cntGo.GetComponent<TextMeshProUGUI>();
                        cntTmp.text = $"x{stackCount}";
                        cntTmp.fontSize = 11f;
                        cntTmp.fontStyle = FontStyles.Bold;
                        cntTmp.alignment = TextAlignmentOptions.BottomRight;
                        cntTmp.color = Color.white;
                        cntTmp.outlineColor = Color.black;
                        cntTmp.outlineWidth = 0.28f;
                        cntTmp.raycastTarget = false;
                        if (GameFontManager.VietnameseFont != null) cntTmp.font = GameFontManager.VietnameseFont;
                    }

                    // Hover Event
                    var trigger = slotGo.AddComponent<EventTrigger>();
                    var entryEnter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
                    entryEnter.callback.AddListener((data) => ShowTooltip(item));
                    trigger.triggers.Add(entryEnter);

                    var entryExit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
                    entryExit.callback.AddListener((data) => HideTooltip());
                    trigger.triggers.Add(entryExit);
                }

                _bagSlotGos.Add(slotGo);
            }
        }

        private InventoryItemInstance TakeSingleItemFromBag(RunState run, int bagIndex)
        {
            var item = run.inventory[bagIndex];
            if (item == null) return null;

            if (item.kind == ItemKind.CRAFT_MATERIAL && item.craftMaterial != null && item.craftMaterial.count > 1)
            {
                var one = item.craftMaterial.Clone();
                one.count = 1;
                item.craftMaterial.count--;
                return InventoryItemInstance.CreateCraftMaterial(one);
            }
            if (item.kind == ItemKind.RUNE && item.rune != null && item.rune.count > 1)
            {
                var one = item.rune.Clone();
                one.count = 1;
                item.rune.count--;
                return InventoryItemInstance.CreateRune(one);
            }
            if (item.kind == ItemKind.PET_FOOD && item.petFood != null && item.petFood.count > 1)
            {
                var one = item.petFood.Clone();
                one.count = 1;
                item.petFood.count--;
                return InventoryItemInstance.CreatePetFood(one);
            }

            run.inventory[bagIndex] = null;
            return item;
        }

        private void OnClickBagSlot(int bagIndex)
        {
            if (_player == null || _player.Run == null) return;
            var run = _player.Run;
            if (bagIndex < 0 || bagIndex >= run.inventory.Count) return;

            HideTooltip();

            // Tự động nhận thành phẩm đang chờ trước khi chọn nguyên liệu mới (tránh ghi đè mất đồ)
            if (_resultItem != null)
            {
                OnClickResultSlot();
                if (_resultItem != null) return;
            }

            if (run.inventory[bagIndex] == null) return;

            // Đặt vào Slot 1 nếu trống
            if (_ingredient1 == null)
            {
                _ingredient1 = TakeSingleItemFromBag(run, bagIndex);
                _bagIndex1 = bagIndex;
                AudioManager.Instance?.PlayCardSelect();
            }
            // Đặt vào Slot 2 nếu trống
            else if (_ingredient2 == null)
            {
                _ingredient2 = TakeSingleItemFromBag(run, bagIndex);
                _bagIndex2 = bagIndex;
                AudioManager.Instance?.PlayCardSelect();
            }
            // Nếu cả 2 đều có đồ -> trả Slot 1 về túi và đặt món mới vào Slot 1
            else
            {
                var picked = TakeSingleItemFromBag(run, bagIndex);
                ReturnSingleItemToBagOrFloor(_ingredient1, _bagIndex1);
                _ingredient1 = picked;
                _bagIndex1 = bagIndex;
                AudioManager.Instance?.PlayCardSelect();
            }

            RefreshAll();
        }

        private void OnClickIngredientSlot(int slotNumber)
        {
            if (_player == null || _player.Run == null) return;
            HideTooltip();

            if (slotNumber == 1 && _ingredient1 != null)
            {
                ReturnSingleItemToBagOrFloor(_ingredient1, _bagIndex1);
                _ingredient1 = null;
                _bagIndex1 = -1;
                AudioManager.Instance?.PlayCardSelect();
                RefreshAll();
            }
            else if (slotNumber == 2 && _ingredient2 != null)
            {
                ReturnSingleItemToBagOrFloor(_ingredient2, _bagIndex2);
                _ingredient2 = null;
                _bagIndex2 = -1;
                AudioManager.Instance?.PlayCardSelect();
                RefreshAll();
            }
        }

        private void OnClickResultSlot()
        {
            if (_resultItem == null || _player == null || _player.Run == null) return;
            var run = _player.Run;
            HideTooltip();

            var claimed = _resultItem;
            if (run.AddToInventory(claimed))
            {
                AudioManager.Instance?.PlayCoinPickup();
                FloatingTextManager2D.Instance?.SpawnFloatingText(_player.transform.position, $"ĐÃ NHẬN: {claimed.GetName()}!", Color.green);
                HUDManager.Instance?.ShowWaveBanner($"ĐÃ NHẬN VÀO TÚI ĐỒ: <color={GetRarityHex(claimed.GetRarity())}>{claimed.GetName()}</color>");
                _resultItem = null;
                RefreshAll();
            }
            else
            {
                // Túi đồ đầy -> thả thành phẩm ra sàn ngay cạnh người chơi để không bao giờ bị kẹt trong lò rèn
                LootDropManager.Instance?.SpawnFloorItem(_player.transform.position, claimed);
                AudioManager.Instance?.PlayCoinPickup();
                FloatingTextManager2D.Instance?.SpawnFloatingText(_player.transform.position, "TÚI ĐỒ ĐẦY - THÀNH PHẨM RƠI XUỐNG SÀN!", Color.yellow);
                HUDManager.Instance?.ShowWaveBanner($"TÚI ĐỒ ĐẦY! <color={GetRarityHex(claimed.GetRarity())}>{claimed.GetName()}</color> đã rơi xuống sàn!");
                _resultItem = null;
                RefreshAll();
            }
        }

        private void OnActionButtonClicked()
        {
            // Nếu đang có thành phẩm trong ô kết quả -> bấm nút sẽ nhận ngay vào túi đồ
            if (_resultItem != null)
            {
                OnClickResultSlot();
                return;
            }

            if (_currentTab == ForgeTab.CRAFT_FORGE)
            {
                ExecuteCraftForge();
            }
            else
            {
                ExecuteFusion();
            }
        }

        // ==========================================
        // 1. THỰC HIỆN RÈN VŨ KHÍ / TRANG BỊ
        // ==========================================
        private void ExecuteCraftForge()
        {
            if (_ingredient1 == null || _ingredient2 == null) return;
            HideTooltip();

            float roll = UnityEngine.Random.value;

            // 35% Thất bại (Không rèn ra gì)
            if (roll < 0.35f)
            {
                _ingredient1 = null;
                _bagIndex1 = -1;
                _ingredient2 = null;
                _bagIndex2 = -1;
                _resultItem = null;

                AudioManager.Instance?.PlayPlayerHurt(false, true);
                FloatingTextManager2D.Instance?.SpawnFloatingText(_player.transform.position, "RÈN THẤT BẠI! (-35% RỦI RO)", Color.red);
                HUDManager.Instance?.ShowWaveBanner("<color=#EF4444>RÈN THẤT BẠI!</color> Nguyên liệu đã tan thành tro bụi!");
                RefreshAll();
                _oddsSummaryText.text = "<color=#EF4444><b>RÈN THẤT BẠI!</b> Nguyên liệu đã bị ngọn lửa lò nung thiêu rụi thành tro bụi (-35%).</color>";
                return;
            }

            // 65% Thành công (Nguyên liệu càng cao cấp, tỷ lệ rèn ra đồ phẩm cấp cao càng lớn)
            var r1 = _ingredient1.GetRarity();
            var r2 = _ingredient2.GetRarity();
            Rarity craftRarity = RollCraftRarity(r1, r2);

            var rng = new System.Random();
            InventoryItemInstance output;
            if (UnityEngine.Random.value < 0.50f)
            {
                var wpn = WeaponDatabase.RollWeaponOfRarity(rng, craftRarity);
                output = InventoryItemInstance.CreateWeapon(wpn);
            }
            else
            {
                var gear = EquipmentDatabase.RollEquipmentOfRarity(rng, craftRarity);
                output = InventoryItemInstance.CreateGear(gear);
            }

            _resultItem = output;
            _ingredient1 = null;
            _bagIndex1 = -1;
            _ingredient2 = null;
            _bagIndex2 = -1;

            AudioManager.Instance?.PlayCoinPickup();
            string rColor = GetRarityHex(craftRarity);
            FloatingTextManager2D.Instance?.SpawnFloatingText(_player.transform.position, $"RÈN THÀNH CÔNG: {output.GetName()} [{craftRarity}]!", Color.green);
            HUDManager.Instance?.ShowWaveBanner($"RÈN THÀNH CÔNG: <color={rColor}>{output.GetName()} [{craftRarity}]</color>!");

            RefreshAll();
        }

        private Rarity RollCraftRarity(Rarity r1, Rarity r2)
        {
            int maxR = Mathf.Max((int)r1, (int)r2);
            float p = UnityEngine.Random.value;

            // Nguyên liệu phẩm cấp càng cao, tỷ lệ ra đồ phẩm cấp cao càng vượt trội
            if (maxR >= (int)Rarity.LEGENDARY)
            {
                if (p < 0.50f) return Rarity.LEGENDARY;
                if (p < 0.90f) return Rarity.EPIC;
                return Rarity.RARE;
            }
            else if (maxR == (int)Rarity.EPIC)
            {
                if (p < 0.25f) return Rarity.LEGENDARY;
                if (p < 0.85f) return Rarity.EPIC;
                return Rarity.RARE;
            }
            else if (maxR == (int)Rarity.RARE)
            {
                if (p < 0.10f) return Rarity.LEGENDARY;
                if (p < 0.55f) return Rarity.EPIC;
                if (p < 0.92f) return Rarity.RARE;
                return Rarity.UNCOMMON;
            }
            else if (maxR == (int)Rarity.UNCOMMON)
            {
                if (p < 0.05f) return Rarity.LEGENDARY;
                if (p < 0.25f) return Rarity.EPIC;
                if (p < 0.75f) return Rarity.RARE;
                return Rarity.UNCOMMON;
            }
            else // COMMON
            {
                if (p < 0.12f) return Rarity.RARE;
                if (p < 0.65f) return Rarity.UNCOMMON;
                return Rarity.COMMON;
            }
        }

        private string GetCraftExpectedTier(Rarity r1, Rarity r2)
        {
            int maxR = Mathf.Max((int)r1, (int)r2);
            if (maxR >= 4) return "[HUYỀN THOẠI / SỬ THI]";
            if (maxR == 3) return "[SỬ THI / HUYỀN THOẠI]";
            if (maxR == 2) return "[HIẾM / SỬ THI]";
            if (maxR == 1) return "[HIẾM / KHÔNG PHỔ BIẾN]";
            return "[KHÔNG PHỔ BIẾN / HIẾM]";
        }

        // ==========================================
        // 2. THỰC HIỆN DUNG HỢP TRANG BỊ
        // ==========================================
        private void ExecuteFusion()
        {
            HideTooltip();
            if (!CheckCanFuse(_ingredient1, _ingredient2, out string previewName, out Rarity? nextRarity))
            {
                FloatingTextManager2D.Instance?.SpawnFloatingText(_player.transform.position, "HAI MÓN ĐỒ KHÔNG THỂ DUNG HỢP!", Color.red);
                return;
            }

            InventoryItemInstance fusedItem = null;
            List<RuneItemInstance> leftoverRunes = null;

            // Dung hợp Vũ Khí
            if (_ingredient1.kind == ItemKind.WEAPON && _ingredient2.kind == ItemKind.WEAPON)
            {
                var fus = WeaponDatabase.FuseWeapons(_ingredient1.weapon, _ingredient2.weapon);
                if (fus != null && fus.newWeapon != null)
                {
                    fusedItem = InventoryItemInstance.CreateWeapon(fus.newWeapon);
                    leftoverRunes = fus.leftoverRunes;
                }
            }
            // Dung hợp Giáp / Mũ / Giày / Nhẫn
            else if (_ingredient1.kind == ItemKind.GEAR && _ingredient2.kind == ItemKind.GEAR)
            {
                var fus = EquipmentDatabase.FuseEquipment(_ingredient1.gear, _ingredient2.gear);
                if (fus != null && fus.newGear != null)
                {
                    fusedItem = InventoryItemInstance.CreateGear(fus.newGear);
                    leftoverRunes = fus.leftoverRunes;
                }
            }
            // Dung hợp Túi đồ
            else if (_ingredient1.kind == ItemKind.BAG && _ingredient2.kind == ItemKind.BAG)
            {
                var fus = EquipmentDatabase.FuseBags(_ingredient1.bag, _ingredient2.bag);
                if (fus != null)
                {
                    fusedItem = InventoryItemInstance.CreateBag(fus);
                }
            }
            // Dung hợp Pet
            else if (_ingredient1.kind == ItemKind.PET && _ingredient2.kind == ItemKind.PET)
            {
                var fus = PetDatabase.FusePets(_ingredient1.pet, _ingredient2.pet);
                if (fus != null)
                {
                    fusedItem = InventoryItemInstance.CreatePet(fus);
                }
            }

            if (fusedItem != null)
            {
                _resultItem = fusedItem;
                _ingredient1 = null;
                _bagIndex1 = -1;
                _ingredient2 = null;
                _bagIndex2 = -1;

                // Trả lại các Rune dư ra sau khi dung hợp (tránh mất Rune đã khảm)
                if (leftoverRunes != null && leftoverRunes.Count > 0 && _player != null && _player.Run != null)
                {
                    foreach (var rune in leftoverRunes)
                    {
                        if (rune == null) continue;
                        var runeInst = InventoryItemInstance.CreateRune(rune);
                        if (!_player.Run.AddToInventory(runeInst))
                        {
                            LootDropManager.Instance?.SpawnFloorItem(_player.transform.position, runeInst);
                        }
                    }
                    FloatingTextManager2D.Instance?.SpawnFloatingText(_player.transform.position + Vector3.up * 0.5f, $"HOÀN TRẢ {leftoverRunes.Count} RUNE DƯ!", new Color(0.75f, 0.45f, 1f));
                }

                AudioManager.Instance?.PlayCoinPickup();
                string rColor = GetRarityHex(fusedItem.GetRarity());
                FloatingTextManager2D.Instance?.SpawnFloatingText(_player.transform.position, $"DUNG HỢP THÀNH CÔNG: {fusedItem.GetName()} [{fusedItem.GetRarity()}]!", Color.green);
                HUDManager.Instance?.ShowWaveBanner($"DUNG HỢP THÀNH CÔNG: <color={rColor}>{fusedItem.GetName()} [{fusedItem.GetRarity()}]</color> (+1 BẬC PHẨM CẤP)!");

                RefreshAll();
            }
        }

        private bool CheckCanFuse(InventoryItemInstance i1, InventoryItemInstance i2, out string previewName, out Rarity? nextRarity)
        {
            previewName = "";
            nextRarity = null;
            if (i1 == null || i2 == null) return false;

            if (i1.kind != i2.kind) return false;

            if (i1.kind == ItemKind.WEAPON)
            {
                if (i1.weapon == null || i2.weapon == null) return false;
                if (!WeaponDatabase.CanFuseWeapons(i1.weapon, i2.weapon)) return false;
                nextRarity = WeaponDatabase.GetNextRarity(i1.weapon.rarity);
                previewName = i1.GetName();
                return nextRarity.HasValue;
            }
            else if (i1.kind == ItemKind.GEAR)
            {
                if (i1.gear == null || i2.gear == null) return false;
                if (!EquipmentDatabase.CanFuseEquipment(i1.gear, i2.gear)) return false;
                nextRarity = WeaponDatabase.GetNextRarity(i1.gear.rarity);
                previewName = i1.GetName();
                return nextRarity.HasValue;
            }
            else if (i1.kind == ItemKind.BAG)
            {
                if (i1.bag == null || i2.bag == null) return false;
                if (!EquipmentDatabase.CanFuseBags(i1.bag, i2.bag)) return false;
                nextRarity = WeaponDatabase.GetNextRarity(i1.bag.rarity);
                previewName = i1.GetName();
                return nextRarity.HasValue;
            }
            else if (i1.kind == ItemKind.PET)
            {
                if (i1.pet == null || i2.pet == null) return false;
                if (!PetDatabase.CanFusePets(i1.pet, i2.pet)) return false;
                nextRarity = WeaponDatabase.GetNextRarity(i1.pet.rarity);
                previewName = i1.GetName();
                return nextRarity.HasValue;
            }

            return false;
        }

        private void ShowTooltip(InventoryItemInstance item)
        {
            if (_tooltipGo == null || item == null) return;
            _tooltipGo.SetActive(true);
            _tooltipGo.transform.SetAsLastSibling();

            _tooltipTitle.text = $"{item.GetName()} [{item.GetRarity()}]";
            _tooltipTitle.color = GetRarityColor(item.GetRarity());

            string desc = "";
            if (item.kind == ItemKind.WEAPON && item.weapon != null)
            {
                desc = $"Sát thương: {item.weapon.stats.damage}\n" +
                       $"Độ bền: {item.weapon.durability}/{item.weapon.maxDurability}\n" +
                       $"Tốc độ: {item.weapon.stats.cooldown:F0}ms";
            }
            else if (item.kind == ItemKind.GEAR && item.gear != null)
            {
                string modStr = "";
                if (item.gear.modifiers != null)
                {
                    if (item.gear.modifiers.modArmor > 0) modStr += $"+{item.gear.modifiers.modArmor} Giáp ";
                    if (item.gear.modifiers.modMaxHp > 0) modStr += $"+{item.gear.modifiers.modMaxHp} Máu ";
                    if (item.gear.modifiers.modDamage > 0) modStr += $"+{item.gear.modifiers.modDamage * 100:F0}% ST ";
                }
                desc = $"Độ bền: {item.gear.durability}/{item.gear.maxDurability}\n" +
                       (string.IsNullOrEmpty(modStr) ? $"Vị trí: {item.gear.slot}" : modStr.Trim());
            }
            else if (item.kind == ItemKind.BAG && item.bag != null)
            {
                desc = $"Dung tích: {item.bag.capacity} ô\n{item.bag.buffDesc}";
            }
            else if (item.kind == ItemKind.CRAFT_MATERIAL && item.craftMaterial != null)
            {
                desc = $"Số lượng: {item.craftMaterial.count}\nNguyên liệu rèn trang bị tại Lò rèn Người Lùn.";
            }
            else if (item.kind == ItemKind.RUNE && item.rune != null)
            {
                desc = $"Số lượng: {item.rune.count}\n{item.rune.description}";
            }
            else
            {
                desc = $"Loại: {ItemInfoFormatter.KindLabel(item)}";
            }
            _tooltipDesc.text = desc;

            // Đặt vị trí tooltip theo chuột trong hệ tọa độ cửa sổ ForgeWindow và giới hạn không tràn viền
            var parentRt = _winRt != null ? _winRt : _modalRoot.GetComponent<RectTransform>();
            var canvas = _modalRoot.GetComponentInParent<Canvas>();
            Camera uiCam = (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay) ? canvas.worldCamera : null;
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRt, Input.mousePosition, uiCam, out localPoint);
            float tx = Mathf.Clamp(localPoint.x + 145f, -320f, 320f);
            float ty = Mathf.Clamp(localPoint.y + 62f, -210f, 210f);
            _tooltipGo.GetComponent<RectTransform>().anchoredPosition = new Vector2(tx, ty);
        }

        private void HideTooltip()
        {
            if (_tooltipGo != null) _tooltipGo.SetActive(false);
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

        private string GetRarityHex(Rarity r)
        {
            switch (r)
            {
                case Rarity.UNCOMMON: return "#34D399";
                case Rarity.RARE: return "#38BDF8";
                case Rarity.EPIC: return "#C084FC";
                case Rarity.LEGENDARY: return "#FBBF24";
                default: return "#F1F5F9";
            }
        }
    }
}
