using System;
using System.Collections.Generic;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.UI;

namespace InfiniteDungeon.Systems
{
    public class RunState
    {
        public int seed;
        public int level = 1;
        public int xp = 0;
        public int xpToNextLevel = 20;
        public int gold = 0;
        public int score = 0;
        public int currentCarriage = 1;
        public int carriagesCleared = 0;

        // Player Stats
        public PlayerStats playerStats = new PlayerStats();
        public WeaponStats weaponStats = new WeaponStats();

        // Equipment Slots
        public WeaponItemInstance equippedWeapon;
        public Dictionary<EquipmentSlot, EquipmentItemInstance> equippedGear = new Dictionary<EquipmentSlot, EquipmentItemInstance>();
        public BagData equippedBag;
        public PetItemInstance[] equippedPets = new PetItemInstance[GameConstants.MAX_EQUIPPED_PETS];

        // Backpack Inventory (Dynamic capacity based on bag)
        public List<InventoryItemInstance> inventory = new List<InventoryItemInstance>();

        // Upgrades Acquired
        public Dictionary<string, int> activeUpgrades = new Dictionary<string, int>();

        // Events
        public event Action OnStatsChanged;
        public event Action<EquipmentItemInstance> OnGearBroken;
        public event Action<WeaponItemInstance> OnWeaponBroken;
        public event Action<int> OnLevelUp;
        public event Action<int> OnDamageTaken;
        public event Action OnEquipmentChanged;

        public RunState(int runSeed = 12345)
        {
            seed = runSeed;
            playerStats.maxArmor = 100;
            playerStats.currentArmor = 100f;
            playerStats.armor = 100;
            InitializeDefaultInventory();
            RecalculateStats();
        }

        private void InitializeDefaultInventory()
        {
            equippedBag = EquipmentDatabase.Bags["small_pouch"];
            int capacity = equippedBag.capacity;
            inventory.Clear();
            for (int i = 0; i < capacity; i++)
            {
                inventory.Add(null);
            }

            // Default starting weapon is picked via WeaponSelectUI popup
            SetWeapon(null);
        }

        public int GetBackpackCapacity()
        {
            return equippedBag != null ? equippedBag.capacity : 8;
        }

        public void EnsureInventoryCapacity()
        {
            int capacity = Math.Max(0, Math.Min(GetBackpackCapacity(), 64));
            while (inventory.Count < capacity && inventory.Count < 64)
            {
                inventory.Add(null);
            }
            if (inventory.Count > capacity)
            {
                // If capacity shrank, trim excess nulls
                while (inventory.Count > capacity && inventory[inventory.Count - 1] == null)
                {
                    inventory.RemoveAt(inventory.Count - 1);
                }
            }
        }

        public void SetWeapon(WeaponItemInstance weapon)
        {
            equippedWeapon = weapon;
            RecalculateStats();
            OnEquipmentChanged?.Invoke();
        }

        public void EquipGear(EquipmentItemInstance gear)
        {
            if (gear == null) return;
            equippedGear[gear.slot] = gear;
            RecalculateStats();
            OnEquipmentChanged?.Invoke();
        }

        public EquipmentItemInstance UnequipGear(EquipmentSlot slot)
        {
            if (equippedGear.TryGetValue(slot, out var g))
            {
                equippedGear.Remove(slot);
                RecalculateStats();
                OnEquipmentChanged?.Invoke();
                return g;
            }
            return null;
        }

        public void EquipBag(BagData bag)
        {
            if (bag == null) return;
            equippedBag = bag;
            EnsureInventoryCapacity();
            RecalculateStats();
            OnEquipmentChanged?.Invoke();
        }

        public bool EquipPet(PetItemInstance pet, int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= GameConstants.MAX_EQUIPPED_PETS) return false;
            equippedPets[slotIndex] = pet;
            RecalculateStats();
            OnEquipmentChanged?.Invoke();
            return true;
        }

