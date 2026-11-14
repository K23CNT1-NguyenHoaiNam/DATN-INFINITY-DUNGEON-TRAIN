using UnityEngine;
using InfiniteDungeon.Entities;
using InfiniteDungeon.UI;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(BoxCollider2D), typeof(SpriteRenderer))]
    public class CarriageDoorTrigger2D : MonoBehaviour
    {
        public Sprite lockedSprite;
        public Sprite openSprite;

        private SpriteRenderer _sr;
        private BoxCollider2D _collider;
        private bool _isOpen = false;
        private bool _isTransitioning = false;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _collider = GetComponent<BoxCollider2D>();
            if (lockedSprite == null) lockedSprite = Resources.Load<Sprite>("Sprites/door_locked");
            if (openSprite == null) openSprite = Resources.Load<Sprite>("Sprites/door_open");
            _isTransitioning = false;
            SetDoorOpen(false);
        }

        private TMPro.TextMeshPro _doorPromptTmp;

        public void SetDoorOpen(bool open)
        {
            _isOpen = open;
            if (open)
            {
                _isTransitioning = false;
            }

            if (_sr != null)
            {
                if (open && openSprite != null) _sr.sprite = openSprite;
                else if (!open && lockedSprite != null) _sr.sprite = lockedSprite;
                _sr.color = Color.white;
            }

            if (_collider != null)
            {
                _collider.enabled = true;
                _collider.isTrigger = open;
            }

            if (open)
            {
                if (_doorPromptTmp == null)
                {
                    var pObj = new GameObject("DoorPrompt");
                    pObj.transform.SetParent(transform, false);
                    pObj.transform.localPosition = new Vector3(0, 1.15f, 0);

                    _doorPromptTmp = pObj.AddComponent<TMPro.TextMeshPro>();
                    _doorPromptTmp.enableWordWrapping = false;
                    _doorPromptTmp.overflowMode = TMPro.TextOverflowModes.Overflow;
                    var rt = pObj.GetComponent<RectTransform>();
                    if (rt != null)
                    {
                        rt.sizeDelta = new Vector2(25f, 2f);
                        rt.pivot = new Vector2(0.5f, 0.5f);
                    }
                    if (GameFontManager.VietnameseFont != null) _doorPromptTmp.font = GameFontManager.VietnameseFont;
                    _doorPromptTmp.text = "<color=#4ADE80><b>▲ TIẾN VÀO TOA TIẾP THEO ▲</b></color>";
                    _doorPromptTmp.fontSize = UI.UIFontConfig.WORLD_DOOR_PROMPT_FONT_SIZE;
                    _doorPromptTmp.alignment = TMPro.TextAlignmentOptions.Center;
                    _doorPromptTmp.sortingOrder = 15;
                    _doorPromptTmp.outlineColor = Color.black;
                    _doorPromptTmp.outlineWidth = 0.25f;

                    // Khung viền nền tối nổi bật ôm sát chữ
                    var bgObj = new GameObject("DoorPromptBg");
                    bgObj.transform.SetParent(pObj.transform, false);
                    var bgSr = bgObj.AddComponent<SpriteRenderer>();
                    bgSr.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 1, 1), new Vector2(0.5f, 0.5f), 1f);
                    bgSr.color = new Color(0.04f, 0.08f, 0.05f, 0.90f);
                    bgSr.sortingOrder = 14;

                    _doorPromptTmp.ForceMeshUpdate();
                    float textW = _doorPromptTmp.preferredWidth;
                    float textH = _doorPromptTmp.preferredHeight;
                    bgObj.transform.localPosition = new Vector3(0f, 0f, 0.05f);
                    bgObj.transform.localScale = new Vector3(Mathf.Max(1.0f, textW + 0.40f), Mathf.Max(0.35f, textH + 0.16f), 1f);
                }
                _doorPromptTmp.gameObject.SetActive(true);
            }
            else
            {
                if (_doorPromptTmp != null) _doorPromptTmp.gameObject.SetActive(false);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (!_isOpen || _isTransitioning) return;

            var player = collision.GetComponent<PlayerController2D>();
            if (player != null)
            {
                _isTransitioning = true;
                SetDoorOpen(false);
                if (_collider != null) _collider.enabled = false;

                // Advance carriage safely
                CarriageManager.Instance?.AdvanceToNextCarriage();
            }
        }
    }
}
