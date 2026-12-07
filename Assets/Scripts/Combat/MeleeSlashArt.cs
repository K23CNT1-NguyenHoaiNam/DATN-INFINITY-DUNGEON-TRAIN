using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.Combat
{
    /// <summary>
    /// Sinh hình ảnh đường chém pixel art sắc nét & hoạt ảnh quét/đâm cho vũ khí cận chiến,
    /// tự động đổi màu & cường độ hiệu ứng theo nguyên tố tên vũ khí và phẩm chất (Rarity).
    /// </summary>
    public static class MeleeSlashArt
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void Spawn(Vector2 center, Vector2 dir, float reach, WeaponKind kind, WeaponItemInstance weapon)
        {
            float baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            Color tint = ResolveSlashColor(weapon, kind);
            Rarity rarity = weapon != null ? weapon.rarity : Rarity.COMMON;
            float rarityScale = 1f + (int)rarity * 0.06f;

            string spriteId = "slash_crescent";
            float duration = 0.14f;
            float sweepDeg = 55f;
            float distFactor = 0.58f;
            Vector3 scale = new Vector3(reach * 1.1f * rarityScale, reach * 1.25f * rarityScale, 1f);

            switch (kind)
            {
                case WeaponKind.SPEAR:
                    spriteId = "thrust_spear";
                    duration = 0.13f;
                    sweepDeg = 0f;
                    distFactor = 0.65f;
                    scale = new Vector3(reach * 1.15f * rarityScale, 0.85f * rarityScale, 1f);
                    break;
                case WeaponKind.DAGGER:
                    spriteId = "slash_twin";
                    duration = 0.10f;
                    sweepDeg = 38f;
                    distFactor = 0.55f;
                    scale = new Vector3(reach * 0.95f * rarityScale, reach * 1.0f * rarityScale, 1f);
                    break;
                case WeaponKind.HAMMER:
                case WeaponKind.GREATSWORD:
                case WeaponKind.AXE:
                case WeaponKind.MACE:
                    spriteId = "slash_heavy";
                    duration = 0.19f;
                    sweepDeg = 72f;
                    distFactor = 0.62f;
                    scale = new Vector3(reach * 1.28f * rarityScale, reach * 1.48f * rarityScale, 1f);
                    break;
                case WeaponKind.WHIP:
                    spriteId = "whip_lash";
                    duration = 0.12f;
                    sweepDeg = 40f;
                    distFactor = 0.62f;
                    scale = new Vector3(reach * 1.18f * rarityScale, 1.0f * rarityScale, 1f);
                    break;
            }

            var go = new GameObject($"SlashFx_{kind}");
            go.transform.position = (Vector3)center + (Vector3)dir * (reach * distFactor);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GetSprite(spriteId);
            sr.color = tint;
            sr.sortingOrder = 10;

            var anim = go.AddComponent<MeleeSlashAnim2D>();
            anim.Init(center, dir, reach * distFactor, baseAngle, sweepDeg, scale, tint, duration);
        }

        private static Color ResolveSlashColor(WeaponItemInstance weapon, WeaponKind kind)
        {
            string key = weapon != null ? ((weapon.templateId ?? "") + " " + (weapon.weaponName ?? "")).ToLowerInvariant() : "";
            if (key.Contains("lửa") || key.Contains("hỏa") || key.Contains("fire") || key.Contains("flame") || key.Contains("phượng"))
                return new Color(1f, 0.52f, 0.16f, 1f);
            if (key.Contains("băng") || key.Contains("tuyết") || key.Contains("frost") || key.Contains("ice"))
                return new Color(0.45f, 0.92f, 1f, 1f);
            if (key.Contains("sét") || key.Contains("lôi") || key.Contains("thunder") || key.Contains("lightning"))
                return new Color(1f, 0.92f, 0.30f, 1f);
            if (key.Contains("hắc") || key.Contains("bóng") || key.Contains("void") || key.Contains("shadow") || key.Contains("huyết"))
                return new Color(0.78f, 0.36f, 1f, 1f);
            if (key.Contains("độc") || key.Contains("poison") || key.Contains("venom"))
                return new Color(0.42f, 0.96f, 0.32f, 1f);
            if (key.Contains("thánh") || key.Contains("quang") || key.Contains("hoàng kim") || key.Contains("laser"))
                return new Color(1f, 0.86f, 0.35f, 1f);

            if (weapon != null)
            {
                switch (weapon.rarity)
                {
                    case Rarity.UNCOMMON: return new Color(0.65f, 1f, 0.78f, 1f);
                    case Rarity.RARE: return new Color(0.48f, 0.86f, 1f, 1f);
                    case Rarity.EPIC: return new Color(0.84f, 0.52f, 1f, 1f);
                    case Rarity.LEGENDARY: return new Color(1f, 0.84f, 0.32f, 1f);
                }
            }

            if (kind == WeaponKind.WHIP) return new Color(0.88f, 0.45f, 1f, 1f);
            if (kind == WeaponKind.HAMMER || kind == WeaponKind.GREATSWORD) return new Color(1f, 0.78f, 0.32f, 1f);
            return new Color(0.92f, 0.97f, 1f, 1f);
        }

        private static Sprite GetSprite(string id)
        {
            if (Cache.TryGetValue(id, out var s) && s != null) return s;
            switch (id)
            {
                case "slash_heavy": s = BuildCrescent(32, 32, 5.5f, true); break;
                case "slash_twin":  s = BuildTwinSlash(); break;
                case "thrust_spear": s = BuildThrust(); break;
                case "whip_lash":   s = BuildWhip(); break;
                default:            s = BuildCrescent(32, 32, 4.0f, false); break;
            }
            s.name = id;
            Cache[id] = s;
            return s;
        }

        private static Sprite BuildCrescent(int w, int h, float thickness, bool heavy)
        {
            var t = MakeTex(w, h);
            float cy = (h - 1) * 0.5f;
            for (int y = 0; y < h; y++)
            {
                float ny = (y - cy) / (h * 0.46f);
                if (Mathf.Abs(ny) > 1f) continue;
                float edgeX = w * 0.86f - ny * ny * (w * 0.56f);
                float widthHere = thickness * (1f - ny * ny * 0.78f);
                for (int x = 0; x < w; x++)
                {
                    float dx = edgeX - x;
                    if (dx >= 0f && dx <= widthHere)
                    {
                        float f = dx / Mathf.Max(0.5f, widthHere);
                        Color c = f < 0.35f ? Color.white : new Color(1f, 1f, 1f, Mathf.Lerp(0.9f, 0.25f, f));
                        if (heavy && f < 0.2f) c = Color.white;
                        t.SetPixel(x, y, c);
                    }
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildTwinSlash()
        {
            var t = MakeTex(28, 28);
            for (int i = 2; i < 26; i++)
            {
                int y1 = i;
                int y2 = 27 - i;
                for (int k = -1; k <= 1; k++)
                {
                    Color c = k == 0 ? Color.white : new Color(1f, 1f, 1f, 0.55f);
                    if (y1 + k >= 0 && y1 + k < 28) t.SetPixel(i, y1 + k, c);
                    if (y2 + k >= 0 && y2 + k < 28) t.SetPixel(i, y2 + k, c);
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 28, 28), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildThrust()
        {
            var t = MakeTex(32, 14);
            for (int x = 1; x < 31; x++)
            {
                float nx = x / 30f;
                int halfH = Mathf.RoundToInt(nx < 0.7f ? 2.5f : (1f - (nx - 0.7f) / 0.3f) * 4.5f);
                for (int dy = -halfH; dy <= halfH; dy++)
                {
                    int y = 7 + dy;
                    if (y < 0 || y >= 14) continue;
                    Color c = Mathf.Abs(dy) <= 1 ? Color.white : new Color(1f, 1f, 1f, 0.55f);
                    t.SetPixel(x, y, c);
                }
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 32, 14), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildWhip()
        {
            var t = MakeTex(32, 16);
            for (int x = 1; x < 31; x++)
            {
                int y = 8 + Mathf.RoundToInt(Mathf.Sin(x * 0.38f) * 4.2f);
                t.SetPixel(x, y, Color.white);
                if (y + 1 < 16) t.SetPixel(x, y + 1, new Color(1f, 1f, 1f, 0.6f));
                if (y - 1 >= 0) t.SetPixel(x, y - 1, new Color(1f, 1f, 1f, 0.6f));
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 32, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Texture2D MakeTex(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            t.SetPixels(new Color[w * h]);
            return t;
        }
    }

    public sealed class MeleeSlashAnim2D : MonoBehaviour
    {
        private Vector2 _center, _dir;
        private float _dist, _baseAngle, _sweepDeg, _duration, _age;
        private Vector3 _targetScale;
        private Color _tint;
        private SpriteRenderer _sr;

        public void Init(Vector2 center, Vector2 dir, float dist, float baseAngle, float sweepDeg, Vector3 targetScale, Color tint, float duration)
        {
            _center = center;
            _dir = dir.normalized;
            _dist = dist;
            _baseAngle = baseAngle;
            _sweepDeg = sweepDeg;
            _targetScale = targetScale;
            _tint = tint;
            _duration = Mathf.Max(0.06f, duration);
            _sr = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            _age += Time.deltaTime;
            float t = Mathf.Clamp01(_age / _duration);
            float ang = _baseAngle + Mathf.Lerp(-_sweepDeg * 0.45f, _sweepDeg * 0.45f, t);
            float rad = ang * Mathf.Deg2Rad;
            Vector2 p = _sweepDeg > 1f
                ? _center + new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * _dist
                : _center + _dir * (_dist * Mathf.Lerp(0.75f, 1.15f, t));

            transform.position = p;
            transform.rotation = Quaternion.Euler(0f, 0f, ang);
            transform.localScale = _targetScale * Mathf.Lerp(0.85f, 1.18f, t);

            if (_sr != null)
            {
                Color c = _tint;
                c.a = Mathf.Lerp(1f, 0f, t * t);
                _sr.color = c;
            }

            if (t >= 1f) Destroy(gameObject);
        }
    }
}
