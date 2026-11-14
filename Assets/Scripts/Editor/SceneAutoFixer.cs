#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Dungeon;
using InfiniteDungeon.UI;

namespace InfiniteDungeon.Editor
{
    [InitializeOnLoad]
    public static class SceneAutoFixer
    {
        static SceneAutoFixer()
        {
            EditorApplication.playModeStateChanged += OnPlayModeChanged;
        }

        private static void OnPlayModeChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.EnteredPlayMode)
            {
                EditorApplication.ExecuteMenuItem("Window/General/Game");
            }
        }

        [MenuItem("Infinite Dungeon/2. Tự Động Vá & Kết Nối Toàn Bộ Scene (Auto Fix & Wire Scene)")]
        public static void AutoFixCurrentScene()
        {
            if (EditorApplication.isPlaying) return;

            bool isDirty = false;

            // 1. Player wiring
            var playerGo = GameObject.FindWithTag("Player");
            if (playerGo != null)
            {
                var player = playerGo.GetComponent<PlayerController2D>();
                if (player != null)
                {
                    if (player.petPrefab == null)
                    {
                        player.petPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PetCompanion.prefab");
                        isDirty = true;
                    }
                    if (player.projectilePrefab == null)
                    {
                        player.projectilePrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/PlayerProjectile.prefab");
                        isDirty = true;
                    }
                }

                // Camera follow
                var cam = Camera.main;
                if (cam != null)
                {
                    var camFollow = cam.GetComponent<CameraFollow2D>();
                    if (camFollow == null)
                    {
                        camFollow = cam.gameObject.AddComponent<CameraFollow2D>();
                        isDirty = true;
                    }
                    if (camFollow.target == null)
                    {
                        camFollow.target = playerGo.transform;
                        isDirty = true;
                    }
                }
            }

            // 2. Carriage Manager wiring
            var carriageMgr = Object.FindObjectOfType<CarriageManager>();
            if (carriageMgr != null)
            {
                if (carriageMgr.enemyPrefab == null)
                {
                    carriageMgr.enemyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Enemy_Crawler.prefab")
                                           ?? AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/BasicEnemy.prefab");
                    isDirty = true;
                }
                if (carriageMgr.chestPrefab == null)
                {
                    carriageMgr.chestPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/RewardChest.prefab");
                    isDirty = true;
                }
                if (carriageMgr.exitDoor == null)
                {
                    var door = GameObject.Find("ExitDoor");
                    if (door != null)
                    {
                        carriageMgr.exitDoor = door;
                        isDirty = true;
                    }
                }
                if (carriageMgr.generator == null)
                {
                    carriageMgr.generator = carriageMgr.GetComponent<CarriageGenerator2D>() ?? Object.FindObjectOfType<CarriageGenerator2D>();
                    if (carriageMgr.generator == null)
                    {
                        var carriageRoot = GameObject.Find("--- TOA TÀU (DUNGEON CARRIAGE) ---");
                        if (carriageRoot != null) carriageMgr.generator = carriageRoot.AddComponent<CarriageGenerator2D>();
                        else carriageMgr.generator = carriageMgr.gameObject.AddComponent<CarriageGenerator2D>();
                    }
                    isDirty = true;
                }
            }

            // 3. Exit Door Trigger wiring
            var exitDoorGo = GameObject.Find("ExitDoor");
            if (exitDoorGo != null)
            {
                var trigger = exitDoorGo.GetComponent<CarriageDoorTrigger2D>();
                if (trigger == null)
                {
                    trigger = exitDoorGo.AddComponent<CarriageDoorTrigger2D>();
                    trigger.lockedSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Sprites/door_locked.png");
                    trigger.openSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Sprites/door_open.png");
                    isDirty = true;
                }
            }

            // 4. Loot Drop Manager wiring
            var lootMgr = Object.FindObjectOfType<LootDropManager>();
            if (lootMgr != null)
            {
                if (lootMgr.xpPickupPrefab == null)
                {
                    lootMgr.xpPickupPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/XPPickup.prefab");
                    isDirty = true;
                }
                if (lootMgr.healthPickupPrefab == null)
                {
                    lootMgr.healthPickupPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/HealthPickup.prefab");
                    isDirty = true;
                }
                if (lootMgr.pickupItemPrefab == null)
                {
                    lootMgr.pickupItemPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/FloorItemPickup.prefab");
                    isDirty = true;
                }
            }

            // 5. Inventory UI wiring
            var invUI = Object.FindObjectOfType<InventoryUI>();
            if (invUI != null && invUI.slotPrefab == null)
            {
                invUI.slotPrefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/SlotPrefab.prefab");
                isDirty = true;
            }

            if (isDirty)
            {
                var scene = EditorSceneManager.GetActiveScene();
                if (scene.isLoaded && !string.IsNullOrEmpty(scene.path))
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                    Debug.Log($"[Infinite Dungeon] Đã tự động vá và kết nối các thành phần trong Scene: {scene.path}!");
                }
            }
        }
    }
}
#endif
