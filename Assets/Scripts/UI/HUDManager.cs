using UnityEngine;
using UnityEngine.UI;
using TMPro;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Dungeon;

namespace InfiniteDungeon.UI
{
    public class HUDManager : MonoBehaviour
    {
        private static HUDManager _instance;
        public static HUDManager Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<HUDManager>(true);
                }
                return _instance;
            }
            private set => _instance = value;
        }

        [Header("Player HP & Armor")]
        public Slider hpSlider;
        public TextMeshProUGUI hpText;
        public Slider armorSlider;
        public TextMeshProUGUI armorText;

        [Header("Level & XP")]
        public TextMeshProUGUI levelText;
        public Slider xpSlider;
        public TextMeshProUGUI goldText;

        [Header("Carriage & Wave")]
        public TextMeshProUGUI carriageText;
        public TextMeshProUGUI waveText;
        public TextMeshProUGUI bannerText;

        [Header("Skill Hotkey Badges")]
        public Image iconSkill1;
        public Image iconSkill2;
        public Image iconSkill3;
        public Image iconSkill4;
        public Image iconWeaponSkill;

        public Image fillSkill1;
        public Image fillSkill2;
        public Image fillSkill3;
        public Image fillSkill4;
        public Image fillWeaponSkill;

        private Image _lowHpVignetteImg;

        [Header("Attack Mode Toggle")]
        private Button _attackModeBtn;
        private Image _attackModeIconImg;
        private GameObject _attackModeTooltipGo;
        private TextMeshProUGUI _attackModeTooltipText;
        private RectTransform _attackModeBtnRt;
        private bool _isHoveringAttackMode = false;
        private static Sprite _autoModeSprite;
        private static Sprite _manualModeSprite;

        private GameObject _fpsBadgeGo;
        private TextMeshProUGUI _fpsBadgeText;
        private float _fpsTimer = 0f;
        private int _fpsFrames = 0;

        private void Awake()
        {
            _instance = this;
            _ = PauseUI.Instance;

            if (hpText != null) hpText.raycastTarget = false;
            if (levelText != null) levelText.raycastTarget = false;
            if (goldText != null) goldText.raycastTarget = false;
            if (carriageText != null) carriageText.raycastTarget = false;
            if (waveText != null) waveText.raycastTarget = false;
            if (bannerText != null) bannerText.raycastTarget = false;
        }

        private bool _isHUDActive = true;

        private void Start()
        {
            EnsureHUDDecorations();
            if (MainMenuUI.Instance != null && MainMenuUI.Instance.IsOpen)
            {
                SetHUDActive(false);
            }
        }

        public void SetHUDActive(bool active)
        {
            _isHUDActive = active;
            Transform hudCanvasTr = transform.parent != null ? transform.parent : transform;

            // 1. HP, Armor, XP Bars (Máu, Giáp, Kinh nghiệm)
            if (hpSlider != null) hpSlider.gameObject.SetActive(active);
            if (armorSlider != null) armorSlider.gameObject.SetActive(active);
            Transform armorBarTr = hudCanvasTr.Find("HUD_Armor_Bar");
            if (armorBarTr != null) armorBarTr.gameObject.SetActive(active);
            if (xpSlider != null) xpSlider.gameObject.SetActive(active);

            // 2. Level & Gold Badges (Cấp độ & Tiền vàng)
            Transform levelBadgeTr = hudCanvasTr.Find("HUD_LevelBadgeFrame");
            if (levelBadgeTr != null) levelBadgeTr.gameObject.SetActive(active);
            else if (levelText != null) levelText.gameObject.SetActive(active);

            Transform goldBadgeTr = hudCanvasTr.Find("HUD_GoldBadgeFrame");
            if (goldBadgeTr != null) goldBadgeTr.gameObject.SetActive(active);
            else if (goldText != null) goldText.gameObject.SetActive(active);

            // 3. Carriage & Wave Panel (Toa & Đợt)
            Transform topRightTr = hudCanvasTr.Find("HUD_TopRightPanel");
            if (topRightTr != null) topRightTr.gameObject.SetActive(active);
            if (carriageText != null) carriageText.gameObject.SetActive(active);
            if (waveText != null) waveText.gameObject.SetActive(active);

            // 4. Attack Mode Badge & Tooltip (Chế độ đánh)
            if (_attackModeBtnRt != null) _attackModeBtnRt.gameObject.SetActive(active);
            Transform badgeTr = hudCanvasTr.Find("HUD_AttackModeBadge");
            if (badgeTr != null) badgeTr.gameObject.SetActive(active);
            if (_attackModeTooltipGo != null) _attackModeTooltipGo.SetActive(false);

            // 5. Controls Guide Banner at bottom (Dải hướng dẫn phím đáy màn hình)
            Transform guideTr = hudCanvasTr.Find("HUD_ControlsGuide");
            if (guideTr != null) guideTr.gameObject.SetActive(active);
            Transform guideBgTr = hudCanvasTr.Find("HUD_GuideBackingPanel");
            if (guideBgTr != null) guideBgTr.gameObject.SetActive(active);

            // 6. Wave Announcement Banner
            if (!active)
            {
                if (bannerText != null) bannerText.gameObject.SetActive(false);
                Transform bannerBgTr = hudCanvasTr.Find("HUD_BannerBackingPanel");
                if (bannerBgTr != null) bannerBgTr.gameObject.SetActive(false);
            }
        }

        private void EnsureHUDDecorations()
        {
            Transform hudCanvasTr = transform.parent != null ? transform.parent : transform;

            // 1. Khung hộp hiển thị TOA & ĐỢT ở góc trên bên phải (Top-Right HUD Panel)
            EnsureTopRightPanel(hudCanvasTr);

            // Nút chuyển đổi Chế độ Đánh (Attack Mode Badge - Icon Only)
            EnsureAttackModeBadge(hudCanvasTr);

            // 2. Khung hộp huy hiệu CẤP ĐỘ (Level Badge Frame)
            EnsureLevelBadge(hudCanvasTr);

            // 3. Khung hộp huy hiệu TIỀN VÀNG (Gold Badge Frame)
            EnsureGoldBadge(hudCanvasTr);

            // 4. Thanh Máu HP Bar có Icon Trái Tim và viền nền tối
            if (hpSlider != null)
            {
                var hprt = hpSlider.GetComponent<RectTransform>();
                if (hprt != null)
                {
                    hprt.anchorMin = new Vector2(0f, 1f);
                    hprt.anchorMax = new Vector2(0f, 1f);
                    hprt.pivot = new Vector2(0f, 1f);
                    hprt.anchoredPosition = new Vector2(30f, -22f);
                    hprt.sizeDelta = new Vector2(320f, 26f);
                }

                var hpBg = hpSlider.GetComponent<Image>();
                if (hpBg != null) hpBg.color = new Color(0.06f, 0.08f, 0.13f, 0.95f);

                var heartTr = hpSlider.transform.Find("HPIconHeart");
                if (heartTr == null)
                {
                    var heartGo = new GameObject("HPIconHeart", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    heartGo.transform.SetParent(hpSlider.transform, false);
                    var rt = heartGo.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0f, 0.5f);
                    rt.anchorMax = new Vector2(0f, 0.5f);
                    rt.pivot = new Vector2(1f, 0.5f);
                    rt.anchoredPosition = new Vector2(-6f, 0f);
                    rt.sizeDelta = new Vector2(22f, 22f);
                    var img = heartGo.GetComponent<Image>();
                    img.sprite = Resources.Load<Sprite>("Sprites/pickup_health");
                    img.color = Color.white;
                    img.preserveAspect = true;
                    img.raycastTarget = false;
                }

                // Ensure HP fill is bright ruby crimson
                if (hpSlider.fillRect != null)
                {
                    var fillImg = hpSlider.fillRect.GetComponent<Image>();
                    if (fillImg != null) fillImg.color = new Color(0.95f, 0.18f, 0.28f);
                }
            }

            // 5. Thanh Giáp (Armor Bar) bên dưới thanh máu
            EnsureArmorBar(hudCanvasTr);

            // 6. Thanh XP Bar có Icon Tinh thể Ngọc Lục Bảo
            if (xpSlider != null)
            {
                var xprt = xpSlider.GetComponent<RectTransform>();
                if (xprt != null)
                {
                    xprt.anchorMin = new Vector2(0f, 1f);
                    xprt.anchorMax = new Vector2(0f, 1f);
                    xprt.pivot = new Vector2(0f, 1f);
                    xprt.anchoredPosition = new Vector2(30f, -80f);
                    xprt.sizeDelta = new Vector2(320f, 14f);
                }

                var xpBg = xpSlider.GetComponent<Image>();
                if (xpBg != null) xpBg.color = new Color(0.06f, 0.08f, 0.13f, 0.95f);

                var xpTr = xpSlider.transform.Find("XPIconGem");
                if (xpTr == null)
                {
                    var xpGo = new GameObject("XPIconGem", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    xpGo.transform.SetParent(xpSlider.transform, false);
                    var rt = xpGo.GetComponent<RectTransform>();
                    rt.anchorMin = new Vector2(0f, 0.5f);
                    rt.anchorMax = new Vector2(0f, 0.5f);
                    rt.pivot = new Vector2(1f, 0.5f);
                    rt.anchoredPosition = new Vector2(-6f, 0f);
                    rt.sizeDelta = new Vector2(20f, 20f);
                    var img = xpGo.GetComponent<Image>();
                    img.sprite = Resources.Load<Sprite>("Sprites/pickup_xp");
                    img.color = Color.white;
                    img.preserveAspect = true;
                    img.raycastTarget = false;
                }

                // Ensure XP fill is radiant emerald
                if (xpSlider.fillRect != null)
                {
                    var fillImg = xpSlider.fillRect.GetComponent<Image>();
                    if (fillImg != null) fillImg.color = new Color(0.18f, 0.88f, 0.45f);
                }
            }

            // 6. Thanh hướng dẫn phím ở đáy màn hình
            EnsureControlsGuideBanner();

            // 7. Khung thông báo Banner giữa màn hình
            EnsureBannerFrame();

            // 8. Cảnh báo Máu Thấp (Low HP Critical Red Vignette)
            EnsureLowHpVignette(hudCanvasTr);

            // 9. Bộ đếm FPS góc trên bên phải
            EnsureFpsBadge(hudCanvasTr);

            // Apply Vietnamese font and enlarged sizes to all HUD labels
            GameFontManager.ApplyToHierarchy(gameObject);
        }

        private void EnsureFpsBadge(Transform hudCanvasTr)
        {
            Transform fpsTr = hudCanvasTr.Find("HUD_FpsBadge");
            if (fpsTr == null)
            {
                _fpsBadgeGo = new GameObject("HUD_FpsBadge", typeof(RectTransform), typeof(Image), typeof(Outline));
                _fpsBadgeGo.transform.SetParent(hudCanvasTr, false);
                var rt = _fpsBadgeGo.GetComponent<RectTransform>();
                rt.anchorMin = new Vector2(1f, 1f);
                rt.anchorMax = new Vector2(1f, 1f);
                rt.pivot = new Vector2(1f, 1f);
                rt.anchoredPosition = new Vector2(-20f, -92f);
                rt.sizeDelta = new Vector2(106f, 26f);

                var bg = _fpsBadgeGo.GetComponent<Image>();
                bg.color = new Color(0.04f, 0.07f, 0.13f, 0.88f);
                bg.raycastTarget = false;

                var outline = _fpsBadgeGo.GetComponent<Outline>();
                outline.effectColor = new Color(0.25f, 0.55f, 0.85f, 0.55f);
                outline.effectDistance = new Vector2(1f, -1f);

                var txtGo = new GameObject("FpsText", typeof(RectTransform), typeof(TextMeshProUGUI));
                txtGo.transform.SetParent(_fpsBadgeGo.transform, false);
                var trt = txtGo.GetComponent<RectTransform>();
                trt.anchorMin = Vector2.zero;
                trt.anchorMax = Vector2.one;
                trt.sizeDelta = Vector2.zero;

                _fpsBadgeText = txtGo.GetComponent<TextMeshProUGUI>();
                _fpsBadgeText.fontSize = 13f;
                _fpsBadgeText.fontStyle = FontStyles.Bold;
                _fpsBadgeText.alignment = TextAlignmentOptions.Center;
                _fpsBadgeText.color = new Color(0.35f, 0.95f, 0.55f);
                _fpsBadgeText.raycastTarget = false;
                if (GameFontManager.VietnameseFont != null) _fpsBadgeText.font = GameFontManager.VietnameseFont;
            }
            else
            {
                _fpsBadgeGo = fpsTr.gameObject;
                _fpsBadgeText = _fpsBadgeGo.GetComponentInChildren<TextMeshProUGUI>(true);
            }
            _fpsBadgeGo.SetActive(Core.GameSettingsManager.ShowFpsCounter);
        }

        private void EnsureLowHpVignette(Transform hudCanvasTr)
        {
            // Loại bỏ hoàn toàn hiệu ứng viền đỏ nhấp nháy khi thấp máu
            Transform vigTr = hudCanvasTr.Find("HUD_LowHpVignette");
            if (vigTr != null)
            {
                Destroy(vigTr.gameObject);
            }
            _lowHpVignetteImg = null;
        }

        private void EnsureTopRightPanel(Transform hudCanvasTr)
        {
            if (carriageText == null && waveText == null) return;

            Transform panelTr = hudCanvasTr.Find("HUD_TopRightPanel");
            GameObject panelGo;
            if (panelTr == null)
            {
                panelGo = new GameObject("HUD_TopRightPanel", typeof(RectTransform), typeof(Image));
                panelGo.transform.SetParent(hudCanvasTr, false);
            }
            else
            {
                panelGo = panelTr.gameObject;
            }

            var prt = panelGo.GetComponent<RectTransform>();
            prt.anchorMin = new Vector2(1f, 1f);
            prt.anchorMax = new Vector2(1f, 1f);
            prt.pivot = new Vector2(1f, 1f);
            prt.anchoredPosition = new Vector2(-20f, -20f);
            prt.sizeDelta = new Vector2(210f, 65f);

            var pImg = panelGo.GetComponent<Image>();
            pImg.color = new Color(0.04f, 0.07f, 0.13f, 0.92f);
            pImg.raycastTarget = false;

            // Border viền panel
            Transform borderTr = panelGo.transform.Find("Border");
            if (borderTr == null)
            {
                var borderGo = new GameObject("Border", typeof(RectTransform), typeof(Image));
                borderGo.transform.SetParent(panelGo.transform, false);
                var bRt = borderGo.GetComponent<RectTransform>();
                bRt.anchorMin = Vector2.zero;
                bRt.anchorMax = Vector2.one;
                bRt.sizeDelta = Vector2.zero;
                var bImg = borderGo.GetComponent<Image>();
                bImg.color = new Color(0.25f, 0.45f, 0.70f, 0.45f);
                bImg.raycastTarget = false;
            }

            // Đưa CarriageText và WaveText vào khung để luôn hiển thị nổi bật, không bao giờ bị che
            if (carriageText != null)
            {
                carriageText.gameObject.SetActive(true);
                if (carriageText.transform.parent != panelGo.transform)
                {
                    carriageText.transform.SetParent(panelGo.transform, false);
                }
                carriageText.transform.SetAsLastSibling();
                var crt = carriageText.GetComponent<RectTransform>();
                crt.anchorMin = new Vector2(0f, 0.5f);
                crt.anchorMax = new Vector2(1f, 1f);
                crt.pivot = new Vector2(0.5f, 0.5f);
                crt.anchoredPosition = new Vector2(0f, -2f);
                crt.sizeDelta = new Vector2(-12f, 30f);
                carriageText.alignment = TextAlignmentOptions.Center;
                carriageText.fontSize = UIFontConfig.HUD_CARRIAGE_FONT_SIZE;
                carriageText.raycastTarget = false;
                if (GameFontManager.VietnameseFont != null) carriageText.font = GameFontManager.VietnameseFont;
            }

            if (waveText != null)
            {
                waveText.gameObject.SetActive(true);
                if (waveText.transform.parent != panelGo.transform)
                {
                    waveText.transform.SetParent(panelGo.transform, false);
                }
                waveText.transform.SetAsLastSibling();
                var wrt = waveText.GetComponent<RectTransform>();
                wrt.anchorMin = new Vector2(0f, 0f);
                wrt.anchorMax = new Vector2(1f, 0.5f);
                wrt.pivot = new Vector2(0.5f, 0.5f);
                wrt.anchoredPosition = new Vector2(0f, 2f);
                wrt.sizeDelta = new Vector2(-12f, 26f);
                waveText.alignment = TextAlignmentOptions.Center;
                waveText.fontSize = UIFontConfig.HUD_WAVE_FONT_SIZE;
                waveText.raycastTarget = false;
                if (GameFontManager.VietnameseFont != null) waveText.font = GameFontManager.VietnameseFont;
            }
        }

        private void EnsureAttackModeBadge(Transform hudCanvasTr)
        {
            Transform badgeTr = hudCanvasTr.Find("HUD_AttackModeBadge");
            GameObject badgeGo;
            if (badgeTr == null)
            {
                badgeGo = new GameObject("HUD_AttackModeBadge", typeof(RectTransform), typeof(Image), typeof(Button));
                badgeGo.transform.SetParent(hudCanvasTr, false);
            }
            else
            {
                badgeGo = badgeTr.gameObject;
            }

            _attackModeBtnRt = badgeGo.GetComponent<RectTransform>();
            _attackModeBtnRt.anchorMin = new Vector2(1f, 1f);
            _attackModeBtnRt.anchorMax = new Vector2(1f, 1f);
            _attackModeBtnRt.pivot = new Vector2(1f, 1f);
            _attackModeBtnRt.anchoredPosition = new Vector2(-238f, -20f);
            _attackModeBtnRt.sizeDelta = new Vector2(50f, 50f);

            var bgImg = badgeGo.GetComponent<Image>();
            bgImg.color = new Color(0.06f, 0.09f, 0.16f, 0.95f);
            bgImg.raycastTarget = true;

            // Border viền badge
            Transform borderTr = badgeGo.transform.Find("Border");
            if (borderTr == null)
            {
                var borderGo = new GameObject("Border", typeof(RectTransform), typeof(Image));
                borderGo.transform.SetParent(badgeGo.transform, false);
                var bRt = borderGo.GetComponent<RectTransform>();
                bRt.anchorMin = Vector2.zero;
                bRt.anchorMax = Vector2.one;
                bRt.sizeDelta = Vector2.zero;
                var bImg = borderGo.GetComponent<Image>();
                bImg.color = new Color(0.25f, 0.45f, 0.70f, 0.45f);
                bImg.raycastTarget = false;
            }

            _attackModeBtn = badgeGo.GetComponent<Button>();
            _attackModeBtn.onClick.RemoveAllListeners();
            _attackModeBtn.onClick.AddListener(() =>
            {
                if (PlayerController2D.Instance != null)
                {
                    PlayerController2D.Instance.ToggleAttackMode();
                }
            });

            // Biểu tượng chế độ đánh (CHỈ HIỂN THỊ BIỂU TƯỢNG BẰNG SPRITE ĐỒ HỌA, KHÔNG DÙNG FONT CHỮ)
            Transform iconTr = badgeGo.transform.Find("AttackModeIcon");
            GameObject iconGo;
            if (iconTr == null)
            {
                iconGo = new GameObject("AttackModeIcon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(badgeGo.transform, false);
            }
            else
            {
                iconGo = iconTr.gameObject;
                var oldTmp = iconGo.GetComponent<TextMeshProUGUI>();
                if (oldTmp != null) Destroy(oldTmp);
                if (iconGo.GetComponent<Image>() == null) iconGo.AddComponent<Image>();
            }

            var iconRt = iconGo.GetComponent<RectTransform>();
            iconRt.anchorMin = new Vector2(0.5f, 0.5f);
            iconRt.anchorMax = new Vector2(0.5f, 0.5f);
            iconRt.pivot = new Vector2(0.5f, 0.5f);
            iconRt.sizeDelta = new Vector2(34f, 34f);
            iconRt.anchoredPosition = Vector2.zero;

            _attackModeIconImg = iconGo.GetComponent<Image>();
            _attackModeIconImg.preserveAspect = true;
            _attackModeIconImg.raycastTarget = false;

            // Khung Tooltip giải thích chức năng (Chỉ hiển thị khi di chuột đến)
            Transform tipTr = hudCanvasTr.Find("HUD_AttackModeTooltip");
            if (tipTr == null)
            {
                _attackModeTooltipGo = new GameObject("HUD_AttackModeTooltip", typeof(RectTransform), typeof(Image));
                _attackModeTooltipGo.transform.SetParent(hudCanvasTr, false);
            }
            else
            {
                _attackModeTooltipGo = tipTr.gameObject;
            }

            var tipRt = _attackModeTooltipGo.GetComponent<RectTransform>();
            tipRt.anchorMin = new Vector2(1f, 1f);
            tipRt.anchorMax = new Vector2(1f, 1f);
            tipRt.pivot = new Vector2(1f, 1f);
            tipRt.anchoredPosition = new Vector2(-238f, -76f);
            tipRt.sizeDelta = new Vector2(245f, 96f);

            var tipImg = _attackModeTooltipGo.GetComponent<Image>();
            tipImg.color = new Color(0.04f, 0.07f, 0.14f, 0.98f);
            tipImg.raycastTarget = false;

            Transform tipBorderTr = _attackModeTooltipGo.transform.Find("Border");
            if (tipBorderTr == null)
            {
                var tipBGo = new GameObject("Border", typeof(RectTransform), typeof(Image));
                tipBGo.transform.SetParent(_attackModeTooltipGo.transform, false);
                var tbRt = tipBGo.GetComponent<RectTransform>();
                tbRt.anchorMin = Vector2.zero;
                tbRt.anchorMax = Vector2.one;
                tbRt.sizeDelta = Vector2.zero;
                var tbImg = tipBGo.GetComponent<Image>();
                tbImg.color = new Color(0.30f, 0.50f, 0.75f, 0.40f);
                tbImg.raycastTarget = false;
            }

            Transform tipTxtTr = _attackModeTooltipGo.transform.Find("TooltipText");
            GameObject tipTxtGo;
            if (tipTxtTr == null)
            {
                tipTxtGo = new GameObject("TooltipText", typeof(RectTransform), typeof(TextMeshProUGUI));
                tipTxtGo.transform.SetParent(_attackModeTooltipGo.transform, false);
            }
            else
            {
                tipTxtGo = tipTxtTr.gameObject;
            }

            var ttRt = tipTxtGo.GetComponent<RectTransform>();
            ttRt.anchorMin = Vector2.zero;
            ttRt.anchorMax = Vector2.one;
            ttRt.sizeDelta = new Vector2(-16f, -14f);

            _attackModeTooltipText = tipTxtGo.GetComponent<TextMeshProUGUI>();
            if (GameFontManager.VietnameseFont != null) _attackModeTooltipText.font = GameFontManager.VietnameseFont;
            _attackModeTooltipText.fontSize = 11.5f;
            _attackModeTooltipText.lineSpacing = 2f;
            _attackModeTooltipText.alignment = TextAlignmentOptions.TopLeft;
            _attackModeTooltipText.color = new Color(0.9f, 0.95f, 1f);
            _attackModeTooltipText.raycastTarget = false;

            _attackModeTooltipGo.SetActive(false);
        }

        private void EnsureArmorBar(Transform hudCanvasTr)
        {
            Transform armorBarTr = hudCanvasTr.Find("HUD_Armor_Bar");
            GameObject armorBarGo;
            if (armorBarTr == null)
            {
                armorBarGo = new GameObject("HUD_Armor_Bar", typeof(RectTransform), typeof(Image));
                armorBarGo.transform.SetParent(hudCanvasTr, false);
            }
            else
            {
                armorBarGo = armorBarTr.gameObject;
            }

            var art = armorBarGo.GetComponent<RectTransform>();
            art.anchorMin = new Vector2(0f, 1f);
            art.anchorMax = new Vector2(0f, 1f);
            art.pivot = new Vector2(0f, 1f);
            art.anchoredPosition = new Vector2(30f, -52f);
            art.sizeDelta = new Vector2(320f, 22f);

            var bgImg = armorBarGo.GetComponent<Image>();
            bgImg.color = new Color(0.06f, 0.08f, 0.14f, 0.95f);
            bgImg.raycastTarget = false;

            // Fill Area
            Transform fillAreaTr = armorBarGo.transform.Find("Fill Area");
            GameObject fillAreaGo;
            if (fillAreaTr == null)
            {
                fillAreaGo = new GameObject("Fill Area", typeof(RectTransform));
                fillAreaGo.transform.SetParent(armorBarGo.transform, false);
            }
            else
            {
                fillAreaGo = fillAreaTr.gameObject;
            }
            var faRt = fillAreaGo.GetComponent<RectTransform>();
            faRt.anchorMin = Vector2.zero;
            faRt.anchorMax = Vector2.one;
            faRt.offsetMin = Vector2.zero;
            faRt.offsetMax = Vector2.zero;

            // Fill
            Transform fillTr = fillAreaGo.transform.Find("Fill");
            GameObject fillGo;
            if (fillTr == null)
            {
                fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
                fillGo.transform.SetParent(fillAreaGo.transform, false);
            }
            else
            {
                fillGo = fillTr.gameObject;
            }
            var fillRt = fillGo.GetComponent<RectTransform>();
            fillRt.anchorMin = Vector2.zero;
            fillRt.anchorMax = Vector2.one;
            fillRt.offsetMin = Vector2.zero;
            fillRt.offsetMax = Vector2.zero;

            var fillImg = fillGo.GetComponent<Image>();
            fillImg.color = new Color(0.22f, 0.74f, 0.98f, 1f); // Radiant shield cyan
            fillImg.raycastTarget = false;

            // Slider
            var slider = armorBarGo.GetComponent<Slider>();
            if (slider == null) slider = armorBarGo.AddComponent<Slider>();
            slider.fillRect = fillRt;
            slider.minValue = 0f;
            slider.maxValue = 1f;
            slider.interactable = false;
            slider.transition = Selectable.Transition.None;
            armorSlider = slider;

            // Shield Icon on left
            Transform shieldTr = armorBarGo.transform.Find("ArmorIconShield");
            if (shieldTr == null)
            {
                var shieldGo = new GameObject("ArmorIconShield", typeof(RectTransform), typeof(Image));
                shieldGo.transform.SetParent(armorBarGo.transform, false);
                var srt = shieldGo.GetComponent<RectTransform>();
                srt.anchorMin = new Vector2(0f, 0.5f);
                srt.anchorMax = new Vector2(0f, 0.5f);
                srt.pivot = new Vector2(1f, 0.5f);
                srt.anchoredPosition = new Vector2(-6f, 0f);
                srt.sizeDelta = new Vector2(22f, 22f);
                var sImg = shieldGo.GetComponent<Image>();
                sImg.sprite = Resources.Load<Sprite>("Sprites/gear_chest") ?? Resources.Load<Sprite>("Sprites/pickup_item");
                sImg.color = new Color(0.38f, 0.82f, 1f);
                sImg.preserveAspect = true;
                sImg.raycastTarget = false;
            }

            // Armor Text
            Transform textTr = armorBarGo.transform.Find("ArmorText");
            GameObject textGo;
            if (textTr == null)
            {
                textGo = new GameObject("ArmorText", typeof(RectTransform), typeof(TextMeshProUGUI));
                textGo.transform.SetParent(armorBarGo.transform, false);
            }
            else
            {
                textGo = textTr.gameObject;
            }
            var trt = textGo.GetComponent<RectTransform>();
            trt.anchorMin = Vector2.zero;
            trt.anchorMax = Vector2.one;
            trt.offsetMin = Vector2.zero;
            trt.offsetMax = Vector2.zero;
            armorText = textGo.GetComponent<TextMeshProUGUI>();
            if (GameFontManager.VietnameseFont != null) armorText.font = GameFontManager.VietnameseFont;
            armorText.fontSize = UIFontConfig.HUD_HP_FONT_SIZE - 2f;
            armorText.alignment = TextAlignmentOptions.Center;
            armorText.raycastTarget = false;
        }

        private void EnsureLevelBadge(Transform hudCanvasTr)
        {
            Transform badgeTr = hudCanvasTr.Find("HUD_LevelBadgeFrame");
            GameObject badgeGo;
            if (badgeTr == null)
            {
                badgeGo = new GameObject("HUD_LevelBadgeFrame", typeof(RectTransform), typeof(Image), typeof(Outline));
                badgeGo.transform.SetParent(hudCanvasTr, false);
            }
            else
            {
                badgeGo = badgeTr.gameObject;
                if (badgeGo.GetComponent<Image>() == null) badgeGo.AddComponent<Image>();
                if (badgeGo.GetComponent<Outline>() == null) badgeGo.AddComponent<Outline>();
            }

            // Huy hiệu Cấp độ nằm ngay bên phải thanh kinh nghiệm
            var brt = badgeGo.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0f, 1f);
            brt.anchorMax = new Vector2(0f, 1f);
            brt.pivot = new Vector2(0f, 1f);
            brt.anchoredPosition = new Vector2(360f, -75f);
            brt.sizeDelta = new Vector2(92f, 26f);

            var bImg = badgeGo.GetComponent<Image>();
            bImg.color = new Color(0.10f, 0.08f, 0.04f, 0.97f);
            bImg.raycastTarget = false;
            var bOut = badgeGo.GetComponent<Outline>();
            bOut.effectColor = new Color(0.98f, 0.76f, 0.20f, 1f);
            bOut.effectDistance = new Vector2(2f, -2f);

            TextMeshProUGUI label;
            var labelTr = badgeGo.transform.Find("LevelLabel");
            if (labelTr == null)
            {
                var lg = new GameObject("LevelLabel", typeof(RectTransform), typeof(TextMeshProUGUI));
                lg.transform.SetParent(badgeGo.transform, false);
                label = lg.GetComponent<TextMeshProUGUI>();
            }
            else label = labelTr.GetComponent<TextMeshProUGUI>();

            var lrt = label.rectTransform;
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.offsetMin = new Vector2(2f, 0f);
            lrt.offsetMax = new Vector2(-2f, 0f);
            label.alignment = TextAlignmentOptions.Center;
            label.enableWordWrapping = false;
            label.overflowMode = TextOverflowModes.Overflow;
            label.fontSize = 16f;
            label.fontStyle = FontStyles.Bold;
            label.raycastTarget = false;
            if (GameFontManager.VietnameseFont != null) label.font = GameFontManager.VietnameseFont;

            // Ẩn Text cấp độ cũ (không hiển thị được) và dùng nhãn mới
            if (levelText != null && levelText != label) levelText.gameObject.SetActive(false);
            levelText = label;
        }
        private void EnsureGoldBadge(Transform hudCanvasTr)
        {
            Transform badgeTr = hudCanvasTr.Find("HUD_GoldBadgeFrame");
            GameObject badgeGo;
            if (badgeTr == null)
            {
                badgeGo = new GameObject("HUD_GoldBadgeFrame", typeof(RectTransform), typeof(Image));
                badgeGo.transform.SetParent(hudCanvasTr, false);
            }
            else
            {
                badgeGo = badgeTr.gameObject;
            }

            var brt = badgeGo.GetComponent<RectTransform>();
            brt.anchorMin = new Vector2(0f, 1f);
            brt.anchorMax = new Vector2(0f, 1f);
            brt.pivot = new Vector2(0f, 1f);
            brt.anchoredPosition = new Vector2(360f, -22f);
            brt.sizeDelta = new Vector2(140f, 32f);

            var bImg = badgeGo.GetComponent<Image>();
            bImg.color = new Color(0.06f, 0.08f, 0.16f, 0.92f);
            bImg.raycastTarget = false;

            // Gold Coin Icon on left
            Transform coinTr = badgeGo.transform.Find("GoldIconCoin");
            if (coinTr == null)
            {
                var coinGo = new GameObject("GoldIconCoin", typeof(RectTransform), typeof(Image));
                coinGo.transform.SetParent(badgeGo.transform, false);
                var crt = coinGo.GetComponent<RectTransform>();
                crt.anchorMin = new Vector2(0f, 0.5f);
                crt.anchorMax = new Vector2(0f, 0.5f);
                crt.pivot = new Vector2(0f, 0.5f);
                crt.anchoredPosition = new Vector2(8f, 0f);
                crt.sizeDelta = new Vector2(22f, 22f);
                var cImg = coinGo.GetComponent<Image>();
                cImg.sprite = Resources.Load<Sprite>("Sprites/pickup_gold") ?? Resources.Load<Sprite>("Sprites/pickup_coin");
                if (cImg.sprite == null)
                {
                    Texture2D tex = new Texture2D(16, 16);
                    for (int y = 0; y < 16; y++)
                    {
                        for (int x = 0; x < 16; x++)
                        {
                            float d = Vector2.Distance(new Vector2(x, y), new Vector2(7.5f, 7.5f));
                            tex.SetPixel(x, y, d <= 7f ? new Color(1f, 0.85f, 0.1f) : Color.clear);
                        }
                    }
                    tex.Apply();
                    cImg.sprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
                }
                cImg.color = Color.white;
                cImg.preserveAspect = true;
                cImg.raycastTarget = false;
            }

            // Gold Text
            if (goldText == null)
            {
                Transform textTr = badgeGo.transform.Find("HUD_GoldText");
                GameObject textGo;
                if (textTr == null)
                {
                    textGo = new GameObject("HUD_GoldText", typeof(RectTransform), typeof(TextMeshProUGUI));
                    textGo.transform.SetParent(badgeGo.transform, false);
                }
                else
                {
                    textGo = textTr.gameObject;
                }
                goldText = textGo.GetComponent<TextMeshProUGUI>();
            }

            if (goldText != null)
            {
                if (goldText.transform.parent != badgeGo.transform)
                {
                    goldText.transform.SetParent(badgeGo.transform, false);
                }
                var grt = goldText.GetComponent<RectTransform>();
                grt.anchorMin = Vector2.zero;
                grt.anchorMax = Vector2.one;
                grt.pivot = new Vector2(0.5f, 0.5f);
                grt.offsetMin = new Vector2(34f, 0f);
                grt.offsetMax = Vector2.zero;
                if (GameFontManager.VietnameseFont != null) goldText.font = GameFontManager.VietnameseFont;
                goldText.alignment = TextAlignmentOptions.Left;
                goldText.fontSize = UIFontConfig.HUD_GOLD_FONT_SIZE;
                goldText.raycastTarget = false;
            }
        }

        private void EnsureBannerFrame()
        {
            if (bannerText == null || bannerText.transform.parent == null) return;

            // Xóa BannerBackingBox cũ nếu nằm sai bên trong bannerText làm che chữ
            var oldChild = bannerText.transform.Find("BannerBackingBox");
            if (oldChild != null)
            {
                Destroy(oldChild.gameObject);
            }

            var parent = bannerText.transform.parent;
            var bannerBgTr = parent.Find("HUD_BannerBackingPanel");
            if (bannerBgTr == null)
            {
                var bgGo = new GameObject("HUD_BannerBackingPanel", typeof(RectTransform), typeof(Image), typeof(Outline));
                bgGo.transform.SetParent(parent, false);
                int bannerIdx = bannerText.transform.GetSiblingIndex();
                bgGo.transform.SetSiblingIndex(Mathf.Max(0, bannerIdx));

                var img = bgGo.GetComponent<Image>();
                img.color = new Color(0.05f, 0.07f, 0.12f, 0.96f);
                img.raycastTarget = false;

                var ol = bgGo.GetComponent<Outline>();
                ol.effectColor = new Color(0.98f, 0.78f, 0.22f, 1f);
                ol.effectDistance = new Vector2(2f, -2f);

                // Dải nhấn vàng phía trên khung (kiểu ruy-băng pixel)
                var strip = new GameObject("TopStrip", typeof(RectTransform), typeof(Image));
                strip.transform.SetParent(bgGo.transform, false);
                var srt = strip.GetComponent<RectTransform>();
                srt.anchorMin = new Vector2(0f, 1f);
                srt.anchorMax = new Vector2(1f, 1f);
                srt.pivot = new Vector2(0.5f, 1f);
                srt.sizeDelta = new Vector2(-8f, 4f);
                srt.anchoredPosition = new Vector2(0f, -4f);
                var simg = strip.GetComponent<Image>();
                simg.color = new Color(0.98f, 0.78f, 0.22f, 0.85f);
                simg.raycastTarget = false;

                bgGo.SetActive(false);
            }
        }
        private void EnsureControlsGuideBanner()
        {
            Transform guideTr = null;
            if (transform.parent != null) guideTr = transform.parent.Find("HUD_ControlsGuide");
            if (guideTr == null)
            {
                var guideGo = GameObject.Find("HUD_ControlsGuide");
                if (guideGo != null) guideTr = guideGo.transform;
            }

            if (guideTr != null)
            {
                var gText = guideTr.GetComponent<TextMeshProUGUI>();
                if (gText != null)
                {
                    if (GameFontManager.VietnameseFont != null) gText.font = GameFontManager.VietnameseFont;
                    gText.fontSize = UIFontConfig.HUD_GUIDE_BANNER_FONT_SIZE;
                    gText.text = "<b><color=#FDE047>[WASD]</color> Di chuyển   |   <color=#F87171>[Chuột Trái / Space]</color> Tấn công   |   <color=#38BDF8>[Shift]</color> Lướt   |   <color=#A855F7>[Z]</color> Đổi chế độ đánh   |   <color=#FB923C>[B / Tab]</color> Túi đồ   |   <color=#4ADE80>[F]</color> Nhặt   |   <color=#C084FC>[E]</color> NPC</b>";
                    gText.alignment = TextAlignmentOptions.Center;
                }

                var parent = guideTr.parent != null ? guideTr.parent : guideTr;
                var guideBgTr = parent.Find("HUD_GuideBackingPanel");
                if (guideBgTr == null)
                {
                    var bgGo = new GameObject("HUD_GuideBackingPanel", typeof(RectTransform), typeof(Image));
                    bgGo.transform.SetParent(parent, false);
                    bgGo.transform.SetSiblingIndex(Mathf.Max(0, guideTr.GetSiblingIndex()));
                    var img = bgGo.GetComponent<Image>();
                    img.color = new Color(0.03f, 0.05f, 0.09f, 0.92f);
                    img.raycastTarget = false;
                    guideBgTr = bgGo.transform;
                }

                if (guideBgTr != null)
                {
                    var bgRt = guideBgTr.GetComponent<RectTransform>();
                    if (bgRt != null)
                    {
                        bgRt.anchorMin = new Vector2(0.5f, 0f);
                        bgRt.anchorMax = new Vector2(0.5f, 0f);
                        bgRt.pivot = new Vector2(0.5f, 0f);
                        bgRt.sizeDelta = new Vector2(1160, 36);
                        bgRt.anchoredPosition = new Vector2(0, 18);
                    }
                }

                var grt = guideTr.GetComponent<RectTransform>();
                if (grt != null)
                {
                    grt.anchorMin = new Vector2(0.5f, 0f);
                    grt.anchorMax = new Vector2(0.5f, 0f);
                    grt.pivot = new Vector2(0.5f, 0f);
                    grt.sizeDelta = new Vector2(1160, 36);
                    grt.anchoredPosition = new Vector2(0, 18);
                }
            }
        }

        private void Update()
        {
            UpdateFpsBadge();

            // Kiểm tra trạng thái Menu Chính: nếu đang mở (chưa bắt đầu chơi), ẩn toàn bộ HUD và dừng cập nhật
            if (MainMenuUI.Instance != null && MainMenuUI.Instance.IsOpen)
            {
                if (_isHUDActive) SetHUDActive(false);
                return;
            }
            else
            {
                if (!_isHUDActive) SetHUDActive(true);
            }

            var player = PlayerController2D.Instance;
            if (player == null || player.Run == null) return;

            var run = player.Run;
            var stats = run.playerStats;

            // HP Bar with smooth Archero-style interpolation
            float targetHpRatio = Mathf.Clamp01(stats.currentHp / Mathf.Max(1f, stats.maxHp));
            if (hpSlider != null)
            {
                hpSlider.value = Mathf.Lerp(hpSlider.value, targetHpRatio, Time.deltaTime * 12f);
            }
            if (hpText != null)
            {
                hpText.fontSize = UIFontConfig.HUD_HP_FONT_SIZE;
                hpText.text = $"<color=#FF4466><b>{Mathf.CeilToInt(stats.currentHp)}</b></color> / <color=#FFFFFF>{stats.maxHp}</color> <size=13><color=#FFAAAA>HP</color></size>";
            }

            // Đã loại bỏ hoàn toàn hiệu ứng nhấp nháy đỏ khi thấp máu theo yêu cầu
            if (_lowHpVignetteImg != null && _lowHpVignetteImg.gameObject.activeSelf)
            {
                _lowHpVignetteImg.gameObject.SetActive(false);
            }

            // Armor Bar with smooth interpolation
            float targetArmorRatio = (stats.maxArmor > 0) ? Mathf.Clamp01(stats.currentArmor / (float)stats.maxArmor) : 0f;
            if (armorSlider != null)
            {
                armorSlider.value = Mathf.Lerp(armorSlider.value, targetArmorRatio, Time.deltaTime * 12f);
            }
            if (armorText != null)
            {
                armorText.text = $"<color=#E0F2FE><b>{Mathf.CeilToInt(stats.currentArmor)}</b></color> / <color=#BAE6FD>{stats.maxArmor}</color> <size=11><color=#7DD3FC>GIÁP</color></size>";
            }

            // Level & XP Bar with smooth interpolation
            if (levelText != null)
            {
                levelText.fontSize = 16f;
                levelText.text = $"<color=#FBBF24><b>CẤP</b></color> <color=#FFFFFF><b>{run.level}</b></color>";
            }
            float targetXpRatio = Mathf.Clamp01((float)run.xp / Mathf.Max(1, run.xpToNextLevel));
            if (xpSlider != null)
            {
                xpSlider.value = Mathf.Lerp(xpSlider.value, targetXpRatio, Time.deltaTime * 10f);
            }
            if (goldText != null)
            {
                goldText.fontSize = UIFontConfig.HUD_GOLD_FONT_SIZE;
                goldText.text = $"<color=#FCD34D><b>{run.gold}</b></color> <size=12><color=#FDE68A>VÀNG</color></size>";
            }

            // Carriage & Wave
            int curCarriage = CarriageManager.Instance != null ? CarriageManager.Instance.currentCarriage : 1;
            bool isRestCarriage = CarriageManager.Instance != null && CarriageManager.Instance.isRestCarriage;
            int curWave = CarriageManager.Instance != null ? CarriageManager.Instance.currentWave : 1;
            int totWaves = CarriageManager.Instance != null ? CarriageManager.Instance.totalWaves : 3;

            if (carriageText != null)
            {
                if (_isHUDActive && !carriageText.gameObject.activeSelf) carriageText.gameObject.SetActive(true);
                carriageText.fontSize = UIFontConfig.HUD_CARRIAGE_FONT_SIZE;
                if (isRestCarriage)
                {
                    carriageText.text = $"<color=#FCD34D><b>TOA NGHỈ ({curCarriage}.5)</b></color>";
                }
                else
                {
                    carriageText.text = $"<color=#38BDF8><b>TOA {curCarriage}</b></color>";
                }
            }
            if (waveText != null)
            {
                if (_isHUDActive && !waveText.gameObject.activeSelf) waveText.gameObject.SetActive(true);
                waveText.fontSize = UIFontConfig.HUD_WAVE_FONT_SIZE;
                if (isRestCarriage)
                {
                    waveText.text = "<color=#34D399><b>KHU AN TOÀN</b></color>";
                }
                else
                {
                    waveText.text = $"<color=#FB923C><b>ĐỢT {curWave}/{totWaves}</b></color>";
                }
            }

            // Đồng bộ Huy hiệu Chế độ Đánh (Icon Only bằng Sprite đồ hoạ) & Tooltip giải thích khi Hover
            if (player != null && _attackModeIconImg != null)
            {
                bool isAuto = (player.currentAttackMode == PlayerController2D.AttackMode.AUTO_STATIONARY);
                _attackModeIconImg.sprite = isAuto ? GetAutoModeSprite() : GetManualModeSprite();

                if (_attackModeBtnRt != null && _attackModeTooltipGo != null)
                {
                    bool hovering = RectTransformUtility.RectangleContainsScreenPoint(_attackModeBtnRt, Input.mousePosition);
                    if (hovering != _isHoveringAttackMode)
                    {
                        _isHoveringAttackMode = hovering;
                        _attackModeTooltipGo.SetActive(_isHoveringAttackMode);
                    }

                    if (_isHoveringAttackMode && _attackModeTooltipText != null)
                    {
                        if (isAuto)
                        {
                            _attackModeTooltipText.text = "<b><color=#FBBF24>CHẾ ĐỘ: TỰ ĐỘNG ĐÁNH</color></b>\n" +
                                "• Tự động ngắm & đánh khi đứng yên.\n" +
                                "• Chuột trái không đánh (tránh xung đột).\n" +
                                "<color=#FDE047><i>[Nhấp chuột vào đây hoặc bấm Z để đổi]</i></color>";
                        }
                        else
                        {
                            _attackModeTooltipText.text = "<b><color=#38BDF8>CHẾ ĐỘ: ĐÁNH THỦ CÔNG</color></b>\n" +
                                "• Chỉ tấn công khi nhấp Chuột Trái.\n" +
                                "• Đứng yên không tự động đánh.\n" +
                                "<color=#7DD3FC><i>[Nhấp chuột vào đây hoặc bấm Z để đổi]</i></color>";
                        }
                    }
                }
            }
        }

        private void UpdateFpsBadge()
        {
            if (_fpsBadgeGo == null) return;
            bool shouldShow = Core.GameSettingsManager.ShowFpsCounter;
            if (_fpsBadgeGo.activeSelf != shouldShow)
            {
                _fpsBadgeGo.SetActive(shouldShow);
            }
            if (!shouldShow || _fpsBadgeText == null) return;

            _fpsFrames++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= 0.4f)
            {
                int fps = Mathf.RoundToInt(_fpsFrames / _fpsTimer);
                string hex = fps >= 50 ? "#4ADE80" : (fps >= 30 ? "#FACC15" : "#F87171");
                _fpsBadgeText.text = $"<color={hex}>FPS: {fps}</color>";
                _fpsFrames = 0;
                _fpsTimer = 0f;
            }
        }

        private string _lastBannerMessage;
        private float _lastBannerTime = -10f;

        public void ShowWaveBanner(string message)
        {
            // Tuyệt đối không hiển thị banner thông báo khi đang ở Menu Chính
            if (MainMenuUI.Instance != null && MainMenuUI.Instance.IsOpen) return;
            if (bannerText == null || string.IsNullOrEmpty(message)) return;

            // Chống lặp cùng một thông báo liên tiếp gây nhấp nháy
            if (message == _lastBannerMessage && Time.unscaledTime - _lastBannerTime < 0.35f) return;
            _lastBannerMessage = message;
            _lastBannerTime = Time.unscaledTime;

            EnsureBannerFrame();

            const float BANNER_TOP = 118f;   // cách mép trên màn hình, nằm dưới thanh trạng thái, không đè lên Túi Đồ
            const float MAX_WIDTH = 760f;

            bannerText.enableWordWrapping = true;
            bannerText.overflowMode = TextOverflowModes.Overflow;
            bannerText.fontSize = UIFontConfig.HUD_WAVE_BANNER_FONT_SIZE * 0.8f;
            bannerText.text = message;
            bannerText.color = new Color(1f, 0.92f, 0.45f);
            bannerText.alignment = TextAlignmentOptions.Center;

            Vector2 pv = bannerText.GetPreferredValues(message, MAX_WIDTH, 0f);
            float tw = Mathf.Min(pv.x, MAX_WIDTH) + 10f;
            float th = pv.y + 4f;

            var textRt = bannerText.rectTransform;
            textRt.anchorMin = new Vector2(0.5f, 1f);
            textRt.anchorMax = new Vector2(0.5f, 1f);
            textRt.pivot = new Vector2(0.5f, 1f);
            textRt.sizeDelta = new Vector2(tw, th);
            textRt.anchoredPosition = new Vector2(0f, -(BANNER_TOP + 14f));

            var parent = bannerText.transform.parent;
            var bannerBgTr = parent != null ? parent.Find("HUD_BannerBackingPanel") : null;
            if (bannerBgTr != null)
            {
                var bgRt = bannerBgTr.GetComponent<RectTransform>();
                if (bgRt != null)
                {
                    bgRt.anchorMin = new Vector2(0.5f, 1f);
                    bgRt.anchorMax = new Vector2(0.5f, 1f);
                    bgRt.pivot = new Vector2(0.5f, 1f);
                    bgRt.sizeDelta = new Vector2(tw + 56f, th + 28f);
                    bgRt.anchoredPosition = new Vector2(0f, -BANNER_TOP);
                }
                bannerBgTr.gameObject.SetActive(true);
            }

            bannerText.gameObject.SetActive(true);
            CancelInvoke(nameof(HideBanner));
            Invoke(nameof(HideBanner), 2.6f);
        }
        private void HideBanner()
        {
            if (bannerText != null)
            {
                bannerText.gameObject.SetActive(false);
                var parent = bannerText.transform.parent;
                var bannerBgTr = parent != null ? parent.Find("HUD_BannerBackingPanel") : null;
                if (bannerBgTr != null)
                {
                    bannerBgTr.gameObject.SetActive(false);
                }
            }
        }

        private static Sprite GetAutoModeSprite()
        {
            if (_autoModeSprite != null) return _autoModeSprite;

            // Biểu tượng Tia chớp vàng kim (⚡) 24x24 pixel-art
            int size = 24;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color transparent = new Color(0, 0, 0, 0);
            Color gold = new Color(1.0f, 0.88f, 0.25f, 1f);      // Radiant Yellow
            Color orange = new Color(0.96f, 0.58f, 0.12f, 1f);   // Warm Orange outline
            Color white = new Color(1f, 1f, 1f, 1f);             // Highlight

            Color[] pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = transparent;

            string[] map = new string[]
            {
                "........................",
                ".............OO.........",
                "............OWYO........",
                "...........OWYYO........",
                "..........OWYYYO........",
                ".........OWYYYYO........",
                "........OWYYYYYO........",
                ".......OWYYYYYYO........",
                "......OWYYYYYYYO........",
                ".....OWYYYYYYYYO........",
                "....OWYYYYYYYYYO........",
                "...OOOOOOYYYYYOO........",
                "........OWYYYO..........",
                ".......OWYYYO...........",
                "......OWYYYO............",
                ".....OWYYYO.............",
                "....OWYYYO..............",
                "...OWYYYO...............",
                "..OWYYYO................",
                ".OWYYO..................",
                ".OWYO...................",
                "..OO....................",
                "........................",
                "........................"
            };

            for (int y = 0; y < size; y++)
            {
                int rowIdx = size - 1 - y;
                if (rowIdx < 0 || rowIdx >= map.Length) continue;
                string row = map[rowIdx];
                for (int x = 0; x < size; x++)
                {
                    if (x >= row.Length) continue;
                    char c = row[x];
                    if (c == 'W') pixels[y * size + x] = white;
                    else if (c == 'Y') pixels[y * size + x] = gold;
                    else if (c == 'O') pixels[y * size + x] = orange;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _autoModeSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 24f);
            return _autoModeSprite;
        }

        private static Sprite GetManualModeSprite()
        {
            if (_manualModeSprite != null) return _manualModeSprite;

            // Biểu tượng Chuột máy tính (🖱️) với nút Chuột Trái phát sáng xanh cyan 24x24 pixel-art
            int size = 24;
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            Color transparent = new Color(0, 0, 0, 0);
            Color cyan = new Color(0.22f, 0.74f, 0.97f, 1f);     // Radiant Cyan Left-Click
            Color white = new Color(0.9f, 0.98f, 1f, 1f);        // Click Glow
            Color dark = new Color(0.12f, 0.16f, 0.24f, 1f);     // Dark Border
            Color slate = new Color(0.35f, 0.42f, 0.52f, 1f);    // Right Button
            Color body = new Color(0.22f, 0.28f, 0.38f, 1f);     // Mouse Body

            Color[] pixels = new Color[size * size];
            for (int i = 0; i < pixels.Length; i++) pixels[i] = transparent;

            string[] map = new string[]
            {
                "........................",
                "........DDDDDDDD........",
                "......DDCCCCCCCCDD......",
                ".....DCCCCWCCCCCSSDD....",
                "....DCCCCCCCCCCCSSSSD...",
                "....DCCCCCCCCCCCSSSSD...",
                "....DCCCCCCCCCCCSSSSD...",
                "....DCCCCCCCCCCCSSSSD...",
                "....DDDDDDDDDDDDDDDDD...",
                "....DBBBBBBBBBBBBBBBD...",
                "....DBBBBBBBBBBBBBBBD...",
                "....DBBBBBBBBBBBBBBBD...",
                "....DBBBBBBBBBBBBBBBD...",
                "....DBBBBBBBBBBBBBBBD...",
                "....DBBBBBBBBBBBBBBBD...",
                "....DBBBBBBBBBBBBBBBD...",
                "....DBBBBBBBBBBBBBBBD...",
                ".....DBBBBBBBBBBBBD.....",
                "......DBBBBBBBBBBD......",
                ".......DDDDDDDDDD.......",
                "........................",
                "........................",
                "........................",
                "........................"
            };

            for (int y = 0; y < size; y++)
            {
                int rowIdx = size - 1 - y;
                if (rowIdx < 0 || rowIdx >= map.Length) continue;
                string row = map[rowIdx];
                for (int x = 0; x < size; x++)
                {
                    if (x >= row.Length) continue;
                    char c = row[x];
                    if (c == 'W') pixels[y * size + x] = white;
                    else if (c == 'C') pixels[y * size + x] = cyan;
                    else if (c == 'D') pixels[y * size + x] = dark;
                    else if (c == 'S') pixels[y * size + x] = slate;
                    else if (c == 'B') pixels[y * size + x] = body;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            _manualModeSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 24f);
            return _manualModeSprite;
        }
    }
}
