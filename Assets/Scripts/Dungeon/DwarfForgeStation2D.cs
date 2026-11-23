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
            if (_sr != null)
            {
                _sr.sprite = RestCarriageVisuals.GetBlacksmithSprite();
                _sr.sortingOrder = 3;
            }
        }

        private void Start()
        {
            var promptObj = new GameObject("ForgePrompt");
            promptObj.transform.SetParent(transform, false);
            promptObj.transform.localPosition = new Vector3(0, 2.3f, 0);

            _promptTmp = promptObj.AddComponent<TextMeshPro>();
            _promptTmp.enableWordWrapping = false;
            _promptTmp.alignment = TextAlignmentOptions.Center;
            _promptTmp.fontSize = 3.2f;
            _promptTmp.lineSpacing = 12f;
            if (GameFontManager.VietnameseFont != null) _promptTmp.font = GameFontManager.VietnameseFont;
            _promptTmp.sortingOrder = 15;
            _promptTmp.outlineColor = Color.black;
            _promptTmp.outlineWidth = 0.25f;

            UpdatePrompt();
        }

        private void UpdatePrompt()
        {
            if (_promptTmp == null) return;
            _promptTmp.text = "<color=#FB923C><b>LÒ RÈN BẬC THẦY NGƯỜI LÙN</b></color>\n<size=2.2><color=#FCD34D>[E / F]</color> Mở Bảng Rèn & Dung Hợp Trang Bị</size>";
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

        private void OnTriggerExit2D(Collider2D collision)
        {
            var p = collision.GetComponent<PlayerController2D>();
            if (p != null && p == _nearbyPlayer)
            {
                _isPlayerInRange = false;
                _nearbyPlayer = null;
                if (DwarfForgeUI.Instance != null && DwarfForgeUI.Instance.IsOpen)
                {
                    DwarfForgeUI.Instance.CloseForge();
                }
            }
        }
    }
}
