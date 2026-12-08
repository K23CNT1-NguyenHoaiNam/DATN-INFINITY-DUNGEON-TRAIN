using UnityEngine;
using InfiniteDungeon.Combat;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Entities
{
    [RequireComponent(typeof(EnemyController2D))]
    public class EnemyAI2D : MonoBehaviour
    {
        public GameObject projectilePrefab;
        public GameObject summonPrefab;

        private EnemyController2D _controller;
        private Transform _playerTransform;
        private float _actionCooldownTimer = 0f;

        private void Awake()
        {
            _controller = GetComponent<EnemyController2D>();
        }

        private void Start()
        {
            var player = FindObjectOfType<PlayerController2D>();
            if (player != null)
            {
                _playerTransform = player.transform;
            }
        }

        private void Update()
        {
            if (Time.timeScale <= 0f)
            {
                if (_controller != null && _controller.Rb != null) _controller.Rb.velocity = Vector2.zero;
                return;
            }

            if (!_controller.IsAlive || _playerTransform == null)
            {
                if (_controller.Rb != null) _controller.Rb.velocity = Vector2.zero;
                return;
            }

            _actionCooldownTimer -= Time.deltaTime;

            float distanceToPlayer = Vector2.Distance(transform.position, _playerTransform.position);
            Vector2 directionToPlayer = ((Vector2)_playerTransform.position - (Vector2)transform.position).normalized;

            if (_controller.isBoss)
            {
                UpdateBossBehavior(directionToPlayer, distanceToPlayer);
                return;
            }

            switch (_controller.enemyRole)
            {
                case EnemyRole.MELEE_DPS:
                    UpdateMeleeBehavior(directionToPlayer, distanceToPlayer);
                    break;

                case EnemyRole.RANGED_SNIPER:
                    UpdateRangedBehavior(directionToPlayer, distanceToPlayer);
                    break;

                case EnemyRole.CASTER_AOE:
                    UpdateCasterBehavior(directionToPlayer, distanceToPlayer);
                    break;

                case EnemyRole.SUMMONER:
                    UpdateSummonerBehavior(directionToPlayer, distanceToPlayer);
                    break;

                case EnemyRole.TANK_SHIELD:
                    UpdateTankBehavior(directionToPlayer, distanceToPlayer);
                    break;

                case EnemyRole.BUFFER_SUPPORT:
                    UpdateBufferBehavior(directionToPlayer, distanceToPlayer);
                    break;
            }
        }

        private float _meleeWindupTimer = 0f;
        private bool _isWindingUp = false;
        private bool _isCharging = false;
        private Vector2 _chargeDir;
        private float _chargeDuration = 0f;

        private bool _isLeapWindup = false;
        private bool _isLeaping = false;
        private float _leapTimer = 0f;
        private bool _leapHit = false;
        private Vector2 _leapDir;
        private float _leapCooldown = 1.5f;

        private void UpdateMeleeBehavior(Vector2 dir, float dist)
        {
            _leapCooldown -= Time.deltaTime;
            if (_isLeapWindup)
            {
                _controller.Rb.velocity = Vector2.zero;
                _leapTimer -= Time.deltaTime;
                if (_leapTimer <= 0f)
                {
                    _isLeapWindup = false;
                    _isLeaping = true;
                    _leapTimer = 0.30f;
                    _leapHit = false;
                    _leapDir = dir;
                }
                return;
            }
            if (_isLeaping)
            {
                _leapTimer -= Time.deltaTime;
                _controller.Rb.velocity = _leapDir * (_controller.moveSpeed * 0.115f);
                if (!_leapHit && dist < 1.35f)
                {
                    _leapHit = true;
                    var lp = _playerTransform.GetComponent<PlayerController2D>();
                    if (lp != null && lp.IsAlive) lp.TakeDamage(Mathf.RoundToInt(_controller.contactDamage * 1.25f));
                }
                if (_leapTimer <= 0f || _leapHit)
                {
                    _isLeaping = false;
                    _controller.Rb.velocity = Vector2.zero;
                    _leapCooldown = 2.6f;
                }
                return;
            }
            if (_leapCooldown <= 0f && dist > 2.8f && dist < 6.5f && !_isWindingUp)
            {
                _isLeapWindup = true;
                _leapTimer = 0.28f;
                _controller.TelegraphAttack();
                return;
            }

            if (_isWindingUp)
            {
                // Khi vung đòn, vẫn giữ quán tính trượt nhẹ về phía trước để áp sát mục tiêu
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.03125f);
                _meleeWindupTimer -= Time.deltaTime;
                if (_meleeWindupTimer <= 0f)
                {
                    _isWindingUp = false;
                    ExecuteMeleeAttackStrike(dir);
                }
                return;
            }

            // TẦM THEO ĐUỔI TĂNG 25% & ÁP SÁT LIÊN TỤC:
            if (dist > 0.85f)
            {
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.070f);
            }
            else
            {
                // Khi đã vào sát (< 0.85m), duy trì áp lực va chạm liên tục
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.035f);
            }

            // Tầm vung đòn cận chiến tăng 25% (2.2f -> 2.75f)
            if (_actionCooldownTimer <= 0f && dist <= 2.75f)
            {
                _isWindingUp = true;
                _meleeWindupTimer = 0.19f;
                _actionCooldownTimer = 1.20f;
                _controller.TelegraphAttack();
            }
        }

        private void ExecuteMeleeAttackStrike(Vector2 dir)
        {
            _controller.TriggerAttackPose(0.28f);
            if (_controller.Rb != null)
            {
                _controller.Rb.AddForce(dir * 3.5f, ForceMode2D.Impulse);
            }

            if (_playerTransform != null)
            {
                Vector2 toPlayer = (Vector2)_playerTransform.position - (Vector2)transform.position;
                if (toPlayer.magnitude <= 2.875f) // Tầm đánh chém trúng tăng 25% (2.3f -> 2.875f)
                {
                    float angle = Vector2.Angle(dir, toPlayer.normalized);
                    if (angle <= 90f) // Góc chém rộng 180 độ phía trước
                    {
                        var player = _playerTransform.GetComponent<PlayerController2D>();
                        if (player != null && player.IsAlive)
                        {
                            player.TakeDamage(_controller.contactDamage);
                        }
                    }
                }
            }
        }

        private void UpdateTankBehavior(Vector2 dir, float dist)
        {
            if (_isCharging)
            {
                _chargeDuration -= Time.deltaTime;
                // Lao húc cực nhanh về phía người chơi (tăng tốc độ lao)
                _controller.Rb.velocity = _chargeDir * (_controller.moveSpeed * 0.10f);

                if (_playerTransform != null && Vector2.Distance(transform.position, _playerTransform.position) < 2.0f)
                {
                    var player = _playerTransform.GetComponent<PlayerController2D>();
                    if (player != null && player.IsAlive)
                    {
                        player.TakeDamage(Mathf.RoundToInt(_controller.contactDamage * 1.40f));
                        var playerRb = player.GetComponent<Rigidbody2D>();
                        if (playerRb != null)
                        {
                            playerRb.AddForce(_chargeDir * 7f, ForceMode2D.Impulse);
                        }
                        _isCharging = false;
                        _controller.Rb.velocity = Vector2.zero;
                    }
                }

                if (_chargeDuration <= 0f)
                {
                    _isCharging = false;
                    _controller.Rb.velocity = Vector2.zero;
                }
                return;
            }

            // TẦM THEO ĐUỔI TĂNG 25% & BƯỚC TIẾN ÁP SÁT:
            if (dist > 1.2f)
            {
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.0625f);
            }
            else
            {
                // Khi đã vào sát người chơi, duy trì húc tì đè liên tục
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.030f);
            }

            // Cự ly lao húc tăng 25% (6.5f -> 8.125f)
            if (_actionCooldownTimer <= 0f && dist <= 8.125f)
            {
                _actionCooldownTimer = 2.50f; // Nhanh hơn 10% (trước 2.80s)
                _isCharging = true;
                _chargeDir = dir;
                _chargeDuration = 0.65f; // Quãng đường lao xa và dứt khoát hơn
                _controller.TelegraphAttack();
            }
        }

        private float _strafeTimer = 1f;
        private float _strafeSign = 1f;

        private System.Collections.IEnumerator BurstFire(int shots, float gap)
        {
            for (int i = 0; i < shots; i++)
            {
                if (_controller == null || !_controller.IsAlive || _playerTransform == null) yield break;
                Vector2 d = ((Vector2)_playerTransform.position - (Vector2)transform.position).normalized;
                ShootProjectile(d);
                yield return new WaitForSeconds(gap);
            }
        }

        private void ShootFan(Vector2 dir, int count, float spreadDeg)
        {
            float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            for (int i = 0; i < count; i++)
            {
                float off = count == 1 ? 0f : -spreadDeg * 0.5f + i * (spreadDeg / (count - 1));
                float a = (baseAng + off) * Mathf.Deg2Rad;
                ShootProjectile(new Vector2(Mathf.Cos(a), Mathf.Sin(a)));
            }
        }

        private void UpdateRangedBehavior(Vector2 dir, float dist)
        {
            // TĂNG TẦM TRUY ĐUỔI THÊM 30% CHO QUÁI ĐÁNH XA (từ 5.8f lên 7.6f):
            // - Tầm truy đuổi: 7.6f (ngoài tầm này quái đứng yên, trong tầm 7.6m quái tích cực áp sát mục tiêu)
            // - Tầm bắn: 4.2f (chỉ bắn khi người chơi bước vào cự ly 4.2f)
            const float RANGED_DETECT_RANGE = 7.6f;
            const float RANGED_ATTACK_RANGE = 4.2f;

            if (dist > RANGED_DETECT_RANGE)
            {
                _controller.Rb.velocity = Vector2.zero;
                return;
            }

            // Duy trì cự ly thả diều 2.4m - 4.2m
            if (dist < 2.4f)
            {
                _controller.Rb.velocity = -dir * (_controller.moveSpeed * 0.04f); // Lùi lại
            }
            else if (dist > RANGED_ATTACK_RANGE)
            {
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.045f); // Tiếp cận vào tầm bắn
            }
            else
            {
                _strafeTimer -= Time.deltaTime;
                if (_strafeTimer <= 0f) { _strafeTimer = Random.Range(0.9f, 1.8f); _strafeSign = -_strafeSign; }
                Vector2 perp = new Vector2(-dir.y, dir.x) * _strafeSign;
                _controller.Rb.velocity = perp * (_controller.moveSpeed * 0.028f); // Di chuyển ngang né đòn
            }

            // Chỉ bắn khi người chơi thực sự nằm trong cự ly tầm đánh
            if (dist <= RANGED_ATTACK_RANGE && _actionCooldownTimer <= 0f)
            {
                _actionCooldownTimer = 2.3f;
                StartCoroutine(BurstFire(3, 0.13f));
            }
        }

        private void UpdateCasterBehavior(Vector2 dir, float dist)
        {
            // TĂNG TẦM TRUY ĐUỔI THÊM 30% CHO PHÁP SƯ CASTER (từ 5.5f lên 7.2f):
            const float CASTER_DETECT_RANGE = 7.2f;
            const float CASTER_ATTACK_RANGE = 4.2f;

            if (dist > CASTER_DETECT_RANGE)
            {
                _controller.Rb.velocity = Vector2.zero;
                return;
            }

            if (dist > CASTER_ATTACK_RANGE)
            {
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.040f);
            }
            else
            {
                _controller.Rb.velocity = Vector2.zero;
            }

            if (dist <= CASTER_ATTACK_RANGE && _actionCooldownTimer <= 0f)
            {
                _actionCooldownTimer = 2.8f;
                _controller.TelegraphAttack();
                ShootFan(dir, 3, 28f);
            }
        }

        private void UpdateSummonerBehavior(Vector2 dir, float dist)
        {
            if (dist < 5f)
            {
                _controller.Rb.velocity = -dir * (_controller.moveSpeed * 0.03f); // Keep distance
            }
            else
            {
                _controller.Rb.velocity = Vector2.zero;
            }

            if (_actionCooldownTimer <= 0f)
            {
                _actionCooldownTimer = 5.0f;
                SummonMinions();
            }
        }


        private void UpdateBufferBehavior(Vector2 dir, float dist)
        {
            // Hover near friendly mobs or player (tăng tầm truy đuổi 30% từ 6.0f lên 7.8f)
            if (dist > 7.8f)
            {
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.038f);
            }
            else
            {
                _controller.Rb.velocity = Vector2.zero;
            }

            if (_actionCooldownTimer <= 0f)
            {
                _actionCooldownTimer = 4.0f;
                BuffNearbyEnemies();
            }
        }

        private void ShootProjectile(Vector2 dir)
        {
            _controller.TriggerAttackPose(0.26f);
            if (projectilePrefab == null)
            {
                projectilePrefab = Resources.Load<GameObject>("Prefabs/EnemyProjectile") ?? Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            }
            if (projectilePrefab == null) return;
            var projObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            var proj = projObj.GetComponent<Projectile2D>();
            if (proj != null)
            {
                Sprite enemyProjSprite = ProjectileArt.GetForEnemy(_controller.enemyType, out Color trailCol, out float trailW);
                Color enemyProjTint = Color.white;
                Vector3 enemyProjScale = Vector3.one;
                float projSpeed = 8.5f;

                switch (_controller.enemyType)
                {
                    case EnemyType.DART_BEETLE:
                        enemyProjScale = new Vector3(1.1f, 1.1f, 1f);
                        projSpeed = 10.5f;
                        break;
                    case EnemyType.ARCHER:
                        enemyProjScale = new Vector3(1.1f, 1.1f, 1f);
                        projSpeed = 11.2f;
                        break;
                    case EnemyType.BONE_MAGE:
                        enemyProjScale = new Vector3(1.1f, 1.1f, 1f);
                        projSpeed = 9.2f;
                        break;
                    case EnemyType.WISP:
                        enemyProjScale = new Vector3(1.0f, 1.0f, 1f);
                        projSpeed = 8.5f;
                        break;
                    case EnemyType.VOID_CULTIST:
                        enemyProjScale = new Vector3(1.1f, 1.1f, 1f);
                        projSpeed = 9.5f;
                        break;
                    case EnemyType.SHAMAN:
                        enemyProjScale = new Vector3(1.05f, 1.05f, 1f);
                        projSpeed = 8.8f;
                        break;
                    case EnemyType.JUNGLE_TRIBESMAN:
                        enemyProjScale = new Vector3(1.15f, 1.15f, 1f);
                        projSpeed = 11.5f;
                        break;
                    case EnemyType.TOXIC_LIZARD:
                        enemyProjScale = new Vector3(1.05f, 1.05f, 1f);
                        projSpeed = 9.2f;
                        break;
                    case EnemyType.POISON_PUFFERFISH:
                        enemyProjScale = new Vector3(1.0f, 1.0f, 1f);
                        projSpeed = 9.8f;
                        break;
                    case EnemyType.SNOW_APE:
                        enemyProjScale = new Vector3(1.15f, 1.15f, 1f);
                        projSpeed = 9.0f;
                        break;
                    case EnemyType.SHADOW_SPECTER:
                        enemyProjTint = new Color(0.82f, 0.55f, 1f);
                        enemyProjScale = new Vector3(1.1f, 1.1f, 1f);
                        projSpeed = 8.8f;
                        break;
                    case EnemyType.HELL_IMP:
                        enemyProjScale = new Vector3(1.15f, 1.15f, 1f);
                        projSpeed = 10.8f;
                        break;
                    default:
                        projSpeed = 8.5f;
                        break;
                }

                proj.Initialize(dir, projSpeed, _controller.contactDamage, false, 0, 10f, false);
                proj.lifetime = 1.35f; // Giới hạn tầm bay đạn quái, không bay xuyên qua toàn bộ map
                proj.SetVisual(enemyProjSprite, enemyProjTint, enemyProjScale);
                proj.SetTrail(trailCol, trailW);
            }
        }

        private void SummonMinions()
        {
            if (summonPrefab == null)
            {
                summonPrefab = Resources.Load<GameObject>("Prefabs/Enemy_Crawler");
            }
            if (summonPrefab == null) return;
            EnemyType summonType = EnemyType.CRAWLER;
            if (_controller != null)
            {
                switch (_controller.enemyType)
                {
                    case EnemyType.GOLEM: summonType = EnemyType.MINI_GOLEM; break;
                    case EnemyType.SLIME_KING: summonType = EnemyType.SLIME_SPLITTER; break;
                    case EnemyType.VAMPIRE_LORD: summonType = EnemyType.BAT_SWARM; break;
                    case EnemyType.NECROMANCER: summonType = EnemyType.ARCHER; break;
                    case EnemyType.GOBLIN_KING: summonType = EnemyType.SHAMAN; break;
                    case EnemyType.VOID_CULTIST: summonType = EnemyType.WISP; break;
                    default: summonType = EnemyType.CRAWLER; break;
                }
            }
            for (int i = 0; i < 2; i++)
            {
                Vector3 spawnOffset = new Vector3(Random.Range(-1.2f, 1.2f), Random.Range(-1.2f, 1.2f), 0);
                var mobObj = Instantiate(summonPrefab, transform.position + spawnOffset, Quaternion.identity);
                var mob = mobObj.GetComponent<EnemyController2D>();
                if (mob != null)
                {
                    int carriage = Dungeon.CarriageManager.Instance != null ? Dungeon.CarriageManager.Instance.currentCarriage : 1;
                    int wave = Dungeon.CarriageManager.Instance != null ? Dungeon.CarriageManager.Instance.currentWave : 1;
                    var scaledStats = Data.Database.EnemyDatabase.GetScaledStats(summonType, carriage, wave);
                    scaledStats.isBoss = false;
                    scaledStats.hp = Mathf.Max(15, scaledStats.hp / 2);
                    scaledStats.contactDamage = Mathf.Max(5, scaledStats.contactDamage / 2);
                    mob.Initialize(scaledStats);
                    Dungeon.CarriageManager.Instance?.RegisterSpawnedEnemy(mob);
                }
            }
        }

        private void BuffNearbyEnemies()
        {
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, 4.0f);
            foreach (var col in colliders)
            {
                var mob = col.GetComponent<EnemyController2D>();
                if (mob != null && mob != _controller && mob.IsAlive)
                {
                    mob.currentHp = Mathf.Min(mob.maxHp, mob.currentHp + 15);
                }
            }
        }

        // ==========================================
        // BOSS COMBAT AI & 4 SIGNATURE BOSS SKILLS
        // ==========================================
        private int _bossSkillStep = 0;
        private float _bossSkillCooldown = 2.0f;
        private bool _isBossCharging = false;
        private Vector2 _bossChargeDir;
        private float _bossChargeTimer = 0f;
        private bool _isBossTelegraphing = false;
        private float _bossTelegraphTimer = 0f;
        private int _currentBossSkill = 0;

        private bool _bossEnraged = false;
        private void UpdateBossBehavior(Vector2 dir, float dist)
        {
            if (!_bossEnraged && _controller.currentHp < _controller.maxHp * 0.5f)
            {
                _bossEnraged = true;
                _controller.moveSpeed *= 1.18f;
                _controller.SetBossEnraged();
                _bossSkillCooldown = 0.6f;
            }
            // 1. Handling active Titan Charge (Skill 1)
            if (_isBossCharging)
            {
                _bossChargeTimer -= Time.deltaTime;
                _controller.Rb.velocity = _bossChargeDir * (_controller.moveSpeed * 0.11f);

                if (_playerTransform != null && Vector2.Distance(transform.position, _playerTransform.position) < 2.0f)
                {
                    var player = _playerTransform.GetComponent<PlayerController2D>();
                    if (player != null && player.IsAlive)
                    {
                        player.TakeDamage(Mathf.RoundToInt(_controller.contactDamage * 1.5f));
                        var playerRb = player.GetComponent<Rigidbody2D>();
                        if (playerRb != null)
                        {
                            playerRb.AddForce(_bossChargeDir * 8f, ForceMode2D.Impulse);
                        }
                    }
                    TriggerShockwaveStomp();
                    _isBossCharging = false;
                    _controller.Rb.velocity = Vector2.zero;
                    _bossSkillCooldown = 2.2f;
                    return;
                }

                if (_bossChargeTimer <= 0f)
                {
                    TriggerShockwaveStomp();
                    _isBossCharging = false;
                    _controller.Rb.velocity = Vector2.zero;
                    _bossSkillCooldown = 2.0f;
                }
                return;
            }

            // 2. Handling Telegraph windup before unleashing a skill
            if (_isBossTelegraphing)
            {
                _controller.Rb.velocity = Vector2.zero;
                _bossTelegraphTimer -= Time.deltaTime;
                if (_bossTelegraphTimer <= 0f)
                {
                    _isBossTelegraphing = false;
                    ExecuteBossSkill(_currentBossSkill, dir);
                }
                return;
            }

            // 3. Boss Active Movement (Cách đuổi & giữ vị trí riêng biệt giữa các Boss)
            Vector2 perp = new Vector2(-dir.y, dir.x);
            switch (_controller.enemyType)
            {
                case EnemyType.GOLEM:
                case EnemyType.PHANTOM_KNIGHT:
                case EnemyType.GOBLIN_KING:
                    _controller.Rb.velocity = dir * (_controller.moveSpeed * (dist > 1.5f ? 0.058f : 0.028f));
                    break;
                case EnemyType.SHADOW_ASSASSIN:
                case EnemyType.VAMPIRE_LORD:
                    // Áp sát tốc độ cao kết hợp lạng lách
                    _controller.Rb.velocity = (dir + perp * Mathf.Sin(Time.time * 3.5f) * 0.45f).normalized * (_controller.moveSpeed * 0.072f);
                    break;
                case EnemyType.SLIME_KING:
                    // Nhún tiến theo nhịp
                    float hop = Mathf.Abs(Mathf.Sin(Time.time * 4.2f)) + 0.35f;
                    _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.052f * hop);
                    break;
                case EnemyType.SPIDER_QUEEN:
                    // Bò ngang rình mồi ở cự ly trung bình
                    Vector2 spMove = dist > 5.5f ? dir : (dist < 2.6f ? -dir * 0.5f + perp : perp * Mathf.Sin(Time.time * 2.2f));
                    _controller.Rb.velocity = spMove.normalized * (_controller.moveSpeed * 0.056f);
                    break;
                default: // NECROMANCER, VOID_CULTIST
                    if (dist > 5.6f) _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.050f);
                    else if (dist < 2.6f) _controller.Rb.velocity = -dir * (_controller.moveSpeed * 0.038f);
                    else _controller.Rb.velocity = perp * (Mathf.Sin(Time.time * 1.8f) * _controller.moveSpeed * 0.032f);
                    break;
            }

            // 4. Trigger Next Boss Skill (Tốc độ ra chiêu nhanh hơn 10%: Cooldown giảm 10% từ 2.0s xuống 1.8s)
            _bossSkillCooldown -= Time.deltaTime * (_bossEnraged ? 1.35f : 1f);
            if (_bossSkillCooldown <= 0f)
            {
                _currentBossSkill = _bossSkillStep;
                _bossSkillStep = (_bossSkillStep + 1) % (_bossEnraged ? 5 : 4); // Chu kỳ 0..3, thêm chiêu 4 khi nổi giận
                _isBossTelegraphing = true;
                _bossTelegraphTimer = 0.40f; // Telegraph nhanh hơn 10% (trước 0.45s)
                _controller.TelegraphAttack();
            }
        }

        private void ExecuteBossSkill(int skillIndex, Vector2 dir)
        {
            _controller.TriggerAttackPose(0.45f);
            switch (_controller.enemyType)
            {
                case EnemyType.GOLEM:
                    if (skillIndex == 0) { StartBossCharge(dir, 0.72f); }
                    else if (skillIndex == 1) { CastBossFan("boulder_rock", dir, 5, 56f, 9.5f, 1.0f, new Color(0.95f, 0.65f, 0.2f), 1.35f); _bossSkillCooldown = 2.0f; }
                    else if (skillIndex == 2) { CastBossRing("shock_wave", 10, 0f, 8.8f, 0.95f, new Color(1f, 0.55f, 0.15f), 1.4f); _bossSkillCooldown = 2.1f; }
                    else if (skillIndex == 3) { SummonMinions(); CastBossRing("boulder_rock", 8, 22f, 8.2f, 0.9f, new Color(0.85f, 0.55f, 0.25f), 1.25f); _bossSkillCooldown = 2.5f; }
                    else { CastBossRing("boulder_rock", 12, 0f, 9.0f, 1.0f, new Color(1f, 0.5f, 0.1f), 1.45f); StartCoroutine(DelayedBossRing("shock_wave", 12, 15f, 9.5f)); _bossSkillCooldown = 2.4f; }
                    break;

                case EnemyType.SLIME_KING:
                    if (skillIndex == 0) { StartBossCharge(dir, 0.55f); }
                    else if (skillIndex == 1) { CastBossFan("slime_glob", dir, 7, 78f, 8.6f, 0.85f, new Color(0.25f, 0.85f, 1f), 1.25f); _bossSkillCooldown = 1.9f; }
                    else if (skillIndex == 2) { SummonMinions(); CastBossRing("slime_glob", 8, 0f, 7.5f, 0.85f, new Color(0.25f, 0.85f, 1f), 1.2f); _bossSkillCooldown = 2.3f; }
                    else if (skillIndex == 3) { CastBossRing("slime_glob", 12, 15f, 8.0f, 0.85f, new Color(0.35f, 0.92f, 1f), 1.3f); _bossSkillCooldown = 2.1f; }
                    else { CastBossRing("slime_glob", 16, 0f, 8.8f, 0.95f, new Color(0.35f, 0.95f, 1f), 1.35f); StartCoroutine(DelayedBossRing("slime_glob", 16, 11f, 7.2f)); _bossSkillCooldown = 2.4f; }
                    break;

                case EnemyType.NECROMANCER:
                    if (skillIndex == 0) { CastBossFan("reaper_scythe", dir, 3, 34f, 10.5f, 1.0f, new Color(0.45f, 0.95f, 0.85f), 1.35f); _bossSkillCooldown = 1.9f; }
                    else if (skillIndex == 1) { CastBossRing("dark_skull", 10, 0f, 8.2f, 0.85f, new Color(0.75f, 0.35f, 1f), 1.2f); _bossSkillCooldown = 2.1f; }
                    else if (skillIndex == 2) { SummonMinions(); CastBossFan("dark_skull", dir, 5, 50f, 8.8f, 0.85f, new Color(0.75f, 0.35f, 1f), 1.2f); _bossSkillCooldown = 2.4f; }
                    else if (skillIndex == 3) { CastBossRing("reaper_scythe", 6, 0f, 9.6f, 0.95f, new Color(0.5f, 1f, 0.85f), 1.35f); _bossSkillCooldown = 2.2f; }
                    else { CastBossRing("reaper_scythe", 8, 0f, 10.0f, 1.0f, new Color(0.55f, 1f, 0.9f), 1.4f); StartCoroutine(DelayedBossRing("dark_skull", 12, 15f, 8.5f)); _bossSkillCooldown = 2.4f; }
                    break;

                case EnemyType.VAMPIRE_LORD:
                    if (skillIndex == 0) { StartBossCharge(dir, 0.48f); }
                    else if (skillIndex == 1) { CastBossFan("blood_bat", dir, 5, 62f, 10.2f, 0.9f, new Color(0.95f, 0.2f, 0.3f), 1.25f); _bossSkillCooldown = 1.85f; }
                    else if (skillIndex == 2) { SummonMinions(); _controller.currentHp = Mathf.Min(_controller.maxHp, _controller.currentHp + Mathf.RoundToInt(_controller.maxHp * 0.03f)); CastBossRing("blood_bat", 8, 0f, 9.0f, 0.85f, new Color(0.95f, 0.2f, 0.3f), 1.2f); _bossSkillCooldown = 2.4f; }
                    else if (skillIndex == 3) { CastBossFan("blood_bat", dir, 7, 84f, 11.0f, 0.95f, new Color(1f, 0.25f, 0.35f), 1.3f); _bossSkillCooldown = 2.0f; }
                    else { CastBossRing("blood_bat", 12, 0f, 10.5f, 0.95f, new Color(1f, 0.2f, 0.35f), 1.35f); StartCoroutine(DelayedBossRing("blood_bat", 12, 15f, 8.8f)); _bossSkillCooldown = 2.3f; }
                    break;

                case EnemyType.SPIDER_QUEEN:
                    if (skillIndex == 0) { CastBossFan("venom_web", dir, 5, 60f, 9.2f, 0.85f, new Color(0.65f, 0.95f, 0.3f), 1.25f); _bossSkillCooldown = 1.9f; }
                    else if (skillIndex == 1) { CastBossRing("acid_thorn", 10, 0f, 9.5f, 0.85f, new Color(0.55f, 1f, 0.25f), 1.2f); _bossSkillCooldown = 2.0f; }
                    else if (skillIndex == 2) { SummonMinions(); CastBossFan("acid_thorn", dir, 6, 75f, 10.0f, 0.85f, new Color(0.55f, 1f, 0.25f), 1.2f); _bossSkillCooldown = 2.4f; }
                    else if (skillIndex == 3) { CastBossRing("venom_web", 8, 22f, 8.8f, 0.9f, new Color(0.75f, 0.35f, 1f), 1.3f); _bossSkillCooldown = 2.1f; }
                    else { CastBossRing("venom_web", 12, 0f, 9.0f, 0.95f, new Color(0.7f, 0.3f, 1f), 1.35f); StartCoroutine(DelayedBossRing("acid_thorn", 12, 15f, 10.2f)); _bossSkillCooldown = 2.4f; }
                    break;

                case EnemyType.PHANTOM_KNIGHT:
                    if (skillIndex == 0) { StartBossCharge(dir, 0.65f); }
                    else if (skillIndex == 1) { CastBossFan("phantom_wave", dir, 3, 38f, 13.0f, 1.15f, new Color(0.35f, 0.85f, 1f), 1.45f, 1); _bossSkillCooldown = 1.85f; }
                    else if (skillIndex == 2) { CastBossRing("phantom_wave", 8, 0f, 10.5f, 0.95f, new Color(0.35f, 0.85f, 1f), 1.35f); _bossSkillCooldown = 2.1f; }
                    else if (skillIndex == 3) { StartBossCharge(dir, 0.55f); CastBossFan("phantom_wave", dir, 5, 55f, 11.5f, 1.0f, new Color(0.55f, 0.92f, 1f), 1.3f); _bossSkillCooldown = 2.25f; }
                    else { CastBossRing("phantom_wave", 10, 0f, 11.5f, 1.05f, new Color(0.45f, 0.9f, 1f), 1.45f); StartCoroutine(DelayedBossRing("shock_wave", 10, 18f, 9.2f)); _bossSkillCooldown = 2.35f; }
                    break;

                case EnemyType.VOID_CULTIST:
                    if (skillIndex == 0) { BossBlinkAroundPlayer(4.6f); CastBossRing("anubis_ankh", 8, 0f, 9.5f, 0.9f, new Color(1f, 0.8f, 0.25f), 1.25f); _bossSkillCooldown = 1.95f; }
                    else if (skillIndex == 1) { CastBossFan("laser_beam", dir, 3, 24f, 15.0f, 1.15f, new Color(0.35f, 0.95f, 1f), 1.35f, 1); _bossSkillCooldown = 1.9f; }
                    else if (skillIndex == 2) { SummonMinions(); CastBossFan("anubis_ankh", dir, 5, 52f, 10.5f, 0.9f, new Color(1f, 0.78f, 0.2f), 1.25f); _bossSkillCooldown = 2.35f; }
                    else if (skillIndex == 3) { CastBossRing("void_orb", 12, 0f, 8.2f, 0.88f, new Color(0.75f, 0.3f, 1f), 1.25f); _bossSkillCooldown = 2.15f; }
                    else { CastBossRing("void_orb", 14, 0f, 8.5f, 0.95f, new Color(0.75f, 0.3f, 1f), 1.3f); StartCoroutine(DelayedBossRing("anubis_ankh", 10, 18f, 11.2f)); _bossSkillCooldown = 2.4f; }
                    break;

                case EnemyType.SHADOW_ASSASSIN:
                    if (skillIndex == 0) { BossBlinkBehindPlayer(2.5f); CastBossFan("shadow_shuriken", dir, 5, 65f, 12.2f, 0.95f, new Color(0.95f, 0.25f, 0.45f), 1.2f); _bossSkillCooldown = 1.75f; }
                    else if (skillIndex == 1) { CastBossFan("shadow_shuriken", dir, 5, 55f, 13.0f, 0.95f, new Color(0.95f, 0.25f, 0.45f), 1.25f); _bossSkillCooldown = 1.8f; }
                    else if (skillIndex == 2) { StartBossCharge(dir, 0.42f); _bossSkillCooldown = 1.85f; }
                    else if (skillIndex == 3) { CastBossRing("shadow_shuriken", 10, 0f, 11.5f, 0.9f, new Color(0.95f, 0.3f, 0.55f), 1.25f); _bossSkillCooldown = 2.0f; }
                    else { BossBlinkBehindPlayer(2.6f); CastBossRing("shadow_shuriken", 12, 0f, 12.0f, 0.95f, new Color(1f, 0.3f, 0.5f), 1.3f); StartCoroutine(DelayedBossRing("shadow_shuriken", 12, 15f, 10.5f)); _bossSkillCooldown = 2.25f; }
                    break;

                case EnemyType.GOBLIN_KING:
                default:
                    if (skillIndex == 0) { CastBossFan("gold_bomb", dir, 5, 64f, 8.8f, 0.95f, new Color(1f, 0.85f, 0.2f), 1.25f); _bossSkillCooldown = 1.9f; }
                    else if (skillIndex == 1) { StartBossCharge(dir, 0.62f); }
                    else if (skillIndex == 2) { SummonMinions(); CastBossRing("gold_bomb", 8, 0f, 8.2f, 0.9f, new Color(1f, 0.85f, 0.2f), 1.25f); _bossSkillCooldown = 2.4f; }
                    else if (skillIndex == 3) { CastBossRing("shock_wave", 8, 0f, 9.0f, 0.95f, new Color(1f, 0.7f, 0.2f), 1.3f); _bossSkillCooldown = 2.1f; }
                    else { CastBossRing("gold_bomb", 12, 0f, 9.0f, 1.0f, new Color(1f, 0.85f, 0.2f), 1.35f); StartCoroutine(DelayedBossRing("shock_wave", 10, 18f, 9.5f)); _bossSkillCooldown = 2.4f; }
                    break;
            }
        }

        private void StartBossCharge(Vector2 dir, float duration)
        {
            _isBossCharging = true;
            _bossChargeDir = dir;
            _bossChargeTimer = duration;
            _controller.TelegraphAttack();
        }

        private void BossBlinkAroundPlayer(float radius)
        {
            if (_playerTransform == null) return;
            float ang = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            Vector2 target = (Vector2)_playerTransform.position + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * radius;
            target.x = Mathf.Clamp(target.x, -4.6f, 4.6f);
            target.y = Mathf.Clamp(target.y, -9.0f, 9.0f);
            PixelBurstFx.SpawnRing(transform.position, new Color(0.65f, 0.35f, 1f, 0.85f), 0.3f, 2.5f, 0.35f);
            transform.position = target;
            PixelBurstFx.SpawnRing(transform.position, new Color(1f, 0.85f, 0.3f, 0.9f), 0.3f, 2.5f, 0.35f);
        }

        private void BossBlinkBehindPlayer(float dist)
        {
            if (_playerTransform == null) return;
            Vector2 away = ((Vector2)_playerTransform.position - (Vector2)transform.position).normalized;
            Vector2 target = (Vector2)_playerTransform.position + away * dist;
            target.x = Mathf.Clamp(target.x, -4.6f, 4.6f);
            target.y = Mathf.Clamp(target.y, -9.0f, 9.0f);
            PixelBurstFx.SpawnRing(transform.position, new Color(0.95f, 0.25f, 0.5f, 0.85f), 0.25f, 2.2f, 0.3f);
            transform.position = target;
            PixelBurstFx.SpawnRing(transform.position, new Color(0.95f, 0.25f, 0.5f, 0.85f), 0.25f, 2.2f, 0.3f);
        }

        private void SpawnBossProjectile(string spriteId, Vector2 dir, float speed, float dmgMul, Color trailColor, float scale, int pierce = 0)
        {
            if (projectilePrefab == null)
                projectilePrefab = Resources.Load<GameObject>("Prefabs/EnemyProjectile") ?? Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            if (projectilePrefab == null) return;

            var pObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            var proj = pObj.GetComponent<Projectile2D>();
            if (proj != null)
            {
                proj.Initialize(dir, speed, Mathf.Max(1, Mathf.RoundToInt(_controller.contactDamage * dmgMul)), false, pierce, 12f, false);
                proj.lifetime = 1.75f;
                proj.SetVisual(ProjectileArt.Get(spriteId), Color.white, new Vector3(scale, scale, 1f));
                proj.SetTrail(new Color(trailColor.r, trailColor.g, trailColor.b, 0.52f), 0.14f);
            }
        }

        private void CastBossFan(string spriteId, Vector2 dir, int count, float spreadDeg, float speed, float dmgMul, Color trailColor, float scale, int pierce = 0)
        {
            float baseAng = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            for (int i = 0; i < count; i++)
            {
                float off = count <= 1 ? 0f : (-spreadDeg * 0.5f + i * (spreadDeg / (count - 1)));
                float ang = (baseAng + off) * Mathf.Deg2Rad;
                SpawnBossProjectile(spriteId, new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)), speed, dmgMul, trailColor, scale, pierce);
            }
        }

        private void CastBossRing(string spriteId, int count, float offsetDeg, float speed, float dmgMul, Color trailColor, float scale)
        {
            for (int i = 0; i < count; i++)
            {
                float ang = (i * (360f / count) + offsetDeg) * Mathf.Deg2Rad;
                SpawnBossProjectile(spriteId, new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)), speed, dmgMul, trailColor, scale);
            }
        }

        private System.Collections.IEnumerator DelayedBossRing(string spriteId, int count, float offsetDeg, float speed)
        {
            yield return new WaitForSeconds(0.32f);
            if (_controller != null && _controller.IsAlive)
                CastBossRing(spriteId, count, offsetDeg, speed, 0.9f, new Color(1f, 0.75f, 0.3f), 1.3f);
        }

        private void TriggerShockwaveStomp()
        {
            if (projectilePrefab == null)
            {
                projectilePrefab = Resources.Load<GameObject>("Prefabs/EnemyProjectile") ?? Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            }
            if (projectilePrefab == null) return;

            var pulseSprite = ProjectileArt.Get("shock_wave");
            int ringCount = 8;
            for (int i = 0; i < ringCount; i++)
            {
                float ang = i * (360f / ringCount) * Mathf.Deg2Rad;
                Vector2 shockDir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                var pObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                var proj = pObj.GetComponent<Projectile2D>();
                if (proj != null)
                {
                    proj.Initialize(shockDir, 8.5f, Mathf.RoundToInt(_controller.contactDamage * 0.9f), false, 0, 15f, false);
                    proj.SetVisual(pulseSprite, Color.white, new Vector3(1.3f, 1.3f, 1f));
                    proj.SetTrail(new Color(1f, 0.55f, 0.15f, 0.48f), 0.14f);
                }
            }
        }

        private System.Collections.IEnumerator DelayedSpiral()
        {
            yield return new WaitForSeconds(0.35f);
            if (_controller != null && _controller.IsAlive) CastSpiralVoidBarrage(14, 13f);
        }

        private void CastSpiralVoidBarrage(int count = 10, float offsetDeg = 0f)
        {
            if (projectilePrefab == null)
            {
                projectilePrefab = Resources.Load<GameObject>("Prefabs/EnemyProjectile") ?? Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            }
            if (projectilePrefab == null) return;

            var skullSprite = ProjectileArt.Get("dark_skull");
            for (int i = 0; i < count; i++)
            {
                float ang = (i * (360f / count) + offsetDeg) * Mathf.Deg2Rad;
                Vector2 fireDir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                var pObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                var proj = pObj.GetComponent<Projectile2D>();
                if (proj != null)
                {
                    proj.Initialize(fireDir, 8.0f, Mathf.RoundToInt(_controller.contactDamage * 0.85f), false, 0, 10f, false);
                    proj.SetVisual(skullSprite, Color.white, new Vector3(1.2f, 1.2f, 1f));
                    proj.SetTrail(new Color(0.75f, 0.35f, 1f, 0.5f), 0.13f);
                }
            }
        }

        private void CastPiercingBeamBlast(Vector2 targetDir)
        {
            if (projectilePrefab == null)
            {
                projectilePrefab = Resources.Load<GameObject>("Prefabs/EnemyProjectile") ?? Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            }
            if (projectilePrefab == null) return;

            var magicSprite = ProjectileArt.Get("laser_beam");
            float baseAng = Mathf.Atan2(targetDir.y, targetDir.x) * Mathf.Rad2Deg;

            // Bắn chùm 3 tia đạn xuyên thấu tốc độ cao
            for (int i = -1; i <= 1; i++)
            {
                float ang = (baseAng + i * 12f) * Mathf.Deg2Rad;
                Vector2 beamDir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                var pObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                var proj = pObj.GetComponent<Projectile2D>();
                if (proj != null)
                {
                    proj.Initialize(beamDir, 14.5f, Mathf.RoundToInt(_controller.contactDamage * 1.15f), false, 1, 12f, false);
                    proj.SetVisual(magicSprite, Color.white, new Vector3(1.35f, 1.35f, 1f));
                    proj.SetTrail(new Color(0.35f, 0.95f, 1f, 0.55f), 0.14f);
                }
            }
        }

        private void CastAcidThornNova(Vector2 targetDir)
        {
            if (projectilePrefab == null)
            {
                projectilePrefab = Resources.Load<GameObject>("Prefabs/EnemyProjectile") ?? Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            }
            if (projectilePrefab == null) return;

            var acidSprite = ProjectileArt.Get("acid_thorn");
            float baseAng = Mathf.Atan2(targetDir.y, targetDir.x) * Mathf.Rad2Deg;

            // Bắn tỏa 6 gai độc hình nan quạt
            int thornCount = 6;
            float spread = 75f;
            for (int i = 0; i < thornCount; i++)
            {
                float offset = -spread * 0.5f + (i * (spread / (thornCount - 1)));
                float ang = (baseAng + offset) * Mathf.Deg2Rad;
                Vector2 thornDir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                var pObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                var proj = pObj.GetComponent<Projectile2D>();
                if (proj != null)
                {
                    proj.Initialize(thornDir, 9.8f, Mathf.RoundToInt(_controller.contactDamage * 0.8f), false, 0, 8f, false);
                    proj.SetVisual(acidSprite, Color.white, new Vector3(1.15f, 1.15f, 1f));
                    proj.SetTrail(new Color(0.55f, 1f, 0.28f, 0.45f), 0.1f);
                }
            }
        }
    }
}
