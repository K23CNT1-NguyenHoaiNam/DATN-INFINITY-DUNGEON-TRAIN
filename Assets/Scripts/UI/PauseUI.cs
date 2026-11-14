using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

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
        public Button restartButton;
        public TextMeshProUGUI titleText;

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

                // Direct screen point check: guarantees 100% click reliability even if EventSystem has issues
                if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0))
                {
                    if (CheckHit(resumeButton))
                    {
                        Resume();
                        return;
                    }
                    if (CheckHit(restartButton))
                    {
                        Restart();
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

        public void Restart()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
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
            bgImg.color = new Color(0f, 0f, 0f, 0.75f);

            // Container Box
            var box = new GameObject("Box", typeof(RectTransform));
            box.transform.SetParent(modalRoot.transform, false);
            var boxRt = box.GetComponent<RectTransform>();
            boxRt.sizeDelta = new Vector2(360, 260);
            boxRt.anchoredPosition = Vector2.zero;
            var boxImg = box.AddComponent<Image>();
            boxImg.color = new Color(0.12f, 0.12f, 0.16f, 0.95f);

            // Title
            var titleObj = new GameObject("Title", typeof(RectTransform));
            titleObj.transform.SetParent(box.transform, false);
            var titleRt = titleObj.GetComponent<RectTransform>();
            titleRt.sizeDelta = new Vector2(320, 50);
            titleRt.anchoredPosition = new Vector2(0, 75);
            titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "TẠM DỪNG (PAUSED)";
            titleText.fontSize = UIFontConfig.PAUSE_TITLE_FONT_SIZE;
            titleText.fontStyle = FontStyles.Bold;
            titleText.alignment = TextAlignmentOptions.Center;
            titleText.color = new Color(1f, 0.85f, 0.2f);
            titleText.raycastTarget = false;

            // Subtitle
            var subObj = new GameObject("Subtitle", typeof(RectTransform));
            subObj.transform.SetParent(box.transform, false);
            var subRt = subObj.GetComponent<RectTransform>();
            subRt.sizeDelta = new Vector2(320, 30);
            subRt.anchoredPosition = new Vector2(0, 35);
            var subText = subObj.AddComponent<TextMeshProUGUI>();
            subText.text = "Nhấn [ESC], [Space] hoặc bấm nút bên dưới";
            subText.fontSize = Mathf.RoundToInt(UIFontConfig.PAUSE_BUTTON_FONT_SIZE * 0.75f);
            subText.alignment = TextAlignmentOptions.Center;
            subText.color = new Color(0.7f, 0.7f, 0.7f);
            subText.raycastTarget = false;

            // Resume Button
            var resumeObj = new GameObject("BtnResume", typeof(RectTransform));
            resumeObj.transform.SetParent(box.transform, false);
            var resRt = resumeObj.GetComponent<RectTransform>();
            resRt.sizeDelta = new Vector2(240, 42);
            resRt.anchoredPosition = new Vector2(0, -15);
            var resImg = resumeObj.AddComponent<Image>();
            resImg.color = new Color(0.16f, 0.55f, 0.32f);
            resImg.raycastTarget = true;
            resumeButton = resumeObj.AddComponent<Button>();
            resumeButton.onClick.AddListener(Resume);

            var resTextObj = new GameObject("Label", typeof(RectTransform));
            resTextObj.transform.SetParent(resumeObj.transform, false);
            var resTextRt = resTextObj.GetComponent<RectTransform>();
            resTextRt.sizeDelta = resRt.sizeDelta;
            var resText = resTextObj.AddComponent<TextMeshProUGUI>();
            resText.text = "TIẾP TỤC (RESUME)";
            resText.fontSize = UIFontConfig.PAUSE_BUTTON_FONT_SIZE;
            resText.fontStyle = FontStyles.Bold;
            resText.alignment = TextAlignmentOptions.Center;
            resText.color = Color.white;
            resText.raycastTarget = false;

            // Restart Button
            var restartObj = new GameObject("BtnRestart", typeof(RectTransform));
            restartObj.transform.SetParent(box.transform, false);
            var rstRt = restartObj.GetComponent<RectTransform>();
            rstRt.sizeDelta = new Vector2(240, 38);
            rstRt.anchoredPosition = new Vector2(0, -68);
            var rstImg = restartObj.AddComponent<Image>();
            rstImg.color = new Color(0.6f, 0.2f, 0.2f);
            rstImg.raycastTarget = true;
            restartButton = restartObj.AddComponent<Button>();
            restartButton.onClick.AddListener(Restart);

            var rstTextObj = new GameObject("Label", typeof(RectTransform));
            rstTextObj.transform.SetParent(restartObj.transform, false);
            var rstTextRt = rstTextObj.GetComponent<RectTransform>();
            rstTextRt.sizeDelta = rstRt.sizeDelta;
            var rstText = rstTextObj.AddComponent<TextMeshProUGUI>();
            rstText.text = "CHƠI LẠI (RESTART)";
            rstText.fontSize = UIFontConfig.PAUSE_BUTTON_FONT_SIZE;
            rstText.fontStyle = FontStyles.Bold;
            rstText.alignment = TextAlignmentOptions.Center;
            rstText.color = Color.white;
            rstText.raycastTarget = false;

            modalRoot.SetActive(false);
        }
    }
}
