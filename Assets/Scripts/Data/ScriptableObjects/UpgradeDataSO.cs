using UnityEngine;

namespace InfiniteDungeon.Data
{
    [CreateAssetMenu(fileName = "NewUpgradeData", menuName = "InfiniteDungeon/Upgrade Data")]
    public class UpgradeDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string upgradeName;
        [TextArea(2, 4)]
        public string description;
        public Sprite icon;
        public bool isMilestoneBuff = false; // Buff Soul Knight mỗi 5 level
        public int maxStacks = 5;

        [Header("Stat Effects")]
        public float bonusDamage = 0f;
        public float bonusAttackSpeed = 0f;
        public float bonusSpeed = 0f;
        public int bonusMaxHp = 0;
        public float bonusCritChance = 0f;
        public float bonusLifeSteal = 0f;
        public int bonusProjectiles = 0;
        public int bonusPiercing = 0;
    }
}
