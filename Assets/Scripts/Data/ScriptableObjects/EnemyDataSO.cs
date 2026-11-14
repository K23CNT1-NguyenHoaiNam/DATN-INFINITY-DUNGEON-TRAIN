using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Data
{
    [CreateAssetMenu(fileName = "NewEnemyData", menuName = "InfiniteDungeon/Enemy Data")]
    public class EnemyDataSO : ScriptableObject
    {
        [Header("Identity")]
        public string id;
        public string enemyName;
        public EnemyType type;
        public EnemyRole role;
        public bool isBoss = false;

        [Header("Visuals & Audio")]
        public Sprite sprite;
        public RuntimeAnimatorController animator;
        public GameObject projectilePrefab;
        public AudioClip attackSound;
        public AudioClip deathSound;

        [Header("Stats")]
        public int baseHp = 50;
        public int contactDamage = 10;
        public float moveSpeed = 60f;
        public int xpValue = 10;

        [Header("Combat & Ability")]
        public float attackRange = 40f;
        public float attackCooldown = 1500f;    // milliseconds
        public StatusEffectType onHitStatus = StatusEffectType.NONE;

        [Header("Special Role Attributes")]
        public float aoeRadius = 0f;
        public GameObject summonPrefab;
        public int summonCount = 2;
        public float buffRadius = 80f;
        public float buffPower = 0.25f;
    }
}
