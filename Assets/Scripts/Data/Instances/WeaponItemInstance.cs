using System;
using System.Collections.Generic;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data.Instances
{
    [Serializable]
    public class WeaponItemInstance
    {
        public string uid;
        public string templateId;
        public string weaponName;
        public WeaponKind kind;
        public Rarity rarity = Rarity.COMMON;
        public int durability;
        public int maxDurability;
        public List<RuneItemInstance> socketedRunes = new List<RuneItemInstance>();
        public WeaponStats stats = new WeaponStats();
        public ActiveSkillData activeSkill;
        public PassiveSkillData passiveSkill;

        public WeaponItemInstance()
        {
            uid = Guid.NewGuid().ToString();
        }

        public WeaponItemInstance Clone()
        {
            var copy = (WeaponItemInstance)this.MemberwiseClone();
            copy.uid = Guid.NewGuid().ToString();
            copy.socketedRunes = new List<RuneItemInstance>();
            foreach (var r in this.socketedRunes)
            {
                copy.socketedRunes.Add(r.Clone());
            }
            copy.stats = this.stats.Clone();
            return copy;
        }
    }
}
