using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace InfiniteDungeon.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        private static MainMenuUI _instance;
        public static MainMenuUI Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<MainMenuUI>(true);
                }
                return _instance;
            }
            private set => _instance = value;
        }

        public GameObject menuRoot;
        public Button startButton;
        public Button howToPlayButton;
        public Button settingsButton;
        public Button creditsButton;

        [Header("Sub-panels")]
        public GameObject howToPlayPanel;
        public Button closeHowToPlayButton;

        public GameObject creditsPanel;
        public Button closeCreditsButton;

        // =========================================================================================
        // KHU VỰC TÙY CHỈNH NỘI DUNG VĂN BẢN (BẠN CÓ THỂ TỰ DO CHỈNH SỬA TRỰC TIẾP TẠI ĐÂY)
        // =========================================================================================
        [Header("=== [1] VĂN BẢN HƯỚNG DẪN CHIẾN ĐẤU (HOW TO PLAY) ===")]
        [Tooltip("Tiêu đề của bảng Hướng Dẫn")]
        public string howToPlayTitleText = "<color=#FFD700><b>HƯỚNG DẪN CHIẾN ĐẤU & ĐIỀU KHIỂN</b></color>";

        [Tooltip("Toàn bộ nội dung hướng dẫn cách chơi, phím bấm, cơ chế")]
        [TextArea(12, 28)]
        public string howToPlayContentText =
            "<color=#FFE040><b>[1] ĐIỀU KHIỂN & LƯỚT NHANH (DASH):</b></color>\n" +
            "• Phím <b>[W, A, S, D]</b> hoặc <b>Phím Mũi Tên</b>: Di chuyển nhân vật trong toa tàu.\n" +
            "• Phím <b>[SHIFT]</b>: Kỹ năng Lướt Nhanh (Dash) tức thời về phía con trỏ chuột, né đòn và miễn nhiễm sát thương.\n\n" +
            "<color=#FF6666><b>[2] TẤN CÔNG & KỸ NĂNG:</b></color>\n" +
            "• Nhấp <b>[Chuột Trái]</b> hoặc phím <b>[Space]</b>: Ra đòn tấn công (tự động khóa mục tiêu gần nhất khi đứng yên).\n" +
            "• Nhấp <b>[Chuột Phải]</b>: Kích hoạt Tuyệt kỹ Vũ Khí Huyền Thoại (sát thương diện rộng).\n" +
            "• Phím số <b>[1, 2, 3, 4]</b>: Kích hoạt Kỹ năng Trang bị chủ động (Mũ, Giáp, Giày, Nhẫn).\n\n" +
            "<color=#66CCFF><b>[3] TÚI ĐỒ & KHẢM RUNE:</b></color>\n" +
            "• Nhấn phím <b>[B]</b>, <b>[I]</b> hoặc <b>[Tab]</b>: Mở Túi Đồ thời gian thực xem nhân vật, độ bền và pet.\n" +
            "• Kéo thả Rune vào vũ khí / trang bị để kích hoạt thuộc tính hủy diệt đặc thù.\n\n" +
            "<color=#70E090><b>[4] CƠ CHẾ SINH TỒN & TIẾN LÊN TOA TIẾP THEO:</b></color>\n" +
            "• Tiêu diệt quái nhặt tinh thể XP để thăng cấp và chọn 1 trong 3 Thẻ Nâng Cấp sức mạnh.\n" +
            "• Mở <b>Rương Báu [F]</b> nhận trang bị quý; tiêu diệt Boss toa để mở khóa cửa tiến lên toa tiếp theo!";

        [Header("=== [2] VĂN BẢN THÔNG TIN DỰ ÁN (CREDITS) ===")]
        [Tooltip("Tiêu đề của bảng Thông Tin Dự Án")]
        public string creditsTitleText = "<color=#FFD700><b>THÔNG TIN DỰ ÁN (CREDITS)</b></color>";

        [Tooltip("Toàn bộ nội dung thông tin đồ án tốt nghiệp và nhóm phát triển")]
        [TextArea(10, 22)]
        public string creditsContentText =
            "<size=19><color=#66CCFF><b>ĐỒ ÁN TỐT NGHIỆP (ĐATN)</b></color></size>\n" +
            "<size=23><color=#FFE040><b>INFINITE DUNGEON TRAIN</b></color></size>\n\n" +
            "<color=#E2E8F0>Hệ thống Train Dungeon Crawler Roguelike thời gian thực.\n" +
            "Lấy cảm hứng từ Soul Knight, Archero & Minecraft Dungeons.\n" +
            "Tích hợp Paper Doll trực quan, hệ thống độ bền và tiến trình vô hạn.</color>\n\n" +
            "<color=#A0E0A0>• Phiên bản Unity 2D Engine (C#) — Đồ họa và hiệu ứng nâng cấp toàn diện\n" +
            "• Đầy đủ 100% cơ chế chiến đấu, vũ khí, rune, rương báu, pet đồng hành & nâng cấp\n" +
            "• Toàn bộ bản quyền và logic dự án được bảo lưu nguyên vẹn.</color>\n\n" +
            "<size=13><color=#94A3B8>© 2026 DATN Development Team</color></size>";
        // =========================================================================================

        [Header("=== [3] TÙY CHỌN HIỂN THỊ ===")]
        [Tooltip("Hiển thị Tiêu đề và Mô tả dạng TextMeshPro nếu ảnh nền chưa có sẵn logo")]
        public bool showTextMeshTitle = false;

        private static Sprite _cachedMenuBgSprite;

        public static Sprite GetMenuBackgroundSprite()
        {
            if (_cachedMenuBgSprite != null) return _cachedMenuBgSprite;

            _cachedMenuBgSprite = Resources.Load<Sprite>("Sprites/main_menu_bg");
            if (_cachedMenuBgSprite == null)
            {
                _cachedMenuBgSprite = Resources.Load<Sprite>("main_menu_bg");
            }
            return _cachedMenuBgSprite;
        }

        public bool IsOpen => menuRoot != null && menuRoot.activeSelf;

        private void Awake()
        {
            _instance = this;
            if (menuRoot == null) menuRoot = gameObject;
        }

        private void Start()
        {
            ShowMenu();
        }

        public void ShowMenu()
        {
            if (menuRoot == null) menuRoot = gameObject;
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (menuRoot != null)
            {
                menuRoot.SetActive(true);
                menuRoot.transform.SetAsLastSibling();
            }

            // Ẩn toàn bộ thông tin HUD (máu, giáp, vàng, cấp, toa, chế độ đánh) khi ở Menu Chính
            if (HUDManager.Instance != null)
            {
                HUDManager.Instance.SetHUDActive(false);
            }

            if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
            if (creditsPanel != null) creditsPanel.SetActive(false);
            if (SettingsUI.Instance != null && SettingsUI.Instance.IsOpen) SettingsUI.Instance.Close();
            Time.timeScale = 0f;

            // Auto-find buttons if not hooked in Inspector
            if (startButton == null && menuRoot != null)
            {
                foreach (var b in menuRoot.GetComponentsInChildren<Button>(true))
                {
                    if (b != howToPlayButton && b != settingsButton && b != creditsButton && b != closeHowToPlayButton && b != closeCreditsButton)
                    {
                        startButton = b;
                        break;
                    }
                }
            }

            if (startButton != null)
            {
                startButton.onClick.RemoveAllListeners();
                startButton.onClick.AddListener(OnStartGame);
                var img = startButton.GetComponent<Image>();
                if (img != null) img.raycastTarget = true;
            }

            EnsureLobbyDecorations();

            // Ensure child texts don't block clicks to buttons
            if (menuRoot != null)
            {
                foreach (var txt in menuRoot.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    txt.raycastTarget = false;
                }
                foreach (var txt in menuRoot.GetComponentsInChildren<Text>(true))
                {
                    txt.raycastTarget = false;
                }
            }

            // Hide WeaponSelectModal while MainMenu is open
            if (WeaponSelectUI.Instance != null && WeaponSelectUI.Instance.modalRoot != null)
            {
                WeaponSelectUI.Instance.modalRoot.SetActive(false);
            }

            if (howToPlayButton != null)
            {
                howToPlayButton.onClick.RemoveAllListeners();
                howToPlayButton.onClick.AddListener(() =>
                {
                    if (howToPlayPanel != null)
                    {
                        howToPlayPanel.SetActive(true);
                        howToPlayPanel.transform.SetAsLastSibling();
                        FormatHowToPlayPanel();
                    }
                });
            }

            if (closeHowToPlayButton != null)
            {
                closeHowToPlayButton.onClick.RemoveAllListeners();
                closeHowToPlayButton.onClick.AddListener(() =>
                {
                    if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
                });
            }

            if (creditsButton != null)
            {
                creditsButton.onClick.RemoveAllListeners();
                creditsButton.onClick.AddListener(() =>
                {
                    if (creditsPanel != null)
                    {
                        creditsPanel.SetActive(true);
                        creditsPanel.transform.SetAsLastSibling();
                        FormatCreditsPanel();
                    }
                });
            }

            if (settingsButton != null)
            {
                settingsButton.onClick.RemoveAllListeners();
                settingsButton.onClick.AddListener(OnOpenSettings);
            }

            if (closeCreditsButton != null)
            {
                closeCreditsButton.onClick.RemoveAllListeners();
                closeCreditsButton.onClick.AddListener(() =>
                {
                    if (creditsPanel != null) creditsPanel.SetActive(false);
                });
            }
        }

        private void EnsureLobbyDecorations()
        {
            if (menuRoot == null) return;

            // 1. NỀN HÌNH ẢNH NGHỆ THUẬT (ARTWORK KEY ART BACKGROUND)
            var bgSprite = GetMenuBackgroundSprite();
            Transform bgTr = menuRoot.transform.Find("MenuBackground");
            GameObject bgGo;
            if (bgTr == null)
            {
                bgGo = new GameObject("MenuBackground", typeof(RectTransform), typeof(Image), typeof(AspectRatioFitter));
                bgGo.transform.SetParent(menuRoot.transform, false);
            }
            else
            {
                bgGo = bgTr.gameObject;
            }
            bgGo.transform.SetAsFirstSibling(); // Nằm dưới cùng để làm hình nền

            var bgRt = bgGo.GetComponent<RectTransform>();
            bgRt.anchorMin = Vector2.zero;
            bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            bgRt.anchoredPosition = Vector2.zero;

            var bgImg = bgGo.GetComponent<Image>();
            if (bgSprite != null)
            {
                bgImg.sprite = bgSprite;
                bgImg.color = Color.white;
            }
            else
            {
                bgImg.color = new Color(0.04f, 0.05f, 0.08f, 0.98f);
            }
            bgImg.raycastTarget = false;

            var arf = bgGo.GetComponent<AspectRatioFitter>();
            if (arf != null)
            {
                arf.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                arf.aspectRatio = 1024f / 572f;
            }

            // Đảm bảo menuRoot trong suốt để lộ trọn vẹn hình ảnh nền nghệ thuật
            var rootImg = menuRoot.GetComponent<Image>();
            if (rootImg != null)
            {
                rootImg.color = new Color(0, 0, 0, 0);
            }

            // 2. ẨN BIỂU TƯỢNG QUẢ CẦU VÀNG CŨ (Tránh che tác phẩm nghệ thuật)
            var crestTransform = menuRoot.transform.Find("TrainLobbyCrest");
            if (crestTransform != null)
            {
                crestTransform.gameObject.SetActive(false);
            }

            // 3. TIÊU ĐỀ & MÔ TẢ (Title & Subtitle)
            // Vì hình nền đã có sẵn Logo pixel-art "INFINITE DUNGEON TRAIN" và mô tả cực đẹp ở trên đỉnh,
            // nên mặc định ẩn TextMeshPro để tránh bị in đè 2 lần làm mờ hình.
            var titleTr = menuRoot.transform.Find("Title");
            if (titleTr != null)
            {
                titleTr.gameObject.SetActive(showTextMeshTitle);
            }
            var subTr = menuRoot.transform.Find("Subtitle");
            if (subTr != null)
            {
                subTr.gameObject.SetActive(showTextMeshTitle);
            }

            // 4. KHUNG CHỨA 3 NÚT BẤM (Căn giữa hoàn hảo tại lối đi trung tâm của toa tàu)
            Transform actionPanelTr = menuRoot.transform.Find("ActionButtonsPanel");
            GameObject actionPanelGo;
            if (actionPanelTr == null)
            {
                actionPanelGo = new GameObject("ActionButtonsPanel", typeof(RectTransform));
                actionPanelGo.transform.SetParent(menuRoot.transform, false);
            }
            else
            {
                actionPanelGo = actionPanelTr.gameObject;
            }

            var apRt = actionPanelGo.GetComponent<RectTransform>();
            apRt.anchorMin = new Vector2(0.5f, 0.5f);
            apRt.anchorMax = new Vector2(0.5f, 0.5f);
            apRt.pivot = new Vector2(0.5f, 0.5f);
            apRt.anchoredPosition = new Vector2(0f, -52f);
            apRt.sizeDelta = new Vector2(320f, 250f);

            // Tạo mới nút Cài Đặt nếu chưa có sẵn trong Scene
            if (settingsButton == null)
            {
                Transform existingSetTr = actionPanelGo.transform.Find("BtnSettings") ?? menuRoot.transform.Find("BtnSettings");
                if (existingSetTr != null)
                {
                    settingsButton = existingSetTr.GetComponent<Button>();
                }
                else
                {
                    var setGo = new GameObject("BtnSettings", typeof(RectTransform), typeof(Image), typeof(Button));
                    setGo.transform.SetParent(actionPanelGo.transform, false);
                    var lblGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
                    lblGo.transform.SetParent(setGo.transform, false);
                    var lRt = lblGo.GetComponent<RectTransform>();
                    lRt.anchorMin = Vector2.zero;
                    lRt.anchorMax = Vector2.one;
                    lRt.sizeDelta = Vector2.zero;
                    settingsButton = setGo.GetComponent<Button>();
                }
            }

            // 5. CÁCH ĐIỆU VÀ CĂN CHỈNH 4 NÚT BẤM CHÍNH
            // Button 1: BẮT ĐẦU CHƠI (Start Button)
            if (startButton != null)
            {
                startButton.transform.SetParent(actionPanelGo.transform, false);
                var srt = startButton.GetComponent<RectTransform>();
                srt.anchorMin = new Vector2(0.5f, 0.5f);
                srt.anchorMax = new Vector2(0.5f, 0.5f);
                srt.pivot = new Vector2(0.5f, 0.5f);
                srt.anchoredPosition = new Vector2(0f, 84f);
                srt.sizeDelta = new Vector2(300f, 54f);

                var sImg = startButton.GetComponent<Image>();
                if (sImg != null)
                {
                    sImg.color = new Color(0.08f, 0.52f, 0.28f, 0.95f); // Ngọc lục bảo rực rỡ
                }

                var outline = startButton.GetComponent<Outline>() ?? startButton.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(1f, 0.85f, 0.25f, 0.9f); // Viền vàng kim sang trọng
                outline.effectDistance = new Vector2(1.5f, -1.5f);

                var txt = startButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (txt != null)
                {
                    txt.text = "<color=#FEF08A><size=20><b>BẮT ĐẦU CHƠI</b></size></color>\n<size=11><color=#BBF7D0><b>[ SPACE / ENTER ]</b></color></size>";
                    txt.alignment = TextAlignmentOptions.Center;
                }
            }

            // Button 2: HƯỚNG DẪN CHIẾN ĐẤU (How to play)
            if (howToPlayButton != null)
            {
                howToPlayButton.transform.SetParent(actionPanelGo.transform, false);
                var hrt = howToPlayButton.GetComponent<RectTransform>();
                hrt.anchorMin = new Vector2(0.5f, 0.5f);
                hrt.anchorMax = new Vector2(0.5f, 0.5f);
                hrt.pivot = new Vector2(0.5f, 0.5f);
                hrt.anchoredPosition = new Vector2(0f, 22f);
                hrt.sizeDelta = new Vector2(300f, 42f);

                var hImg = howToPlayButton.GetComponent<Image>();
                if (hImg != null)
                {
                    hImg.color = new Color(0.10f, 0.16f, 0.26f, 0.92f); // Lam ngọc bóng đêm
                }

                var outline = howToPlayButton.GetComponent<Outline>() ?? howToPlayButton.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.25f, 0.65f, 0.95f, 0.85f); // Viền xanh cyan
                outline.effectDistance = new Vector2(1.5f, -1.5f);

                var txt = howToPlayButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (txt != null)
                {
                    txt.text = "<color=#E0F2FE><size=15><b>HƯỚNG DẪN CHIẾN ĐẤU</b></size></color>";
                    txt.alignment = TextAlignmentOptions.Center;
                }
            }

            // Button 3: CÀI ĐẶT HỆ THỐNG (Settings)
            if (settingsButton != null)
            {
                settingsButton.transform.SetParent(actionPanelGo.transform, false);
                var strt = settingsButton.GetComponent<RectTransform>();
                strt.anchorMin = new Vector2(0.5f, 0.5f);
                strt.anchorMax = new Vector2(0.5f, 0.5f);
                strt.pivot = new Vector2(0.5f, 0.5f);
                strt.anchoredPosition = new Vector2(0f, -30f);
                strt.sizeDelta = new Vector2(300f, 42f);

                var setImg = settingsButton.GetComponent<Image>();
                if (setImg != null)
                {
                    setImg.color = new Color(0.11f, 0.17f, 0.28f, 0.94f);
                    setImg.raycastTarget = true;
                }

                var outline = settingsButton.GetComponent<Outline>() ?? settingsButton.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.95f, 0.76f, 0.28f, 0.85f); // Viền vàng đồng pixel nổi bật
                outline.effectDistance = new Vector2(1.5f, -1.5f);

                var txt = settingsButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (txt != null)
                {
                    txt.text = "<color=#FDE68A><size=15><b>CÀI ĐẶT HỆ THỐNG</b></size></color>";
                    txt.alignment = TextAlignmentOptions.Center;
                    txt.raycastTarget = false;
                }

                settingsButton.onClick.RemoveAllListeners();
                settingsButton.onClick.AddListener(OnOpenSettings);
            }

            // Button 4: THÔNG TIN DỰ ÁN (Credits)
            if (creditsButton != null)
            {
                creditsButton.transform.SetParent(actionPanelGo.transform, false);
                var crt = creditsButton.GetComponent<RectTransform>();
                crt.anchorMin = new Vector2(0.5f, 0.5f);
                crt.anchorMax = new Vector2(0.5f, 0.5f);
                crt.pivot = new Vector2(0.5f, 0.5f);
                crt.anchoredPosition = new Vector2(0f, -82f);
                crt.sizeDelta = new Vector2(300f, 42f);

                var cImg = creditsButton.GetComponent<Image>();
                if (cImg != null)
                {
                    cImg.color = new Color(0.10f, 0.14f, 0.22f, 0.92f); // Thạch anh tím tối
                }

                var outline = creditsButton.GetComponent<Outline>() ?? creditsButton.gameObject.AddComponent<Outline>();
                outline.effectColor = new Color(0.50f, 0.58f, 0.88f, 0.75f); // Viền chàm tím
                outline.effectDistance = new Vector2(1.5f, -1.5f);

                var txt = creditsButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (txt != null)
                {
                    txt.text = "<color=#C7D2FE><size=15><b>THÔNG TIN DỰ ÁN</b></size></color>";
                    txt.alignment = TextAlignmentOptions.Center;
                }
            }

            // 6. Định dạng và kiểm tra modal Hướng Dẫn & Thông Tin
            FormatHowToPlayPanel();
            FormatCreditsPanel();

            GameFontManager.ApplyToHierarchy(gameObject);
        }

        public void FormatHowToPlayPanel()
        {
            if (howToPlayPanel == null) return;

            // Kích thước bảng và căn giữa màn hình
            var panelRt = howToPlayPanel.GetComponent<RectTransform>();
            if (panelRt != null)
            {
                panelRt.anchorMin = new Vector2(0.5f, 0.5f);
                panelRt.anchorMax = new Vector2(0.5f, 0.5f);
                panelRt.pivot = new Vector2(0.5f, 0.5f);
                panelRt.anchoredPosition = Vector2.zero;
                panelRt.sizeDelta = new Vector2(800, 560);
            }

            var bgImg = howToPlayPanel.GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.color = new Color(0.06f, 0.08f, 0.12f, 0.98f);
            }

            // Nút đóng góc trên bên phải
            if (closeHowToPlayButton != null)
            {
                var closeRt = closeHowToPlayButton.GetComponent<RectTransform>();
                if (closeRt != null)
                {
                    closeRt.anchorMin = Vector2.one;
                    closeRt.anchorMax = Vector2.one;
                    closeRt.pivot = Vector2.one;
                    closeRt.anchoredPosition = new Vector2(-16, -16);
                    closeRt.sizeDelta = new Vector2(36, 36);
                }
                var cImg = closeHowToPlayButton.GetComponent<Image>();
                if (cImg != null) cImg.color = new Color(0.85f, 0.22f, 0.22f, 1f);
            }

            // Định danh rõ ràng Title và Content để tránh tình trạng gán nhầm làm chữ đè lên nhau
            TextMeshProUGUI titleTmp = null;
            TextMeshProUGUI contentTmp = null;

            foreach (var t in howToPlayPanel.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (closeHowToPlayButton != null && t.transform.IsChildOf(closeHowToPlayButton.transform)) continue;

                if (t.gameObject.name.Equals("Title", System.StringComparison.OrdinalIgnoreCase))
                {
                    titleTmp = t;
                }
                else if (t.gameObject.name.Equals("Content", System.StringComparison.OrdinalIgnoreCase))
                {
                    contentTmp = t;
                }
            }

            // Fallback nếu không đúng tên
            if (titleTmp == null || contentTmp == null)
            {
                var allTmps = howToPlayPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
                foreach (var t in allTmps)
                {
                    if (closeHowToPlayButton != null && t.transform.IsChildOf(closeHowToPlayButton.transform)) continue;
                    if (titleTmp == null) titleTmp = t;
                    else if (contentTmp == null) contentTmp = t;
                    else
                    {
                        // Ẩn các text dư thừa nếu có để tránh đè lấn
                        t.gameObject.SetActive(false);
                    }
                }
            }

            // 1. Tiêu đề (Nằm gọn ở đỉnh hộp thoại, chỉ chiếm 1 dòng duy nhất)
            if (titleTmp != null)
            {
                titleTmp.gameObject.SetActive(true);
                titleTmp.text = howToPlayTitleText;
                titleTmp.fontSize = 20;
                titleTmp.fontStyle = FontStyles.Bold;
                titleTmp.alignment = TextAlignmentOptions.Center;
                titleTmp.color = new Color(1f, 0.85f, 0.25f);
                titleTmp.overflowMode = TextOverflowModes.Ellipsis;

                var trt = titleTmp.GetComponent<RectTransform>();
                if (trt != null)
                {
                    trt.anchorMin = new Vector2(0.5f, 1f);
                    trt.anchorMax = new Vector2(0.5f, 1f);
                    trt.pivot = new Vector2(0.5f, 1f);
                    trt.anchoredPosition = new Vector2(0, -18);
                    trt.sizeDelta = new Vector2(700, 36);
                }
            }

            // 2. Nội dung chi tiết (Căn chỉnh lề cân đối, khoảng cách dòng thoáng, font rõ nét)
            if (contentTmp != null)
            {
                contentTmp.gameObject.SetActive(true);
                contentTmp.text = howToPlayContentText;
                contentTmp.fontSize = 14f;
                contentTmp.lineSpacing = 3f;
                contentTmp.alignment = TextAlignmentOptions.TopLeft;
                contentTmp.color = new Color(0.92f, 0.94f, 0.96f);
                contentTmp.enableWordWrapping = true;
                contentTmp.overflowMode = TextOverflowModes.Overflow;

                var crt = contentTmp.GetComponent<RectTransform>();
                if (crt != null)
                {
                    crt.anchorMin = Vector2.zero;
                    crt.anchorMax = Vector2.one;
                    crt.pivot = new Vector2(0.5f, 0.5f);
                    // Lề trái 38px, lề phải 38px, lề trên 64px (cách xa Title), lề dưới 20px
                    crt.offsetMin = new Vector2(38, 20);
                    crt.offsetMax = new Vector2(-38, -64);
                }
            }

            GameFontManager.ApplyToHierarchy(howToPlayPanel);
        }

        public void FormatCreditsPanel()
        {
            if (creditsPanel == null) return;

            // Kích thước bảng và căn giữa màn hình
            var panelRt = creditsPanel.GetComponent<RectTransform>();
            if (panelRt != null)
            {
                panelRt.anchorMin = new Vector2(0.5f, 0.5f);
                panelRt.anchorMax = new Vector2(0.5f, 0.5f);
                panelRt.pivot = new Vector2(0.5f, 0.5f);
                panelRt.anchoredPosition = Vector2.zero;
                panelRt.sizeDelta = new Vector2(700, 450);
            }

            var bgImg = creditsPanel.GetComponent<Image>();
            if (bgImg != null)
            {
                bgImg.color = new Color(0.06f, 0.08f, 0.12f, 0.98f);
            }

            // Nút đóng góc trên bên phải
            if (closeCreditsButton != null)
            {
                var closeRt = closeCreditsButton.GetComponent<RectTransform>();
                if (closeRt != null)
                {
                    closeRt.anchorMin = Vector2.one;
                    closeRt.anchorMax = Vector2.one;
                    closeRt.pivot = Vector2.one;
                    closeRt.anchoredPosition = new Vector2(-16, -16);
                    closeRt.sizeDelta = new Vector2(36, 36);
                }
                var cImg = closeCreditsButton.GetComponent<Image>();
                if (cImg != null) cImg.color = new Color(0.85f, 0.22f, 0.22f, 1f);
            }

            // Tìm Title & Content riêng biệt
            TextMeshProUGUI titleTmp = null;
            TextMeshProUGUI contentTmp = null;

            foreach (var t in creditsPanel.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                if (closeCreditsButton != null && t.transform.IsChildOf(closeCreditsButton.transform)) continue;

                if (t.gameObject.name.Equals("Title", System.StringComparison.OrdinalIgnoreCase))
                {
                    titleTmp = t;
                }
                else if (t.gameObject.name.Equals("Content", System.StringComparison.OrdinalIgnoreCase))
                {
                    contentTmp = t;
                }
            }

            // Fallback nếu không đúng tên
            if (titleTmp == null || contentTmp == null)
            {
                var allTmps = creditsPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
                foreach (var t in allTmps)
                {
                    if (closeCreditsButton != null && t.transform.IsChildOf(closeCreditsButton.transform)) continue;
                    if (titleTmp == null) titleTmp = t;
                    else if (contentTmp == null) contentTmp = t;
                    else
                    {
                        t.gameObject.SetActive(false);
                    }
                }
            }

            // 1. Tiêu đề
            if (titleTmp != null)
            {
                titleTmp.gameObject.SetActive(true);
                titleTmp.text = creditsTitleText;
                titleTmp.fontSize = 20;
                titleTmp.fontStyle = FontStyles.Bold;
                titleTmp.alignment = TextAlignmentOptions.Center;
                titleTmp.color = new Color(1f, 0.85f, 0.25f);
                titleTmp.overflowMode = TextOverflowModes.Ellipsis;

                var trt = titleTmp.GetComponent<RectTransform>();
                if (trt != null)
                {
                    trt.anchorMin = new Vector2(0.5f, 1f);
                    trt.anchorMax = new Vector2(0.5f, 1f);
                    trt.pivot = new Vector2(0.5f, 1f);
                    trt.anchoredPosition = new Vector2(0, -18);
                    trt.sizeDelta = new Vector2(600, 36);
                }
            }

            // 2. Nội dung thông tin dự án
            if (contentTmp != null)
            {
                contentTmp.gameObject.SetActive(true);
                contentTmp.text = creditsContentText;
                contentTmp.fontSize = 15f;
                contentTmp.lineSpacing = 5f;
                contentTmp.alignment = TextAlignmentOptions.Center;
                contentTmp.color = new Color(0.92f, 0.94f, 0.96f);
                contentTmp.enableWordWrapping = true;
                contentTmp.overflowMode = TextOverflowModes.Overflow;

                var crt = contentTmp.GetComponent<RectTransform>();
                if (crt != null)
                {
                    crt.anchorMin = Vector2.zero;
                    crt.anchorMax = Vector2.one;
                    crt.pivot = new Vector2(0.5f, 0.5f);
                    crt.offsetMin = new Vector2(36, 24);
                    crt.offsetMax = new Vector2(-36, -64);
                }
            }

            GameFontManager.ApplyToHierarchy(creditsPanel);
        }

        public void OnOpenSettings()
        {
            Audio.AudioManager.Instance?.PlayCardSelect();
            SettingsUI.Instance?.Open();
        }

        public void OnStartGame()
        {
            if (menuRoot != null) menuRoot.SetActive(false);
            gameObject.SetActive(false);

            // Bắt đầu chơi: hiển thị lại toàn bộ HUD (máu, giáp, vàng, cấp, toa, chế độ đánh)
            if (HUDManager.Instance != null)
            {
                HUDManager.Instance.SetHUDActive(true);
            }

            // Mở bảng chọn vũ khí khởi đầu theo đúng trình tự
            var weaponSelect = WeaponSelectUI.Instance ?? FindObjectOfType<WeaponSelectUI>(true);
            if (weaponSelect != null)
            {
                weaponSelect.gameObject.SetActive(true);
                weaponSelect.Show();
            }
            else
            {
                var wsObj = GameObject.Find("WeaponSelectModal") ?? GameObject.Find("Canvas/WeaponSelectModal");
                if (wsObj != null)
                {
                    wsObj.SetActive(true);
                    var ws = wsObj.GetComponent<WeaponSelectUI>();
                    if (ws != null) ws.Show();
                    else Time.timeScale = 1f;
                }
                else
                {
                    Time.timeScale = 1f;
                }
            }
        }

        private void Update()
        {
            if (menuRoot != null && menuRoot.activeSelf)
            {
                // Nếu đang mở bảng Cài Đặt, Hướng Dẫn hoặc Thông Tin thì không kích hoạt nút Bắt Đầu
                if ((SettingsUI.Instance != null && SettingsUI.Instance.IsOpen) ||
                    (howToPlayPanel != null && howToPlayPanel.activeSelf) ||
                    (creditsPanel != null && creditsPanel.activeSelf))
                {
                    return;
                }

                // Pulsate start button gently
                if (startButton != null)
                {
                    float pulse = 1.0f + Mathf.PingPong(Time.unscaledTime * 1.6f, 0.06f);
                    startButton.transform.localScale = new Vector3(pulse, pulse, 1f);
                }

                // Keyboard hotkeys to start: Space or Enter
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    OnStartGame();
                    return;
                }

                // Direct screen point check on start button ensures clicks never fail even if EventSystem hiccups
                if (Input.GetMouseButtonDown(0) && startButton != null)
                {
                    var rt = startButton.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        if (RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition))
                        {
                            OnStartGame();
                            return;
                        }
                        foreach (RectTransform child in rt)
                        {
                            if (RectTransformUtility.RectangleContainsScreenPoint(child, Input.mousePosition))
                            {
                                OnStartGame();
                                return;
                            }
                        }
                    }
                }
            }
        }
    }
}
