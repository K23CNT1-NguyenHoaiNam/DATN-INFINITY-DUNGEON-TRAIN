using System;
using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Entities;
using InfiniteDungeon.UI;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.Dungeon
{
    /// <summary>
    /// CarriageManager drives the pure Endless Run dungeon loop.
    /// Uses CarriageGenerator2D to build procedural carriages,
    /// spawns wave enemies with accurate scaling formulas from BalancingDatabase,
    /// triggers reward chest with weapon durability priority, and opens the exit door.
    /// </summary>
    public class CarriageManager : MonoBehaviour
    {
        public static CarriageManager Instance { get; private set; }

        public int currentCarriage = 1;
        public int currentWave = 1;
        public int totalWaves = 3;
        public bool isBossCarriage = false;
        public bool isRestCarriage = false;
        private int _lastRestCarriageCleared = 0;
        private List<GameObject> _restStationObjects = new List<GameObject>();

        public GameObject enemyPrefab;
        public GameObject chestPrefab;
        public GameObject exitDoor;
        public CarriageGenerator2D generator;
        public Transform[] spawnPoints;

        private List<EnemyController2D> _activeEnemies = new List<EnemyController2D>();
        public IReadOnlyList<EnemyController2D> ActiveEnemies => _activeEnemies;

        private Vector2[] _cachedSpawnPositions;
        private bool _isSpawningWave = false;
        private bool _isCarriageCleared = false;
        private bool _isWaveTransitioning = false;
        private GameObject _activeChest;
        private System.Random _rng = new System.Random();

        public event Action OnCarriageCleared;
        public event Action<int> OnCarriageStarted;

        public enum RestStationKind
        {
            MERCHANT_SHOP = 0,
            DWARF_FORGE = 1,
            WISHING_WELL = 2
        }

        private RestStationKind _lastRestStationKind = (RestStationKind)(-1);

        private void Awake()
        {
            Instance = this;
            if (generator == null)
            {
                generator = GetComponent<CarriageGenerator2D>() ?? FindObjectOfType<CarriageGenerator2D>() ?? gameObject.AddComponent<CarriageGenerator2D>();
            }
            if (enemyPrefab == null) enemyPrefab = Resources.Load<GameObject>("Prefabs/Enemy_Crawler") ?? Resources.Load<GameObject>("Prefabs/BasicEnemy");
            if (chestPrefab == null) chestPrefab = Resources.Load<GameObject>("Prefabs/RewardChest");
        }

        private void Start()
        {
            StartCarriage(currentCarriage);
        }

        public void StartCarriage(int carriage)
        {
            CancelInvoke(nameof(SpawnNextWave));
            _isCarriageCleared = false;
            _isWaveTransitioning = false;
            _isSpawningWave = false;
            isRestCarriage = false;

            // 0. Dọn dẹp sạch sẽ toàn bộ vật phẩm sàn, rương, đạn thừa VÀ các trạm Toa Nghỉ (nếu có)
            CleanupRestStations();
            CleanupCarriageDrops();

            if (carriage <= 1)
            {
                CarriageGenerator2D.ResetBiomeMap();
            }

            currentCarriage = carriage;
            isBossCarriage = (carriage % BalancingDatabase.BOSS_INTERVAL == 0);
            currentWave = 1;
            totalWaves = isBossCarriage ? 1 : Mathf.Min(6, 2 + carriage / 3);

            // 1. Procedural carriage layout generation
            if (generator == null)
            {
                generator = GetComponent<CarriageGenerator2D>() ?? FindObjectOfType<CarriageGenerator2D>() ?? gameObject.AddComponent<CarriageGenerator2D>();
            }

            var template = RoomDatabase.SelectRoomTemplate(carriage, _rng);
            _cachedSpawnPositions = generator.BuildCarriage(template, carriage);

            if (generator.ExitDoorTrigger != null)
            {
                exitDoor = generator.ExitDoorTrigger.gameObject;
                generator.ExitDoorTrigger.SetDoorOpen(false);
            }

            // 2. Position player at carriage entry point
            var player = PlayerController2D.Instance;
            if (player != null)
            {
                player.transform.position = generator.CurrentEntryPosition;
                if (player.Run != null)
                {
                    player.Run.currentCarriage = currentCarriage;
                }
            }

            // 3. UI Wave Banner with Biome Concept Theme Title
            if (HUDManager.Instance != null)
            {
                var biome = CarriageGenerator2D.GetBiomeForCarriage(carriage);
                string biomeTitle = CarriageGenerator2D.GetBiomeTitle(biome);
                string label = isBossCarriage
                    ? $"TOA {carriage}: {biomeTitle}\n<color=#FF4444>ĐẠI CHIẾN TRÙM CUỐI (BOSS)!</color>"
                    : $"TOA {carriage}: {biomeTitle}\n<color=#FFAA33>ĐỢT 1/{totalWaves}</color>";
                HUDManager.Instance.ShowWaveBanner(label);
            }

            OnCarriageStarted?.Invoke(currentCarriage);

            // BGM Feedback: Chuyển đổi nhạc nền Dungeon hoặc Boss
            if (isBossCarriage)
            {
                AudioManager.Instance?.PlayBossMusic();
            }
            else
            {
                AudioManager.Instance?.PlayDungeonMusic();
            }

            // 4. Spawn first wave
            SpawnWave(currentWave);
        }

        public void SpawnWave(int waveNumber)
        {
            _isSpawningWave = true;
            _activeEnemies.Clear();

            var diff = BalancingDatabase.GetDifficultyForCarriage(currentCarriage);
            var currentBiome = CarriageGenerator2D.GetBiomeForCarriage(currentCarriage);
            var squad = GetSquadForBiome(currentBiome);
            var spawnedPositions = new List<Vector2>();

            if (isBossCarriage)
            {
                // Spawn Boss CHỈ THEO ĐÚNG CHỦ ĐỀ CỦA TOA HIỆN TẠI
                EnemyType bossType = PickThemedBossType(currentBiome);
                SpawnEnemy(bossType, new Vector2(0f, 6f), diff, true);

                // Quái lâu la phụ tá Boss xuất hiện phân bổ ngẫu nhiên rộng khắp sàn tàu
                int minionCount = 3 + Mathf.Min(8, currentCarriage / 2);
                for (int i = 0; i < minionCount; i++)
                {
                    EnemyType minionType = PickThemedEnemyType(currentBiome, i, minionCount, diff.eliteChance * 0.5f);
                    Vector2 pos = GetRandomCarriageSpawnPosition(spawnedPositions);
                    SpawnEnemy(minionType, pos, diff, false);
                }
            }
            else
            {
                // =========================================================================
                // QUÁI THEO TỪNG WAVE: XUẤT HIỆN NGẪU NHIÊN Ở MỌI NƠI TRÊN BẢN ĐỒ
                // Đầy đủ mọi vai trò (Tank, Melee, Ranged, Caster, Support) nhưng phân tán
                // tự nhiên, không bị gom cụm hay cố định một chỗ gây đè chồng lên nhau.
                // =========================================================================
                int baseCount = 4 + (waveNumber - 1) * 3 + Mathf.FloorToInt((currentCarriage - 1) * 2.2f);
                int totalCount = Mathf.Clamp(Mathf.RoundToInt(baseCount * diff.countMultiplier), 4, 35);

                for (int i = 0; i < totalCount; i++)
                {
                    EnemyType type = PickThemedEnemyType(currentBiome, i, totalCount, diff.eliteChance);
                    Vector2 pos = GetRandomCarriageSpawnPosition(spawnedPositions);
                    SpawnEnemy(type, pos, diff, false);
                }
            }

            if (HUDManager.Instance != null && !isBossCarriage)
            {
                HUDManager.Instance.ShowWaveBanner($"ĐỢT {waveNumber}/{totalWaves} XUẤT HIỆN!");
            }

            _isSpawningWave = false;
        }

        /// <summary>
        /// </summary>
        private Vector2 GetRandomCarriageSpawnPosition(List<Vector2> existingPositions)
        {
            Vector2 playerPos = PlayerController2D.Instance != null
                ? (Vector2)PlayerController2D.Instance.transform.position
                : new Vector2(0f, -8f);

            // Chia sàn toa thành lưới 3x4 vùng để quái tản đều khắp toa, không chụm vào giữa
            float minX = -4.8f, maxX = 4.8f;
            float minY = -9.8f, maxY = 10.2f;
            float[] minSeps = { 2.4f, 1.75f, 1.25f };

            foreach (float sep in minSeps)
            {
                for (int attempt = 0; attempt < 24; attempt++)
                {
                    int sectorIdx = (existingPositions.Count + attempt) % 12;
                    int col = sectorIdx % 3;
                    int row = sectorIdx / 3;
                    float sx0 = Mathf.Lerp(minX, maxX, col / 3f) + 0.25f;
                    float sx1 = Mathf.Lerp(minX, maxX, (col + 1) / 3f) - 0.25f;
                    float sy0 = Mathf.Lerp(minY, maxY, row / 4f) + 0.25f;
                    float sy1 = Mathf.Lerp(minY, maxY, (row + 1) / 4f) - 0.25f;

                    Vector2 candidate = new Vector2(UnityEngine.Random.Range(sx0, sx1), UnityEngine.Random.Range(sy0, sy1));

                    if (Vector2.Distance(candidate, playerPos) < 3.6f) continue;

                    bool tooClose = false;
                    for (int j = 0; j < existingPositions.Count; j++)
                    {
                        if (Vector2.Distance(candidate, existingPositions[j]) < sep)
                        {
                            tooClose = true;
                            break;
                        }
                    }

                    if (!tooClose)
                    {
                        existingPositions.Add(candidate);
                        return candidate;
                    }
                }
            }

            // Fallback thông minh: chọn điểm có khoảng cách nhỏ nhất tới các quái khác là lớn nhất
            Vector2 bestPos = new Vector2(UnityEngine.Random.Range(minX, maxX), UnityEngine.Random.Range(minY, maxY));
            float bestScore = -1f;
            for (int k = 0; k < 16; k++)
            {
                Vector2 c = new Vector2(UnityEngine.Random.Range(minX, maxX), UnityEngine.Random.Range(minY, maxY));
                if (Vector2.Distance(c, playerPos) < 3.0f) continue;
                float nearest = float.MaxValue;
                for (int j = 0; j < existingPositions.Count; j++)
                    nearest = Mathf.Min(nearest, Vector2.Distance(c, existingPositions[j]));
                if (nearest > bestScore)
                {
                    bestScore = nearest;
                    bestPos = c;
                }
            }
            existingPositions.Add(bestPos);
            return bestPos;
        }

        private void SpawnEnemy(EnemyType type, Vector2 position, BalancingDatabase.DifficultyParams diff, bool isBoss)
        {
            if (enemyPrefab == null) enemyPrefab = Resources.Load<GameObject>("Prefabs/Enemy_Crawler") ?? Resources.Load<GameObject>("Prefabs/BasicEnemy");
            if (enemyPrefab == null) return;

            var obj = Instantiate(enemyPrefab, position, Quaternion.identity);
            obj.name = isBoss ? $"Boss_{type}" : $"Enemy_{type}";
            var enemy = obj.GetComponent<EnemyController2D>();
            if (enemy != null)
            {
                var stats = EnemyDatabase.GetScaledStats(type, currentCarriage, currentWave);
                stats.isBoss = isBoss;
                stats.hp = Mathf.RoundToInt(stats.hp * (isBoss ? BalancingDatabase.BOSS_HP_MULTIPLIER : 1f));
                stats.contactDamage = Mathf.Max(1, Mathf.RoundToInt(stats.contactDamage * (isBoss ? BalancingDatabase.BOSS_DAMAGE_MULTIPLIER : 1f)));
                stats.speed = stats.speed * diff.speedMultiplier;

                enemy.Initialize(stats);
                enemy.OnDeath += OnEnemyKilled;
                _activeEnemies.Add(enemy);
            }
        }

        public void RegisterSpawnedEnemy(EnemyController2D enemy)
        {
            if (enemy != null && !_activeEnemies.Contains(enemy))
            {
                enemy.OnDeath += OnEnemyKilled;
                _activeEnemies.Add(enemy);
            }
        }

        private float _enemyCheckTimer = 0f;

        private void Update()
        {
            if (Time.timeScale <= 0f) return;
            _enemyCheckTimer += Time.deltaTime;
            if (_enemyCheckTimer >= 1.0f)
            {
                _enemyCheckTimer = 0f;
                CheckWaveCleared();
            }
        }

        private void OnEnemyKilled(EnemyController2D enemy)
        {
            if (enemy != null)
            {
                _activeEnemies.Remove(enemy);
            }
            CheckWaveCleared();
        }

        public void CheckWaveCleared()
        {
            if (_isSpawningWave || _isWaveTransitioning || _isCarriageCleared) return;

            _activeEnemies.RemoveAll(e => e == null || !e.IsAlive);
            if (_activeEnemies.Count == 0)
            {
                if (currentWave < totalWaves)
                {
                    _isWaveTransitioning = true;
                    currentWave++;
                    CancelInvoke(nameof(SpawnNextWave));
                    Invoke(nameof(SpawnNextWave), 3.0f);
                    if (HUDManager.Instance != null)
                    {
                        HUDManager.Instance.ShowWaveBanner($"ĐỢT {currentWave}/{totalWaves} XUẤT HIỆN SAU 3 GIÂY...");
                    }
                }
                else
                {
                    OnCarriageClear();
                }
            }
        }

        private void SpawnNextWave()
        {
            _isWaveTransitioning = false;
            SpawnWave(currentWave);
        }

        private void OnCarriageClear()
        {
            if (_isCarriageCleared) return;
            _isCarriageCleared = true;
            _isWaveTransitioning = false;


            AudioManager.Instance?.PlayCarriageCleared();
            if (isBossCarriage)
            {
                AudioManager.Instance?.PlayDungeonMusic();
            }

            // 1. Unlock Exit Door
            if (generator != null && generator.ExitDoorTrigger != null)
            {
                generator.ExitDoorTrigger.SetDoorOpen(true);
            }
            else if (exitDoor != null)
            {
                var trig = exitDoor.GetComponent<CarriageDoorTrigger2D>();
                if (trig != null) trig.SetDoorOpen(true);
                else exitDoor.SetActive(true);
            }

            // 2. Spawn Reward Chest in the middle of carriage
            if (chestPrefab == null) chestPrefab = Resources.Load<GameObject>("Prefabs/RewardChest");
            if (chestPrefab != null && _activeChest == null)
            {
                _activeChest = Instantiate(chestPrefab, new Vector3(0f, 2f, 0f), Quaternion.identity);
                var rewardChest = _activeChest.GetComponent<RewardChest2D>();
                if (rewardChest != null) rewardChest.SetBossChest(isBossCarriage);
            }

            if (HUDManager.Instance != null)
            {
                HUDManager.Instance.ShowWaveBanner("TOA ĐÃ DỌN SẠCH! MỞ RƯƠNG VÀ BƯỚC QUA CỬA!");
            }

            OnCarriageCleared?.Invoke();
        }

        public void AdvanceToNextCarriage()
        {
            CancelInvoke(nameof(SpawnNextWave));
            _isCarriageCleared = false;
            _isWaveTransitioning = false;
            _isSpawningWave = false;

            // Clean up uncollected loot, chests and projectiles from previous carriage
            CleanupCarriageDrops();

            // Update run record (chỉ cộng số toa đã vượt khi rời toa chiến đấu, không cộng đúp cho Toa Nghỉ)
            var player = PlayerController2D.Instance;
            if (!isRestCarriage && player != null && player.Run != null)
            {
                player.Run.carriagesCleared++;
            }


            if (isRestCarriage)
            {
                isRestCarriage = false;
                CleanupRestStations();
                StartCarriage(currentCarriage + 1);
                return;
            }


            if (!isRestCarriage && (currentCarriage % 10 == 5) && _lastRestCarriageCleared != currentCarriage)
            {
                _lastRestCarriageCleared = currentCarriage;
                StartRestCarriage();
                return;
            }


            StartCarriage(currentCarriage + 1);
        }

        public void StartRestCarriage()
        {
            CancelInvoke(nameof(SpawnNextWave));
            _isCarriageCleared = true;
            _isWaveTransitioning = false;
            _isSpawningWave = false;
            isRestCarriage = true;
            isBossCarriage = false;

            CleanupRestStations();
            CleanupCarriageDrops();

            if (generator == null)
            {
                generator = GetComponent<CarriageGenerator2D>() ?? FindObjectOfType<CarriageGenerator2D>() ?? gameObject.AddComponent<CarriageGenerator2D>();
            }

            var template = RoomDatabase.RestRoom;
            _cachedSpawnPositions = generator.BuildCarriage(template, currentCarriage);

            if (generator.ExitDoorTrigger != null)
            {
                exitDoor = generator.ExitDoorTrigger.gameObject;
                generator.ExitDoorTrigger.SetDoorOpen(true);


                var portalObj = new GameObject("Deco_AncientPortal", typeof(SpriteRenderer));
                portalObj.transform.position = (Vector3)generator.CurrentExitPosition + new Vector3(0, -0.2f, 0);
                var portalSr = portalObj.GetComponent<SpriteRenderer>();
                portalSr.sprite = RestCarriageVisuals.GetAncientPortalSprite();
                portalSr.sortingOrder = 3;
                _restStationObjects.Add(portalObj);
            }

            var player = PlayerController2D.Instance;
            if (player != null)
            {
                player.transform.position = generator.CurrentEntryPosition;
            }

            // =========================================================================
            // LUÂN PHIÊN NGẪU NHIÊN 1 TRONG 3 CHỨC NĂNG CHO TOA NGHỈ 
            // =========================================================================
            var availableStations = new List<RestStationKind> {
                RestStationKind.MERCHANT_SHOP,
                RestStationKind.DWARF_FORGE,
                RestStationKind.WISHING_WELL
            };
            if (_lastRestStationKind >= 0 && availableStations.Contains(_lastRestStationKind))
            {
                availableStations.Remove(_lastRestStationKind);
            }
            RestStationKind chosenStation = availableStations[UnityEngine.Random.Range(0, availableStations.Count)];
            _lastRestStationKind = chosenStation;

            switch (chosenStation)
            {
                case RestStationKind.MERCHANT_SHOP:
                {
                    // Thảm nhung tím trung tâm
                    var shopRug = new GameObject("Rug_MerchantShop", typeof(SpriteRenderer));
                    shopRug.transform.position = new Vector3(0f, 0.8f, 0f);
                    var shopRugSr = shopRug.GetComponent<SpriteRenderer>();
                    shopRugSr.sprite = RestCarriageVisuals.GetPurpleCarpetSprite();
                    shopRugSr.sortingOrder = 1;
                    shopRug.transform.localScale = new Vector3(1.6f, 1.4f, 1f);
                    _restStationObjects.Add(shopRug);

                    // Trạm Cửa hàng Thương nhân bí ẩn
                    var shopObj = new GameObject("Station_MerchantShop", typeof(BoxCollider2D), typeof(SpriteRenderer), typeof(MerchantShopStation2D));
                    shopObj.transform.position = new Vector3(0f, 1.6f, 0f);
                    var shopCol = shopObj.GetComponent<BoxCollider2D>();
                    if (shopCol != null) { shopCol.isTrigger = true; shopCol.size = new Vector2(4.8f, 3.2f); }
                    _restStationObjects.Add(shopObj);

                    if (HUDManager.Instance != null)
                    {
                        HUDManager.Instance.ShowWaveBanner($"TOA NGHỈ THƯỢNG LƯU (GIỮA TOA {currentCarriage} VÀ {currentCarriage + 1})\n<color=#C084FC>CỬA HÀNG THƯƠNG NHÂN BÍ ẨN</color>");
                    }
                    break;
                }
                case RestStationKind.DWARF_FORGE:
                {
                    // Thảm rèn đúc trung tâm
                    var forgeRug = new GameObject("Rug_DwarfForge", typeof(SpriteRenderer));
                    forgeRug.transform.position = new Vector3(0f, 0.8f, 0f);
                    var forgeRugSr = forgeRug.GetComponent<SpriteRenderer>();
                    forgeRugSr.sprite = RestCarriageVisuals.GetSmithyCarpetSprite();
                    forgeRugSr.sortingOrder = 1;
                    forgeRug.transform.localScale = new Vector3(1.6f, 1.4f, 1f);
                    _restStationObjects.Add(forgeRug);

                    // Trạm Lò rèn Người Lùn
                    var forgeObj = new GameObject("Station_DwarfForge", typeof(BoxCollider2D), typeof(SpriteRenderer), typeof(DwarfForgeStation2D));
                    forgeObj.transform.position = new Vector3(0f, 1.2f, 0f);
                    var forgeCol = forgeObj.GetComponent<BoxCollider2D>();
                    if (forgeCol != null) { forgeCol.isTrigger = true; forgeCol.size = new Vector2(4.0f, 3.2f); }
                    _restStationObjects.Add(forgeObj);

                    if (HUDManager.Instance != null)
                    {
                        HUDManager.Instance.ShowWaveBanner($"TOA NGHỈ THƯỢNG LƯU (GIỮA TOA {currentCarriage} VÀ {currentCarriage + 1})\n<color=#FB923C>LÒ RÈN NGƯỜI LÙN THẦN BÍ</color>");
                    }
                    break;
                }
                case RestStationKind.WISHING_WELL:
                {
                    // Thảm nước thần trung tâm
                    var wellRug = new GameObject("Rug_WishingWell", typeof(SpriteRenderer));
                    wellRug.transform.position = new Vector3(0f, 0.8f, 0f);
                    var wellRugSr = wellRug.GetComponent<SpriteRenderer>();
                    wellRugSr.sprite = RestCarriageVisuals.GetRuneCarpetSprite();
                    wellRugSr.sortingOrder = 1;
                    wellRug.transform.localScale = new Vector3(1.6f, 1.6f, 1f);
                    _restStationObjects.Add(wellRug);

                    // Trạm Giếng ước nguyện
                    var wellObj = new GameObject("Station_WishingWell", typeof(CircleCollider2D), typeof(SpriteRenderer), typeof(WishingWellStation2D));
                    wellObj.transform.position = new Vector3(0f, 0.8f, 0f);
                    var wellCol = wellObj.GetComponent<CircleCollider2D>();
                    if (wellCol != null) { wellCol.isTrigger = true; wellCol.radius = 2.4f; }
                    _restStationObjects.Add(wellObj);

                    if (HUDManager.Instance != null)
                    {
                        HUDManager.Instance.ShowWaveBanner($"TOA NGHỈ THƯỢNG LƯU (GIỮA TOA {currentCarriage} VÀ {currentCarriage + 1})\n<color=#38BDF8>GIẾNG ƯỚC NGUYỆN MA THUẬT</color>");
                    }
                    break;
                }
            }
        }

        /// <summary>
        /// </summary>
        public void CleanupRestStations()
        {
            if (DwarfForgeUI.IsAnyOpen) DwarfForgeUI.Instance.CloseForge();
            if (MerchantShopUI.IsAnyOpen) MerchantShopUI.Instance.CloseShop();

            if (_restStationObjects != null)
            {
                for (int i = _restStationObjects.Count - 1; i >= 0; i--)
                {
                    if (_restStationObjects[i] != null)
                    {
                        Destroy(_restStationObjects[i]);
                    }
                }
                _restStationObjects.Clear();
            }

            var shops = FindObjectsOfType<MerchantShopStation2D>();
            foreach (var s in shops) if (s != null) Destroy(s.gameObject);

            var forges = FindObjectsOfType<DwarfForgeStation2D>();
            foreach (var f in forges) if (f != null) Destroy(f.gameObject);

            var wells = FindObjectsOfType<WishingWellStation2D>();
            foreach (var w in wells) if (w != null) Destroy(w.gameObject);

            string[] names = {
                "Rug_MerchantShop", "Rug_DwarfForge", "Rug_WishingWell",
                "Deco_AncientPortal", "Station_MerchantShop", "Station_DwarfForge",
                "Station_WishingWell"
            };
            foreach (var n in names)
            {
                var go = GameObject.Find(n);
                if (go != null) Destroy(go);
            }
        }

        public void CleanupCarriageDrops()
        {
            // Tự động dọn sạch các trạm Toa Nghỉ nếu không còn ở Toa Nghỉ
            if (!isRestCarriage)
            {
                CleanupRestStations();
            }

            // 1. Destroy unpicked floor items (weapons, gear, runes, food)
            var floorItems = FindObjectsOfType<FloorItemPickup2D>();
            foreach (var item in floorItems)
            {
                if (item != null) Destroy(item.gameObject);
            }

            // 2. Destroy unpicked health pickups and XP
            var healthPickups = FindObjectsOfType<HealthPickup2D>();
            foreach (var hp in healthPickups)
            {
                if (hp != null) Destroy(hp.gameObject);
            }

            var xpPickups = FindObjectsOfType<XPPickup2D>();
            foreach (var xp in xpPickups)
            {
                if (xp != null) Destroy(xp.gameObject);
            }

            // 3. Destroy chests
            if (_activeChest != null)
            {
                Destroy(_activeChest);
                _activeChest = null;
            }
            var allChests = FindObjectsOfType<RewardChest2D>();
            foreach (var c in allChests)
            {
                if (c != null) Destroy(c.gameObject);
            }

            // 4. Clean up any lingering projectiles
            var projectiles = FindObjectsOfType<Combat.Projectile2D>();
            foreach (var p in projectiles)
            {
                if (p != null) Destroy(p.gameObject);
            }
        }

        /// <summary>
        /// Hệ thống Nhóm Quái Vật (EnemyPool): Cho phép 1 vai trò (Tank, Melee, Ranged, Caster, Support)
        /// chứa 1 quái đơn lẻ HOẶC một danh sách nhiều quái khác nhau!
        /// - Viết 1 quái: melee = EnemyType.DIRE_WOLF
        /// - Viết nhiều quái: melee = new[] { EnemyType.DIRE_WOLF, EnemyType.HEADMAN }
        /// </summary>
        public struct EnemyPool
        {
            public EnemyType[] types;

            public EnemyPool(params EnemyType[] types)
            {
                this.types = types;
            }

            public static implicit operator EnemyPool(EnemyType single) => new EnemyPool(single);
            public static implicit operator EnemyPool(EnemyType[] array) => new EnemyPool(array);

            public EnemyType PickRandom(System.Random rng)
            {
                if (types == null || types.Length == 0) return EnemyType.CRAWLER;
                return types[rng.Next(0, types.Length)];
            }
        }

        public struct BiomeRoleSquad
        {
            public EnemyPool tank;       // TANK_SHIELD: Đỡ đòn phía trước (Người đá, Cua sắt, Vượn tuyết, Kỵ sĩ xương, Golem dung nham)
            public EnemyPool melee;      // MELEE_DPS: Cận chiến áp sát (Sói rừng, Thủy thủ, Sói băng, Bí ngô, Bọ dung nham, v.v.)
            public EnemyPool ranged;     // RANGED_SNIPER: Bắn tỉa tầm xa (Thổ dân phi lao, Cá nóc bắn gai, Bọ tinh thể, Cung thủ xương, Quỷ lửa)
            public EnemyPool caster;     // CASTER_AOE: Niệm phép diện rộng (Kỳ giông gai độc, Thủy tinh biển, Pháp sư băng, Hồn ma u linh, Giáo sĩ hắc hỏa)
            public EnemyPool support;    // BUFFER_SUPPORT / SUMMONER: Hỗ trợ / Triệu hồi (Shaman, Thủy quái phân bào, Thiết kỵ băng, Dơi quỷ, Slime dung nham)
        }

        private BiomeRoleSquad GetSquadForBiome(BiomeTheme biome)
        {
            return biome switch
            {
                BiomeTheme.JUNGLE => new BiomeRoleSquad
                {
                    tank = EnemyType.JUNGLE_GOLEM,        // Người Đá Rừng Rêu Xanh
                    melee = EnemyType.DIRE_WOLF,          // Sói Rừng Hoang Dã
                    ranged = EnemyType.JUNGLE_TRIBESMAN,  // Thổ Dân Phi Lao Tre
                    caster = new[] { EnemyType.TOXIC_LIZARD, EnemyType.HEADMAN }, // Kỳ Giông Gai Độc & Tù Trưởng Headman!
                    support = EnemyType.SHAMAN            // Phù Thủy Shaman
                },
                BiomeTheme.BEACH => new BiomeRoleSquad
                {
                    tank = EnemyType.ARMORED_CRAB,        // Cua Bọc Thép Càng Sắt
                    melee = EnemyType.PIRATE_SAILOR,      // Thủy Thủ Hải Tặc
                    ranged = EnemyType.POISON_PUFFERFISH, // Cá Nóc Bắn Gai Độc
                    caster = EnemyType.WISP,              // Thủy Tinh Lam Ngọc Biển
                    support = EnemyType.SLIME_SPLITTER    // Thủy Quái Phân Bào
                },
                BiomeTheme.FROZEN => new BiomeRoleSquad
                {
                    tank = EnemyType.SNOW_APE,            // Vượn Tuyết Khổng Lồ
                    melee = EnemyType.FROST_WOLF,         // Sói Tuyết Vĩnh Cửu
                    ranged = EnemyType.CRYSTAL_BEETLE,    // Bọ Gai Tinh Thể Băng
                    caster = EnemyType.BONE_MAGE,         // Pháp Sư Xương Băng Giá
                    support = EnemyType.CHARGER           // Thiết Kỵ Băng Hộ Vệ
                },
                BiomeTheme.HALLOWEEN => new BiomeRoleSquad
                {
                    tank = EnemyType.SKELETON_WARRIOR,    // Kỵ Sĩ Xương Khiên Thép
                    melee = EnemyType.PUMPKIN_HEAD,       // Quái Đầu Bí Ngô
                    ranged = EnemyType.ARCHER,            // Cung Thủ Xương Nghĩa Địa
                    caster = EnemyType.SHADOW_SPECTER,    // Hồn Ma Bóng Tối
                    support = EnemyType.BAT_SWARM         // Đàn Dơi Đêm
                },
                BiomeTheme.HELL => new BiomeRoleSquad
                {
                    tank = EnemyType.BARRICADE_GOLEM,     // Golem Nham Thạch
                    melee = EnemyType.FIRE_BEETLE,        // Bọ Cánh Cứng Dung Nham
                    ranged = EnemyType.HELL_IMP,          // Quỷ Lửa Đinh Ba
                    caster = EnemyType.VOID_CULTIST,      // Giáo Sĩ Hắc Hỏa
                    support = EnemyType.MAGMA_SLIME       // Khối Dung Nham Sống
                },
                _ => new BiomeRoleSquad
                {
                    tank = EnemyType.JUNGLE_GOLEM,
                    melee = EnemyType.DIRE_WOLF,
                    ranged = EnemyType.JUNGLE_TRIBESMAN,
                    caster = EnemyType.TOXIC_LIZARD,
                    support = EnemyType.SHAMAN
                }
            };
        }

        /// <summary>
        /// Phân bổ vai trò quái chiến thuật khoa học trong từng đợt (wave):
        /// Đảm bảo luôn xuất hiện đồng thời đầy đủ Người Đá (Tank), Thổ Dân (Ranged), Sói (Melee), Kỳ Giông (Caster), Shaman (Support).
        /// </summary>
        private EnemyType PickThemedEnemyType(BiomeTheme biome, int slotIndex, int totalCount, float eliteChance)
        {
            var squad = GetSquadForBiome(biome);

            int roleModulo = slotIndex % 5;
            switch (roleModulo)
            {
                case 0: return squad.tank.PickRandom(_rng);
                case 1: return squad.ranged.PickRandom(_rng);
                case 2: return squad.melee.PickRandom(_rng);
                case 3: return squad.caster.PickRandom(_rng);
                case 4:
                default: return squad.support.PickRandom(_rng);
            }
        }

        private EnemyType PickThemedEnemyType(BiomeTheme biome, float eliteChance)
        {
            var squad = GetSquadForBiome(biome);
            EnemyPool[] allRoles = { squad.tank, squad.melee, squad.ranged, squad.caster, squad.support };
            var selectedPool = allRoles[_rng.Next(0, allRoles.Length)];
            return selectedPool.PickRandom(_rng);
        }

        /// <summary>
        /// Chọn Trùm Cuối (Boss) CHỈ XUẤT HIỆN đúng theo chủ đề Quần Xã của toa tàu hiện tại:
        /// - Jungle (Rừng): Vua Yêu Tinh (GOBLIN_KING) hoặc Nhện Chúa (SPIDER_QUEEN)
        /// - Beach (Bờ biển): Slime King Biển Sâu (SLIME_KING) hoặc Thuyền Trưởng Hắc Ám (SHADOW_ASSASSIN)
        /// - Frozen (Băng tuyết): Titan Băng Vĩnh Cửu (GOLEM) hoặc Kỵ Sĩ Hồn Ma (PHANTOM_KNIGHT)
        /// - Halloween (Nghĩa trang): Bá Tước Ma Cà Rồng (VAMPIRE_LORD) hoặc Đại Pháp Sư Hắc Ám (NECROMANCER)
        /// - Hell (Địa ngục): Giáo Chủ Lửa Hư Vô (VOID_CULTIST) hoặc Titan Nham Thạch (GOLEM)
        /// </summary>
        private EnemyType PickThemedBossType(BiomeTheme biome)
        {
            switch (biome)
            {
                case BiomeTheme.JUNGLE:
                {
                    EnemyType[] jungleBosses = { EnemyType.GOBLIN_KING, EnemyType.SPIDER_QUEEN };
                    return jungleBosses[_rng.Next(0, jungleBosses.Length)];
                }
                case BiomeTheme.BEACH:
                {
                    EnemyType[] beachBosses = { EnemyType.SLIME_KING, EnemyType.SHADOW_ASSASSIN };
                    return beachBosses[_rng.Next(0, beachBosses.Length)];
                }
                case BiomeTheme.FROZEN:
                {
                    EnemyType[] frozenBosses = { EnemyType.GOLEM, EnemyType.PHANTOM_KNIGHT };
                    return frozenBosses[_rng.Next(0, frozenBosses.Length)];
                }
                case BiomeTheme.HALLOWEEN:
                {
                    EnemyType[] halloweenBosses = { EnemyType.VAMPIRE_LORD, EnemyType.NECROMANCER };
                    return halloweenBosses[_rng.Next(0, halloweenBosses.Length)];
                }
                case BiomeTheme.HELL:
                {
                    EnemyType[] hellBosses = { EnemyType.VOID_CULTIST, EnemyType.GOLEM };
                    return hellBosses[_rng.Next(0, hellBosses.Length)];
                }
                default:
                    return EnemyType.GOLEM;
            }
        }

        private EnemyType PickRandomEnemyType(float eliteChance)
        {
            var biome = CarriageGenerator2D.GetBiomeForCarriage(currentCarriage);
            return PickThemedEnemyType(biome, eliteChance);
        }

        private Vector2 GetSpawnPosition(int index)
        {
            if (_cachedSpawnPositions != null && _cachedSpawnPositions.Length > 0)
            {
                var basePos = _cachedSpawnPositions[index % _cachedSpawnPositions.Length];
                // Add slight jitter so enemies don't overlap exactly
                return basePos + new Vector2(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f));
            }

            if (spawnPoints != null && spawnPoints.Length > 0)
            {
                var sp = spawnPoints[index % spawnPoints.Length];
                if (sp != null)
                {
                    return (Vector2)sp.position + new Vector2(UnityEngine.Random.Range(-0.5f, 0.5f), UnityEngine.Random.Range(-0.5f, 0.5f));
                }
            }

            return new Vector2(UnityEngine.Random.Range(-4f, 4f), UnityEngine.Random.Range(-5f, 5f));
        }
    }
}
