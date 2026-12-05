using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.UI
{
    /// <summary>
    /// Bảng tên pixel trong thế giới game: nền tối, viền màu 2 lớp (mực + nhấn), chữ co giãn vừa khung.
    /// Dùng cho tên vật phẩm trên sàn, tên NPC, giá bục hàng và thẻ thông tin khi rê chuột.
    /// </summary>
    public sealed class WorldPlate : MonoBehaviour
    {
        private static Sprite _whiteSprite;
        private TextMeshPro _tmp;
        private SpriteRenderer _ink, _accent, _fill;
        private float _baseFont;
        private float _maxTextWidth;
        private bool _wrap;

        public float Width { get; private set; }
        public float Height { get; private set; }
        public TextMeshPro Text => _tmp;

        private static Sprite WhiteSprite
        {
            get
            {
                if (_whiteSprite == null)
                    _whiteSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
                return _whiteSprite;
            }
        }

        public static WorldPlate Create(Transform parent, string name, Vector3 localPos, int sortingOrder, float fontSize, float maxTextWidth, bool wrap = false)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var plate = go.AddComponent<WorldPlate>();
            plate.Build(sortingOrder, fontSize, maxTextWidth, wrap);
            return plate;
        }

        private SpriteRenderer MakeLayer(string n, int order)
        {
            var g = new GameObject(n);
            g.transform.SetParent(transform, false);
            var sr = g.AddComponent<SpriteRenderer>();
            sr.sprite = WhiteSprite;
            sr.sortingOrder = order;
            return sr;
        }

        private void Build(int sortingOrder, float fontSize, float maxTextWidth, bool wrap)
        {
            _baseFont = fontSize;
            _maxTextWidth = maxTextWidth;
            _wrap = wrap;

            _ink = MakeLayer("Ink", sortingOrder - 3);
            _accent = MakeLayer("Accent", sortingOrder - 2);
            _fill = MakeLayer("Fill", sortingOrder - 1);

            var t = new GameObject("Text");
            t.transform.SetParent(transform, false);
            _tmp = t.AddComponent<TextMeshPro>();
            if (GameFontManager.VietnameseFont != null) _tmp.font = GameFontManager.VietnameseFont;
            _tmp.enableWordWrapping = wrap;
            _tmp.overflowMode = TextOverflowModes.Overflow;
            _tmp.alignment = wrap ? TextAlignmentOptions.TopLeft : TextAlignmentOptions.Center;
            _tmp.fontSize = fontSize;
            _tmp.sortingOrder = sortingOrder;
            _tmp.richText = true;
            _tmp.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            _tmp.rectTransform.sizeDelta = new Vector2(maxTextWidth + 2f, 4f);
        }

        public void SetContent(string rich, Color fill, Color accent, float padX = 0.22f, float padY = 0.10f)
        {
            if (_tmp == null) return;
            _tmp.fontSize = _baseFont;
            _tmp.text = rich;

            float w, h;
            if (_wrap)
            {
                Vector2 pv = _tmp.GetPreferredValues(rich, _maxTextWidth, 0f);
                w = Mathf.Min(pv.x, _maxTextWidth) + 0.12f;
                h = pv.y + 0.04f;
                _tmp.rectTransform.sizeDelta = new Vector2(w, h);
            }
            else
            {
                _tmp.ForceMeshUpdate();
                float pw = _tmp.preferredWidth;
                if (pw > _maxTextWidth && pw > 0.01f)
                {
                    _tmp.fontSize = _baseFont * _maxTextWidth / pw;
                    _tmp.ForceMeshUpdate();
                    pw = _tmp.preferredWidth;
                }
                w = pw;
                h = _tmp.preferredHeight;
                _tmp.rectTransform.sizeDelta = new Vector2(w + 2f, h + 1f);
            }

            Width = w + padX * 2f;
            Height = h + padY * 2f;
            _tmp.rectTransform.anchoredPosition = Vector2.zero;

            _fill.color = fill;
            _accent.color = accent;
            _ink.color = new Color(0.03f, 0.04f, 0.08f, 1f);
            _fill.transform.localScale = new Vector3(Width, Height, 1f);
            _accent.transform.localScale = new Vector3(Width + 0.08f, Height + 0.08f, 1f);
            _ink.transform.localScale = new Vector3(Width + 0.17f, Height + 0.17f, 1f);
        }

        public void SetVisible(bool v)
        {
            if (gameObject.activeSelf != v) gameObject.SetActive(v);
        }
    }

    // ------------------------------------------------------------------
    // Rê chuột vào vật phẩm ngoài thế giới để xem mô tả
    // ------------------------------------------------------------------

    public interface IWorldHoverable
    {
        Vector3 HoverAnchor { get; }
        float HoverRadius { get; }
        InventoryItemInstance HoverItem { get; }
    }

    public static class WorldHover
    {
        private static readonly List<IWorldHoverable> _all = new List<IWorldHoverable>(32);
        private static WorldHoverDriver _driver;

        public static IReadOnlyList<IWorldHoverable> All => _all;

        public static void Register(IWorldHoverable h)
        {
            if (h != null && !_all.Contains(h)) _all.Add(h);
            if (_driver == null)
            {
                var go = new GameObject("[WorldHoverDriver]");
                _driver = go.AddComponent<WorldHoverDriver>();
            }
        }

        public static void Unregister(IWorldHoverable h)
        {
            _all.Remove(h);
        }
    }

    public sealed class WorldHoverDriver : MonoBehaviour
    {
        private WorldPlate _card;
        private IWorldHoverable _current;
        private string _lastKey;

        private void Update()
        {
            var cam = Camera.main;
            bool blocked = Time.timeScale <= 0f || cam == null ||
                           (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject());
            if (blocked) { HideCard(); return; }

            Vector3 m = cam.ScreenToWorldPoint(Input.mousePosition);
            m.z = 0f;

            IWorldHoverable best = null;
            float bestD = float.MaxValue;
            var list = WorldHover.All;
            for (int i = 0; i < list.Count; i++)
            {
                var h = list[i];
                if (h == null || h.HoverItem == null) continue;
                float d = Vector2.Distance(m, h.HoverAnchor);
                if (d <= h.HoverRadius && d < bestD) { best = h; bestD = d; }
            }

            if (best == null) { HideCard(); return; }
            ShowCard(best, cam);
        }

        private void ShowCard(IWorldHoverable h, Camera cam)
        {
            if (_card == null)
            {
                _card = WorldPlate.Create(transform, "HoverCard", Vector3.zero, 40, 1.5f, 4.6f, true);
            }

            var item = h.HoverItem;
            string key = item.GetHashCode() + ":" + item.GetName() + ":" + item.GetStackCount();
            if (_current != h || key != _lastKey)
            {
                _current = h;
                _lastKey = key;
                Color rc = ItemInfoFormatter.RarityColor(item.GetRarity());
                _card.SetContent(ItemInfoFormatter.BuildFull(item), new Color(0.04f, 0.06f, 0.11f, 0.97f), rc, 0.3f, 0.2f);
            }

            float halfH = cam.orthographicSize;
            float halfW = halfH * cam.aspect;
            Vector3 cpos = cam.transform.position;
            float x = h.HoverAnchor.x;
            float y = h.HoverAnchor.y + 1.15f + _card.Height * 0.5f;
            x = Mathf.Clamp(x, cpos.x - halfW + _card.Width * 0.5f + 0.2f, cpos.x + halfW - _card.Width * 0.5f - 0.2f);
            if (y + _card.Height * 0.5f > cpos.y + halfH - 0.2f)
                y = h.HoverAnchor.y - 1.0f - _card.Height * 0.5f;

            _card.transform.position = new Vector3(x, y, 0f);
            _card.SetVisible(true);
        }

        private void HideCard()
        {
            _current = null;
            if (_card != null) _card.SetVisible(false);
        }
    }
}
