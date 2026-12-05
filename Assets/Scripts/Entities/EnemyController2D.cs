using System;
using UnityEngine;
using InfiniteDungeon.Combat;
using InfiniteDungeon.Core;
using InfiniteDungeon.Dungeon;
using InfiniteDungeon.UI;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.Entities
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class EnemyController2D : MonoBehaviour
    {
        [Header("Stats")]
        public EnemyType enemyType;
        public EnemyRole enemyRole;
        public int currentHp;
        public int maxHp;
        public int contactDamage;
        public float moveSpeed;
        public int xpValue;
        public bool isBoss;
        public float attackRange;
        public float attackCooldown;

        private float _contactDamageCooldown = 0f;
        private Rigidbody2D _rb;
        private SpriteRenderer _spriteRenderer;
        private StatusEffectManager _statusManager = new StatusEffectManager();
        private bool _isDead = false;
        private Color _baseColor = Color.white;
        private Vector3 _baseScale = Vector3.one;
        private float _flinchTimer = 0f;
        private float _telegraphTimer = 0f;
        private float _spawnAge = 0f;
        private BossAuraPulse _bossAura;

        public static readonly System.Collections.Generic.List<EnemyController2D> ActiveEnemies = new System.Collections.Generic.List<EnemyController2D>(64);

        public bool IsAlive => !_isDead && currentHp > 0;
        public Rigidbody2D Rb => _rb;
        public StatusEffectManager StatusManager => _statusManager;

        public void ApplyStatusEffect(StatusEffectType type, float durationSec, float power)
        {
            _statusManager?.ApplyEffect(type, durationSec, power);
        }

        public event Action<EnemyController2D> OnDeath;

        private void OnEnable()
        {
            if (!ActiveEnemies.Contains(this)) ActiveEnemies.Add(this);
        }

        private void OnDisable()
        {
            ActiveEnemies.Remove(this);
        }

        private void OnDestroy()
        {
            ActiveEnemies.Remove(this);
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_rb != null) _rb.gravityScale = 0f;
        }

        public void Initialize(EnemyStats stats)
        {
            enemyType = stats.type;
            enemyRole = stats.role;
            maxHp = stats.hp;
            currentHp = stats.hp;
            contactDamage = stats.contactDamage;
            moveSpeed = stats.speed;
            xpValue = stats.xpValue;
            isBoss = stats.isBoss;
            attackRange = stats.attackRange;
            attackCooldown = stats.attackCooldown;
            _contactDamageCooldown = 0f;
            _isDead = false;
            _flinchTimer = 0f;
            _telegraphTimer = 0f;
            _spawnAge = 0f;

            ConfigureVisuals(stats.type, stats.isBoss);

            _statusManager.OnDamageTick += (type, tickDmg) =>
            {
                TakeDamage(tickDmg, false, transform.position, 0f);
            };
        }

        private void ConfigureVisuals(EnemyType type, bool boss)
        {
            float scale = 1.0f;
            Sprite enemySprite = null;
            Color customTint = Color.white;

            switch (type)
            {
                // =========================================================
                // 1. JUNGLE BIOME MINIONS (Rừng Rậm Nguyên Sinh)
                // =========================================================
                case EnemyType.JUNGLE_GOLEM:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.35f;
                    break;
                case EnemyType.JUNGLE_TRIBESMAN:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.15f;
                    break;
                case EnemyType.DIRE_WOLF:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.2f;
                    break;
                case EnemyType.TOXIC_LIZARD:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.1f;
                    break;    

                // =========================================================
                // 2. BEACH BIOME MINIONS (Bờ Biển Hải Tặc)
                // =========================================================
                case EnemyType.PIRATE_SAILOR:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.2f;
                    break;
                case EnemyType.ARMORED_CRAB:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.25f;
                    break;
                case EnemyType.POISON_PUFFERFISH:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.1f;
                    break;

                // =========================================================
                // 3. FROZEN BIOME MINIONS (Băng Tuyết Vĩnh Cửu)
                // =========================================================
                case EnemyType.SNOW_APE:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.3f;
                    break;
                case EnemyType.FROST_WOLF:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.2f;
                    break;
                case EnemyType.CRYSTAL_BEETLE:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.15f;
                    break;

                // =========================================================
                // 4. HALLOWEEN BIOME MINIONS (Nghĩa Trang Halloween)
                // =========================================================
                case EnemyType.PUMPKIN_HEAD:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.15f;
                    break;
                case EnemyType.SKELETON_WARRIOR:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.2f;
                    break;
                case EnemyType.SHADOW_SPECTER:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.15f;
                    break;

                // =========================================================
                // 5. HELL BIOME MINIONS (Vương Quốc Địa Ngục)
                // =========================================================
                case EnemyType.HELL_IMP:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.15f;
                    break;
                case EnemyType.MAGMA_SLIME:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.25f;
                    break;
                case EnemyType.FIRE_BEETLE:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.15f;
                    break;
                case EnemyType.BARRICADE_GOLEM:
                    enemySprite = EnemyVisuals.GetSprite(type);
                    scale = 1.35f;
                    break;

                // =========================================================
                // BIOME ELITES & BOSSES
                // =========================================================
                case EnemyType.CRAWLER:
                case EnemyType.SLIME_SPLITTER:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_crawler");
                    scale = 1.0f;
                    break;
                case EnemyType.BAT_SWARM:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_bat_swarm") ?? Resources.Load<Sprite>("Sprites/enemy_crawler");
                    scale = 0.9f;
                    break;
                case EnemyType.CHARGER:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_charger");
                    scale = 1.3f;
                    break;
                case EnemyType.MINI_GOLEM:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_charger");
                    scale = 0.95f;
                    break;
                case EnemyType.DART_BEETLE:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_dart_beetle");
                    scale = 1.0f;
                    break;
                case EnemyType.ARCHER:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_archer") ?? Resources.Load<Sprite>("Sprites/enemy_dart_beetle");
                    scale = 1.05f;
                    break;
                case EnemyType.WISP:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_wisp");
                    scale = 1.0f;
                    break;
                case EnemyType.VOID_CULTIST:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_boss_golem") ?? Resources.Load<Sprite>("Sprites/enemy_wisp");
                    customTint = new Color(1.0f, 0.45f, 0.2f); // Lửa địa ngục
                    scale = boss ? 1.75f : 1.15f;
                    break;
                case EnemyType.SHADOW_ASSASSIN:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_boss_golem") ?? Resources.Load<Sprite>("Sprites/enemy_wisp");
                    customTint = new Color(0.45f, 0.55f, 0.75f); // Bóng ma hải tặc
                    scale = boss ? 1.65f : 1.15f;
                    break;
                case EnemyType.GUARD:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_guard");
                    scale = 1.15f;
                    break;
                case EnemyType.PHANTOM_KNIGHT:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_guard");
                    customTint = new Color(0.65f, 0.9f, 1.0f); // Băng vĩnh cửu
                    scale = boss ? 1.7f : 1.15f;
                    break;
                case EnemyType.SLIME_KING:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_boss_slime_king") ?? Resources.Load<Sprite>("Sprites/enemy_boss_golem");
                    customTint = new Color(0.35f, 0.75f, 1.0f); // Thủy quái đại dương
                    scale = 1.85f;
                    break;
                case EnemyType.GOLEM:
                {
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_boss_golem");
                    scale = 1.85f;
                    var currentBiome = Dungeon.CarriageManager.Instance != null
                        ? Dungeon.CarriageGenerator2D.GetBiomeForCarriage(Dungeon.CarriageManager.Instance.currentCarriage)
                        : BiomeTheme.HELL;
                    if (currentBiome == BiomeTheme.FROZEN) customTint = new Color(0.6f, 0.92f, 1.0f); // Titan Băng
                    else if (currentBiome == BiomeTheme.HELL) customTint = new Color(1.0f, 0.4f, 0.15f); // Titan Nham Thạch
                    break;
                }
                case EnemyType.GOBLIN_KING:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_boss_golem");
                    customTint = new Color(0.5f, 0.95f, 0.5f); // Vua Yêu Tinh Rừng
                    scale = 1.75f;
                    break;
                case EnemyType.SHAMAN:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_shaman") ?? Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    customTint = new Color(0.65f, 1.0f, 0.55f);
                    scale = 1.15f;
                    break;
                case EnemyType.HEADMAN:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_shaman") ?? Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    customTint = new Color(0.70f, 1.0f, 0.60f);
                    scale = 1.20f;
                    break;    
                case EnemyType.VAMPIRE_LORD:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_vampire_lord") ?? Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    customTint = new Color(1.0f, 0.45f, 0.55f); // Huyết sắc ma cà rồng
                    scale = 1.75f;
                    break;
                case EnemyType.SPIDER_QUEEN:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_spider_queen") ?? Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    customTint = new Color(0.6f, 0.95f, 0.65f); // Nhện chúa rừng xanh
                    scale = 1.8f;
                    break;
                case EnemyType.BONE_MAGE:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    customTint = new Color(0.7f, 0.85f, 1.0f);
                    scale = 1.15f;
                    break;
                case EnemyType.NECROMANCER:
                default:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    customTint = new Color(0.85f, 0.5f, 1.0f); // Tử thần hắc ám
                    scale = boss ? 1.7f : 1.05f;
                    break;
            }

            if (boss && scale < 1.4f) scale = 1.5f;

            _baseColor = customTint;
            PixelArtIconRegistry.AttachGroundShadow(transform, -0.42f, boss ? 1.1f : 0.85f);
            if (boss) EnsureBossAura();
            _baseScale = new Vector3(scale, scale, 1f);
            transform.localScale = _baseScale;
            if (_spriteRenderer != null)
            {
                if (enemySprite != null) _spriteRenderer.sprite = enemySprite;
                _spriteRenderer.color = customTint;
                _spriteRenderer.sortingOrder = 4;
            }
        }

        private void EnsureBossAura()
        {
            var existing = transform.Find("BossAura");
            GameObject go;
            if (existing != null) go = existing.gameObject;
            else
            {
                go = new GameObject("BossAura");
                go.transform.SetParent(transform, false);
                go.AddComponent<SpriteRenderer>();
                go.AddComponent<BossAuraPulse>();
            }
            go.transform.localPosition = new Vector3(0f, -0.38f, 0f);
            var sr = go.GetComponent<SpriteRenderer>();
            sr.sprite = PixelArtWorldVisuals.GetBossAuraSprite();
            sr.sortingOrder = 1;
            _bossAura = go.GetComponent<BossAuraPulse>();
        }

        public void SetBossEnraged()
        {
            if (_bossAura != null) _bossAura.SetEnraged(true);
            PixelBurstFx.SpawnRing(transform.position, new Color(1f, 0.2f, 0.15f, 1f), 0.6f, 6.5f, 0.6f);
            FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position + Vector3.up * 1.2f, "BOSS NỔI GIẬN!", new Color(1f, 0.3f, 0.2f));
            CameraFollow2D.Instance?.Shake(0.25f, 0.4f);
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;
            if (_isDead) return;
            _spawnAge += Time.deltaTime;

            _statusManager.Update(Time.deltaTime);

            if (_contactDamageCooldown > 0f)
            {
                _contactDamageCooldown -= Time.deltaTime;
            }

            // [SOUL KNIGHT / ROGUELIKE] Tướng áp sát gây sát thương trực tiếp lên người chơi
            if (IsAlive && PlayerController2D.Instance != null && PlayerController2D.Instance.IsAlive)
            {
                float contactDist = isBoss ? 1.6f : (enemyRole == EnemyRole.TANK_SHIELD ? 1.35f : (enemyRole == EnemyRole.MELEE_DPS ? 1.15f : 0.90f));
                float distSq = ((Vector2)transform.position - (Vector2)PlayerController2D.Instance.transform.position).sqrMagnitude;
                if (distSq <= contactDist * contactDist)
                {
                    DealContactDamage(PlayerController2D.Instance);
                }
            }

            // Soul Knight / Archero style: face direction of movement or target player
            if (_spriteRenderer != null)
            {
                if (_rb != null && Mathf.Abs(_rb.velocity.x) > 0.1f)
                {
                    _spriteRenderer.flipX = _rb.velocity.x < 0f;
                }
                else if (PlayerController2D.Instance != null)
                {
                    float dx = PlayerController2D.Instance.transform.position.x - transform.position.x;
                    if (Mathf.Abs(dx) > 0.2f)
                    {
                        _spriteRenderer.flipX = dx < 0f;
                    }
                }
            }

            // Procedural Motion & Animation System (Squash & stretch, walk bounce, idle breath, telegraph shake, hurt flinch)
            if (_telegraphTimer > 0f)
            {
                _telegraphTimer -= Time.deltaTime;
                float shake = Mathf.Sin(Time.time * 40f) * 0.09f;
                transform.localRotation = Quaternion.Euler(0, 0, shake * 25f);
                transform.localScale = new Vector3(_baseScale.x * 1.1f, _baseScale.y * 1.1f, 1f);
            }
            else if (_flinchTimer > 0f)
            {
                _flinchTimer -= Time.deltaTime;
                float flinch = Mathf.Sin(_flinchTimer * 30f) * 10f;
                transform.localRotation = Quaternion.Euler(0, 0, flinch);
                transform.localScale = new Vector3(_baseScale.x * 1.15f, _baseScale.y * 0.85f, 1f);
            }
            else
            {
                transform.localRotation = Quaternion.identity;
                float speedSq = (_rb != null) ? _rb.velocity.sqrMagnitude : 0f;
                if (speedSq > 0.05f)
                {
                    // Locomotion walk/run bounce
                    float freq = isBoss ? 10f : 15f;
                    float amp = isBoss ? 0.06f : 0.09f;
                    float bob = Mathf.Sin(Time.time * freq) * amp;
                    transform.localScale = new Vector3(_baseScale.x * (1f + bob), _baseScale.y * (1f - bob), 1f);
                }
                else
                {
                    // Rhythmic idle breathing
                    float breathFreq = isBoss ? 2.5f : 3.5f;
                    float breathAmp = isBoss ? 0.04f : 0.03f;
                    float breath = Mathf.Sin(Time.time * breathFreq) * breathAmp;
                    transform.localScale = new Vector3(_baseScale.x * (1f - breath * 0.5f), _baseScale.y * (1f + breath), 1f);
                }
            }

            if (_spawnAge < 0.28f)
            {
                float k = _spawnAge / 0.28f;
                float pop = 1f + 2.2f * Mathf.Pow(k - 1f, 3f) + 1.2f * Mathf.Pow(k - 1f, 2f);
                pop = Mathf.Clamp(pop, 0.01f, 1.3f);
                transform.localScale = new Vector3(transform.localScale.x * pop, transform.localScale.y * pop, 1f);
            }
        }

        public void TakeDamage(int damage, bool isCrit, Vector2 hitSource, float knockback)
        {
            if (_isDead) return;

            currentHp -= damage;
            _flinchTimer = 0.16f;

            // Flash effect
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = Color.red;
                Invoke(nameof(ResetColor), 0.12f);
            }

            // Knockback
            if (knockback > 0 && _rb != null)
            {
                Vector2 kbDir = ((Vector2)transform.position - hitSource).normalized;
                _rb.AddForce(kbDir * knockback, ForceMode2D.Impulse);
            }

            PixelBurstFx.SpawnChips(transform.position, _baseColor, isCrit ? 6 : 3, isCrit ? 1.2f : 0.8f);

            // Show floating damage number
            FloatingTextManager2D.Instance?.SpawnDamageText(transform.position, damage, isCrit);

            // Audio & Combat Feel Feedback (SFX, Screen Shake, Hit Stop)
            AudioManager.Instance?.PlayHitEnemy(isCrit);
            if (isCrit)
            {
                CameraFollow2D.Instance?.Shake(0.14f, 0.22f);
                CameraFollow2D.Instance?.HitStop(0.04f);
            }

            if (currentHp <= 0)
            {
                Die();
            }
        }

        private void ResetColor()
        {
            if (_spriteRenderer != null && !_isDead)
            {
                _spriteRenderer.color = _baseColor;
            }
        }

        private void Die()
        {
            if (_isDead) return;
            _isDead = true;

            // Screen shake when boss dies
            if (isBoss)
            {
                CameraFollow2D.Instance?.Shake(0.35f, 0.45f);
            }

            PixelBurstFx.SpawnChips(transform.position, _baseColor, isBoss ? 22 : 9, isBoss ? 1.7f : 1f);
            PixelBurstFx.SpawnRing(transform.position, new Color(1f, 0.9f, 0.7f, 0.9f), 0.3f, isBoss ? 4.5f : 1.6f, isBoss ? 0.55f : 0.3f);

            // Notify Dungeon / Room Manager
            OnDeath?.Invoke(this);

            // Kích hoạt nội tại hạ gục quái vật của người chơi (Archero, Dead Cells, Soul Knight)
            PlayerController2D.Instance?.OnEnemyDefeated(this);

            // Spawn Loot / Pickups
            LootDropManager.Instance?.DropEnemyLoot(transform.position, xpValue, isBoss);

            Destroy(gameObject);
        }

        public void TelegraphAttack()
        {
            if (_spriteRenderer != null && !_isDead)
            {
                _telegraphTimer = 0.35f;
                PixelBurstFx.SpawnRing(transform.position + Vector3.down * 0.3f, new Color(1f, 0.4f, 0.2f, 0.9f), 0.5f, isBoss ? 3.4f : 1.9f, 0.34f);
                _spriteRenderer.color = new Color(1f, 0.4f, 0.1f); // Warning attack telegraph flash
                CancelInvoke(nameof(ResetColor));
                Invoke(nameof(ResetColor), 0.22f);
            }
        }

        public void DealContactDamage(PlayerController2D player)
        {
            if (player == null || !player.IsAlive || !IsAlive) return;
            if (_contactDamageCooldown > 0f) return;

            int dmg = contactDamage > 0 ? contactDamage : 8;

            // Tướng cận chiến và đỡ đòn áp sát gây thêm sát thương uy lực
            if (enemyRole == EnemyRole.MELEE_DPS)
            {
                dmg = Mathf.RoundToInt(dmg * 1.15f);
            }
            else if (enemyRole == EnemyRole.TANK_SHIELD)
            {
                dmg = Mathf.RoundToInt(dmg * 1.10f);
            }

            player.TakeDamage(dmg);
            _contactDamageCooldown = 0.60f; // Nhịp tick gây sát thương áp sát (0.6s)

            // Đẩy nhẹ người chơi khi va chạm để tạo phản lực vật lý chân thật
            var pRb = player.GetComponent<Rigidbody2D>();
            if (pRb != null)
            {
                Vector2 pushDir = ((Vector2)player.transform.position - (Vector2)transform.position).normalized;
                pRb.AddForce(pushDir * 2.8f, ForceMode2D.Impulse);
            }
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            var player = collision.gameObject.GetComponent<PlayerController2D>();
            if (player != null)
            {
                DealContactDamage(player);
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            var player = collision.gameObject.GetComponent<PlayerController2D>();
            if (player != null)
            {
                DealContactDamage(player);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerController2D>();
            if (player != null)
            {
                DealContactDamage(player);
            }
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            var player = other.GetComponent<PlayerController2D>();
            if (player != null)
            {
                DealContactDamage(player);
            }
        }
    }
}
