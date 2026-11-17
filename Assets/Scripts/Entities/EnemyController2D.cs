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

        private Rigidbody2D _rb;
        private SpriteRenderer _spriteRenderer;
        private StatusEffectManager _statusManager = new StatusEffectManager();
        private bool _isDead = false;
        private Color _baseColor = Color.white;
        private Vector3 _baseScale = Vector3.one;
        private float _flinchTimer = 0f;
        private float _telegraphTimer = 0f;

        public bool IsAlive => !_isDead && currentHp > 0;
        public Rigidbody2D Rb => _rb;
        public StatusEffectManager StatusManager => _statusManager;

        public void ApplyStatusEffect(StatusEffectType type, float durationSec, float power)
        {
            _statusManager?.ApplyEffect(type, durationSec, power);
        }

        public event Action<EnemyController2D> OnDeath;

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
            _isDead = false;
            _flinchTimer = 0f;
            _telegraphTimer = 0f;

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

            switch (type)
            {
                case EnemyType.CRAWLER:
                case EnemyType.SLIME_SPLITTER:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_crawler");
                    scale = 1.0f;
                    break;
                case EnemyType.BAT_SWARM:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_bat_swarm") ?? Resources.Load<Sprite>("Sprites/enemy_crawler");
                    scale = 0.85f;
                    break;
                case EnemyType.CHARGER:
                case EnemyType.BARRICADE_GOLEM:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_charger");
                    scale = 1.25f;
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
                case EnemyType.VOID_CULTIST:
                case EnemyType.SHADOW_ASSASSIN:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_wisp");
                    scale = 1.0f;
                    break;
                case EnemyType.GUARD:
                case EnemyType.PHANTOM_KNIGHT:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_guard");
                    scale = boss ? 1.6f : 1.15f;
                    break;
                case EnemyType.SLIME_KING:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_boss_slime_king") ?? Resources.Load<Sprite>("Sprites/enemy_boss_golem");
                    scale = 1.7f;
                    break;
                case EnemyType.GOLEM:
                case EnemyType.GOBLIN_KING:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_boss_golem");
                    scale = 1.6f;
                    break;
                case EnemyType.SHAMAN:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_shaman") ?? Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    scale = 1.15f;
                    break;
                case EnemyType.VAMPIRE_LORD:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_vampire_lord") ?? Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    scale = 1.55f;
                    break;
                case EnemyType.SPIDER_QUEEN:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_spider_queen") ?? Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    scale = 1.65f;
                    break;
                case EnemyType.BONE_MAGE:
                case EnemyType.NECROMANCER:
                default:
                    enemySprite = Resources.Load<Sprite>("Sprites/enemy_bone_mage");
                    scale = boss ? 1.55f : 1.05f;
                    break;
            }

            if (boss && scale < 1.4f) scale = 1.5f;

            _baseColor = Color.white;
            _baseScale = new Vector3(scale, scale, 1f);
            transform.localScale = _baseScale;
            if (_spriteRenderer != null)
            {
                if (enemySprite != null) _spriteRenderer.sprite = enemySprite;
                _spriteRenderer.color = Color.white;
                _spriteRenderer.sortingOrder = 4;
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0f) return;
            if (_isDead) return;

            _statusManager.Update(Time.deltaTime);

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
                _spriteRenderer.color = new Color(1f, 0.4f, 0.1f); // Warning attack telegraph flash
                CancelInvoke(nameof(ResetColor));
                Invoke(nameof(ResetColor), 0.22f);
            }
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            // Note: Hitbox contact does NOT deal passive damage to player.
            // Damage is ONLY dealt when enemies actively attack (melee strike, charger rush, or shoot projectiles).
        }
    }
}
