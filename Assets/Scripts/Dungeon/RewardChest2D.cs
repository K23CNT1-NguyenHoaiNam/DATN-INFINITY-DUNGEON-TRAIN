using UnityEngine;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(Collider2D))]
    public class RewardChest2D : MonoBehaviour
    {
        public Sprite closedSprite;
        public Sprite openSprite;
        public bool isBossChest = false;

        private SpriteRenderer _sr;
        private Sprite[] _frames;
        private bool _isOpened = false;
        private bool _isOpening = false;
        private Vector3 _baseScale = Vector3.one;

        private UI.WorldPlate _promptPlate;
        private SpriteRenderer _glowSr;
        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;

        public void SetBossChest(bool boss)
        {
            isBossChest = boss;
            ApplyChestFrames();
            if (_promptPlate != null)
            {
                string label = isBossChest
                    ? "<color=#FDE047><b>[F]</b></color> Mở Rương Boss"
                    : "<color=#FCD34D><b>[F]</b></color> Mở Rương Báu";
                Color border = isBossChest ? new Color(0.96f, 0.75f, 0.22f, 0.95f) : new Color(0.85f, 0.68f, 0.28f, 0.90f);
                _promptPlate.SetContent(label, new Color(0.05f, 0.08f, 0.14f, 0.92f), border);
            }
        }

        private void ApplyChestFrames()
        {
            _frames = isBossChest ? ChestArt.GetBossFrames() : ChestArt.GetNormalFrames();
            closedSprite = _frames[0];
            openSprite = _frames[3];
            _baseScale = isBossChest ? new Vector3(1.18f, 1.18f, 1f) : Vector3.one;
            if (_sr != null && !_isOpened && !_isOpening)
            {
                _sr.sprite = closedSprite;
                _sr.color = Color.white;
                _sr.sortingOrder = 3;
                transform.localScale = _baseScale;
            }
            if (_glowSr != null)
            {
                _glowSr.color = isBossChest
                    ? new Color(1f, 0.78f, 0.25f, 0.45f)
                    : new Color(1f, 0.90f, 0.45f, 0.28f);
            }
        }

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            ApplyChestFrames();

            // Quầng sáng nền nhẹ quanh rương
            var glowObj = new GameObject("ChestGlow");
            glowObj.transform.SetParent(transform, false);
            glowObj.transform.localPosition = new Vector3(0f, 0.15f, 0f);
            glowObj.transform.localScale = new Vector3(1.8f, 1.4f, 1f);
            _glowSr = glowObj.AddComponent<SpriteRenderer>();
            _glowSr.sprite = ChestArt.GetGlowSprite();
            _glowSr.sortingOrder = 2;
            _glowSr.color = isBossChest
                ? new Color(1f, 0.78f, 0.25f, 0.45f)
                : new Color(1f, 0.90f, 0.45f, 0.28f);
        }

        private void Start()
        {
            if (_promptPlate == null)
            {
                string label = isBossChest
                    ? "<color=#FDE047><b>[F]</b></color> Mở Rương Boss"
                    : "<color=#FCD34D><b>[F]</b></color> Mở Rương Báu";
                Color border = isBossChest ? new Color(0.96f, 0.75f, 0.22f, 0.95f) : new Color(0.85f, 0.68f, 0.28f, 0.90f);
                _promptPlate = UI.WorldPlate.Create(transform, "ChestPrompt", new Vector3(0f, 1.12f, 0f), 15, UI.UIFontConfig.WORLD_CHEST_PROMPT_FONT_SIZE, 3.2f);
                _promptPlate.SetContent(label, new Color(0.05f, 0.08f, 0.14f, 0.92f), border);
                _promptPlate.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;

            if (_glowSr != null)
            {
                float baseAlpha = _isOpened ? 0.18f : (isBossChest ? 0.48f : 0.30f);
                float pulse = Mathf.Sin(Time.time * 3.2f) * 0.08f;
                var c = _glowSr.color;
                c.a = Mathf.Clamp01(baseAlpha + pulse);
                _glowSr.color = c;
            }

            if (_isOpened || _isOpening) return;

            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (Input.GetKeyDown(KeyCode.F))
                {
                    OpenChest(_nearbyPlayer);
                }
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (_isOpened || _isOpening) return;
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player.IsAlive)
            {
                _isPlayerInRange = true;
                _nearbyPlayer = player;
                if (_promptPlate != null) _promptPlate.gameObject.SetActive(true);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player == _nearbyPlayer)
            {
                _isPlayerInRange = false;
                _nearbyPlayer = null;
                if (_promptPlate != null) _promptPlate.gameObject.SetActive(false);
            }
        }

        public void OpenChest(PlayerController2D player)
        {
            if (_isOpened || _isOpening) return;
            _isOpening = true;
            if (_promptPlate != null) _promptPlate.gameObject.SetActive(false);

            AudioManager.Instance?.PlayChestOpen();
            StartCoroutine(OpenChestRoutine(player));
        }

        private System.Collections.IEnumerator OpenChestRoutine(PlayerController2D player)
        {
            if (_frames == null || _frames.Length < 4) ApplyChestFrames();

            Vector3 originPos = transform.position;

            // Nhịp 1: Rung rương & nén nhẹ chuẩn bị bật nắp
            float shakeElapsed = 0f;
            while (shakeElapsed < 0.16f)
            {
                shakeElapsed += Time.deltaTime;
                float s = Mathf.Sin(shakeElapsed * 65f) * 0.06f;
                transform.position = originPos + new Vector3(s, 0f, 0f);
                transform.localScale = new Vector3(_baseScale.x * 1.08f, _baseScale.y * 0.90f, 1f);
                yield return null;
            }

            // Nhịp 2: Hé nắp rương lộ ánh sáng bên trong
            transform.position = originPos;
            if (_sr != null && _frames != null && _frames.Length > 1) _sr.sprite = _frames[1];
            transform.localScale = new Vector3(_baseScale.x * 1.12f, _baseScale.y * 0.94f, 1f);
            yield return new WaitForSeconds(0.08f);

            // Nhịp 3: Bật nắp bung lên + ánh sáng + hạt lấp lánh
            if (_sr != null && _frames != null && _frames.Length > 2) _sr.sprite = _frames[2];
            SpawnOpenSparkles(originPos + Vector3.up * 0.35f, isBossChest ? 14 : 9);

            float jumpElapsed = 0f;
            while (jumpElapsed < 0.16f)
            {
                jumpElapsed += Time.deltaTime;
                float t = jumpElapsed / 0.16f;
                float arc = Mathf.Sin(t * Mathf.PI) * 0.32f;
                transform.position = originPos + new Vector3(0f, arc, 0f);
                float sx = Mathf.Lerp(_baseScale.x * 0.92f, _baseScale.x * 1.16f, t);
                float sy = Mathf.Lerp(_baseScale.y * 1.18f, _baseScale.y * 0.95f, t);
                transform.localScale = new Vector3(sx, sy, 1f);
                yield return null;
            }

            // Nhịp 4: Chốt trạng thái Đã Mở đầy kho báu + rơi vật phẩm
            transform.position = originPos;
            transform.localScale = _baseScale;
            if (_sr != null && _frames != null && _frames.Length > 3) _sr.sprite = _frames[3];
            _isOpening = false;
            _isOpened = true;

            DropChestRewards(player);
        }

        private void SpawnOpenSparkles(Vector3 center, int count)
        {
            var spSprite = ChestArt.GetSparkleSprite();
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("ChestSparkle");
                go.transform.position = center;
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = spSprite;
                sr.sortingOrder = 12;
                sr.color = isBossChest
                    ? (i % 2 == 0 ? new Color(1f, 0.88f, 0.25f) : new Color(0.45f, 0.92f, 1f))
                    : (i % 2 == 0 ? new Color(1f, 0.92f, 0.4f) : Color.white);
                float ang = (i * (360f / count) + Random.Range(-15f, 15f)) * Mathf.Deg2Rad;
                float spd = Random.Range(1.8f, 3.6f);
                var fx = go.AddComponent<ChestSparkleFx>();
                fx.velocity = new Vector2(Mathf.Cos(ang) * spd, Mathf.Abs(Mathf.Sin(ang)) * spd + 1.2f);
            }
        }

        private void DropChestRewards(PlayerController2D player)
        {

            var run = player.Run;
            int carriage = CarriageManager.Instance != null ? CarriageManager.Instance.currentCarriage : 1;
            var rng = new System.Random();

            // Kiểm tra quy tắc: Ưu tiên rơi ra vũ khí từ rương nếu vũ khí trên người chơi đang sử dụng còn <= 50% độ bền
            bool weaponLowDurability = false;
            if (run != null)
            {
                if (run.equippedWeapon == null)
                {
                    weaponLowDurability = true;
                }
                else if (run.equippedWeapon.durability <= run.equippedWeapon.maxDurability * 0.5f)
                {
                    weaponLowDurability = true;
                }
            }

            // Số lượng vật phẩm rơi từ rương: từ 0 đến 5 vật phẩm
            // Tỷ lệ phẩm cấp vũ khí/trang bị: Trắng 40%, Xanh lá 30%, Xanh lam 15%, Tím 10%, Vàng 5%
            int maxChestItems = rng.Next(2, 6); // Rơi 2 đến 5 vật phẩm
            int currentDropped = 0;

            Vector2 origin = transform.position;

            // 1. Rơi vũ khí (chắc chắn rơi nếu vũ khí hỏng, bình thường theo xác suất)
            float weaponDropChance = weaponLowDurability ? 1.0f : 0.50f;
            if (currentDropped < maxChestItems && Random.value < weaponDropChance)
            {
                var weapon = WeaponDatabase.RollWeaponForChest(rng);
                Vector2 dropOffset = new Vector2(Random.Range(-1.7f, 1.7f), Random.Range(-1.6f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItemFromChest(origin, origin + dropOffset, InventoryItemInstance.CreateWeapon(weapon));
                currentDropped++;
            }

            // 2. Rơi trang bị (giáp, mũ, giày, nhẫn) theo tỷ lệ 40% Trắng / 30% Xanh lá / 15% Lam / 10% Tím / 5% Vàng
            if (currentDropped < maxChestItems)
            {
                var gear = EquipmentDatabase.RollEquipmentForChest(rng);
                Vector2 gearOffset = new Vector2(Random.Range(-1.7f, 1.7f), Random.Range(-1.6f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItemFromChest(origin, origin + gearOffset, InventoryItemInstance.CreateGear(gear));
                currentDropped++;
            }

            // 3. Rơi Túi Đồ (Bag / Balo mở rộng sức chứa hành trang)
            bool needsBagUpgrade = run == null || run.equippedBag == null || run.equippedBag.rarity < Rarity.RARE;
            float bagDropChance = needsBagUpgrade ? 0.40f : 0.20f;
            if (currentDropped < maxChestItems && Random.value < bagDropChance)
            {
                var bag = EquipmentDatabase.RollBagDrop(rng, carriage);
                if (bag != null)
                {
                    Vector2 bagOffset = new Vector2(Random.Range(-1.7f, 1.7f), Random.Range(-1.6f, 0.5f));
                    LootDropManager.Instance?.SpawnFloorItemFromChest(origin, origin + bagOffset, InventoryItemInstance.CreateBag(bag));
                    currentDropped++;
                }
            }

            // 4. Rơi Rune ngẫu nhiên
            if (currentDropped < maxChestItems && Random.value < 0.70f)
            {
                var rune = RuneDatabase.RollRuneDrop(rng, carriage);
                Vector2 runeOffset = new Vector2(Random.Range(-1.7f, 1.7f), Random.Range(-1.6f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItemFromChest(origin, origin + runeOffset, InventoryItemInstance.CreateRune(rune));
                currentDropped++;
            }

            // 4b. Rơi Đồng Vàng từ rương báu: ~10, 15 đồng / 50% tỉ lệ ra
            if (Random.value < 0.50f)
            {
                int chestGold = Random.Range(10, 16); // 10 đến 15 đồng vàng
                Vector2 goldOffset = new Vector2(Random.Range(-1.1f, 1.1f), -0.8f);
                LootDropManager.Instance?.SpawnGoldFromChest(origin, origin + goldOffset, chestGold);
            }

            // 5. Rơi Thức ăn cho Pet
            if (currentDropped < maxChestItems && Random.value < 0.60f)
            {
                var food = PetDatabase.RollPetFoodDrop(rng);
                Vector2 foodOffset = new Vector2(Random.Range(-1.7f, 1.7f), Random.Range(-1.6f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItemFromChest(origin, origin + foodOffset, InventoryItemInstance.CreatePetFood(food));
                currentDropped++;
            }

            // 6. Rơi Pet đồng hành nếu may mắn
            if (currentDropped < maxChestItems && Random.value < 0.25f)
            {
                var pet = PetDatabase.RollPetDrop(rng, carriage);
                Vector2 petOffset = new Vector2(Random.Range(-1.7f, 1.7f), Random.Range(-1.6f, 0.5f));
                LootDropManager.Instance?.SpawnFloorItemFromChest(origin, origin + petOffset, InventoryItemInstance.CreatePet(pet));
                currentDropped++;
            }

            // 7. Rơi tinh thể XP và Máu bổ trợ
            int xpCount = isBossChest ? 8 : 4;
            for (int i = 0; i < xpCount; i++)
            {
                Vector2 xpOffset = new Vector2(Random.Range(-1.8f, 1.8f), Random.Range(-1.8f, 0.8f));
                LootDropManager.Instance?.DropEnemyLoot(origin + xpOffset, isBossChest ? 28 : 15, false);
            }

            // 8. Rương Boss thưởng thêm trang bị + vàng nhảy ra khỏi rương
            if (isBossChest)
            {
                var bonusGear = EquipmentDatabase.RollEquipmentForChest(rng);
                if (bonusGear != null)
                {
                    Vector2 gOff = new Vector2(Random.Range(-1.8f, 1.8f), Random.Range(-1.4f, 0.6f));
                    LootDropManager.Instance?.SpawnFloorItemFromChest(origin, origin + gOff, InventoryItemInstance.CreateGear(bonusGear));
                }
                LootDropManager.Instance?.SpawnGoldFromChest(origin, origin + new Vector2(0f, -1.0f), Random.Range(25, 41));
            }
        }
    }

    public class ChestSparkleFx : MonoBehaviour
    {
        public Vector2 velocity;
        private float _life = 0.55f;
        private float _age;
        private SpriteRenderer _sr;

        private void Awake() => _sr = GetComponent<SpriteRenderer>();

        private void Update()
        {
            _age += Time.deltaTime;
            if (_age >= _life) { Destroy(gameObject); return; }
            velocity.y -= 6.5f * Time.deltaTime;
            transform.position += (Vector3)(velocity * Time.deltaTime);
            float t = _age / _life;
            transform.localScale = Vector3.one * Mathf.Lerp(1.1f, 0.15f, t);
            if (_sr != null)
            {
                var c = _sr.color;
                c.a = 1f - t;
                _sr.color = c;
            }
        }
    }
}
