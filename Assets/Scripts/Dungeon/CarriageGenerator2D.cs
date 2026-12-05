using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Entities;
using InfiniteDungeon.UI;

namespace InfiniteDungeon.Dungeon
{
    /// <summary>
    /// Procedural 2D Train Carriage Generator.
    /// Dynamically constructs the carriage floor, walls, obstacles, and doors
    /// using hand-authored templates from RoomDatabase (faithful to src/data/rooms.ts).
    /// </summary>
    public class CarriageGenerator2D : MonoBehaviour
    {
        public static CarriageGenerator2D Instance { get; private set; }

        public Sprite floorSprite;
        public Sprite wallSprite;
        public Sprite doorLockedSprite;
        public Sprite doorOpenSprite;
        public Sprite crateSprite;
        public Sprite pillarSprite;
        public Sprite railSprite;
        public Sprite rockSprite;
        [Header("Display Modes (Toàn thể vs Tiled)")]
        [Tooltip("True: Phóng to 1 ảnh duy nhất XxX bao trọn lòng toa. False: Lặp lại gạch (Tiled).")]
        public bool useSingleImageFloor = true;
        [Tooltip("True: Vật thể (Thùng, Trụ, Cửa...) là 1 ảnh toàn thể XxY phủ trọn khối va chạm. False: Lặp lại block 16x16.")]
        public bool useSingleImageObjects = true;
        [Tooltip("True: Tường (Wall) là 1 ảnh dải dài toàn thể. False: Lặp lại block 16x16.")]
        public bool useSingleImageWalls = false;
        [Tooltip("True: Tự động nhận diện nếu ảnh tường là khung bao trọn toàn toa (Full Frame Overlay) để phủ đều 2 bên vách thay vì bị bóp méo.")]
        public bool autoDetectFullWallOverlay = true;
        [Tooltip("True: Ẩn sprite của Tường (chỉ giữ Collider va chạm), để lộ trọn vẹn vách tường đã vẽ sẵn trên ảnh sàn.")]
        public bool hideWallSprites = false;
        [Tooltip("True: Sàn trải rộng toàn bộ (w x h) và nằm phía sau (bên dưới) Tường, để tường đè lên mép sàn. False: Sàn co lại ở lòng toa (w-2 x h-2).")]
        public bool floorBehindWalls = true;

        private GameObject _carriageRoot;
        private CarriageDoorTrigger2D _exitDoorTrigger;
        private Vector2 _currentEntryPos;
        private bool _isCurrentRestCarriage = false;

        public CarriageDoorTrigger2D ExitDoorTrigger => _exitDoorTrigger;
        public Vector2 CurrentEntryPosition => _currentEntryPos;
        public Vector2 CurrentExitPosition => _exitDoorTrigger != null ? (Vector2)_exitDoorTrigger.transform.position : Vector2.zero;

        private static readonly System.Collections.Generic.Dictionary<int, BiomeTheme> _carriageBiomeMap = new System.Collections.Generic.Dictionary<int, BiomeTheme>();

        public static void ResetBiomeMap()
        {
            _carriageBiomeMap.Clear();
        }

        public static BiomeTheme GetBiomeForCarriage(int carriage)
        {
            if (carriage <= 0) carriage = 1;

            if (_carriageBiomeMap.TryGetValue(carriage, out var existing))
            {
                return existing;
            }

            // Tỉ lệ % xuất hiện ngẫu nhiên ngang bằng nhau giữa 5 chủ đề (20% mỗi loại: Jungle, Beach, Frozen, Halloween, Hell)
            int roll = UnityEngine.Random.Range(0, 5);
            BiomeTheme selected = (BiomeTheme)roll;
            _carriageBiomeMap[carriage] = selected;
            return selected;
        }

        public static string GetBiomeTitle(BiomeTheme biome)
        {
            switch (biome)
            {
                case BiomeTheme.JUNGLE: return "<color=#55FF77>KHU RỪNG NGUYÊN SINH</color>";
                case BiomeTheme.BEACH: return "<color=#FFE066>BỜ BIỂN HẢI TẶC</color>";
                case BiomeTheme.FROZEN: return "<color=#66DDFF>VÙNG BĂNG TUYẾT VĨNH CỬU</color>";
                case BiomeTheme.HALLOWEEN: return "<color=#DD66FF>NGHĨA TRANG HALLOWEEN</color>";
                case BiomeTheme.HELL: return "<color=#FF4444>VƯƠNG QUỐC ĐỊA NGỤC</color>";
                default: return "TOA TÀU VÔ TẬN";
            }
        }

        private void Awake()
        {
            Instance = this;
            LoadBiomeSprites(BiomeTheme.JUNGLE);
        }

        private string _biomeName = "JUNGLE";

