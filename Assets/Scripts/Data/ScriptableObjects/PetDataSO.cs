using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data
{
    [CreateAssetMenu(fileName = "NewPetData", menuName = "InfiniteDungeon/Pet Data")]
    public class PetDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string petName;
        public PetType petType;
        public PetRole role;
        public Rarity rarity = Rarity.COMMON;
        [TextArea(2, 4)]
        public string description;

        [Header("Visuals")]
        public Sprite icon;
        public GameObject petCompanionPrefab;
        public GameObject projectilePrefab;

        [Header("Base Combat & Support")]
        public float baseAttackDamage = 15f;
        public float attackCooldown = 2.0f;     // seconds
        public float supportRadius = 6.0f;
        public StatusEffectType debuffEffect = StatusEffectType.NONE;

        [Header("Food Buff Modifiers (Base)")]
        public PetBuffs baseBuffs = new PetBuffs();
    }
}
