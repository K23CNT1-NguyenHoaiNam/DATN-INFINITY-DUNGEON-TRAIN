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
        public Button creditsButton;

        [Header("Sub-panels")]
        public GameObject howToPlayPanel;
        public Button closeHowToPlayButton;

        public GameObject creditsPanel;
        public Button closeCreditsButton;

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
            if (howToPlayPanel != null) howToPlayPanel.SetActive(false);
            if (creditsPanel != null) creditsPanel.SetActive(false);
            Time.timeScale = 0f;

            // Auto-find buttons if not hooked in Inspector
            if (startButton == null && menuRoot != null)
            {
                foreach (var b in menuRoot.GetComponentsInChildren<Button>(true))
                {
                    if (b != howToPlayButton && b != creditsButton && b != closeHowToPlayButton && b != closeCreditsButton)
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
                    if (howToPlayPanel != null) howToPlayPanel.SetActive(true);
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
                    if (creditsPanel != null) creditsPanel.SetActive(true);
                });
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

            // 1. Decorative Locomotive Crest
            var crestTransform = menuRoot.transform.Find("TrainLobbyCrest");
            if (crestTransform == null)
            {
                var crestGo = new GameObject("TrainLobbyCrest", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                crestGo.transform.SetParent(menuRoot.transform, false);
                var crt = crestGo.GetComponent<RectTransform>();
                crt.anchorMin = new Vector2(0.5f, 0.91f);
                crt.anchorMax = new Vector2(0.5f, 0.91f);
                crt.pivot = new Vector2(0.5f, 0.5f);
                crt.anchoredPosition = Vector2.zero;
                crt.sizeDelta = new Vector2(56, 56);
                var img = crestGo.GetComponent<Image>();
                img.sprite = Resources.Load<Sprite>("Sprites/pickup_item");
                img.color = new Color(1f, 0.85f, 0.3f);
                img.raycastTarget = false;
            }

            // 2. Style Start Button Text
            if (startButton != null)
            {
                var txt = startButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (txt != null)
                {
                    txt.text = "<color=#FFE066><b>BẮT ĐẦU CHƠI</b></color>\n<size=12><color=#A0D8EF>[SPACE / ENTER]</color></size>";
                }
                else
                {
                    var uText = startButton.GetComponentInChildren<Text>(true);
                    if (uText != null) uText.text = "BẮT ĐẦU CHƠI";
                }
            }

            // 3. Style How To Play Button
            if (howToPlayButton != null)
            {
                var txt = howToPlayButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (txt != null) txt.text = "<color=#FFFFFF>HƯỚNG DẪN CHIẾN ĐẤU</color>";
            }

            // 4. Style Credits Button
            if (creditsButton != null)
            {
                var txt = creditsButton.GetComponentInChildren<TextMeshProUGUI>(true);
                if (txt != null) txt.text = "<color=#CCCCCC>THÔNG TIN DỰ ÁN</color>";
            }

            // 5. Populate How To Play Content
            if (howToPlayPanel != null)
            {
                var tmps = howToPlayPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
                foreach (var t in tmps)
                {
                    if (t.gameObject.name.Contains("Content") || t.text.Length > 30)
                    {
                        t.text = "<align=left>" +
                            "<color=#FFE040><b>[1] ĐIỀU KHIỂN & DI CHUYỂN:</b></color>\n" +
                            "• Phím <b>[W, A, S, D]</b> hoặc <b>Phím Mũi Tên</b> để di chuyển anh hùng.\n\n" +
                            "<color=#FF6666><b>[2] TẤN CÔNG & CHIẾN ĐẤU:</b></color>\n" +
                            "• Nhấp <b>[Chuột Trái]</b> hoặc phím <b>[Space]</b> để ra đòn. Cơ chế thông minh tự động khóa mục tiêu gần nhất.\n\n" +
                            "<color=#66CCFF><b>[3] TÚI ĐỒ & TRANG BỊ:</b></color>\n" +
                            "• Nhấn phím <b>[B]</b>, <b>[I]</b> hoặc <b>[Tab]</b> để mở Túi Đồ thời gian thực. Quan sát nhân vật trực quan với đầy đủ vũ khí, mũ giáp, giày, nhẫn và thú cưng!\n\n" +
                            "<color=#FFA500><b>[4] RƯƠNG BÁU & KHẢM RUNE:</b></color>\n" +
                            "• Đến gần Rương Báu và nhấn <b>[F]</b> để nhận trang bị quý hiếm. Kéo thả Rune vào vũ khí để kích hoạt thuộc tính hủy diệt!\n\n" +
                            "<color=#70E090><b>[5] TIẾN LÊN TOA KẾ TIẾP:</b></color>\n" +
                            "• Tiêu diệt toàn bộ quái vật và Boss toa để mở khóa cửa toa tiếp theo trên Hành Trình Vô Tận!" +
                            "</align>";
                        break;
                    }
                }
            }

            // 6. Populate Credits Content
            if (creditsPanel != null)
            {
                var tmps = creditsPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
                foreach (var t in tmps)
                {
                    if (t.gameObject.name.Contains("Content") || t.text.Length > 20)
                    {
                        t.text = "<align=center>" +
                            "<color=#FFCC00><b>ĐỒ ÁN TỐT NGHIỆP</b></color>\n" +
                            "<size=22><color=#66CCFF><b>INFINITY DUNGEON TRAIN</b></color></size>\n\n" +
                            "<color=#E0E0E0>Hệ thống Train Dungeon Crawler Roguelike thời gian thực.\n" +
                            "Lấy cảm hứng từ Soul Knight, Archero & Minecraft Dungeons.\n" +
                            "Tích hợp Paper Doll trực quan, hệ thống độ bền và tiến trình vô hạn.</color>\n\n" +
                            "<size=12><color=#AAAAAA>© 2026 DATN Development Team</color></size>" +
                            "</align>";
                        break;
                    }
                }
            }

            GameFontManager.ApplyToHierarchy(gameObject);
        }

        public void OnStartGame()
        {
            if (menuRoot != null) menuRoot.SetActive(false);
            gameObject.SetActive(false);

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
