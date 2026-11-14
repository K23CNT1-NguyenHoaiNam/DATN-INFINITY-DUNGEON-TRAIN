using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data
{
    [CreateAssetMenu(fileName = "NewRuneData", menuName = "InfiniteDungeon/Rune Data")]
    public class RuneDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string runeName;
        public RuneType runeType;
        public Rarity rarity = Rarity.COMMON;
        [TextArea(2, 4)]
        public string description;

        [Header("Visuals")]
        public Sprite icon;
        public Color runeColor = Color.white;

        [Header("Stat Effect")]
        public string statType;     // "damage", "attackSpeed", "speed", "critChance", "lifeSteal", "durability", "projectiles", "piercing"
        public float statValue;     // Value added per rune stack
    }
}
