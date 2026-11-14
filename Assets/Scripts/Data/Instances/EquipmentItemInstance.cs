using System;
using System.Collections.Generic;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data.Instances
{
    [Serializable]
    public class EquipmentItemInstance
    {
        public string uid;
        public string templateId;
        public string equipmentName;
        public EquipmentSlot slot;
        public Rarity rarity = Rarity.COMMON;
        public int durability;
        public int maxDurability;
        public List<RuneItemInstance> socketedRunes = new List<RuneItemInstance>();
        public EquipmentModifier modifiers = new EquipmentModifier();
        public ActiveSkillData activeSkill;
        public PassiveSkillData passiveSkill;

        public EquipmentItemInstance()
        {
            uid = Guid.NewGuid().ToString();
        }

        public EquipmentItemInstance Clone()
        {
            var copy = (EquipmentItemInstance)this.MemberwiseClone();
            copy.uid = Guid.NewGuid().ToString();
            copy.socketedRunes = new List<RuneItemInstance>();
            foreach (var r in this.socketedRunes)
            {
                copy.socketedRunes.Add(r.Clone());
            }
            copy.modifiers = this.modifiers.Clone();
            return copy;
        }
    }
}
