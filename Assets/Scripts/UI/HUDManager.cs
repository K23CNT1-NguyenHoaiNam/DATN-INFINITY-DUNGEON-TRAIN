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

                // 4b. Huy hiệu Giáp (Armor Badge) bên dưới thanh máu
                var armorTr = hpSlider.transform.Find("HUD_ArmorBadgeText");
                if (armorTr == null)
                {
                    var armorGo = new GameObject("HUD_ArmorBadgeText", typeof(RectTransform), typeof(TextMeshProUGUI));
                    armorGo.transform.SetParent(hpSlider.transform, false);
                    var art = armorGo.GetComponent<RectTransform>();
                    art.anchorMin = new Vector2(0f, 0f);
                    art.anchorMax = new Vector2(1f, 0f);
                    art.pivot = new Vector2(0f, 1f);
                    art.anchoredPosition = new Vector2(0f, -6f);
                    art.sizeDelta = new Vector2(0f, 20f);
                    armorText = armorGo.GetComponent<TextMeshProUGUI>();
                    if (GameFontManager.VietnameseFont != null) armorText.font = GameFontManager.VietnameseFont;
                    armorText.fontSize = 13f;
                    armorText.alignment = TextAlignmentOptions.Left;
                    armorText.raycastTarget = false;
                }
                else
                {
                    armorText = armorTr.GetComponent<TextMeshProUGUI>();
                }

                // Ensure HP fill is bright ruby crimson
                if (hpSlider.fillRect != null)
                {
                    var fillImg = hpSlider.fillRect.GetComponent<Image>();
                    if (fillImg != null) fillImg.color = new Color(0.95f, 0.18f, 0.28f);
                }
            }

            // 5. Thanh XP Bar có Icon Tinh thể Ngọc Lục Bảo
            if (xpSlider != null)
            {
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

            // Apply Vietnamese font and enlarged sizes to all HUD labels
            GameFontManager.ApplyToHierarchy(gameObject);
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
            brt.anchoredPosition = new Vector2(360f, -25f);
            brt.sizeDelta = new Vector2(130f, 32f);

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
            if (goldText == null) return;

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
            brt.anchoredPosition = new Vector2(360f, -62f);
            brt.sizeDelta = new Vector2(130f, 30f);

            var bImg = badgeGo.GetComponent<Image>();
            bImg.color = new Color(0.06f, 0.08f, 0.16f, 0.92f);
            bImg.raycastTarget = false;

            if (goldText.transform.parent != badgeGo.transform)
            {
                goldText.transform.SetParent(badgeGo.transform, false);
            }
            var grt = goldText.GetComponent<RectTransform>();
            grt.anchorMin = Vector2.zero;
            grt.anchorMax = Vector2.one;
            grt.pivot = new Vector2(0.5f, 0.5f);
            grt.offsetMin = Vector2.zero;
            grt.offsetMax = Vector2.zero;
            goldText.alignment = TextAlignmentOptions.Center;
            goldText.fontSize = UIFontConfig.HUD_GOLD_FONT_SIZE;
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
                hpText.text = $"<color=#FF4466><b>{Mathf.CeilToInt(stats.currentHp)}</b></color> / <color=#FFFFFF>{stats.maxHp}</color> <size=14><color=#FFAAAA>HP</color></size>";
            }
            if (armorText != null)
            {
                armorText.text = $"<color=#60A5FA><b>🛡️ GIÁP:</b></color> <color=#93C5FD><b>{stats.armor}</b></color>";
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
                goldText.text = $"<color=#FCD34D><b>{run.gold}</b></color> <size=13><color=#FDE68A>VÀNG</color></size>";
            }

            // Carriage & Wave
            if (CarriageManager.Instance != null)
            {
                if (carriageText != null)
                {
                    carriageText.fontSize = UIFontConfig.HUD_CARRIAGE_FONT_SIZE;
                    carriageText.text = $"<color=#38BDF8><b>TOA {CarriageManager.Instance.currentCarriage}</b></color>";
                }
                if (waveText != null)
                {
                    waveText.fontSize = UIFontConfig.HUD_WAVE_FONT_SIZE;
                    waveText.text = $"<color=#FB923C><b>ĐỢT {CarriageManager.Instance.currentWave}/{CarriageManager.Instance.totalWaves}</b></color>";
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
