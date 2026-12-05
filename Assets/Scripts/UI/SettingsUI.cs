using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.UI
{
    /// <summary>
    /// Giao diện Cài Đặt (Settings Modal) phong cách Pixel-Art lấy cảm hứng từ Soul Knight & Minecraft.
    /// Mở được từ cả Menu Chính (MainMenuUI) và Menu Tạm Dừng (PauseUI).
    /// </summary>
    public class SettingsUI : MonoBehaviour
    {
        private static SettingsUI _instance;
        public static SettingsUI Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<SettingsUI>(true);
                    if (_instance == null)
                    {
                        var canvas = FindObjectOfType<Canvas>();
                        if (canvas != null)
                        {
                            var go = new GameObject("SettingsModal", typeof(RectTransform), typeof(SettingsUI));
                            go.transform.SetParent(canvas.transform, false);
                            _instance = go.GetComponent<SettingsUI>();
                        }
                    }
                }
                return _instance;
            }
        }

        public enum SettingsTab
        {
            DISPLAY_PERF = 0,
            AUDIO        = 1,
            GAMEPLAY     = 2,
            CONTROLS_SYS = 3
        }

        private GameObject _modalRoot;
        private bool _isOpen = false;
        private SettingsTab _currentTab = SettingsTab.DISPLAY_PERF;
        private Action _onClosedCallback;

        // Tab UI
        private Image[] _tabBgs = new Image[4];
        private Outline[] _tabOutlines = new Outline[4];
        private TextMeshProUGUI[] _tabTexts = new TextMeshProUGUI[4];
        private GameObject[] _tabPages = new GameObject[4];
        private TextMeshProUGUI _categoryHeaderTitle;
        private Image _categoryHeaderIcon;
        private TextMeshProUGUI _footerInfoText;

        // Display & Perf Controls
        private TextMeshProUGUI _displayModeValText;
        private TextMeshProUGUI _resolutionValText;
        private Image _vsyncToggleBg;
        private RectTransform _vsyncKnobRt;
        private TextMeshProUGUI _vsyncStateText;
        private TextMeshProUGUI _fpsValText;
        private TextMeshProUGUI _fpsHintText;
        private TextMeshProUGUI _qualityValText;
        private Image _showFpsToggleBg;
        private RectTransform _showFpsKnobRt;
        private TextMeshProUGUI _showFpsStateText;

        // Audio Controls
        private Slider _masterSlider;
        private RectTransform _masterSliderRt;
        private TextMeshProUGUI _masterPctText;
        private Slider _musicSlider;
        private RectTransform _musicSliderRt;
        private TextMeshProUGUI _musicPctText;
        private Slider _sfxSlider;
        private RectTransform _sfxSliderRt;
        private TextMeshProUGUI _sfxPctText;

        // Gameplay Controls
        private Image _shakeToggleBg;
        private RectTransform _shakeKnobRt;
        private TextMeshProUGUI _shakeStateText;
        private Image _hitStopToggleBg;
        private RectTransform _hitStopKnobRt;
        private TextMeshProUGUI _hitStopStateText;
        private Image _dmgTextToggleBg;
        private RectTransform _dmgTextKnobRt;
        private TextMeshProUGUI _dmgTextStateText;
        private TextMeshProUGUI _attackModeValText;
        private Slider _camSmoothSlider;
        private RectTransform _camSmoothSliderRt;
        private TextMeshProUGUI _camSmoothPctText;

        // Controls & Sys Info
        private TextMeshProUGUI _sysInfoText;

        // FPS live sampler for footer
        private float _fpsTimer = 0f;
        private int _fpsCount = 0;
        private int _lastMeasuredFps = 60;

        // Pixel Sprites Cache
        private static Sprite _iconDisplay;
        private static Sprite _iconAudio;
        private static Sprite _iconGameplay;
        private static Sprite _iconControls;
        private static Sprite _iconCloseX;

        public bool IsOpen => _isOpen;

        private void Awake()
        {
            if (_instance == null) _instance = this;
        }

        public void Open(Action onClosed = null)
        {
            GameSettingsManager.EnsureInitialized();
            _onClosedCallback = onClosed;
            EnsureUI();

            _isOpen = true;
            _modalRoot.SetActive(true);
            _modalRoot.transform.SetAsLastSibling();

            SwitchTab(_currentTab);
            RefreshAllValues();
            GameFontManager.ApplyToHierarchy(_modalRoot);
        }

        public void Close()
        {
            if (!_isOpen) return;
            _isOpen = false;
            if (_modalRoot != null) _modalRoot.SetActive(false);
            _onClosedCallback?.Invoke();
            _onClosedCallback = null;
        }

        private void Update()
        {
            if (!_isOpen) return;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                Close();
                return;
            }

            // Live FPS footer update even at timeScale = 0
            _fpsCount++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= 0.45f)
            {
                _lastMeasuredFps = Mathf.RoundToInt(_fpsCount / _fpsTimer);
                _fpsCount = 0;
                _fpsTimer = 0f;
                UpdateFooterText();
            }

            // Hỗ trợ kéo chuột mượt mà cho tất cả thanh Slider khi Time.timeScale == 0
            if (Input.GetMouseButton(0))
            {
                HandleSliderDrag(_masterSlider, _masterSliderRt);
                HandleSliderDrag(_musicSlider, _musicSliderRt);
                HandleSliderDrag(_sfxSlider, _sfxSliderRt);
                HandleSliderDrag(_camSmoothSlider, _camSmoothSliderRt);
            }
        }

        private void HandleSliderDrag(Slider slider, RectTransform sliderRt)
        {
            if (slider == null || sliderRt == null || !slider.gameObject.activeInHierarchy) return;
            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(sliderRt, Input.mousePosition, null, out Vector2 localPt))
            {
                float w = sliderRt.rect.width;
                if (w > 0f && localPt.x >= -w * 0.5f - 10f && localPt.x <= w * 0.5f + 10f &&
                    localPt.y >= -18f && localPt.y <= 18f)
                {
                    float norm = Mathf.Clamp01((localPt.x + w * 0.5f) / w);
                    slider.value = Mathf.Lerp(slider.minValue, slider.maxValue, norm);
                }
            }
        }

        // =========================================================================
        // UI CONSTRUCTION (SOUL KNIGHT + MINECRAFT PIXEL-ART AESTHETIC)
        // =========================================================================

        private void EnsureUI()
        {
            if (_modalRoot != null) return;

            EnsurePixelIcons();

            Transform canvasTr = transform.parent != null && transform.parent.GetComponent<Canvas>() != null ? transform.parent : null;
            if (canvasTr == null)
            {
                var c = FindObjectOfType<Canvas>();
                if (c != null) canvasTr = c.transform;
            }
            if (canvasTr == null) canvasTr = transform;

            // 1. Fullscreen Dim Overlay
            _modalRoot = new GameObject("Settings_ModalRoot", typeof(RectTransform), typeof(Image));
            _modalRoot.transform.SetParent(canvasTr, false);
            var rootRt = _modalRoot.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.sizeDelta = Vector2.zero;
            var rootImg = _modalRoot.GetComponent<Image>();
            rootImg.color = new Color(0.01f, 0.02f, 0.05f, 0.86f);
            rootImg.raycastTarget = true;

            // 2. Main Pixel Frame Container (860 x 530)
            var winGo = new GameObject("SettingsWindow", typeof(RectTransform), typeof(Image), typeof(Outline));
            winGo.transform.SetParent(_modalRoot.transform, false);
            var winRt = winGo.GetComponent<RectTransform>();
            winRt.anchorMin = new Vector2(0.5f, 0.5f);
            winRt.anchorMax = new Vector2(0.5f, 0.5f);
            winRt.pivot = new Vector2(0.5f, 0.5f);
            winRt.sizeDelta = new Vector2(860f, 530f);

            var winImg = winGo.GetComponent<Image>();
            winImg.color = new Color(0.08f, 0.11f, 0.16f, 0.99f); // Dark slate navy
            var winOut = winGo.GetComponent<Outline>();
            winOut.effectColor = new Color(0.32f, 0.45f, 0.65f, 0.95f); // Crisp pixel border
            winOut.effectDistance = new Vector2(3f, -3f);

            // Inner pixel inset frame
            var innerBorderGo = new GameObject("InnerFrame", typeof(RectTransform), typeof(Image), typeof(Outline));
            innerBorderGo.transform.SetParent(winGo.transform, false);
            var ibRt = innerBorderGo.GetComponent<RectTransform>();
            ibRt.anchorMin = Vector2.zero;
            ibRt.anchorMax = Vector2.one;
            ibRt.offsetMin = new Vector2(8f, 8f);
            ibRt.offsetMax = new Vector2(-8f, -8f);
            innerBorderGo.GetComponent<Image>().color = new Color(0.05f, 0.07f, 0.11f, 0.95f);
            innerBorderGo.GetComponent<Image>().raycastTarget = false;
            var ibOut = innerBorderGo.GetComponent<Outline>();
            ibOut.effectColor = new Color(0.18f, 0.24f, 0.34f, 1f);
            ibOut.effectDistance = new Vector2(2f, -2f);

            // 3. Soul Knight Crimson Pixel Ribbon Banner at Top Center
            BuildPixelRibbonHeader(winGo.transform);

            // 4. Close [X] Button (Top Right, Crimson Pixel Square)
            var closeGo = new GameObject("BtnCloseSettings", typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
            closeGo.transform.SetParent(winGo.transform, false);
            var cRt = closeGo.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(1f, 1f);
            cRt.anchorMax = new Vector2(1f, 1f);
            cRt.pivot = new Vector2(1f, 1f);
            cRt.anchoredPosition = new Vector2(-14f, -14f);
            cRt.sizeDelta = new Vector2(40f, 40f);
            closeGo.GetComponent<Image>().color = new Color(0.82f, 0.18f, 0.22f, 1f);
            var cOut = closeGo.GetComponent<Outline>();
            cOut.effectColor = new Color(0.15f, 0.04f, 0.05f, 1f);
            cOut.effectDistance = new Vector2(2f, -2f);
            closeGo.GetComponent<Button>().onClick.AddListener(Close);

            var closeIconGo = new GameObject("IconX", typeof(RectTransform), typeof(Image));
            closeIconGo.transform.SetParent(closeGo.transform, false);
            var ciRt = closeIconGo.GetComponent<RectTransform>();
            ciRt.sizeDelta = new Vector2(22f, 22f);
            var ciImg = closeIconGo.GetComponent<Image>();
            ciImg.sprite = _iconCloseX;
            ciImg.preserveAspect = true;
            ciImg.raycastTarget = false;

            // 5. Left Sidebar Tabs (Minecraft / Soul Knight Hybrid Category Tabs)
            var sideGo = new GameObject("LeftCategorySidebar", typeof(RectTransform), typeof(Image), typeof(Outline));
            sideGo.transform.SetParent(winGo.transform, false);
            var sideRt = sideGo.GetComponent<RectTransform>();
            sideRt.anchorMin = new Vector2(0f, 0f);
            sideRt.anchorMax = new Vector2(0f, 1f);
            sideRt.pivot = new Vector2(0f, 0.5f);
            sideRt.anchoredPosition = new Vector2(18f, -4f);
            sideRt.sizeDelta = new Vector2(215f, -110f);
            sideGo.GetComponent<Image>().color = new Color(0.06f, 0.09f, 0.14f, 0.98f);
            var sideOut = sideGo.GetComponent<Outline>();
            sideOut.effectColor = new Color(0.22f, 0.30f, 0.44f, 0.9f);
            sideOut.effectDistance = new Vector2(2f, -2f);

            string[] tabLabels =
            {
                "HIỂN THỊ & FPS",
                "ÂM THANH",
                "TRẢI NGHIỆM",
                "ĐIỀU KHIỂN & PC"
            };
            Sprite[] tabIcons = { _iconDisplay, _iconAudio, _iconGameplay, _iconControls };

            for (int i = 0; i < 4; i++)
            {
                int idx = i;
                var tabGo = new GameObject($"TabBtn_{i}", typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
                tabGo.transform.SetParent(sideGo.transform, false);
                var tRt = tabGo.GetComponent<RectTransform>();
                tRt.anchorMin = new Vector2(0.5f, 1f);
                tRt.anchorMax = new Vector2(0.5f, 1f);
                tRt.pivot = new Vector2(0.5f, 1f);
                tRt.anchoredPosition = new Vector2(0f, -16f - i * 62f);
                tRt.sizeDelta = new Vector2(195f, 52f);

                _tabBgs[i] = tabGo.GetComponent<Image>();
                _tabOutlines[i] = tabGo.GetComponent<Outline>();
                _tabOutlines[i].effectDistance = new Vector2(2f, -2f);
                tabGo.GetComponent<Button>().onClick.AddListener(() =>
                {
                    AudioManager.Instance?.PlayCardSelect();
                    SwitchTab((SettingsTab)idx);
                });

                var icoGo = new GameObject("Icon", typeof(RectTransform), typeof(Image));
                icoGo.transform.SetParent(tabGo.transform, false);
                var iRt = icoGo.GetComponent<RectTransform>();
                iRt.anchorMin = new Vector2(0f, 0.5f);
                iRt.anchorMax = new Vector2(0f, 0.5f);
                iRt.pivot = new Vector2(0f, 0.5f);
                iRt.anchoredPosition = new Vector2(12f, 0f);
                iRt.sizeDelta = new Vector2(24f, 24f);
                var iImg = icoGo.GetComponent<Image>();
                iImg.sprite = tabIcons[i];
                iImg.preserveAspect = true;
                iImg.raycastTarget = false;

                var lblGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
                lblGo.transform.SetParent(tabGo.transform, false);
                var lRt = lblGo.GetComponent<RectTransform>();
                lRt.anchorMin = Vector2.zero;
                lRt.anchorMax = Vector2.one;
                lRt.offsetMin = new Vector2(44f, 4f);
                lRt.offsetMax = new Vector2(-8f, -4f);
                _tabTexts[i] = lblGo.GetComponent<TextMeshProUGUI>();
                _tabTexts[i].text = tabLabels[i];
                _tabTexts[i].fontSize = 13.5f;
                _tabTexts[i].fontStyle = FontStyles.Bold;
                _tabTexts[i].alignment = TextAlignmentOptions.Left;
                _tabTexts[i].raycastTarget = false;
            }

            // 6. Right Content Area (Category Header + Scrollable Rows)
            var contentAreaGo = new GameObject("RightContentPanel", typeof(RectTransform), typeof(Image), typeof(Outline));
            contentAreaGo.transform.SetParent(winGo.transform, false);
            var caRt = contentAreaGo.GetComponent<RectTransform>();
            caRt.anchorMin = new Vector2(1f, 0f);
            caRt.anchorMax = new Vector2(1f, 1f);
            caRt.pivot = new Vector2(1f, 0.5f);
            caRt.anchoredPosition = new Vector2(-18f, -4f);
            caRt.sizeDelta = new Vector2(598f, -110f);
            contentAreaGo.GetComponent<Image>().color = new Color(0.06f, 0.08f, 0.13f, 0.98f);
            var caOut = contentAreaGo.GetComponent<Outline>();
            caOut.effectColor = new Color(0.22f, 0.30f, 0.44f, 0.9f);
            caOut.effectDistance = new Vector2(2f, -2f);

            // Category Sub-Ribbon Header inside Right Panel (like Soul Knight's sub-ribbon)
            var subHdrGo = new GameObject("CategorySubHeader", typeof(RectTransform), typeof(Image), typeof(Outline));
            subHdrGo.transform.SetParent(contentAreaGo.transform, false);
            var shRt = subHdrGo.GetComponent<RectTransform>();
            shRt.anchorMin = new Vector2(0.5f, 1f);
            shRt.anchorMax = new Vector2(0.5f, 1f);
            shRt.pivot = new Vector2(0.5f, 1f);
            shRt.anchoredPosition = new Vector2(0f, -12f);
            shRt.sizeDelta = new Vector2(560f, 38f);
            subHdrGo.GetComponent<Image>().color = new Color(0.52f, 0.12f, 0.16f, 0.95f);
            var shOut = subHdrGo.GetComponent<Outline>();
            shOut.effectColor = new Color(0.20f, 0.04f, 0.06f, 1f);
            shOut.effectDistance = new Vector2(2f, -2f);

            var shIcoGo = new GameObject("SubIcon", typeof(RectTransform), typeof(Image));
            shIcoGo.transform.SetParent(subHdrGo.transform, false);
            var shiRt = shIcoGo.GetComponent<RectTransform>();
            shiRt.anchorMin = new Vector2(0f, 0.5f);
            shiRt.anchorMax = new Vector2(0f, 0.5f);
            shiRt.pivot = new Vector2(0f, 0.5f);
            shiRt.anchoredPosition = new Vector2(16f, 0f);
            shiRt.sizeDelta = new Vector2(22f, 22f);
            _categoryHeaderIcon = shIcoGo.GetComponent<Image>();
            _categoryHeaderIcon.preserveAspect = true;
            _categoryHeaderIcon.raycastTarget = false;

            var shTxtGo = new GameObject("SubTitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            shTxtGo.transform.SetParent(subHdrGo.transform, false);
            var shtRt = shTxtGo.GetComponent<RectTransform>();
            shtRt.anchorMin = Vector2.zero;
            shtRt.anchorMax = Vector2.one;
            shtRt.offsetMin = new Vector2(46f, 0f);
            shtRt.offsetMax = new Vector2(-16f, 0f);
            _categoryHeaderTitle = shTxtGo.GetComponent<TextMeshProUGUI>();
            _categoryHeaderTitle.fontSize = 15.5f;
            _categoryHeaderTitle.fontStyle = FontStyles.Bold;
            _categoryHeaderTitle.alignment = TextAlignmentOptions.Left;
            _categoryHeaderTitle.color = new Color(1f, 0.95f, 0.85f);
            _categoryHeaderTitle.raycastTarget = false;

            // ScrollRect host for tab pages
            var scrollGo = new GameObject("PagesHost", typeof(RectTransform), typeof(Image), typeof(Mask));
            scrollGo.transform.SetParent(contentAreaGo.transform, false);
            var scRt = scrollGo.GetComponent<RectTransform>();
            scRt.anchorMin = Vector2.zero;
            scRt.anchorMax = Vector2.one;
            scRt.offsetMin = new Vector2(12f, 12f);
            scRt.offsetMax = new Vector2(-12f, -58f);
            scrollGo.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.01f);
            scrollGo.GetComponent<Mask>().showMaskGraphic = false;

            BuildTabDisplayAndPerformance(scrollGo.transform);
            BuildTabAudio(scrollGo.transform);
            BuildTabGameplay(scrollGo.transform);
            BuildTabControlsAndSysInfo(scrollGo.transform);

            // 7. Bottom Footer Bar (Status + Reset + Apply & Close)
            var footerGo = new GameObject("FooterBar", typeof(RectTransform));
            footerGo.transform.SetParent(winGo.transform, false);
            var fRt = footerGo.GetComponent<RectTransform>();
            fRt.anchorMin = new Vector2(0f, 0f);
            fRt.anchorMax = new Vector2(1f, 0f);
            fRt.pivot = new Vector2(0.5f, 0f);
            fRt.anchoredPosition = new Vector2(0f, 14f);
            fRt.sizeDelta = new Vector2(-36f, 40f);

            var fTxtGo = new GameObject("LiveStatus", typeof(RectTransform), typeof(TextMeshProUGUI));
            fTxtGo.transform.SetParent(footerGo.transform, false);
            var ftRt = fTxtGo.GetComponent<RectTransform>();
            ftRt.anchorMin = new Vector2(0f, 0f);
            ftRt.anchorMax = new Vector2(0.55f, 1f);
            ftRt.sizeDelta = Vector2.zero;
            _footerInfoText = fTxtGo.GetComponent<TextMeshProUGUI>();
            _footerInfoText.fontSize = 12f;
            _footerInfoText.alignment = TextAlignmentOptions.Left;
            _footerInfoText.color = new Color(0.65f, 0.78f, 0.92f);
            _footerInfoText.raycastTarget = false;

            // Reset Default Button
            var resetBtnGo = CreatePixelButton(footerGo.transform, "MẶC ĐỊNH", new Vector2(170f, 36f),
                new Color(0.24f, 0.28f, 0.36f, 1f), new Color(0.55f, 0.65f, 0.78f, 0.9f), () =>
                {
                    AudioManager.Instance?.PlayCardSelect();
                    GameSettingsManager.ResetToDefaults();
                    RefreshAllValues();
                });
            var rRt = resetBtnGo.GetComponent<RectTransform>();
            rRt.anchorMin = new Vector2(1f, 0.5f);
            rRt.anchorMax = new Vector2(1f, 0.5f);
            rRt.pivot = new Vector2(1f, 0.5f);
            rRt.anchoredPosition = new Vector2(-192f, 0f);

            // Apply & Close Button
            var doneBtnGo = CreatePixelButton(footerGo.transform, "ÁP DỤNG & ĐÓNG", new Vector2(180f, 36f),
                new Color(0.10f, 0.55f, 0.30f, 1f), new Color(0.95f, 0.80f, 0.25f, 0.95f), () =>
                {
                    AudioManager.Instance?.PlayCardSelect();
                    Close();
                });
            var dRt = doneBtnGo.GetComponent<RectTransform>();
            dRt.anchorMin = new Vector2(1f, 0.5f);
            dRt.anchorMax = new Vector2(1f, 0.5f);
            dRt.pivot = new Vector2(1f, 0.5f);
            dRt.anchoredPosition = new Vector2(0f, 0f);

            _modalRoot.SetActive(false);
        }

        private void BuildPixelRibbonHeader(Transform parent)
        {
            // Left & right darker crimson folded tails
            var leftTail = new GameObject("RibbonTailL", typeof(RectTransform), typeof(Image), typeof(Outline));
            leftTail.transform.SetParent(parent, false);
            var ltRt = leftTail.GetComponent<RectTransform>();
            ltRt.anchorMin = new Vector2(0.5f, 1f);
            ltRt.anchorMax = new Vector2(0.5f, 1f);
            ltRt.pivot = new Vector2(0.5f, 0.5f);
            ltRt.anchoredPosition = new Vector2(-148f, -14f);
            ltRt.sizeDelta = new Vector2(52f, 36f);
            leftTail.GetComponent<Image>().color = new Color(0.45f, 0.08f, 0.12f, 1f);
            leftTail.GetComponent<Outline>().effectColor = new Color(0.12f, 0.02f, 0.03f, 1f);
            leftTail.GetComponent<Outline>().effectDistance = new Vector2(2f, -2f);

            var rightTail = new GameObject("RibbonTailR", typeof(RectTransform), typeof(Image), typeof(Outline));
            rightTail.transform.SetParent(parent, false);
            var rtRt = rightTail.GetComponent<RectTransform>();
            rtRt.anchorMin = new Vector2(0.5f, 1f);
            rtRt.anchorMax = new Vector2(0.5f, 1f);
            rtRt.pivot = new Vector2(0.5f, 0.5f);
            rtRt.anchoredPosition = new Vector2(148f, -14f);
            rtRt.sizeDelta = new Vector2(52f, 36f);
            rightTail.GetComponent<Image>().color = new Color(0.45f, 0.08f, 0.12f, 1f);
            rightTail.GetComponent<Outline>().effectColor = new Color(0.12f, 0.02f, 0.03f, 1f);
            rightTail.GetComponent<Outline>().effectDistance = new Vector2(2f, -2f);

            // Main center ribbon banner
            var banner = new GameObject("RibbonBanner", typeof(RectTransform), typeof(Image), typeof(Outline));
            banner.transform.SetParent(parent, false);
            var bRt = banner.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(0.5f, 1f);
            bRt.anchorMax = new Vector2(0.5f, 1f);
            bRt.pivot = new Vector2(0.5f, 0.5f);
            bRt.anchoredPosition = new Vector2(0f, -8f);
            bRt.sizeDelta = new Vector2(280f, 44f);
            banner.GetComponent<Image>().color = new Color(0.68f, 0.14f, 0.18f, 1f);
            var bOut = banner.GetComponent<Outline>();
            bOut.effectColor = new Color(0.98f, 0.80f, 0.25f, 0.9f);
            bOut.effectDistance = new Vector2(2f, -2f);

            var txtGo = new GameObject("BannerTitle", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(banner.transform, false);
            var tRt = txtGo.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero;
            tRt.anchorMax = Vector2.one;
            tRt.sizeDelta = Vector2.zero;
            var tmp = txtGo.GetComponent<TextMeshProUGUI>();
            tmp.text = "<b>THIẾT LẬP HỆ THỐNG</b>";
            tmp.fontSize = 20f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.raycastTarget = false;
        }

        // =========================================================================
        // TAB 1: HIỂN THỊ & HIỆU NĂNG (Bảng 5.1 & Bảng 5.2)
        // =========================================================================
        private void BuildTabDisplayAndPerformance(Transform parent)
        {
            var page = CreatePageContainer(parent, "Page_DisplayPerf", 0);
            float y = -8f;
            float step = 58f;

            // 1. Chế độ hiển thị
            CreateStepperRow(page.transform, y, "Chế độ hiển thị", "Toàn màn hình không viền hoặc Cửa sổ",
                out _displayModeValText,
                () => CycleDisplayMode(-1),
                () => CycleDisplayMode(1));
            y -= step;

            // 2. Độ phân giải
            CreateStepperRow(page.transform, y, "Độ phân giải", "Hỗ trợ HD 1280x720 đến Full HD 1920x1080",
                out _resolutionValText,
                () => CycleResolution(-1),
                () => CycleResolution(1));
            y -= step;

            // 3. V-Sync
            CreateToggleRow(page.transform, y, "Đồng bộ dọc (V-Sync)", "Chống xé hình theo tần số quét màn hình",
                out _vsyncToggleBg, out _vsyncKnobRt, out _vsyncStateText, () =>
                {
                    GameSettingsManager.SetVSync(!GameSettingsManager.VSyncEnabled);
                    RefreshAllValues();
                });
            y -= step;

            // 4. Giới hạn FPS
            CreateStepperRow(page.transform, y, "Giới hạn FPS", "Điều chỉnh tốc độ khung hình mục tiêu",
                out _fpsValText,
                () => CycleFps(-1),
                () => CycleFps(1),
                out _fpsHintText);
            y -= step;

            // 5. Chất lượng đồ họa
            CreateStepperRow(page.transform, y, "Chất lượng đồ họa", "Cân bằng hiệu ứng ánh sáng và độ mượt",
                out _qualityValText,
                () => CycleQuality(-1),
                () => CycleQuality(1));
            y -= step;

            // 6. Hiển thị FPS góc màn hình
            CreateToggleRow(page.transform, y, "Hiển thị chỉ số FPS", "Theo dõi khung hình thực tế khi chiến đấu",
                out _showFpsToggleBg, out _showFpsKnobRt, out _showFpsStateText, () =>
                {
                    GameSettingsManager.SetShowFpsCounter(!GameSettingsManager.ShowFpsCounter);
                    RefreshAllValues();
                });
        }

        // =========================================================================
        // TAB 2: ÂM THANH
        // =========================================================================
        private void BuildTabAudio(Transform parent)
        {
            var page = CreatePageContainer(parent, "Page_Audio", 1);
            float y = -12f;
            float step = 76f;

            CreateSliderRow(page.transform, y, "Âm lượng tổng (Master)", "Điều chỉnh toàn bộ âm lượng trò chơi",
                0f, 1f, new Color(0.22f, 0.74f, 0.97f, 1f),
                out _masterSlider, out _masterSliderRt, out _masterPctText,
                (val) =>
                {
                    AudioManager.Instance?.SetMasterVolume(val);
                    if (_masterPctText != null) _masterPctText.text = $"{Mathf.RoundToInt(val * 100f)}%";
                });
            y -= step;

            CreateSliderRow(page.transform, y, "Nhạc nền (BGM)", "Âm lượng nhạc nền toa tàu và Boss",
                0f, 1f, new Color(0.20f, 0.85f, 0.48f, 1f),
                out _musicSlider, out _musicSliderRt, out _musicPctText,
                (val) =>
                {
                    AudioManager.Instance?.SetMusicVolume(val);
                    if (_musicPctText != null) _musicPctText.text = $"{Mathf.RoundToInt(val * 100f)}%";
                });
            y -= step;

            CreateSliderRow(page.transform, y, "Hiệu ứng âm thanh (SFX)", "Âm thanh chém, bắn, nhặt vàng, nâng cấp",
                0f, 1f, new Color(0.98f, 0.75f, 0.22f, 1f),
                out _sfxSlider, out _sfxSliderRt, out _sfxPctText,
                (val) =>
                {
                    AudioManager.Instance?.SetSfxVolume(val);
                    if (_sfxPctText != null) _sfxPctText.text = $"{Mathf.RoundToInt(val * 100f)}%";
                });
        }

        // =========================================================================
        // TAB 3: TRẢI NGHIỆM & GAMEPLAY
        // =========================================================================
        private void BuildTabGameplay(Transform parent)
        {
            var page = CreatePageContainer(parent, "Page_Gameplay", 2);
            float y = -10f;
            float step = 64f;

            CreateToggleRow(page.transform, y, "Rung màn hình (Camera Shake)", "Rung nhẹ khi bạo kích, chịu đòn hoặc Boss ngã",
                out _shakeToggleBg, out _shakeKnobRt, out _shakeStateText, () =>
                {
                    GameSettingsManager.SetCameraShake(!GameSettingsManager.CameraShakeEnabled);
                    RefreshAllValues();
                });
            y -= step;

            CreateToggleRow(page.transform, y, "Khựng đòn đánh (Hit Stop)", "Tạm khựng 0.04s khi chém chí mạng tạo lực đầm",
                out _hitStopToggleBg, out _hitStopKnobRt, out _hitStopStateText, () =>
                {
                    GameSettingsManager.SetHitStop(!GameSettingsManager.HitStopEnabled);
                    RefreshAllValues();
                });
            y -= step;

            CreateToggleRow(page.transform, y, "Hiển thị số sát thương nổi", "Tắt để giảm tải chữ khi quái vật quá đông",
                out _dmgTextToggleBg, out _dmgTextKnobRt, out _dmgTextStateText, () =>
                {
                    GameSettingsManager.SetFloatingText(!GameSettingsManager.FloatingTextEnabled);
                    RefreshAllValues();
                });
            y -= step;

            CreateStepperRow(page.transform, y, "Chế độ tấn công mặc định", "Tự động ngắm khi đứng yên hoặc nhấn Chuột Trái",
                out _attackModeValText,
                () =>
                {
                    GameSettingsManager.SetDefaultAttackMode(GameSettingsManager.DefaultAttackMode == 0 ? 1 : 0);
                    RefreshAllValues();
                },
                () =>
                {
                    GameSettingsManager.SetDefaultAttackMode(GameSettingsManager.DefaultAttackMode == 0 ? 1 : 0);
                    RefreshAllValues();
                });
            y -= step;

            CreateSliderRow(page.transform, y, "Độ mượt theo dõi Camera", "Tốc độ bám theo nhân vật (50% - 150%)",
                0.5f, 1.5f, new Color(0.55f, 0.45f, 0.98f, 1f),
                out _camSmoothSlider, out _camSmoothSliderRt, out _camSmoothPctText,
                (val) =>
                {
                    GameSettingsManager.SetCameraSmoothFactor(val);
                    if (_camSmoothPctText != null) _camSmoothPctText.text = $"{Mathf.RoundToInt(val * 100f)}%";
                });
        }

        // =========================================================================
        // TAB 4: ĐIỀU KHIỂN & THÔNG SỐ HỆ THỐNG (Kiểm tra đối chiếu Bảng 5.1)
        // =========================================================================
        private void BuildTabControlsAndSysInfo(Transform parent)
        {
            var page = CreatePageContainer(parent, "Page_ControlsSys", 3);

            // Card 1: Phím tắt điều khiển
            var ctrlBox = new GameObject("ControlsCard", typeof(RectTransform), typeof(Image), typeof(Outline));
            ctrlBox.transform.SetParent(page.transform, false);
            var cbRt = ctrlBox.GetComponent<RectTransform>();
            cbRt.anchorMin = new Vector2(0.5f, 1f);
            cbRt.anchorMax = new Vector2(0.5f, 1f);
            cbRt.pivot = new Vector2(0.5f, 1f);
            cbRt.anchoredPosition = new Vector2(0f, -8f);
            cbRt.sizeDelta = new Vector2(552f, 198f);
            ctrlBox.GetComponent<Image>().color = new Color(0.08f, 0.12f, 0.18f, 0.95f);
            var cbOut = ctrlBox.GetComponent<Outline>();
            cbOut.effectColor = new Color(0.24f, 0.36f, 0.52f, 0.85f);
            cbOut.effectDistance = new Vector2(2f, -2f);

            var ctrlTxtGo = new GameObject("ControlsText", typeof(RectTransform), typeof(TextMeshProUGUI));
            ctrlTxtGo.transform.SetParent(ctrlBox.transform, false);
            var ctRt = ctrlTxtGo.GetComponent<RectTransform>();
            ctRt.anchorMin = Vector2.zero;
            ctRt.anchorMax = Vector2.one;
            ctRt.offsetMin = new Vector2(14f, 10f);
            ctRt.offsetMax = new Vector2(-14f, -10f);
            var ctrlTmp = ctrlTxtGo.GetComponent<TextMeshProUGUI>();
            ctrlTmp.fontSize = 12.5f;
            ctrlTmp.lineSpacing = 3.5f;
            ctrlTmp.alignment = TextAlignmentOptions.TopLeft;
            ctrlTmp.color = new Color(0.92f, 0.95f, 1f);
            ctrlTmp.raycastTarget = false;
            ctrlTmp.text =
                "<color=#FBBF24><b>PHÍM ĐIỀU KHIỂN CHUẨN (BÀN PHÍM & CHUỘT)</b></color>\n" +
                "• <b>[W A S D] / Mũi tên</b>: Di chuyển nhân vật   |   <b>[SHIFT]</b>: Lướt nhanh về hướng chuột\n" +
                "• <b>[Chuột Trái] / Tự động</b>: Tấn công   |   <b>[Chuột Phải]</b>: Tuyệt kỹ vũ khí\n" +
                "• <b>[1] [2] [3] [4]</b>: Kích hoạt kỹ năng trang bị   |   <b>[Z]</b>: Đổi chế độ đánh\n" +
                "• <b>[E / F]</b>: Mở rương, Lò rèn, Hồ ước nguyện, Thương nhân   |   <b>[1-3]</b>: Mua nhanh\n" +
                "• <b>[B / I / Tab]</b>: Mở Túi đồ & Khảm Rune   |   <b>[ESC / P]</b>: Tạm dừng";

            // Card 2: Cấu hình hệ thống thực tế
            var sysBox = new GameObject("SysInfoCard", typeof(RectTransform), typeof(Image), typeof(Outline));
            sysBox.transform.SetParent(page.transform, false);
            var sbRt = sysBox.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(0.5f, 1f);
            sbRt.anchorMax = new Vector2(0.5f, 1f);
            sbRt.pivot = new Vector2(0.5f, 1f);
            sbRt.anchoredPosition = new Vector2(0f, -218f);
            sbRt.sizeDelta = new Vector2(552f, 136f);
            sysBox.GetComponent<Image>().color = new Color(0.08f, 0.12f, 0.18f, 0.95f);
            var sbOut = sysBox.GetComponent<Outline>();
            sbOut.effectColor = new Color(0.24f, 0.36f, 0.52f, 0.85f);
            sbOut.effectDistance = new Vector2(2f, -2f);

            var sysTxtGo = new GameObject("SysInfoText", typeof(RectTransform), typeof(TextMeshProUGUI));
            sysTxtGo.transform.SetParent(sysBox.transform, false);
            var stRt = sysTxtGo.GetComponent<RectTransform>();
            stRt.anchorMin = Vector2.zero;
            stRt.anchorMax = Vector2.one;
            stRt.offsetMin = new Vector2(14f, 10f);
            stRt.offsetMax = new Vector2(-14f, -10f);
            _sysInfoText = sysTxtGo.GetComponent<TextMeshProUGUI>();
            _sysInfoText.fontSize = 12f;
            _sysInfoText.lineSpacing = 3f;
            _sysInfoText.alignment = TextAlignmentOptions.TopLeft;
            _sysInfoText.color = new Color(0.85f, 0.92f, 1f);
            _sysInfoText.raycastTarget = false;
        }

        // =========================================================================
        // ROW WIDGET BUILDERS
        // =========================================================================

        private GameObject CreatePageContainer(Transform parent, string name, int index)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            _tabPages[index] = go;
            return go;
        }

        private GameObject CreateRowBase(Transform parent, float yPos, float height, string title, string subtitle)
        {
            var row = new GameObject("Row_" + title, typeof(RectTransform), typeof(Image), typeof(Outline));
            row.transform.SetParent(parent, false);
            var rt = row.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, yPos);
            rt.sizeDelta = new Vector2(552f, height);

            row.GetComponent<Image>().color = new Color(0.09f, 0.13f, 0.20f, 0.96f);
            var outl = row.GetComponent<Outline>();
            outl.effectColor = new Color(0.22f, 0.30f, 0.44f, 0.85f);
            outl.effectDistance = new Vector2(2f, -2f);

            var lblGo = new GameObject("LabelGroup", typeof(RectTransform), typeof(TextMeshProUGUI));
            lblGo.transform.SetParent(row.transform, false);
            var lRt = lblGo.GetComponent<RectTransform>();
            lRt.anchorMin = new Vector2(0f, 0f);
            lRt.anchorMax = new Vector2(0.52f, 1f);
            lRt.offsetMin = new Vector2(14f, 4f);
            lRt.offsetMax = new Vector2(-4f, -4f);

            var tmp = lblGo.GetComponent<TextMeshProUGUI>();
            tmp.text = $"<b><color=#F1F5F9>{title}</color></b>\n<size=10.5><color=#94A3B8>{subtitle}</color></size>";
            tmp.fontSize = 13f;
            tmp.lineSpacing = 1.5f;
            tmp.alignment = TextAlignmentOptions.Left;
            tmp.raycastTarget = false;

            return row;
        }

        private void CreateStepperRow(Transform parent, float yPos, string title, string subtitle,
            out TextMeshProUGUI valueText, Action onPrev, Action onNext)
        {
            CreateStepperRow(parent, yPos, title, subtitle, out valueText, onPrev, onNext, out _);
        }

        private void CreateStepperRow(Transform parent, float yPos, string title, string subtitle,
            out TextMeshProUGUI valueText, Action onPrev, Action onNext, out TextMeshProUGUI subHint)
        {
            var row = CreateRowBase(parent, yPos, 50f, title, subtitle);
            subHint = row.transform.Find("LabelGroup")?.GetComponent<TextMeshProUGUI>();

            // Control container on right
            var prevBtn = CreatePixelButton(row.transform, "<", new Vector2(32f, 32f),
                new Color(0.16f, 0.22f, 0.32f, 1f), new Color(0.40f, 0.56f, 0.78f, 0.9f), () =>
                {
                    AudioManager.Instance?.PlayCardSelect();
                    onPrev?.Invoke();
                });
            var pRt = prevBtn.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(1f, 0.5f);
            pRt.anchorMax = new Vector2(1f, 0.5f);
            pRt.pivot = new Vector2(1f, 0.5f);
            pRt.anchoredPosition = new Vector2(-232f, 0f);

            var valBox = new GameObject("ValueBox", typeof(RectTransform), typeof(Image), typeof(Outline));
            valBox.transform.SetParent(row.transform, false);
            var vRt = valBox.GetComponent<RectTransform>();
            vRt.anchorMin = new Vector2(1f, 0.5f);
            vRt.anchorMax = new Vector2(1f, 0.5f);
            vRt.pivot = new Vector2(1f, 0.5f);
            vRt.anchoredPosition = new Vector2(-48f, 0f);
            vRt.sizeDelta = new Vector2(180f, 32f);
            valBox.GetComponent<Image>().color = new Color(0.05f, 0.07f, 0.12f, 1f);
            valBox.GetComponent<Outline>().effectColor = new Color(0.24f, 0.34f, 0.48f, 0.9f);
            valBox.GetComponent<Outline>().effectDistance = new Vector2(1.5f, -1.5f);

            var vTxtGo = new GameObject("ValText", typeof(RectTransform), typeof(TextMeshProUGUI));
            vTxtGo.transform.SetParent(valBox.transform, false);
            var vtRt = vTxtGo.GetComponent<RectTransform>();
            vtRt.anchorMin = Vector2.zero;
            vtRt.anchorMax = Vector2.one;
            vtRt.offsetMin = new Vector2(6f, 0f);
            vtRt.offsetMax = new Vector2(-6f, 0f);
            valueText = vTxtGo.GetComponent<TextMeshProUGUI>();
            valueText.fontSize = 12f;
            valueText.fontStyle = FontStyles.Bold;
            valueText.alignment = TextAlignmentOptions.Center;
            valueText.color = new Color(0.98f, 0.85f, 0.35f);
            valueText.raycastTarget = false;

            var nextBtn = CreatePixelButton(row.transform, ">", new Vector2(32f, 32f),
                new Color(0.16f, 0.22f, 0.32f, 1f), new Color(0.40f, 0.56f, 0.78f, 0.9f), () =>
                {
                    AudioManager.Instance?.PlayCardSelect();
                    onNext?.Invoke();
                });
            var nRt = nextBtn.GetComponent<RectTransform>();
            nRt.anchorMin = new Vector2(1f, 0.5f);
            nRt.anchorMax = new Vector2(1f, 0.5f);
            nRt.pivot = new Vector2(1f, 0.5f);
            nRt.anchoredPosition = new Vector2(-12f, 0f);
        }

        private void CreateToggleRow(Transform parent, float yPos, string title, string subtitle,
            out Image trackBg, out RectTransform knobRt, out TextMeshProUGUI stateText, Action onToggle)
        {
            var row = CreateRowBase(parent, yPos, 50f, title, subtitle);

            var btnGo = new GameObject("PixelSwitch", typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
            btnGo.transform.SetParent(row.transform, false);
            var bRt = btnGo.GetComponent<RectTransform>();
            bRt.anchorMin = new Vector2(1f, 0.5f);
            bRt.anchorMax = new Vector2(1f, 0.5f);
            bRt.pivot = new Vector2(1f, 0.5f);
            bRt.anchoredPosition = new Vector2(-14f, 0f);
            bRt.sizeDelta = new Vector2(116f, 32f);

            trackBg = btnGo.GetComponent<Image>();
            var bOut = btnGo.GetComponent<Outline>();
            bOut.effectColor = new Color(0.10f, 0.14f, 0.20f, 1f);
            bOut.effectDistance = new Vector2(2f, -2f);

            btnGo.GetComponent<Button>().onClick.AddListener(() =>
            {
                AudioManager.Instance?.PlayCardSelect();
                onToggle?.Invoke();
            });

            // Chunky Minecraft-style pixel knob
            var knobGo = new GameObject("Knob", typeof(RectTransform), typeof(Image), typeof(Outline));
            knobGo.transform.SetParent(btnGo.transform, false);
            knobRt = knobGo.GetComponent<RectTransform>();
            knobRt.anchorMin = new Vector2(0.5f, 0.5f);
            knobRt.anchorMax = new Vector2(0.5f, 0.5f);
            knobRt.sizeDelta = new Vector2(24f, 26f);
            knobGo.GetComponent<Image>().color = new Color(0.95f, 0.96f, 0.98f, 1f);
            knobGo.GetComponent<Image>().raycastTarget = false;
            knobGo.GetComponent<Outline>().effectColor = new Color(0.15f, 0.18f, 0.25f, 1f);
            knobGo.GetComponent<Outline>().effectDistance = new Vector2(1.5f, -1.5f);

            var stGo = new GameObject("StateLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
            stGo.transform.SetParent(btnGo.transform, false);
            var stRt = stGo.GetComponent<RectTransform>();
            stRt.anchorMin = Vector2.zero;
            stRt.anchorMax = Vector2.one;
            stRt.sizeDelta = Vector2.zero;
            stateText = stGo.GetComponent<TextMeshProUGUI>();
            stateText.fontSize = 12f;
            stateText.fontStyle = FontStyles.Bold;
            stateText.alignment = TextAlignmentOptions.Center;
            stateText.color = Color.white;
            stateText.raycastTarget = false;
        }

        private void CreateSliderRow(Transform parent, float yPos, string title, string subtitle,
            float minVal, float maxVal, Color fillColor,
            out Slider slider, out RectTransform sliderRt, out TextMeshProUGUI pctText, Action<float> onChanged)
        {
            var row = CreateRowBase(parent, yPos, 62f, title, subtitle);

            var sliderGo = new GameObject("PixelSlider", typeof(RectTransform), typeof(Slider));
            sliderGo.transform.SetParent(row.transform, false);
            sliderRt = sliderGo.GetComponent<RectTransform>();
            sliderRt.anchorMin = new Vector2(1f, 0.5f);
            sliderRt.anchorMax = new Vector2(1f, 0.5f);
            sliderRt.pivot = new Vector2(1f, 0.5f);
            sliderRt.anchoredPosition = new Vector2(-68f, 0f);
            sliderRt.sizeDelta = new Vector2(180f, 22f);

            slider = sliderGo.GetComponent<Slider>();
            slider.minValue = minVal;
            slider.maxValue = maxVal;

            var bgTrack = new GameObject("TrackBg", typeof(RectTransform), typeof(Image), typeof(Outline));
            bgTrack.transform.SetParent(sliderGo.transform, false);
            var bgRt = bgTrack.GetComponent<RectTransform>();
            bgRt.anchorMin = new Vector2(0f, 0.25f);
            bgRt.anchorMax = new Vector2(1f, 0.75f);
            bgRt.sizeDelta = Vector2.zero;
            bgTrack.GetComponent<Image>().color = new Color(0.05f, 0.07f, 0.12f, 1f);
            bgTrack.GetComponent<Outline>().effectColor = new Color(0.25f, 0.34f, 0.48f, 0.9f);
            bgTrack.GetComponent<Outline>().effectDistance = new Vector2(1.5f, -1.5f);

            var fillArea = new GameObject("FillArea", typeof(RectTransform));
            fillArea.transform.SetParent(sliderGo.transform, false);
            var faRt = fillArea.GetComponent<RectTransform>();
            faRt.anchorMin = new Vector2(0f, 0.25f);
            faRt.anchorMax = new Vector2(1f, 0.75f);
            faRt.sizeDelta = Vector2.zero;

            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(fillArea.transform, false);
            var fRt = fillGo.GetComponent<RectTransform>();
            fRt.sizeDelta = Vector2.zero;
            fillGo.GetComponent<Image>().color = fillColor;
            slider.fillRect = fRt;

            var handleArea = new GameObject("HandleArea", typeof(RectTransform));
            handleArea.transform.SetParent(sliderGo.transform, false);
            var haRt = handleArea.GetComponent<RectTransform>();
            haRt.anchorMin = Vector2.zero;
            haRt.anchorMax = Vector2.one;
            haRt.sizeDelta = Vector2.zero;

            var handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image), typeof(Outline));
            handleGo.transform.SetParent(handleArea.transform, false);
            var hRt = handleGo.GetComponent<RectTransform>();
            hRt.sizeDelta = new Vector2(14f, 22f);
            var hImg = handleGo.GetComponent<Image>();
            hImg.color = Color.white;
            handleGo.GetComponent<Outline>().effectColor = new Color(0.12f, 0.16f, 0.22f, 1f);
            handleGo.GetComponent<Outline>().effectDistance = new Vector2(1.5f, -1.5f);

            slider.handleRect = hRt;
            slider.targetGraphic = hImg;
            slider.direction = Slider.Direction.LeftToRight;
            slider.onValueChanged.AddListener((v) => onChanged?.Invoke(v));

            var pctGo = new GameObject("PctText", typeof(RectTransform), typeof(TextMeshProUGUI));
            pctGo.transform.SetParent(row.transform, false);
            var pRt = pctGo.GetComponent<RectTransform>();
            pRt.anchorMin = new Vector2(1f, 0.5f);
            pRt.anchorMax = new Vector2(1f, 0.5f);
            pRt.pivot = new Vector2(1f, 0.5f);
            pRt.anchoredPosition = new Vector2(-12f, 0f);
            pRt.sizeDelta = new Vector2(50f, 26f);
            pctText = pctGo.GetComponent<TextMeshProUGUI>();
            pctText.fontSize = 13f;
            pctText.fontStyle = FontStyles.Bold;
            pctText.alignment = TextAlignmentOptions.Center;
            pctText.color = new Color(0.95f, 0.97f, 1f);
            pctText.raycastTarget = false;
        }

        private GameObject CreatePixelButton(Transform parent, string label, Vector2 size, Color bgColor, Color borderColor, Action onClick)
        {
            var go = new GameObject("Btn_" + label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            go.GetComponent<Image>().color = bgColor;
            var outl = go.GetComponent<Outline>();
            outl.effectColor = borderColor;
            outl.effectDistance = new Vector2(2f, -2f);
            go.GetComponent<Button>().onClick.AddListener(() => onClick?.Invoke());

            var txtGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(go.transform, false);
            var tRt = txtGo.GetComponent<RectTransform>();
            tRt.anchorMin = Vector2.zero;
            tRt.anchorMax = Vector2.one;
            tRt.sizeDelta = Vector2.zero;
            var tmp = txtGo.GetComponent<TextMeshProUGUI>();
            tmp.text = $"<b>{label}</b>";
            tmp.fontSize = 13f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.raycastTarget = false;

            return go;
        }

        // =========================================================================
        // STATE & VALUE REFRESH
        // =========================================================================

        private void SwitchTab(SettingsTab tab)
        {
            _currentTab = tab;
            int activeIdx = (int)tab;

            string[] headers =
            {
                "HIỂN THỊ, ĐỘ PHÂN GIẢI & HIỆU NĂNG",
                "ÂM THANH & NHẠC NỀN",
                "TRẢI NGHIỆM CHIẾN ĐẤU & CAMERA",
                "ĐIỀU KHIỂN & THÔNG SỐ PHẦN CỨNG"
            };
            Sprite[] icons = { _iconDisplay, _iconAudio, _iconGameplay, _iconControls };

            if (_categoryHeaderTitle != null) _categoryHeaderTitle.text = headers[activeIdx];
            if (_categoryHeaderIcon != null) _categoryHeaderIcon.sprite = icons[activeIdx];

            for (int i = 0; i < 4; i++)
            {
                bool isSelected = (i == activeIdx);
                if (_tabPages[i] != null) _tabPages[i].SetActive(isSelected);
                if (_tabBgs[i] != null)
                {
                    _tabBgs[i].color = isSelected
                        ? new Color(0.16f, 0.25f, 0.38f, 1f)
                        : new Color(0.09f, 0.12f, 0.18f, 0.92f);
                }
                if (_tabOutlines[i] != null)
                {
                    _tabOutlines[i].effectColor = isSelected
                        ? new Color(0.98f, 0.80f, 0.25f, 0.95f)
                        : new Color(0.20f, 0.28f, 0.40f, 0.8f);
                }
                if (_tabTexts[i] != null)
                {
                    _tabTexts[i].color = isSelected
                        ? new Color(1f, 0.92f, 0.55f)
                        : new Color(0.72f, 0.80f, 0.90f);
                }
            }
        }

        private void RefreshAllValues()
        {
            // Display & Performance
            if (_displayModeValText != null)
                _displayModeValText.text = GameSettingsManager.DisplayModeNames[GameSettingsManager.DisplayModeIndex];

            if (_resolutionValText != null)
                _resolutionValText.text = GameSettingsManager.SupportedResolutions[GameSettingsManager.ResolutionIndex].label;

            UpdateToggleVisual(_vsyncToggleBg, _vsyncKnobRt, _vsyncStateText, GameSettingsManager.VSyncEnabled);

            if (_fpsValText != null)
            {
                _fpsValText.text = GameSettingsManager.VSyncEnabled
                    ? "Theo màn hình (V-Sync)"
                    : GameSettingsManager.FpsLabels[GameSettingsManager.FpsIndex];
                _fpsValText.color = GameSettingsManager.VSyncEnabled
                    ? new Color(0.55f, 0.78f, 0.95f)
                    : new Color(0.98f, 0.85f, 0.35f);
            }
            if (_fpsHintText != null)
            {
                _fpsHintText.text = GameSettingsManager.VSyncEnabled
                    ? "<b><color=#F1F5F9>Giới hạn FPS</color></b>\n<size=10.5><color=#38BDF8>Tắt V-Sync để tự chọn mức FPS (30/60/120/144)</color></size>"
                    : "<b><color=#F1F5F9>Giới hạn FPS</color></b>\n<size=10.5><color=#94A3B8>Điều chỉnh tốc độ khung hình mục tiêu</color></size>";
            }

            if (_qualityValText != null)
                _qualityValText.text = GameSettingsManager.QualityLabels[GameSettingsManager.QualityTier];

            UpdateToggleVisual(_showFpsToggleBg, _showFpsKnobRt, _showFpsStateText, GameSettingsManager.ShowFpsCounter);

            // Audio
            float mVol = AudioManager.Instance != null ? AudioManager.Instance.masterVolume : AudioListener.volume;
            float bgmVol = AudioManager.Instance != null ? AudioManager.Instance.musicVolume : 0.65f;
            float sfxVol = AudioManager.Instance != null ? AudioManager.Instance.sfxVolume : 0.85f;

            if (_masterSlider != null) _masterSlider.SetValueWithoutNotify(mVol);
            if (_masterPctText != null) _masterPctText.text = $"{Mathf.RoundToInt(mVol * 100f)}%";

            if (_musicSlider != null) _musicSlider.SetValueWithoutNotify(bgmVol);
            if (_musicPctText != null) _musicPctText.text = $"{Mathf.RoundToInt(bgmVol * 100f)}%";

            if (_sfxSlider != null) _sfxSlider.SetValueWithoutNotify(sfxVol);
            if (_sfxPctText != null) _sfxPctText.text = $"{Mathf.RoundToInt(sfxVol * 100f)}%";

            // Gameplay
            UpdateToggleVisual(_shakeToggleBg, _shakeKnobRt, _shakeStateText, GameSettingsManager.CameraShakeEnabled);
            UpdateToggleVisual(_hitStopToggleBg, _hitStopKnobRt, _hitStopStateText, GameSettingsManager.HitStopEnabled);
            UpdateToggleVisual(_dmgTextToggleBg, _dmgTextKnobRt, _dmgTextStateText, GameSettingsManager.FloatingTextEnabled);

            if (_attackModeValText != null)
            {
                _attackModeValText.text = (GameSettingsManager.DefaultAttackMode == 0)
                    ? "Tự động khi đứng yên"
                    : "Thủ công (Chuột trái)";
            }

            if (_camSmoothSlider != null) _camSmoothSlider.SetValueWithoutNotify(GameSettingsManager.CameraSmoothFactor);
            if (_camSmoothPctText != null) _camSmoothPctText.text = $"{Mathf.RoundToInt(GameSettingsManager.CameraSmoothFactor * 100f)}%";

            // System Hardware Readout
            if (_sysInfoText != null)
            {
                _sysInfoText.text =
                    "<color=#38BDF8><b>THÔNG TIN PHẦN CỨNG & ENGINE THỰC TẾ</b></color>\n" +
                    $"• <b>Engine:</b> Unity {Application.unityVersion} ({SystemInfo.graphicsDeviceType})\n" +
                    $"• <b>HĐH:</b> {SystemInfo.operatingSystem}\n" +
                    $"• <b>CPU:</b> {SystemInfo.processorType} ({SystemInfo.processorCount} luồng)\n" +
                    $"• <b>RAM:</b> {SystemInfo.systemMemorySize} MB   |   <b>GPU:</b> {SystemInfo.graphicsDeviceName}";
            }

            UpdateFooterText();
        }

        private void UpdateToggleVisual(Image bg, RectTransform knob, TextMeshProUGUI lbl, bool isOn)
        {
            if (bg != null)
            {
                bg.color = isOn ? new Color(0.14f, 0.62f, 0.30f, 1f) : new Color(0.16f, 0.20f, 0.28f, 1f);
            }
            if (knob != null)
            {
                knob.anchoredPosition = isOn ? new Vector2(42f, 0f) : new Vector2(-42f, 0f);
            }
            if (lbl != null)
            {
                lbl.text = isOn ? "BẬT" : "TẮT";
                lbl.rectTransform.anchoredPosition = isOn ? new Vector2(-12f, 0f) : new Vector2(12f, 0f);
                lbl.color = isOn ? Color.white : new Color(0.70f, 0.78f, 0.88f);
            }
        }

        private void UpdateFooterText()
        {
            if (_footerInfoText == null) return;
            var res = GameSettingsManager.SupportedResolutions[GameSettingsManager.ResolutionIndex];
            string vsyncStr = GameSettingsManager.VSyncEnabled ? "V-Sync BẬT" : $"FPS Cap: {GameSettingsManager.FpsLabels[GameSettingsManager.FpsIndex]}";
            _footerInfoText.text = $"Độ phân giải: <b>{res.width}x{res.height}</b>  |  {vsyncStr}  |  <color=#4ADE80>FPS thực: {_lastMeasuredFps}</color>";
        }

        private void CycleDisplayMode(int delta)
        {
            int len = GameSettingsManager.DisplayModeNames.Length;
            int next = (GameSettingsManager.DisplayModeIndex + delta + len) % len;
            GameSettingsManager.SetDisplayMode(next);
            RefreshAllValues();
        }

        private void CycleResolution(int delta)
        {
            int len = GameSettingsManager.SupportedResolutions.Length;
            int next = (GameSettingsManager.ResolutionIndex + delta + len) % len;
            GameSettingsManager.SetResolution(next);
            RefreshAllValues();
        }

        private void CycleFps(int delta)
        {
            if (GameSettingsManager.VSyncEnabled)
            {
                // Tự động tắt V-Sync khi người chơi chủ động chọn mức giới hạn FPS
                GameSettingsManager.SetVSync(false);
            }
            int len = GameSettingsManager.FpsOptions.Length;
            int next = (GameSettingsManager.FpsIndex + delta + len) % len;
            GameSettingsManager.SetFpsLimit(next);
            RefreshAllValues();
        }

        private void CycleQuality(int delta)
        {
            int len = GameSettingsManager.QualityLabels.Length;
            int next = (GameSettingsManager.QualityTier + delta + len) % len;
            GameSettingsManager.SetQualityTier(next);
            RefreshAllValues();
        }

        // =========================================================================
        // PROCEDURAL PIXEL-ART ICON GENERATOR (No missing glyph boxes!)
        // =========================================================================

        private static void EnsurePixelIcons()
        {
            if (_iconDisplay != null) return;

            _iconDisplay  = BuildPixelIcon(new[] {
                "................",
                ".##############.",
                ".#............#.",
                ".#..########..#.",
                ".#..#......#..#.",
                ".#..#......#..#.",
                ".#..########..#.",
                ".#............#.",
                ".##############.",
                "......####......",
                "......####......",
                "...##########...",
                "................",
                "................",
                "................",
                "................"
            }, new Color(0.45f, 0.85f, 1f));

            _iconAudio = BuildPixelIcon(new[] {
                "................",
                ".......##.......",
                "......###....#..",
                "....#####.....#.",
                "..#######..#..#.",
                "..#######...#.#.",
                "..#######...#.#.",
                "..#######...#.#.",
                "..#######..#..#.",
                "....#####.....#.",
                "......###....#..",
                ".......##.......",
                "................",
                "................",
                "................",
                "................"
            }, new Color(1f, 0.85f, 0.35f));

            _iconGameplay = BuildPixelIcon(new[] {
                "................",
                "......####......",
                "...#..####..#...",
                "..###.####.###..",
                "..############..",
                "...###....###...",
                ".####......####.",
                ".####......####.",
                "...###....###...",
                "..############..",
                "..###.####.###..",
                "...#..####..#...",
                "......####......",
                "................",
                "................",
                "................"
            }, new Color(0.40f, 0.95f, 0.60f));

            _iconControls = BuildPixelIcon(new[] {
                "................",
                "................",
                "..############..",
                ".##############.",
                ".###..####.#.#..",
                ".##.##.###..#...",
                ".###..####.#.#..",
                ".##############.",
                ".##############.",
                ".####......####.",
                "..##........##..",
                "................",
                "................",
                "................",
                "................",
                "................"
            }, new Color(0.85f, 0.72f, 1f));

            _iconCloseX = BuildPixelIcon(new[] {
                "................",
                "..##........##..",
                "..###......###..",
                "...###....###...",
                "....###..###....",
                ".....######.....",
                "......####......",
                ".....######.....",
                "....###..###....",
                "...###....###...",
                "..###......###..",
                "..##........##..",
                "................",
                "................",
                "................",
                "................"
            }, Color.white);
        }

        private static Sprite BuildPixelIcon(string[] rows, Color tint)
        {
            int size = 16;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color[] px = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                string row = rows[size - 1 - y];
                for (int x = 0; x < size; x++)
                {
                    px[y * size + x] = (row[x] == '#') ? tint : Color.clear;
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 16f);
        }
    }
}