        public void LoadBiomeSprites(BiomeTheme biome)
        {
            _biomeName = biome.ToString();
            string suffix = biome switch
            {
                BiomeTheme.JUNGLE => "_jungle",
                BiomeTheme.BEACH => "_beach",
                BiomeTheme.FROZEN => "_frozen",
                BiomeTheme.HALLOWEEN => "_halloween",
                BiomeTheme.HELL => "_hell",
                _ => "_jungle"
            };

            floorSprite = Resources.Load<Sprite>($"Sprites/tile_floor{suffix}") ?? Resources.Load<Sprite>("Sprites/tile_floor");
            wallSprite = Resources.Load<Sprite>($"Sprites/tile_wall{suffix}") ?? Resources.Load<Sprite>("Sprites/tile_wall");
            // Luôn sử dụng tile_rail chuẩn đồng nhất cho mọi toa tàu, không phân biệt theme
            railSprite = Resources.Load<Sprite>("Sprites/tile_rail");
            crateSprite = Resources.Load<Sprite>($"Sprites/obstacle_crate{suffix}") ?? Resources.Load<Sprite>("Sprites/obstacle_crate");
            pillarSprite = Resources.Load<Sprite>($"Sprites/obstacle_pillar{suffix}") ?? Resources.Load<Sprite>("Sprites/obstacle_pillar");
            rockSprite = Resources.Load<Sprite>($"Sprites/obstacle_rock{suffix}") ?? Resources.Load<Sprite>("Sprites/obstacle_rock");
            doorLockedSprite = Resources.Load<Sprite>("Sprites/door_locked");
            doorOpenSprite = Resources.Load<Sprite>("Sprites/door_open");
        }

