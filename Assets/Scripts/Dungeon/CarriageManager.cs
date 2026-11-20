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

            if (isBossCarriage)
            {
                // Spawn Boss at center-top of carriage
                EnemyType[] bossTypes = {
                    EnemyType.SLIME_KING, EnemyType.GOBLIN_KING, EnemyType.NECROMANCER,
                    EnemyType.VAMPIRE_LORD, EnemyType.SPIDER_QUEEN, EnemyType.GOLEM,
                    EnemyType.PHANTOM_KNIGHT, EnemyType.VOID_CULTIST, EnemyType.SHADOW_ASSASSIN
                };
                int bossIndex = Mathf.Max(0, (currentCarriage / BalancingDatabase.BOSS_INTERVAL) - 1) % bossTypes.Length;
                EnemyType bossType = bossTypes[bossIndex];
                SpawnEnemy(bossType, new Vector2(0f, 6f), diff, true);

                // Thêm quái lâu la phụ tá Boss theo cấp độ toa tàu
                int minionCount = 3 + Mathf.Min(8, currentCarriage / 2);
                for (int i = 0; i < minionCount; i++)
                {
                    EnemyType minionType = PickRandomEnemyType(diff.eliteChance * 0.5f);
                    Vector2 pos = GetSpawnPosition(i);
                    SpawnEnemy(minionType, pos, diff, false);
                }
            }
            else
            {
                // Số lượng quái vật tăng lũy tiến rõ rệt theo từng toa tàu và từng đợt (wave)
                int baseCount = 4 + (waveNumber - 1) * 3 + Mathf.FloorToInt((currentCarriage - 1) * 2.2f);
                int totalCount = Mathf.Clamp(Mathf.RoundToInt(baseCount * diff.countMultiplier), 4, 40);

                for (int i = 0; i < totalCount; i++)
                {
                    EnemyType type = PickRandomEnemyType(diff.eliteChance);
                    Vector2 pos = GetSpawnPosition(i);
                    SpawnEnemy(type, pos, diff, false);
                }
            }

            if (HUDManager.Instance != null && !isBossCarriage)
            {
                HUDManager.Instance.ShowWaveBanner($"ĐỢT {waveNumber}/{totalWaves} XUẤT HIỆN!");
            }

            _isSpawningWave = false;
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

                // Apply exact balancing scaling (sát thương và máu tăng tiến chuẩn từ EnemyDatabase)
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
                    Invoke(nameof(SpawnNextWave), 1.0f);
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

            // Audio Fanfare khi dọn sạch toa tàu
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

            // Update run record
            var player = PlayerController2D.Instance;
            if (player != null && player.Run != null)
            {
                player.Run.carriagesCleared++;
            }

            // 1. Nếu đang ở trong Toa Nghỉ và bước vào Cổng Cổ Đại: Dọn dẹp sạch sẽ và chuyển sang toa chiến đấu tiếp theo (6, 16, 26, 36...)
            if (isRestCarriage)
            {
                isRestCarriage = false;
                CleanupRestStations();
                StartCarriage(currentCarriage + 1);
                return;
            }

            // 2. Kích hoạt TOA NGHỈ DƯỠNG ĐẶC BIỆT giữa các toa thứ 5 và 6 (5 và 6, 15 và 16, 25 và 26, 35 và 36...)
            // Cụ thể: Vừa dọn sạch toa có số thứ tự tận cùng là 5 (currentCarriage % 10 == 5)
            if (!isRestCarriage && (currentCarriage % 10 == 5) && _lastRestCarriageCleared != currentCarriage)
            {
                _lastRestCarriageCleared = currentCarriage;
                StartRestCarriage();
                return;
            }

            // 3. Tiến vào toa thông thường tiếp theo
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

                // Trang trí Cổng Cổ Đại (Ancient Portal - Image 1) ở cửa ra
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
            // LUÂN PHIÊN NGẪU NHIÊN 1 TRONG 3 CHỨC NĂNG CHO TOA NGHỈ THƯỢNG LƯU
            // Không đồng thời xuất hiện cả 3 trạm để không gian thoáng đãng, sang trọng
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
                        HUDManager.Instance.ShowWaveBanner($"TOA NGHỈ THƯỢNG LƯU (GIỮA TOA {currentCarriage} VÀ {currentCarriage + 1})\n<color=#C084FC>★ CỬA HÀNG THƯƠNG NHÂN BÍ ẨN ★</color>");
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
                        HUDManager.Instance.ShowWaveBanner($"TOA NGHỈ THƯỢNG LƯU (GIỮA TOA {currentCarriage} VÀ {currentCarriage + 1})\n<color=#FB923C>★ LÒ RÈN NGƯỜI LÙN THẦN BÍ ★</color>");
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

                    // Trạm Giếng ước nguyện ma thuật
                    var wellObj = new GameObject("Station_WishingWell", typeof(CircleCollider2D), typeof(SpriteRenderer), typeof(WishingWellStation2D));
                    wellObj.transform.position = new Vector3(0f, 0.8f, 0f);
                    var wellCol = wellObj.GetComponent<CircleCollider2D>();
                    if (wellCol != null) { wellCol.isTrigger = true; wellCol.radius = 2.4f; }
                    _restStationObjects.Add(wellObj);

                    if (HUDManager.Instance != null)
                    {
                        HUDManager.Instance.ShowWaveBanner($"TOA NGHỈ THƯỢNG LƯU (GIỮA TOA {currentCarriage} VÀ {currentCarriage + 1})\n<color=#38BDF8>★ GIẾNG ƯỚC NGUYỆN MA THUẬT ★</color>");
                    }
                    break;
                }
            }
        }

        /// <summary>
        /// Dọn dẹp triệt để 100% các trạm chức năng, thảm trải sàn và cổng cổ đại của Toa Nghỉ
        /// đảm bảo không bao giờ rò rỉ sang các toa chiến đấu thông thường!
        /// </summary>
        public void CleanupRestStations()
        {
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

            // Quét dọn triệt để mọi Station, Rug hoặc Portal còn sót trong Scene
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

        private EnemyType PickRandomEnemyType(float eliteChance)
        {
            EnemyType[] basicTypes = {
                EnemyType.CRAWLER, EnemyType.DART_BEETLE, EnemyType.CHARGER,
                EnemyType.WISP, EnemyType.GUARD
            };

            EnemyType[] eliteTypes = {
                EnemyType.SHAMAN, EnemyType.ARCHER, EnemyType.BARRICADE_GOLEM,
                EnemyType.SLIME_SPLITTER, EnemyType.BONE_MAGE
            };

            if (_rng.NextDouble() < eliteChance && currentCarriage >= 3)
            {
                return eliteTypes[_rng.Next(0, eliteTypes.Length)];
            }

            return basicTypes[_rng.Next(0, basicTypes.Length)];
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
