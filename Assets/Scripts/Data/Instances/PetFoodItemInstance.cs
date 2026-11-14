using System;

namespace InfiniteDungeon.Data.Instances
{
    [Serializable]
    public class PetFoodItemInstance
    {
        public string id;
        public string foodName;
        public string effectType;   // "damage", "cooldown", "range", "crit"
        public float effectValue;
        public string description;
        public int count = 1;       // Stacks up to 10

        public PetFoodItemInstance Clone()
        {
            return (PetFoodItemInstance)this.MemberwiseClone();
        }
    }
}
