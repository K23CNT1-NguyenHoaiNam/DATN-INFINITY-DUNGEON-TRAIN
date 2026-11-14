using System;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Combat
{
    public struct DamageResult
    {
        public int finalDamage;
        public bool isCrit;
        public int lifeStealAmount;
    }

    public static class DamageCalculator
    {
        private static readonly Random Rng = new Random();

        public static DamageResult CalculatePlayerAttackDamage(WeaponStats weapon, PlayerStats player)
        {
            float baseDmg = weapon.damage * player.damage;
            float totalCritChance = player.critChance + weapon.critChance;
            bool isCrit = Rng.NextDouble() < totalCritChance;

            if (isCrit)
            {
                baseDmg *= player.critMultiplier;
            }

            int finalDamage = Math.Max(1, (int)Math.Round(baseDmg));

            int lifeSteal = 0;
            if (player.lifeSteal > 0f)
            {
                lifeSteal = Math.Max(1, (int)Math.Round(finalDamage * player.lifeSteal));
            }

            return new DamageResult
            {
                finalDamage = finalDamage,
                isCrit = isCrit,
                lifeStealAmount = lifeSteal
            };
        }

        public static int CalculateEnemyContactDamage(int rawDamage, int playerArmor)
        {
            return Math.Max(1, rawDamage - playerArmor);
        }
    }
}
