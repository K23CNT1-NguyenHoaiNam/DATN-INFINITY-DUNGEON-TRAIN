#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Dungeon;
using InfiniteDungeon.UI;
using InfiniteDungeon.Combat;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Editor
{
    public static class GameSetupHelper
    {
        [MenuItem("Infinite Dungeon/1. Khởi Tạo Toa Tàu Dungeon 2D Hoàn Chỉnh (Setup Full Dungeon Scene)")]
        public static void CreatePlayableScene()
        {
            if (EditorApplication.isPlaying)
            {
                EditorUtility.DisplayDialog("Lưu ý", "Game đang ở chế độ Play Mode. Vui lòng bấm tắt nút Play (▶) trước khi khởi tạo lại Scene!", "Đồng Ý");
                return;
            }

            // 1. Tạo thư mục tài nguyên
            if (!Directory.Exists("Assets/Scenes")) Directory.CreateDirectory("Assets/Scenes");
            if (!Directory.Exists("Assets/Prefabs")) Directory.CreateDirectory("Assets/Prefabs");
            if (!Directory.Exists("Assets/Art/Sprites")) Directory.CreateDirectory("Assets/Art/Sprites");

            // 2. Sinh toàn bộ Sprites pixel-art (Mesh Type = FullRect để khử triệt để cảnh báo Tiling)
            var playerSpr = CreateColoredSprite("player", 24, 24, new Color(0.26f, 0.67f, 0.8f), new Color(0.13f, 0.33f, 0.4f));
            var crawlerSpr = CreateColoredSprite("enemy_crawler", 20, 20, new Color(0.8f, 0.27f, 0.27f), new Color(0.4f, 0.13f, 0.13f));
            var beetleSpr = CreateColoredSprite("enemy_dart_beetle", 18, 18, new Color(0.8f, 0.67f, 0.27f), new Color(0.4f, 0.33f, 0.13f));
            var floorSpr = CreateColoredSprite("tile_floor", 16, 16, new Color(0.16f, 0.16f, 0.23f), new Color(0.12f, 0.12f, 0.16f));
            var wallSpr = CreateColoredSprite("tile_wall", 16, 16, new Color(0.33f, 0.33f, 0.4f), new Color(0.2f, 0.2f, 0.27f));
            var doorLockedSpr = CreateColoredSprite("door_locked", 16, 16, new Color(0.6f, 0.2f, 0.2f), new Color(0.3f, 0.1f, 0.1f));
            var doorOpenSpr = CreateColoredSprite("door_open", 16, 16, new Color(0.2f, 0.85f, 0.4f), new Color(0.1f, 0.4f, 0.2f));
            var chestClosedSpr = CreateColoredSprite("chest_closed", 18, 16, new Color(0.65f, 0.45f, 0.15f), new Color(0.35f, 0.22f, 0.08f));
            var chestOpenSpr = CreateColoredSprite("chest_open", 18, 16, new Color(0.9f, 0.75f, 0.2f), new Color(0.45f, 0.35f, 0.1f));
            var projPlayerSpr = CreateColoredSprite("projectile_pulse", 10, 10, new Color(0.27f, 0.87f, 1f), new Color(0.13f, 0.53f, 0.67f));
            var projEnemySpr = CreateColoredSprite("projectile_enemy", 8, 8, new Color(1f, 0.4f, 0.27f), new Color(0.67f, 0.2f, 0.13f));
            var crateSpr = CreateColoredSprite("obstacle_crate", 16, 16, new Color(0.54f, 0.35f, 0.08f), new Color(0.29f, 0.16f, 0.06f));
            var pillarSpr = CreateColoredSprite("obstacle_pillar", 16, 16, new Color(0.4f, 0.4f, 0.47f), new Color(0.2f, 0.2f, 0.27f));
            var xpSpr = CreateColoredSprite("pickup_xp", 8, 8, new Color(0.27f, 1f, 0.53f), new Color(0.13f, 0.53f, 0.27f));
            var hpSpr = CreateColoredSprite("pickup_health", 10, 10, new Color(1f, 0.27f, 0.4f), new Color(0.67f, 0.13f, 0.2f));
            var itemSpr = CreateColoredSprite("pickup_item", 12, 12, new Color(1f, 0.85f, 0.25f), new Color(0.5f, 0.4f, 0.1f));

            // 3. Khởi tạo Scene mới
            var newScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 4. Camera 2D Orthographic có gắn CameraFollow2D
            var camObj = new GameObject("Main Camera");
            camObj.tag = "MainCamera";
            var cam = camObj.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 8.5f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.06f, 0.09f);
            camObj.transform.position = new Vector3(0, -6.5f, -10);
            var camFollow = camObj.AddComponent<CameraFollow2D>();

            // 5. Xây dựng Toa Tàu Dungeon Procedural
            var carriageRoot = new GameObject("--- TOA TÀU (DUNGEON CARRIAGE) ---");
            var carriageGen = carriageRoot.AddComponent<CarriageGenerator2D>();
            carriageGen.floorSprite = floorSpr;
            carriageGen.wallSprite = wallSpr;
            carriageGen.doorLockedSprite = doorLockedSpr;
            carriageGen.doorOpenSprite = doorOpenSpr;
            carriageGen.crateSprite = crateSpr;
            carriageGen.pillarSprite = pillarSpr;

            var floorObj = new GameObject("Carriage_Floor");
            floorObj.transform.parent = carriageRoot.transform;
            floorObj.transform.position = Vector3.zero;
            var floorSr = floorObj.AddComponent<SpriteRenderer>();
            floorSr.sprite = floorSpr;
            floorSr.drawMode = SpriteDrawMode.Tiled;
            floorSr.size = new Vector2(14f, 20f);
            floorSr.sortingOrder = 0;

            var wallsRoot = new GameObject("Walls");
            wallsRoot.transform.parent = carriageRoot.transform;
            CreateWallWithSprite(wallsRoot.transform, "Wall_West", new Vector2(-7.5f, 0), new Vector2(1f, 20f), wallSpr);
            CreateWallWithSprite(wallsRoot.transform, "Wall_East", new Vector2(7.5f, 0), new Vector2(1f, 20f), wallSpr);
            CreateWallWithSprite(wallsRoot.transform, "Wall_South", new Vector2(0, -10.5f), new Vector2(16f, 1f), wallSpr);
            CreateWallWithSprite(wallsRoot.transform, "Wall_North_Left", new Vector2(-4.5f, 10.5f), new Vector2(7f, 1f), wallSpr);
            CreateWallWithSprite(wallsRoot.transform, "Wall_North_Right", new Vector2(4.5f, 10.5f), new Vector2(7f, 1f), wallSpr);

            // Cửa thoát hiểm (Exit Door)
            var exitDoor = new GameObject("ExitDoor");
            exitDoor.transform.parent = carriageRoot.transform;
            exitDoor.transform.position = new Vector3(0, 10.5f, 0);
            var doorSr = exitDoor.AddComponent<SpriteRenderer>();
            doorSr.sprite = doorLockedSpr;
            doorSr.drawMode = SpriteDrawMode.Tiled;
            doorSr.size = new Vector2(2f, 1f);
            doorSr.sortingOrder = 2;
            var doorCol = exitDoor.AddComponent<BoxCollider2D>();
            doorCol.size = new Vector2(2f, 1f);
            var doorTrigger = exitDoor.AddComponent<CarriageDoorTrigger2D>();
            doorTrigger.lockedSprite = doorLockedSpr;
            doorTrigger.openSprite = doorOpenSpr;
            doorTrigger.SetDoorOpen(false);

            // Chướng ngại vật
            var obstaclesRoot = new GameObject("Obstacles");
            obstaclesRoot.transform.parent = carriageRoot.transform;
            CreateObstacle(obstaclesRoot.transform, "Pillar_1", new Vector2(-4f, 4f), pillarSpr, 1.2f, 1.2f);
            CreateObstacle(obstaclesRoot.transform, "Pillar_2", new Vector2(4f, 4f), pillarSpr, 1.2f, 1.2f);
            CreateObstacle(obstaclesRoot.transform, "Pillar_3", new Vector2(-4f, -4f), pillarSpr, 1.2f, 1.2f);
            CreateObstacle(obstaclesRoot.transform, "Pillar_4", new Vector2(4f, -4f), pillarSpr, 1.2f, 1.2f);
            CreateObstacle(obstaclesRoot.transform, "Crate_1", new Vector2(-2.5f, 6.5f), crateSpr, 1f, 1f);
            CreateObstacle(obstaclesRoot.transform, "Crate_2", new Vector2(2.5f, 6.5f), crateSpr, 1f, 1f);

            // 6. Prefabs
            var playerProjObj = new GameObject("PlayerProjectile");
            var pSr = playerProjObj.AddComponent<SpriteRenderer>();
            pSr.sprite = projPlayerSpr;
            pSr.sortingOrder = 5;
            var projRb = playerProjObj.AddComponent<Rigidbody2D>();
            projRb.gravityScale = 0f;
            var projCol = playerProjObj.AddComponent<CircleCollider2D>();
            projCol.isTrigger = true;
            projCol.radius = 0.3f;
            playerProjObj.AddComponent<Projectile2D>();
            var playerProjPrefab = PrefabUtility.SaveAsPrefabAsset(playerProjObj, "Assets/Prefabs/PlayerProjectile.prefab");
            Object.DestroyImmediate(playerProjObj);

            var enemyProjObj = new GameObject("EnemyProjectile");
            var epSr = enemyProjObj.AddComponent<SpriteRenderer>();
            epSr.sprite = projEnemySpr;
            epSr.sortingOrder = 5;
            var eProjRb = enemyProjObj.AddComponent<Rigidbody2D>();
            eProjRb.gravityScale = 0f;
            var eProjCol = enemyProjObj.AddComponent<CircleCollider2D>();
            eProjCol.isTrigger = true;
            eProjCol.radius = 0.25f;
            enemyProjObj.AddComponent<Projectile2D>();
            var enemyProjPrefab = PrefabUtility.SaveAsPrefabAsset(enemyProjObj, "Assets/Prefabs/EnemyProjectile.prefab");
            Object.DestroyImmediate(enemyProjObj);

            var enemyObj = new GameObject("Enemy_Crawler");
            var eSr = enemyObj.AddComponent<SpriteRenderer>();
            eSr.sprite = crawlerSpr;
            eSr.sortingOrder = 4;
            var enemyRb = enemyObj.AddComponent<Rigidbody2D>();
            enemyRb.gravityScale = 0f;
            enemyRb.freezeRotation = true;
            var enemyCol = enemyObj.AddComponent<CircleCollider2D>();
            enemyCol.radius = 0.55f;
            enemyObj.AddComponent<EnemyController2D>();
            var eAi = enemyObj.AddComponent<EnemyAI2D>();
            eAi.projectilePrefab = enemyProjPrefab;
            enemyObj.AddComponent<EnemyHealthBar2D>();
            var enemyPrefab = PrefabUtility.SaveAsPrefabAsset(enemyObj, "Assets/Prefabs/Enemy_Crawler.prefab");
            Object.DestroyImmediate(enemyObj);

            var xpObj = new GameObject("XPPickup");
            var xpSr = xpObj.AddComponent<SpriteRenderer>();
            xpSr.sprite = xpSpr;
            xpSr.sortingOrder = 3;
            var xpCol = xpObj.AddComponent<CircleCollider2D>();
            xpCol.isTrigger = true;
            xpCol.radius = 0.35f;
            xpObj.AddComponent<XPPickup2D>();
            var xpPrefab = PrefabUtility.SaveAsPrefabAsset(xpObj, "Assets/Prefabs/XPPickup.prefab");
            Object.DestroyImmediate(xpObj);

            var hpObj = new GameObject("HealthPickup");
            var hpSr = hpObj.AddComponent<SpriteRenderer>();
            hpSr.sprite = hpSpr;
            hpSr.sortingOrder = 3;
            var hpCol = hpObj.AddComponent<CircleCollider2D>();
            hpCol.isTrigger = true;
            hpCol.radius = 0.35f;
            hpObj.AddComponent<HealthPickup2D>();
            var hpPrefab = PrefabUtility.SaveAsPrefabAsset(hpObj, "Assets/Prefabs/HealthPickup.prefab");
            Object.DestroyImmediate(hpObj);

            var floorItemObj = new GameObject("FloorItemPickup");
            var fiSr = floorItemObj.AddComponent<SpriteRenderer>();
            fiSr.sprite = itemSpr;
            fiSr.sortingOrder = 3;
            var fiCol = floorItemObj.AddComponent<CircleCollider2D>();
            fiCol.isTrigger = true;
            fiCol.radius = 0.45f;
            floorItemObj.AddComponent<FloorItemPickup2D>();
            var floorItemPrefab = PrefabUtility.SaveAsPrefabAsset(floorItemObj, "Assets/Prefabs/FloorItemPickup.prefab");
            Object.DestroyImmediate(floorItemObj);

            var chestObj = new GameObject("RewardChest");
            var cSr = chestObj.AddComponent<SpriteRenderer>();
            cSr.sprite = chestClosedSpr;
            cSr.sortingOrder = 3;
            var cCol = chestObj.AddComponent<BoxCollider2D>();
            cCol.isTrigger = true;
            cCol.size = new Vector2(1.2f, 1.2f);
            var chestComp = chestObj.AddComponent<RewardChest2D>();
            chestComp.closedSprite = chestClosedSpr;
            chestComp.openSprite = chestOpenSpr;
            var chestPrefab = PrefabUtility.SaveAsPrefabAsset(chestObj, "Assets/Prefabs/RewardChest.prefab");
            Object.DestroyImmediate(chestObj);

            // Pet Companion Prefab
            var petSpr = CreateColoredSprite("companion_pet", 14, 14, new Color(0.4f, 0.85f, 0.95f), new Color(0.2f, 0.4f, 0.5f));
            var petObj = new GameObject("PetCompanion");
            var petSr = petObj.AddComponent<SpriteRenderer>();
            petSr.sprite = petSpr;
            petSr.sortingOrder = 4;
            var petComp = petObj.AddComponent<PetCompanion2D>();
            petComp.projectilePrefab = playerProjPrefab;
            var petPrefab = PrefabUtility.SaveAsPrefabAsset(petObj, "Assets/Prefabs/PetCompanion.prefab");
            Object.DestroyImmediate(petObj);

            // 7. Nhân vật chính (Player)
            var playerObj = new GameObject("Player");
            playerObj.tag = "Player";
            playerObj.transform.position = new Vector3(0, -6.5f, 0);
            var playerSr = playerObj.AddComponent<SpriteRenderer>();
            playerSr.sprite = playerSpr;
            playerSr.sortingOrder = 4;
            var playerRb = playerObj.AddComponent<Rigidbody2D>();
            playerRb.gravityScale = 0f;
            playerRb.freezeRotation = true;
            var playerCol = playerObj.AddComponent<CircleCollider2D>();
            playerCol.radius = 0.6f;
            var playerComp = playerObj.AddComponent<PlayerController2D>();
            playerComp.projectilePrefab = playerProjPrefab;
            playerComp.petPrefab = petPrefab;

            // Gán camera theo dõi player
            camFollow.target = playerObj.transform;

            // 8. Hệ thống Quản lý (Managers)
            var managersObj = new GameObject("--- MANAGERS ---");
            var carriageMgr = managersObj.AddComponent<CarriageManager>();
            carriageMgr.generator = carriageGen;
            carriageMgr.enemyPrefab = enemyPrefab;
            carriageMgr.chestPrefab = chestPrefab;
            carriageMgr.exitDoor = exitDoor;

            var lootMgr = managersObj.AddComponent<LootDropManager>();
            lootMgr.xpPickupPrefab = xpPrefab;
            lootMgr.healthPickupPrefab = hpPrefab;
            lootMgr.pickupItemPrefab = floorItemPrefab;

            managersObj.AddComponent<FloatingTextManager2D>();

            // Spawn Points
            var spawnPointsRoot = new GameObject("SpawnPoints");
            spawnPointsRoot.transform.parent = carriageRoot.transform;
            Transform[] sps = new Transform[4];
            sps[0] = CreatePoint(spawnPointsRoot.transform, "SP_TopLeft", new Vector2(-4.5f, 7f));
            sps[1] = CreatePoint(spawnPointsRoot.transform, "SP_TopRight", new Vector2(4.5f, 7f));
            sps[2] = CreatePoint(spawnPointsRoot.transform, "SP_MidLeft", new Vector2(-5f, 1f));
            sps[3] = CreatePoint(spawnPointsRoot.transform, "SP_MidRight", new Vector2(5f, 1f));
            carriageMgr.spawnPoints = sps;

            // 9. Giao diện UI Canvas
            var eventObj = new GameObject("EventSystem");
            eventObj.AddComponent<EventSystem>();
            eventObj.AddComponent<StandaloneInputModule>();

            var canvasObj = new GameObject("Canvas_HUD");
            var canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObj.AddComponent<GraphicRaycaster>();

            // === HUD MANAGER ===
            var hudMgr = canvasObj.AddComponent<HUDManager>();

            // HP Bar
            var hpBarObj = CreateUIObject("HUD_HP_Bar", canvasObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -30), new Vector2(320, 30));
            var hpBg = hpBarObj.AddComponent<Image>();
            hpBg.color = new Color(0.12f, 0.12f, 0.18f, 0.9f);
            var hpSlider = hpBarObj.AddComponent<Slider>();
            hpSlider.minValue = 0f;
            hpSlider.maxValue = 1f;
            hpSlider.value = 1f;

            var hpFillObj = CreateUIObject("Fill", hpBarObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var hpFillImg = hpFillObj.AddComponent<Image>();
            hpFillImg.color = new Color(0.25f, 0.85f, 0.35f);
            hpSlider.fillRect = hpFillObj.GetComponent<RectTransform>();
            hudMgr.hpSlider = hpSlider;

            var hpTextObj = CreateUIObject("HP_Text", hpBarObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var hpText = hpTextObj.AddComponent<TextMeshProUGUI>();
            hpText.text = "100 / 100 HP";
            hpText.fontSize = 17;
            hpText.alignment = TextAlignmentOptions.Center;
            hpText.color = Color.white;
            hudMgr.hpText = hpText;

            // XP Bar & Level Text
            var xpBarObj = CreateUIObject("HUD_XP_Bar", canvasObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(30, -70), new Vector2(320, 18));
            var xpBg = xpBarObj.AddComponent<Image>();
            xpBg.color = new Color(0.1f, 0.1f, 0.15f, 0.9f);
            var xpSlider = xpBarObj.AddComponent<Slider>();
            xpSlider.minValue = 0f;
            xpSlider.maxValue = 1f;
            xpSlider.value = 0f;

            var xpFillObj = CreateUIObject("Fill", xpBarObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var xpFillImg = xpFillObj.AddComponent<Image>();
            xpFillImg.color = new Color(0.2f, 0.75f, 1f);
            xpSlider.fillRect = xpFillObj.GetComponent<RectTransform>();
            hudMgr.xpSlider = xpSlider;

            var levelTextObj = CreateUIObject("HUD_LevelText", canvasObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(360, -32), new Vector2(140, 30));
            var lvlText = levelTextObj.AddComponent<TextMeshProUGUI>();
            lvlText.text = "CẤP 1";
            lvlText.fontSize = 20;
            lvlText.fontStyle = FontStyles.Bold;
            lvlText.color = new Color(1f, 0.85f, 0.2f);
            hudMgr.levelText = lvlText;

            // Toa & Đợt Text
            var carriageTextObj = CreateUIObject("HUD_CarriageText", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -30), new Vector2(300, 35));
            var cText = carriageTextObj.AddComponent<TextMeshProUGUI>();
            cText.text = "TOA 1";
            cText.fontSize = 24;
            cText.fontStyle = FontStyles.Bold;
            cText.alignment = TextAlignmentOptions.TopRight;
            cText.color = new Color(1f, 0.85f, 0.2f);
            hudMgr.carriageText = cText;

            var waveTextObj = CreateUIObject("HUD_WaveText", canvasObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-30, -65), new Vector2(300, 30));
            var wText = waveTextObj.AddComponent<TextMeshProUGUI>();
            wText.text = "ĐỢT 1/3";
            wText.fontSize = 18;
            wText.alignment = TextAlignmentOptions.TopRight;
            wText.color = new Color(0.8f, 0.85f, 0.9f);
            hudMgr.waveText = wText;

            // Wave Banner Text
            var bannerObj = CreateUIObject("HUD_BannerText", canvasObj.transform, new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 60));
            var bText = bannerObj.AddComponent<TextMeshProUGUI>();
            bText.text = "TOA 1 - BẮT ĐẦU CHIẾN ĐẤU!";
            bText.fontSize = 32;
            bText.fontStyle = FontStyles.Bold;
            bText.alignment = TextAlignmentOptions.Center;
            bText.color = new Color(1f, 0.88f, 0.25f);
            hudMgr.bannerText = bText;
            bannerObj.SetActive(false);

            // Controls Guide Text
            var guideObj = CreateUIObject("HUD_ControlsGuide", canvasObj.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 15), new Vector2(1400, 30));
            var gText = guideObj.AddComponent<TextMeshProUGUI>();
            gText.text = "[WASD]: Di chuyển   |   [Chuột Trái]: Tấn công   |   [Chuột Phải]: Kỹ năng Vũ khí   |   [1-4]: Kỹ năng Giáp   |   [B]: Mở Túi Đồ";
            gText.fontSize = 16;
            gText.alignment = TextAlignmentOptions.Center;
            gText.color = new Color(0.75f, 0.8f, 0.9f, 0.85f);

            // === 10. MAIN MENU UI (MÀN HÌNH BẮT ĐẦU) ===
            var menuObj = CreateUIObject("MainMenuModal", canvasObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var menuBg = menuObj.AddComponent<Image>();
            menuBg.color = new Color(0.05f, 0.05f, 0.08f, 0.98f);
            var menuComp = menuObj.AddComponent<MainMenuUI>();
            menuComp.menuRoot = menuObj;

            var mTitleObj = CreateUIObject("Title", menuObj.transform, new Vector2(0.5f, 0.78f), new Vector2(0.5f, 0.78f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 70));
            var mTitle = mTitleObj.AddComponent<TextMeshProUGUI>();
            mTitle.text = "INFINITE DUNGEON TRAIN";
            mTitle.fontSize = 44;
            mTitle.fontStyle = FontStyles.Bold;
            mTitle.alignment = TextAlignmentOptions.Center;
            mTitle.color = new Color(1f, 0.82f, 0.25f);

            var mSubObj = CreateUIObject("Subtitle", menuObj.transform, new Vector2(0.5f, 0.70f), new Vector2(0.5f, 0.70f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 35));
            var mSub = mSubObj.AddComponent<TextMeshProUGUI>();
            mSub.text = "Chuyến Tàu Ngục Tối Bất Tận — An Impossible Train Awaits";
            mSub.fontSize = 18;
            mSub.alignment = TextAlignmentOptions.Center;
            mSub.color = new Color(0.35f, 0.75f, 0.95f);

            menuComp.startButton = CreateMenuButton(menuObj.transform, new Vector2(0, 20), "BẮT ĐẦU CHƠI (START RUN)", new Color(0.12f, 0.55f, 0.32f), 300, 56);
            menuComp.howToPlayButton = CreateMenuButton(menuObj.transform, new Vector2(0, -50), "HƯỚNG DẪN (HOW TO PLAY)", new Color(0.18f, 0.25f, 0.38f), 300, 48);
            menuComp.creditsButton = CreateMenuButton(menuObj.transform, new Vector2(0, -115), "THÔNG TIN (CREDITS)", new Color(0.18f, 0.25f, 0.38f), 300, 48);

            // How To Play Panel
            var htpObj = CreateUIObject("HowToPlayPanel", menuObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(740, 500));
            var htpBg = htpObj.AddComponent<Image>();
            htpBg.color = new Color(0.08f, 0.08f, 0.12f, 0.98f);
            menuComp.howToPlayPanel = htpObj;

            var htpTitleObj = CreateUIObject("Title", htpObj.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(650, 35));
            var htpTitle = htpTitleObj.AddComponent<TextMeshProUGUI>();
            htpTitle.text = "HƯỚNG DẪN CƠ CHẾ & PHÍM ĐIỀU KHIỂN";
            htpTitle.fontSize = 22;
            htpTitle.fontStyle = FontStyles.Bold;
            htpTitle.alignment = TextAlignmentOptions.Center;
            htpTitle.color = new Color(1f, 0.85f, 0.3f);

            var htpContentObj = CreateUIObject("Content", htpObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(30, -30), new Vector2(-60, -90));
            var htpContent = htpContentObj.AddComponent<TextMeshProUGUI>();
            htpContent.text =
                "<b>PHÍM ĐIỀU KHIỂN:</b>\n" +
                "• [W, A, S, D]: Di chuyển nhân vật trong toa tàu\n" +
                "• [Chuột Trái]: Bắn đạn / Chém kiếm định hướng theo con trỏ\n" +
                "• [Chuột Phải]: Kích hoạt kỹ năng đặc biệt của vũ khí huyền thoại\n" +
                "• [1, 2, 3, 4]: Kỹ năng trang bị chính (Mũ, Giáp, Giày, Nhẫn)\n" +
                "• [B]: Mở Túi Đồ & Quản lý Thú Cưng (Kéo thả, ghép đồ, tháo rune)\n" +
                "• Đứng yên tự động ngắm bắn kẻ địch gần nhất\n\n" +
                "<b>CƠ CHẾ SINH TỒN & CHIẾN ĐẤU:</b>\n" +
                "• Tiêu diệt quái nhặt tinh thể XP (nam châm tự hút) để thăng cấp chọn 3 nâng cấp\n" +
                "• Cột mốc cấp 5, 10, 15: Nhận chúc phúc huyền thoại Soul Knight\n" +
                "• Dọn sạch quái mở cửa thoát hiểm và xuất hiện Rương báu phần thưởng\n" +
                "• Rương báu ưu tiên rơi vũ khí mới khi vũ khí đang cầm bị giảm hơn một nửa độ bền!";
            htpContent.fontSize = 15;
            htpContent.lineSpacing = 5f;
            htpContent.color = new Color(0.85f, 0.9f, 0.95f);

            var htpCloseObj = CreateUIObject("CloseBtn", htpObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-15, -15), new Vector2(34, 34));
            var htpCloseImg = htpCloseObj.AddComponent<Image>();
            htpCloseImg.color = new Color(0.7f, 0.2f, 0.2f);
            menuComp.closeHowToPlayButton = htpCloseObj.AddComponent<Button>();
            var htpCloseTxt = CreateUIObject("Txt", htpCloseObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).AddComponent<TextMeshProUGUI>();
            htpCloseTxt.text = "X";
            htpCloseTxt.fontSize = 18;
            htpCloseTxt.fontStyle = FontStyles.Bold;
            htpCloseTxt.alignment = TextAlignmentOptions.Center;
            htpCloseTxt.color = Color.white;
            htpObj.SetActive(false);

            // Credits Panel
            var credObj = CreateUIObject("CreditsPanel", menuObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(620, 360));
            var credBg = credObj.AddComponent<Image>();
            credBg.color = new Color(0.08f, 0.08f, 0.12f, 0.98f);
            menuComp.creditsPanel = credObj;

            var credTitleObj = CreateUIObject("Title", credObj.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -25), new Vector2(550, 35));
            var credTitle = credTitleObj.AddComponent<TextMeshProUGUI>();
            credTitle.text = "THÔNG TIN DỰ ÁN (CREDITS)";
            credTitle.fontSize = 22;
            credTitle.fontStyle = FontStyles.Bold;
            credTitle.alignment = TextAlignmentOptions.Center;
            credTitle.color = new Color(1f, 0.85f, 0.3f);

            var credContentObj = CreateUIObject("Content", credObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(30, -30), new Vector2(-60, -80));
            var credContent = credContentObj.AddComponent<TextMeshProUGUI>();
            credContent.text =
                "<b>ĐỒ ÁN TỐT NGHIỆP (DATN)</b>\n" +
                "<b>INFINITE DUNGEON TRAIN</b>\n\n" +
                "• Phiên bản Unity 2D Engine (C#) — Chuyển đổi từ web Phaser 3\n" +
                "• Đầy đủ 100% cơ chế chiến đấu, vũ khí, pet, rương báu, lên cấp\n" +
                "• Toàn bộ bản quyền và logic dự án được bảo lưu nguyên vẹn.";
            credContent.fontSize = 16;
            credContent.lineSpacing = 6f;
            credContent.alignment = TextAlignmentOptions.Center;
            credContent.color = new Color(0.85f, 0.9f, 0.95f);

            var credCloseObj = CreateUIObject("CloseBtn", credObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-15, -15), new Vector2(34, 34));
            var credCloseImg = credCloseObj.AddComponent<Image>();
            credCloseImg.color = new Color(0.7f, 0.2f, 0.2f);
            menuComp.closeCreditsButton = credCloseObj.AddComponent<Button>();
            var credCloseTxt = CreateUIObject("Txt", credCloseObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero).AddComponent<TextMeshProUGUI>();
            credCloseTxt.text = "X";
            credCloseTxt.fontSize = 18;
            credCloseTxt.fontStyle = FontStyles.Bold;
            credCloseTxt.alignment = TextAlignmentOptions.Center;
            credCloseTxt.color = Color.white;
            credObj.SetActive(false);

            // === 11. WEAPON SELECT UI (MODAL) ===
            var wSelectObj = CreateUIObject("WeaponSelectModal", canvasObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var wSelectBg = wSelectObj.AddComponent<Image>();
            wSelectBg.color = new Color(0.04f, 0.04f, 0.07f, 0.95f);
            var wSelectComp = wSelectObj.AddComponent<WeaponSelectUI>();
            wSelectComp.modalRoot = wSelectObj;

            var wTitleObj = CreateUIObject("Title", wSelectObj.transform, new Vector2(0.5f, 0.85f), new Vector2(0.5f, 0.85f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 60));
            var wTitle = wTitleObj.AddComponent<TextMeshProUGUI>();
            wTitle.text = "CHỌN VŨ KHÍ KHỞI ĐẦU";
            wTitle.fontSize = 34;
            wTitle.fontStyle = FontStyles.Bold;
            wTitle.alignment = TextAlignmentOptions.Center;
            wTitle.color = new Color(1f, 0.8f, 0.2f);

            var wSubObj = CreateUIObject("Subtitle", wSelectObj.transform, new Vector2(0.5f, 0.78f), new Vector2(0.5f, 0.78f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 30));
            var wSub = wSubObj.AddComponent<TextMeshProUGUI>();
            wSub.text = "Bấm phím [1] / [2] / [3] hoặc Click vào thẻ để chọn";
            wSub.fontSize = 17;
            wSub.alignment = TextAlignmentOptions.Center;
            wSub.color = new Color(0.7f, 0.75f, 0.85f);

            // 3 Weapon Cards
            wSelectComp.btnSword = CreateWeaponCard(wSelectObj.transform, new Vector2(-290, -25), "[1] KIẾM SẮT", "Cận chiến — Chém quét diện rộng sát thương cực mạnh", "ST: 18 | Tốc đánh: 1.8/s\nĐộ bền: 100", out wSelectComp.textSwordTitle, out wSelectComp.textSwordDesc, out wSelectComp.textSwordStats);
            wSelectComp.btnBow = CreateWeaponCard(wSelectObj.transform, new Vector2(0, -25), "[2] CUNG THỢ SĂN", "Tầm xa — Tên bay nhanh, độ chính xác cao và bạo kích", "ST: 12 | Tốc đánh: 2.5/s\nĐộ bền: 90", out wSelectComp.textBowTitle, out wSelectComp.textBowDesc, out wSelectComp.textBowStats);
            wSelectComp.btnWand = CreateWeaponCard(wSelectObj.transform, new Vector2(290, -25), "[3] GẬY PHÉP SỒI", "Phép thuật — Cầu năng lượng bắn xuyên thấu quái vật", "ST: 15 | Xuyên thấu: 2\nĐộ bền: 80", out wSelectComp.textWandTitle, out wSelectComp.textWandDesc, out wSelectComp.textWandStats);
            wSelectObj.SetActive(false); // Ẩn mặc định, hiện sau khi bấm Start Game ở MainMenu

            // === 12. LEVEL UP UI (MODAL) ===
            var lvlUpObj = CreateUIObject("LevelUpModal", canvasObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var lvlUpBg = lvlUpObj.AddComponent<Image>();
            lvlUpBg.color = new Color(0.04f, 0.04f, 0.07f, 0.95f);
            var lvlUpComp = lvlUpObj.AddComponent<LevelUpUI>();
            lvlUpComp.modalRoot = lvlUpObj;

            var lTitleObj = CreateUIObject("Title", lvlUpObj.transform, new Vector2(0.5f, 0.85f), new Vector2(0.5f, 0.85f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 60));
            lvlUpComp.headerTitle = lTitleObj.AddComponent<TextMeshProUGUI>();
            lvlUpComp.headerTitle.text = "LEVEL UP! CHỌN NÂNG CẤP";
            lvlUpComp.headerTitle.fontSize = 34;
            lvlUpComp.headerTitle.fontStyle = FontStyles.Bold;
            lvlUpComp.headerTitle.alignment = TextAlignmentOptions.Center;
            lvlUpComp.headerTitle.color = new Color(1f, 0.85f, 0.2f);

            var lSubObj = CreateUIObject("Subtitle", lvlUpObj.transform, new Vector2(0.5f, 0.78f), new Vector2(0.5f, 0.78f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 30));
            lvlUpComp.headerSubtitle = lSubObj.AddComponent<TextMeshProUGUI>();
            lvlUpComp.headerSubtitle.text = "Bấm phím [1] / [2] / [3] hoặc Click thẻ để chọn";
            lvlUpComp.headerSubtitle.fontSize = 17;
            lvlUpComp.headerSubtitle.alignment = TextAlignmentOptions.Center;
            lvlUpComp.headerSubtitle.color = new Color(0.7f, 0.75f, 0.85f);

            lvlUpComp.btnCard1 = CreateLevelUpCard(lvlUpObj.transform, new Vector2(-290, -25), out lvlUpComp.textTitle1, out lvlUpComp.textDesc1, out lvlUpComp.border1);
            lvlUpComp.btnCard2 = CreateLevelUpCard(lvlUpObj.transform, new Vector2(0, -25), out lvlUpComp.textTitle2, out lvlUpComp.textDesc2, out lvlUpComp.border2);
            lvlUpComp.btnCard3 = CreateLevelUpCard(lvlUpObj.transform, new Vector2(290, -25), out lvlUpComp.textTitle3, out lvlUpComp.textDesc3, out lvlUpComp.border3);
            lvlUpObj.SetActive(false);

            // === 13. SLOT PREFAB DÙNG CHO TÚI ĐỒ ===
            var slotPrefabObj = CreateUIObject("SlotPrefab", canvasObj.transform, Vector2.zero, Vector2.zero, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(62, 62));
            var slotBg = slotPrefabObj.AddComponent<Image>();
            slotBg.color = new Color(0.12f, 0.12f, 0.18f);

            var slotBorderObj = CreateUIObject("Border", slotPrefabObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var slotBorder = slotBorderObj.AddComponent<Image>();
            slotBorder.color = new Color(0.35f, 0.4f, 0.5f);

            var slotIconObj = CreateUIObject("Icon", slotPrefabObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(48, 48));
            var slotIcon = slotIconObj.AddComponent<Image>();
            slotIcon.color = Color.white;

            var stackObj = CreateUIObject("StackText", slotPrefabObj.transform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(1, 0), new Vector2(-4, 4), new Vector2(30, 18));
            var stackText = stackObj.AddComponent<TextMeshProUGUI>();
            stackText.fontSize = 13;
            stackText.fontStyle = FontStyles.Bold;
            stackText.alignment = TextAlignmentOptions.BottomRight;
            stackText.color = Color.white;

            var durObj = CreateUIObject("DurabilitySlider", slotPrefabObj.transform, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0), new Vector2(0, 3), new Vector2(-6, 5));
            var durSlider = durObj.AddComponent<Slider>();
            durSlider.minValue = 0f;
            durSlider.maxValue = 1f;
            var durBg = durObj.AddComponent<Image>();
            durBg.color = Color.black;
            var durFillObj = CreateUIObject("Fill", durObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var durFill = durFillObj.AddComponent<Image>();
            durFill.color = new Color(0.2f, 0.9f, 0.3f);
            durSlider.fillRect = durFillObj.GetComponent<RectTransform>();

            var slotComp = slotPrefabObj.AddComponent<InventorySlotUI>();
            slotComp.itemIcon = slotIcon;
            slotComp.borderImage = slotBorder;
            slotComp.stackText = stackText;
            slotComp.durabilitySlider = durSlider;

            var slotPrefab = PrefabUtility.SaveAsPrefabAsset(slotPrefabObj, "Assets/Prefabs/SlotPrefab.prefab");
            Object.DestroyImmediate(slotPrefabObj);

            // === 14. INVENTORY UI (TÚI ĐỒ & TRANG BỊ) ===
            var invObj = CreateUIObject("InventoryPanel", canvasObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(900, 560));
            var invBg = invObj.AddComponent<Image>();
            invBg.color = new Color(0.08f, 0.08f, 0.13f, 0.98f);
            var invComp = invObj.AddComponent<InventoryUI>();
            invComp.panelRoot = invObj;
            invComp.slotPrefab = slotPrefab;

            var invTitleObj = CreateUIObject("InvTitle", invObj.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -18), new Vector2(600, 32));
            var invTitle = invTitleObj.AddComponent<TextMeshProUGUI>();
            invTitle.text = "TÚI ĐỒ & TRANG BỊ [PHÍM B]";
            invTitle.fontSize = 22;
            invTitle.fontStyle = FontStyles.Bold;
            invTitle.alignment = TextAlignmentOptions.Center;
            invTitle.color = new Color(1f, 0.85f, 0.3f);

            var closeBtnObj = CreateUIObject("CloseButton", invObj.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-15, -15), new Vector2(36, 36));
            var closeBg = closeBtnObj.AddComponent<Image>();
            closeBg.color = new Color(0.6f, 0.15f, 0.15f);
            var closeBtn = closeBtnObj.AddComponent<Button>();
            closeBtn.onClick.AddListener(() => invComp.ToggleInventory());
            var closeTextObj = CreateUIObject("CloseText", closeBtnObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var closeText = closeTextObj.AddComponent<TextMeshProUGUI>();
            closeText.text = "X";
            closeText.fontSize = 20;
            closeText.fontStyle = FontStyles.Bold;
            closeText.alignment = TextAlignmentOptions.Center;
            closeText.color = Color.white;

            var statsPanelObj = CreateUIObject("StatsPanel", invObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(25, -60), new Vector2(240, 360));
            var statsBg = statsPanelObj.AddComponent<Image>();
            statsBg.color = new Color(0.05f, 0.05f, 0.08f, 0.85f);
            var statsTextObj = CreateUIObject("StatsText", statsPanelObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-20, -20));
            invComp.statsText = statsTextObj.AddComponent<TextMeshProUGUI>();
            invComp.statsText.fontSize = 14;
            invComp.statsText.lineSpacing = 4f;
            invComp.statsText.color = new Color(0.85f, 0.9f, 1f);

            var equipPanelObj = CreateUIObject("EquipPanel", invObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(285, -60), new Vector2(260, 360));
            var equipBg = equipPanelObj.AddComponent<Image>();
            equipBg.color = new Color(0.05f, 0.05f, 0.08f, 0.85f);

            var equipHeaderObj = CreateUIObject("EquipHeader", equipPanelObj.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(240, 24));
            var equipHeader = equipHeaderObj.AddComponent<TextMeshProUGUI>();
            equipHeader.text = "TRANG BỊ & THÚ CƯNG";
            equipHeader.fontSize = 15;
            equipHeader.fontStyle = FontStyles.Bold;
            equipHeader.alignment = TextAlignmentOptions.Center;
            equipHeader.color = new Color(0.3f, 0.85f, 1f);

            invComp.weaponSlot = CreateSlotInPanel(equipPanelObj.transform, new Vector2(-70, 100), "Vũ Khí", slotPrefab);
            invComp.headSlot = CreateSlotInPanel(equipPanelObj.transform, new Vector2(0, 100), "Mũ", slotPrefab);
            invComp.chestSlot = CreateSlotInPanel(equipPanelObj.transform, new Vector2(70, 100), "Giáp", slotPrefab);
            invComp.bootsSlot = CreateSlotInPanel(equipPanelObj.transform, new Vector2(-70, 20), "Giày", slotPrefab);
            invComp.accessorySlot = CreateSlotInPanel(equipPanelObj.transform, new Vector2(0, 20), "Nhẫn", slotPrefab);
            invComp.bagSlot = CreateSlotInPanel(equipPanelObj.transform, new Vector2(70, 20), "Túi", slotPrefab);

            invComp.petSlots = new InventorySlotUI[3];
            invComp.petSlots[0] = CreateSlotInPanel(equipPanelObj.transform, new Vector2(-70, -60), "Pet 1", slotPrefab);
            invComp.petSlots[1] = CreateSlotInPanel(equipPanelObj.transform, new Vector2(0, -60), "Pet 2", slotPrefab);
            invComp.petSlots[2] = CreateSlotInPanel(equipPanelObj.transform, new Vector2(70, -60), "Pet 3", slotPrefab);

            var gridPanelObj = CreateUIObject("GridPanel", invObj.transform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(565, -60), new Vector2(310, 360));
            var gridBg = gridPanelObj.AddComponent<Image>();
            gridBg.color = new Color(0.05f, 0.05f, 0.08f, 0.85f);

            var gridHeaderObj = CreateUIObject("GridHeader", gridPanelObj.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -10), new Vector2(280, 24));
            var gridHeader = gridHeaderObj.AddComponent<TextMeshProUGUI>();
            gridHeader.text = "KHO ĐỒ BA LÔ (KÉO THẢ VẬT PHẨM)";
            gridHeader.fontSize = 15;
            gridHeader.fontStyle = FontStyles.Bold;
            gridHeader.alignment = TextAlignmentOptions.Center;
            gridHeader.color = new Color(0.4f, 1f, 0.6f);

            var gridContainer = CreateUIObject("GridContainer", gridPanelObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -15), new Vector2(280, 290));
            var gridLayout = gridContainer.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(62, 62);
            gridLayout.spacing = new Vector2(6, 6);
            gridLayout.childAlignment = TextAnchor.UpperCenter;
            invComp.backpackGridRoot = gridContainer.transform;

            var tooltipObj = CreateUIObject("TooltipRoot", invObj.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 15), new Vector2(850, 100));
            var ttBg = tooltipObj.AddComponent<Image>();
            ttBg.color = new Color(0.04f, 0.04f, 0.06f, 0.95f);
            invComp.tooltipRoot = tooltipObj;

            var ttTitleObj = CreateUIObject("TooltipTitle", tooltipObj.transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1), new Vector2(15, -10), new Vector2(-30, 24));
            invComp.tooltipTitle = ttTitleObj.AddComponent<TextMeshProUGUI>();
            invComp.tooltipTitle.fontSize = 16;
            invComp.tooltipTitle.fontStyle = FontStyles.Bold;
            invComp.tooltipTitle.color = new Color(1f, 0.85f, 0.2f);

            var ttDescObj = CreateUIObject("TooltipDesc", tooltipObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(15, -35), new Vector2(-30, -45));
            invComp.tooltipDesc = ttDescObj.AddComponent<TextMeshProUGUI>();
            invComp.tooltipDesc.fontSize = 13;
            invComp.tooltipDesc.color = new Color(0.8f, 0.85f, 0.9f);
            tooltipObj.SetActive(false);

            var ghostObj = CreateUIObject("DragGhost", canvasObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(50, 50));
            var ghostIcon = ghostObj.AddComponent<Image>();
            ghostIcon.color = new Color(1, 1, 1, 0.75f);
            ghostIcon.raycastTarget = false;
            invComp.dragGhost = ghostObj;
            invComp.dragGhostIcon = ghostIcon;
            ghostObj.SetActive(false);

            invObj.SetActive(false);

            // === 15. GAME OVER UI ===
            var goObj = CreateUIObject("GameOverModal", canvasObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var goBg = goObj.AddComponent<Image>();
            goBg.color = new Color(0.1f, 0.02f, 0.02f, 0.96f);
            var goComp = goObj.AddComponent<GameOverUI>();
            goComp.modalRoot = goObj;

            var goTitleObj = CreateUIObject("Title", goObj.transform, new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.75f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(800, 60));
            var goTitle = goTitleObj.AddComponent<TextMeshProUGUI>();
            goTitle.text = "💀 BẠN ĐÃ TỬ TRẬN! 💀";
            goTitle.fontSize = 42;
            goTitle.fontStyle = FontStyles.Bold;
            goTitle.alignment = TextAlignmentOptions.Center;
            goTitle.color = new Color(1f, 0.25f, 0.25f);

            var goStatsObj = CreateUIObject("StatsSummary", goObj.transform, new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.55f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(600, 160));
            goComp.statsSummaryText = goStatsObj.AddComponent<TextMeshProUGUI>();
            goComp.statsSummaryText.fontSize = 20;
            goComp.statsSummaryText.alignment = TextAlignmentOptions.Center;
            goComp.statsSummaryText.lineSpacing = 6f;
            goComp.statsSummaryText.color = new Color(0.9f, 0.9f, 0.95f);

            var restartBtnObj = CreateUIObject("RestartButton", goObj.transform, new Vector2(0.5f, 0.35f), new Vector2(0.5f, 0.35f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(260, 55));
            var rBtnImg = restartBtnObj.AddComponent<Image>();
            rBtnImg.color = new Color(0.2f, 0.65f, 0.35f);
            goComp.restartButton = restartBtnObj.AddComponent<Button>();

            var rTextObj = CreateUIObject("RestartText", restartBtnObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var rText = rTextObj.AddComponent<TextMeshProUGUI>();
            rText.text = "CHƠI LẠI (RESTART)";
            rText.fontSize = 20;
            rText.fontStyle = FontStyles.Bold;
            rText.alignment = TextAlignmentOptions.Center;
            rText.color = Color.white;

            goObj.SetActive(false);

            // 16. Lưu và nạp Scene
            string scenePath = "Assets/Scenes/MainGame.unity";
            EditorSceneManager.SaveScene(newScene, scenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeGameObject = playerObj;

            if (!Application.isBatchMode)
            {
                EditorUtility.DisplayDialog("Khởi Tạo Thành Công!",
                    "Toa tàu Dungeon 2D đã được dựng hoàn tất 100% giống bản Web!\n\n" +
                    "• Màn hình Bắt Đầu (Start Game / How to play / Credits): ĐÃ CÀI ĐẶT\n" +
                    "• Camera 2D theo dõi mượt mà nhân vật: ĐÃ CÀI ĐẶT\n" +
                    "• Lựa chọn vũ khí khởi đầu (Kiếm / Cung / Gậy): ĐÃ CÀI ĐẶT\n" +
                    "• Cửa thoát hiểm, Chuyển toa & Rương phần thưởng: ĐÃ CÀI ĐẶT\n" +
                    "• Tinh thể XP nam châm & Chọn 3 thẻ nâng cấp: ĐÃ CÀI ĐẶT\n" +
                    "• Túi đồ đầy đủ trang bị, 3 pet, ghép vũ khí (phím B): ĐÃ CÀI ĐẶT\n" +
                    "• Quái vật, bắn đạn, thanh máu nổi & sát thương nhảy số: ĐÃ CÀI ĐẶT\n\n" +
                    "Bây giờ bạn chỉ cần bấm nút Play (▶) để bắt đầu chiến đấu!",
                    "Bắt Đầu Chơi");
            }
        }

        private static GameObject CreateUIObject(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot, Vector2 anchoredPos, Vector2 sizeDelta)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = sizeDelta;
            return obj;
        }

        private static Button CreateMenuButton(Transform parent, Vector2 pos, string text, Color bgColor, float w, float h)
        {
            var btnObj = CreateUIObject("Btn", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(w, h));
            var img = btnObj.AddComponent<Image>();
            img.color = bgColor;
            var btn = btnObj.AddComponent<Button>();

            var txtObj = CreateUIObject("Text", btnObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var tmp = txtObj.AddComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 17;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;

            return btn;
        }

        private static Button CreateWeaponCard(Transform parent, Vector2 pos, string title, string desc, string stats, out TextMeshProUGUI titleTxt, out TextMeshProUGUI descTxt, out TextMeshProUGUI statsTxt)
        {
            var cardObj = CreateUIObject("Card", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(270, 410));
            var cardImg = cardObj.AddComponent<Image>();
            cardImg.color = new Color(0.12f, 0.45f, 0.75f, 0.95f);
            var btn = cardObj.AddComponent<Button>();

            var innerObj = CreateUIObject("Inner", cardObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-6, -6));
            var innerImg = innerObj.AddComponent<Image>();
            innerImg.color = new Color(0.06f, 0.08f, 0.13f, 0.98f);
            innerImg.raycastTarget = false;

            // 1. Tiêu đề
            var tObj = CreateUIObject("Title", innerObj.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(250, 44));
            titleTxt = tObj.AddComponent<TextMeshProUGUI>();
            titleTxt.text = title;
            titleTxt.fontSize = 18;
            titleTxt.fontStyle = FontStyles.Bold;
            titleTxt.alignment = TextAlignmentOptions.Center;
            titleTxt.color = new Color(0.38f, 0.82f, 1f);
            titleTxt.raycastTarget = false;

            // 2. Khung Icon Badge
            var badgeObj = CreateUIObject("WeaponBadgeContainer", innerObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 78), new Vector2(68, 68));
            var badgeImg = badgeObj.AddComponent<Image>();
            badgeImg.color = new Color(0.08f, 0.16f, 0.24f, 0.95f);
            badgeImg.raycastTarget = false;

            // 3. Khung Mô tả & Thông số chuyên biệt
            var descBoxObj = CreateUIObject("WeaponDescPanelFrame", innerObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -28), new Vector2(246, 126));
            var descBoxImg = descBoxObj.AddComponent<Image>();
            descBoxImg.color = new Color(0.03f, 0.05f, 0.09f, 0.94f);
            descBoxImg.raycastTarget = false;

            var dObj = CreateUIObject("Desc", descBoxObj.transform, new Vector2(0, 0.45f), new Vector2(1, 1), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-16, -6));
            descTxt = dObj.AddComponent<TextMeshProUGUI>();
            descTxt.text = desc;
            descTxt.fontSize = 14;
            descTxt.alignment = TextAlignmentOptions.Center;
            descTxt.color = new Color(0.92f, 0.94f, 0.97f);
            descTxt.raycastTarget = false;

            var sObj = CreateUIObject("Stats", descBoxObj.transform, new Vector2(0, 0), new Vector2(1, 0.45f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-16, -6));
            statsTxt = sObj.AddComponent<TextMeshProUGUI>();
            statsTxt.text = stats;
            statsTxt.fontSize = 13.5f;
            statsTxt.fontStyle = FontStyles.Bold;
            statsTxt.alignment = TextAlignmentOptions.Center;
            statsTxt.color = new Color(0.3f, 1f, 0.6f);
            statsTxt.raycastTarget = false;

            // 4. Nút bấm đáy
            var btnSub = CreateUIObject("BtnLabel", innerObj.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 15), new Vector2(236, 38));
            var bSubImg = btnSub.AddComponent<Image>();
            bSubImg.color = new Color(0.08f, 0.48f, 0.78f);
            bSubImg.raycastTarget = false;
            var bSubTextObj = CreateUIObject("Text", btnSub.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var bSubText = bSubTextObj.AddComponent<TextMeshProUGUI>();
            bSubText.text = "CHỌN VŨ KHÍ";
            bSubText.fontSize = 15;
            bSubText.fontStyle = FontStyles.Bold;
            bSubText.alignment = TextAlignmentOptions.Center;
            bSubText.color = Color.white;
            bSubText.raycastTarget = false;

            return btn;
        }

        private static Button CreateLevelUpCard(Transform parent, Vector2 pos, out TextMeshProUGUI titleTxt, out TextMeshProUGUI descTxt, out Image borderImg)
        {
            var cardObj = CreateUIObject("LevelCard", parent, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, new Vector2(270, 410));
            borderImg = cardObj.AddComponent<Image>();
            borderImg.color = new Color(0.06f, 0.73f, 0.51f);
            var btn = cardObj.AddComponent<Button>();

            var innerObj = CreateUIObject("Inner", cardObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-6, -6));
            var innerImg = innerObj.AddComponent<Image>();
            innerImg.color = new Color(0.06f, 0.08f, 0.13f, 0.98f);
            innerImg.raycastTarget = false;

            // 1. Tiêu đề thẻ
            var tObj = CreateUIObject("Title", innerObj.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0, -12), new Vector2(250, 44));
            titleTxt = tObj.AddComponent<TextMeshProUGUI>();
            titleTxt.fontSize = 18;
            titleTxt.fontStyle = FontStyles.Bold;
            titleTxt.alignment = TextAlignmentOptions.Center;
            titleTxt.color = Color.white;
            titleTxt.raycastTarget = false;

            // 2. Khung Icon Badge
            var badgeObj = CreateUIObject("IconBadgeContainer", innerObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 78), new Vector2(68, 68));
            var badgeImg = badgeObj.AddComponent<Image>();
            badgeImg.color = new Color(0.08f, 0.15f, 0.18f, 0.95f);
            badgeImg.raycastTarget = false;

            // 3. Khung Mô tả riêng biệt
            var descBoxObj = CreateUIObject("DescPanelFrame", innerObj.transform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -28), new Vector2(246, 126));
            var descBoxImg = descBoxObj.AddComponent<Image>();
            descBoxImg.color = new Color(0.03f, 0.05f, 0.09f, 0.94f);
            descBoxImg.raycastTarget = false;

            var dObj = CreateUIObject("Desc", descBoxObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(-20, -16));
            descTxt = dObj.AddComponent<TextMeshProUGUI>();
            descTxt.fontSize = 14.5f;
            descTxt.alignment = TextAlignmentOptions.Center;
            descTxt.color = new Color(0.92f, 0.94f, 0.97f);
            descTxt.raycastTarget = false;

            // 4. Nút bấm đáy
            var selectObj = CreateUIObject("SelectBtn", innerObj.transform, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0, 15), new Vector2(236, 38));
            var sImg = selectObj.AddComponent<Image>();
            sImg.color = new Color(0.08f, 0.58f, 0.35f);
            sImg.raycastTarget = false;
            var sTextObj = CreateUIObject("Text", selectObj.transform, Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
            var sText = sTextObj.AddComponent<TextMeshProUGUI>();
            sText.text = "CHỌN NÂNG CẤP";
            sText.fontSize = 15;
            sText.fontStyle = FontStyles.Bold;
            sText.alignment = TextAlignmentOptions.Center;
            sText.color = Color.white;
            sText.raycastTarget = false;

            return btn;
        }

        private static InventorySlotUI CreateSlotInPanel(Transform parent, Vector2 pos, string label, GameObject slotPrefab)
        {
            var slotObj = Object.Instantiate(slotPrefab, parent);
            var rt = slotObj.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;

            var labelObj = CreateUIObject("Label", slotObj.transform, new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(0.5f, 0), new Vector2(0, 4), new Vector2(80, 16));
            var tmp = labelObj.AddComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = 11;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.7f, 0.75f, 0.85f);

            return slotObj.GetComponent<InventorySlotUI>();
        }

        private static Sprite CreateColoredSprite(string name, int width, int height, Color fill, Color border)
        {
            string dir = "Assets/Art/Sprites";
            string path = $"{dir}/{name}.png";

            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    bool isBorder = (x == 0 || x == width - 1 || y == 0 || y == height - 1);
                    tex.SetPixel(x, y, isBorder ? border : fill);
                }
            }
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 16;
                importer.filterMode = FilterMode.Point;
                TextureImporterSettings settings = new TextureImporterSettings();
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static void CreateWallWithSprite(Transform parent, string name, Vector2 pos, Vector2 size, Sprite sprite)
        {
            var wall = new GameObject(name);
            try { wall.tag = "Wall"; } catch { }
            wall.transform.parent = parent;
            wall.transform.position = pos;
            var sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = size;
            sr.sortingOrder = 1;
            var col = wall.AddComponent<BoxCollider2D>();
            col.size = size;
        }

        private static void CreateObstacle(Transform parent, string name, Vector2 pos, Sprite sprite, float w, float h)
        {
            var obs = new GameObject(name);
            try { obs.tag = "Obstacle"; } catch { }
            obs.transform.parent = parent;
            obs.transform.position = pos;
            var sr = obs.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.drawMode = SpriteDrawMode.Tiled;
            sr.size = new Vector2(w, h);
            sr.sortingOrder = 2;
            var col = obs.AddComponent<BoxCollider2D>();
            col.size = new Vector2(w, h);
        }

        private static Transform CreatePoint(Transform parent, string name, Vector2 pos)
        {
            var p = new GameObject(name);
            p.transform.parent = parent;
            p.transform.position = pos;
            return p.transform;
        }
    }
}
#endif
