using UnityEngine;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(Collider2D))]
    public class GoldPickup2D : MonoBehaviour
    {
        public int goldAmount = 1;
        public float magnetRadius = 3.5f;
        public float magnetSpeed = 12f;

        private Transform _playerTransform;
        private bool _isAttracted = false;

        private Vector3 _startPos;
        private float _bobOffset;
        private SpriteRenderer _sr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null)
            {
                if (_sr.sprite == null)
                {
                    _sr.sprite = Resources.Load<Sprite>("Sprites/pickup_gold") ?? Resources.Load<Sprite>("Sprites/pickup_coin");
                    if (_sr.sprite == null)
                    {
                        // Tạo sprite đồng vàng hình tròn bóng vàng
                        Texture2D tex = new Texture2D(16, 16);
                        Color goldColor = new Color(1f, 0.84f, 0.0f);
                        Color edgeColor = new Color(0.85f, 0.65f, 0.1f);
                        for (int y = 0; y < 16; y++)
                        {
                            for (int x = 0; x < 16; x++)
                            {
                                float d = Vector2.Distance(new Vector2(x, y), new Vector2(7.5f, 7.5f));
                                if (d <= 7f)
                                {
                                    tex.SetPixel(x, y, d > 5.5f ? edgeColor : goldColor);
                                }
                                else
                                {
                                    tex.SetPixel(x, y, Color.clear);
                                }
                            }
                        }
                        tex.Apply();
                        _sr.sprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
                    }
                }
                _sr.sortingOrder = 3;
            }
        }

        private void Start()
        {
            _startPos = transform.position;
            _bobOffset = Random.Range(0f, 6.28f);
            var player = PlayerController2D.Instance;
            if (player != null)
            {
                _playerTransform = player.transform;
            }

            var rb = GetComponent<Rigidbody2D>();
            if (rb == null)
            {
                rb = gameObject.AddComponent<Rigidbody2D>();
                rb.gravityScale = 0f;
                rb.drag = 4.5f;
            }
            rb.velocity = new Vector2(Random.Range(-1.5f, 1.5f), Random.Range(0.6f, 1.8f));
        }

        private void Update()
        {
            if (_playerTransform == null)
            {
                var player = PlayerController2D.Instance;
                if (player != null) _playerTransform = player.transform;
                return;
            }

            var rb = GetComponent<Rigidbody2D>();
            if (rb != null && rb.velocity.sqrMagnitude > 0.04f)
            {
                _startPos = transform.position;
                return;
            }

            float dist = Vector2.Distance(transform.position, _playerTransform.position);
            if (!_isAttracted && dist <= magnetRadius)
            {
                _isAttracted = true;
            }

            if (_isAttracted)
            {
                transform.position = Vector2.MoveTowards(transform.position, _playerTransform.position, magnetSpeed * Time.deltaTime);
                magnetSpeed += 15f * Time.deltaTime;
            }
            else
            {
                transform.position = _startPos + new Vector3(0, Mathf.Sin(Time.time * 5f + _bobOffset) * 0.08f, 0);
                float pulse = 0.95f + Mathf.PingPong(Time.time * 2.5f, 0.15f);
                transform.localScale = new Vector3(pulse, pulse, 1f);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player.Run != null)
            {
                player.Run.AddGold(goldAmount);
                UI.FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, $"+{goldAmount} VÀNG", new Color(1f, 0.85f, 0.2f));
                AudioManager.Instance?.PlayCoinPickup();
                Destroy(gameObject);
            }
        }
    }
}
