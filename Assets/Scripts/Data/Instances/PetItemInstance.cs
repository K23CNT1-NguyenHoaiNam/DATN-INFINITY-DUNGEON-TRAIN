using System;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data.Instances
{
    [Serializable]
    public class PetItemInstance
    {
        public string uid;
        public string id;
        public string petName;
        public PetType petType;
        public PetRole role;
        public Rarity rarity = Rarity.COMMON;
        public PetBuffs buffs = new PetBuffs();
        public string description;

        public PetItemInstance()
        {
            uid = Guid.NewGuid().ToString();
        }

        public PetItemInstance Clone()
        {
            var copy = (PetItemInstance)this.MemberwiseClone();
            copy.uid = Guid.NewGuid().ToString();
            copy.buffs = this.buffs.Clone();
            return copy;
        }
    }
}
