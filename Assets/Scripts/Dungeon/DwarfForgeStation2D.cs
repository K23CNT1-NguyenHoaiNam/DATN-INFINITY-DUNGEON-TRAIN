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
        private WorldPlate _namePlate;
        private WorldPlate _promptPlate;
        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;
        private SpriteRenderer _sr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null)
            {
                _sr.sprite = RestCarriageVisuals.GetBlacksmithSprite();
                _sr.sortingOrder = 3;
            }
        }

        private void Start()
        {
            Color orange = new Color(0.98f, 0.58f, 0.2f, 1f);
            _namePlate = WorldPlate.Create(transform, "ForgeNamePlate", new Vector3(0f, 2.45f, 0f), 15, 2.0f, 4.6f);
            _namePlate.SetContent("<color=#FED7AA><b>LÒ RÈN NGƯỜI LÙN</b></color>", new Color(0.22f, 0.10f, 0.05f, 0.96f), orange);

            _promptPlate = WorldPlate.Create(transform, "ForgePromptPlate", new Vector3(0f, 3.15f, 0f), 15, 1.5f, 5.2f);
            _promptPlate.SetContent("<color=#FCD34D><b>[E]</b></color> Mở bảng Rèn và Dung hợp trang bị",
                new Color(0.04f, 0.06f, 0.11f, 0.96f), new Color(0.98f, 0.82f, 0.25f, 1f));
            _promptPlate.SetVisible(false);
        }

        private bool InteractPressed()
        {
            if (Input.GetKeyDown(KeyCode.E)) return true;
            return Input.GetKeyDown(KeyCode.F) && FloorItemPickup2D.InRangeCount == 0;
        }
        private void Update()
        {
            bool modalOpen = DwarfForgeUI.IsAnyOpen;
            if (_promptPlate != null) _promptPlate.SetVisible(_isPlayerInRange && !modalOpen && Time.timeScale > 0f);

            if (Time.timeScale <= 0f || modalOpen || DwarfForgeUI.WasClosedThisFrame) return;

            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (InteractPressed())
                {
                    InteractForge();
                }
            }
        }

        private void InteractForge()
        {
            if (_nearbyPlayer == null || _nearbyPlayer.Run == null) return;

            // Mở Bảng giao diện Rèn & Dung hợp Người Lùn
            DwarfForgeUI.Instance?.OpenForge(_nearbyPlayer);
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

        private void OnDisable()
        {
            _isPlayerInRange = false;
            _nearbyPlayer = null;
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            var p = collision.GetComponent<PlayerController2D>();
            if (p != null && p == _nearbyPlayer)
            {
                _isPlayerInRange = false;
                _nearbyPlayer = null;
                if (DwarfForgeUI.IsAnyOpen)
                {
                    DwarfForgeUI.Instance.CloseForge();
                }
            }
        }
    }
}
