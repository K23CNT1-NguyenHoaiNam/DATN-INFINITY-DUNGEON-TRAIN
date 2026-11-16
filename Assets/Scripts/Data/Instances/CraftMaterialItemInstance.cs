using System;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data.Instances
{
    [Serializable]
    public class CraftMaterialItemInstance
    {
        public string id;
        public string materialName;
        public string description;
        public int count = 1;
        public Rarity rarity = Rarity.COMMON;

        public CraftMaterialItemInstance Clone()
        {
            return new CraftMaterialItemInstance
            {
                id = this.id,
                materialName = this.materialName,
                description = this.description,
                count = this.count,
                rarity = this.rarity
            };
        }
    }
}
