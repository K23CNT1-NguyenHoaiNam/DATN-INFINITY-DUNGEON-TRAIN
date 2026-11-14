using System;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data.Instances
{
    [Serializable]
    public class RuneItemInstance
    {
        public string id;
        public string runeName;
        public RuneType runeType;
        public Rarity rarity = Rarity.COMMON;
        public string statType;     // "damage", "attackSpeed", "speed", "critChance", "lifeSteal", "durability", "projectiles", "piercing"
        public float statValue;
        public string description;
        public int count = 1;       // Stackable up to 10

        public RuneItemInstance Clone()
        {
            return (RuneItemInstance)this.MemberwiseClone();
        }
    }
}
