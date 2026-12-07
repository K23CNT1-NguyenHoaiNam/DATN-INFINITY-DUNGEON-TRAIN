using UnityEngine;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.Dungeon
{
    public class LootDropManager : MonoBehaviour
    {
        public static LootDropManager Instance { get; private set; }

        public GameObject pickupItemPrefab;
        public GameObject xpPickupPrefab;
        public GameObject healthPickupPrefab;
        public GameObject goldPickupPrefab;

        private void Awake()
        {
            Instance = this;
            if (pickupItemPrefab == null) pickupItemPrefab = Resources.Load<GameObject>("Prefabs/FloorItemPickup");
            if (xpPickupPrefab == null) xpPickupPrefab = Resources.Load<GameObject>("Prefabs/XPPickup");
            if (healthPickupPrefab == null) healthPickupPrefab = Resources.Load<GameObject>("Prefabs/HealthPickup");
            if (goldPickupPrefab == null) goldPickupPrefab = Resources.Load<GameObject>("Prefabs/GoldPickup");
        }

        public void DropEnemyLoot(Vector2 position, int xpValue, bool isBoss)
        {
            if (isBoss)
            {
                DropBossLoot(position, xpValue);
                return;
            }

            var rng = new System.Random();

            // =========================================================================
            // TỶ LỆ RƠI ĐỒ TỪ QUÁI THƯỜNG: CỐ ĐỊNH 10% (FLAT - KHÔNG TĂNG TIẾN)
            // Tránh tình trạng rơi quá nhiều vật phẩm làm che khuất và cản trở người chơi.
            // 90% quái thường chết sẽ KHÔNG rơi đồ trên sàn; 10% may mắn rơi tối đa 1 món duy nhất.
            // =========================================================================
            const float MOB_ITEM_DROP_CHANCE = 0.10f;

            // 1. Tinh thể XP: Quái rơi 1 tinh thể XP để người chơi thăng cấp
            if (xpPickupPrefab != null)
            {
                var xpObj = Instantiate(xpPickupPrefab, position, Quaternion.identity);
                var xpComp = xpObj.GetComponent<XPPickup2D>();
                if (xpComp != null)
                {
                    xpComp.xpAmount = Mathf.Max(1, Mathf.RoundToInt(xpValue * 0.30f));
                }
                Destroy(xpObj, GameConstants.ITEM_FLOOR_DESPAWN_TIME);
            }

            // 1b. Tiền tệ Đồng Vàng: Tỷ lệ rơi vừa phải (20%), rơi 1-2 đồng
            if (Random.value < 0.20f)
            {
                int goldAmount = Random.Range(1, 3);
                SpawnGold(position + new Vector2(Random.Range(-0.25f, 0.25f), Random.Range(-0.25f, 0.25f)), goldAmount);
            }

            // 2. VẬT PHẨM TRÊN SÀN (Trang bị / Vũ khí / Rune / Nguyên liệu rèn / Bình máu):
            // ĐÚNG 10% CƠ HỘI RƠI VẬT PHẨM - TỐI ĐA 1 VẬT PHẨM DUY NHẤT CHO MỖI CON QUÁI!
            if (Random.value < MOB_ITEM_DROP_CHANCE)
            {
                Vector2 itemOffset = new Vector2(Random.Range(-0.35f, 0.35f), Random.Range(-0.35f, 0.35f));
                float rollType = Random.value;

                if (rollType < 0.50f)
                {
                    // 50% trong nhóm 10%: Rơi nguyên liệu rèn Lò Rèn Người Lùn (1 món duy nhất)
                    float rollMat = Random.value;
                    if (rollMat < 0.65f)
                    {
                        SpawnCraftMaterial(position + itemOffset, "iron_scrap", "Mảnh Sắt Rèn", "Nguyên liệu chế tạo từ quái vật, dùng để rèn trang bị tại Lò rèn Người Lùn.", Rarity.COMMON);
                    }
                    else if (rollMat < 0.90f)
                    {
                        SpawnCraftMaterial(position + itemOffset, "aether_core", "Lõi Tinh Thể Aether", "Khối tinh thể ma thuật dùng để kết hợp và nâng cấp trang bị cao cấp.", Rarity.RARE);
                    }
                    else
                    {
                        SpawnCraftMaterial(position + itemOffset, "forge_rune", "Đá Cổ Ngữ Lò Rèn", "Đá cổ ngữ huyền bí giúp cường hóa vũ khí lên bậc Sử Thi.", Rarity.EPIC);
                    }
                }
                else if (rollType < 0.75f)
                {
                    // 25% trong nhóm 10%: Rơi Vũ khí hoặc Trang bị (TUYỆT ĐỐI 0% HUYỀN THOẠI/SỬ THI)
                    if (Random.value < 0.5f)
                    {
                        var mobWeapon = WeaponDatabase.RollWeaponForMob(rng);
                        if (mobWeapon != null && (mobWeapon.rarity == Rarity.LEGENDARY || mobWeapon.rarity == Rarity.EPIC))
                        {
                            mobWeapon = WeaponDatabase.RollWeaponOfRarity(rng, Rarity.RARE);
                        }
                        if (mobWeapon != null)
                        {
                            SpawnFloorItem(position + itemOffset, InventoryItemInstance.CreateWeapon(mobWeapon));
                        }
                    }
                    else
                    {
                        var mobGear = EquipmentDatabase.RollEquipmentForMob(rng);
                        if (mobGear != null && (mobGear.rarity == Rarity.LEGENDARY || mobGear.rarity == Rarity.EPIC))
                        {
                            mobGear = EquipmentDatabase.RollEquipmentOfRarity(rng, Rarity.RARE);
                        }
                        if (mobGear != null)
                        {
                            SpawnFloorItem(position + itemOffset, InventoryItemInstance.CreateGear(mobGear));
                        }
                    }
                }
                else if (rollType < 0.90f)
                {
                    // 15% trong nhóm 10%: Rơi 1 Rune bổ trợ (Tối đa bậc Hiếm - Rare)
                    var rune = RuneDatabase.RollRuneDropMaxRare(rng);
                    if (rune != null)
                    {
                        SpawnFloorItem(position + itemOffset, InventoryItemInstance.CreateRune(rune));
                    }
                }
                else
                {
                    // 10% trong nhóm 10%: Rơi 1 Bình máu (Health Pickup)
                    if (healthPickupPrefab != null)
                    {
                        var hpObj = Instantiate(healthPickupPrefab, position + itemOffset, Quaternion.identity);
                        Destroy(hpObj, GameConstants.ITEM_FLOOR_DESPAWN_TIME);
                    }
                }
            }
        }

        /// <summary>
        /// Boss rơi đồ: 90% sẽ rơi ra vật phẩm VÀNG (Legendary) và 10% ngẫu nhiên các cấp bậc khác (Tím / Xanh lam).
        /// Tổng cộng tối đa 5 vật phẩm rơi ra.
        /// </summary>
        public void DropBossLoot(Vector2 position, int xpValue)
        {
            var rng = new System.Random();
            int carriage = CarriageManager.Instance != null ? CarriageManager.Instance.currentCarriage : 1;

            // [TIỀN TỆ ĐỒNG VÀNG BOSS] 100% rơi 50 Đồng Vàng
            SpawnGold(position + new Vector2(0f, -0.6f), 50);

            // [NGUYÊN LIỆU RÈN NGƯỜI LÙN BOSS] 100% rơi 2-3 nguyên liệu cao cấp
            SpawnCraftMaterial(position + new Vector2(-1.2f, 0.4f), "aether_core", "Lõi Tinh Thể Aether", "Khối tinh thể ma thuật dùng để kết hợp và nâng cấp trang bị cao cấp.", Rarity.RARE);
            SpawnCraftMaterial(position + new Vector2(1.2f, 0.4f), "forge_rune", "Đá Cổ Ngữ Lò Rèn", "Đá cổ ngữ huyền bí giúp cường hóa vũ khí lên bậc Sử Thi.", Rarity.EPIC);

            // [VẬT PHẨM 1] 90% RA VŨ KHÍ HOẶC TRANG BỊ VÀNG, 10% RA ĐỒ CẤP KHÁC (TÍM / LAM)
            Vector2 primaryOffset = new Vector2(0f, 0.6f);
            Rarity bossLootRarity = (Random.value < 0.90f) ? Rarity.LEGENDARY : (Random.value < 0.70f ? Rarity.EPIC : Rarity.RARE);
            if (Random.value < 0.5f)
            {
                var bossWeapon = WeaponDatabase.RollWeaponOfRarity(rng, bossLootRarity);
                SpawnFloorItem(position + primaryOffset, InventoryItemInstance.CreateWeapon(bossWeapon));
            }
            else
            {
                var bossGear = EquipmentDatabase.RollEquipmentOfRarity(rng, bossLootRarity);
                SpawnFloorItem(position + primaryOffset, InventoryItemInstance.CreateGear(bossGear));
            }

            // [VẬT PHẨM 2] Tinh thể XP khổng lồ từ Boss
            if (xpPickupPrefab != null)
            {
                var xpObj = Instantiate(xpPickupPrefab, position + new Vector2(-1.2f, -0.4f), Quaternion.identity);
                var xpComp = xpObj.GetComponent<XPPickup2D>();
                if (xpComp != null)
                {
                    xpComp.xpAmount = Mathf.Max(30, Mathf.RoundToInt(xpValue * 0.5f));
                }
                Destroy(xpObj, GameConstants.ITEM_FLOOR_DESPAWN_TIME);
            }

            // [VẬT PHẨM 3] Bình máu lớn hồi phục
            if (healthPickupPrefab != null)
            {
                var hpObj = Instantiate(healthPickupPrefab, position + new Vector2(1.2f, -0.4f), Quaternion.identity);
                Destroy(hpObj, GameConstants.ITEM_FLOOR_DESPAWN_TIME);
            }

            // [VẬT PHẨM 4] Rune bổ trợ ngẫu nhiên
            var bossRune = RuneDatabase.RollRuneDrop(rng, carriage);
            SpawnFloorItem(position + new Vector2(-0.8f, 1.0f), InventoryItemInstance.CreateRune(bossRune));

            // [VẬT PHẨM 5] Thức ăn cho Pet hoặc Trang bị phụ (tối đa tổng cộng 5 vật phẩm, tuyệt đối không ra đồ vàng thứ 2)
            if (Random.value < 0.60f)
            {
                var petFood = PetDatabase.RollPetFoodDrop(rng);
                SpawnFloorItem(position + new Vector2(0.8f, 1.0f), InventoryItemInstance.CreatePetFood(petFood));
            }
            else
            {
                var bonusGear = EquipmentDatabase.RollEquipmentDrop(rng, carriage);
                // Đảm bảo không rơi thêm đồ vàng thứ 2
                if (bonusGear.rarity == Rarity.LEGENDARY)
                {
                    bonusGear = EquipmentDatabase.RollEquipmentOfRarity(rng, Rarity.EPIC);
                }
                SpawnFloorItem(position + new Vector2(0.8f, 1.0f), InventoryItemInstance.CreateGear(bonusGear));
            }
        }

        public void DropRandomEquipmentOrWeapon(Vector2 position)
        {
            var rng = new System.Random();
            int carriage = CarriageManager.Instance != null ? CarriageManager.Instance.currentCarriage : 1;

            if (Random.value < 0.5f)
            {
                var weapon = WeaponDatabase.RollWeaponDrop(rng, carriage);
                SpawnFloorItem(position, InventoryItemInstance.CreateWeapon(weapon));
            }
            else
            {
                var gear = EquipmentDatabase.RollEquipmentDrop(rng, carriage);
                SpawnFloorItem(position, InventoryItemInstance.CreateGear(gear));
            }
        }

        public void SpawnFloorItem(Vector2 position, InventoryItemInstance item)
        {
            if (pickupItemPrefab != null && item != null)
            {
                var obj = Instantiate(pickupItemPrefab, position, Quaternion.identity);
                var pickup = obj.GetComponent<FloorItemPickup2D>();
                if (pickup != null)
                {
                    pickup.Initialize(item);
                }
                Destroy(obj, GameConstants.ITEM_FLOOR_DESPAWN_TIME);
            }
        }

        public void SpawnFloorItemFromChest(Vector2 chestOrigin, Vector2 landingPosition, InventoryItemInstance item)
        {
            if (pickupItemPrefab == null || item == null) return;
            var obj = Instantiate(pickupItemPrefab, chestOrigin, Quaternion.identity);
            var pickup = obj.GetComponent<FloorItemPickup2D>();
            if (pickup != null) pickup.Initialize(item);
            var arc = obj.AddComponent<LootPopArc2D>();
            arc.Launch(chestOrigin + Vector2.up * 0.25f, landingPosition, Random.Range(1.1f, 1.55f), Random.Range(0.38f, 0.48f));
            Destroy(obj, GameConstants.ITEM_FLOOR_DESPAWN_TIME);
        }

        public void SpawnGoldFromChest(Vector2 chestOrigin, Vector2 landingPosition, int amount)
        {
            if (amount <= 0) return;
            SpawnGold(chestOrigin, amount);
            // Attach arc to most recently spawned gold object if found
            var golds = FindObjectsOfType<GoldPickup2D>();
            for (int i = golds.Length - 1; i >= 0; i--)
            {
                if (Vector2.Distance(golds[i].transform.position, chestOrigin) < 0.1f && golds[i].GetComponent<LootPopArc2D>() == null)
                {
                    var arc = golds[i].gameObject.AddComponent<LootPopArc2D>();
                    arc.Launch(chestOrigin + Vector2.up * 0.25f, landingPosition, Random.Range(1.0f, 1.4f), 0.38f);
                    break;
                }
            }
        }

        public void SpawnGold(Vector2 position, int amount)
        {
            if (amount <= 0) return;
            GameObject goldObj;
            if (goldPickupPrefab != null)
            {
                goldObj = Instantiate(goldPickupPrefab, position, Quaternion.identity);
            }
            else
            {
                goldObj = new GameObject("GoldPickup", typeof(CircleCollider2D), typeof(SpriteRenderer), typeof(GoldPickup2D));
                goldObj.transform.position = position;
                var col = goldObj.GetComponent<CircleCollider2D>();
                if (col != null)
                {
                    col.isTrigger = true;
                    col.radius = 0.4f;
                }
            }

            var gp = goldObj.GetComponent<GoldPickup2D>();
            if (gp != null)
            {
                gp.goldAmount = amount;
            }
            Destroy(goldObj, GameConstants.ITEM_FLOOR_DESPAWN_TIME);
        }

        public void SpawnCraftMaterial(Vector2 position, string id, string name, string desc, Rarity rarity)
        {
            var mat = new CraftMaterialItemInstance
            {
                id = id,
                materialName = name,
                description = desc,
                count = 1,
                rarity = rarity
            };
            SpawnFloorItem(position, InventoryItemInstance.CreateCraftMaterial(mat));
        }
    }

    /// <summary>Hiệu ứng vật phẩm nhảy bật ra khỏi rương theo quỹ đạo parabol + nảy nhẹ khi chạm sàn.</summary>
    public class LootPopArc2D : MonoBehaviour
    {
        private Vector2 _start, _end;
        private float _height, _duration, _elapsed;
        private bool _active;
        private Collider2D _col;

        public void Launch(Vector2 start, Vector2 end, float height = 1.25f, float duration = 0.42f)
        {
            _start = start;
            _end = end;
            _height = height;
            _duration = Mathf.Max(0.18f, duration);
            _elapsed = 0f;
            _active = true;
            transform.position = start;
            _col = GetComponent<Collider2D>();
            if (_col != null) _col.enabled = false;
        }

        private void Update()
        {
            if (!_active) return;
            _elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_elapsed / _duration);
            Vector2 flat = Vector2.Lerp(_start, _end, t);
            // Parabol chính + 1 nhịp nảy nhỏ ở cuối
            float arc = t < 0.78f
                ? Mathf.Sin((t / 0.78f) * Mathf.PI) * _height
                : Mathf.Sin(((t - 0.78f) / 0.22f) * Mathf.PI) * (_height * 0.22f);
            transform.position = new Vector3(flat.x, flat.y + arc, 0f);
            float popScale = t < 0.2f ? Mathf.Lerp(0.45f, 1.12f, t / 0.2f) : Mathf.Lerp(1.12f, 1.0f, (t - 0.2f) / 0.8f);
            transform.localScale = new Vector3(popScale, popScale, 1f);

            if (t >= 1f)
            {
                _active = false;
                transform.position = _end;
                transform.localScale = Vector3.one;
                if (_col != null) _col.enabled = true;
                Destroy(this);
            }
        }
    }
}
