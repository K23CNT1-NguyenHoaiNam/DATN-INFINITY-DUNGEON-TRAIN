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

        private void Start()
        {
            EnsureHUDDecorations();
        }

        private void EnsureHUDDecorations()
        {
            Transform hudCanvasTr = transform.parent != null ? transform.parent : transform;

            // 1. Khung hộp hiển thị TOA & ĐỢT ở góc trên bên phải (Top-Right HUD Panel)
            EnsureTopRightPanel(hudCanvasTr);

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

            // Apply Vietnamese font and enlarged sizes to all HUD labels
            GameFontManager.ApplyToHierarchy(gameObject);
        }

        private void EnsureLowHpVignette(Transform hudCanvasTr)
        {
            Transform vigTr = hudCanvasTr.Find("HUD_LowHpVignette");
            GameObject vigGo;
            if (vigTr == null)
            {
                vigGo = new GameObject("HUD_LowHpVignette", typeof(RectTransform), typeof(Image));
                vigGo.transform.SetParent(hudCanvasTr, false);
                vigGo.transform.SetAsFirstSibling(); // Nằm sau cùng trong Canvas
            }
            else
            {
                vigGo = vigTr.gameObject;
            }

            var vrt = vigGo.GetComponent<RectTransform>();
            vrt.anchorMin = Vector2.zero;
            vrt.anchorMax = Vector2.one;
            vrt.offsetMin = Vector2.zero;
            vrt.offsetMax = Vector2.zero;

            _lowHpVignetteImg = vigGo.GetComponent<Image>();
            _lowHpVignetteImg.color = new Color(0.85f, 0.05f, 0.1f, 0f);
            _lowHpVignetteImg.raycastTarget = false;
            vigGo.SetActive(false);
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
            prt.anchoredPosition = new Vector2(-25f, -20f);
            prt.sizeDelta = new Vector2(220f, 78f);

            var pImg = panelGo.GetComponent<Image>();
            pImg.color = new Color(0.04f, 0.07f, 0.13f, 0.90f);
            pImg.raycastTarget = false;

            // Đưa CarriageText và WaveText vào khung để không bao giờ bị đè hoặc lẫn màu nền
            if (carriageText != null)
            {
                if (carriageText.transform.parent != panelGo.transform)
                {
                    carriageText.transform.SetParent(panelGo.transform, false);
                }
                var crt = carriageText.GetComponent<RectTransform>();
                crt.anchorMin = new Vector2(0.5f, 1f);
                crt.anchorMax = new Vector2(0.5f, 1f);
                crt.pivot = new Vector2(0.5f, 1f);
                crt.anchoredPosition = new Vector2(0f, -8f);
                crt.sizeDelta = new Vector2(200f, 32f);
                carriageText.alignment = TextAlignmentOptions.Center;
                carriageText.fontSize = UIFontConfig.HUD_CARRIAGE_FONT_SIZE;
            }

            if (waveText != null)
            {
                if (waveText.transform.parent != panelGo.transform)
                {
                    waveText.transform.SetParent(panelGo.transform, false);
                }
                var wrt = waveText.GetComponent<RectTransform>();
                wrt.anchorMin = new Vector2(0.5f, 0f);
                wrt.anchorMax = new Vector2(0.5f, 0f);
                wrt.pivot = new Vector2(0.5f, 0f);
                wrt.anchoredPosition = new Vector2(0f, 8f);
                wrt.sizeDelta = new Vector2(200f, 28f);
                waveText.alignment = TextAlignmentOptions.Center;
                waveText.fontSize = UIFontConfig.HUD_WAVE_FONT_SIZE;
            }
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
            if (levelText == null) return;

            Transform badgeTr = hudCanvasTr.Find("HUD_LevelBadgeFrame");
            GameObject badgeGo;
            if (badgeTr == null)
            {
                badgeGo = new GameObject("HUD_LevelBadgeFrame", typeof(RectTransform), typeof(Image));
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

            if (levelText.transform.parent != badgeGo.transform)
            {
                levelText.transform.SetParent(badgeGo.transform, false);
            }
            var lrt = levelText.GetComponent<RectTransform>();
            lrt.anchorMin = Vector2.zero;
            lrt.anchorMax = Vector2.one;
            lrt.pivot = new Vector2(0.5f, 0.5f);
            lrt.offsetMin = Vector2.zero;
            lrt.offsetMax = Vector2.zero;
            levelText.alignment = TextAlignmentOptions.Center;
            levelText.fontSize = UIFontConfig.HUD_LEVEL_FONT_SIZE;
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
            brt.anchoredPosition = new Vector2(360f, -56f);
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
                var bgGo = new GameObject("HUD_BannerBackingPanel", typeof(RectTransform), typeof(Image));
                bgGo.transform.SetParent(parent, false);
                int bannerIdx = bannerText.transform.GetSiblingIndex();
                bgGo.transform.SetSiblingIndex(Mathf.Max(0, bannerIdx));

                var img = bgGo.GetComponent<Image>();
                img.color = new Color(0.04f, 0.07f, 0.13f, 0.94f);
                img.raycastTarget = false;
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
                    gText.text = "<b><color=#FDE047>[WASD]</color> Di chuyển   |   <color=#F87171>[Chuột Trái / Space]</color> Tấn công   |   <color=#38BDF8>[Chuột Phải]</color> Kỹ năng   |   <color=#FB923C>[B / Tab]</color> Túi đồ   |   <color=#4ADE80>[F]</color> Mở Rương</b>";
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

            // Low HP Critical Red Vignette Feedback (< 25% HP)
            if (_lowHpVignetteImg != null)
            {
                if (targetHpRatio <= 0.25f && stats.currentHp > 0)
                {
                    float pulse = 0.16f + Mathf.PingPong(Time.unscaledTime * 2.8f, 0.20f);
                    _lowHpVignetteImg.color = new Color(0.85f, 0.05f, 0.1f, pulse);
                    if (!_lowHpVignetteImg.gameObject.activeSelf) _lowHpVignetteImg.gameObject.SetActive(true);
                }
                else
                {
                    if (_lowHpVignetteImg.gameObject.activeSelf) _lowHpVignetteImg.gameObject.SetActive(false);
                }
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
                levelText.fontSize = UIFontConfig.HUD_LEVEL_FONT_SIZE;
                levelText.text = $"<color=#FBBF24><b>CẤP {run.level}</b></color>";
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
            if (CarriageManager.Instance != null)
            {
                if (carriageText != null)
                {
                    carriageText.fontSize = UIFontConfig.HUD_CARRIAGE_FONT_SIZE;
                    if (CarriageManager.Instance.isRestCarriage)
                    {
                        carriageText.text = $"<color=#FCD34D><b>TOA NGHỈ ({CarriageManager.Instance.currentCarriage}.5)</b></color>";
                    }
                    else
                    {
                        carriageText.text = $"<color=#38BDF8><b>TOA {CarriageManager.Instance.currentCarriage}</b></color>";
                    }
                }
                if (waveText != null)
                {
                    waveText.fontSize = UIFontConfig.HUD_WAVE_FONT_SIZE;
                    if (CarriageManager.Instance.isRestCarriage)
                    {
                        waveText.text = "<color=#34D399><b>KHU AN TOÀN</b></color>";
                    }
                    else
                    {
                        waveText.text = $"<color=#FB923C><b>ĐỢT {CarriageManager.Instance.currentWave}/{CarriageManager.Instance.totalWaves}</b></color>";
                    }
                }
            }
        }

        public void ShowWaveBanner(string message)
        {
            if (bannerText != null)
            {
                EnsureBannerFrame();

                bannerText.fontSize = UIFontConfig.HUD_WAVE_BANNER_FONT_SIZE;
                bannerText.text = message;
                bannerText.color = new Color(1f, 0.92f, 0.35f); // Vàng kim sáng rực rỡ, không bị tối
                bannerText.alignment = TextAlignmentOptions.Center;

                var parent = bannerText.transform.parent;
                var bannerBgTr = parent != null ? parent.Find("HUD_BannerBackingPanel") : null;
                if (bannerBgTr != null)
                {
                    bannerText.ForceMeshUpdate();
                    float textW = Mathf.Clamp(bannerText.preferredWidth + 60f, 320f, 960f);
                    var bgRt = bannerBgTr.GetComponent<RectTransform>();
                    if (bgRt != null)
                    {
                        var textRt = bannerText.rectTransform;
                        bgRt.anchorMin = textRt.anchorMin;
                        bgRt.anchorMax = textRt.anchorMax;
                        bgRt.pivot = textRt.pivot;
                        bgRt.anchoredPosition = textRt.anchoredPosition;
                        bgRt.sizeDelta = new Vector2(textW, 54f);
                    }
                    bannerBgTr.gameObject.SetActive(true);
                }

                bannerText.gameObject.SetActive(true);
                CancelInvoke(nameof(HideBanner));
                Invoke(nameof(HideBanner), 2.5f);
            }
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
    }
}
