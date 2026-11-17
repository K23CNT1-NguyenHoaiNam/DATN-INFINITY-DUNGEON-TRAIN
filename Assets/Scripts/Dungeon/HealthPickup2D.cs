using UnityEngine;
using InfiniteDungeon.Entities;
using InfiniteDungeon.Audio;

namespace InfiniteDungeon.Dungeon
{
    [RequireComponent(typeof(Collider2D))]
    public class HealthPickup2D : MonoBehaviour
    {
        public int healAmount = 15; // Giảm lượng máu hồi phục khi nhặt bình máu rơi (trước đây 25)
        public float magnetRadius = 2.5f;
        public float magnetSpeed = 10f;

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
                if (_sr.sprite == null) _sr.sprite = Resources.Load<Sprite>("Sprites/pickup_health");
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
            rb.velocity = new Vector2(Random.Range(-1.8f, 1.8f), Random.Range(0.8f, 2.2f));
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
            }
            else
            {
                transform.position = _startPos + new Vector3(0, Mathf.Sin(Time.time * 3.8f + _bobOffset) * 0.08f, 0);
                float pulse = 0.95f + Mathf.PingPong(Time.time * 2f, 0.15f);
                transform.localScale = new Vector3(pulse, pulse, 1f);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var player = collision.GetComponent<PlayerController2D>();
            if (player != null && player.Run != null)
            {
                // Heal through RunState which applies the 50% healing reduction
                player.Run.Heal(healAmount);
                UI.FloatingTextManager2D.Instance?.SpawnFloatingText(transform.position, $"+{healAmount} HP", new Color(1f, 0.35f, 0.45f));
                AudioManager.Instance?.PlayHealthPickup();
                Destroy(gameObject);
            }
        }
    }
}
