using UnityEngine;
using TMPro;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Database;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;
using InfiniteDungeon.UI;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(Collider2D))]
    public class DwarfForgeStation2D : MonoBehaviour
    {
        private TextMeshPro _promptTmp;
        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;
        private SpriteRenderer _sr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null && _sr.sprite == null)
            {
                Texture2D tex = new Texture2D(32, 28);
                Color anvilCol = new Color(0.2f, 0.22f, 0.26f);
                Color fireCol = new Color(1f, 0.45f, 0.05f);
                for (int y = 0; y < 28; y++)
                {
                    for (int x = 0; x < 32; x++)
                    {
                        tex.SetPixel(x, y, (x > 10 && x < 22 && y < 10) ? fireCol : anvilCol);
                    }
                }
                tex.Apply();
                _sr.sprite = Sprite.Create(tex, new Rect(0, 0, 32, 28), new Vector2(0.5f, 0.5f), 16f);
                _sr.sortingOrder = 2;
            }
        }

        private void Start()
        {
            var promptObj = new GameObject("ForgePrompt");
            promptObj.transform.SetParent(transform, false);
            promptObj.transform.localPosition = new Vector3(0, 1.45f, 0);

            _promptTmp = promptObj.AddComponent<TextMeshPro>();
            _promptTmp.enableWordWrapping = false;
            _promptTmp.alignment = TextAlignmentOptions.Center;
            _promptTmp.fontSize = UIFontConfig.WORLD_CHEST_PROMPT_FONT_SIZE;
            if (GameFontManager.VietnameseFont != null) _promptTmp.font = GameFontManager.VietnameseFont;
            _promptTmp.sortingOrder = 15;
            _promptTmp.outlineColor = Color.black;
            _promptTmp.outlineWidth = 0.25f;

            UpdatePrompt();
        }

        private void UpdatePrompt()
        {
            if (_promptTmp == null) return;
            _promptTmp.text = "<color=#F59E0B><b>LÒ RÈN NGƯỜI LÙN</b></color>\n<size=11><color=#FCD34D>[F]</color> Dung Hợp & Rèn Trang Bị Cổ Ngữ</size>";
        }

        private void Update()
        {
            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.E))
                {
                    InteractForge();
                }
            }
        }

        private void InteractForge()
        {
            var run = _nearbyPlayer?.Run;
            if (run == null) return;

            // 1. Kiểm tra dung hợp vũ khí trùng lặp trong túi đồ
            for (int i = 0; i < run.inventory.Count; i++)
            {
                var itemA = run.inventory[i];
                if (itemA == null || itemA.kind != ItemKind.WEAPON || itemA.weapon == null) continue;

                for (int j = i + 1; j < run.inventory.Count; j++)
                {
                    var itemB = run.inventory[j];
                    if (itemB == null || itemB.kind != ItemKind.WEAPON || itemB.weapon == null) continue;

                    if (WeaponDatabase.CanFuseWeapons(itemA.weapon, itemB.weapon))
                    {
                        var fusion = WeaponDatabase.FuseWeapons(itemA.weapon, itemB.weapon);
                        if (fusion != null)
                        {
                            run.inventory[i] = InventoryItemInstance.CreateWeapon(fusion.newWeapon);
                            run.inventory[j] = null;
                            TriggerForgeSuccess($"DUNG HỢP THÀNH CÔNG: {fusion.newWeapon.weaponName} [{fusion.newWeapon.rarity}]!");
                            return;
                        }
                    }
                }
            }

            // 2. Kiểm tra dung hợp trang bị (Giáp, Mũ, Giày) trùng lặp trong túi đồ
            for (int i = 0; i < run.inventory.Count; i++)
            {
                var itemA = run.inventory[i];
                if (itemA == null || itemA.kind != ItemKind.GEAR || itemA.gear == null) continue;

                for (int j = i + 1; j < run.inventory.Count; j++)
                {
                    var itemB = run.inventory[j];
                    if (itemB == null || itemB.kind != ItemKind.GEAR || itemB.gear == null) continue;

                    if (EquipmentDatabase.CanFuseEquipment(itemA.gear, itemB.gear))
                    {
                        var fusion = EquipmentDatabase.FuseEquipment(itemA.gear, itemB.gear);
                        if (fusion != null)
                        {
                            run.inventory[i] = InventoryItemInstance.CreateGear(fusion.newGear);
                            run.inventory[j] = null;
                            TriggerForgeSuccess($"DUNG HỢP TRANG BỊ: {fusion.newGear.equipmentName} [{fusion.newGear.rarity}]!");
                            return;
                        }
                    }
                }
            }

            // 3. Rèn trang bị mới bằng Nguyên liệu rèn (Mảnh Sắt Rèn, Lõi Aether, Đá Cổ Ngữ)
            int ironScrapIndex = run.inventory.FindIndex(it => it != null && it.kind == ItemKind.CRAFT_MATERIAL && it.craftMaterial != null && it.craftMaterial.id == "iron_scrap");
            int aetherCoreIndex = run.inventory.FindIndex(it => it != null && it.kind == ItemKind.CRAFT_MATERIAL && it.craftMaterial != null && it.craftMaterial.id == "aether_core");
            int forgeRuneIndex = run.inventory.FindIndex(it => it != null && it.kind == ItemKind.CRAFT_MATERIAL && it.craftMaterial != null && it.craftMaterial.id == "forge_rune");

            var rng = new System.Random();

            // Nếu có Đá Cổ Ngữ Lò Rèn: Rèn trang bị Sử Thi (Epic)
            if (forgeRuneIndex != -1)
            {
                ConsumeCraftMaterial(run, forgeRuneIndex);
                var epicGear = EquipmentDatabase.RollEquipmentOfRarity(rng, Rarity.EPIC);
                run.AddToInventory(InventoryItemInstance.CreateGear(epicGear));
                TriggerForgeSuccess($"RÈN THÀNH CÔNG: {epicGear.equipmentName} [SỬ THI]!");
                return;
            }

            // Nếu có Lõi Tinh Thể Aether: Rèn vũ khí Hiếm (Rare)
            if (aetherCoreIndex != -1)
            {
                ConsumeCraftMaterial(run, aetherCoreIndex);
                var rareWpn = WeaponDatabase.RollWeaponOfRarity(rng, Rarity.RARE);
                run.AddToInventory(InventoryItemInstance.CreateWeapon(rareWpn));
                TriggerForgeSuccess($"RÈN VŨ KHÍ: {rareWpn.weaponName} [HIẾM]!");
                return;
            }

            // Nếu có 2+ Mảnh Sắt Rèn: Rèn trang bị Thường/Không phổ biến
            if (ironScrapIndex != -1 && run.inventory[ironScrapIndex].craftMaterial.count >= 2)
            {
                run.inventory[ironScrapIndex].craftMaterial.count -= 2;
                if (run.inventory[ironScrapIndex].craftMaterial.count <= 0) run.inventory[ironScrapIndex] = null;

                var gear = EquipmentDatabase.RollEquipmentOfRarity(rng, Rarity.UNCOMMON);
                run.AddToInventory(InventoryItemInstance.CreateGear(gear));
                TriggerForgeSuccess($"RÈN GIÁP TỪ SẮT VỤN: {gear.equipmentName} [UNCOMMON]!");
                return;
            }

            FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, "CHƯA ĐỦ NGUYÊN LIỆU HOẶC ĐỒ TRÙNG ĐỂ RÈN!", Color.yellow);
        }

        private void ConsumeCraftMaterial(Systems.RunState run, int slotIndex)
        {
            var mat = run.inventory[slotIndex].craftMaterial;
            mat.count--;
            if (mat.count <= 0)
            {
                run.inventory[slotIndex] = null;
            }
        }

        private void TriggerForgeSuccess(string msg)
        {
            FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position + Vector3.up * 0.8f, msg, new Color(1f, 0.8f, 0.2f));
            HUDManager.Instance?.ShowWaveBanner(msg);
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var p = collision.GetComponent<PlayerController2D>();
            if (p != null && p.IsAlive)
            {
                _isPlayerInRange = true;
                _nearbyPlayer = p;
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            var p = collision.GetComponent<PlayerController2D>();
            if (p != null && p == _nearbyPlayer)
            {
                _isPlayerInRange = false;
                _nearbyPlayer = null;
            }
        }
    }
}
