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
        private float _attackPoseTimer = 0f;
        private float _spawnAge = 0f;
        private BossAuraPulse _bossAura;
        private EnemyModelSet _modelSet;
        private EnemyAnimState _currentAnimState = EnemyAnimState.Idle;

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
            var currentBiome = Dungeon.CarriageManager.Instance != null
                ? Dungeon.CarriageGenerator2D.GetBiomeForCarriage(Dungeon.CarriageManager.Instance.currentCarriage)
                : BiomeTheme.HELL;

            _modelSet = EnemyModelAtlas.GetModelSet(type, boss, currentBiome);
            _currentAnimState = EnemyAnimState.Idle;

            float scale = 0.88f;
            if (boss)
            {
                // Boss dùng canvas 128x128 (ppu=28 -> 4.57u) * scale 0.96..1.08 -> cao 4.38..4.94u, đồ sộ gấp >2x quái thường!
                switch (type)
                {
                    case EnemyType.GOLEM:
                    case EnemyType.SLIME_KING:
                    case EnemyType.SPIDER_QUEEN:
                        scale = 1.08f;
                        break;
                    case EnemyType.PHANTOM_KNIGHT:
                    case EnemyType.NECROMANCER:
                    case EnemyType.GOBLIN_KING:
                        scale = 1.02f;
                        break;
                    default:
                        scale = 0.96f;
                        break;
                }
            }
            else
            {
                // Quái thường/Tinh anh dùng canvas 80x80 (ppu=36 -> 2.22u) * scale 0.78..1.05 -> cao 1.73..2.33u
                switch (type)
                {
                    case EnemyType.BARRICADE_GOLEM:
                    case EnemyType.JUNGLE_GOLEM:
                        scale = 1.05f;
                        break;
                    case EnemyType.CHARGER:
                    case EnemyType.SNOW_APE:
                    case EnemyType.ARMORED_CRAB:
                    case EnemyType.MAGMA_SLIME:
                        scale = 0.98f;
                        break;
                    case EnemyType.GUARD:
                    case EnemyType.SKELETON_WARRIOR:
                    case EnemyType.HEADMAN:
                        scale = 0.92f;
                        break;
                    case EnemyType.BAT_SWARM:
                    case EnemyType.MINI_GOLEM:
                        scale = 0.78f;
                        break;
                    default:
                        scale = 0.86f;
                        break;
                }
            }

            _baseColor = Color.white;
            PixelArtIconRegistry.AttachGroundShadow(transform, boss ? -0.52f : -0.42f, boss ? 1.55f : 0.85f);
            if (boss) EnsureBossAura();
            _baseScale = new Vector3(scale, scale, 1f);
            transform.localScale = _baseScale;
            if (_spriteRenderer != null)
            {
                if (_modelSet.idle != null) _spriteRenderer.sprite = _modelSet.idle;
                _spriteRenderer.color = _baseColor;
                _spriteRenderer.sortingOrder = boss ? 5 : 4;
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

            // Procedural Motion & Model State Switch (Attack / Chase stride / Idle breath)
            if (_attackPoseTimer > 0f) _attackPoseTimer -= Time.deltaTime;

            float speedSq = (_rb != null) ? _rb.velocity.sqrMagnitude : 0f;
            if (_spriteRenderer != null)
            {
                EnemyAnimState nextState = (_telegraphTimer > 0f || _attackPoseTimer > 0f)
                    ? EnemyAnimState.Attack
                    : (speedSq > 0.08f && ((int)(Time.time * (isBoss ? 5f : 7f)) % 2 == 0) ? EnemyAnimState.Chase : EnemyAnimState.Idle);

                if (nextState != _currentAnimState)
                {
                    _currentAnimState = nextState;
                    Sprite s = nextState == EnemyAnimState.Attack ? _modelSet.attack
                             : (nextState == EnemyAnimState.Chase ? _modelSet.chase : _modelSet.idle);
                    if (s != null) _spriteRenderer.sprite = s;
                }
            }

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

        public void TriggerAttackPose(float duration = 0.25f)
        {
            _attackPoseTimer = Mathf.Max(_attackPoseTimer, duration);
        }

        private void Die()
        {
            if (_isDead) return;
            _isDead = true;

            if (_rb != null)
            {
                _rb.velocity = Vector2.zero;
                _rb.simulated = false;
            }
            foreach (var col in GetComponents<Collider2D>()) col.enabled = false;
            if (_bossAura != null) _bossAura.gameObject.SetActive(false);
            var ai = GetComponent<EnemyAI2D>();
            if (ai != null) ai.enabled = false;

            if (_spriteRenderer != null && _modelSet.death != null)
            {
                _spriteRenderer.sprite = _modelSet.death;
                _spriteRenderer.color = Color.white;
            }

            // Screen shake when boss dies
            if (isBoss)
            {
                CameraFollow2D.Instance?.Shake(0.35f, 0.45f);
            }

            PixelBurstFx.SpawnChips(transform.position, _baseColor, isBoss ? 24 : 9, isBoss ? 1.8f : 1f);
            PixelBurstFx.SpawnRing(transform.position, new Color(1f, 0.9f, 0.7f, 0.9f), 0.3f, isBoss ? 4.5f : 1.6f, isBoss ? 0.55f : 0.3f);

            // Notify Dungeon / Room Manager
            OnDeath?.Invoke(this);

            // Kích hoạt nội tại hạ gục quái vật của người chơi (Archero, Dead Cells, Soul Knight)
            PlayerController2D.Instance?.OnEnemyDefeated(this);

            // Spawn Loot / Pickups
            LootDropManager.Instance?.DropEnemyLoot(transform.position, xpValue, isBoss);

            StartCoroutine(DeathSequenceRoutine());
        }

        private System.Collections.IEnumerator DeathSequenceRoutine()
        {
            float dur = isBoss ? 1.05f : 0.50f;
            float elapsed = 0f;
            bool midBurst = false;
            while (elapsed < dur)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / dur);
                if (isBoss && !midBurst && t >= 0.45f)
                {
                    midBurst = true;
                    PixelBurstFx.SpawnChips(transform.position, new Color(1f, 0.8f, 0.3f), 14, 1.4f);
                    PixelBurstFx.SpawnRing(transform.position, new Color(1f, 0.4f, 0.2f, 0.85f), 0.2f, 3.6f, 0.45f);
                }
                float shrink = t < 0.25f ? Mathf.Lerp(1f, 1.06f, t / 0.25f) : Mathf.Lerp(1.06f, 0.78f, (t - 0.25f) / 0.75f);
                transform.localScale = new Vector3(_baseScale.x * shrink, _baseScale.y * shrink, 1f);
                if (_spriteRenderer != null)
                {
                    float alpha = t < 0.45f ? 1f : Mathf.Lerp(1f, 0f, (t - 0.45f) / 0.55f);
                    _spriteRenderer.color = new Color(1f, 1f, 1f, alpha);
                }
                yield return null;
            }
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
