using UnityEngine;
using InfiniteDungeon.Combat;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Systems;
using InfiniteDungeon.UI;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.Entities
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public class PlayerController2D : MonoBehaviour
    {
        public static PlayerController2D Instance { get; private set; }

        public GameObject projectilePrefab;
        public GameObject slashEffectPrefab;
        public GameObject petPrefab;

        private Rigidbody2D _rb;
        private SpriteRenderer _spriteRenderer;
        private RunState _runState;
        private Vector2 _moveInput;
        private float _lastAttackTime = 0f;
        private bool _isInvulnerable = false;

        // Gear Skill Cooldown Timers
        private float _cdSkill1 = 0f;
        private float _cdSkill2 = 0f;
        private float _cdSkill3 = 0f;
        private float _cdSkill4 = 0f;
        private float _cdWeaponSkill = 0f;

        // Themed Upgrade States & Timers (Archero, Dead Cells, Soul Knight, Minecraft)
        private float _invincibleStarTimer = 0f;
        private float _vengeanceTimer = 0f;
        private int _comboHits = 0;
        private float _comboTimer = 0f;
        private int _swirlingCounter = 0;
        private bool _hasPaladinStatueShield = false;

        // Pet Companion instances in scene
        private PetCompanion2D[] _activePets = new PetCompanion2D[GameConstants.MAX_EQUIPPED_PETS];
        private float _playerFlinchTimer = 0f;
        private float _attackThrustTimer = 0f;

        // 3-Stage Frame-by-Frame Spritesheet (Row 1: Idle, Row 2: Run, Row 3: Attack)
        private Sprite[] _idleSprites = new Sprite[4];
        private Sprite[] _runSprites = new Sprite[4];
        private Sprite[] _attackSprites = new Sprite[4];
        private float _animTimer = 0f;
        private bool _hasSlicedSprites = false;
        private Animator _animator;

        public bool IsAlive => _runState != null && _runState.playerStats.currentHp > 0;
        public RunState Run => _runState;
        public Sprite[] IdleSprites => _idleSprites;

        private void Awake()
        {
            Instance = this;
            _rb = GetComponent<Rigidbody2D>();
            _spriteRenderer = GetComponent<SpriteRenderer>();
            if (_rb != null) _rb.gravityScale = 0f;
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = Color.white;
                _spriteRenderer.sortingOrder = 5;
            }
            _runState = new RunState();
            InitializeAnimationFrames();
            EnsureCombatPaperDoll();
        }

        private void Start()
        {
            if (_runState != null)
            {
                _runState.OnEquipmentChanged -= UpdateCombatPaperDoll;
                _runState.OnEquipmentChanged += UpdateCombatPaperDoll;
            }
            UpdatePetCompanions();
            UpdateCombatPaperDoll();
        }

        private void OnDestroy()
        {
            if (_runState != null)
            {
                _runState.OnEquipmentChanged -= UpdateCombatPaperDoll;
            }
        }

        private void Update()
        {
            if (!IsAlive)
            {
                if (_rb != null) _rb.velocity = Vector2.zero;
                return;
            }

            // Inventory toggle (B, I, Tab) can be used to open or close inventory
            if (Input.GetKeyDown(KeyCode.B) || Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.Tab))
            {
                InventoryUI.Instance?.ToggleInventory();
            }

            // Do not process input, movement, skills or attacks when game is paused (menus, modals, inventory)
            if (Time.timeScale <= 0f)
            {
                _moveInput = Vector2.zero;
                if (_rb != null) _rb.velocity = Vector2.zero;
                return;
            }

            // Input handling
            _moveInput.x = Input.GetAxisRaw("Horizontal");
            _moveInput.y = Input.GetAxisRaw("Vertical");
            if (_moveInput.sqrMagnitude > 1f)
            {
                _moveInput.Normalize();
            }

            // Hotkeys 1-4: Gear Active Skills
            UpdateSkillCooldowns();
            UpdateThemedUpgrades();
            UpdateArmorRegen();
            if (Input.GetKeyDown(KeyCode.Alpha1)) TriggerGearSkill(EquipmentSlot.HEAD, 1, ref _cdSkill1);
            if (Input.GetKeyDown(KeyCode.Alpha2)) TriggerGearSkill(EquipmentSlot.CHEST, 2, ref _cdSkill2);
            if (Input.GetKeyDown(KeyCode.Alpha3)) TriggerGearSkill(EquipmentSlot.BOOTS, 3, ref _cdSkill3);
            if (Input.GetKeyDown(KeyCode.Alpha4)) TriggerGearSkill(EquipmentSlot.ACCESSORY, 4, ref _cdSkill4);

            // Manual Left-Click Attack (only when not clicking on UI)
            if (Input.GetMouseButtonDown(0))
            {
                if (UnityEngine.EventSystems.EventSystem.current == null || !UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject())
                {
                    var mainCam = Camera.main;
                    if (mainCam != null)
                    {
                        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
                        Vector2 aimDir = ((Vector2)mouseWorld - (Vector2)transform.position).normalized;
                        PerformAttack(aimDir);
                    }
                }
            }

            // Manual Right-Click Legendary Weapon Skill
            if (Input.GetMouseButtonDown(1))
            {
                TriggerWeaponSkill();
            }

            // Auto-attack when stationary
            if (_moveInput.sqrMagnitude < 0.01f)
            {
                HandleAutoAttack();
            }

            // Dynamic Sprite Flip & Bounce (Soul Knight / Archero style)
            if (_spriteRenderer != null)
            {
                if (Mathf.Abs(_moveInput.x) > 0.05f)
                {
                    _spriteRenderer.flipX = _moveInput.x < 0f;
                }
                else
                {
                    var mainCam = Camera.main;
                    if (mainCam != null)
                    {
                        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
                        if (Mathf.Abs(mouseWorld.x - transform.position.x) > 0.3f)
                        {
                            _spriteRenderer.flipX = mouseWorld.x < transform.position.x;
                        }
                    }
                }

                bool facingLeft = _spriteRenderer.flipX;
                if (_headVisualSr != null) _headVisualSr.flipX = facingLeft;
                if (_chestVisualSr != null) _chestVisualSr.flipX = facingLeft;
                if (_bootsVisualSr != null) _bootsVisualSr.flipX = facingLeft;

                // Procedural weapon thrust & swing feedback
                float thrust = 0f;
                if (_attackThrustTimer > 0f)
                {
                    _attackThrustTimer -= Time.deltaTime;
                    thrust = Mathf.Sin((_attackThrustTimer / 0.14f) * Mathf.PI) * 0.22f;
                }

                if (_weaponVisualTransform != null)
                {
                    float weaponX = facingLeft ? (-0.42f - thrust) : (0.42f + thrust);
                    _weaponVisualTransform.localPosition = new Vector3(weaponX, -0.05f + thrust * 0.5f, 0);
                    _weaponVisualTransform.localRotation = Quaternion.Euler(0, 0, facingLeft ? (thrust * 40f) : (-thrust * 40f));
                    if (_weaponVisualSr != null) _weaponVisualSr.flipX = facingLeft;
                }

                // 3-Stage Character Sprite Animation (Row 1: Idle, Row 2: Run, Row 3: Attack)
                bool isMoving = _moveInput.sqrMagnitude > 0.01f;
                bool isAttacking = _attackThrustTimer > 0f;

                // Đồng bộ sang Unity Animator nếu có
                if (_animator != null)
                {
                    _animator.SetBool("isMoving", isMoving);
                    if (isAttacking) _animator.SetTrigger("attack");
                }

                // Frame-by-frame Sprite Animation từ Spritesheet 12 frame
                if (_hasSlicedSprites && _spriteRenderer != null)
                {
                    if (isAttacking)
                    {
                        // Giai đoạn 3 (Row 3): Tấn công (Attack) - 4 frames
                        float progress = 1f - Mathf.Clamp01(_attackThrustTimer / 0.14f);
                        int frame = Mathf.Clamp(Mathf.FloorToInt(progress * 4f), 0, 3);
                        if (_attackSprites[frame] != null) _spriteRenderer.sprite = _attackSprites[frame];
                    }
                    else if (isMoving)
                    {
                        // Giai đoạn 2 (Row 2): Di chuyển (Run / Walk) - 4 frames
                        _animTimer += Time.deltaTime * 9f;
                        int frame = ((int)_animTimer) % 4;
                        if (_runSprites[frame] != null) _spriteRenderer.sprite = _runSprites[frame];
                    }
                    else
                    {
                        // Giai đoạn 1 (Row 1): Đứng yên không có quái / nghỉ (Idle Breathing) - 4 frames
                        _animTimer += Time.deltaTime * 4.5f;
                        int frame = ((int)_animTimer) % 4;
                        if (_idleSprites[frame] != null) _spriteRenderer.sprite = _idleSprites[frame];
                    }
                }

                // Tilt & Flinch feedback
                if (_playerFlinchTimer > 0f)
                {
                    _playerFlinchTimer -= Time.deltaTime;
                    float flinch = Mathf.Sin(_playerFlinchTimer * 30f) * 8f;
                    transform.localRotation = Quaternion.Euler(0, 0, flinch);
                    transform.localScale = new Vector3(1.1f, 0.9f, 1f);
                }
                else if (isMoving)
                {
                    float tilt = Mathf.Sin(Time.time * 16f) * (facingLeft ? 3.5f : -3.5f);
                    transform.localRotation = Quaternion.Euler(0, 0, tilt);
                    transform.localScale = Vector3.one;
                }
                else
                {
                    transform.localRotation = Quaternion.identity;
                    transform.localScale = Vector3.one;
                }
            }
        }

        private void FixedUpdate()
        {
            if (!IsAlive || Time.timeScale <= 0f)
            {
                if (_rb != null) _rb.velocity = Vector2.zero;
                return;
            }

            if (_rb != null && _runState != null)
            {
                _rb.velocity = _moveInput * (_runState.playerStats.speed * 0.05f);
            }
        }

        private void UpdateSkillCooldowns()
        {
            float dt = Time.deltaTime;
            _cdSkill1 = Mathf.Max(0f, _cdSkill1 - dt);
            _cdSkill2 = Mathf.Max(0f, _cdSkill2 - dt);
            _cdSkill3 = Mathf.Max(0f, _cdSkill3 - dt);
            _cdSkill4 = Mathf.Max(0f, _cdSkill4 - dt);
            _cdWeaponSkill = Mathf.Max(0f, _cdWeaponSkill - dt);
        }

        private bool IsMeleeWeapon(WeaponKind kind)
        {
            return kind == WeaponKind.SWORD || kind == WeaponKind.AXE ||
                   kind == WeaponKind.DAGGER || kind == WeaponKind.SPEAR ||
                   kind == WeaponKind.MACE || kind == WeaponKind.SCYTHE ||
                   kind == WeaponKind.HAMMER;
        }

        private void PerformAttack(Vector2 dir)
        {
            if (_runState == null) return;
            float cooldownMs = _runState.weaponStats.cooldown;
            if (cooldownMs <= 0f) cooldownMs = 400f;
            float effectiveCooldown = (cooldownMs / Mathf.Max(0.1f, _runState.playerStats.attackSpeed)) / 1000f;
            if (Time.time - _lastAttackTime < effectiveCooldown) return;
            _lastAttackTime = Time.time;
            _attackThrustTimer = 0.14f;

            var dmgResult = DamageCalculator.CalculatePlayerAttackDamage(_runState.weaponStats, _runState.playerStats);

            if (_runState.equippedWeapon == null || IsMeleeWeapon(_runState.equippedWeapon.kind))
            {
                ExecuteMeleeSlash(dir, dmgResult);
            }
            else
            {
                ExecuteRangedAttack(dir, dmgResult);
            }

            // Life steal check
            if (dmgResult.lifeStealAmount > 0)
            {
                _runState.Heal(dmgResult.lifeStealAmount);
            }

            // Weapon durability degradation
            _runState.UseWeaponDurability();
        }

        private void ExecuteMeleeSlash(Vector2 dir, DamageResult dmgResult)
        {
            float reach = 2.8f;
            float halfArc = 60f; // 120-degree frontal cone
            Vector2 playerPos = transform.position;

            SpawnSlashEffect(playerPos, dir, reach);
            AudioManager.Instance?.PlayAttackSlash();

            // [SOUL KNIGHT]: Kiếm Khí Phản Đạn (Phản xạ đạn của quái ngược trở lại)
            if (_runState != null && _runState.HasUpgrade("sk_reflect_melee"))
            {
                var projectiles = FindObjectsOfType<Combat.Projectile2D>();
                foreach (var proj in projectiles)
                {
                    if (proj == null || proj.isPlayerProjectile) continue;
                    Vector2 toProj = (Vector2)proj.transform.position - playerPos;
                    if (toProj.magnitude <= reach)
                    {
                        float angle = Vector2.Angle(dir, toProj.normalized);
                        if (angle <= halfArc)
                        {
                            proj.isPlayerProjectile = true;
                            proj.damage = dmgResult.finalDamage;
                            var prb = proj.GetComponent<Rigidbody2D>();
                            if (prb != null) prb.velocity = -prb.velocity * 1.3f;
                            FloatingTextManager2D.Instance?.SpawnFloatingText(proj.transform.position, "PHẢN ĐẠN (SOUL KNIGHT)!", Color.cyan);
                        }
                    }
                }
            }

            // [MINECRAFT DUNGEONS]: Lốc Xoáy Kiếm Khí (Swirling mỗi đòn thứ 3)
            if (_runState != null && _runState.HasUpgrade("mc_swirling"))
            {
                _swirlingCounter++;
                if (_swirlingCounter >= 3)
                {
                    _swirlingCounter = 0;
                    TriggerSwirlingAttack((int)(dmgResult.finalDamage * 1.4f));
                }
            }

            // [MINECRAFT DUNGEONS]: Thánh Quang Tỏa Rạng (Radiance hồi máu và giáng đòn)
            if (_runState != null && _runState.HasUpgrade("mc_radiance") && Random.value < 0.20f)
            {
                TriggerRadianceHolyCircle();
            }

            // [DEAD CELLS]: Liên Hoàn Trảm Vũ (Combo)
            if (_runState != null && _runState.HasUpgrade("dc_combo"))
            {
                _comboHits = Mathf.Min(5, _comboHits + 1);
                _comboTimer = 2.5f;
            }

            var enemies = FindObjectsOfType<EnemyController2D>();
            foreach (var enemy in enemies)
            {
                if (enemy == null || !enemy.IsAlive) continue;
                Vector2 toEnemy = (Vector2)enemy.transform.position - playerPos;
                if (toEnemy.magnitude <= reach)
                {
                    float angle = Vector2.Angle(dir, toEnemy.normalized);
                    if (angle <= halfArc)
                    {
                        int slashDmg = dmgResult.finalDamage;
                        // [DEAD CELLS]: Áp Sát Trảm Sát (Point Blank bonus cự ly gần)
                        if (_runState != null && _runState.HasUpgrade("dc_point_blank") && toEnemy.magnitude <= 2.2f)
                        {
                            slashDmg = (int)(slashDmg * 1.25f);
                        }
                        // [DEAD CELLS]: Combo bonus damage
                        if (_comboHits > 0)
                        {
                            slashDmg = (int)(slashDmg * (1f + _comboHits * 0.12f));
                        }

                        enemy.TakeDamage(slashDmg, dmgResult.isCrit, playerPos, _runState.weaponStats.knockback);

                        // [ARCHERO / SOUL KNIGHT Status Effects]
                        if (_runState != null && _runState.HasUpgrade("archero_blaze"))
                            enemy.ApplyStatusEffect(Core.StatusEffectType.BURN, 3.0f, 5f);
                        if (_runState != null && _runState.HasUpgrade("archero_frost"))
                            enemy.ApplyStatusEffect(Core.StatusEffectType.FREEZE, 2.5f, 0.5f);
                        if (_runState != null && _runState.HasUpgrade("sk_elemental_crit") && dmgResult.isCrit)
                        {
                            enemy.ApplyStatusEffect(Core.StatusEffectType.BURN, 3.0f, 5f);
                            enemy.ApplyStatusEffect(Core.StatusEffectType.POISON, 3.0f, 4f);
                        }

                        // [MINECRAFT DUNGEONS]: Trọng Lực Vực Thẳm (Gravity vortex)
                        if (_runState != null && _runState.HasUpgrade("mc_gravity") && Random.value < 0.25f)
                        {
                            TriggerGravityVortex(enemy.transform.position);
                        }
                    }
                }
            }

            // Damage nearby destructible obstacles
            var obstacles = FindObjectsOfType<InfiniteDungeon.Dungeon.DestructibleObstacle2D>();
            foreach (var obs in obstacles)
            {
                if (obs == null) continue;
                Vector2 toObs = (Vector2)obs.transform.position - playerPos;
                if (toObs.magnitude <= reach)
                {
                    float angle = Vector2.Angle(dir, toObs.normalized);
                    if (angle <= halfArc)
                    {
                        obs.TakeDamage(dmgResult.finalDamage, playerPos);
                    }
                }
            }
        }

        private void SpawnSlashEffect(Vector2 center, Vector2 dir, float reach)
        {
            float baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            // 1. Crescent Slash Sprite
            var slashSprite = Resources.Load<Sprite>("Sprites/projectile_slash");
            if (slashSprite != null)
            {
                var iconGo = new GameObject("SlashArcSprite");
                iconGo.transform.position = (Vector3)center + (Vector3)dir * (reach * 0.7f);
                iconGo.transform.rotation = Quaternion.Euler(0, 0, baseAngle);
                iconGo.transform.localScale = Vector3.one * (reach * 0.9f);
                var sr = iconGo.AddComponent<SpriteRenderer>();
                sr.sprite = slashSprite;
                sr.color = new Color(1f, 1f, 1f, 0.9f);
                sr.sortingOrder = 6;
                Destroy(iconGo, 0.15f);
            }

            // 2. Trailing Light Arc
            var slashGo = new GameObject("MeleeSlashEffect");
            slashGo.transform.position = center;
            var lr = slashGo.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.startWidth = 0.35f;
            lr.endWidth = 0.05f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = new Color(0.95f, 0.98f, 1f, 0.9f);
            lr.endColor = new Color(0.3f, 0.7f, 1f, 0.0f);
            lr.positionCount = 13;

            float startAngle = (baseAngle - 55f) * Mathf.Deg2Rad;
            float endAngle = (baseAngle + 55f) * Mathf.Deg2Rad;

            for (int i = 0; i < 13; i++)
            {
                float t = i / 12f;
                float a = Mathf.Lerp(startAngle, endAngle, t);
                Vector3 p = (Vector3)center + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * reach;
                lr.SetPosition(i, p);
            }

            Destroy(slashGo, 0.15f);
        }

        private void ExecuteRangedAttack(Vector2 dir, DamageResult dmgResult)
        {
            if (projectilePrefab == null) projectilePrefab = Resources.Load<GameObject>("Prefabs/PlayerProjectile");
            if (projectilePrefab == null) return;

            AudioManager.Instance?.PlayAttackRanged();

            var kind = _runState.equippedWeapon != null ? _runState.equippedWeapon.kind : WeaponKind.BOW;

            float projSpeed = 10f;
            float projScale = 1.0f;
            Color projColor = Color.white;
            Sprite projSprite = null;

            switch (kind)
            {
                case WeaponKind.BOW:
                case WeaponKind.CROSSBOW:
                    projSpeed = kind == WeaponKind.CROSSBOW ? 16.0f : 14.0f;
                    projScale = 0.9f;
                    projColor = Color.white;
                    projSprite = Resources.Load<Sprite>("Sprites/projectile_arrow");
                    break;
                case WeaponKind.WAND:
                    projSpeed = 6.2f;
                    projScale = 1.35f;
                    projColor = new Color(0.35f, 0.95f, 1f);
                    projSprite = Resources.Load<Sprite>("Sprites/projectile_magic");
                    break;
                case WeaponKind.STAFF:
                    projSpeed = 7.5f;
                    projScale = 1.25f;
                    projColor = new Color(0.85f, 0.4f, 1f);
                    projSprite = Resources.Load<Sprite>("Sprites/projectile_magic");
                    break;
                default:
                    projSprite = Resources.Load<Sprite>("Sprites/projectile_pulse");
                    break;
            }

            int count = _runState.playerStats.projectileCount;
            float spreadAngle = 15f;
            float baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

            for (int i = 0; i < count; i++)
            {
                float angleOffset = (count == 1) ? 0f : (-spreadAngle * (count - 1) * 0.5f + i * spreadAngle);
                float finalAngle = (baseAngle + angleOffset) * Mathf.Deg2Rad;
                Vector2 fireDir = new Vector2(Mathf.Cos(finalAngle), Mathf.Sin(finalAngle));

                var projObj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);
                var proj = projObj.GetComponent<Projectile2D>();
                if (proj != null)
                {
                    int rangedDmg = dmgResult.finalDamage;
                    if (_comboHits > 0) rangedDmg = (int)(rangedDmg * (1f + _comboHits * 0.12f));

                    proj.Initialize(fireDir, projSpeed, rangedDmg, dmgResult.isCrit,
                        _runState.playerStats.piercingCount + _runState.weaponStats.piercingCount,
                        _runState.weaponStats.knockback, true);
                    proj.SetVisual(projSprite, projColor, new Vector3(projScale, projScale, 1f));

                    if (_runState != null)
                    {
                        proj.ricochetLeft = _runState.HasUpgrade("archero_ricochet") ? 2 : 0;
                        proj.bounceCount = _runState.HasUpgrade("sk_bounce_bullets") ? 1 : 0;
                        proj.applyBlaze = _runState.HasUpgrade("archero_blaze");
                        proj.applyFrost = _runState.HasUpgrade("archero_frost");
                        proj.applyElementalCrit = _runState.HasUpgrade("sk_elemental_crit");
                        proj.chainReaction = _runState.HasUpgrade("mc_chain_reaction");
                    }
                }
            }
        }

        private void HandleAutoAttack()
        {
            if (_runState == null) return;
            float cooldownMs = _runState.weaponStats.cooldown;
            if (cooldownMs <= 0f) cooldownMs = 400f;
            float effectiveCooldown = (cooldownMs / Mathf.Max(0.1f, _runState.playerStats.attackSpeed)) / 1000f;
            if (Time.time - _lastAttackTime < effectiveCooldown) return;

            bool isMelee = _runState.equippedWeapon == null || IsMeleeWeapon(_runState.equippedWeapon.kind);
            float minDist = isMelee ? 3.2f : Mathf.Max(6f, _runState.weaponStats.range * 0.1f);
            EnemyController2D nearest = null;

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
                var enemies = FindObjectsOfType<EnemyController2D>();
                foreach (var e in enemies)
                {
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
                Vector2 aimDir = ((Vector2)nearest.transform.position - (Vector2)transform.position).normalized;
                PerformAttack(aimDir);
            }
        }

        private void TriggerGearSkill(EquipmentSlot slot, int keyNum, ref float cdTimer)
        {
            if (!_runState.equippedGear.TryGetValue(slot, out var gear) || gear == null) return;
            if (gear.rarity != Rarity.LEGENDARY || gear.activeSkill == null) return;

            if (cdTimer > 0f) return;

            float cdr = _runState.HasUpgrade("sk_cdr") ? 0.65f : 1.0f;
            cdTimer = (gear.activeSkill.cooldown / 1000f) * cdr;

            // [SOUL KNIGHT]: Thánh Tượng Paladin Hộ Thể khi kích hoạt kỹ năng
            if (_runState != null && _runState.HasUpgrade("sk_statue_buff"))
            {
                _hasPaladinStatueShield = true;
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "THÁNH TƯỢNG HỘ MỆNH!", Color.cyan);
            }

            // Execute specific skill
            switch (gear.activeSkill.id)
            {
                case "demon_frenzy":
                    _runState.playerStats.damage *= 1.8f;
                    _runState.playerStats.speed += 20f; // Buff tốc chạy giảm 50% hiệu lực (trước đây +40f)
                    Invoke(nameof(RecalculateStatsDelayed), 6.0f);
                    break;
                case "aegis_shield":
                    _isInvulnerable = true;
                    Invoke(nameof(EndInvulnerability), 3.5f);
                    break;
                case "volcanic_dash":
                    _rb.MovePosition((Vector2)transform.position + _moveInput * 2.5f);
                    break;
                case "blood_rush":
                    _runState.playerStats.attackSpeed *= 1.5f;
                    _runState.playerStats.lifeSteal += 0.25f;
                    Invoke(nameof(RecalculateStatsDelayed), 5.0f);
                    break;
            }
        }

        private void TriggerWeaponSkill()
        {
            var w = _runState.equippedWeapon;
            if (w == null || w.rarity != Rarity.LEGENDARY || w.activeSkill == null) return;

            if (_cdWeaponSkill > 0f) return;

            float cdr = _runState.HasUpgrade("sk_cdr") ? 0.65f : 1.0f;
            _cdWeaponSkill = (w.activeSkill.cooldown / 1000f) * cdr;

            // [SOUL KNIGHT]: Thánh Tượng Paladin Hộ Thể khi kích hoạt kỹ năng
            if (_runState != null && _runState.HasUpgrade("sk_statue_buff"))
            {
                _hasPaladinStatueShield = true;
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "THÁNH TƯỢNG HỘ MỆNH!", Color.cyan);
            }

            // Thông báo kích hoạt Tuyệt kỹ Vũ Khí Huyền Thoại
            HUDManager.Instance?.ShowWaveBanner($"TUYỆT KỸ HUYỀN THOẠI: {w.activeSkill.name.ToUpper()}!");

            float radius = Mathf.Max(3.8f, w.activeSkill.radius * 0.05f);
            Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);

            switch (w.activeSkill.id)
            {
                case "radiant_burst": // Chùy Thái Dương Rạng Đông
                    _runState.Heal(30);
                    FloatingTextManager2D.Instance?.SpawnDamageText(transform.position, 30, true);
                    foreach (var col in colliders)
                    {
                        var mob = col.GetComponent<EnemyController2D>();
                        if (mob != null && mob.IsAlive) mob.TakeDamage((int)(w.stats.damage * 2.8f), true, transform.position, 75f);
                    }
                    break;
                case "soul_harvest": // Lưỡi Hái Thần Chết
                case "reapers_harvest": // Grim Scythe
                    foreach (var col in colliders)
                    {
                        var mob = col.GetComponent<EnemyController2D>();
                        if (mob != null && mob.IsAlive)
                        {
                            if (!mob.isBoss && mob.currentHp <= mob.maxHp * 0.35f)
                            {
                                mob.TakeDamage(9999, true, transform.position, 120f);
                                FloatingTextManager2D.Instance?.SpawnDamageText(mob.transform.position, 9999, true);
                            }
                            else
                            {
                                mob.TakeDamage((int)(w.stats.damage * 3.5f), true, transform.position, 85f);
                            }
                        }
                    }
                    break;
                case "whirlwind_ruin": // Rìu Nguyền Rủa Hắc Ám
                case "cataclysm_cleave": // Đại Cự Kiếm Tử Thần
                case "blade_storm": // Iron Sword
                    foreach (var col in colliders)
                    {
                        var mob = col.GetComponent<EnemyController2D>();
                        if (mob != null && mob.IsAlive) mob.TakeDamage((int)(w.stats.damage * 4.2f), true, transform.position, 110f);
                    }
                    break;
                case "thunder_surge": // Roi Lôi Đình Vực Thẳm
                case "chain_lightning": // Crystal Staff
                    foreach (var col in colliders)
                    {
                        var mob = col.GetComponent<EnemyController2D>();
                        if (mob != null && mob.IsAlive)
                        {
                            mob.TakeDamage((int)(w.stats.damage * 3.2f), true, transform.position, 60f);
                            mob.ApplyStatusEffect(StatusEffectType.STUN, 1.8f, 1f);
                        }
                    }
                    break;
                case "bloodthirsty_flurry": // Saw Blade
                    _runState.playerStats.attackSpeed *= 2.0f;
                    Invoke(nameof(RecalculateStatsDelayed), 4.0f);
                    break;
                default:
                    foreach (var col in colliders)
                    {
                        var mob = col.GetComponent<EnemyController2D>();
                        if (mob != null && mob.IsAlive)
                        {
                            mob.TakeDamage((int)(w.stats.damage * 3.2f), true, transform.position, 70f);
                        }
                    }
                    break;
            }
        }

        private void RecalculateStatsDelayed() => _runState?.RecalculateStats();
        private void EndInvulnerability() => _isInvulnerable = false;

        private void UpdateThemedUpgrades()
        {
            if (_runState == null) return;

            // [ARCHERO]: Ngôi Sao Hộ Mệnh (Invincible Star - mỗi 12s bất tử 2.5s)
            if (_runState.HasUpgrade("archero_invincible_star"))
            {
                _invincibleStarTimer += Time.deltaTime;
                if (_invincibleStarTimer >= 12.0f)
                {
                    _invincibleStarTimer = 0f;
                    _isInvulnerable = true;
                    FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "BẤT TỬ (ARCHERO)!", Color.yellow);
                    CancelInvoke(nameof(EndInvulnerability));
                    Invoke(nameof(EndInvulnerability), 2.5f);
                }
            }

            // [DEAD CELLS]: Phục Thù Bạo Liệt (Vengeance duration countdown)
            if (_vengeanceTimer > 0f)
            {
                _vengeanceTimer -= Time.deltaTime;
            }

            // [DEAD CELLS]: Liên Hoàn Trảm Vũ (Combo duration countdown)
            if (_comboTimer > 0f)
            {
                _comboTimer -= Time.deltaTime;
                if (_comboTimer <= 0f)
                {
                    _comboHits = 0;
                }
            }
        }

        private float _armorRegenTimer = 0f;

        private void UpdateArmorRegen()
        {
            if (!IsAlive || _runState == null) return;

            var stats = _runState.playerStats;
            if (stats.currentArmor >= stats.maxArmor)
            {
                _armorRegenTimer = 0f;
                return;
            }

            // Mỗi 5s hồi lại 2 giáp (thời gian hồi được giảm bởi các nguồn buff từ trang bị và thẻ nâng cấp, tối thiểu 1.0s)
            float effectiveInterval = Mathf.Max(1.0f, stats.armorRegenInterval - stats.armorRegenReduction);

            _armorRegenTimer += Time.deltaTime;
            if (_armorRegenTimer >= effectiveInterval)
            {
                _armorRegenTimer = 0f;
                int regenAmount = Mathf.Max(1, stats.armorRegenAmount);
                float oldArmor = stats.currentArmor;
                stats.currentArmor = Mathf.Min(stats.maxArmor, stats.currentArmor + regenAmount);
                stats.armor = Mathf.RoundToInt(stats.currentArmor);

                int gained = Mathf.RoundToInt(stats.currentArmor - oldArmor);
                if (gained > 0)
                {
                    FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position + Vector3.up * 0.45f, $"+{gained} GIÁP", new Color(0.38f, 0.82f, 1f));
                }
            }
        }

        public void TakeDamage(int amount)
        {
            if (_isInvulnerable || !IsAlive) return;

            // [SOUL KNIGHT]: Thánh Tượng Paladin Hộ Thể cản phá hoàn toàn 1 lần sát thương
            if (_hasPaladinStatueShield)
            {
                _hasPaladinStatueShield = false;
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "KHIÊN PALADIN CHẶN ĐÒN!", new Color(0.2f, 0.8f, 1f));
                return;
            }

            // [DEAD CELLS]: Phục Thù Bạo Liệt (Vengeance - giảm 50% sát thương nhận vào khi đang kích hoạt)
            if (_vengeanceTimer > 0f)
            {
                amount = Mathf.Max(1, Mathf.RoundToInt(amount * 0.5f));
            }
            if (_runState != null && _runState.HasUpgrade("dc_vengeance"))
            {
                _vengeanceTimer = 4.0f;
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "PHỤC THÙ (+60% DMG)!", Color.red);
            }

            // [MINECRAFT]: Gai Nhọn Phản Sát (Thorns - phản lại 100% sát thương cho quái vật lân cận)
            if (_runState != null && _runState.HasUpgrade("mc_thorns"))
            {
                Collider2D[] closeEnemies = Physics2D.OverlapCircleAll(transform.position, 3.5f);
                foreach (var col in closeEnemies)
                {
                    var em = col.GetComponent<EnemyController2D>();
                    if (em != null && em.IsAlive)
                    {
                        em.TakeDamage(amount, false, transform.position, 60f);
                    }
                }
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "PHẢN SÁT (THORNS)!", new Color(1f, 0.85f, 0.2f));
            }

            // [SOUL KNIGHT]: Sóng Chấn Động Xung Kích khi nhận sát thương
            if (_runState != null && _runState.HasUpgrade("sk_shockwave_shield"))
            {
                Collider2D[] shockEnemies = Physics2D.OverlapCircleAll(transform.position, 4.0f);
                foreach (var col in shockEnemies)
                {
                    var em = col.GetComponent<EnemyController2D>();
                    if (em != null && em.IsAlive)
                    {
                        em.TakeDamage(15, true, transform.position, 80f);
                        em.ApplyStatusEffect(Core.StatusEffectType.STUN, 1.5f, 1f);
                    }
                }
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "SÓNG XUNG KÍCH!", Color.cyan);
            }

            // [Kỹ năng Bị Động Trang Bị Huyền Thoại]: Hộ Mệnh Thánh Khiên (Aegis Bastion) giảm trực tiếp 3 sát thương
            if (_runState != null && _runState.equippedGear.TryGetValue(EquipmentSlot.CHEST, out var chestGear) && chestGear != null)
            {
                if (chestGear.rarity == Rarity.LEGENDARY && chestGear.passiveSkill != null && chestGear.passiveSkill.id == "aegis_bastion")
                {
                    amount = Mathf.Max(1, amount - 3);
                }
            }

            _playerFlinchTimer = 0.16f;

            // Sát thương từ quái gây ra trừ thẳng vào thanh giáp sau đó mới đến thanh máu
            int damageToArmor = 0;
            int damageToHp = 0;

            if (_runState != null)
            {
                var res = _runState.TakeDamageWithArmor(amount);
                damageToArmor = res.damageToArmor;
                damageToHp = res.damageToHp;
            }

            if (damageToArmor > 0)
            {
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position + Vector3.up * 0.45f, $"GIÁP (-{damageToArmor})", new Color(0.28f, 0.78f, 1f));
            }
            if (damageToHp > 0)
            {
                FloatingTextManager2D.Instance?.SpawnDamageText(transform.position, damageToHp, false);
            }

            // Audio & Camera Shake Feedback khi nhận sát thương
            AudioManager.Instance?.PlayPlayerHurt(damageToArmor > 0, damageToHp > 0);
            CameraFollow2D.Instance?.Shake(0.18f, damageToHp > 0 ? 0.35f : 0.20f);

            // [Kỹ năng Bị Động Trang Bị Huyền Thoại]: Ma Khí Cuồng Nộ (Demonic Fury) khi bị trúng đòn
            if (_runState != null && _runState.equippedGear.TryGetValue(EquipmentSlot.HEAD, out var headGear) && headGear != null)
            {
                if (headGear.rarity == Rarity.LEGENDARY && headGear.passiveSkill != null && headGear.passiveSkill.id == "demonic_fury")
                {
                    _runState.playerStats.attackSpeed *= 1.35f;
                    CancelInvoke(nameof(RecalculateStatsDelayed));
                    Invoke(nameof(RecalculateStatsDelayed), 3.0f);
                }
            }

            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = new Color(1f, 0.35f, 0.35f, 1f);
                CancelInvoke(nameof(ResetPlayerColor));
                Invoke(nameof(ResetPlayerColor), 0.12f);
            }

            // [DEAD CELLS]: Sinh Mạng Thứ Hai Ygdar (Revive khi cạn máu)
            if (!IsAlive && _runState != null && _runState.HasUpgrade("dc_yodar_revive"))
            {
                _runState.activeUpgrades.Remove("dc_yodar_revive");
                int reviveHp = Mathf.Max(40, Mathf.RoundToInt(_runState.playerStats.maxHp * 0.5f));
                _runState.playerStats.currentHp = reviveHp;

                // Đóng băng toàn bộ quái vật trên sàn đấu
                var allEnemies = FindObjectsOfType<EnemyController2D>();
                foreach (var em in allEnemies)
                {
                    if (em != null && em.IsAlive) em.ApplyStatusEffect(Core.StatusEffectType.FREEZE, 3.5f, 0f);
                }

                _isInvulnerable = true;
                Invoke(nameof(EndInvulnerability), 2.5f);
                HUDManager.Instance?.ShowWaveBanner("SINH MỆNH THỨ HAI (YGDAR) ĐÃ CỨU SỐNG BẠN!");
                FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "HỒI SINH (DEAD CELLS)!", Color.green);
                return;
            }

            if (!IsAlive)
            {
                GameOverUI.Instance?.ShowGameOver();
            }
        }

        // =========================================================================
        // HELPER EFFECTS FOR THEMED UPGRADES (MINECRAFT & ARCHERO)
        // =========================================================================
        private void TriggerSwirlingAttack(int dmg)
        {
            float radius = 3.2f;
            Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, radius);
            foreach (var c in cols)
            {
                var mob = c.GetComponent<EnemyController2D>();
                if (mob != null && mob.IsAlive)
                {
                    mob.TakeDamage(dmg, true, transform.position, 80f);
                }
            }
            SpawnSlashEffect(transform.position, Vector2.up, radius);
            SpawnSlashEffect(transform.position, Vector2.down, radius);
            FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "LỐC XOÁY KIẾM KHÍ!", new Color(1f, 0.8f, 0.2f));
        }

        private void TriggerRadianceHolyCircle()
        {
            _runState.Heal(15);
            Collider2D[] cols = Physics2D.OverlapCircleAll(transform.position, 3.0f);
            foreach (var c in cols)
            {
                var mob = c.GetComponent<EnemyController2D>();
                if (mob != null && mob.IsAlive)
                {
                    mob.TakeDamage(20, false, transform.position, 40f);
                }
            }
            FloatingTextManager2D.Instance?.SpawnDamageText(transform.position, 15, true);
            FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position + Vector3.up * 0.5f, "THÁNH QUANG (RADIANCE)!", Color.yellow);
        }

        private void TriggerGravityVortex(Vector2 center)
        {
            Collider2D[] cols = Physics2D.OverlapCircleAll(center, 4.0f);
            foreach (var c in cols)
            {
                var mob = c.GetComponent<EnemyController2D>();
                if (mob != null && mob.IsAlive)
                {
                    var mrb = mob.GetComponent<Rigidbody2D>();
                    if (mrb != null)
                    {
                        Vector2 pullDir = (center - (Vector2)mob.transform.position).normalized;
                        mrb.AddForce(pullDir * 60f, ForceMode2D.Impulse);
                    }
                }
            }
            FloatingTextManager2D.Instance?.SpawnFloatingText(center, "TRỌNG LỰC (GRAVITY)!", new Color(0.8f, 0.4f, 1f));
        }

        public void OnEnemyDefeated(EnemyController2D enemy)
        {
            if (_runState == null) return;

            // [ARCHERO]: Khát Máu Sinh Tồn (Bloodthirst)
            if (_runState.HasUpgrade("archero_bloodthirst"))
            {
                _runState.Heal(3);
            }

            // [DEAD CELLS]: Thuật Chiêu Hồn (Necromancy)
            if (_runState.HasUpgrade("dc_necromancy"))
            {
                _runState.Heal(4);
            }

            // [SOUL KNIGHT]: Thu Hoạch Linh Hồn (Kill Heal)
            if (_runState.HasUpgrade("sk_kill_heal") && Random.value < 0.25f)
            {
                _runState.Heal(6);
                FloatingTextManager2D.Instance?.SpawnDamageText(transform.position, 6, true);
            }
        }

        private void ResetPlayerColor()
        {
            if (_spriteRenderer != null)
            {
                _spriteRenderer.color = Color.white;
            }
        }

        public void UpdatePetCompanions()
        {
            for (int i = 0; i < GameConstants.MAX_EQUIPPED_PETS; i++)
            {
                var petData = _runState.equippedPets[i];
                if (petData == null)
                {
                    if (_activePets[i] != null)
                    {
                        Destroy(_activePets[i].gameObject);
                        _activePets[i] = null;
                    }
                    continue;
                }

                if (_activePets[i] == null)
                {
                    if (petPrefab == null) petPrefab = Resources.Load<GameObject>("Prefabs/PetCompanionPrefab");
                    if (petPrefab != null)
                    {
                        var pObj = Instantiate(petPrefab, transform.position, Quaternion.identity);
                        _activePets[i] = pObj.GetComponent<PetCompanion2D>();
                    }
                    else
                    {
                        var go = new GameObject($"PetCompanion_{i}", typeof(SpriteRenderer), typeof(PetCompanion2D));
                        _activePets[i] = go.GetComponent<PetCompanion2D>();
                    }
                }

                if (_activePets[i] != null)
                {
                    _activePets[i].Initialize(petData, transform, i);
                }
            }
        }

        // ==========================================
        // REAL-TIME COMBAT PAPER DOLL
        // Synchronizes visual layers (Weapon, Helmet, Armor, Boots, Ring, Pet)
        // directly onto the in-combat character in world space.
        // ==========================================
        private SpriteRenderer _weaponVisualSr;
        private Transform _weaponVisualTransform;
        private SpriteRenderer _headVisualSr;
        private SpriteRenderer _chestVisualSr;
        private SpriteRenderer _bootsVisualSr;
        private SpriteRenderer _auraVisualSr;

        public void EnsureCombatPaperDoll()
        {
            // 1. Weapon in hand
            if (_weaponVisualTransform == null)
            {
                var wObj = transform.Find("CombatWeaponVisual");
                if (wObj == null)
                {
                    var go = new GameObject("CombatWeaponVisual");
                    go.transform.SetParent(transform, false);
                    _weaponVisualTransform = go.transform;
                    _weaponVisualTransform.localPosition = new Vector3(0.42f, -0.05f, 0);
                    _weaponVisualTransform.localScale = new Vector3(0.75f, 0.75f, 1f);
                    _weaponVisualSr = go.AddComponent<SpriteRenderer>();
                    _weaponVisualSr.sortingOrder = 7;
                }
                else
                {
                    _weaponVisualTransform = wObj;
                    _weaponVisualSr = wObj.GetComponent<SpriteRenderer>();
                }
            }

            // 2. Headgear Overlay
            if (_headVisualSr == null)
            {
                var hObj = transform.Find("CombatHeadVisual");
                if (hObj == null)
                {
                    var go = new GameObject("CombatHeadVisual");
                    go.transform.SetParent(transform, false);
                    go.transform.localPosition = new Vector3(0f, 0.32f, 0);
                    go.transform.localScale = new Vector3(0.72f, 0.72f, 1f);
                    _headVisualSr = go.AddComponent<SpriteRenderer>();
                    _headVisualSr.sortingOrder = 8;
                }
                else
                {
                    _headVisualSr = hObj.GetComponent<SpriteRenderer>();
                }
            }

            // 3. Chest Armor Overlay
            if (_chestVisualSr == null)
            {
                var cObj = transform.Find("CombatChestVisual");
                if (cObj == null)
                {
                    var go = new GameObject("CombatChestVisual");
                    go.transform.SetParent(transform, false);
                    go.transform.localPosition = new Vector3(0f, -0.02f, 0);
                    go.transform.localScale = new Vector3(0.75f, 0.75f, 1f);
                    _chestVisualSr = go.AddComponent<SpriteRenderer>();
                    _chestVisualSr.sortingOrder = 7;
                }
                else
                {
                    _chestVisualSr = cObj.GetComponent<SpriteRenderer>();
                }
            }

            // 4. Boots Overlay
            if (_bootsVisualSr == null)
            {
                var bObj = transform.Find("CombatBootsVisual");
                if (bObj == null)
                {
                    var go = new GameObject("CombatBootsVisual");
                    go.transform.SetParent(transform, false);
                    go.transform.localPosition = new Vector3(0f, -0.32f, 0);
                    go.transform.localScale = new Vector3(0.72f, 0.72f, 1f);
                    _bootsVisualSr = go.AddComponent<SpriteRenderer>();
                    _bootsVisualSr.sortingOrder = 7;
                }
                else
                {
                    _bootsVisualSr = bObj.GetComponent<SpriteRenderer>();
                }
            }

            // 5. Ring Aura Overlay (Under feet)
            if (_auraVisualSr == null)
            {
                var aObj = transform.Find("CombatAuraVisual");
                if (aObj == null)
                {
                    var go = new GameObject("CombatAuraVisual");
                    go.transform.SetParent(transform, false);
                    go.transform.localPosition = new Vector3(0f, -0.45f, 0);
                    go.transform.localScale = new Vector3(0.85f, 0.85f, 1f);
                    _auraVisualSr = go.AddComponent<SpriteRenderer>();
                    _auraVisualSr.sortingOrder = 3;
                }
                else
                {
                    _auraVisualSr = aObj.GetComponent<SpriteRenderer>();
                }
            }
        }

        public void UpdateCombatPaperDoll()
        {
            EnsureCombatPaperDoll();
            if (_runState == null) return;

            // 1. Weapon
            if (_weaponVisualSr != null && _weaponVisualTransform != null)
            {
                if (_runState.equippedWeapon != null)
                {
                    _weaponVisualSr.gameObject.SetActive(true);
                    var customW = Resources.Load<Sprite>($"Sprites/{_runState.equippedWeapon.templateId}");
                    if (customW != null)
                    {
                        _weaponVisualSr.sprite = customW;
                    }
                    else
                    {
                        switch (_runState.equippedWeapon.kind)
                        {
                            case WeaponKind.BOW:
                            case WeaponKind.CROSSBOW:
                                _weaponVisualSr.sprite = Resources.Load<Sprite>("Sprites/weapon_bow");
                                break;
                            case WeaponKind.WAND:
                            case WeaponKind.STAFF:
                                _weaponVisualSr.sprite = Resources.Load<Sprite>("Sprites/weapon_wand");
                                break;
                            default:
                                _weaponVisualSr.sprite = Resources.Load<Sprite>("Sprites/weapon_sword");
                                break;
                        }
                    }
                    _weaponVisualSr.color = Color.white;
                }
                else
                {
                    _weaponVisualSr.gameObject.SetActive(false);
                }
            }

            // 2. Headgear
            if (_headVisualSr != null)
            {
                bool hasHead = _runState.equippedGear.TryGetValue(EquipmentSlot.HEAD, out var headGear) && headGear != null;
                _headVisualSr.gameObject.SetActive(hasHead);
                if (hasHead)
                {
                    var customHead = Resources.Load<Sprite>($"Sprites/{headGear.templateId}");
                    _headVisualSr.sprite = customHead != null ? customHead : Resources.Load<Sprite>("Sprites/gear_head");
                    _headVisualSr.color = customHead != null ? Color.white : GetRarityColor(headGear.rarity);
                }
            }

            // 3. Chestplate
            if (_chestVisualSr != null)
            {
                bool hasChest = _runState.equippedGear.TryGetValue(EquipmentSlot.CHEST, out var chestGear) && chestGear != null;
                _chestVisualSr.gameObject.SetActive(hasChest);
                if (hasChest)
                {
                    var customChest = Resources.Load<Sprite>($"Sprites/{chestGear.templateId}");
                    _chestVisualSr.sprite = customChest != null ? customChest : Resources.Load<Sprite>("Sprites/gear_chest");
                    _chestVisualSr.color = customChest != null ? Color.white : GetRarityColor(chestGear.rarity);
                }
            }

            // 4. Boots
            if (_bootsVisualSr != null)
            {
                bool hasBoots = _runState.equippedGear.TryGetValue(EquipmentSlot.BOOTS, out var bootsGear) && bootsGear != null;
                _bootsVisualSr.gameObject.SetActive(hasBoots);
                if (hasBoots)
                {
                    var customBoots = Resources.Load<Sprite>($"Sprites/{bootsGear.templateId}");
                    _bootsVisualSr.sprite = customBoots != null ? customBoots : Resources.Load<Sprite>("Sprites/gear_boots");
                    _bootsVisualSr.color = customBoots != null ? Color.white : GetRarityColor(bootsGear.rarity);
                }
            }

            // 5. Ring Aura
            if (_auraVisualSr != null)
            {
                bool hasAcc = _runState.equippedGear.TryGetValue(EquipmentSlot.ACCESSORY, out var accGear) && accGear != null;
                _auraVisualSr.gameObject.SetActive(hasAcc);
                if (hasAcc)
                {
                    _auraVisualSr.sprite = Resources.Load<Sprite>("Sprites/gear_ring");
                    var c = GetRarityColor(accGear.rarity);
                    _auraVisualSr.color = new Color(c.r, c.g, c.b, 0.45f);
                }
            }
        }

        private Color GetRarityColor(Rarity rarity)
        {
            switch (rarity)
            {
                case Rarity.UNCOMMON: return new Color(0.25f, 0.95f, 0.35f);
                case Rarity.RARE: return new Color(0.25f, 0.65f, 1f);
                case Rarity.EPIC: return new Color(0.75f, 0.3f, 1f);
                case Rarity.LEGENDARY: return new Color(1f, 0.65f, 0.15f);
                default: return Color.white;
            }
        }

        // ==========================================
        // 3-STAGE SPRITE SHEET ANIMATION SYSTEM
        // Row 1 (Top, y=64): Idle (Đứng thở - 4 frames)
        // Row 2 (Middle, y=32): Run (Bước chân chạy - 4 frames)
        // Row 3 (Bottom, y=0): Attack (Vung vũ khí - 4 frames)
        // ==========================================
        private void InitializeAnimationFrames()
        {
            _animator = GetComponent<Animator>();

            // 1. Thử nạp từ các slice đã cắt của SpriteSheet trong Resources
            var loadedSprites = Resources.LoadAll<Sprite>("Sprites/player");
            if (loadedSprites != null && loadedSprites.Length >= 12)
            {
                for (int i = 0; i < loadedSprites.Length; i++)
                {
                    var s = loadedSprites[i];
                    string sName = s.name.ToLower();
                    if (sName.Contains("idle"))
                    {
                        int idx = GetTrailingIndex(sName, i % 4);
                        if (idx >= 0 && idx < 4) _idleSprites[idx] = s;
                    }
                    else if (sName.Contains("run"))
                    {
                        int idx = GetTrailingIndex(sName, (i - 4) % 4);
                        if (idx >= 0 && idx < 4) _runSprites[idx] = s;
                    }
                    else if (sName.Contains("attack"))
                    {
                        int idx = GetTrailingIndex(sName, (i - 8) % 4);
                        if (idx >= 0 && idx < 4) _attackSprites[idx] = s;
                    }
                }

                if (_idleSprites[0] != null && _runSprites[0] != null && _attackSprites[0] != null)
                {
                    _hasSlicedSprites = true;
                }
            }

            // 2. Failsafe: Tự động cắt lát trực tiếp từ Texture2D 128x96 tại runtime
            // Đảm bảo không bao giờ bị hiển thị cả 12 nhân vật cùng lúc
            if (!_hasSlicedSprites || _idleSprites[0] == null)
            {
                var tex = Resources.Load<Texture2D>("Sprites/player");
                if (tex != null && tex.width >= 128 && tex.height >= 96)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        // Row 1 (Đứng thở / Idle): Trên cùng trong ảnh (y = 64)
                        _idleSprites[i] = Sprite.Create(tex, new Rect(i * 32, 64, 32, 32), new Vector2(0.5f, 0.5f), 16f);
                        _idleSprites[i].name = $"player_idle_{i}";

                        // Row 2 (Di chuyển / Run): Ở giữa trong ảnh (y = 32)
                        _runSprites[i] = Sprite.Create(tex, new Rect(i * 32, 32, 32, 32), new Vector2(0.5f, 0.5f), 16f);
                        _runSprites[i].name = $"player_run_{i}";

                        // Row 3 (Tấn công / Attack): Dưới cùng trong ảnh (y = 0)
                        _attackSprites[i] = Sprite.Create(tex, new Rect(i * 32, 0, 32, 32), new Vector2(0.5f, 0.5f), 16f);
                        _attackSprites[i].name = $"player_attack_{i}";
                    }
                    _hasSlicedSprites = true;
                }
            }

            if (_hasSlicedSprites && _spriteRenderer != null && _idleSprites[0] != null)
            {
                _spriteRenderer.sprite = _idleSprites[0];
            }
        }

        private int GetTrailingIndex(string name, int fallback)
        {
            if (string.IsNullOrEmpty(name)) return fallback;
            char last = name[name.Length - 1];
            if (char.IsDigit(last)) return (int)char.GetNumericValue(last);
            return fallback;
        }
    }
}
