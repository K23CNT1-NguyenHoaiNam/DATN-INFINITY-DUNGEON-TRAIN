using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using TMPro;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Dungeon;
using InfiniteDungeon.UI;
using InfiniteDungeon.Combat;

namespace InfiniteDungeon.Core
{
    /// <summary>
    /// RuntimeGameBootstrapper automatically verifies and self-heals all game systems,
    /// UI modals, camera followers, and managers whenever the game runs.
    /// This guarantees that pressing Play (▶) will ALWAYS present the full game experience!
    /// </summary>
    public class RuntimeGameBootstrapper : MonoBehaviour
    {
        private static RuntimeGameBootstrapper _instance;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnSceneLoaded()
        {
            if (_instance != null)
            {
                _instance.InitializeSystems();
                return;
            }

            var bootstrapperObj = new GameObject("[RUNTIME_BOOTSTRAPPER]");
            DontDestroyOnLoad(bootstrapperObj);
            _instance = bootstrapperObj.AddComponent<RuntimeGameBootstrapper>();
            _instance.InitializeSystems();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded -= HandleUnitySceneLoaded;
            SceneManager.sceneLoaded += HandleUnitySceneLoaded;
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= HandleUnitySceneLoaded;
        }

        private void HandleUnitySceneLoaded(Scene scene, LoadSceneMode mode)
        {
            InitializeSystems();
        }

        public void InitializeSystems()
        {
            // 0. Game Settings & Vietnamese Unicode Font Setup
            GameSettingsManager.EnsureInitialized();
            GameFontManager.ApplyFontToScene();

            // 0b. Audio System Bootstrapping
            _ = InfiniteDungeon.Audio.AudioManager.Instance;

            // 1. Camera & Smooth Follow
            var mainCam = Camera.main;
            if (mainCam == null)
            {
                var camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                mainCam = camObj.AddComponent<Camera>();
                mainCam.orthographic = true;
                mainCam.orthographicSize = 8.5f;
                mainCam.backgroundColor = new Color(0.06f, 0.06f, 0.09f);
                mainCam.clearFlags = CameraClearFlags.SolidColor;
            }

            var camFollow = mainCam.GetComponent<CameraFollow2D>();
            if (camFollow == null)
            {
                camFollow = mainCam.gameObject.AddComponent<CameraFollow2D>();
            }

            if (mainCam.GetComponent<AudioListener>() == null)
            {
                mainCam.gameObject.AddComponent<AudioListener>();
            }

            // 2. Player
            var player = PlayerController2D.Instance;
            if (player == null)
            {
                var playerGo = GameObject.FindWithTag("Player");
                if (playerGo != null)
                {
                    player = playerGo.GetComponent<PlayerController2D>();
                }
            }

            if (player != null)
            {
                camFollow.target = player.transform;

                if (player.projectilePrefab == null)
                {
                    player.projectilePrefab = Resources.Load<GameObject>("Prefabs/PlayerProjectile");
                }
                if (player.petPrefab == null)
                {
                    player.petPrefab = Resources.Load<GameObject>("Prefabs/PetCompanion");
                }
            }

            // 3. EventSystem & InputModule for UI Interaction
            var es = FindObjectOfType<EventSystem>();
            if (es == null)
            {
                var eventObj = new GameObject("EventSystem");
                es = eventObj.AddComponent<EventSystem>();
                eventObj.AddComponent<StandaloneInputModule>();
            }
            else if (es.GetComponent<StandaloneInputModule>() == null)
            {
                es.gameObject.AddComponent<StandaloneInputModule>();
            }

            // Ensure Canvas has GraphicRaycaster
            var canvases = FindObjectsOfType<Canvas>();
            foreach (var c in canvases)
            {
                if (c.GetComponent<GraphicRaycaster>() == null)
                {
                    c.gameObject.AddComponent<GraphicRaycaster>();
                }
            }

            // 4. Managers (Carriage, Loot, FloatingText)
            var carriageMgr = CarriageManager.Instance;
            if (carriageMgr == null)
            {
                var mgrObj = GameObject.Find("--- MANAGERS ---");
                if (mgrObj == null) mgrObj = new GameObject("--- MANAGERS ---");
                carriageMgr = mgrObj.GetComponent<CarriageManager>() ?? mgrObj.AddComponent<CarriageManager>();
            }

            if (carriageMgr.enemyPrefab == null)
            {
                carriageMgr.enemyPrefab = Resources.Load<GameObject>("Prefabs/Enemy_Crawler") ?? Resources.Load<GameObject>("Prefabs/BasicEnemy");
            }
            if (carriageMgr.chestPrefab == null)
            {
                carriageMgr.chestPrefab = Resources.Load<GameObject>("Prefabs/RewardChest");
            }

            if (carriageMgr.generator == null)
            {
                carriageMgr.generator = carriageMgr.GetComponent<CarriageGenerator2D>() ?? FindObjectOfType<CarriageGenerator2D>() ?? carriageMgr.gameObject.AddComponent<CarriageGenerator2D>();
            }

            // Exit Door
            if (carriageMgr.exitDoor == null)
            {
                var exitDoorGo = GameObject.Find("ExitDoor");
                if (exitDoorGo != null)
                {
                    carriageMgr.exitDoor = exitDoorGo;
                    if (exitDoorGo.GetComponent<CarriageDoorTrigger2D>() == null)
                    {
                        var trig = exitDoorGo.AddComponent<CarriageDoorTrigger2D>();
                        trig.lockedSprite = Resources.Load<Sprite>("Sprites/door_locked");
                        trig.openSprite = Resources.Load<Sprite>("Sprites/door_open");
                    }
                }
            }

            // Spawn points
            if (carriageMgr.spawnPoints == null || carriageMgr.spawnPoints.Length == 0)
            {
                var spRoot = GameObject.Find("SpawnPoints");
                if (spRoot != null)
                {
                    var transforms = new System.Collections.Generic.List<Transform>();
                    foreach (Transform child in spRoot.transform) transforms.Add(child);
                    carriageMgr.spawnPoints = transforms.ToArray();
                }
            }

            // Loot Drop Manager
            var lootMgr = LootDropManager.Instance;
            if (lootMgr == null)
            {
                var mgrObj = carriageMgr != null ? carriageMgr.gameObject : gameObject;
                lootMgr = mgrObj.GetComponent<LootDropManager>() ?? mgrObj.AddComponent<LootDropManager>();
            }
            if (lootMgr.xpPickupPrefab == null) lootMgr.xpPickupPrefab = Resources.Load<GameObject>("Prefabs/XPPickup");
            if (lootMgr.healthPickupPrefab == null) lootMgr.healthPickupPrefab = Resources.Load<GameObject>("Prefabs/HealthPickup");
            if (lootMgr.pickupItemPrefab == null) lootMgr.pickupItemPrefab = Resources.Load<GameObject>("Prefabs/FloorItemPickup");

            // Floating Text Manager
            if (FloatingTextManager2D.Instance == null)
            {
                var mgrObj = carriageMgr != null ? carriageMgr.gameObject : gameObject;
                if (mgrObj.GetComponent<FloatingTextManager2D>() == null)
                {
                    mgrObj.AddComponent<FloatingTextManager2D>();
                }
            }

            // 5. Verify UI Modals & Self-Heal Singletons
            var mainMenu = MainMenuUI.Instance;
            var weaponSelect = WeaponSelectUI.Instance;
            var levelUp = LevelUpUI.Instance ?? FindObjectOfType<LevelUpUI>(true);
            var invUI = InventoryUI.Instance;
            var gameOver = GameOverUI.Instance;
            var hud = HUDManager.Instance;

            if (player != null && player.Run != null && levelUp != null)
            {
                levelUp.SubscribeToPlayer();
                player.Run.OnLevelUp -= levelUp.OnLevelUpTriggered;
                player.Run.OnLevelUp += levelUp.OnLevelUpTriggered;
            }

            if (mainMenu != null)
            {
                mainMenu.ShowMenu();
            }
            else if (weaponSelect != null && (player == null || player.Run == null || player.Run.equippedWeapon == null))
            {
                weaponSelect.Show();
            }
        }

