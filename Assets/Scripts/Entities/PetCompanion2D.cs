using UnityEngine;
using InfiniteDungeon.Combat;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.Entities
{
    public class PetCompanion2D : MonoBehaviour
    {
        public PetItemInstance petData;
        public GameObject projectilePrefab;
        public int slotIndex = 0;

        private Transform _playerTransform;
        private SpriteRenderer _sr;
        private float _attackCooldownTimer = 0f;
        private Vector2 _offset;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null)
            {
                if (_sr.sprite == null) _sr.sprite = Resources.Load<Sprite>("Sprites/companion_pet");
                _sr.color = Color.white;
                _sr.sortingOrder = 6;
            }
        }

        public void Initialize(PetItemInstance data, Transform player, int slot)
        {
            petData = data;
            _playerTransform = player; PixelArtIconRegistry.AttachGroundShadow(transform, -0.55f, 0.5f);
            slotIndex = slot;

            switch (slot)
            {
                case 0: _offset = new Vector2(-0.85f, 0.65f); break;
                case 1: _offset = new Vector2(0.85f, 0.65f); break;
                default: _offset = new Vector2(0f, -0.85f); break;
            }

            if (_sr != null && petData != null)
            {
                var petSprite = PixelArtIconRegistry.GetPetSprite(petData.id);
                if (petSprite == null) petSprite = Resources.Load<Sprite>("Sprites/companion_pet");
                if (petSprite != null) _sr.sprite = petSprite;
                _sr.color = Color.white;
            }
        }

        private void Update()
        {
            if (_playerTransform == null || petData == null) return;

            // Follow player with smooth damping & lively hover bobbing
            float hover = Mathf.Sin(Time.time * 4.5f + slotIndex * 1.5f) * 0.12f;
            Vector3 targetPos = (Vector2)_playerTransform.position + _offset + new Vector2(0f, hover);
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 6f);

            // Wing flapping & breathing squash/stretch
            float flap = 1.0f + Mathf.Sin(Time.time * 8.0f + slotIndex) * 0.08f;
            transform.localScale = new Vector3(flap, 2.0f - flap, 1.0f);

            if (_sr != null)
            {
                _sr.flipX = transform.position.x > _playerTransform.position.x;
            }

            _attackCooldownTimer -= Time.deltaTime;

            if (_attackCooldownTimer <= 0f)
            {
                PerformRoleAction();
            }
        }

        private void PerformRoleAction()
        {
            float baseCd = 2.0f;
            if (petData.buffs != null) baseCd *= petData.buffs.cooldownMul;
            _attackCooldownTimer = Mathf.Max(0.5f, baseCd);

            switch (petData.role)
            {
                case PetRole.PROJECTILE_ATTACK:
                    AttackNearestEnemy();
                    break;

                case PetRole.DEBUFF_ENEMY:
                    DebuffEnemiesInRadius();
                    break;

                case PetRole.BUFF_PLAYER:
                    BuffPlayer();
                    break;
            }
        }

        private void AttackNearestEnemy()
        {
            EnemyController2D nearest = null;
            float minDist = 8f + (petData.buffs?.rangeBonus ?? 0f) * 0.05f;

            if (Dungeon.CarriageManager.Instance != null && Dungeon.CarriageManager.Instance.ActiveEnemies.Count > 0)
            {
                var enemies = Dungeon.CarriageManager.Instance.ActiveEnemies;
                for (int i = 0; i < enemies.Count; i++)
                {
                    var e = enemies[i];
                    if (e != null && e.IsAlive)
                    {
                        float d = Vector2.Distance(transform.position, e.transform.position);
                        if (d < minDist)
                        {
                            minDist = d;
                            nearest = e;
                        }
                    }
                }
            }
            else
            {
                var enemies = EnemyController2D.ActiveEnemies;
                for (int i = 0; i < enemies.Count; i++)
                {
                    var e = enemies[i];
                    if (e != null && e.IsAlive)
                    {
                        float d = Vector2.Distance(transform.position, e.transform.position);
                        if (d < minDist)
                        {
                            minDist = d;
                            nearest = e;
                        }
                    }
                }
            }

            if (nearest != null)
            {
                if (projectilePrefab == null)
                {
                    projectilePrefab = Resources.Load<GameObject>("Prefabs/PlayerProjectile");
                }
                if (projectilePrefab != null)
                {
                    Vector2 dir = ((Vector2)nearest.transform.position - (Vector2)transform.position).normalized;
                    var projObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                    var proj = projObj.GetComponent<Projectile2D>();
                    if (proj != null)
                    {
                        int dmg = Mathf.RoundToInt(15 * (petData.buffs?.damageMul ?? 1f));
                        proj.Initialize(dir, 8.5f, dmg, false, 0, 15f, true);

                        Sprite pSprite = Resources.Load<Sprite>("Sprites/projectile_spirit_flame");
                        Color pCol = new Color(1f, 0.65f, 0.2f);
                        if (petData.id == "pet_ghost_wisp")
                        {
                            pSprite = Resources.Load<Sprite>("Sprites/projectile_magic");
                            pCol = new Color(0.2f, 0.85f, 1f);
                        }
                        else if (petData.id == "pet_shadow_cat")
                        {
                            pSprite = Resources.Load<Sprite>("Sprites/projectile_dark_skull");
                            pCol = new Color(0.8f, 0.3f, 1f);
                        }
                        else if (petData.id == "pet_skeleton_hound")
                        {
                            pSprite = Resources.Load<Sprite>("Sprites/projectile_slash");
                            pCol = new Color(0.9f, 0.9f, 0.85f);
                        }
                        else if (petData.id == "pet_golem_cub")
                        {
                            pSprite = Resources.Load<Sprite>("Sprites/projectile_pulse");
                            pCol = new Color(0.4f, 0.95f, 0.8f);
                        }
                        proj.SetVisual(pSprite, pCol, new Vector3(1.1f, 1.1f, 1f));
                    }
                }
            }
        }

        private void DebuffEnemiesInRadius()
        {
            float radius = 4.0f + (petData.buffs?.rangeBonus ?? 0f) * 0.04f;
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);
            foreach (var col in colliders)
            {
                var mob = col.GetComponent<EnemyController2D>();
                if (mob != null && mob.IsAlive)
                {
                    mob.StatusManager.ApplyEffect(StatusEffectType.WEAKNESS, 3f, 5f);
                }
            }
        }

        private void BuffPlayer()
        {
            // Give periodic small shields or stat boost to player
        }
    }
}