        public PetItemInstance UnequipPet(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= GameConstants.MAX_EQUIPPED_PETS) return null;
            var pet = equippedPets[slotIndex];
            equippedPets[slotIndex] = null;
            RecalculateStats();
            OnEquipmentChanged?.Invoke();
            return pet;
        }

        public bool HasUpgrade(string upgradeId)
        {
            return activeUpgrades.ContainsKey(upgradeId) && activeUpgrades[upgradeId] > 0;
        }

        public int GetUpgradeStacks(string upgradeId)
        {
            return activeUpgrades.TryGetValue(upgradeId, out int stacks) ? stacks : 0;
        }

        public void AddUpgrade(string upgradeId)
        {
            if (activeUpgrades.ContainsKey(upgradeId))
                activeUpgrades[upgradeId]++;
            else
                activeUpgrades[upgradeId] = 1;

            if (upgradeId == "inf_vitality")
            {
                Heal(50);
            }
            else if (upgradeId == "inf_fortune")
            {
                AddGold(60);
            }

            RecalculateStats();
        }

        /// <summary>
        /// Recalculates all character and weapon stats from gear, runes, upgrades, and pet buffs.
        /// </summary>
        public void RecalculateStats()
        {
            // Base player stats
            playerStats.maxHp = GameConstants.BASE_PLAYER_HP;
            playerStats.damage = GameConstants.BASE_DAMAGE_MULTIPLIER;
            playerStats.attackSpeed = GameConstants.BASE_ATTACK_SPEED_MULTIPLIER;
            playerStats.speed = GameConstants.BASE_PLAYER_SPEED;
            playerStats.critChance = GameConstants.BASE_CRIT_CHANCE;
            playerStats.critMultiplier = GameConstants.BASE_CRIT_MULTIPLIER;
            playerStats.lifeSteal = 0f;
            playerStats.projectileCount = 1;
            playerStats.piercingCount = 0;
            playerStats.maxArmor = 100; // 100 giáp khởi đầu
            playerStats.armorRegenInterval = 5.0f; // Mỗi 5s hồi giáp
            playerStats.armorRegenAmount = 2; // Hồi 2 giáp
            playerStats.armorRegenReduction = 0f;
            playerStats.armor = 100;

            // Apply equipped bag bonuses (Buff tăng tốc chạy giảm 50% hiệu lực)
            if (equippedBag != null)
            {
                playerStats.maxHp += equippedBag.bonusHp;
                playerStats.speed += equippedBag.bonusSpeed * 0.5f;
            }

            // Apply equipped gear modifiers & runes
            foreach (var kvp in equippedGear)
            {
                var gear = kvp.Value;
                if (gear == null) continue;

                var mods = gear.modifiers;
                playerStats.maxHp += mods.modMaxHp;
                playerStats.speed += mods.modSpeed * 0.5f; // Buff tăng tốc chạy từ trang bị giảm 50% hiệu lực
                playerStats.damage += mods.modDamage;
                playerStats.attackSpeed += mods.modAttackSpeed;
                playerStats.critChance += mods.modCritChance;
                playerStats.lifeSteal += mods.modLifeSteal;
                playerStats.maxArmor += mods.modArmor;
                playerStats.armorRegenReduction += mods.modArmorRegenReduction;
                playerStats.armorRegenAmount += mods.modArmorRegenAmount;

                // Socketed runes in gear
                if (gear.socketedRunes != null)
                {
                    foreach (var rune in gear.socketedRunes)
                    {
                        ApplyRuneStat(rune);
                    }
                }
            }

            // Apply weapon stats & weapon socketed runes
            if (equippedWeapon != null)
            {
                weaponStats = equippedWeapon.stats.Clone();
                if (equippedWeapon.socketedRunes != null)
                {
                    foreach (var rune in equippedWeapon.socketedRunes)
                    {
                        ApplyRuneStat(rune);
                    }
                }
            }
            else
            {
                weaponStats = new WeaponStats { damage = 8, cooldown = 500f, range = 50f };
            }

            // Apply upgrades (Buff tăng tốc chạy từ thẻ nâng cấp giảm 50% hiệu lực)
            foreach (var kvp in activeUpgrades)
            {
                string id = kvp.Key;
                int stacks = kvp.Value;
                var def = UpgradeDatabase.GetUpgrade(id);
                if (def.HasValue)
                {
                    playerStats.damage += stacks * def.Value.bonusDamage;
                    playerStats.attackSpeed += stacks * def.Value.bonusAttackSpeed;
                    playerStats.speed += stacks * (def.Value.bonusSpeed * 0.5f);
                    playerStats.maxHp += stacks * def.Value.bonusMaxHp;
                    playerStats.critChance += stacks * def.Value.bonusCritChance;
                    playerStats.lifeSteal += stacks * def.Value.bonusLifeSteal;
                    playerStats.projectileCount += stacks * def.Value.bonusProjectiles;
                    playerStats.piercingCount += stacks * def.Value.bonusPiercing;
                    playerStats.maxArmor += stacks * def.Value.bonusArmor;
                    playerStats.armorRegenReduction += stacks * def.Value.bonusArmorRegenReduction;
                    playerStats.armorRegenAmount += stacks * def.Value.bonusArmorRegenAmount;
                }
            }

            // [ARCHERO]: Huyết Chiến Cuồng Nộ (Rage) - Máu càng thấp sát thương càng cao (tối đa +80%)
            if (HasUpgrade("archero_rage"))
            {
                float missingHpPct = 1f - UnityEngine.Mathf.Clamp01((float)playerStats.currentHp / UnityEngine.Mathf.Max(1, playerStats.maxHp));
                playerStats.damage += missingHpPct * 0.80f;
            }

            // Apply pet companion buffs
            for (int i = 0; i < GameConstants.MAX_EQUIPPED_PETS; i++)
            {
                var pet = equippedPets[i];
                if (pet != null && pet.buffs != null)
                {
                    playerStats.damage *= pet.buffs.damageMul;
                    playerStats.critChance += (pet.buffs.critBonus / 100f);
                }
            }

            // Clamp current HP and Armor
            if (playerStats.currentHp > playerStats.maxHp)
            {
                playerStats.currentHp = playerStats.maxHp;
            }
            if (playerStats.currentArmor > playerStats.maxArmor)
            {
                playerStats.currentArmor = playerStats.maxArmor;
            }
            playerStats.armor = UnityEngine.Mathf.RoundToInt(playerStats.currentArmor);

            OnStatsChanged?.Invoke();
        }

        private void ApplyRuneStat(RuneItemInstance rune)
        {
            if (rune == null) return;
            switch (rune.statType)
            {
                case "damage": playerStats.damage += rune.statValue; break;
                case "attackSpeed": playerStats.attackSpeed += rune.statValue; break;
                case "speed": playerStats.speed += rune.statValue * 0.5f; break; // Buff tốc chạy từ rune giảm 50%
                case "critChance": playerStats.critChance += rune.statValue; break;
                case "lifeSteal": playerStats.lifeSteal += rune.statValue; break;
                case "projectiles": playerStats.projectileCount += (int)rune.statValue; break;
                case "piercing": playerStats.piercingCount += (int)rune.statValue; break;
            }
        }

        /// <summary>
        /// Sát thương lên người chơi: Trừ độ bền của trang bị chính (Mũ, Giáp, Giày, Phụ kiện) mỗi hit.
        /// Khi độ bền trang bị về 0, trang bị vỡ và toàn bộ Rune được hoàn lại vào túi đồ.
        /// </summary>
        /// <summary>
        /// Sát thương lên người chơi: Trừ thẳng vào thanh giáp sau đó mới đến thanh máu.
        /// Giảm độ bền của trang bị chính (Mũ, Giáp, Giày, Phụ kiện) mỗi hit.
        /// Khi độ bền trang bị về 0, trang bị vỡ và toàn bộ Rune được hoàn lại vào túi đồ.
        /// </summary>
        public (int damageToArmor, int damageToHp) TakeDamageWithArmor(int rawAmount)
        {
            int damageToArmor = 0;
            int damageToHp = 0;

            if (playerStats.currentArmor > 0)
            {
                if (playerStats.currentArmor >= rawAmount)
                {
                    damageToArmor = rawAmount;
                    playerStats.currentArmor -= rawAmount;
                    damageToHp = 0;
                }
                else
                {
                    damageToArmor = UnityEngine.Mathf.RoundToInt(playerStats.currentArmor);
                    damageToHp = rawAmount - damageToArmor;
                    playerStats.currentArmor = 0;
                }
            }
            else
            {
                damageToHp = rawAmount;
            }

            playerStats.armor = UnityEngine.Mathf.RoundToInt(playerStats.currentArmor);

            if (damageToHp > 0)
            {
                playerStats.currentHp = Math.Max(0, playerStats.currentHp - damageToHp);
            }

            // Giảm độ bền của trang bị đang mang
            var slotsToCheck = new List<EquipmentSlot> { EquipmentSlot.HEAD, EquipmentSlot.CHEST, EquipmentSlot.BOOTS, EquipmentSlot.ACCESSORY };
            var brokenGearList = new List<EquipmentItemInstance>();

            foreach (var slot in slotsToCheck)
            {
                if (equippedGear.TryGetValue(slot, out var gear) && gear != null)
                {
                    gear.durability = Math.Max(0, gear.durability - 1);
                    if (gear.durability <= 0)
                    {
                        brokenGearList.Add(gear);
                    }
                }
            }

            // Xử lý trang bị vỡ
            foreach (var broken in brokenGearList)
            {
                equippedGear.Remove(broken.slot);
                // Hoàn trả an toàn toàn bộ rune đã gắn vào túi đồ
                if (broken.socketedRunes != null)
                {
                    foreach (var rune in broken.socketedRunes)
                    {
                        AddToInventory(InventoryItemInstance.CreateRune(rune));
                    }
                    broken.socketedRunes.Clear();
                }
                OnGearBroken?.Invoke(broken);
            }

            if (brokenGearList.Count > 0)
            {
                RecalculateStats();
            }

            OnStatsChanged?.Invoke();
            OnDamageTaken?.Invoke(rawAmount);

            return (damageToArmor, damageToHp);
        }

        public void TakeDamage(int rawAmount)
        {
            TakeDamageWithArmor(rawAmount);
        }

        /// <summary>
        /// Trừ độ bền vũ khí mỗi đòn tấn công.
        /// </summary>
        public WeaponItemInstance UseWeaponDurability()
        {
            if (equippedWeapon == null) return null;

            equippedWeapon.durability = Math.Max(0, equippedWeapon.durability - 1);
            if (equippedWeapon.durability <= 0)
            {
                var broken = equippedWeapon;
                equippedWeapon = null;
                if (broken.socketedRunes != null)
                {
                    foreach (var rune in broken.socketedRunes)
                    {
                        AddToInventory(InventoryItemInstance.CreateRune(rune));
                    }
                    broken.socketedRunes.Clear();
                }
                RecalculateStats();
                OnWeaponBroken?.Invoke(broken);
                return broken;
            }

            return null;
        }

        /// <summary>
        /// Hồi máu ở mọi nguồn được giảm đi 50% giúp cân bằng sức mạnh.
        /// </summary>
        public int Heal(int amount)
        {
            float factor = GameConstants.HEALING_REDUCTION_FACTOR;
            if (HasUpgrade("sk_potion_buff")) factor *= 2f; // Buff Soul Knight gấp đôi hiệu lực hồi máu

            int effectiveHeal = (int)Math.Round(amount * factor);
            if (effectiveHeal < 1 && amount > 0) effectiveHeal = 1;

            playerStats.currentHp = Math.Min(playerStats.maxHp, playerStats.currentHp + effectiveHeal);
            OnStatsChanged?.Invoke();
            return effectiveHeal;
        }

        public void AddXp(int amount)
        {
            if (amount <= 0) return;
            xp += amount;
            int safetyCounter = 0;
            while (xp >= xpToNextLevel && safetyCounter < 100)
            {
                safetyCounter++;
                xp -= xpToNextLevel;
                level++;
                xpToNextLevel = Math.Max(10, BalancingDatabase.XpForLevel(level));
                if (OnLevelUp != null)
                {
                    OnLevelUp.Invoke(level);
                }
                else if (LevelUpUI.Instance != null)
                {
                    LevelUpUI.Instance.SubscribeToPlayer();
                    LevelUpUI.Instance.OnLevelUpTriggered(level);
                }
            }
        }

        public void AddGold(int amount)
        {
            if (amount <= 0) return;
            gold += amount;
            OnStatsChanged?.Invoke();
        }

        public bool SpendGold(int amount)
        {
            if (amount <= 0) return true;
            if (gold >= amount)
            {
                gold -= amount;
                OnStatsChanged?.Invoke();
                return true;
            }
            return false;
        }

        /// <summary>
        /// Thêm vật phẩm vào túi đồ:
        /// - Tự động cộng dồn tối đa 10 đối với Rune giống nhau.
        /// - Tự động cộng dồn tối đa 10 đối với Thức ăn Pet giống nhau.
        /// </summary>
        public bool AddToInventory(InventoryItemInstance item)
        {
            if (item == null) return false;
            EnsureInventoryCapacity();

            // Xử lý cộng dồn Thức ăn Pet
            if (item.kind == ItemKind.PET_FOOD && item.petFood != null)
            {
                int remaining = item.petFood.count;
                for (int i = 0; i < inventory.Count; i++)
                {
                    var slot = inventory[i];
                    if (slot != null && slot.kind == ItemKind.PET_FOOD && slot.petFood != null && slot.petFood.id == item.petFood.id)
                    {
                        int space = GameConstants.MAX_PET_FOOD_STACK - slot.petFood.count;
                        if (space > 0)
                        {
                            int add = Math.Min(space, remaining);
                            slot.petFood.count += add;
                            remaining -= add;
                            if (remaining <= 0) return true;
                        }
                    }
                }

                // Nếu còn dư, thêm vào ô trống mới
                while (remaining > 0)
                {
                    int emptyIdx = inventory.FindIndex(s => s == null);
                    if (emptyIdx == -1) return false;

                    int add = Math.Min(GameConstants.MAX_PET_FOOD_STACK, remaining);
                    if (add <= 0) break;
                    var newFood = item.petFood.Clone();
                    newFood.count = add;
                    inventory[emptyIdx] = InventoryItemInstance.CreatePetFood(newFood);
                    remaining -= add;
                }
                return true;
            }

            // Xử lý cộng dồn Rune
            if (item.kind == ItemKind.RUNE && item.rune != null)
            {
                int remaining = item.rune.count;
                for (int i = 0; i < inventory.Count; i++)
                {
                    var slot = inventory[i];
                    if (slot != null && slot.kind == ItemKind.RUNE && slot.rune != null && slot.rune.id == item.rune.id)
                    {
                        int space = GameConstants.MAX_RUNE_STACK - slot.rune.count;
                        if (space > 0)
                        {
                            int add = Math.Min(space, remaining);
                            slot.rune.count += add;
                            remaining -= add;
                            if (remaining <= 0) return true;
                        }
                    }
                }

                while (remaining > 0)
                {
                    int emptyIdx = inventory.FindIndex(s => s == null);
                    if (emptyIdx == -1) return false;

                    int add = Math.Min(GameConstants.MAX_RUNE_STACK, remaining);
                    if (add <= 0) break;
                    var newRune = item.rune.Clone();
                    newRune.count = add;
                    inventory[emptyIdx] = InventoryItemInstance.CreateRune(newRune);
                    remaining -= add;
                }
                return true;
            }

            // Xử lý cộng dồn Nguyên liệu rèn (Craft Material) tối đa 10
            if (item.kind == ItemKind.CRAFT_MATERIAL && item.craftMaterial != null)
            {
                int remaining = item.craftMaterial.count;
                for (int i = 0; i < inventory.Count; i++)
                {
                    var slot = inventory[i];
                    if (slot != null && slot.kind == ItemKind.CRAFT_MATERIAL && slot.craftMaterial != null && slot.craftMaterial.id == item.craftMaterial.id)
                    {
                        int space = GameConstants.MAX_CRAFT_MATERIAL_STACK - slot.craftMaterial.count;
                        if (space > 0)
                        {
                            int add = Math.Min(space, remaining);
                            slot.craftMaterial.count += add;
                            remaining -= add;
                            if (remaining <= 0) return true;
                        }
                    }
                }

                while (remaining > 0)
                {
                    int emptyIdx = inventory.FindIndex(s => s == null);
                    if (emptyIdx == -1) return false;

                    int add = Math.Min(GameConstants.MAX_CRAFT_MATERIAL_STACK, remaining);
                    if (add <= 0) break;
                    var newMat = item.craftMaterial.Clone();
                    newMat.count = add;
                    inventory[emptyIdx] = InventoryItemInstance.CreateCraftMaterial(newMat);
                    remaining -= add;
                }
                return true;
            }

            // Vật phẩm đơn (Vũ khí, Trang bị, Pet, Bag)
            int firstEmpty = inventory.FindIndex(s => s == null);
            if (firstEmpty != -1)
            {
                inventory[firstEmpty] = item;
                return true;
            }

            return false;
        }

        public bool SocketRuneToWeapon(WeaponItemInstance weapon, RuneItemInstance rune)
        {
            if (weapon == null || rune == null) return false;
            int maxSockets = GameConstants.GetMaxRuneSockets(weapon.rarity);
            if (weapon.socketedRunes.Count >= maxSockets) return false;

            var singleRune = rune.Clone();
            singleRune.count = 1;
            weapon.socketedRunes.Add(singleRune);

            // Rune durability bonus
            if (singleRune.statType == "durability")
            {
                weapon.maxDurability += (int)singleRune.statValue;
                weapon.durability += (int)singleRune.statValue;
            }

            RecalculateStats();
            return true;
        }

        public bool SocketRuneToGear(EquipmentItemInstance gear, RuneItemInstance rune)
        {
            if (gear == null || rune == null) return false;
            int maxSockets = GameConstants.GetMaxRuneSockets(gear.rarity);
            if (gear.socketedRunes.Count >= maxSockets) return false;

            var singleRune = rune.Clone();
            singleRune.count = 1;
            gear.socketedRunes.Add(singleRune);

            if (singleRune.statType == "durability")
            {
                gear.maxDurability += (int)singleRune.statValue;
                gear.durability += (int)singleRune.statValue;
            }

            RecalculateStats();
            return true;
        }

        public RuneItemInstance UnsocketRuneFromWeapon(WeaponItemInstance weapon, int runeIndex)
        {
            if (weapon == null || runeIndex < 0 || runeIndex >= weapon.socketedRunes.Count) return null;
            var rune = weapon.socketedRunes[runeIndex];
            weapon.socketedRunes.RemoveAt(runeIndex);

            if (rune.statType == "durability")
            {
                weapon.maxDurability = Math.Max(10, weapon.maxDurability - (int)rune.statValue);
                weapon.durability = Math.Min(weapon.durability, weapon.maxDurability);
            }

            RecalculateStats();
            return rune;
        }

        public RuneItemInstance UnsocketRuneFromGear(EquipmentItemInstance gear, int runeIndex)
        {
            if (gear == null || runeIndex < 0 || runeIndex >= gear.socketedRunes.Count) return null;
            var rune = gear.socketedRunes[runeIndex];
            gear.socketedRunes.RemoveAt(runeIndex);

            if (rune.statType == "durability")
            {
                gear.maxDurability = Math.Max(10, gear.maxDurability - (int)rune.statValue);
                gear.durability = Math.Min(gear.durability, gear.maxDurability);
            }

            RecalculateStats();
            return rune;
        }
    }
}