        /// <summary>
        /// Generates a complete procedural carriage layout from the given template.
        /// Returns an array of enemy spawn positions in world coordinates.
        /// </summary>
        public Vector2[] BuildCarriage(RoomTemplate template, int carriageNumber)
        {
            _isCurrentRestCarriage = (template != null && template.type == InfiniteDungeon.Data.Database.RoomType.REST);

            if (_isCurrentRestCarriage)
            {
                // Toa Nghỉ Thượng Lưu Độc Quyền (VIP Luxury Lounge): Sử dụng bộ Model & Sprite riêng biệt 100%
                floorSprite = RestCarriageVisuals.GetLuxuryFloorSprite();
                wallSprite = RestCarriageVisuals.GetLuxuryWallSprite();
                railSprite = RestCarriageVisuals.GetLuxuryRailSprite();
                doorLockedSprite = RestCarriageVisuals.GetLuxuryDoorSprite(false);
                doorOpenSprite = RestCarriageVisuals.GetLuxuryDoorSprite(true);
                crateSprite = RestCarriageVisuals.GetLuxurySconceSprite();
                pillarSprite = RestCarriageVisuals.GetLuxuryVaseSprite();
                rockSprite = RestCarriageVisuals.GetLuxuryVaseSprite();
            }
            else
            {
                var biome = GetBiomeForCarriage(carriageNumber);
                LoadBiomeSprites(biome);
            }

            // Clear all previous carriage geometry and any old static scene objects under this root!
            for (int i = transform.childCount - 1; i >= 0; i--)
            {
                var child = transform.GetChild(i);
                if (Application.isPlaying) Destroy(child.gameObject);
                else DestroyImmediate(child.gameObject);
            }

            _carriageRoot = new GameObject($"Carriage_{carriageNumber}_{template.id}");
            _carriageRoot.transform.SetParent(transform, false);

            float w = template.width;
            float h = template.height;
            float halfW = w * 0.5f;
            float halfH = h * 0.5f;

            // 0. Speeding Locomotive Exterior Rails (West & East of carriage)
            if (railSprite != null)
            {
                var railsWest = new GameObject("Carriage_Exterior_Rails_West");
                railsWest.transform.SetParent(_carriageRoot.transform, false);
                railsWest.transform.position = new Vector3(-halfW - 1.8f, 0, 0);
                var srW = railsWest.AddComponent<SpriteRenderer>();
                srW.sprite = railSprite;
                srW.drawMode = SpriteDrawMode.Tiled;
                srW.size = new Vector2(2.5f, h + 10f);
                srW.sortingOrder = -2;
                railsWest.AddComponent<SpeedingRailsScroller>();

                var railsEast = new GameObject("Carriage_Exterior_Rails_East");
                railsEast.transform.SetParent(_carriageRoot.transform, false);
                railsEast.transform.position = new Vector3(halfW + 1.8f, 0, 0);
                var srE = railsEast.AddComponent<SpriteRenderer>();
                srE.sprite = railSprite;
                srE.drawMode = SpriteDrawMode.Tiled;
                srE.size = new Vector2(2.5f, h + 10f);
                srE.sortingOrder = -2;
                railsEast.AddComponent<SpeedingRailsScroller>();
            }

            // Check if Wall Sprite is a Full-Carriage Overlay Frame (e.g. 572x1024 double-wall artwork with transparent center)
            bool isFullWallOverlay = autoDetectFullWallOverlay && (wallSprite != null && wallSprite.rect.width >= 128f && wallSprite.rect.height >= 128f);

            // 1. Carriage Floor (Bao trọn 1 ảnh duy nhất XxX hoặc Lặp lại Tiled)
            var floorObj = new GameObject("Carriage_Floor");
            floorObj.transform.SetParent(_carriageRoot.transform, false);
            floorObj.transform.position = new Vector3(0, 0, (floorBehindWalls || isFullWallOverlay) ? 0.05f : 0f);
            floorObj.transform.SetAsFirstSibling();
            var floorSr = floorObj.AddComponent<SpriteRenderer>();
            floorSr.sprite = floorSprite != null ? floorSprite : Resources.Load<Sprite>("Sprites/tile_floor");
            floorSr.sortingOrder = (floorBehindWalls || isFullWallOverlay) ? -1 : 0;

            float targetW = (floorBehindWalls || hideWallSprites || isFullWallOverlay) ? w : (w - 2f);
            float targetH = (floorBehindWalls || hideWallSprites || isFullWallOverlay) ? h : (h - 2f);

            if (_isCurrentRestCarriage)
            {
                // Sàn gỗ nâu nhạt cao cấp (Luxury Oak Parquet) lặp Tiled liền mạch
                floorSr.drawMode = SpriteDrawMode.Tiled;
                floorSr.size = new Vector2(targetW, targetH);
                floorObj.transform.localScale = Vector3.one;

                // Thảm nhung đỏ hoàng gia viền thêu vàng chạy dọc hành lang giữa toa
                var runnerObj = new GameObject("Carriage_LuxuryRunnerCarpet");
                runnerObj.transform.SetParent(_carriageRoot.transform, false);
                runnerObj.transform.position = new Vector3(0, 0, 0.02f);
                var runnerSr = runnerObj.AddComponent<SpriteRenderer>();
                runnerSr.sprite = RestCarriageVisuals.GetLuxuryRunnerCarpetSprite();
                runnerSr.drawMode = SpriteDrawMode.Tiled;
                runnerSr.size = new Vector2(3.6f, targetH);
                runnerSr.sortingOrder = 0;
            }
            else if (useSingleImageFloor)
            {
                // Chế độ bao trọn: Phóng to 1 ảnh duy nhất XxX bao trọn diện tích lòng toa tàu
                floorSr.drawMode = SpriteDrawMode.Simple;
                float spriteW = 8f;
                float spriteH = 16f;
                if (floorSr.sprite != null && floorSr.sprite.rect.width > 0.001f && floorSr.sprite.pixelsPerUnit > 0.001f)
                {
                    spriteW = floorSr.sprite.rect.width / floorSr.sprite.pixelsPerUnit;
                    spriteH = floorSr.sprite.rect.height / floorSr.sprite.pixelsPerUnit;
                }
                if (spriteW <= 0.01f) spriteW = 8f;
                if (spriteH <= 0.01f) spriteH = 16f;

                floorObj.transform.localScale = new Vector3(targetW / spriteW, targetH / spriteH, 1f);
                Debug.Log($"<color=#55FF77><b>[CarriageGenerator2D]</b> Toa {carriageNumber}: Sàn '{floorSr.sprite?.name}' ({floorSr.sprite?.rect.width}x{floorSr.sprite?.rect.height}px) -> Target=({targetW:F1}x{targetH:F1}) - Scale=({floorObj.transform.localScale.x:F2}, {floorObj.transform.localScale.y:F2})</color>");
            }
            else
            {
                // Chế độ lặp lại từng block nhỏ (Tiled)
                floorSr.drawMode = SpriteDrawMode.Tiled;
                floorSr.size = new Vector2(targetW, targetH);
            }

            // 2. Perimeter Walls
            var wallsRoot = new GameObject("Walls");
            wallsRoot.transform.SetParent(_carriageRoot.transform, false);

            if (_isCurrentRestCarriage)
            {
                // Toa nghỉ: Tường ốp gỗ gụ hoàng gia nẹp viền chỉ vàng
                CreateWall(wallsRoot.transform, "Wall_West", new Vector2(-halfW + 0.5f, 0), new Vector2(1f, h), true);
                CreateWall(wallsRoot.transform, "Wall_East", new Vector2(halfW - 0.5f, 0), new Vector2(1f, h), true);

                // DÃY CỬA SỔ TOA TÀU CAO CẤP NHÌN RA NGOÀI TRỜI (SCENIC WINDOW MODELS)
                // Cửa sổ là model độc quyền gồm khung vòm đồng, rèm nhung đỏ, kính trong suốt và bầu trời sao đêm bên ngoài
                var windowsRoot = new GameObject("Luxury_Windows");
                windowsRoot.transform.SetParent(_carriageRoot.transform, false);
                var windowSprite = RestCarriageVisuals.GetLuxuryWindowSprite();

                float[] windowYPositions = { -12f, -6f, 0f, 6f, 12f };
                foreach (float wy in windowYPositions)
                {
                    // Cửa sổ vách trái (West)
                    var winW = new GameObject($"Window_West_{wy}");
                    winW.transform.SetParent(windowsRoot.transform, false);
                    winW.transform.position = new Vector3(-halfW + 0.95f, wy, 0f);
                    var srW = winW.AddComponent<SpriteRenderer>();
                    srW.sprite = windowSprite;
                    srW.sortingOrder = 2;
                    winW.transform.localScale = new Vector3(1.2f, 1.2f, 1f);

                    // Cửa sổ vách phải (East - lật đối xứng)
                    var winE = new GameObject($"Window_East_{wy}");
                    winE.transform.SetParent(windowsRoot.transform, false);
                    winE.transform.position = new Vector3(halfW - 0.95f, wy, 0f);
                    var srE = winE.AddComponent<SpriteRenderer>();
                    srE.sprite = windowSprite;
                    srE.flipX = true;
                    srE.sortingOrder = 2;
                    winE.transform.localScale = new Vector3(1.2f, 1.2f, 1f);
                }
            }
            else if (isFullWallOverlay && !hideWallSprites)
            {
                // Tạo 1 khung tranh tường toàn thể duy nhất bao trọn kích thước toa (đúng tỷ lệ tranh, không bị bóp méo)
                var wallOverlayObj = new GameObject("Carriage_Walls_Overlay");
                wallOverlayObj.transform.SetParent(wallsRoot.transform, false);
                wallOverlayObj.transform.position = Vector3.zero;
                var wallOverlaySr = wallOverlayObj.AddComponent<SpriteRenderer>();
                wallOverlaySr.sprite = wallSprite;
                wallOverlaySr.drawMode = SpriteDrawMode.Simple;
                wallOverlaySr.sortingOrder = 1;

                float wallSpriteW = wallSprite.rect.width / wallSprite.pixelsPerUnit;
                float wallSpriteH = wallSprite.rect.height / wallSprite.pixelsPerUnit;
                if (wallSpriteW <= 0.01f) wallSpriteW = 1f;
                if (wallSpriteH <= 0.01f) wallSpriteH = 1f;

                wallOverlayObj.transform.localScale = new Vector3(w / wallSpriteW, h / wallSpriteH, 1f);
                Debug.Log($"<color=#55FF77><b>[CarriageGenerator2D]</b> Toa {carriageNumber}: Khung tường toàn thể '{wallSprite.name}' ({wallSprite.rect.width}x{wallSprite.rect.height}px) -> Target=({w:F1}x{h:F1}) - Scale=({wallOverlayObj.transform.localScale.x:F2}, {wallOverlayObj.transform.localScale.y:F2})</color>");
            }

            // Thiết lập độ dày Collider vách 2 bên phù hợp (khớp với bề rộng vách trên tranh vẽ)
            float sideWallThickness = isFullWallOverlay ? 1.8f : 1f;
            bool renderSubWalls = !isFullWallOverlay && !_isCurrentRestCarriage;

            // Left & Right Walls
            if (!_isCurrentRestCarriage)
            {
                CreateWall(wallsRoot.transform, "Wall_West", new Vector2(-halfW + sideWallThickness * 0.5f, 0), new Vector2(sideWallThickness, h), renderSubWalls);
                CreateWall(wallsRoot.transform, "Wall_East", new Vector2(halfW - sideWallThickness * 0.5f, 0), new Vector2(sideWallThickness, h), renderSubWalls);
            }

            // Top Wall (Exit door gap in center)
            float halfDoorWidth = 1.5f;
            float topWallWidth = halfW - halfDoorWidth;
            CreateWall(wallsRoot.transform, "Wall_North_Left", new Vector2(-halfDoorWidth - topWallWidth * 0.5f, halfH - 0.5f), new Vector2(topWallWidth, 1f), renderSubWalls);
            CreateWall(wallsRoot.transform, "Wall_North_Right", new Vector2(halfDoorWidth + topWallWidth * 0.5f, halfH - 0.5f), new Vector2(topWallWidth, 1f), renderSubWalls);

            // Bottom Wall (Entry door gap in center)
            CreateWall(wallsRoot.transform, "Wall_South_Left", new Vector2(-halfDoorWidth - topWallWidth * 0.5f, -halfH + 0.5f), new Vector2(topWallWidth, 1f), renderSubWalls);
            CreateWall(wallsRoot.transform, "Wall_South_Right", new Vector2(halfDoorWidth + topWallWidth * 0.5f, -halfH + 0.5f), new Vector2(topWallWidth, 1f), renderSubWalls);

            // 3. Exit Door Trigger (Top)
            var exitDoorObj = new GameObject("ExitDoor");
            exitDoorObj.transform.SetParent(_carriageRoot.transform, false);
            exitDoorObj.transform.position = new Vector3(0, halfH - 0.5f, 0);

            var exitSr = exitDoorObj.AddComponent<SpriteRenderer>();
            exitSr.sprite = doorLockedSprite;
            exitSr.sortingOrder = 2;

            float doorW = halfDoorWidth * 2f;
            float doorH = 1f;

            if (useSingleImageObjects)
            {
                exitSr.drawMode = SpriteDrawMode.Simple;
                float dsw = 1f, dsh = 1f;
                if (doorLockedSprite != null && doorLockedSprite.rect.width > 0.001f && doorLockedSprite.pixelsPerUnit > 0.001f)
                {
                    dsw = doorLockedSprite.rect.width / doorLockedSprite.pixelsPerUnit;
                    dsh = doorLockedSprite.rect.height / doorLockedSprite.pixelsPerUnit;
                }
                exitDoorObj.transform.localScale = new Vector3(doorW / dsw, doorH / dsh, 1f);

                var exitCol = exitDoorObj.AddComponent<BoxCollider2D>();
                exitCol.size = new Vector2(dsw, dsh);
            }
            else
            {
                exitSr.drawMode = SpriteDrawMode.Tiled;
                exitSr.size = new Vector2(doorW, doorH);

                var exitCol = exitDoorObj.AddComponent<BoxCollider2D>();
                exitCol.size = new Vector2(doorW, doorH);
            }

            _exitDoorTrigger = exitDoorObj.AddComponent<CarriageDoorTrigger2D>();
            _exitDoorTrigger.lockedSprite = doorLockedSprite;
            _exitDoorTrigger.openSprite = doorOpenSprite;
            _exitDoorTrigger.SetDoorOpen(false);

            // 4. Entry Door (Bottom - closed behind player)
            var entryDoorObj = new GameObject("EntryDoor");
            entryDoorObj.transform.SetParent(_carriageRoot.transform, false);
            entryDoorObj.transform.position = new Vector3(0, -halfH + 0.5f, 0);
            var entrySr = entryDoorObj.AddComponent<SpriteRenderer>();
            entrySr.sprite = doorLockedSprite;
            entrySr.sortingOrder = 2;

            if (useSingleImageObjects)
            {
                entrySr.drawMode = SpriteDrawMode.Simple;
                float dsw = 1f, dsh = 1f;
                if (doorLockedSprite != null && doorLockedSprite.rect.width > 0.001f && doorLockedSprite.pixelsPerUnit > 0.001f)
                {
                    dsw = doorLockedSprite.rect.width / doorLockedSprite.pixelsPerUnit;
                    dsh = doorLockedSprite.rect.height / doorLockedSprite.pixelsPerUnit;
                }
                entryDoorObj.transform.localScale = new Vector3(doorW / dsw, doorH / dsh, 1f);

                var entryCol = entryDoorObj.AddComponent<BoxCollider2D>();
                entryCol.size = new Vector2(dsw, dsh);
            }
            else
            {
                entrySr.drawMode = SpriteDrawMode.Tiled;
                entrySr.size = new Vector2(doorW, doorH);

                var entryCol = entryDoorObj.AddComponent<BoxCollider2D>();
                entryCol.size = new Vector2(doorW, doorH);
            }

            // Entry World Position for Player
            _currentEntryPos = new Vector2(0f, -halfH + 2.5f);

            // 5. Decorations / Obstacles from template
            var obstaclesRoot = new GameObject("Obstacles");
            obstaclesRoot.transform.SetParent(_carriageRoot.transform, false);

            if (template.decorationSlots != null)
            {
                for (int i = 0; i < template.decorationSlots.Length; i++)
                {
                    var dec = template.decorationSlots[i];
                    Vector2 decPos = new Vector2(dec.x - halfW, halfH - dec.y);
                    SpawnDecoration(obstaclesRoot.transform, i, dec, decPos);
                }
            }

            // 6. Update Camera Follow Bounds for smooth full carriage exploration
            var cam = Camera.main;
            if (cam != null)
            {
                var camFollow = cam.GetComponent<CameraFollow2D>();
                if (camFollow != null)
                {
                    camFollow.minBounds = new Vector2(0f, -halfH + 4.5f);
                    camFollow.maxBounds = new Vector2(0f, halfH - 4.5f);
                }
            }

            // 7. Calculate Enemy Spawn Positions
            var spawnPositions = new List<Vector2>();
            if (template.enemySlots != null && template.enemySlots.Length > 0)
            {
                foreach (var slot in template.enemySlots)
                {
                    spawnPositions.Add(new Vector2(slot.x - halfW, halfH - slot.y));
                }
            }
            else
            {
                // Fallback default slots
                spawnPositions.Add(new Vector2(-3f, 4f));
                spawnPositions.Add(new Vector2(3f, 4f));
                spawnPositions.Add(new Vector2(-3f, -4f));
                spawnPositions.Add(new Vector2(3f, -4f));
            }

            return spawnPositions.ToArray();
        }