        private float _slowTimeTimer = 0f;

        private void Update()
        {
            // Safety Watchdog: Tự động khôi phục Time.timeScale = 1.0f nếu game bị đơ hoặc bị chậm (slow motion)
            // kéo dài mà không có bất kỳ Modal/Menu nào đang mở!
            var player = PlayerController2D.Instance;
            bool hasWeapon = player != null && player.Run != null && player.Run.equippedWeapon != null;

            if (Time.timeScale < 0.95f)
            {
                bool anyModalOpen =
                    (MainMenuUI.Instance != null && MainMenuUI.Instance.IsOpen) ||
                    (WeaponSelectUI.Instance != null && WeaponSelectUI.Instance.IsOpen) ||
                    (LevelUpUI.Instance != null && LevelUpUI.Instance.IsOpen) ||
                    (InventoryUI.Instance != null && InventoryUI.Instance.IsOpen) ||
                    (PauseUI.Instance != null && PauseUI.Instance.IsOpen) ||
                    (SettingsUI.Instance != null && SettingsUI.Instance.IsOpen) ||
                    (DwarfForgeUI.Instance != null && DwarfForgeUI.Instance.IsOpen) ||
                    (MerchantShopUI.Instance != null && MerchantShopUI.Instance.IsOpen) ||
                    (GameOverUI.Instance != null && GameOverUI.Instance.IsOpen);

                if (!anyModalOpen && hasWeapon)
                {
                    _slowTimeTimer += Time.unscaledDeltaTime;
                    // Nếu bị kẹt ở tốc độ chậm (hoặc 0f) quá 0.15s thực tế mà không có menu nào mở:
                    if (_slowTimeTimer > 0.15f)
                    {
                        Time.timeScale = 1f;
                        _slowTimeTimer = 0f;
                    }
                }
                else
                {
                    _slowTimeTimer = 0f;
                }
            }
            else
            {
                _slowTimeTimer = 0f;
            }
        }
    }
}
