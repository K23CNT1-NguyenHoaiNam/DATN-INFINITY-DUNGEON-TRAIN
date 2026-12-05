using UnityEngine;
using TMPro;

namespace InfiniteDungeon.UI
{
    public class FloatingTextManager2D : MonoBehaviour
    {
        public static FloatingTextManager2D Instance { get; private set; }

        private void Awake()
        {
            Instance = this;
        }

        private static readonly System.Collections.Generic.Queue<FloatingTextInstance> _pool = new System.Collections.Generic.Queue<FloatingTextInstance>();
        private const int MAX_CONCURRENT_TEXTS = 35;
        private static int _activeCount = 0;

        public static void Recycle(FloatingTextInstance item)
        {
            if (item == null) return;
            item.gameObject.SetActive(false);
            _activeCount = Mathf.Max(0, _activeCount - 1);
            if (_pool.Count < MAX_CONCURRENT_TEXTS)
            {
                _pool.Enqueue(item);
            }
            else
            {
                Destroy(item.gameObject);
            }
        }

        private FloatingTextInstance GetOrCreate()
        {
            while (_pool.Count > 0)
            {
                var pooled = _pool.Dequeue();
                if (pooled != null)
                {
                    pooled.gameObject.SetActive(true);
                    _activeCount++;
                    return pooled;
                }
            }

            if (_activeCount >= MAX_CONCURRENT_TEXTS) return null; // Throttle to prevent canvas lag

            var obj = new GameObject("FloatingTextInstance");
            obj.transform.SetParent(transform, false);
            var tmp = obj.AddComponent<TextMeshPro>();
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.sortingOrder = 50;
            tmp.outlineColor = Color.black;
            tmp.outlineWidth = 0.25f;
            var comp = obj.AddComponent<FloatingTextInstance>();
            _activeCount++;
            return comp;
        }

        public void SpawnDamageText(Vector2 position, int amount, bool isCrit)
        {
            if (!Core.GameSettingsManager.FloatingTextEnabled) return;
            var comp = GetOrCreate();
            if (comp == null) return;

            comp.transform.position = position + new Vector2(Random.Range(-0.3f, 0.3f), Random.Range(0.2f, 0.5f));
            var tmp = comp.GetComponent<TextMeshPro>();
            if (tmp != null)
            {
                tmp.text = isCrit ? $"{amount}!" : $"{amount}";
                tmp.fontSize = isCrit ? UIFontConfig.WORLD_CRIT_DAMAGE_FONT_SIZE : UIFontConfig.WORLD_DAMAGE_FONT_SIZE;
                tmp.fontStyle = isCrit ? FontStyles.Bold : FontStyles.Normal;
                tmp.color = isCrit ? new Color(1f, 0.85f, 0.1f) : Color.white;
            }
            comp.Initialize(isCrit ? 1.4f : 1.0f);
        }

        public void SpawnHealText(Vector2 position, int amount)
        {
            if (!Core.GameSettingsManager.FloatingTextEnabled) return;
            var comp = GetOrCreate();
            if (comp == null) return;

            comp.transform.position = position + new Vector2(0f, 0.5f);
            var tmp = comp.GetComponent<TextMeshPro>();
            if (tmp != null)
            {
                tmp.text = $"+{amount}";
                tmp.fontSize = UIFontConfig.WORLD_HEAL_FONT_SIZE;
                tmp.fontStyle = FontStyles.Bold;
                tmp.color = new Color(0.2f, 1f, 0.4f);
            }
            comp.Initialize(1.1f);
        }

        public void SpawnFloatingText(Vector2 position, string text, Color color)
        {
            var comp = GetOrCreate();
            if (comp == null) return;

            comp.transform.position = position + new Vector2(0f, 0.5f);
            var tmp = comp.GetComponent<TextMeshPro>();
            if (tmp != null)
            {
                tmp.text = text;
                tmp.fontSize = UIFontConfig.WORLD_DAMAGE_FONT_SIZE;
                tmp.fontStyle = FontStyles.Bold;
                tmp.color = color;
            }
            comp.Initialize(1.1f);
        }
    }

    public class FloatingTextInstance : MonoBehaviour
    {
        private TextMeshPro _tmp;
        private float _lifetime = 0.8f;
        private float _timer = 0f;
        private Vector3 _velocity;

        public void Initialize(float speedMul)
        {
            _tmp = GetComponent<TextMeshPro>();
            _velocity = new Vector3(Random.Range(-0.4f, 0.4f), 1.6f * speedMul, 0);
            _timer = 0f;
            if (_tmp != null)
            {
                Color c = _tmp.color;
                c.a = 1f;
                _tmp.color = c;
            }
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            transform.position += _velocity * Time.deltaTime;
            _velocity.y = Mathf.Max(0.2f, _velocity.y - 1.2f * Time.deltaTime);

            if (_tmp != null)
            {
                float alpha = Mathf.Clamp01(1f - (_timer / _lifetime));
                Color c = _tmp.color;
                c.a = alpha;
                _tmp.color = c;
            }

            if (_timer >= _lifetime)
            {
                FloatingTextManager2D.Recycle(this);
            }
        }
    }
}