        private void SpawnDecoration(Transform parent, int index, DecorationSlot dec, Vector2 pos)
        {
            if (_isCurrentRestCarriage)
            {
                // Toa Nghỉ Thượng Lưu: Thay thế vật cản bằng Bình hoa hoàng gia và Đèn tường đồng cổ điển
                var luxuryDeco = new GameObject($"LuxuryDeco_{index}_{dec.type}");
                luxuryDeco.transform.SetParent(parent, false);
                luxuryDeco.transform.position = pos;
                var sr = luxuryDeco.AddComponent<SpriteRenderer>();
                sr.sortingOrder = 3;

                if (dec.type == DecorationType.POT || dec.type == DecorationType.CRATE)
                {
                    sr.sprite = RestCarriageVisuals.GetLuxuryVaseSprite();
                    luxuryDeco.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
                }
                else
                {
                    sr.sprite = RestCarriageVisuals.GetLuxurySconceSprite();
                    luxuryDeco.transform.localScale = new Vector3(1.15f, 1.15f, 1f);
                }
                return;
            }

            switch (dec.type)
            {
                case DecorationType.CRATE:
                    CreateDestructibleObstacle(parent, $"Crate_{index}", pos, InfiniteDungeon.Core.PixelArtWorldVisuals.GetObstacleSprite("crate", _biomeName), new Color(0.85f, 0.65f, 0.45f), 1.2f, 1.2f, 25, "Thùng Gỗ");
                    break;
                case DecorationType.BARREL:
                    CreateDestructibleObstacle(parent, $"Barrel_{index}", pos, InfiniteDungeon.Core.PixelArtWorldVisuals.GetObstacleSprite("barrel", _biomeName), new Color(0.6f, 0.5f, 0.4f), 1.1f, 1.3f, 30, "Thùng Phuy");
                    break;
                case DecorationType.POT:
                    CreateDestructibleObstacle(parent, $"Pot_{index}", pos, InfiniteDungeon.Core.PixelArtWorldVisuals.GetObstacleSprite("pot", _biomeName), new Color(0.9f, 0.5f, 0.35f), 0.9f, 1.0f, 15, "Bình Cổ");
                    break;
                case DecorationType.BARRICADE:
                    CreateDestructibleObstacle(parent, $"Barricade_{index}", pos, InfiniteDungeon.Core.PixelArtWorldVisuals.GetObstacleSprite("barricade", _biomeName), new Color(0.7f, 0.55f, 0.38f), 1.4f, 0.9f, 35, "Rào Gỗ");
                    break;
                case DecorationType.PILLAR:
                    CreateIndestructibleObstacle(parent, $"Pillar_{index}", pos, InfiniteDungeon.Core.PixelArtWorldVisuals.GetObstacleSprite("pillar", _biomeName), new Color(0.85f, 0.85f, 0.9f), 1.2f, 1.6f);
                    break;
                case DecorationType.STEEL_BARRIER:
                    CreateIndestructibleObstacle(parent, $"SteelBarrier_{index}", pos, InfiniteDungeon.Core.PixelArtWorldVisuals.GetObstacleSprite("steel", _biomeName), new Color(0.38f, 0.42f, 0.5f), 1.4f, 1.0f);
                    break;
                case DecorationType.SPIKE_BLOCK:
                    CreateIndestructibleObstacle(parent, $"SpikeBlock_{index}", pos, InfiniteDungeon.Core.PixelArtWorldVisuals.GetObstacleSprite("spike", _biomeName), Color.white, 1.2f, 1.2f);
                    break;
                case DecorationType.WARNING_LIGHT:
                    CreateIndestructibleObstacle(parent, $"Light_{index}", pos, InfiniteDungeon.Core.PixelArtWorldVisuals.GetObstacleSprite("warning_light", _biomeName), new Color(1f, 0.5f, 0.15f), 0.8f, 0.8f);
                    break;
            }
        }

