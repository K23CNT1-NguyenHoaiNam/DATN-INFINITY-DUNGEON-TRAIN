using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace InfiniteDungeon.UI
{
    /// <summary>
    /// Safe Font Manager providing clean Vietnamese font support.
    /// Creates dynamic SDF font asset from segoeui.ttf with 100% Vietnamese Unicode coverage
    /// and injects it into TMP fallback table and scene UI components.
    /// </summary>
    public class GameFontManager : MonoBehaviour
    {
        private static GameFontManager _instance;
        public static GameFontManager Instance => _instance;

        private static TMP_FontAsset _vietnameseFont;
        public static TMP_FontAsset VietnameseFont
        {
            get
            {
                if (_vietnameseFont == null)
                {
                    EnsureVietnameseFont();
                }
                return _vietnameseFont;
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitBeforeScene()
        {
            EnsureVietnameseFont();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void InitAfterScene()
        {
            if (_instance == null)
            {
                var go = new GameObject("[GameFontManager]");
                DontDestroyOnLoad(go);
                _instance = go.AddComponent<GameFontManager>();
            }
            ApplyFontToScene();
        }

        private void Awake()
        {
            if (_instance != null && _instance != this)
            {
                Destroy(gameObject);
                return;
            }
            _instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
            EnsureVietnameseFont();
            ApplyFontToScene();
        }

        private void OnDestroy()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            ApplyFontToScene();
        }

        private void Start()
        {
            ApplyFontToScene();
        }

        public static void EnsureVietnameseFont()
        {
            if (_vietnameseFont != null) return;

            var ttf = Resources.Load<Font>("Fonts/segoeuib") ?? Resources.Load<Font>("Fonts/segoeui") ?? Resources.Load<Font>("Fonts/consola");
            if (ttf != null)
            {
                _vietnameseFont = TMP_FontAsset.CreateFontAsset(ttf);
                _vietnameseFont.name = "Vietnamese_SegoeUIBold_SDF";
            }

            var defaultFont = TMP_Settings.defaultFontAsset;
            if (defaultFont != null && _vietnameseFont != null)
            {
                if (defaultFont.fallbackFontAssetTable == null)
                {
                    defaultFont.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset>();
                }
                if (!defaultFont.fallbackFontAssetTable.Contains(_vietnameseFont))
                {
                    defaultFont.fallbackFontAssetTable.Add(_vietnameseFont);
                }
            }

            var liberation = Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF");
            if (liberation != null && _vietnameseFont != null)
            {
                if (liberation.fallbackFontAssetTable == null)
                {
                    liberation.fallbackFontAssetTable = new System.Collections.Generic.List<TMP_FontAsset>();
                }
                if (!liberation.fallbackFontAssetTable.Contains(_vietnameseFont))
                {
                    liberation.fallbackFontAssetTable.Add(_vietnameseFont);
                }
            }
        }

        public static void SetupFallbackFont()
        {
            EnsureVietnameseFont();
        }

        public static void ApplyFontToScene()
        {
            EnsureVietnameseFont();
            if (_vietnameseFont == null) return;

            var allTexts = FindObjectsOfType<TMP_Text>(true);
            foreach (var txt in allTexts)
            {
                if (txt != null)
                {
                    txt.font = _vietnameseFont;
                }
            }
        }

        public static void ApplyToHierarchy(GameObject root)
        {
            if (root == null) return;
            EnsureVietnameseFont();
            if (_vietnameseFont == null) return;

            var texts = root.GetComponentsInChildren<TMP_Text>(true);
            foreach (var txt in texts)
            {
                if (txt != null)
                {
                    txt.font = _vietnameseFont;
                }
            }
        }
    }
}
