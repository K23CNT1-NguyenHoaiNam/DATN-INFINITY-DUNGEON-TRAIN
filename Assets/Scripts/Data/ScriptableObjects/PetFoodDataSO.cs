using UnityEngine;

namespace InfiniteDungeon.Data
{
    [CreateAssetMenu(fileName = "NewPetFoodData", menuName = "InfiniteDungeon/Pet Food Data")]
    public class PetFoodDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string foodName;
        [TextArea(2, 4)]
        public string description;

        [Header("Visuals")]
        public Sprite icon;

        [Header("Buff Effect")]
        public string effectType;   // "damage", "cooldown", "range", "crit"
        public float effectValue;   // e.g. +0.20 damage, -0.15 cooldown
    }
}