        private void CreateWall(Transform parent, string name, Vector2 pos, Vector2 size, bool renderSprite = true)
        {
            var wall = new GameObject(name);
            wall.transform.SetParent(parent, false);
            wall.transform.position = pos;
            var sr = wall.AddComponent<SpriteRenderer>();
            sr.sprite = wallSprite;
            sr.sortingOrder = 1;

            if (hideWallSprites || !renderSprite)
            {
                sr.enabled = false;
            }
            else if (useSingleImageWalls)
            {
                sr.drawMode = SpriteDrawMode.Simple;
                float sw = 1f, sh = 1f;
                if (wallSprite != null && wallSprite.rect.width > 0.001f && wallSprite.pixelsPerUnit > 0.001f)
                {
                    sw = wallSprite.rect.width / wallSprite.pixelsPerUnit;
                    sh = wallSprite.rect.height / wallSprite.pixelsPerUnit;
                }
                wall.transform.localScale = new Vector3(size.x / sw, size.y / sh, 1f);
            }
            else
            {
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = size;
            }

            var col = wall.AddComponent<BoxCollider2D>();
            if (useSingleImageWalls && !hideWallSprites && renderSprite)
            {
                float sw = wallSprite != null ? wallSprite.rect.width / wallSprite.pixelsPerUnit : 1f;
                float sh = wallSprite != null ? wallSprite.rect.height / wallSprite.pixelsPerUnit : 1f;
                col.size = new Vector2(sw, sh);
            }
            else
            {
                col.size = size;
            }
        }

