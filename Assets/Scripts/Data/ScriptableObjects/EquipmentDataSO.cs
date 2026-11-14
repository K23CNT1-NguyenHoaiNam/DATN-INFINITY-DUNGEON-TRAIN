using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data
{
    [CreateAssetMenu(fileName = "NewEquipmentData", menuName = "InfiniteDungeon/Equipment Data")]
    public class EquipmentDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string equipmentName;
        public EquipmentSlot slot;
        public Rarity rarity = Rarity.COMMON;
        [TextArea(2, 4)]
        public string description;

        [Header("Visuals")]
        public Sprite icon;

        [Header("Stat Modifiers")]
        public EquipmentModifier modifiers = new EquipmentModifier();

        [Header("Active Skill (Gán vào phím 1, 2, 3, 4 theo slot)")]
        public ActiveSkillData activeSkill;
    }
}
