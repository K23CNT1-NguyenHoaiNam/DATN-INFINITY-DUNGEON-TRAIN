using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using InfiniteDungeon.Entities;

namespace InfiniteDungeon.UI
{
    public class GameOverUI : MonoBehaviour
    {
        private static GameOverUI _instance;
        public static GameOverUI Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<GameOverUI>(true);
                }
                return _instance;
            }
            private set => _instance = value;
        }

        public GameObject modalRoot;
        public TextMeshProUGUI statsSummaryText;
        public Button restartButton;

        public bool IsOpen => modalRoot != null && modalRoot.activeSelf;

        private void Awake()
        {
            _instance = this;
            if (modalRoot == null) modalRoot = gameObject;
            if (modalRoot != null) modalRoot.SetActive(false);
        }

        public void ShowGameOver()
        {
            if (modalRoot == null) modalRoot = gameObject;
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (modalRoot != null)
            {
                modalRoot.SetActive(true);
                modalRoot.transform.SetAsLastSibling();
            }
            Time.timeScale = 0f;

            if (modalRoot != null)
            {
                foreach (var txt in modalRoot.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    txt.raycastTarget = false;
                }
            }

            var run = PlayerController2D.Instance?.Run;
            if (statsSummaryText != null && run != null)
            {
                statsSummaryText.fontSize = UIFontConfig.GAMEOVER_STATS_FONT_SIZE;
                statsSummaryText.text =
                    $"Toa tàu đạt được: Toa {run.currentCarriage}\n" +
                    $"Cấp độ nhân vật: Cấp {run.level}\n" +
                    $"Toa đã dọn sạch: {run.carriagesCleared}\n" +
                    $"Tổng số vàng: {run.gold}";
            }

            GameFontManager.ApplyToHierarchy(modalRoot != null ? modalRoot : gameObject);

            if (restartButton != null)
            {
                restartButton.onClick.RemoveAllListeners();
                restartButton.onClick.AddListener(RestartGame);
            }
        }

        private void Update()
        {
            if (modalRoot != null && modalRoot.activeSelf)
            {
                if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                {
                    RestartGame();
                    return;
                }

                if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0)) && restartButton != null)
                {
                    var rt = restartButton.GetComponent<RectTransform>();
                    if (rt != null && RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition))
                    {
                        RestartGame();
                        return;
                    }
                }
            }
        }

        public void RestartGame()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