        private void CreateDestructibleObstacle(Transform parent, string name, Vector2 pos, Sprite sprite, Color tint, float w, float h, int hp, string obsName)
        {
            var obs = new GameObject(name);
            obs.tag = "Obstacle";
            obs.transform.SetParent(parent, false);
            obs.transform.position = pos;

            var sr = obs.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = sprite != null ? Color.white : tint;
            sr.sortingOrder = 2;
            InfiniteDungeon.Core.PixelArtIconRegistry.AttachGroundShadow(obs.transform, -0.42f, 0.9f);

            if (useSingleImageObjects)
            {
                sr.drawMode = SpriteDrawMode.Simple;
                float sw = 1f, sh = 1f;
                if (sprite != null && sprite.rect.width > 0.001f && sprite.pixelsPerUnit > 0.001f)
                {
                    sw = sprite.rect.width / sprite.pixelsPerUnit;
                    sh = sprite.rect.height / sprite.pixelsPerUnit;
                }
                obs.transform.localScale = new Vector3(w / sw, h / sh, 1f);

                var col = obs.AddComponent<BoxCollider2D>();
                col.size = new Vector2(sw, sh);
            }
            else
            {
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(w, h);

                var col = obs.AddComponent<BoxCollider2D>();
                col.size = new Vector2(w, h);
            }

            var comp = obs.AddComponent<DestructibleObstacle2D>();
            comp.Initialize(obsName, hp, sr.color);
        }

