using UnityEngine;

namespace InfiniteDungeon.Entities
{
    public class EnemyHealthBar2D : MonoBehaviour
    {
        private EnemyController2D _enemy;
        private Transform _fillTransform;
        private GameObject _barRoot;

        private void Start()
        {
            _enemy = GetComponent<EnemyController2D>();
            CreateBarVisuals();
        }

        private void CreateBarVisuals()
        {
            _barRoot = new GameObject("HealthBar_Root");
            _barRoot.transform.SetParent(transform, false);
            _barRoot.transform.localPosition = new Vector3(0, 0.7f, 0);

            // Background (Dark)
            var bgObj = new GameObject("Bar_BG");
            bgObj.transform.SetParent(_barRoot.transform, false);
            var bgSr = bgObj.AddComponent<SpriteRenderer>();
            bgSr.sprite = CreateBarSprite(Color.black);
            bgSr.sortingOrder = 20;
            bgObj.transform.localScale = new Vector3(1.05f, 0.16f, 1f);

            // Red/Green Fill
            var fillObj = new GameObject("Bar_Fill");
            fillObj.transform.SetParent(_barRoot.transform, false);
            var fillSr = fillObj.AddComponent<SpriteRenderer>();
            fillSr.sprite = CreateBarSprite(new Color(0.9f, 0.2f, 0.2f));
            fillSr.sortingOrder = 21;
            fillObj.transform.localScale = new Vector3(1.0f, 0.12f, 1f);
            _fillTransform = fillObj.transform;
        }

        private void LateUpdate()
        {
            if (_enemy == null || _fillTransform == null) return;

            float ratio = Mathf.Clamp01((float)_enemy.currentHp / Mathf.Max(1, _enemy.maxHp));
            _fillTransform.localScale = new Vector3(ratio, 0.12f, 1f);
            _fillTransform.localPosition = new Vector3((ratio - 1f) * 0.5f, 0, 0);

            if (_barRoot != null)
            {
                _barRoot.transform.rotation = Quaternion.identity; // Giữ thanh máu luôn thẳng đứng
            }
        }

        private static Sprite CreateBarSprite(Color col)
        {
            Texture2D tex = new Texture2D(2, 2);
            tex.SetPixels(new Color[] { col, col, col, col });
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, 2, 2), new Vector2(0.5f, 0.5f), 2f);
        }
    }
}
