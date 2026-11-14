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

        private void Awake()
        {
            Instance = this;
            if (pickupItemPrefab == null) pickupItemPrefab = Resources.Load<GameObject>("Prefabs/FloorItemPickup");
            if (xpPickupPrefab == null) xpPickupPrefab = Resources.Load<GameObject>("Prefabs/XPPickup");
            if (healthPickupPrefab == null) healthPickupPrefab = Resources.Load<GameObject>("Prefabs/HealthPickup");
        }

        public void DropEnemyLoot(Vector2 position, int xpValue, bool isBoss)
        {
            if (isBoss)
            {
                DropBossLoot(position, xpValue);
                return;
            }

            var rng = new System.Random();

            // === QUÁI THƯỜNG: RƠI 0-2 VẬT PHẨM (giảm lượng rơi từ quái). TỶ LỆ PHẨM CẤP: TRẮNG 60%, XANH LÁ 30%, XANH LAM 20%, VÀNG 0%, TÍM 0% ===
            int droppedCount = 0;

            // 1. Tinh thể XP (giảm 50% lượng XP rơi: 0.30f thay vì 0.60f)
            if (xpPickupPrefab != null)
            {
                var xpObj = Instantiate(xpPickupPrefab, position, Quaternion.identity);
                var xpComp = xpObj.GetComponent<XPPickup2D>();
                if (xpComp != null)
                {
                    xpComp.xpAmount = Mathf.Max(1, Mathf.RoundToInt(xpValue * 0.30f));
                }
                Destroy(xpObj, GameConstants.ITEM_FLOOR_DESPAWN_TIME);
                droppedCount++;
            }

            // 2. Bình máu (Health Pickup) - tỷ lệ rơi từ quái thường giảm xuống còn 3.5% (trước đây 8%)
            if (droppedCount < 2 && healthPickupPrefab != null && Random.value < 0.035f)
            {
                var hpObj = Instantiate(healthPickupPrefab, position + new Vector2(Random.Range(-0.4f, 0.4f), Random.Range(-0.4f, 0.4f)), Quaternion.identity);
                Destroy(hpObj, GameConstants.ITEM_FLOOR_DESPAWN_TIME);
                droppedCount++;
            }

            // 3. Rơi Vũ khí hoặc Trang bị từ quái thường: tỷ lệ rơi giảm xuống còn 3% (trước đây 6%)
            if (droppedCount < 2 && Random.value < 0.03f)
            {
                Vector2 itemOffset = new Vector2(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f));
                if (Random.value < 0.5f)
                {
                    var mobWeapon = WeaponDatabase.RollWeaponForMob(rng);
                    SpawnFloorItem(position + itemOffset, InventoryItemInstance.CreateWeapon(mobWeapon));
                }
                else
                {
                    var mobGear = EquipmentDatabase.RollEquipmentForMob(rng);
                    SpawnFloorItem(position + itemOffset, InventoryItemInstance.CreateGear(mobGear));
                }
                droppedCount++;
            }

            // 4. Rune bổ trợ - tỷ lệ rơi từ quái thường giảm xuống còn 2% (trước đây 4%)
            if (droppedCount < 2 && Random.value < 0.02f)
            {
                var rune = RuneDatabase.RollRuneDropMaxRare(rng);
                Vector2 runeOffset = new Vector2(Random.Range(-0.5f, 0.5f), Random.Range(-0.5f, 0.5f));
                SpawnFloorItem(position + runeOffset, InventoryItemInstance.CreateRune(rune));
                droppedCount++;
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
    }
}
