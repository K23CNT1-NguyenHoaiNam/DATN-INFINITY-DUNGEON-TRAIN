using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Dungeon;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Systems;

namespace InfiniteDungeon.UI
{
    public class InventoryUI : MonoBehaviour
    {
        private static InventoryUI _instance;
        public static InventoryUI Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindObjectOfType<InventoryUI>(true);
                }
                return _instance;
            }
            private set => _instance = value;
        }

        [Header("Main Panels")]
        public GameObject panelRoot;
        public GameObject dragGhost;
        public Image dragGhostIcon;

        [Header("Stats UI")]
        public TextMeshProUGUI statsText;

        [Header("Equipment Slots")]
        public InventorySlotUI weaponSlot;
        public InventorySlotUI headSlot;
        public InventorySlotUI chestSlot;
        public InventorySlotUI bootsSlot;
        public InventorySlotUI accessorySlot;
        public InventorySlotUI bagSlot;
        public InventorySlotUI[] petSlots = new InventorySlotUI[3];

        [Header("Backpack Grid")]
        public Transform backpackGridRoot;
        public GameObject slotPrefab;

        [Header("Controls")]
        public Button closeButton;

        [Header("Character Preview")]
        public GameObject characterPreviewRoot;
        public Image characterAvatarImage;
        public TextMeshProUGUI characterTitleText;
        public Image characterWeaponIcon;
        public Image characterHeadOverlay;
        public Image characterChestOverlay;
        public Image characterBootsOverlay;
        public Image characterAuraOverlay;
        public Image characterPetOverlay;

        [Header("Tooltip")]
        public GameObject tooltipRoot;
        public TextMeshProUGUI tooltipTitle;
        public TextMeshProUGUI tooltipDesc;

        private List<InventorySlotUI> _backpackSlots = new List<InventorySlotUI>();
        private InventorySlotUI _dragSourceSlot;
        private bool _isInventoryOpen = false;
        private RectTransform _charAvatarRt;
        private Sprite[] _previewIdleSprites = new Sprite[4];
        private bool _hasPreviewSprites = false;

        private int _lastToggleFrame = -1;

        public bool IsOpen => _isInventoryOpen;

        private void Awake()
        {
            _instance = this;
            _isInventoryOpen = false;
            if (panelRoot != null) panelRoot.SetActive(false);
            if (dragGhost != null) dragGhost.SetActive(false);
            if (tooltipRoot != null) tooltipRoot.SetActive(false);
            InitCloseButton();
            EnsureCharacterPreview();
        }

        private void Start()
        {
            InitCloseButton();
            EnsureCharacterPreview();
        }

        private void InitCloseButton()
        {
            if (closeButton == null)
            {
                var closeObj = transform.Find("InventoryPanel/CloseButton") 
                            ?? transform.Find("CloseButton");
                if (closeObj != null) closeButton = closeObj.GetComponent<Button>();

                if (closeButton == null && panelRoot != null)
                {
                    foreach (var b in panelRoot.GetComponentsInChildren<Button>(true))
                    {
                        if (b.gameObject.name.ToLower().Contains("close"))
                        {
                            closeButton = b;
                            break;
                        }
                    }
                }
            }

            if (closeButton != null)
            {
                closeButton.onClick.RemoveAllListeners();
                closeButton.onClick.AddListener(() => SetInventoryOpen(false));

                var img = closeButton.GetComponent<Image>();
                if (img != null) img.raycastTarget = true;

                foreach (var t in closeButton.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    t.raycastTarget = false;
                }
                foreach (var t in closeButton.GetComponentsInChildren<Text>(true))
                {
                    t.raycastTarget = false;
                }
            }
        }

        private void Update()
        {
            if (_isInventoryOpen)
            {
                // Escape, B, I, Tab closes open inventory
                if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.B) || Input.GetKeyDown(KeyCode.I) || Input.GetKeyDown(KeyCode.Tab))
                {
                    SetInventoryOpen(false);
                    return;
                }

                // Fallback direct click check on close button to guarantee 100% click reliability
                if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonUp(0)) && closeButton != null)
                {
                    var rt = closeButton.GetComponent<RectTransform>();
                    if (rt != null && RectTransformUtility.RectangleContainsScreenPoint(rt, Input.mousePosition))
                    {
                        SetInventoryOpen(false);
                        return;
                    }
                }

                // Dynamic Row 1 (Idle Breathing) frame-by-frame animation for hero paper doll
                EnsurePreviewIdleSprites();
                if (characterAvatarImage != null && _previewIdleSprites[0] != null)
                {
                    int idleFrame = ((int)(Time.unscaledTime * 4.5f)) % 4;
                    if (_previewIdleSprites[idleFrame] != null)
                    {
                        characterAvatarImage.sprite = _previewIdleSprites[idleFrame];
                    }
                }

                // Smooth synchronized idle breathing & hover animation for hero avatar & equipment layers
                if (_charAvatarRt != null)
                {
                    float breath = Mathf.Sin(Time.unscaledTime * 3.5f) * 2.5f;
                    _charAvatarRt.anchoredPosition = new Vector2(0, 12 + breath);

                    if (characterWeaponIcon != null && characterWeaponIcon.gameObject.activeSelf)
                    {
                        var wrt = characterWeaponIcon.GetComponent<RectTransform>();
                        if (wrt != null) wrt.anchoredPosition = new Vector2(24, 8 + breath * 0.8f);
                    }
                    if (characterHeadOverlay != null && characterHeadOverlay.gameObject.activeSelf)
                    {
                        var hrt = characterHeadOverlay.GetComponent<RectTransform>();
                        if (hrt != null) hrt.anchoredPosition = new Vector2(0, 32 + breath);
                    }
                    if (characterChestOverlay != null && characterChestOverlay.gameObject.activeSelf)
                    {
                        var crt = characterChestOverlay.GetComponent<RectTransform>();
                        if (crt != null) crt.anchoredPosition = new Vector2(0, 12 + breath);
                    }
                    if (characterBootsOverlay != null && characterBootsOverlay.gameObject.activeSelf)
                    {
                        var brt = characterBootsOverlay.GetComponent<RectTransform>();
                        if (brt != null) brt.anchoredPosition = new Vector2(0, -8 + breath * 0.3f);
                    }
                    if (characterPetOverlay != null && characterPetOverlay.gameObject.activeSelf)
                    {
                        float petHover = Mathf.Sin(Time.unscaledTime * 4.5f) * 3.5f;
                        var prt = characterPetOverlay.GetComponent<RectTransform>();
                        if (prt != null) prt.anchoredPosition = new Vector2(-26, 26 + petHover);
                    }
                }
            }
        }

        public void ToggleInventory()
        {
            if (Time.frameCount == _lastToggleFrame) return;
            _lastToggleFrame = Time.frameCount;
            SetInventoryOpen(!_isInventoryOpen);
        }

        public void SetInventoryOpen(bool open)
        {
            _isInventoryOpen = open;
            if (!gameObject.activeSelf) gameObject.SetActive(true);
            if (panelRoot == null) panelRoot = gameObject;
            panelRoot.SetActive(_isInventoryOpen);
            Time.timeScale = _isInventoryOpen ? 0f : 1f;

            if (_isInventoryOpen)
            {
                InitCloseButton();
                EnsureCharacterPreview();
                RefreshUI();
                GameFontManager.ApplyToHierarchy(panelRoot != null ? panelRoot : gameObject);
                GameFontManager.ApplyFontToScene();
            }
            else
            {
                if (tooltipRoot != null) tooltipRoot.SetActive(false);
                if (dragGhost != null) dragGhost.SetActive(false);
                // Đồng bộ cập nhật ngay lập tức sang Paper Doll chiến đấu ngoài sàn tàu
                PlayerController2D.Instance?.UpdateCombatPaperDoll();
            }
        }

        public void RefreshUI()
        {
            var run = PlayerController2D.Instance?.Run;
            if (run == null) return;

            // 0. Enforce clean symmetrical layout
            AlignInventoryLayout();

            // 0b. Update Center Character Avatar Preview (Minecraft Dungeons / Soul Knight style)
            UpdateCharacterPreview(run);

            // 0c. Stylize panel titles and enlarge headers
            if (panelRoot != null)
            {
                var invTitle = panelRoot.transform.Find("InvTitle")?.GetComponent<TextMeshProUGUI>();
                if (invTitle != null)
                {
                    invTitle.fontSize = UIFontConfig.INV_TITLE_FONT_SIZE;
                    if (GameFontManager.VietnameseFont != null) invTitle.font = GameFontManager.VietnameseFont;
                }
                var equipHeader = panelRoot.transform.Find("EquipPanel/EquipHeader")?.GetComponent<TextMeshProUGUI>();
                if (equipHeader != null)
                {
                    equipHeader.fontSize = UIFontConfig.INV_HEADER_FONT_SIZE;
                    if (GameFontManager.VietnameseFont != null) equipHeader.font = GameFontManager.VietnameseFont;
                }
                var gridHeader = panelRoot.transform.Find("GridPanel/GridHeader")?.GetComponent<TextMeshProUGUI>();
                if (gridHeader != null)
                {
                    gridHeader.fontSize = UIFontConfig.INV_HEADER_FONT_SIZE;
                    if (GameFontManager.VietnameseFont != null) gridHeader.font = GameFontManager.VietnameseFont;
                }
            }

            // 1. Draw Player Stats
            if (statsText != null)
            {
                var s = run.playerStats;
                var w = run.weaponStats;
                int hitDmg = Mathf.RoundToInt(w.damage * s.damage);
                float atksSec = (w.cooldown > 0) ? (1000f / (w.cooldown / s.attackSpeed)) : 1f;

                statsText.fontSize = UIFontConfig.INV_STATS_FONT_SIZE;
                statsText.lineSpacing = 3f;
                if (GameFontManager.VietnameseFont != null) statsText.font = GameFontManager.VietnameseFont;
                string durStr = run.equippedWeapon != null ? $"{run.equippedWeapon.durability}/{run.equippedWeapon.maxDurability}" : "Không";
                statsText.text =
                    $"<color=#55DDFF><b>THÔNG SỐ NHÂN VẬT</b></color>\n\n" +
                    $"<color=#BBBBBB>Cấp độ:</color> <color=#FFDD55><b>{run.level}</b></color> <color=#888888>(Toa {run.currentCarriage})</color>\n" +
                    $"<color=#BBBBBB>Máu (HP):</color> <color=#FF5566><b>{Mathf.CeilToInt(s.currentHp)}</b></color> / <color=#DDDDDD>{s.maxHp}</color>\n" +
                    $"<color=#BBBBBB>Sát thương:</color> <color=#FFAA33><b>x{s.damage:F2}</b> ({hitDmg} dmg)</color>\n" +
                    $"<color=#BBBBBB>Tốc độ đánh:</color> <color=#66FFBB><b>{atksSec:F2}/s</b></color>\n" +
                    $"<color=#BBBBBB>Tốc di chuyển:</color> <color=#66DDFF><b>{Mathf.RoundToInt(s.speed)}</b></color>\n" +
                    $"<color=#BBBBBB>Bạo kích:</color> <color=#FFDD44><b>{Mathf.RoundToInt((s.critChance + w.critChance) * 100)}%</b></color>\n" +
                    $"<color=#BBBBBB>Hút máu:</color> <color=#FF6688><b>{Mathf.RoundToInt(s.lifeSteal * 100)}%</b></color>\n" +
                    $"<color=#BBBBBB>Số đạn:</color> <color=#CC88FF><b>{s.projectileCount}</b> (Xuyên {s.piercingCount + w.piercingCount})</color>\n" +
                    $"<color=#BBBBBB>Độ bền VK:</color> <color=#55FF88><b>{durStr}</b></color>";
            }

            // 2. Draw Equipment Slots
            if (weaponSlot != null)
            {
                weaponSlot.isEquipmentSlot = true;
                weaponSlot.equipmentSlot = EquipmentSlot.WEAPON;
                weaponSlot.SetItem(run.equippedWeapon != null ? InventoryItemInstance.CreateWeapon(run.equippedWeapon) : null);
            }

            BindGearSlot(headSlot, EquipmentSlot.HEAD, run);
            BindGearSlot(chestSlot, EquipmentSlot.CHEST, run);
            BindGearSlot(bootsSlot, EquipmentSlot.BOOTS, run);
            BindGearSlot(accessorySlot, EquipmentSlot.ACCESSORY, run);

            if (bagSlot != null)
            {
                bagSlot.isEquipmentSlot = true;
                bagSlot.equipmentSlot = EquipmentSlot.BAG;
                bagSlot.SetItem(run.equippedBag != null ? InventoryItemInstance.CreateBag(run.equippedBag) : null);
            }

            for (int i = 0; i < petSlots.Length; i++)
            {
                if (petSlots[i] != null)
                {
                    petSlots[i].isPetSlot = true;
                    petSlots[i].petSlotIndex = i;
                    var petData = run.equippedPets[i];
                    petSlots[i].SetItem(petData != null ? InventoryItemInstance.CreatePet(petData) : null);
                }
            }

            // 3. Draw Backpack Grid
            int capacity = run.GetBackpackCapacity();

            if (slotPrefab == null)
            {
                slotPrefab = Resources.Load<GameObject>("Prefabs/SlotPrefab");
            }

            // Adopt any pre-existing child slots in backpackGridRoot first
            if (_backpackSlots.Count == 0 && backpackGridRoot != null)
            {
                var existing = backpackGridRoot.GetComponentsInChildren<InventorySlotUI>(true);
                foreach (var s in existing) _backpackSlots.Add(s);
            }

            int safetySlotCap = 0;
            while (_backpackSlots.Count < capacity && safetySlotCap < 64)
            {
                safetySlotCap++;
                if (slotPrefab != null && backpackGridRoot != null)
                {
                    var slotObj = Instantiate(slotPrefab, backpackGridRoot);
                    var slotUI = slotObj.GetComponent<InventorySlotUI>();
                    _backpackSlots.Add(slotUI);
                }
                else break;
            }

            for (int i = 0; i < _backpackSlots.Count; i++)
            {
                if (_backpackSlots[i] == null) continue;
                _backpackSlots[i].transform.localScale = Vector3.one;

                if (i < capacity)
                {
                    _backpackSlots[i].gameObject.SetActive(true);
                    _backpackSlots[i].slotIndex = i;
                    _backpackSlots[i].isEquipmentSlot = false;
                    _backpackSlots[i].isPetSlot = false;
                    _backpackSlots[i].SetItem(i < run.inventory.Count ? run.inventory[i] : null);
                }
                else
                {
                    _backpackSlots[i].gameObject.SetActive(false);
                }
            }
        }

        private void BindGearSlot(InventorySlotUI slotUI, EquipmentSlot slot, RunState run)
        {
            if (slotUI == null) return;
            slotUI.isEquipmentSlot = true;
            slotUI.equipmentSlot = slot;
            run.equippedGear.TryGetValue(slot, out var gear);
            slotUI.SetItem(gear != null ? InventoryItemInstance.CreateGear(gear) : null);
        }

        private void AlignInventoryLayout()
        {
            // Verify panel positions & dark fantasy backing
            if (panelRoot != null)
            {
                var statsPanel = panelRoot.transform.Find("StatsPanel")?.GetComponent<RectTransform>();
                if (statsPanel != null)
                {
                    statsPanel.anchoredPosition = new Vector2(25, -60);
                    statsPanel.sizeDelta = new Vector2(240, 360);
                    var img = statsPanel.GetComponent<Image>();
                    if (img != null) img.color = new Color(0.06f, 0.08f, 0.13f, 0.94f);
                }

                var equipPanel = panelRoot.transform.Find("EquipPanel")?.GetComponent<RectTransform>();
                if (equipPanel != null)
                {
                    equipPanel.anchoredPosition = new Vector2(285, -60);
                    equipPanel.sizeDelta = new Vector2(260, 360);
                    var img = equipPanel.GetComponent<Image>();
                    if (img != null) img.color = new Color(0.06f, 0.08f, 0.13f, 0.94f);
                }

                var gridPanel = panelRoot.transform.Find("GridPanel")?.GetComponent<RectTransform>();
                if (gridPanel != null)
                {
                    gridPanel.anchoredPosition = new Vector2(565, -60);
                    gridPanel.sizeDelta = new Vector2(310, 360);
                    var img = gridPanel.GetComponent<Image>();
                    if (img != null) img.color = new Color(0.06f, 0.08f, 0.13f, 0.94f);
                }
            }

            // Center and align EquipPanel slots (260x360, centered around 0,0) in two clean vertical columns
            // Cột trái (x = -80): Trang bị chính (Mũ, Giáp, Giày, Vũ khí)
            AlignSlot(headSlot, new Vector2(-80, 100));
            AlignSlot(chestSlot, new Vector2(-80, 36));
            AlignSlot(bootsSlot, new Vector2(-80, -28));
            AlignSlot(weaponSlot, new Vector2(-80, -92));

            // Ở giữa (x = 0): Nhân vật người chơi (Character Preview Podium)
            EnsureCharacterPreview();
            if (characterPreviewRoot != null)
            {
                var rt = characterPreviewRoot.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0.5f, 0.5f);
                    rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = new Vector2(0, 5);
                    rt.sizeDelta = new Vector2(84, 180);
                }
            }

            // Cột phải (x = +80): Phụ kiện & Thú cưng (Nhẫn, Túi, Pet 1, Pet 2)
            AlignSlot(accessorySlot, new Vector2(80, 100));
            AlignSlot(bagSlot, new Vector2(80, 36));
            if (petSlots != null)
            {
                if (petSlots.Length > 0) AlignSlot(petSlots[0], new Vector2(80, -28));
                if (petSlots.Length > 1) AlignSlot(petSlots[1], new Vector2(80, -92));
                if (petSlots.Length > 2) AlignSlot(petSlots[2], new Vector2(0, -145));
            }

            // Align backpack grid container in GridPanel (310x360)
            if (backpackGridRoot != null)
            {
                var rt = backpackGridRoot.GetComponent<RectTransform>();
                if (rt != null)
                {
                    rt.anchorMin = new Vector2(0.5f, 0.5f);
                    rt.anchorMax = new Vector2(0.5f, 0.5f);
                    rt.pivot = new Vector2(0.5f, 0.5f);
                    rt.anchoredPosition = new Vector2(0, -15);
                    rt.sizeDelta = new Vector2(280, 280);
                }
            }
        }

        private void EnsureCharacterPreview()
        {
            Transform equipPanelTransform = null;
            if (headSlot != null && headSlot.transform.parent != null)
            {
                equipPanelTransform = headSlot.transform.parent;
            }
            else if (panelRoot != null)
            {
                equipPanelTransform = panelRoot.transform.Find("EquipPanel");
            }

            if (equipPanelTransform == null) return;

            if (characterPreviewRoot == null)
            {
                var existing = equipPanelTransform.Find("CharacterPreview");
                if (existing != null)
                {
                    characterPreviewRoot = existing.gameObject;
                }
                else
                {
                    characterPreviewRoot = new GameObject("CharacterPreview", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    characterPreviewRoot.transform.SetParent(equipPanelTransform, false);
                }
            }

            var rt = characterPreviewRoot.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = new Vector2(0, 5);
                rt.sizeDelta = new Vector2(84, 180);
            }

            var bg = characterPreviewRoot.GetComponent<Image>();
            if (bg != null)
            {
                bg.color = new Color(0.06f, 0.08f, 0.13f, 0.95f);
                bg.raycastTarget = false;
            }

            // 1. Pedestal Shadow (Platform under hero feet)
            var pedTr = characterPreviewRoot.transform.Find("Pedestal");
            if (pedTr == null)
            {
                var pedGo = new GameObject("Pedestal", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                pedGo.transform.SetParent(characterPreviewRoot.transform, false);
                pedTr = pedGo.transform;
            }
            var pedRt = pedTr.GetComponent<RectTransform>();
            if (pedRt != null)
            {
                pedRt.anchorMin = new Vector2(0.5f, 0.5f);
                pedRt.anchorMax = new Vector2(0.5f, 0.5f);
                pedRt.pivot = new Vector2(0.5f, 0.5f);
                pedRt.anchoredPosition = new Vector2(0, -36);
                pedRt.sizeDelta = new Vector2(74, 18);
            }
            var pedImg = pedTr.GetComponent<Image>();
            if (pedImg != null)
            {
                pedImg.color = new Color(0.02f, 0.03f, 0.05f, 0.88f);
                pedImg.raycastTarget = false;
            }

            // 2. Accessory Aura Overlay (behind avatar)
            var auraTr = characterPreviewRoot.transform.Find("AuraOverlay");
            if (auraTr == null)
            {
                var auraGo = new GameObject("AuraOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                auraGo.transform.SetParent(characterPreviewRoot.transform, false);
                auraTr = auraGo.transform;
            }
            var auraRt = auraTr.GetComponent<RectTransform>();
            if (auraRt != null)
            {
                auraRt.anchorMin = new Vector2(0.5f, 0.5f);
                auraRt.anchorMax = new Vector2(0.5f, 0.5f);
                auraRt.pivot = new Vector2(0.5f, 0.5f);
                auraRt.anchoredPosition = new Vector2(0, 12);
                auraRt.sizeDelta = new Vector2(74, 74);
            }
            characterAuraOverlay = auraTr.GetComponent<Image>();
            if (characterAuraOverlay != null)
            {
                characterAuraOverlay.preserveAspect = true;
                characterAuraOverlay.raycastTarget = false;
                characterAuraOverlay.gameObject.SetActive(false);
            }

            // 3. Hero Avatar Base (Soul Knight Hero)
            var avatarTr = characterPreviewRoot.transform.Find("HeroAvatar");
            if (avatarTr == null)
            {
                var avatarGo = new GameObject("HeroAvatar", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                avatarGo.transform.SetParent(characterPreviewRoot.transform, false);
                avatarTr = avatarGo.transform;
            }
            _charAvatarRt = avatarTr.GetComponent<RectTransform>();
            if (_charAvatarRt != null)
            {
                _charAvatarRt.anchorMin = new Vector2(0.5f, 0.5f);
                _charAvatarRt.anchorMax = new Vector2(0.5f, 0.5f);
                _charAvatarRt.pivot = new Vector2(0.5f, 0.5f);
                _charAvatarRt.anchoredPosition = new Vector2(0, 12);
                _charAvatarRt.sizeDelta = new Vector2(62, 62);
            }
            characterAvatarImage = avatarTr.GetComponent<Image>();
            if (characterAvatarImage != null)
            {
                characterAvatarImage.preserveAspect = true;
                characterAvatarImage.raycastTarget = false;
                EnsurePreviewIdleSprites();
                if (_previewIdleSprites[0] != null) characterAvatarImage.sprite = _previewIdleSprites[0];
            }

            // 4. Armor Overlay (Chest)
            var chestTr = characterPreviewRoot.transform.Find("ChestOverlay");
            if (chestTr == null)
            {
                var chestGo = new GameObject("ChestOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                chestGo.transform.SetParent(characterPreviewRoot.transform, false);
                chestTr = chestGo.transform;
            }
            var chestRt = chestTr.GetComponent<RectTransform>();
            if (chestRt != null)
            {
                chestRt.anchorMin = new Vector2(0.5f, 0.5f);
                chestRt.anchorMax = new Vector2(0.5f, 0.5f);
                chestRt.pivot = new Vector2(0.5f, 0.5f);
                chestRt.anchoredPosition = new Vector2(0, 12);
                chestRt.sizeDelta = new Vector2(40, 40);
            }
            characterChestOverlay = chestTr.GetComponent<Image>();
            if (characterChestOverlay != null)
            {
                characterChestOverlay.preserveAspect = true;
                characterChestOverlay.raycastTarget = false;
                characterChestOverlay.sprite = Resources.Load<Sprite>("Sprites/gear_chest");
                characterChestOverlay.gameObject.SetActive(false);
            }

            // 5. Headgear Overlay (Helm)
            var headTr = characterPreviewRoot.transform.Find("HeadOverlay");
            if (headTr == null)
            {
                var headGo = new GameObject("HeadOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                headGo.transform.SetParent(characterPreviewRoot.transform, false);
                headTr = headGo.transform;
            }
            var headRt = headTr.GetComponent<RectTransform>();
            if (headRt != null)
            {
                headRt.anchorMin = new Vector2(0.5f, 0.5f);
                headRt.anchorMax = new Vector2(0.5f, 0.5f);
                headRt.pivot = new Vector2(0.5f, 0.5f);
                headRt.anchoredPosition = new Vector2(0, 32);
                headRt.sizeDelta = new Vector2(38, 38);
            }
            characterHeadOverlay = headTr.GetComponent<Image>();
            if (characterHeadOverlay != null)
            {
                characterHeadOverlay.preserveAspect = true;
                characterHeadOverlay.raycastTarget = false;
                characterHeadOverlay.sprite = Resources.Load<Sprite>("Sprites/gear_head");
                characterHeadOverlay.gameObject.SetActive(false);
            }

            // 6. Boots Overlay
            var bootsTr = characterPreviewRoot.transform.Find("BootsOverlay");
            if (bootsTr == null)
            {
                var bootsGo = new GameObject("BootsOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                bootsGo.transform.SetParent(characterPreviewRoot.transform, false);
                bootsTr = bootsGo.transform;
            }
            var bootsRt = bootsTr.GetComponent<RectTransform>();
            if (bootsRt != null)
            {
                bootsRt.anchorMin = new Vector2(0.5f, 0.5f);
                bootsRt.anchorMax = new Vector2(0.5f, 0.5f);
                bootsRt.pivot = new Vector2(0.5f, 0.5f);
                bootsRt.anchoredPosition = new Vector2(0, -8);
                bootsRt.sizeDelta = new Vector2(38, 38);
            }
            characterBootsOverlay = bootsTr.GetComponent<Image>();
            if (characterBootsOverlay != null)
            {
                characterBootsOverlay.preserveAspect = true;
                characterBootsOverlay.raycastTarget = false;
                characterBootsOverlay.sprite = Resources.Load<Sprite>("Sprites/gear_boots");
                characterBootsOverlay.gameObject.SetActive(false);
            }

            // 7. Weapon Held Overlay
            var weaponTr = characterPreviewRoot.transform.Find("WeaponBadge");
            if (weaponTr == null)
            {
                var weaponGo = new GameObject("WeaponBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                weaponGo.transform.SetParent(characterPreviewRoot.transform, false);
                weaponTr = weaponGo.transform;
            }
            var weaponRt = weaponTr.GetComponent<RectTransform>();
            if (weaponRt != null)
            {
                weaponRt.anchorMin = new Vector2(0.5f, 0.5f);
                weaponRt.anchorMax = new Vector2(0.5f, 0.5f);
                weaponRt.pivot = new Vector2(0.5f, 0.5f);
                weaponRt.anchoredPosition = new Vector2(24, 8);
                weaponRt.sizeDelta = new Vector2(36, 36);
            }
            characterWeaponIcon = weaponTr.GetComponent<Image>();
            if (characterWeaponIcon != null)
            {
                characterWeaponIcon.preserveAspect = true;
                characterWeaponIcon.raycastTarget = false;
            }

            // 8. Pet Companion Floating Overlay
            var petTr = characterPreviewRoot.transform.Find("PetOverlay");
            if (petTr == null)
            {
                var petGo = new GameObject("PetOverlay", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                petGo.transform.SetParent(characterPreviewRoot.transform, false);
                petTr = petGo.transform;
            }
            var petRt = petTr.GetComponent<RectTransform>();
            if (petRt != null)
            {
                petRt.anchorMin = new Vector2(0.5f, 0.5f);
                petRt.anchorMax = new Vector2(0.5f, 0.5f);
                petRt.pivot = new Vector2(0.5f, 0.5f);
                petRt.anchoredPosition = new Vector2(-26, 26);
                petRt.sizeDelta = new Vector2(26, 26);
            }
            characterPetOverlay = petTr.GetComponent<Image>();
            if (characterPetOverlay != null)
            {
                characterPetOverlay.preserveAspect = true;
                characterPetOverlay.raycastTarget = false;
                characterPetOverlay.sprite = Resources.Load<Sprite>("Sprites/companion_pet");
                characterPetOverlay.color = Color.white;
                characterPetOverlay.gameObject.SetActive(false);
            }

            // 9. Label (Class & Level)
            var labelTr = characterPreviewRoot.transform.Find("Label");
            if (labelTr == null)
            {
                var labelGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
                labelGo.transform.SetParent(characterPreviewRoot.transform, false);
                labelTr = labelGo.transform;
            }
            var labelRt = labelTr.GetComponent<RectTransform>();
            if (labelRt != null)
            {
                labelRt.anchorMin = new Vector2(0.5f, 0.5f);
                labelRt.anchorMax = new Vector2(0.5f, 0.5f);
                labelRt.pivot = new Vector2(0.5f, 0.5f);
                labelRt.anchoredPosition = new Vector2(0, -58);
                labelRt.sizeDelta = new Vector2(90, 24);
            }
            characterTitleText = labelTr.GetComponent<TextMeshProUGUI>();
            if (characterTitleText != null)
            {
                characterTitleText.alignment = TextAlignmentOptions.Center;
                characterTitleText.fontSize = UIFontConfig.INV_SLOT_STACK_FONT_SIZE;
                characterTitleText.fontStyle = FontStyles.Bold;
                characterTitleText.raycastTarget = false;
            }
        }

        private void UpdateCharacterPreview(RunState run)
        {
            EnsureCharacterPreview();
            if (characterPreviewRoot == null || run == null) return;

            // 1. Hero Base (Row 1: Idle)
            if (characterAvatarImage != null)
            {
                EnsurePreviewIdleSprites();
                if (_previewIdleSprites[0] != null)
                {
                    characterAvatarImage.sprite = _previewIdleSprites[0];
                }
                characterAvatarImage.color = Color.white;
            }

            // 2. Equipped Weapon
            if (characterWeaponIcon != null)
            {
                if (run.equippedWeapon != null)
                {
                    characterWeaponIcon.gameObject.SetActive(true);
                    if (run.equippedWeapon.kind == WeaponKind.BOW || run.equippedWeapon.kind == WeaponKind.CROSSBOW)
                        characterWeaponIcon.sprite = Resources.Load<Sprite>("Sprites/weapon_bow");
                    else if (run.equippedWeapon.kind == WeaponKind.WAND || run.equippedWeapon.kind == WeaponKind.STAFF)
                        characterWeaponIcon.sprite = Resources.Load<Sprite>("Sprites/weapon_wand");
                    else
                        characterWeaponIcon.sprite = Resources.Load<Sprite>("Sprites/weapon_sword");

                    characterWeaponIcon.color = Color.white;
                }
                else
                {
                    characterWeaponIcon.gameObject.SetActive(false);
                }
            }

            // 3. Headgear Overlay
            if (characterHeadOverlay != null)
            {
                bool hasHead = run.equippedGear.TryGetValue(EquipmentSlot.HEAD, out var headGear) && headGear != null;
                characterHeadOverlay.gameObject.SetActive(hasHead);
                if (hasHead)
                {
                    characterHeadOverlay.sprite = Resources.Load<Sprite>("Sprites/gear_head");
                    characterHeadOverlay.color = GetRarityColor(headGear.rarity);
                }
            }

            // 4. Chest Overlay
            if (characterChestOverlay != null)
            {
                bool hasChest = run.equippedGear.TryGetValue(EquipmentSlot.CHEST, out var chestGear) && chestGear != null;
                characterChestOverlay.gameObject.SetActive(hasChest);
                if (hasChest)
                {
                    characterChestOverlay.sprite = Resources.Load<Sprite>("Sprites/gear_chest");
                    characterChestOverlay.color = GetRarityColor(chestGear.rarity);
                }
            }

            // 5. Boots Overlay
            if (characterBootsOverlay != null)
            {
                bool hasBoots = run.equippedGear.TryGetValue(EquipmentSlot.BOOTS, out var bootsGear) && bootsGear != null;
                characterBootsOverlay.gameObject.SetActive(hasBoots);
                if (hasBoots)
                {
                    characterBootsOverlay.sprite = Resources.Load<Sprite>("Sprites/gear_boots");
                    characterBootsOverlay.color = GetRarityColor(bootsGear.rarity);
                }
            }

            // 6. Accessory Aura Overlay
            if (characterAuraOverlay != null)
            {
                bool hasAcc = run.equippedGear.TryGetValue(EquipmentSlot.ACCESSORY, out var accGear) && accGear != null;
                characterAuraOverlay.gameObject.SetActive(hasAcc);
                if (hasAcc)
                {
                    characterAuraOverlay.sprite = Resources.Load<Sprite>("Sprites/gear_ring");
                    var c = GetRarityColor(accGear.rarity);
                    characterAuraOverlay.color = new Color(c.r, c.g, c.b, 0.45f);
                }
            }

            // 7. Pet Overlay
            if (characterPetOverlay != null)
            {
                bool hasPet = run.equippedPets != null && run.equippedPets[0] != null;
                characterPetOverlay.gameObject.SetActive(hasPet);
                if (hasPet)
                {
                    var p = run.equippedPets[0];
                    var ps = Resources.Load<Sprite>($"Sprites/{p.id}");
                    characterPetOverlay.sprite = ps ?? Resources.Load<Sprite>("Sprites/companion_pet");
                    characterPetOverlay.color = Color.white;
                }
            }

            // 8. Class Title & Level
            if (characterTitleText != null)
            {
                characterTitleText.text = $"<color=#FFCC00><b>HIỆP SĨ TOA TÀU</b></color>\n<size=9><color=#66CCFF>CẤP {run.level}</color></size>";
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

        private void AlignSlot(InventorySlotUI slot, Vector2 pos)
        {
            if (slot == null) return;
            var rt = slot.GetComponent<RectTransform>();
            if (rt != null)
            {
                rt.anchorMin = new Vector2(0.5f, 0.5f);
                rt.anchorMax = new Vector2(0.5f, 0.5f);
                rt.pivot = new Vector2(0.5f, 0.5f);
                rt.anchoredPosition = pos;
                rt.sizeDelta = new Vector2(54, 54);
                rt.localScale = Vector3.one;
            }

            var label = slot.transform.Find("Label");
            if (label != null)
            {
                var lrt = label.GetComponent<RectTransform>();
                if (lrt != null)
                {
                    lrt.anchorMin = new Vector2(0.5f, 1f);
                    lrt.anchorMax = new Vector2(0.5f, 1f);
                    lrt.pivot = new Vector2(0.5f, 0f);
                    lrt.anchoredPosition = new Vector2(0, 2);
                    lrt.sizeDelta = new Vector2(64, 14);
                }
                var ltmp = label.GetComponent<TextMeshProUGUI>();
                if (ltmp != null)
                {
                    ltmp.fontSize = UIFontConfig.INV_SLOT_STACK_FONT_SIZE;
                    ltmp.fontStyle = FontStyles.Bold;
                    ltmp.alignment = TextAlignmentOptions.Center;
                    if (GameFontManager.VietnameseFont != null) ltmp.font = GameFontManager.VietnameseFont;
                }
            }
        }

        // === DRAG & DROP SYSTEM ===

        public void StartDragging(InventorySlotUI source)
        {
            _dragSourceSlot = source;
            if (dragGhost != null)
            {
                dragGhost.SetActive(true);
                dragGhost.transform.position = Input.mousePosition;
                if (dragGhostIcon != null && source != null && source.itemIcon != null)
                {
                    dragGhostIcon.sprite = source.itemIcon.sprite;
                    dragGhostIcon.color = source.itemIcon.color;
                    dragGhostIcon.gameObject.SetActive(true);
                }
            }
        }

        public void UpdateDragging(Vector2 position)
        {
            if (dragGhost != null)
            {
                dragGhost.transform.position = position;
            }
        }

        public void EndDragging(PointerEventData eventData)
        {
            if (dragGhost != null) dragGhost.SetActive(false);
            if (_dragSourceSlot == null || _dragSourceSlot.CurrentItem == null) return;

            var targetSlot = eventData.pointerEnter?.GetComponentInParent<InventorySlotUI>();
            if (targetSlot != null && targetSlot != _dragSourceSlot)
            {
                HandleDrop(_dragSourceSlot, targetSlot);
            }
            else
            {
                // Kiểm tra nếu kéo thả ra khỏi phạm vi panel túi đồ -> Vứt bỏ vật phẩm xuống đất
                bool isOutside = true;
                if (panelRoot != null)
                {
                    var panelRt = panelRoot.GetComponent<RectTransform>();
                    if (panelRt != null)
                    {
                        isOutside = !RectTransformUtility.RectangleContainsScreenPoint(panelRt, eventData.position, eventData.pressEventCamera);
                    }
                }

                if (isOutside)
                {
                    var player = PlayerController2D.Instance;
                    if (player != null)
                    {
                        Vector2 dropPos = (Vector2)player.transform.position + new Vector2(Random.Range(-0.8f, 0.8f), Random.Range(-0.8f, 0.8f));
                        LootDropManager.Instance?.SpawnFloorItem(dropPos, _dragSourceSlot.CurrentItem);
                        HUDManager.Instance?.ShowWaveBanner($"ĐÃ VỨT BỎ: {_dragSourceSlot.CurrentItem.GetName()} XUỐNG SÀN!");
                        RemoveItemFromSlot(_dragSourceSlot);
                    }
                }
            }

            _dragSourceSlot = null;
            RefreshUI();
        }

        private void HandleDrop(InventorySlotUI src, InventorySlotUI dst)
        {
            var run = PlayerController2D.Instance?.Run;
            if (run == null || src.CurrentItem == null) return;

            var srcItem = src.CurrentItem;
            var dstItem = dst.CurrentItem;

            // 1. Kéo Rune vào Vũ khí hoặc Trang bị -> Gắn Rune!
            if (srcItem.kind == ItemKind.RUNE && srcItem.rune != null)
            {
                if (dstItem != null && dstItem.kind == ItemKind.WEAPON && dstItem.weapon != null)
                {
                    if (run.SocketRuneToWeapon(dstItem.weapon, srcItem.rune))
                    {
                        ConsumeSourceRune(src);
                        return;
                    }
                }
                else if (dstItem != null && dstItem.kind == ItemKind.GEAR && dstItem.gear != null)
                {
                    if (run.SocketRuneToGear(dstItem.gear, srcItem.rune))
                    {
                        ConsumeSourceRune(src);
                        return;
                    }
                }
            }

            // 2. Kéo Thức ăn vào Pet -> Cho Pet ăn nâng cấp chỉ số!
            if (srcItem.kind == ItemKind.PET_FOOD && srcItem.petFood != null && dst.isPetSlot)
            {
                var targetPet = run.equippedPets[dst.petSlotIndex];
                if (targetPet != null)
                {
                    ApplyFoodToPet(targetPet, srcItem.petFood);
                    ConsumeSourceFood(src);
                    PlayerController2D.Instance.UpdatePetCompanions();
                    return;
                }
            }

            // 3. Ghép vũ khí giống nhau (Weapon Fusion)
            if (srcItem.kind == ItemKind.WEAPON && dstItem != null && dstItem.kind == ItemKind.WEAPON)
            {
                if (WeaponDatabase.CanFuseWeapons(srcItem.weapon, dstItem.weapon))
                {
                    var fusion = WeaponDatabase.FuseWeapons(srcItem.weapon, dstItem.weapon);
                    if (fusion != null)
                    {
                        RemoveItemFromSlot(src);
                        if (dst.isEquipmentSlot && dst.equipmentSlot == EquipmentSlot.WEAPON)
                        {
                            run.SetWeapon(fusion.newWeapon);
                        }
                        else if (dst.slotIndex >= 0 && dst.slotIndex < run.inventory.Count)
                        {
                            run.inventory[dst.slotIndex] = InventoryItemInstance.CreateWeapon(fusion.newWeapon);
                        }
                        dst.SetItem(InventoryItemInstance.CreateWeapon(fusion.newWeapon));

                        foreach (var leftover in fusion.leftoverRunes)
                        {
                            var rInst = InventoryItemInstance.CreateRune(leftover);
                            if (!run.AddToInventory(rInst) && PlayerController2D.Instance != null)
                            {
                                LootDropManager.Instance?.SpawnFloorItem(PlayerController2D.Instance.transform.position, rInst);
                            }
                        }
                        HUDManager.Instance?.ShowWaveBanner($"NÂNG CẤP VŨ KHÍ THÀNH CÔNG: {fusion.newWeapon.weaponName} [{fusion.newWeapon.rarity}]!");
                        RefreshUI();
                        return;
                    }
                }
            }

            // 3b. Ghép trang bị giống nhau (Equipment Fusion)
            if (srcItem.kind == ItemKind.GEAR && dstItem != null && dstItem.kind == ItemKind.GEAR)
            {
                if (EquipmentDatabase.CanFuseEquipment(srcItem.gear, dstItem.gear))
                {
                    var fusion = EquipmentDatabase.FuseEquipment(srcItem.gear, dstItem.gear);
                    if (fusion != null)
                    {
                        RemoveItemFromSlot(src);
                        if (dst.isEquipmentSlot && dst.equipmentSlot == fusion.newGear.slot)
                        {
                            run.EquipGear(fusion.newGear);
                        }
                        else if (dst.slotIndex >= 0 && dst.slotIndex < run.inventory.Count)
                        {
                            run.inventory[dst.slotIndex] = InventoryItemInstance.CreateGear(fusion.newGear);
                        }
                        dst.SetItem(InventoryItemInstance.CreateGear(fusion.newGear));

                        foreach (var leftover in fusion.leftoverRunes)
                        {
                            var rInst = InventoryItemInstance.CreateRune(leftover);
                            if (!run.AddToInventory(rInst) && PlayerController2D.Instance != null)
                            {
                                LootDropManager.Instance?.SpawnFloorItem(PlayerController2D.Instance.transform.position, rInst);
                            }
                        }
                        HUDManager.Instance?.ShowWaveBanner($"NÂNG CẤP TRANG BỊ THÀNH CÔNG: {fusion.newGear.equipmentName} [{fusion.newGear.rarity}]!");
                        RefreshUI();
                        return;
                    }
                }
            }

            // 4. Ghép Pet giống nhau (Pet Fusion)
            if (srcItem.kind == ItemKind.PET && dstItem != null && dstItem.kind == ItemKind.PET)
            {
                if (PetDatabase.CanFusePets(srcItem.pet, dstItem.pet))
                {
                    var fusedPet = PetDatabase.FusePets(srcItem.pet, dstItem.pet);
                    if (fusedPet != null)
                    {
                        RemoveItemFromSlot(src);
                        dst.SetItem(InventoryItemInstance.CreatePet(fusedPet));
                        HUDManager.Instance?.ShowWaveBanner($"NÂNG CẤP THÚ CƯNG THÀNH CÔNG: {fusedPet.petName} [{fusedPet.rarity}]!");
                        PlayerController2D.Instance.UpdatePetCompanions();
                        return;
                    }
                }
            }

            // 4b. Ghép Túi Đồ giống nhau (Bag Fusion)
            if (srcItem.kind == ItemKind.BAG && dstItem != null && dstItem.kind == ItemKind.BAG)
            {
                if (EquipmentDatabase.CanFuseBags(srcItem.bag, dstItem.bag))
                {
                    var fusedBag = EquipmentDatabase.FuseBags(srcItem.bag, dstItem.bag);
                    if (fusedBag != null)
                    {
                        RemoveItemFromSlot(src);
                        if (dst.isEquipmentSlot && dst.equipmentSlot == EquipmentSlot.BAG)
                        {
                            run.EquipBag(fusedBag);
                        }
                        else if (dst.slotIndex >= 0 && dst.slotIndex < run.inventory.Count)
                        {
                            run.inventory[dst.slotIndex] = InventoryItemInstance.CreateBag(fusedBag);
                        }
                        dst.SetItem(InventoryItemInstance.CreateBag(fusedBag));
                        HUDManager.Instance?.ShowWaveBanner($"NÂNG CẤP TÚI ĐỒ THÀNH CÔNG: {fusedBag.name} [{fusedBag.rarity}]!");
                        RefreshUI();
                        return;
                    }
                }
            }

            // 5. Kéo từ Ba lô vào Ô Trang bị (EQUIP)
            if (!src.isEquipmentSlot && !src.isPetSlot && dst.isEquipmentSlot)
            {
                if (dst.equipmentSlot == EquipmentSlot.WEAPON && srcItem.kind == ItemKind.WEAPON)
                {
                    var oldWeapon = run.equippedWeapon;
                    run.SetWeapon(srcItem.weapon);
                    if (src.slotIndex >= 0 && src.slotIndex < run.inventory.Count)
                    {
                        run.inventory[src.slotIndex] = oldWeapon != null ? InventoryItemInstance.CreateWeapon(oldWeapon) : null;
                    }
                }
                else if (srcItem.kind == ItemKind.GEAR && srcItem.gear != null && srcItem.gear.slot == dst.equipmentSlot)
                {
                    run.equippedGear.TryGetValue(dst.equipmentSlot, out var oldGear);
                    run.EquipGear(srcItem.gear);
                    if (src.slotIndex >= 0 && src.slotIndex < run.inventory.Count)
                    {
                        run.inventory[src.slotIndex] = oldGear != null ? InventoryItemInstance.CreateGear(oldGear) : null;
                    }
                }
                else if (srcItem.kind == ItemKind.BAG && dst.equipmentSlot == EquipmentSlot.BAG)
                {
                    var oldBag = run.equippedBag;
                    run.EquipBag(srcItem.bag);
                    if (src.slotIndex >= 0 && src.slotIndex < run.inventory.Count)
                    {
                        run.inventory[src.slotIndex] = oldBag != null ? InventoryItemInstance.CreateBag(oldBag) : null;
                    }
                }
                return;
            }

            // 6. Kéo từ Ba lô vào Ô Pet (EQUIP PET)
            if (!src.isEquipmentSlot && !src.isPetSlot && dst.isPetSlot && srcItem.kind == ItemKind.PET)
            {
                var oldPet = run.equippedPets[dst.petSlotIndex];
                run.EquipPet(srcItem.pet, dst.petSlotIndex);
                if (src.slotIndex >= 0 && src.slotIndex < run.inventory.Count)
                {
                    run.inventory[src.slotIndex] = oldPet != null ? InventoryItemInstance.CreatePet(oldPet) : null;
                }
                PlayerController2D.Instance.UpdatePetCompanions();
                return;
            }

            // 7. Kéo từ Ô Trang bị ra Ba lô (UNEQUIP)
            if (src.isEquipmentSlot && !dst.isEquipmentSlot && !dst.isPetSlot)
            {
                if (dstItem == null)
                {
                    // Ô ba lô trống -> tháo trang bị đặt vào ô đó
                    if (src.equipmentSlot == EquipmentSlot.WEAPON) run.SetWeapon(null);
                    else if (src.equipmentSlot == EquipmentSlot.BAG) { run.equippedBag = null; run.RecalculateStats(); }
                    else run.UnequipGear(src.equipmentSlot);

                    if (dst.slotIndex >= 0 && dst.slotIndex < run.inventory.Count)
                    {
                        run.inventory[dst.slotIndex] = srcItem;
                    }
                }
                else
                {
                    // Ô ba lô có vật phẩm: nếu hợp lệ thì đổi chỗ (hoán đổi)
                    if (src.equipmentSlot == EquipmentSlot.WEAPON && dstItem.kind == ItemKind.WEAPON)
                    {
                        run.SetWeapon(dstItem.weapon);
                        run.inventory[dst.slotIndex] = srcItem;
                    }
                    else if (dstItem.kind == ItemKind.GEAR && dstItem.gear != null && dstItem.gear.slot == src.equipmentSlot)
                    {
                        run.EquipGear(dstItem.gear);
                        run.inventory[dst.slotIndex] = srcItem;
                    }
                    else if (src.equipmentSlot == EquipmentSlot.BAG && dstItem.kind == ItemKind.BAG)
                    {
                        run.EquipBag(dstItem.bag);
                        run.inventory[dst.slotIndex] = srcItem;
                    }
                }
                return;
            }

            // 8. Kéo từ Ô Pet ra Ba lô (UNEQUIP PET)
            if (src.isPetSlot && !dst.isEquipmentSlot && !dst.isPetSlot)
            {
                if (dstItem == null)
                {
                    run.UnequipPet(src.petSlotIndex);
                    if (dst.slotIndex >= 0 && dst.slotIndex < run.inventory.Count)
                    {
                        run.inventory[dst.slotIndex] = srcItem;
                    }
                    PlayerController2D.Instance.UpdatePetCompanions();
                }
                else if (dstItem.kind == ItemKind.PET)
                {
                    run.EquipPet(dstItem.pet, src.petSlotIndex);
                    run.inventory[dst.slotIndex] = srcItem;
                    PlayerController2D.Instance.UpdatePetCompanions();
                }
                return;
            }

            // 9. Hoán đổi 2 ô trong túi đồ
            if (!src.isEquipmentSlot && !src.isPetSlot && !dst.isEquipmentSlot && !dst.isPetSlot)
            {
                int sIdx = src.slotIndex;
                int dIdx = dst.slotIndex;
                if (sIdx >= 0 && dIdx >= 0 && sIdx < run.inventory.Count && dIdx < run.inventory.Count)
                {
                    var temp = run.inventory[sIdx];
                    run.inventory[sIdx] = run.inventory[dIdx];
                    run.inventory[dIdx] = temp;
                }
            }
        }

        private void ConsumeSourceRune(InventorySlotUI src)
        {
            if (src.slotIndex >= 0 && src.slotIndex < PlayerController2D.Instance.Run.inventory.Count)
            {
                var invItem = PlayerController2D.Instance.Run.inventory[src.slotIndex];
                if (invItem != null && invItem.rune != null)
                {
                    invItem.rune.count--;
                    if (invItem.rune.count <= 0)
                    {
                        PlayerController2D.Instance.Run.inventory[src.slotIndex] = null;
                    }
                }
            }
        }

        private void ConsumeSourceFood(InventorySlotUI src)
        {
            if (src.slotIndex >= 0 && src.slotIndex < PlayerController2D.Instance.Run.inventory.Count)
            {
                var invItem = PlayerController2D.Instance.Run.inventory[src.slotIndex];
                if (invItem != null && invItem.petFood != null)
                {
                    invItem.petFood.count--;
                    if (invItem.petFood.count <= 0)
                    {
                        PlayerController2D.Instance.Run.inventory[src.slotIndex] = null;
                    }
                }
            }
        }

        private void RemoveItemFromSlot(InventorySlotUI slot)
        {
            var run = PlayerController2D.Instance.Run;
            if (slot.isEquipmentSlot)
            {
                if (slot.equipmentSlot == EquipmentSlot.WEAPON) run.SetWeapon(null);
                else run.UnequipGear(slot.equipmentSlot);
            }
            else if (slot.isPetSlot)
            {
                run.UnequipPet(slot.petSlotIndex);
            }
            else if (slot.slotIndex >= 0 && slot.slotIndex < run.inventory.Count)
            {
                run.inventory[slot.slotIndex] = null;
            }
        }

        private void ApplyFoodToPet(PetItemInstance pet, PetFoodItemInstance food)
        {
            if (pet.buffs == null) pet.buffs = new PetBuffs();
            switch (food.effectType)
            {
                case "damage": pet.buffs.damageMul += food.effectValue; break;
                case "cooldown": pet.buffs.cooldownMul = Mathf.Max(0.25f, pet.buffs.cooldownMul - food.effectValue); break;
                case "range": pet.buffs.rangeBonus += food.effectValue; break;
                case "crit": pet.buffs.critBonus += food.effectValue; break;
            }
        }

        public void OnRightClickSlot(InventorySlotUI slot)
        {
            if (slot.CurrentItem == null) return;

            // 1. Shift + Chuột phải: Ném vật phẩm ra sàn ngay lập tức
            if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
            {
                var player = PlayerController2D.Instance;
                if (player != null)
                {
                    Vector2 dropPos = (Vector2)player.transform.position + new Vector2(Random.Range(-1.2f, 1.2f), Random.Range(-1.2f, 1.2f));
                    LootDropManager.Instance?.SpawnFloorItem(dropPos, slot.CurrentItem);
                    HUDManager.Instance?.ShowWaveBanner($"ĐÃ NÉM: {slot.CurrentItem.GetName()} RA SÀN!");
                    RemoveItemFromSlot(slot);
                    RefreshUI();
                    return;
                }
            }

            // 2. Chuột phải thông thường: Tháo rune từ vũ khí hoặc trang bị
            var run = PlayerController2D.Instance?.Run;
            if (run == null) return;

            if (slot.CurrentItem.kind == ItemKind.WEAPON && slot.CurrentItem.weapon != null)
            {
                if (slot.CurrentItem.weapon.socketedRunes.Count > 0)
                {
                    var unsocketed = run.UnsocketRuneFromWeapon(slot.CurrentItem.weapon, slot.CurrentItem.weapon.socketedRunes.Count - 1);
                    if (unsocketed != null) run.AddToInventory(InventoryItemInstance.CreateRune(unsocketed));
                }
            }
            else if (slot.CurrentItem.kind == ItemKind.GEAR && slot.CurrentItem.gear != null)
            {
                if (slot.CurrentItem.gear.socketedRunes.Count > 0)
                {
                    var unsocketed = run.UnsocketRuneFromGear(slot.CurrentItem.gear, slot.CurrentItem.gear.socketedRunes.Count - 1);
                    if (unsocketed != null) run.AddToInventory(InventoryItemInstance.CreateRune(unsocketed));
                }
            }
            RefreshUI();
        }

        public void OnLeftClickSlot(InventorySlotUI slot)
        {
            var run = PlayerController2D.Instance?.Run;
            if (run == null || slot.CurrentItem == null) return;

            var item = slot.CurrentItem;

            if (slot.isEquipmentSlot)
            {
                // Tháo trang bị về túi đồ
                if (slot.equipmentSlot == EquipmentSlot.WEAPON)
                {
                    var oldW = run.equippedWeapon;
                    run.SetWeapon(null);
                    if (oldW != null) run.AddToInventory(InventoryItemInstance.CreateWeapon(oldW));
                }
                else if (slot.equipmentSlot == EquipmentSlot.BAG)
                {
                    // Túi đồ đang trang bị: Giữ nguyên cố định trên người để duy trì dung tích kho đồ
                }
                else
                {
                    var oldG = run.UnequipGear(slot.equipmentSlot);
                    if (oldG != null) run.AddToInventory(InventoryItemInstance.CreateGear(oldG));
                }
            }
            else if (slot.isPetSlot)
            {
                // Tháo Pet về túi đồ
                var oldPet = run.UnequipPet(slot.petSlotIndex);
                if (oldPet != null) run.AddToInventory(InventoryItemInstance.CreatePet(oldPet));
                PlayerController2D.Instance.UpdatePetCompanions();
            }
            else
            {
                // Nhấn vào ô trong ba lô -> Tự động trang bị vào ô phù hợp
                if (item.kind == ItemKind.WEAPON && item.weapon != null)
                {
                    var oldW = run.equippedWeapon;
                    run.SetWeapon(item.weapon);
                    run.inventory[slot.slotIndex] = oldW != null ? InventoryItemInstance.CreateWeapon(oldW) : null;
                }
                else if (item.kind == ItemKind.GEAR && item.gear != null)
                {
                    run.equippedGear.TryGetValue(item.gear.slot, out var oldGear);
                    run.EquipGear(item.gear);
                    run.inventory[slot.slotIndex] = oldGear != null ? InventoryItemInstance.CreateGear(oldGear) : null;
                }
                else if (item.kind == ItemKind.BAG && item.bag != null)
                {
                    var oldBag = run.equippedBag;
                    run.EquipBag(item.bag);
                    run.inventory[slot.slotIndex] = oldBag != null ? InventoryItemInstance.CreateBag(oldBag) : null;
                }
                else if (item.kind == ItemKind.PET && item.pet != null)
                {
                    int petIdx = -1;
                    for (int i = 0; i < GameConstants.MAX_EQUIPPED_PETS; i++)
                    {
                        if (run.equippedPets[i] == null) { petIdx = i; break; }
                    }
                    if (petIdx == -1) petIdx = 0;

                    var oldPet = run.equippedPets[petIdx];
                    run.EquipPet(item.pet, petIdx);
                    run.inventory[slot.slotIndex] = oldPet != null ? InventoryItemInstance.CreatePet(oldPet) : null;
                    PlayerController2D.Instance.UpdatePetCompanions();
                }
            }
            RefreshUI();
        }

        public void ShowTooltip(InventoryItemInstance item)
        {
            if (tooltipRoot == null || item == null) return;
            tooltipRoot.SetActive(true);

            if (tooltipTitle != null)
            {
                tooltipTitle.fontSize = UIFontConfig.INV_TOOLTIP_TITLE_FONT_SIZE;
                if (GameFontManager.VietnameseFont != null) tooltipTitle.font = GameFontManager.VietnameseFont;
                tooltipTitle.text = $"{item.GetName()} [{item.GetRarity()}]";
            }

            if (tooltipDesc != null)
            {
                tooltipDesc.fontSize = UIFontConfig.INV_TOOLTIP_DESC_FONT_SIZE;
                if (GameFontManager.VietnameseFont != null) tooltipDesc.font = GameFontManager.VietnameseFont;
                string desc = "";
                if (item.kind == ItemKind.WEAPON && item.weapon != null)
                {
                    desc = $"Độ bền: {item.weapon.durability}/{item.weapon.maxDurability}\n" +
                           $"Sát thương: {item.weapon.stats.damage}\n" +
                           $"Runes đã gắn: {item.weapon.socketedRunes.Count}/{GameConstants.GetMaxRuneSockets(item.weapon.rarity)}";
                    if (item.weapon.rarity == Rarity.LEGENDARY && item.weapon.activeSkill != null)
                    {
                        desc += $"\n<color=#FCD34D>[Tuyệt Kỹ Chuột Phải]: {item.weapon.activeSkill.name}</color>\n{item.weapon.activeSkill.description}";
                    }
                    if (item.weapon.rarity == Rarity.LEGENDARY && item.weapon.passiveSkill != null)
                    {
                        desc += $"\n<color=#A7F3D0>[Nội Tại Huyền Thoại]: {item.weapon.passiveSkill.name}</color>\n{item.weapon.passiveSkill.description}";
                    }
                }
                else if (item.kind == ItemKind.GEAR && item.gear != null)
                {
                    desc = $"Độ bền: {item.gear.durability}/{item.gear.maxDurability}\n" +
                           $"Runes đã gắn: {item.gear.socketedRunes.Count}/{GameConstants.GetMaxRuneSockets(item.gear.rarity)}";
                    if (item.gear.rarity == Rarity.LEGENDARY && item.gear.passiveSkill != null)
                    {
                        desc += $"\n<color=#A7F3D0>[Kỹ Năng Bị Động]: {item.gear.passiveSkill.name}</color>\n{item.gear.passiveSkill.description}";
                    }
                    if (item.gear.rarity == Rarity.LEGENDARY && item.gear.activeSkill != null)
                    {
                        desc += $"\n<color=#FCD34D>[Tuyệt Kỹ Kích Hoạt]: {item.gear.activeSkill.name}</color>\n{item.gear.activeSkill.description}";
                    }
                }
                else if (item.kind == ItemKind.RUNE && item.rune != null)
                {
                    desc = $"{item.rune.description}\nSố lượng: {item.rune.count}/10";
                }
                else if (item.kind == ItemKind.PET_FOOD && item.petFood != null)
                {
                    desc = $"{item.petFood.description}\nSố lượng: {item.petFood.count}/10";
                }
                else if (item.kind == ItemKind.PET && item.pet != null)
                {
                    desc = $"{item.pet.petName} ({item.pet.role})\n{item.pet.description}";
                }
                else if (item.kind == ItemKind.BAG && item.bag != null)
                {
                    desc = $"Dung tích: {item.bag.capacity} ô chứa\n" +
                           $"{item.bag.description}\n" +
                           $"Hiệu ứng: {item.bag.buffDesc}";
                }
                tooltipDesc.text = desc;
            }
        }

        public void HideTooltip()
        {
            if (tooltipRoot != null) tooltipRoot.SetActive(false);
        }

        // ==========================================
        // ROW 1 IDLE ANIMATION FOR INVENTORY PAPER DOLL
        // Cắt và cập nhật chính xác Row 1 (Idle breathing) thay vì nạp toàn bộ ảnh 12 nhân vật
        // ==========================================
        private void EnsurePreviewIdleSprites()
        {
            if (_hasPreviewSprites && _previewIdleSprites[0] != null) return;

            // 1. Thử lấy từ PlayerController2D nếu đã khởi tạo (đảm bảo đồng nhất tuyệt đối với nhân vật chiến đấu)
            if (PlayerController2D.Instance != null && PlayerController2D.Instance.IdleSprites != null && PlayerController2D.Instance.IdleSprites[0] != null)
            {
                for (int i = 0; i < 4; i++)
                {
                    if (PlayerController2D.Instance.IdleSprites[i] != null)
                    {
                        _previewIdleSprites[i] = PlayerController2D.Instance.IdleSprites[i];
                    }
                }
                if (_previewIdleSprites[0] != null)
                {
                    _hasPreviewSprites = true;
                    return;
                }
            }

            // 2. Thử nạp từ các slice đã cắt của SpriteSheet trong Resources
            var loadedSprites = Resources.LoadAll<Sprite>("Sprites/player");
            if (loadedSprites != null && loadedSprites.Length >= 4)
            {
                int count = 0;
                foreach (var s in loadedSprites)
                {
                    if (s == null) continue;
                    string sName = s.name.ToLower();
                    if (sName.Contains("idle"))
                    {
                        char last = sName[sName.Length - 1];
                        int idx = char.IsDigit(last) ? (int)char.GetNumericValue(last) : count;
                        if (idx >= 0 && idx < 4)
                        {
                            _previewIdleSprites[idx] = s;
                            count++;
                        }
                    }
                }
                if (_previewIdleSprites[0] != null)
                {
                    _hasPreviewSprites = true;
                    return;
                }
            }

            // 3. Failsafe: Tự động cắt lát trực tiếp Row 1 (Idle - Đứng thở, y = 64) từ Texture2D 128x96
            var tex = Resources.Load<Texture2D>("Sprites/player");
            if (tex == null)
            {
                var mainSprite = Resources.Load<Sprite>("Sprites/player");
                if (mainSprite != null) tex = mainSprite.texture;
            }

            if (tex != null && tex.width >= 128 && tex.height >= 96)
            {
                for (int i = 0; i < 4; i++)
                {
                    // Row 1 (Top row trong ảnh: y = 64, cell = 32x32)
                    _previewIdleSprites[i] = Sprite.Create(tex, new Rect(i * 32, 64, 32, 32), new Vector2(0.5f, 0.5f), 16f);
                    _previewIdleSprites[i].name = $"inventory_preview_idle_{i}";
                }
                _hasPreviewSprites = true;
            }
        }
    }
}
