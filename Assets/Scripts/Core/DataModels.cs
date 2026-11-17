using System;
using System.Collections.Generic;
using UnityEngine;

namespace InfiniteDungeon.Core
{
    [Serializable]
    public class PlayerStats
    {
        public int maxHp = 100;
        public float currentHp = 100f;
        public int maxArmor = 100;                 // 100 giáp khởi đầu
        public float currentArmor = 100f;          // Bắt đầu đầy 100 giáp
        public float armorRegenInterval = 5.0f;    // Mỗi 5s hồi giáp
        public int armorRegenAmount = 2;           // Hồi 2 giáp mỗi lần
        public float armorRegenReduction = 0f;     // Giảm thời gian hồi giáp từ buff
        public int armor = 100;                    // Đồng bộ với currentArmor để tương thích
        public float damage = 1.0f;           // Damage multiplier
        public float attackSpeed = 1.0f;      // Attack speed multiplier
        public float speed = 140f;            // Movement speed
        public float critChance = 0.05f;      // 5%
        public float critMultiplier = 1.5f;   // 150%
        public float lifeSteal = 0f;          // 0%
        public int projectileCount = 1;
        public int piercingCount = 0;

        public PlayerStats Clone()
        {
            return (PlayerStats)this.MemberwiseClone();
        }
    }

    [Serializable]
    public class WeaponStats
    {
        public int damage = 12;
        public float cooldown = 450f;         // Cooldown in milliseconds
        public float range = 80f;
        public float critChance = 0.05f;
        public int piercingCount = 0;
        public float knockback = 50f;

        public WeaponStats Clone()
        {
            return (WeaponStats)this.MemberwiseClone();
        }
    }

    [Serializable]
    public class EquipmentModifier
    {
        public int modMaxHp = 0;
        public float modSpeed = 0f;
        public float modDamage = 0f;
        public float modAttackSpeed = 0f;
        public float modCritChance = 0f;
        public float modLifeSteal = 0f;
        public int modArmor = 0;
        public float modArmorRegenReduction = 0f; // Buff giảm thời gian hồi giáp
        public int modArmorRegenAmount = 0;       // Buff tăng lượng giáp hồi

        public EquipmentModifier Clone()
        {
            return (EquipmentModifier)this.MemberwiseClone();
        }
    }

    [Serializable]
    public class ActiveSkillData
    {
        public string id;
        public string name;
        [TextArea(2, 4)]
        public string description;
        public float cooldown;               // milliseconds
        public float duration;               // milliseconds (if buff or duration skill)
        public float damageMultiplier = 1.0f;
        public float radius = 0f;
    }

    [Serializable]
    public class PassiveSkillData
    {
        public string id;
        public string name;
        [TextArea(2, 4)]
        public string description;
    }

    [Serializable]
    public class PetBuffs
    {
        public float damageMul = 1.0f;
        public float cooldownMul = 1.0f;
        public float rangeBonus = 0f;
        public float critBonus = 0f;

        public PetBuffs Clone()
        {
            return (PetBuffs)this.MemberwiseClone();
        }
    }

    [Serializable]
    public class StatusEffectData
    {
        public StatusEffectType type = StatusEffectType.NONE;
        public float duration = 3000f;       // milliseconds
        public float chance = 1.0f;          // 0.0 - 1.0
        public float power = 10f;            // tick damage or slow strength
    }

    [Serializable]
    public class EnemyStats
    {
        public string id;
        public string name;
        public EnemyType type;
        public EnemyRole role;
        public int hp;
        public int contactDamage;
        public float speed;
        public int xpValue;
        public float attackRange = 50f;
        public float attackCooldown = 1500f;
        public bool isBoss = false;
        public bool isElite = false;
    }

    [Serializable]
    public class BagData
    {
        public string id;
        public string name;
        public int capacity;
        public string description;
        public string buffDesc;
        public float bonusSpeed = 0f;
        public int bonusHp = 0;
        public Rarity rarity = Rarity.COMMON;
    }
}