        private void CreateIndestructibleObstacle(Transform parent, string name, Vector2 pos, Sprite sprite, Color tint, float w, float h)
        {
            var obs = new GameObject(name);
            obs.tag = "Obstacle";
            obs.transform.SetParent(parent, false);
            obs.transform.position = pos;

            var sr = obs.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.color = sprite != null ? Color.white : tint;
            sr.sortingOrder = 2;
            InfiniteDungeon.Core.PixelArtIconRegistry.AttachGroundShadow(obs.transform, -0.42f, 0.9f);

            if (useSingleImageObjects)
            {
                sr.drawMode = SpriteDrawMode.Simple;
                float sw = 1f, sh = 1f;
                if (sprite != null && sprite.rect.width > 0.001f && sprite.pixelsPerUnit > 0.001f)
                {
                    sw = sprite.rect.width / sprite.pixelsPerUnit;
                    sh = sprite.rect.height / sprite.pixelsPerUnit;
                }
                obs.transform.localScale = new Vector3(w / sw, h / sh, 1f);

                var col = obs.AddComponent<BoxCollider2D>();
                col.size = new Vector2(sw, sh);
            }
            else
            {
                sr.drawMode = SpriteDrawMode.Tiled;
                sr.size = new Vector2(w, h);

                var col = obs.AddComponent<BoxCollider2D>();
                col.size = new Vector2(w, h);
            }
        }
    }

    /// <summary>
    /// Destructible obstacle in carriage (wooden crates, barrels, pots, barricades).
    /// Can be attacked and destroyed by player attacks, revealing hearts, XP, or items.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public class DestructibleObstacle2D : MonoBehaviour
    {
        public static readonly System.Collections.Generic.List<DestructibleObstacle2D> ActiveObstacles = new System.Collections.Generic.List<DestructibleObstacle2D>(32);

        public int maxHp = 25;
        public int currentHp = 25;
        public string obstacleName = "Thùng Gỗ";

        private SpriteRenderer _sr;
        private Color _baseColor;
        private bool _isDestroyed = false;
        private Vector3 _restPos;
        private bool _hasRestPos = false;

        private void OnEnable()
        {
            if (!ActiveObstacles.Contains(this)) ActiveObstacles.Add(this);
        }

        private void OnDisable()
        {
            ActiveObstacles.Remove(this);
        }

        private void OnDestroy()
        {
            ActiveObstacles.Remove(this);
        }

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
            currentHp = maxHp;
            gameObject.tag = "Obstacle";
        }

