using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;
using InfiniteDungeon.Entities;
using InfiniteDungeon.UI;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(Collider2D))]
    public class FloorItemPickup2D : MonoBehaviour, IWorldHoverable
    {
        public InventoryItemInstance itemData;
        private SpriteRenderer _spriteRenderer;
        private WorldPlate _plate;
        private Color _rarityColor = Color.white;

        // Số vật phẩm sàn đang nằm trong tầm nhặt của người chơi (để các NPC không cướp phím tương tác)
        public static int InRangeCount { get; private set; }
        private static readonly List<FloorItemPickup2D> Active = new List<FloorItemPickup2D>(32);
        private static int _layoutFrame = -1;

        public Vector3 HoverAnchor => transform.position;
        public float HoverRadius => 0.7f;
        public InventoryItemInstance HoverItem => itemData;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void OnEnable()
        {
            if (!Active.Contains(this)) Active.Add(this);
            WorldHover.Register(this);
        }

        private void OnDisable()
        {
            Active.Remove(this);
            WorldHover.Unregister(this);
            if (_isPlayerInRange)
            {
                _isPlayerInRange = false;
                InRangeCount = Mathf.Max(0, InRangeCount - 1);
            }
        }

        public void Initialize(InventoryItemInstance item)
        {
            itemData = item;
            if (item == null) return;

            _rarityColor = ItemInfoFormatter.RarityColor(item.GetRarity());

            Sprite itemSprite = item.GetIcon();
            if (_spriteRenderer != null)
            {
                if (itemSprite != null) _spriteRenderer.sprite = itemSprite;
                _spriteRenderer.color = Color.white;
                _spriteRenderer.sortingOrder = 3;
            }

            // Bảng tên pixel ngắn gọn (chỉ tên, mô tả hiện khi rê chuột)
            _plate = WorldPlate.Create(transform, "PickupLabel", new Vector3(0f, 0.55f, 0f), 15,
                UI.UIFontConfig.WORLD_FLOOR_ITEM_FONT_SIZE, 4.2f);
            RefreshPlate(false);

            // Hiệu ứng văng ra từ nguồn rơi (Drop pop arc)
            var rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                rb.drag = 4f;
            }
            rb.velocity = new Vector2(Random.Range(-1.6f, 1.6f), Random.Range(1.0f, 2.4f));
        }

        private bool _isPlayerInRange = false;
        private PlayerController2D _nearbyPlayer;
        private Vector3 _startPos;
        private float _bobOffset;
        private bool _hasStartPos = false;

        private void Update()
        {
            if (Time.timeScale <= 0f || itemData == null) return;

            var rb = GetComponent<Rigidbody2D>();
            if (rb != null && rb.velocity.sqrMagnitude > 0.04f)
            {
                _startPos = transform.position;
                return;
            }

            if (!_hasStartPos)
            {
                _startPos = transform.position;
                _bobOffset = Random.Range(0f, 6.28f);
                _hasStartPos = true;
                if (rb != null) rb.velocity = Vector2.zero;
            }

            // Subtle bobbing
            transform.position = _startPos + new Vector3(0, Mathf.Sin(Time.time * 3f + _bobOffset) * 0.06f, 0);

            if (_isPlayerInRange && _nearbyPlayer != null && _nearbyPlayer.IsAlive)
            {
                if (Input.GetKeyDown(KeyCode.F))
                {
                    AttemptPickup();
                }
            }
        }

        private void LateUpdate()
        {
            // Một vật phẩm duy nhất trong mỗi khung hình sẽ sắp xếp lại toàn bộ bảng tên để không đè lên nhau
            if (_layoutFrame == Time.frameCount) return;
            _layoutFrame = Time.frameCount;
            LayoutAllPlates();
        }

        private static readonly List<Rect> _placed = new List<Rect>(32);
        private static readonly List<FloorItemPickup2D> _sorted = new List<FloorItemPickup2D>(32);

        private static void LayoutAllPlates()
        {
            _sorted.Clear();
            for (int i = 0; i < Active.Count; i++)
            {
                var p = Active[i];
                if (p != null && p._plate != null) _sorted.Add(p);
            }
            _sorted.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));

            _placed.Clear();
            for (int i = 0; i < _sorted.Count; i++)
            {
                var p = _sorted[i];
                float w = p._plate.Width + 0.12f;
                float h = p._plate.Height + 0.08f;
                float cx = p.transform.position.x;
                float cy = p.transform.position.y + 0.55f;
                var r = new Rect(cx - w * 0.5f, cy - h * 0.5f, w, h);

                for (int guard = 0; guard < 14; guard++)
                {
                    bool moved = false;
                    for (int q = 0; q < _placed.Count; q++)
                    {
                        if (_placed[q].Overlaps(r))
                        {
                            r.y = _placed[q].yMax + 0.03f;
                            moved = true;
                        }
                    }
                    if (!moved) break;
                }

                _placed.Add(r);
                p._plate.transform.position = new Vector3(r.center.x, r.center.y, 0f);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player.IsAlive && !_isPlayerInRange)
            {
                _isPlayerInRange = true;
                _nearbyPlayer = player;
                InRangeCount++;
                RefreshPlate(true);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player == _nearbyPlayer && _isPlayerInRange)
            {
                _isPlayerInRange = false;
                _nearbyPlayer = null;
                InRangeCount = Mathf.Max(0, InRangeCount - 1);
                RefreshPlate(false);
            }
        }

        private void RefreshPlate(bool showPrompt)
        {
            if (_plate == null || itemData == null) return;
            string hex = ColorUtility.ToHtmlStringRGB(_rarityColor);
            string text = showPrompt
                ? $"<color=#FFE040><b>[F]</b></color> <color=#{hex}><b>{itemData.GetName()}</b></color>"
                : $"<color=#{hex}><b>{itemData.GetName()}</b></color>";
            _plate.SetContent(text, new Color(0.05f, 0.07f, 0.12f, 0.95f), _rarityColor);
        }

        private void AttemptPickup()
        {
            if (_nearbyPlayer == null || _nearbyPlayer.Run == null || itemData == null) return;

            bool added = _nearbyPlayer.Run.AddToInventory(itemData);
            if (added)
            {
                HUDManager.Instance?.ShowWaveBanner($"ĐÃ NHẶT: {itemData.GetName()}");
                Destroy(gameObject);
            }
            else
            {
                HUDManager.Instance?.ShowWaveBanner("TÚI ĐỒ ĐÃ ĐẦY! (PHÍM B ĐỂ MỞ)");
            }
        }
    }
}
