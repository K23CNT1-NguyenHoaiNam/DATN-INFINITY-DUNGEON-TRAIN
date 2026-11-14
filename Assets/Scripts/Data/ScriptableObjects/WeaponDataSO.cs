using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data
{
    [CreateAssetMenu(fileName = "NewWeaponData", menuName = "InfiniteDungeon/Weapon Data")]
    public class WeaponDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string weaponName;
        public WeaponKind kind;
        public Rarity rarity = Rarity.COMMON;
        [TextArea(2, 4)]
        public string description;

        [Header("Visuals")]
        public Sprite icon;
        public GameObject projectilePrefab;

        [Header("Combat Stats")]
        public WeaponStats stats = new WeaponStats();

        [Header("Skills (End-Tier Legendary)")]
        public ActiveSkillData activeSkill;     // Gán vào Chuột Phải
        public PassiveSkillData passiveSkill;   // Kích hoạt khi tấn công thường
    }
}
