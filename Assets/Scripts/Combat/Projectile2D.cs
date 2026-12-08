using UnityEngine;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.UI;

namespace InfiniteDungeon.Combat
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class Projectile2D : MonoBehaviour
    {
        public bool isPlayerProjectile = true;
        public int damage = 10;
        public bool isCrit = false;
        public int piercingLeft = 0;
        public float knockback = 40f;
        public float lifetime = 2.5f;
        public WeaponItemInstance sourceWeapon;

        [Header("Themed Upgrade Modifiers")]
        public int ricochetLeft = 0;      // Archero: Ricochet between enemies
        public int bounceCount = 0;       // Soul Knight: Wall bouncing
        public bool applyBlaze = false;   // Archero: Burn effect
        public bool applyFrost = false;   // Archero: Freeze effect
        public bool applyElementalCrit = false; // Soul Knight: Burn + Poison on crit
        public bool chainReaction = false;// Minecraft: Burst into 4 sub-projectiles
        public float projSpeed = 10f;

        public static readonly System.Collections.Generic.List<Projectile2D> ActiveProjectiles = new System.Collections.Generic.List<Projectile2D>(64);

        private Rigidbody2D _rb;

        private void OnEnable()
        {
            if (!ActiveProjectiles.Contains(this)) ActiveProjectiles.Add(this);
        }

        private void OnDisable()
        {
            ActiveProjectiles.Remove(this);
        }

        private void OnDestroy()
        {
            ActiveProjectiles.Remove(this);
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.gravityScale = 0f;
        }

        public void SetVisual(Sprite customSprite, Color tint, Vector3 scale)
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                if (customSprite != null) sr.sprite = customSprite;
                sr.color = tint;
            }
            transform.localScale = scale;
        }

        public void SetTrail(Color trailColor, float width)
        {
            ProjectileArt.AttachTrail(gameObject, trailColor, width);
        }

        private void Update()
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null && sr.sprite != null)
            {
                string sn = sr.sprite.name;
                if (sn.Contains("orb_") || sn.Contains("projectile_magic") || sn == "boulder_rock" || sn == "reaper_scythe" || sn == "shadow_shuriken" || sn == "gold_bomb")
                {
                    transform.Rotate(0, 0, 320f * Time.deltaTime);
                }
            }
        }

        public void Initialize(Vector2 direction, float speed, int dmg, bool crit, int pierce, float kb, bool fromPlayer = true)
        {
            isPlayerProjectile = fromPlayer;
            projSpeed = speed;
            damage = dmg;
            isCrit = crit;
            piercingLeft = pierce;
            knockback = kb;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                if (sr.sprite == null)
                {
                    sr.sprite = fromPlayer 
                        ? Resources.Load<Sprite>("Sprites/projectile_pulse") 
                        : Resources.Load<Sprite>("Sprites/projectile_enemy");
                }
                sr.sortingOrder = 5;
            }

            _rb.velocity = direction.normalized * speed;
            Destroy(gameObject, lifetime);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (isPlayerProjectile)
            {
                var enemy = collision.GetComponent<EnemyController2D>();
                if (enemy != null && enemy.IsAlive)
                {
                    int finalDmg = damage;
                    if (sourceWeapon != null)
                    {
                        float traitMul = WeaponDatabase.GetWeaponTraitDamageMultiplier(sourceWeapon, enemy, out string traitPopup);
                        if (traitMul > 1.0f)
                        {
                            finalDmg = (int)(finalDmg * traitMul);
                            if (!string.IsNullOrEmpty(traitPopup))
                            {
                                FloatingTextManager2D.Instance?.SpawnFloatingText(enemy.transform.position + Vector3.up * 0.5f, traitPopup, new Color(1f, 0.85f, 0.2f));
                            }
                        }
                    }

                    enemy.TakeDamage(finalDmg, isCrit, transform.position, knockback);

                    // [ARCHERO / SOUL KNIGHT Status Effects]
                    if (applyBlaze || (applyElementalCrit && isCrit))
                    {
                        enemy.ApplyStatusEffect(Core.StatusEffectType.BURN, 3.0f, 5f);
                    }
                    if (applyFrost)
                    {
                        enemy.ApplyStatusEffect(Core.StatusEffectType.FREEZE, 2.5f, 0.5f);
                    }
                    if (applyElementalCrit && isCrit)
                    {
                        enemy.ApplyStatusEffect(Core.StatusEffectType.POISON, 3.0f, 4f);
                    }

                    // [MINECRAFT Chain Reaction]
                    if (chainReaction && Random.value < 0.35f)
                    {
                        SpawnChainReactionShrapnel();
                    }

                    // [ARCHERO Ricochet]
                    if (ricochetLeft > 0)
                    {
                        ricochetLeft--;
                        var nextTarget = FindClosestEnemyOtherThan(enemy);
                        if (nextTarget != null)
                        {
                            Vector2 newDir = ((Vector2)nextTarget.transform.position - (Vector2)transform.position).normalized;
                            _rb.velocity = newDir * projSpeed;
                            float angle = Mathf.Atan2(newDir.y, newDir.x) * Mathf.Rad2Deg;
                            transform.rotation = Quaternion.Euler(0, 0, angle);
                            return; // Không hủy đạn, tiếp tục nảy sang mục tiêu mới
                        }
                    }

                    piercingLeft--;
                    if (piercingLeft < 0)
                    {
                        Destroy(gameObject);
                    }
                    return;
                }

                var destObs = collision.GetComponent<InfiniteDungeon.Dungeon.DestructibleObstacle2D>();
                if (destObs != null)
                {
                    destObs.TakeDamage(damage, transform.position);
                    piercingLeft--;
                    if (piercingLeft < 0)
                    {
                        Destroy(gameObject);
                    }
                    return;
                }

                if (IsSolidObstacle(collision))
                {
                    // [SOUL KNIGHT Bounce Bullets]
                    if (bounceCount > 0)
                    {
                        bounceCount--;
                        var nextTarget = FindClosestEnemyOtherThan(null);
                        if (nextTarget != null)
                        {
                            Vector2 newDir = ((Vector2)nextTarget.transform.position - (Vector2)transform.position).normalized;
                            _rb.velocity = newDir * projSpeed;
                            float angle = Mathf.Atan2(newDir.y, newDir.x) * Mathf.Rad2Deg;
                            transform.rotation = Quaternion.Euler(0, 0, angle);
                            return;
                        }
                    }
                    Destroy(gameObject);
                }
            }
            else
            {
                var player = collision.GetComponent<PlayerController2D>();
                if (player != null && player.IsAlive)
                {
                    player.TakeDamage(damage);
                    Destroy(gameObject);
                    return;
                }

                var destObs = collision.GetComponent<InfiniteDungeon.Dungeon.DestructibleObstacle2D>();
                if (destObs != null)
                {
                    destObs.TakeDamage(damage, transform.position);
                    Destroy(gameObject);
                    return;
                }

                if (IsSolidObstacle(collision))
                {
                    Destroy(gameObject);
                }
            }
        }

        private EnemyController2D FindClosestEnemyOtherThan(EnemyController2D current)
        {
            var enemies = InfiniteDungeon.Entities.EnemyController2D.ActiveEnemies;
            EnemyController2D best = null;
            float minDist = 7.0f;
            Vector2 pos = transform.position;

            for (int i = 0; i < enemies.Count; i++)
            {
                var e = enemies[i];
                if (e == null || !e.IsAlive || e == current) continue;
                float d = Vector2.Distance(pos, e.transform.position);
                if (d < minDist)
                {
                    minDist = d;
                    best = e;
                }
            }
            return best;
        }

        private void SpawnChainReactionShrapnel()
        {
            Vector2[] dirs = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
            var prefab = Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            if (prefab == null) return;

            int shrapnelDmg = Mathf.Max(3, damage / 2);
            foreach (var d in dirs)
            {
                var subObj = Instantiate(prefab, transform.position, Quaternion.identity);
                var subProj = subObj.GetComponent<Projectile2D>();
                if (subProj != null)
                {
                    subProj.Initialize(d, 8f, shrapnelDmg, false, 0, knockback * 0.5f, true);
                    subProj.SetVisual(Resources.Load<Sprite>("Sprites/projectile_pulse"), new Color(1f, 0.85f, 0.2f), new Vector3(0.65f, 0.65f, 1f));
                }
                Destroy(subObj, 1.2f);
            }
        }

        private bool IsSolidObstacle(Collider2D col)
        {
            if (col == null) return false;
            string n = col.gameObject.name;
            if (n.Contains("Wall") || n.Contains("Obstacle") || n.Contains("Pillar") || n.Contains("Crate")) return true;
            try { return col.CompareTag("Wall") || col.CompareTag("Obstacle"); } catch { return false; }
        }
    }
}
