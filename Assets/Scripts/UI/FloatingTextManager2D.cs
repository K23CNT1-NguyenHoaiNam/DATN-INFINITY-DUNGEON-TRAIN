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

        public void SpawnDamageText(Vector2 position, int amount, bool isCrit)
        {
            var obj = new GameObject("FloatingDamageText");
            obj.transform.position = position + new Vector2(Random.Range(-0.3f, 0.3f), Random.Range(0.2f, 0.5f));

            var tmp = obj.AddComponent<TextMeshPro>();
            tmp.text = isCrit ? $"{amount}!" : $"{amount}";
            tmp.fontSize = isCrit ? UIFontConfig.WORLD_CRIT_DAMAGE_FONT_SIZE : UIFontConfig.WORLD_DAMAGE_FONT_SIZE;
            tmp.fontStyle = isCrit ? FontStyles.Bold : FontStyles.Normal;
            tmp.color = isCrit ? new Color(1f, 0.85f, 0.1f) : Color.white;
            tmp.outlineColor = Color.black;
            tmp.outlineWidth = 0.25f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.sortingOrder = 50;

            var comp = obj.AddComponent<FloatingTextInstance>();
            comp.Initialize(isCrit ? 1.4f : 1.0f);
        }

        public void SpawnHealText(Vector2 position, int amount)
        {
            var obj = new GameObject("FloatingHealText");
            obj.transform.position = position + new Vector2(0f, 0.5f);

            var tmp = obj.AddComponent<TextMeshPro>();
            tmp.text = $"+{amount}";
            tmp.fontSize = UIFontConfig.WORLD_HEAL_FONT_SIZE;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = new Color(0.2f, 1f, 0.4f);
            tmp.outlineColor = Color.black;
            tmp.outlineWidth = 0.25f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.sortingOrder = 50;

            var comp = obj.AddComponent<FloatingTextInstance>();
            comp.Initialize(1.1f);
        }

        public void SpawnFloatingText(Vector2 position, string text, Color color)
        {
            var obj = new GameObject("FloatingCustomText");
            obj.transform.position = position + new Vector2(0f, 0.5f);

            var tmp = obj.AddComponent<TextMeshPro>();
            tmp.text = text;
            tmp.fontSize = UIFontConfig.WORLD_DAMAGE_FONT_SIZE;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = color;
            tmp.outlineColor = Color.black;
            tmp.outlineWidth = 0.25f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.sortingOrder = 50;

            var comp = obj.AddComponent<FloatingTextInstance>();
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
                Destroy(gameObject);
            }
        }
    }
}