        public void Initialize(string name, int hp, Color tint)
        {
            obstacleName = name;
            maxHp = hp;
            currentHp = hp;
            if (_sr != null)
            {
                _sr.color = tint;
                _baseColor = tint;
            }
        }

        public void TakeDamage(int damage, Vector2 hitSource)
        {
            if (_isDestroyed) return;

            currentHp -= damage;
            if (!_hasRestPos) { _restPos = transform.position; _hasRestPos = true; }
            transform.position = _restPos + new Vector3(Random.Range(-0.07f, 0.07f), Random.Range(-0.05f, 0.05f), 0f);

            // Flash effect
            if (_sr != null)
            {
                _sr.color = Color.white;
                CancelInvoke(nameof(ResetColor));
                Invoke(nameof(ResetColor), 0.08f);
            }

            // Damage popup
            FloatingTextManager2D.Instance?.SpawnDamageText(transform.position, damage, false);

            if (currentHp <= 0)
            {
                BreakObstacle();
            }
        }

        private void ResetColor()
        {
            if (_hasRestPos) transform.position = _restPos;
            if (_sr != null && !_isDestroyed)
            {
                _sr.color = _baseColor;
            }
        }

        private void BreakObstacle()
        {
            if (_isDestroyed) return;
            _isDestroyed = true;

            // Spawn loot drops (tỷ lệ rơi thấp, gọn gàng để tránh tràn ngập rác trên sàn tàu)
            var lootMgr = LootDropManager.Instance;
            if (lootMgr != null)
            {
                float roll = Random.value;
                if (roll < 0.08f && lootMgr.healthPickupPrefab != null)
                {
                    var hpObj = Instantiate(lootMgr.healthPickupPrefab, transform.position, Quaternion.identity);
                    if (hpObj != null) Destroy(hpObj, Core.GameConstants.ITEM_FLOOR_DESPAWN_TIME);
                }
                else if (roll < 0.25f && lootMgr.xpPickupPrefab != null)
                {
                    var xpObj = Instantiate(lootMgr.xpPickupPrefab, transform.position, Quaternion.identity);
                    if (xpObj != null)
                    {
                        var xp = xpObj.GetComponent<XPPickup2D>();
                        if (xp != null) xp.xpAmount = Random.Range(2, 5);
                        Destroy(xpObj, Core.GameConstants.ITEM_FLOOR_DESPAWN_TIME);
                    }
                }
            }

            // Splinter particle debris effect (safely normalized so high-res textures don't explode across the screen)
            float spriteW = (_sr != null && _sr.sprite != null && _sr.sprite.rect.width > 0.001f && _sr.sprite.pixelsPerUnit > 0.001f)
                ? (_sr.sprite.rect.width / _sr.sprite.pixelsPerUnit)
                : 1f;
            float normalizedScale = Mathf.Clamp(0.35f / Mathf.Max(0.5f, spriteW), 0.05f, 0.45f);

            for (int i = 0; i < 4; i++)
            {
                var chip = new GameObject("ObstacleDebris");
                chip.transform.position = transform.position + new Vector3(Random.Range(-0.25f, 0.25f), Random.Range(-0.25f, 0.25f), 0);
                chip.transform.localScale = Vector3.one * Random.Range(normalizedScale * 0.8f, normalizedScale * 1.2f);
                var csr = chip.AddComponent<SpriteRenderer>();
                csr.sprite = _sr != null ? _sr.sprite : null;
                csr.color = _baseColor;
                csr.sortingOrder = 4;
                var crb = chip.AddComponent<Rigidbody2D>();
                crb.gravityScale = 0f;
                crb.velocity = new Vector2(Random.Range(-3f, 3f), Random.Range(-3f, 3f));
                crb.angularVelocity = Random.Range(-360f, 360f);
                Destroy(chip, 0.28f);
            }

            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Animates exterior rails to give the continuous feeling of a speeding train car.
    /// </summary>
    public class SpeedingRailsScroller : MonoBehaviour
    {
        public float scrollSpeed = 16f;
        private Vector3 _initialLocalPos;

        private void Start()
        {
            _initialLocalPos = transform.localPosition;
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;
            transform.localPosition += new Vector3(0, -scrollSpeed * Time.deltaTime, 0);
            if (transform.localPosition.y <= _initialLocalPos.y - 2f)
            {
                transform.localPosition = new Vector3(_initialLocalPos.x, _initialLocalPos.y, _initialLocalPos.z);
            }
        }
    }
}
