using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.UI
{
    public class PauseUI : MonoBehaviour
    {
        private static PauseUI _instance;
        public static PauseUI Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<PauseUI>(true);
                    if (_instance == null)
                    {
                        var canvas = FindObjectOfType<Canvas>();
                        if (canvas != null)
                        {
                            var pauseObj = new GameObject("PauseModal");
                            pauseObj.transform.SetParent(canvas.transform, false);
                            _instance = pauseObj.AddComponent<PauseUI>();
                            _instance.BuildUI();
                        }
                    }
                }
                return _instance;
            }
            private set => _instance = value;
        }

        public GameObject modalRoot;
        public Button resumeButton;
        public Button settingsButton;
        public Button restartButton;
        public Button mainMenuButton;
        public Button closeButton;
        public TextMeshProUGUI titleText;

        [Header("Volume Controls")]
        public Slider volumeSlider;
        public Button speakerButton;
        public TextMeshProUGUI speakerIconText;
        public TextMeshProUGUI volumePercentText;
        private RectTransform _volumeSliderRt;
        private float _lastNonZeroVolume = 1.0f;
        private Image _speakerIconImg;
        private void SetSpeakerIcon(string n) { if (_speakerIconImg != null) _speakerIconImg.sprite = Core.PixelArtIconRegistry.GetUIIcon(n); }

        private bool _isPaused = false;
        public bool IsPaused => _isPaused;
        public bool IsOpen => _isPaused;

        private void Awake()
        {
            _instance = this;
            if (modalRoot == null) BuildUI();
            if (modalRoot != null) modalRoot.SetActive(false);
        }

        private void Update()
        {
            // Nếu bảng Cài Đặt, Lò Rèn hoặc Thương Nhân đang mở (hoặc vừa đóng trong cùng khung hình), không mở Pause
            if (SettingsUI.Instance != null && SettingsUI.Instance.IsOpen)
            {
                return;
            }
            if (DwarfForgeUI.IsAnyOpen || DwarfForgeUI.WasClosedThisFrame)
            {
                return;
            }
            if (MerchantShopUI.IsAnyOpen || MerchantShopUI.WasClosedThisFrame)
            {
                return;
            }

            if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
            {
                // If inventory is open, close inventory instead of pausing
                if (InventoryUI.Instance != null && InventoryUI.Instance.IsOpen)
                {
                    InventoryUI.Instance.SetInventoryOpen(false);
                    return;
                }

                // If weapon select, level up, or main menu is active, let them handle input
                if (WeaponSelectUI.Instance != null && WeaponSelectUI.Instance.IsOpen)
                {
                    return;
                }
                if (LevelUpUI.Instance != null && LevelUpUI.Instance.IsOpen)
                {
                    return;
                }
                if (MainMenuUI.Instance != null && MainMenuUI.Instance.IsOpen)
                {
                    return;
                }

                TogglePause();
                return;
            }

            if (_isPaused)
            {
                // Space / Return to resume immediately
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    Resume();
                    return;
                }

                // Xử lý kéo thanh trượt âm lượng trực tiếp khi đang tạm dừng
                if (Input.GetMouseButton(0) && _volumeSliderRt != null && volumeSlider != null)
                {
                    if (RectTransformUtility.ScreenPointToLocalPointInRectangle(_volumeSliderRt, Input.mousePosition, null, out Vector2 localPt))
                    {
                        float w = _volumeSliderRt.rect.width;
                        if (w > 0f && localPt.x >= -w * 0.5f - 12f && localPt.x <= w * 0.5f + 12f &&
                            localPt.y >= -20f && localPt.y <= 20f)
                        {
                            float normalized = Mathf.Clamp01((localPt.x + w * 0.5f) / w);
                            volumeSlider.value = normalized;
                        }
                    }
                }

                // Direct screen point check: guarantees 100% click reliability even if EventSystem has issues
                if (Input.GetMouseButtonDown(0))
                {
                    if (CheckHit(speakerButton))
                    {
                        ToggleMute();
                        return;
                    }
                    if (CheckHit(closeButton))
                    {
                        Resume();
                        return;
                    }
                    if (CheckHit(resumeButton))
                    {
                        Resume();
                        return;
                    }
                    if (CheckHit(settingsButton))
                    {
                        OpenSettings();
                        return;
                    }
                    if (CheckHit(restartButton))
                    {
                        Restart();
                        return;
                    }
                    if (CheckHit(mainMenuButton))
                    {
                        ReturnToMainMenu();
                        return;
                    }
                }
            }
        }

        private bool CheckHit(Button btn)
        {
            if (btn == null || !btn.gameObject.activeInHierarchy) return false;
            var rt = btn.GetComponent<RectTransform>();
            if (rt == null) return false;
            if (RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition)) return true;
            foreach (RectTransform child in rt)
            {
                if (RectTransformUtility.RectangleContainsScreenPoint(child, Input.mousePosition)) return true;
            }
            return false;
        }

        public void TogglePause()
        {
            SetPaused(!_isPaused);
        }

        private GameObject _upgradesContainer;
        private ScrollRect _upgradesScrollRect;
        private TextMeshProUGUI _statsSummaryText;

        public void SetPaused(bool pause)
        {
            _isPaused = pause;
            if (modalRoot == null) BuildUI();

            if (modalRoot != null)
            {
                modalRoot.SetActive(_isPaused);
                if (_isPaused)
                {
                    modalRoot.transform.SetAsLastSibling();
                    RefreshUpgradesList();

                    // Đồng bộ thanh âm lượng với mức âm lượng hiện tại
                    float currentVol = AudioListener.volume;
                    if (volumeSlider != null)
                    {
                        volumeSlider.value = currentVol;
                        OnVolumeChanged(currentVol);
                    }

                    foreach (var txt in modalRoot.GetComponentsInChildren<TextMeshProUGUI>(true))
                    {
                        txt.raycastTarget = false;
                    }
                    GameFontManager.ApplyToHierarchy(modalRoot);
                }
            }

            Time.timeScale = _isPaused ? 0f : 1f;
        }

        public void Resume()
        {
            SetPaused(false);
        }

        public void OpenSettings()
        {
            AudioManager.Instance?.PlayCardSelect();
            SettingsUI.Instance?.Open(() =>
            {
                // Đồng bộ lại thanh âm lượng của PauseUI khi đóng SettingsUI
                float currentVol = AudioListener.volume;
                if (volumeSlider != null)
                {
                    volumeSlider.SetValueWithoutNotify(currentVol);
                    OnVolumeChanged(currentVol);
                }
            });
        }

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }

        public void ReturnToMainMenu()
        {
            Time.timeScale = 1f;
            SetPaused(false);
            if (MainMenuUI.Instance != null)
            {
                MainMenuUI.Instance.ShowMenu();
            }
            else
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }

        private void ToggleMute()
        {
            if (volumeSlider != null)
            {
                if (volumeSlider.value > 0.01f)
                {
                    _lastNonZeroVolume = volumeSlider.value;
                    volumeSlider.value = 0f;
                }
                else
                {
                    volumeSlider.value = Mathf.Max(0.25f, _lastNonZeroVolume);
                }
            }
        }

        private void OnVolumeChanged(float val)
        {
            AudioManager.Instance?.SetMasterVolume(val);
            AudioListener.volume = val;

            if (volumePercentText != null)
            {
                volumePercentText.text = $"{Mathf.RoundToInt(val * 100f)}%";
            }

            if (speakerIconText != null)
            {
                if (val <= 0.001f)
                    SetSpeakerIcon("speaker_mute");
                else if (val < 0.5f)
                    SetSpeakerIcon("speaker_low");
                else
                    SetSpeakerIcon("speaker_high");
            }
        }

        public void BuildUI()
        {
            if (modalRoot != null) return;

            modalRoot = new GameObject("PauseRoot", typeof(RectTransform));
            modalRoot.transform.SetParent(transform, false);
            var rt = modalRoot.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.sizeDelta = Vector2.zero;
            rt.anchoredPosition = Vector2.zero;

            // Background overlay
            var bgImg = modalRoot.AddComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0.82f);

            // Container Box lớn chứa 2 cột: Cột Trái điều khiển & Cột Phải danh sách Thần kỹ
            var box = new GameObject("Box", typeof(RectTransform));
            box.transform.SetParent(modalRoot.transform, false);
            var boxRt = box.GetComponent<RectTransform>();
            boxRt.sizeDelta = new Vector2(820, 530);
            boxRt.anchoredPosition = Vector2.zero;
            var boxImg = box.AddComponent<Image>();
            boxImg.color = new Color(0.08f, 0.11f, 0.16f, 0.99f);
            var boxOut = box.AddComponent<Outline>();
            boxOut.effectColor = new Color(0.32f, 0.45f, 0.65f, 0.95f);
            boxOut.effectDistance = new Vector2(3f, -3f);
            var innerGo = new GameObject("InnerFrame", typeof(RectTransform), typeof(Image), typeof(Outline));
            innerGo.transform.SetParent(box.transform, false);
            var innerRt = innerGo.GetComponent<RectTransform>();
            innerRt.anchorMin = Vector2.zero; innerRt.anchorMax = Vector2.one;
            innerRt.offsetMin = new Vector2(8f, 8f); innerRt.offsetMax = new Vector2(-8f, -8f);
            var innerImg = innerGo.GetComponent<Image>();
            innerImg.color = new Color(0.05f, 0.07f, 0.11f, 0.95f); innerImg.raycastTarget = false;
            var innerOut = innerGo.GetComponent<Outline>();
            innerOut.effectColor = new Color(0.18f, 0.24f, 0.34f, 1f); innerOut.effectDistance = new Vector2(2f, -2f);
            // Crimson ribbon banner
            var ribbon = new GameObject("RibbonBanner", typeof(RectTransform), typeof(Image), typeof(Outline));
            ribbon.transform.SetParent(box.transform, false);
            var rbRt = ribbon.GetComponent<RectTransform>();
            rbRt.anchorMin = rbRt.anchorMax = new Vector2(0.5f, 1f);
            rbRt.pivot = new Vector2(0.5f, 0.5f);
            rbRt.anchoredPosition = new Vector2(0f, -4f);
            rbRt.sizeDelta = new Vector2(330f, 44f);
            ribbon.GetComponent<Image>().color = new Color(0.62f, 0.12f, 0.16f, 1f);
            ribbon.GetComponent<Image>().raycastTarget = false;
            var rbOut = ribbon.GetComponent<Outline>();
            rbOut.effectColor = new Color(0.07f, 0.09f, 0.14f, 1f); rbOut.effectDistance = new Vector2(2f, -2f);
            var rbText = new GameObject("RibbonText", typeof(RectTransform), typeof(TextMeshProUGUI));
            rbText.transform.SetParent(ribbon.transform, false);
            var rbtRt = rbText.GetComponent<RectTransform>();
            rbtRt.anchorMin = Vector2.zero; rbtRt.anchorMax = Vector2.one; rbtRt.sizeDelta = Vector2.zero;
            var rbTmp = rbText.GetComponent<TextMeshProUGUI>();
            rbTmp.text = "TẠM DỪNG"; rbTmp.fontSize = 24f; rbTmp.fontStyle = FontStyles.Bold;
            rbTmp.alignment = TextAlignmentOptions.Center; rbTmp.color = Color.white; rbTmp.raycastTarget = false;

            // Viền ngoài sang trọng
            var borderObj = new GameObject("Border", typeof(RectTransform), typeof(Image));
            borderObj.transform.SetParent(box.transform, false);
            var bRt = borderObj.GetComponent<RectTransform>();
            bRt.anchorMin = Vector2.zero;
            bRt.anchorMax = Vector2.one;
            bRt.sizeDelta = Vector2.zero;
            var bImg = borderObj.GetComponent<Image>();
            bImg.color = new Color(0f, 0f, 0f, 0f);
            bImg.raycastTarget = false;

            // Nut dong [X] pixel (tiep tuc game)
            var closeGo = new GameObject("BtnCloseX", typeof(RectTransform), typeof(Image), typeof(Button), typeof(Outline));
            closeGo.transform.SetParent(box.transform, false);
            var clRt = closeGo.GetComponent<RectTransform>();
            clRt.anchorMin = clRt.anchorMax = new Vector2(1f, 1f);
            clRt.pivot = new Vector2(1f, 1f);
            clRt.anchoredPosition = new Vector2(-10f, -10f);
            clRt.sizeDelta = new Vector2(34f, 34f);
            closeGo.GetComponent<Image>().color = new Color(0.85f, 0.18f, 0.22f, 1f);
            closeGo.GetComponent<Outline>().effectColor = new Color(0.07f, 0.09f, 0.14f, 1f);
            closeGo.GetComponent<Outline>().effectDistance = new Vector2(2f, -2f);
            closeGo.GetComponent<Button>().onClick.AddListener(Resume);
            var clIcon = new GameObject("X", typeof(RectTransform), typeof(Image));
            clIcon.transform.SetParent(closeGo.transform, false);
            clIcon.GetComponent<RectTransform>().sizeDelta = new Vector2(26f, 26f);
            clIcon.GetComponent<Image>().sprite = Core.PixelArtIconRegistry.GetUIIcon("close_x");
            clIcon.GetComponent<Image>().raycastTarget = false;
            closeButton = closeGo.GetComponent<Button>();
            // =========================================================================
            // CỘT TRÁI: ĐIỀU KHIỂN & THÔNG SỐ (X: -250, Width: 280)
            // =========================================================================
            var leftCol = new GameObject("LeftColumn", typeof(RectTransform));
            leftCol.transform.SetParent(box.transform, false);
            var lRt = leftCol.GetComponent<RectTransform>();
            lRt.anchoredPosition = new Vector2(-250f, 0f);
            lRt.sizeDelta = new Vector2(280f, 490f);

            // Title
            var titleObj = new GameObject("Title", typeof(RectTransform));
            titleObj.transform.SetParent(leftCol.transform, false);
            var titleRt = titleObj.GetComponent<RectTransform>();
            titleRt.anchoredPosition = new Vector2(0, 212f);
            titleRt.sizeDelta = new Vector2(280, 45);
            titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "";
            titleText.fontSize = UIFontConfig.PAUSE_TITLE_FONT_SIZE;
            titleText.fontStyle = FontStyles.Bold;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = new Color(1f, 0.85f, 0.2f);
            titleText.raycastTarget = false;

            // Subtitle
            var subObj = new GameObject("Subtitle", typeof(RectTransform));
            subObj.transform.SetParent(leftCol.transform, false);
            var subRt = subObj.GetComponent<RectTransform>();
            subRt.anchoredPosition = new Vector2(0, 178f);
            subRt.sizeDelta = new Vector2(280, 25);
            var subText = subObj.AddComponent<TextMeshProUGUI>();
            subText.text = "Bấm [ESC] / [Space] để tiếp tục";
            subText.fontSize = 13f;
            subText.alignment = TextAlignmentOptions.Center;
            subText.color = new Color(0.7f, 0.75f, 0.85f);
            subText.raycastTarget = false;

            // Stats summary card
            var statsBox = new GameObject("StatsBox", typeof(RectTransform), typeof(Image));
            statsBox.transform.SetParent(leftCol.transform, false);
            var sRt = statsBox.GetComponent<RectTransform>();
            sRt.anchoredPosition = new Vector2(0, 98f);
            sRt.sizeDelta = new Vector2(260, 134);
            var sImg = statsBox.GetComponent<Image>();
            sImg.color = new Color(0.04f, 0.06f, 0.09f, 0.85f);

            var sTextObj = new GameObject("StatsText", typeof(RectTransform));
            sTextObj.transform.SetParent(statsBox.transform, false);
            var stRt = sTextObj.GetComponent<RectTransform>();
            stRt.anchorMin = Vector2.zero;
            stRt.anchorMax = Vector2.one;
            stRt.sizeDelta = new Vector2(-20, -14);
            _statsSummaryText = sTextObj.AddComponent<TextMeshProUGUI>();
            _statsSummaryText.fontSize = 12f;
            _statsSummaryText.lineSpacing = 2f;
            _statsSummaryText.alignment = TextAlignmentOptions.TopLeft;
            _statsSummaryText.color = new Color(0.9f, 0.95f, 1f);
            _statsSummaryText.raycastTarget = false;

            // =========================================================================
            // THANH ÂM LƯỢNG KÈM BIỂU TƯỢNG LOA & THƯỚC CĂN CHỈNH
            // =========================================================================
            var volumeBox = new GameObject("VolumeBox", typeof(RectTransform), typeof(Image));
            volumeBox.transform.SetParent(leftCol.transform, false);
            var vRt = volumeBox.GetComponent<RectTransform>();
            vRt.anchoredPosition = new Vector2(0, 8f);
            vRt.sizeDelta = new Vector2(260, 38);
            var vImg = volumeBox.GetComponent<Image>();
            vImg.color = new Color(0.08f, 0.12f, 0.18f, 0.95f);

            // Nút bấm biểu tượng Loa (Click để bật/tắt tiếng - Mute/Unmute)
            var spkBtnObj = new GameObject("SpeakerBtn", typeof(RectTransform), typeof(Image), typeof(Button));
            spkBtnObj.transform.SetParent(volumeBox.transform, false);
            var spkRt = spkBtnObj.GetComponent<RectTransform>();
            spkRt.sizeDelta = new Vector2(32, 32);
            spkRt.anchoredPosition = new Vector2(-104f, 0f);
            var spkImg = spkBtnObj.GetComponent<Image>();
            spkImg.color = new Color(0.15f, 0.22f, 0.32f, 0.9f);
            spkImg.raycastTarget = true;
            speakerButton = spkBtnObj.GetComponent<Button>();
            speakerButton.onClick.AddListener(ToggleMute);

            var spkTextObj = new GameObject("SpeakerIcon", typeof(RectTransform));
            spkTextObj.transform.SetParent(spkBtnObj.transform, false);
            var spkTextRt = spkTextObj.GetComponent<RectTransform>();
            spkTextRt.sizeDelta = spkRt.sizeDelta;
            speakerIconText = spkTextObj.AddComponent<TextMeshProUGUI>();
            speakerIconText.text = "";
            var spkImgGo = new GameObject("SpeakerPixelIcon", typeof(RectTransform), typeof(Image));
            spkImgGo.transform.SetParent(spkBtnObj.transform, false);
            var spkImgRt = spkImgGo.GetComponent<RectTransform>();
            spkImgRt.sizeDelta = new Vector2(26, 26);
            _speakerIconImg = spkImgGo.GetComponent<Image>();
            _speakerIconImg.raycastTarget = false;
            _speakerIconImg.sprite = Core.PixelArtIconRegistry.GetUIIcon("speaker_high");
            speakerIconText.fontSize = 17f;
            speakerIconText.alignment = TextAlignmentOptions.Center;
            speakerIconText.raycastTarget = false;

            // Slider thước trượt căn chỉnh âm lượng
            var sliderObj = new GameObject("VolumeSlider", typeof(RectTransform), typeof(Slider));
            sliderObj.transform.SetParent(volumeBox.transform, false);
            _volumeSliderRt = sliderObj.GetComponent<RectTransform>();
            _volumeSliderRt.sizeDelta = new Vector2(130, 20);
            _volumeSliderRt.anchoredPosition = new Vector2(-6f, 0f);
            volumeSlider = sliderObj.GetComponent<Slider>();
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.value = AudioListener.volume > 0.001f ? AudioListener.volume : 1f;

            // Background track
            var bgTrack = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bgTrack.transform.SetParent(sliderObj.transform, false);
            var bgTrackRt = bgTrack.GetComponent<RectTransform>();
            bgTrackRt.anchorMin = new Vector2(0f, 0.35f);
            bgTrackRt.anchorMax = new Vector2(1f, 0.65f);
            bgTrackRt.sizeDelta = Vector2.zero;
            var bgTrackImg = bgTrack.GetComponent<Image>();
            bgTrackImg.color = new Color(0.22f, 0.28f, 0.38f, 1f);

            // Fill Area
            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderObj.transform, false);
            var fillAreaRt = fillArea.GetComponent<RectTransform>();
            fillAreaRt.anchorMin = new Vector2(0f, 0.35f);
            fillAreaRt.anchorMax = new Vector2(1f, 0.65f);
            fillAreaRt.sizeDelta = Vector2.zero;

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fillRt = fill.GetComponent<RectTransform>();
            fillRt.sizeDelta = Vector2.zero;
            var fillImg = fill.GetComponent<Image>();
            fillImg.color = new Color(0.22f, 0.74f, 0.97f, 1f); // #38BDF8
            volumeSlider.fillRect = fillRt;

            // Handle Slide Area
            var handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(sliderObj.transform, false);
            var handleAreaRt = handleArea.GetComponent<RectTransform>();
            handleAreaRt.anchorMin = new Vector2(0f, 0f);
            handleAreaRt.anchorMax = new Vector2(1f, 1f);
            handleAreaRt.sizeDelta = Vector2.zero;

            var handle = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handle.transform.SetParent(handleArea.transform, false);
            var handleRt = handle.GetComponent<RectTransform>();
            handleRt.sizeDelta = new Vector2(14, 18);
            var handleImg = handle.GetComponent<Image>();
            handleImg.color = Color.white;
            volumeSlider.handleRect = handleRt;
            volumeSlider.targetGraphic = handleImg;
            volumeSlider.direction = Slider.Direction.LeftToRight;
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);

            // Số phần trăm âm lượng hiển thị bên phải
            var pctTextObj = new GameObject("VolumePercent", typeof(RectTransform));
            pctTextObj.transform.SetParent(volumeBox.transform, false);
            var pctRt = pctTextObj.GetComponent<RectTransform>();
            pctRt.sizeDelta = new Vector2(44, 24);
            pctRt.anchoredPosition = new Vector2(96f, 0f);
            volumePercentText = pctTextObj.AddComponent<TextMeshProUGUI>();
            volumePercentText.fontSize = 12f;
            volumePercentText.fontStyle = FontStyles.Bold;
            volumePercentText.alignment = TextAlignmentOptions.Center;
            volumePercentText.color = new Color(0.85f, 0.92f, 1f);
            volumePercentText.text = $"{Mathf.RoundToInt(volumeSlider.value * 100f)}%";
            volumePercentText.raycastTarget = false;

            // Resume Button
            var resumeObj = new GameObject("BtnResume", typeof(RectTransform), typeof(Image), typeof(Button));
            resumeObj.transform.SetParent(leftCol.transform, false);
            var resRt = resumeObj.GetComponent<RectTransform>();
            resRt.sizeDelta = new Vector2(250, 36);
            resRt.anchoredPosition = new Vector2(0, -38f);
            var resImg = resumeObj.GetComponent<Image>();
            resImg.color = new Color(0.12f, 0.58f, 0.32f);
            resImg.raycastTarget = true;
            resumeButton = resumeObj.GetComponent<Button>();
            resumeButton.onClick.AddListener(Resume);

            var resTextObj = new GameObject("Label", typeof(RectTransform));
            resTextObj.transform.SetParent(resumeObj.transform, false);
            var resTextRt = resTextObj.GetComponent<RectTransform>();
            resTextRt.sizeDelta = resRt.sizeDelta;
            var resText = resTextObj.AddComponent<TextMeshProUGUI>();
            resText.text = "TIẾP TỤC (RESUME)";
            resText.fontSize = 15f;
            resText.fontStyle = FontStyles.Bold;
            resText.alignment = TextAlignmentOptions.Center;
            resText.color = Color.white;
            resText.raycastTarget = false;

            // Settings Button
            var settingsObj = new GameObject("BtnSettings", typeof(RectTransform), typeof(Image), typeof(Button));
            settingsObj.transform.SetParent(leftCol.transform, false);
            var setRt = settingsObj.GetComponent<RectTransform>();
            setRt.sizeDelta = new Vector2(250, 36);
            setRt.anchoredPosition = new Vector2(0, -82f);
            var setImg = settingsObj.GetComponent<Image>();
            setImg.color = new Color(0.16f, 0.36f, 0.58f);
            setImg.raycastTarget = true;
            settingsButton = settingsObj.GetComponent<Button>();
            settingsButton.onClick.AddListener(OpenSettings);

            var setTextObj = new GameObject("Label", typeof(RectTransform));
            setTextObj.transform.SetParent(settingsObj.transform, false);
            var setTextRt = setTextObj.GetComponent<RectTransform>();
            setTextRt.sizeDelta = setRt.sizeDelta;
            var setText = setTextObj.AddComponent<TextMeshProUGUI>();
            setText.text = "CÀI ĐẶT (SETTINGS)";
            setText.fontSize = 15f;
            setText.fontStyle = FontStyles.Bold;
            setText.alignment = TextAlignmentOptions.Center;
            setText.color = Color.white;
            setText.raycastTarget = false;

            // Restart Button
            var restartObj = new GameObject("BtnRestart", typeof(RectTransform), typeof(Image), typeof(Button));
            restartObj.transform.SetParent(leftCol.transform, false);
            var rstRt = restartObj.GetComponent<RectTransform>();
            rstRt.sizeDelta = new Vector2(250, 36);
            rstRt.anchoredPosition = new Vector2(0, -126f);
            var rstImg = restartObj.GetComponent<Image>();
            rstImg.color = new Color(0.65f, 0.22f, 0.22f);
            rstImg.raycastTarget = true;
            restartButton = restartObj.GetComponent<Button>();
            restartButton.onClick.AddListener(Restart);

            var rstTextObj = new GameObject("Label", typeof(RectTransform));
            rstTextObj.transform.SetParent(restartObj.transform, false);
            var rstTextRt = rstTextObj.GetComponent<RectTransform>();
            rstTextRt.sizeDelta = rstRt.sizeDelta;
            var rstText = rstTextObj.AddComponent<TextMeshProUGUI>();
            rstText.text = "CHƠI LẠI (RESTART)";
            rstText.fontSize = 15f;
            rstText.fontStyle = FontStyles.Bold;
            rstText.alignment = TextAlignmentOptions.Center;
            rstText.color = Color.white;
            rstText.raycastTarget = false;

            // Main Menu Button
            var mainMenuObj = new GameObject("BtnMainMenu", typeof(RectTransform), typeof(Image), typeof(Button));
            mainMenuObj.transform.SetParent(leftCol.transform, false);
            var mmRt = mainMenuObj.GetComponent<RectTransform>();
            mmRt.sizeDelta = new Vector2(250, 36);
            mmRt.anchoredPosition = new Vector2(0, -170f);
            var mmImg = mainMenuObj.GetComponent<Image>();
            mmImg.color = new Color(0.30f, 0.38f, 0.48f);
            mmImg.raycastTarget = true;
            mainMenuButton = mainMenuObj.GetComponent<Button>();
            mainMenuButton.onClick.AddListener(ReturnToMainMenu);

            var mmTextObj = new GameObject("Label", typeof(RectTransform));
            mmTextObj.transform.SetParent(mainMenuObj.transform, false);
            var mmTextRt = mmTextObj.GetComponent<RectTransform>();
            mmTextRt.sizeDelta = mmRt.sizeDelta;
            var mmText = mmTextObj.AddComponent<TextMeshProUGUI>();
            mmText.text = "MENU CHÍNH (MAIN MENU)";
            mmText.fontSize = 13.5f;
            mmText.enableWordWrapping = false;
            mmText.fontStyle = FontStyles.Bold;
            mmText.alignment = TextAlignmentOptions.Center;
            mmText.color = Color.white;
            mmText.raycastTarget = false;

            // =========================================================================
            // CỘT PHẢI: DANH SÁCH THẺ NÂNG CẤP ĐÃ CHỌN (X: 130, Width: 490)
            // =========================================================================
            var rightCol = new GameObject("RightColumn", typeof(RectTransform));
            rightCol.transform.SetParent(box.transform, false);
            var rRt = rightCol.GetComponent<RectTransform>();
            rRt.anchoredPosition = new Vector2(145f, 0f);
            rRt.sizeDelta = new Vector2(490f, 460f);

            var upHeaderObj = new GameObject("UpgradesHeader", typeof(RectTransform));
            upHeaderObj.transform.SetParent(rightCol.transform, false);
            var uhRt = upHeaderObj.GetComponent<RectTransform>();
            uhRt.anchoredPosition = new Vector2(0, 205f);
            uhRt.sizeDelta = new Vector2(480, 35);
            var uhText = upHeaderObj.AddComponent<TextMeshProUGUI>();
            uhText.text = "THẦN KỸ ĐÃ NÂNG CẤP TRONG RUN NÀY";
            uhText.fontSize = 16f;
            uhText.fontStyle = FontStyles.Bold;
            uhText.alignment = TextAlignmentOptions.Center;
            uhText.color = new Color(0.4f, 0.9f, 1f);
            uhText.raycastTarget = false;

            // Khung chứa Scroll / List nâng cấp với ScrollRect và thanh cuộn lướt xuống bên phải
            var scrollRoot = new GameObject("UpgradesScrollArea", typeof(RectTransform), typeof(Image), typeof(ScrollRect));
            scrollRoot.transform.SetParent(rightCol.transform, false);
            var scrRt = scrollRoot.GetComponent<RectTransform>();
            scrRt.anchoredPosition = new Vector2(0, -10f);
            scrRt.sizeDelta = new Vector2(480, 380);
            var scrImg = scrollRoot.GetComponent<Image>();
            scrImg.color = new Color(0.04f, 0.06f, 0.08f, 0.95f);

            _upgradesScrollRect = scrollRoot.GetComponent<ScrollRect>();
            _upgradesScrollRect.horizontal = false;
            _upgradesScrollRect.vertical = true;
            _upgradesScrollRect.movementType = ScrollRect.MovementType.Clamped;
            _upgradesScrollRect.scrollSensitivity = 28f;

            // Viewport
            var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(Image), typeof(Mask));
            viewportGo.transform.SetParent(scrollRoot.transform, false);
            var vpRt = viewportGo.GetComponent<RectTransform>();
            vpRt.anchorMin = Vector2.zero;
            vpRt.anchorMax = Vector2.one;
            vpRt.offsetMin = Vector2.zero;
            vpRt.offsetMax = new Vector2(-16f, 0f); // chừa chỗ cho thanh cuộn bên phải
            var vpImg = viewportGo.GetComponent<Image>();
            vpImg.color = Color.white;
            var vpMask = viewportGo.GetComponent<Mask>();
            vpMask.showMaskGraphic = false;
            _upgradesScrollRect.viewport = vpRt;

            // Container chứa các hàng thẻ nâng cấp
            _upgradesContainer = new GameObject("UpgradesContainer", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
            _upgradesContainer.transform.SetParent(viewportGo.transform, false);
            var cRt = _upgradesContainer.GetComponent<RectTransform>();
            cRt.anchorMin = new Vector2(0, 1);
            cRt.anchorMax = new Vector2(1, 1);
            cRt.pivot = new Vector2(0.5f, 1);
            cRt.anchoredPosition = Vector2.zero;
            cRt.sizeDelta = new Vector2(0, 0);
            _upgradesScrollRect.content = cRt;

            var vlg = _upgradesContainer.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(6, 6, 8, 8);
            vlg.spacing = 8f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            var csf = _upgradesContainer.GetComponent<ContentSizeFitter>();
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Thanh cuộn lướt xuống bên phải (Vertical Scrollbar)
            var scrollbarGo = new GameObject("ScrollbarVertical", typeof(RectTransform), typeof(Image), typeof(Scrollbar));
            scrollbarGo.transform.SetParent(scrollRoot.transform, false);
            var sbRt = scrollbarGo.GetComponent<RectTransform>();
            sbRt.anchorMin = new Vector2(1f, 0f);
            sbRt.anchorMax = new Vector2(1f, 1f);
            sbRt.pivot = new Vector2(1f, 0.5f);
            sbRt.anchoredPosition = new Vector2(-2f, 0f);
            sbRt.sizeDelta = new Vector2(10f, -8f);

            var sbBgImg = scrollbarGo.GetComponent<Image>();
            sbBgImg.color = new Color(0.10f, 0.15f, 0.22f, 0.85f);

            var slidingAreaGo = new GameObject("SlidingArea", typeof(RectTransform));
            slidingAreaGo.transform.SetParent(scrollbarGo.transform, false);
            var saRt = slidingAreaGo.GetComponent<RectTransform>();
            saRt.anchorMin = Vector2.zero;
            saRt.anchorMax = Vector2.one;
            saRt.sizeDelta = Vector2.zero;

            var handleGo = new GameObject("Handle", typeof(RectTransform), typeof(Image));
            handleGo.transform.SetParent(slidingAreaGo.transform, false);
            var sbHandleRt = handleGo.GetComponent<RectTransform>();
            sbHandleRt.sizeDelta = Vector2.zero;
            var sbHandleImg = handleGo.GetComponent<Image>();
            sbHandleImg.color = new Color(0.35f, 0.65f, 0.95f, 0.90f);

            var scrollbar = scrollbarGo.GetComponent<Scrollbar>();
            scrollbar.targetGraphic = sbHandleImg;
            scrollbar.handleRect = sbHandleRt;
            scrollbar.direction = Scrollbar.Direction.BottomToTop;

            _upgradesScrollRect.verticalScrollbar = scrollbar;
            _upgradesScrollRect.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.Permanent;

            modalRoot.SetActive(false);
        }

        private void RefreshUpgradesList()
        {
            if (_upgradesContainer == null) return;

            // Dọn dẹp danh sách cũ
            for (int i = _upgradesContainer.transform.childCount - 1; i >= 0; i--)
            {
                Destroy(_upgradesContainer.transform.GetChild(i).gameObject);
            }

            var player = Entities.PlayerController2D.Instance;
            var run = player != null ? player.Run : null;

            // Cập nhật tóm tắt thông số
            if (_statsSummaryText != null && run != null)
            {
                int carriage = Dungeon.CarriageManager.Instance != null ? Dungeon.CarriageManager.Instance.currentCarriage : 1;
                int wave = Dungeon.CarriageManager.Instance != null ? Dungeon.CarriageManager.Instance.currentWave : 1;
                string wName = run.equippedWeapon != null ? Data.Instances.InventoryItemInstance.StripNote(Data.Instances.InventoryItemInstance.StripRarityTags(run.equippedWeapon.weaponName)) : "Chưa trang bị";

                _statsSummaryText.text =
                    $"<b>Toa tàu:</b> Toa {carriage} (Đợt {wave})\n" +
                    $"<b>Cấp độ:</b> Cấp {run.level} ({run.xp}/{run.xpToNextLevel} XP)\n" +
                    $"<b>Máu:</b> <color=#EF4444>{(int)run.playerStats.currentHp}/{run.playerStats.maxHp}</color>\n" +
                    $"<b>Giáp:</b> <color=#38BDF8>{(int)run.playerStats.currentArmor}/{run.playerStats.maxArmor}</color>\n" +
                    $"<b>Tiền vàng:</b> <color=#FBBF24>{run.gold} Vàng</color>\n" +
                    $"<b>Vũ khí:</b> <color=#34D399>{wName}</color>";
            }

            if (run == null || run.activeUpgrades.Count == 0)
            {
                var emptyObj = new GameObject("EmptyNotice", typeof(RectTransform));
                emptyObj.transform.SetParent(_upgradesContainer.transform, false);
                var emptyRt = emptyObj.GetComponent<RectTransform>();
                emptyRt.sizeDelta = new Vector2(446, 60);
                var emptyTmp = emptyObj.AddComponent<TextMeshProUGUI>();
                emptyTmp.text = "<color=#94A3B8>Chưa có thẻ nâng cấp nào.\nHãy tiêu diệt quái vật để lên cấp và nhận Thần kỹ!</color>";
                emptyTmp.fontSize = 14f;
                emptyTmp.alignment = TextAlignmentOptions.Center;
                emptyTmp.raycastTarget = false;
                return;
            }

            // Hiển thị từng thẻ nâng cấp với icon, tên, cấp độ và mô tả
            foreach (var kvp in run.activeUpgrades)
            {
                string id = kvp.Key;
                int stacks = kvp.Value;
                var def = Data.Database.UpgradeDatabase.GetUpgrade(id);
                if (def == null) continue;

                var item = def.Value;

                var cardObj = new GameObject($"Upgrade_{id}", typeof(RectTransform), typeof(Image));
                cardObj.transform.SetParent(_upgradesContainer.transform, false);
                var cardRt = cardObj.GetComponent<RectTransform>();
                cardRt.sizeDelta = new Vector2(446, 52);
                var cardImg = cardObj.GetComponent<Image>();
                cardImg.color = new Color(0.12f, 0.16f, 0.22f, 0.95f);
                cardImg.raycastTarget = false;

                // Khung viền icon
                var iconFrame = new GameObject("IconFrame", typeof(RectTransform), typeof(Image));
                iconFrame.transform.SetParent(cardObj.transform, false);
                var ifRt = iconFrame.GetComponent<RectTransform>();
                ifRt.anchorMin = new Vector2(0, 0.5f);
                ifRt.anchorMax = new Vector2(0, 0.5f);
                ifRt.pivot = new Vector2(0, 0.5f);
                ifRt.anchoredPosition = new Vector2(8f, 0f);
                ifRt.sizeDelta = new Vector2(38f, 38f);
                var ifImg = iconFrame.GetComponent<Image>();
                ifImg.color = new Color(0.06f, 0.08f, 0.12f, 0.9f);
                ifImg.raycastTarget = false;

                // Icon pixel art
                var iconGo = new GameObject("PixelIcon", typeof(RectTransform), typeof(Image));
                iconGo.transform.SetParent(iconFrame.transform, false);
                var iRt = iconGo.GetComponent<RectTransform>();
                iRt.anchorMin = Vector2.zero;
                iRt.anchorMax = Vector2.one;
                iRt.sizeDelta = new Vector2(-6f, -6f);
                var iImg = iconGo.GetComponent<Image>();
                iImg.raycastTarget = false;
                iImg.preserveAspect = true;

                string sprName = !string.IsNullOrEmpty(item.iconSprite) ? item.iconSprite : "Sprites/pickup_xp";
                iImg.sprite = Resources.Load<Sprite>(sprName) ?? Resources.Load<Sprite>("Sprites/pickup_xp");
                iImg.color = Color.white;

                // Chữ thông tin (Tên + Số stack + Mô tả)
                var textObj = new GameObject("CardText", typeof(RectTransform));
                textObj.transform.SetParent(cardObj.transform, false);
                var tRt = textObj.GetComponent<RectTransform>();
                tRt.anchorMin = new Vector2(0, 0);
                tRt.anchorMax = new Vector2(1, 1);
                tRt.pivot = new Vector2(0, 0.5f);
                tRt.offsetMin = new Vector2(54f, 4f);
                tRt.offsetMax = new Vector2(-8f, -4f);

                var tmp = textObj.AddComponent<TextMeshProUGUI>();
                tmp.fontSize = 12f;
                tmp.lineSpacing = 2f;
                tmp.alignment = TextAlignmentOptions.TopLeft;
                tmp.raycastTarget = false;

                string themeTag = !string.IsNullOrEmpty(item.theme) ? $"<color={item.themeColor ?? "#38BDF8"}>[{item.theme}]</color> " : "";
                string stackBadge = stacks > 1 ? $" <color=#FDE047>(x{stacks})</color>" : "";
                tmp.text = $"{themeTag}<b><color=#F1F5F9>{item.name}</color></b>{stackBadge}\n<color=#94A3B8><size=11>{item.description}</size></color>";
            }

            Canvas.ForceUpdateCanvases();
            if (_upgradesScrollRect != null)
            {
                _upgradesScrollRect.verticalNormalizedPosition = 1f;
            }
        }
    }
}
