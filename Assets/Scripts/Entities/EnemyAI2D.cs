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
            if (_leapCooldown <= 0f && dist > 2.8f && dist < 5.2f && !_isWindingUp)
            {
                _isLeapWindup = true;
                _leapTimer = 0.28f;
                _controller.TelegraphAttack();
                return;
            }

            if (_isWindingUp)
            {
                // Khi vung đòn, vẫn giữ quán tính trượt nhẹ về phía trước để áp sát mục tiêu
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.025f);
                _meleeWindupTimer -= Time.deltaTime;
                if (_meleeWindupTimer <= 0f)
                {
                    _isWindingUp = false;
                    ExecuteMeleeAttackStrike(dir);
                }
                return;
            }

            // TẦM THEO ĐUỔI LỚN HƠN & ÁP SÁT LIÊN TỤC:
            // Tướng cận chiến truy đuổi người chơi quyết liệt và áp sát tì đè
            if (dist > 0.85f)
            {
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.056f);
            }
            else
            {
                // Khi đã vào sát (< 0.85m), duy trì áp lực va chạm liên tục
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.030f);
            }

            // TỐC ĐỘ ĐÁNH NHANH HƠN 10%: Cooldown giảm từ 1.35s xuống 1.20s, vung đòn nhanh hơn (0.19s)
            if (_actionCooldownTimer <= 0f && dist <= 2.2f)
            {
                _isWindingUp = true;
                _meleeWindupTimer = 0.19f; // Telegraph vung kiếm/cào nhanh hơn 10% (trước 0.22s)
                _actionCooldownTimer = 1.20f; // Hồi đòn đánh nhanh hơn 10% (trước 1.35s)
                _controller.TelegraphAttack();
            }
        }

        private void ExecuteMeleeAttackStrike(Vector2 dir)
        {
            if (_controller.Rb != null)
            {
                _controller.Rb.AddForce(dir * 3.5f, ForceMode2D.Impulse);
            }

            if (_playerTransform != null)
            {
                Vector2 toPlayer = (Vector2)_playerTransform.position - (Vector2)transform.position;
                if (toPlayer.magnitude <= 2.3f) // Tầm đánh chém trúng mở rộng (từ 1.7f lên 2.3f)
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

            // TẦM THEO ĐUỔI LỚN HƠN & BƯỚC TIẾN ÁP SÁT BẤT BẠI:
            // Tướng đỡ đòn liên tục tiến về phía người chơi, không bị dừng lại ở cự ly xa!
            if (dist > 1.2f)
            {
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.050f);
            }
            else
            {
                // Khi đã vào sát người chơi, duy trì húc tì đè liên tục
                _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.025f);
            }

            // KỸ NĂNG HÚC NHANH HƠN 10%: Cooldown giảm 10% (từ 2.8s xuống 2.5s), cự ly húc mở rộng lên 6.5f
            if (_actionCooldownTimer <= 0f && dist <= 6.5f)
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
            if (projectilePrefab == null)
            {
                projectilePrefab = Resources.Load<GameObject>("Prefabs/EnemyProjectile") ?? Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            }
            if (projectilePrefab == null) return;
            var projObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            var proj = projObj.GetComponent<Projectile2D>();
            if (proj != null)
            {
                Sprite enemyProjSprite = null;
                Color enemyProjTint = Color.white;
                Vector3 enemyProjScale = Vector3.one;
                float projSpeed = 8.5f; // Tăng tốc độ đường đạn quái từ xa (trước đây 5.0f)

                switch (_controller.enemyType)
                {
                    case EnemyType.DART_BEETLE:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_acid_dart");
                        enemyProjTint = new Color(0.85f, 1f, 0.45f);
                        enemyProjScale = new Vector3(1.1f, 1.1f, 1f);
                        projSpeed = 10.5f; // Bọ bắn gai axit cực nhanh (trước đây 6.8f)
                        break;
                    case EnemyType.ARCHER:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_enemy");
                        enemyProjTint = new Color(1f, 0.9f, 0.7f);
                        enemyProjScale = new Vector3(1.2f, 1.2f, 1f);
                        projSpeed = 11.2f; // Cung thủ xương bắn tên thần tốc
                        break;
                    case EnemyType.BONE_MAGE:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_dark_skull");
                        enemyProjTint = new Color(0.95f, 0.7f, 1f);
                        enemyProjScale = new Vector3(1.25f, 1.25f, 1f);
                        projSpeed = 9.2f; // Đầu lâu ma thuật hắc ám (trước đây 5.2f)
                        break;
                    case EnemyType.WISP:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_spirit_flame");
                        enemyProjTint = new Color(0.4f, 1f, 0.9f);
                        enemyProjScale = new Vector3(1.0f, 1.0f, 1f);
                        projSpeed = 8.5f; // Linh hồn lửa ma trơi (trước đây 4.8f)
                        break;
                    case EnemyType.VOID_CULTIST:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_magic");
                        enemyProjTint = new Color(0.7f, 0.3f, 1f);
                        enemyProjScale = new Vector3(1.2f, 1.2f, 1f);
                        projSpeed = 9.5f;
                        break;
                    case EnemyType.SHAMAN:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_pulse");
                        enemyProjTint = new Color(1f, 0.5f, 0.2f);
                        enemyProjScale = new Vector3(1.1f, 1.1f, 1f);
                        projSpeed = 8.8f;
                        break;
                    case EnemyType.JUNGLE_TRIBESMAN:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_enemy");
                        enemyProjTint = new Color(0.65f, 0.95f, 0.4f); // Ngọn giáo tre rừng
                        enemyProjScale = new Vector3(1.25f, 1.25f, 1f);
                        projSpeed = 11.5f;
                        break;
                    case EnemyType.TOXIC_LIZARD:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_pulse");
                        enemyProjTint = new Color(0.2f, 0.95f, 0.25f); // Gai độc kỳ giông
                        enemyProjScale = new Vector3(1.15f, 1.15f, 1f);
                        projSpeed = 9.2f;
                        break;
                    case EnemyType.POISON_PUFFERFISH:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_pulse");
                        enemyProjTint = new Color(0.25f, 0.9f, 0.8f); // Gai độc cá nóc biển
                        enemyProjScale = new Vector3(1.1f, 1.1f, 1f);
                        projSpeed = 9.8f;
                        break;
                    case EnemyType.SNOW_APE:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_magic");
                        enemyProjTint = new Color(0.7f, 0.92f, 1.0f); // Cầu tuyết băng giá
                        enemyProjScale = new Vector3(1.3f, 1.3f, 1f);
                        projSpeed = 9.0f;
                        break;
                    case EnemyType.SHADOW_SPECTER:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_spirit_flame");
                        enemyProjTint = new Color(0.75f, 0.35f, 0.95f); // Khói u linh Halloween
                        enemyProjScale = new Vector3(1.2f, 1.2f, 1f);
                        projSpeed = 8.8f;
                        break;
                    case EnemyType.HELL_IMP:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_spirit_flame");
                        enemyProjTint = new Color(1.0f, 0.45f, 0.1f); // Hỏa cầu quỷ lửa địa ngục
                        enemyProjScale = new Vector3(1.25f, 1.25f, 1f);
                        projSpeed = 10.8f;
                        break;
                    default:
                        enemyProjSprite = Resources.Load<Sprite>("Sprites/projectile_enemy");
                        projSpeed = 8.5f;
                        break;
                }

                proj.Initialize(dir, projSpeed, _controller.contactDamage, false, 0, 10f, false);
                proj.lifetime = 1.35f; // Giới hạn tầm bay đạn quái, không bay xuyên qua toàn bộ map
                proj.SetVisual(enemyProjSprite, enemyProjTint, enemyProjScale);
            }
        }

        private void SummonMinions()
        {
            if (summonPrefab == null)
            {
                summonPrefab = Resources.Load<GameObject>("Prefabs/Enemy_Crawler");
            }
            if (summonPrefab == null) return;
            for (int i = 0; i < 2; i++)
            {
                Vector3 spawnOffset = new Vector3(Random.Range(-1.2f, 1.2f), Random.Range(-1.2f, 1.2f), 0);
                var mobObj = Instantiate(summonPrefab, transform.position + spawnOffset, Quaternion.identity);
                var mob = mobObj.GetComponent<EnemyController2D>();
                if (mob != null)
                {
                    int carriage = Dungeon.CarriageManager.Instance != null ? Dungeon.CarriageManager.Instance.currentCarriage : 1;
                    int wave = Dungeon.CarriageManager.Instance != null ? Dungeon.CarriageManager.Instance.currentWave : 1;
                    var scaledStats = Data.Database.EnemyDatabase.GetScaledStats(EnemyType.CRAWLER, carriage, wave);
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

            // 3. Boss Active Movement (Pursue player or reposition)
            bool isMeleeOrTankBoss = _controller.enemyRole == EnemyRole.MELEE_DPS || _controller.enemyRole == EnemyRole.TANK_SHIELD;
            if (isMeleeOrTankBoss)
            {
                // Tướng cận chiến / đỡ đòn Boss áp sát người chơi quyết liệt
                if (dist > 1.35f)
                {
                    _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.055f);
                }
                else
                {
                    _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.025f);
                }
            }
            else
            {
                // Boss đánh xa / triệu hồi giữ khoảng cách
                if (dist > 5.0f)
                {
                    _controller.Rb.velocity = dir * (_controller.moveSpeed * 0.048f);
                }
                else if (dist < 2.2f)
                {
                    _controller.Rb.velocity = -dir * (_controller.moveSpeed * 0.035f);
                }
                else
                {
                    _controller.Rb.velocity = Vector2.zero;
                }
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
            switch (skillIndex)
            {
                case 0:
                    // Skill 1: Cú Húc Càn Quét (Titan Charge)
                    _isBossCharging = true;
                    _bossChargeDir = dir;
                    _bossChargeTimer = 0.7f;
                    _controller.TelegraphAttack();
                    break;

                case 1:
                    // Skill 2: Bão Đạn Hư Vô 360 Độ (Spiral Void Barrage - nhanh hơn 10%)
                    CastSpiralVoidBarrage();
                    _bossSkillCooldown = 2.15f;
                    break;

                case 2:
                    // Skill 3: Tia Pháo Năng Lượng Thần Tốc (Piercing Beam Blast - nhanh hơn 10%)
                    CastPiercingBeamBlast(dir);
                    _bossSkillCooldown = 1.95f;
                    break;

                case 3:
                    // Skill 4: Triệu Hồi Đàn Hộ Vệ & Nổ Gai Axit (Summon Minions & Toxic Acid Nova - nhanh hơn 10%)
                    SummonMinions();
                    CastAcidThornNova(dir);
                    _bossSkillCooldown = 2.50f;
                    break;

                case 4:
                    // Skill 5 (nổi giận): Song Vòng Bão Đạn + Dậm Chấn Động
                    CastSpiralVoidBarrage(14, 0f);
                    StartCoroutine(DelayedSpiral());
                    TriggerShockwaveStomp();
                    _bossSkillCooldown = 2.4f;
                    break;
            }
        }

        private void TriggerShockwaveStomp()
        {
            if (projectilePrefab == null)
            {
                projectilePrefab = Resources.Load<GameObject>("Prefabs/EnemyProjectile") ?? Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            }
            if (projectilePrefab == null) return;

            var pulseSprite = Resources.Load<Sprite>("Sprites/projectile_pulse") ?? Resources.Load<Sprite>("Sprites/projectile_slash");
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
                    proj.SetVisual(pulseSprite, new Color(1f, 0.6f, 0.1f), new Vector3(1.3f, 1.3f, 1f));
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

            var skullSprite = Resources.Load<Sprite>("Sprites/projectile_dark_skull");
            for (int i = 0; i < count; i++)
            {
                float ang = (i * (360f / count) + offsetDeg) * Mathf.Deg2Rad;
                Vector2 fireDir = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang));
                var pObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                var proj = pObj.GetComponent<Projectile2D>();
                if (proj != null)
                {
                    proj.Initialize(fireDir, 8.0f, Mathf.RoundToInt(_controller.contactDamage * 0.85f), false, 0, 10f, false);
                    proj.SetVisual(skullSprite, new Color(0.9f, 0.4f, 1f), new Vector3(1.2f, 1.2f, 1f));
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

            var magicSprite = Resources.Load<Sprite>("Sprites/projectile_magic");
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
                    proj.SetVisual(magicSprite, new Color(0.3f, 0.95f, 1f), new Vector3(1.35f, 1.35f, 1f));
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

            var acidSprite = Resources.Load<Sprite>("Sprites/projectile_acid_dart");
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
                    proj.SetVisual(acidSprite, new Color(0.8f, 1f, 0.4f), new Vector3(1.15f, 1.15f, 1f));
                }
            }
        }
    }
}
