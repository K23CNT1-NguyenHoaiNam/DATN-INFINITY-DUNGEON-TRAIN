using UnityEngine;
using InfiniteDungeon.Core;

namespace InfiniteDungeon.Entities
{
    /// <summary>
    /// Hiệu ứng pixel nhẹ (mảnh vỡ, vòng cảnh báo, nổ) tự hủy sau khi hết thời gian.
    /// </summary>
    public class PixelBurstFx : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private Vector3 _velocity;
        private float _spin;
        private float _life;
        private float _age;
        private float _startScale;
        private float _endScale;
        private Color _startColor;
        private bool _isRing;

        public static void SpawnRing(Vector3 pos, Color color, float startScale, float endScale, float duration)
        {
            var go = new GameObject("FxRing");
            go.transform.position = pos;
            var fx = go.AddComponent<PixelBurstFx>();
            fx._sr = go.AddComponent<SpriteRenderer>();
            fx._sr.sprite = PixelArtWorldVisuals.GetTelegraphRingSprite();
            fx._sr.color = color;
            fx._sr.sortingOrder = 3;
            fx._life = Mathf.Max(0.05f, duration);
            fx._startScale = startScale;
            fx._endScale = endScale;
            fx._startColor = color;
            fx._isRing = true;
            go.transform.localScale = Vector3.one * startScale;
        }

        public static void SpawnChips(Vector3 pos, Color color, int count, float power = 1f)
        {
            var sprite = PixelArtIconRegistry.GetUIIcon("chip");
            for (int i = 0; i < count; i++)
            {
                var go = new GameObject("FxChip");
                go.transform.position = pos + new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.2f, 0.2f), 0f);
                var fx = go.AddComponent<PixelBurstFx>();
                fx._sr = go.AddComponent<SpriteRenderer>();
                fx._sr.sprite = sprite;
                Color c = Color.Lerp(color, Color.white, Random.Range(0f, 0.35f));
                fx._sr.color = c;
                fx._sr.sortingOrder = 12;
                float ang = Random.Range(0f, Mathf.PI * 2f);
                float spd = Random.Range(1.8f, 4.6f) * power;
                fx._velocity = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f) * spd;
                fx._spin = Random.Range(-540f, 540f);
                fx._life = Random.Range(0.28f, 0.5f);
                fx._startScale = Random.Range(0.7f, 1.4f) * Mathf.Clamp(power, 0.7f, 1.6f);
                fx._endScale = 0.1f;
                fx._startColor = c;
                go.transform.localScale = Vector3.one * fx._startScale;
            }
        }

        private void Update()
        {
            _age += Time.deltaTime;
            float t = Mathf.Clamp01(_age / _life);

            if (_isRing)
            {
                float e = 1f - (1f - t) * (1f - t);
                transform.localScale = Vector3.one * Mathf.Lerp(_startScale, _endScale, e);
            }
            else
            {
                transform.position += _velocity * Time.deltaTime;
                _velocity *= Mathf.Clamp01(1f - 5f * Time.deltaTime);
                transform.Rotate(0f, 0f, _spin * Time.deltaTime);
                transform.localScale = Vector3.one * Mathf.Lerp(_startScale, _endScale, t);
            }

            if (_sr != null)
            {
                var c = _startColor;
                c.a = _startColor.a * (1f - t * t);
                _sr.color = c;
            }
            if (_age >= _life) Destroy(gameObject);
        }
    }

    /// <summary>Hào quang đỏ nhấp nháy dưới chân Boss.</summary>
    public class BossAuraPulse : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private float _seed;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _seed = Random.Range(0f, 6.28f);
        }

        public void SetEnraged(bool enraged)
        {
            if (_sr != null) _sr.color = enraged ? new Color(1f, 0.15f, 0.1f, 1f) : new Color(1f, 0.55f, 0.3f, 1f);
        }

        private void Update()
        {
            float s = 2.7f + Mathf.Sin(Time.time * 3.2f + _seed) * 0.22f;
            transform.localScale = new Vector3(s, s * 0.55f, 1f);
        }
    }
}
