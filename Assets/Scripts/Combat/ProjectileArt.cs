using System.Collections.Generic;
using UnityEngine;
using InfiniteDungeon.Core;
using InfiniteDungeon.Data.Instances;

namespace InfiniteDungeon.Combat
{
    /// <summary>
    /// Sinh sprite pixel art sắc nét & gọn gàng cho từng loại đường đạn của vũ khí, quái và boss.
    /// Tất cả sprite hướng về bên phải (+X) để khớp với góc xoay Atan2(dir.y, dir.x).
    /// </summary>
    public static class ProjectileArt
    {
        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();
        private static Material _trailMat;

        public static Sprite GetForWeapon(WeaponItemInstance weapon, WeaponKind fallbackKind, out Color trailColor, out float trailWidth)
        {
            string id = weapon != null ? (weapon.templateId ?? "").ToLowerInvariant() : "";
            string wName = weapon != null ? (weapon.weaponName ?? "").ToLowerInvariant() : "";
            string key = id + " " + wName;

            if (key.Contains("laser") || key.Contains("lightsaber") || key.Contains("quang minh"))
            {
                trailColor = new Color(0.45f, 0.92f, 1f, 0.55f);
                trailWidth = 0.14f;
                return Get("laser_beam");
            }
            if (key.Contains("lửa") || key.Contains("hỏa") || key.Contains("fire") || key.Contains("flame") || key.Contains("inferno") || key.Contains("phượng"))
            {
                trailColor = new Color(1f, 0.45f, 0.12f, 0.55f);
                trailWidth = 0.16f;
                return Get("fire_rune");
            }
            if (key.Contains("băng") || key.Contains("tuyết") || key.Contains("frost") || key.Contains("ice"))
            {
                trailColor = new Color(0.55f, 0.92f, 1f, 0.55f);
                trailWidth = 0.13f;
                return Get("ice_shard");
            }
            if (key.Contains("sét") || key.Contains("lôi") || key.Contains("thunder") || key.Contains("lightning") || key.Contains("storm"))
            {
                trailColor = new Color(1f, 0.92f, 0.3f, 0.6f);
                trailWidth = 0.13f;
                return Get("lightning_bolt");
            }
            if (key.Contains("thánh") || key.Contains("quang") || key.Contains("holy") || key.Contains("sun") || key.Contains("hoàng kim"))
            {
                trailColor = new Color(1f, 0.88f, 0.38f, 0.55f);
                trailWidth = 0.15f;
                return Get("holy_bolt");
            }
            if (key.Contains("độc") || key.Contains("poison") || key.Contains("venom") || key.Contains("acid"))
            {
                trailColor = new Color(0.35f, 0.95f, 0.3f, 0.55f);
                trailWidth = 0.12f;
                return Get("acid_thorn");
            }
            if (key.Contains("hắc") || key.Contains("bóng") || key.Contains("void") || key.Contains("shadow") || key.Contains("huyết"))
            {
                trailColor = new Color(0.72f, 0.32f, 1f, 0.55f);
                trailWidth = 0.15f;
                return Get("void_orb");
            }

            WeaponKind kind = weapon != null ? weapon.kind : fallbackKind;
            switch (kind)
            {
                case WeaponKind.BOW:
                    trailColor = new Color(0.95f, 0.92f, 0.82f, 0.35f);
                    trailWidth = 0.07f;
                    return Get("arrow_wood");
                case WeaponKind.CROSSBOW:
                    trailColor = new Color(0.85f, 0.95f, 1f, 0.42f);
                    trailWidth = 0.08f;
                    return Get("bolt_steel");
                case WeaponKind.WAND:
                    trailColor = new Color(0.35f, 0.92f, 1f, 0.52f);
                    trailWidth = 0.15f;
                    return Get("orb_arcane");
                case WeaponKind.STAFF:
                    trailColor = new Color(0.82f, 0.45f, 1f, 0.58f);
                    trailWidth = 0.18f;
                    return Get("orb_staff");
                case WeaponKind.TOME:
                    trailColor = new Color(1f, 0.58f, 0.18f, 0.52f);
                    trailWidth = 0.16f;
                    return Get("fire_rune");
                default:
                    trailColor = new Color(0.6f, 0.9f, 1f, 0.45f);
                    trailWidth = 0.12f;
                    return Get("orb_arcane");
            }
        }

        public static Sprite GetForEnemy(EnemyType type, out Color trailColor, out float trailWidth)
        {
            switch (type)
            {
                case EnemyType.DART_BEETLE:
                case EnemyType.TOXIC_LIZARD:
                case EnemyType.POISON_PUFFERFISH:
                    trailColor = new Color(0.45f, 1f, 0.25f, 0.42f);
                    trailWidth = 0.09f;
                    return Get("acid_thorn");
                case EnemyType.ARCHER:
                    trailColor = new Color(0.9f, 0.88f, 0.8f, 0.32f);
                    trailWidth = 0.07f;
                    return Get("arrow_bone");
                case EnemyType.JUNGLE_TRIBESMAN:
                    trailColor = new Color(0.62f, 0.92f, 0.38f, 0.36f);
                    trailWidth = 0.08f;
                    return Get("spear_bamboo");
                case EnemyType.BONE_MAGE:
                    trailColor = new Color(0.75f, 0.35f, 0.95f, 0.48f);
                    trailWidth = 0.14f;
                    return Get("dark_skull");
                case EnemyType.VOID_CULTIST:
                    trailColor = new Color(0.65f, 0.25f, 1f, 0.52f);
                    trailWidth = 0.14f;
                    return Get("void_orb");
                case EnemyType.WISP:
                case EnemyType.SHADOW_SPECTER:
                    trailColor = new Color(0.4f, 0.95f, 0.9f, 0.45f);
                    trailWidth = 0.12f;
                    return Get("spirit_flame");
                case EnemyType.HELL_IMP:
                case EnemyType.SHAMAN:
                    trailColor = new Color(1f, 0.42f, 0.12f, 0.5f);
                    trailWidth = 0.14f;
                    return Get("fire_rune");
                case EnemyType.SNOW_APE:
                    trailColor = new Color(0.65f, 0.92f, 1f, 0.45f);
                    trailWidth = 0.12f;
                    return Get("ice_shard");
                default:
                    trailColor = new Color(1f, 0.45f, 0.35f, 0.38f);
                    trailWidth = 0.1f;
                    return Get("void_orb");
            }
        }

        public static Sprite Get(string id)
        {
            if (Cache.TryGetValue(id, out var cached) && cached != null) return cached;
            var sp = Build(id);
            sp.name = id;
            Cache[id] = sp;
            return sp;
        }

        public static void AttachTrail(GameObject go, Color color, float width)
        {
            if (go == null) return;
            var tr = go.GetComponent<TrailRenderer>();
            if (tr == null) tr = go.AddComponent<TrailRenderer>();
            if (_trailMat == null)
            {
                var shader = Shader.Find("Sprites/Default");
                if (shader != null) _trailMat = new Material(shader);
            }
            if (_trailMat != null) tr.sharedMaterial = _trailMat;
            tr.Clear();
            tr.time = 0.13f;
            tr.minVertexDistance = 0.08f;
            tr.startWidth = width;
            tr.endWidth = 0.01f;
            tr.sortingOrder = 4;

            var grad = new Gradient();
            grad.SetKeys(
                new[] { new GradientColorKey(color, 0f), new GradientColorKey(color, 1f) },
                new[] { new GradientAlphaKey(color.a, 0f), new GradientAlphaKey(0f, 1f) }
            );
            tr.colorGradient = grad;
        }

        private static Sprite Build(string id)
        {
            switch (id)
            {
                case "arrow_wood":     return BuildArrow(Hex(0x8B5A2B), Hex(0xCBD5E1), Hex(0xEF4444));
                case "bolt_steel":     return BuildArrow(Hex(0x64748B), Hex(0xF8FAFC), Hex(0xF59E0B));
                case "arrow_bone":     return BuildArrow(Hex(0xE2E8F0), Hex(0x94A3B8), Hex(0xCBD5E1));
                case "spear_bamboo":   return BuildSpear();
                case "laser_beam":     return BuildLaser();
                case "orb_arcane":     return BuildOrb(Hex(0x0284C7), Hex(0x38BDF8), Hex(0xE0F2FE));
                case "orb_staff":      return BuildOrb(Hex(0x7E22CE), Hex(0xC084FC), Hex(0xFAF5FF));
                case "void_orb":       return BuildOrb(Hex(0x4C1D95), Hex(0xA855F7), Hex(0xF3E8FF));
                case "fire_rune":      return BuildFlame(Hex(0xDC2626), Hex(0xF97316), Hex(0xFEF08A));
                case "spirit_flame":   return BuildFlame(Hex(0x0D9488), Hex(0x2DD4BF), Hex(0xCCFBF1));
                case "ice_shard":      return BuildShard(Hex(0x0284C7), Hex(0x7DD3FC), Hex(0xF0F9FF));
                case "acid_thorn":     return BuildShard(Hex(0x15803D), Hex(0x84CC16), Hex(0xECFCCB));
                case "lightning_bolt": return BuildLightning();
                case "holy_bolt":      return BuildOrb(Hex(0xD97706), Hex(0xFACC15), Color.white);
                case "dark_skull":     return BuildSkull();
                case "shock_wave":     return BuildShockWave();
                case "boulder_rock":   return BuildBoulder();
                case "slime_glob":     return BuildSlimeGlob();
                case "reaper_scythe":  return BuildReaperScythe();
                case "blood_bat":      return BuildBloodBat();
                case "venom_web":      return BuildVenomWeb();
                case "phantom_wave":   return BuildPhantomWave();
                case "anubis_ankh":    return BuildAnubisAnkh();
                case "shadow_shuriken":return BuildShadowShuriken();
                case "gold_bomb":      return BuildGoldBomb();
                default:               return BuildOrb(Hex(0x2563EB), Hex(0x60A5FA), Color.white);
            }
        }

        private static Sprite BuildArrow(Color shaft, Color tip, Color fletch)
        {
            var t = MakeTex(16, 9);
            Color outl = Hex(0x111827);
            HLine(t, 2, 12, 4, shaft);
            HLine(t, 3, 11, 3, outl);
            HLine(t, 3, 11, 5, outl);
            // Đầu mũi tên sắc nhọn hướng +X
            FillRect(t, 11, 3, 13, 5, tip);
            t.SetPixel(14, 4, Color.white);
            t.SetPixel(12, 2, outl); t.SetPixel(12, 6, outl);
            // Lông đuôi
            t.SetPixel(1, 2, fletch); t.SetPixel(2, 3, fletch);
            t.SetPixel(1, 6, fletch); t.SetPixel(2, 5, fletch);
            t.SetPixel(1, 4, fletch);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 16, 9), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildSpear()
        {
            var t = MakeTex(18, 9);
            Color bam = Hex(0x65A30D);
            Color bamHi = Hex(0xA3E635);
            Color tip = Hex(0xE2E8F0);
            HLine(t, 1, 13, 4, bam);
            HLine(t, 3, 12, 5, bamHi);
            FillRect(t, 13, 3, 15, 5, tip);
            t.SetPixel(16, 4, Color.white);
            t.SetPixel(17, 4, Color.white);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 18, 9), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildLaser()
        {
            var t = MakeTex(18, 7);
            Color glow = new Color(0.25f, 0.85f, 1f, 0.55f);
            Color mid = new Color(0.55f, 0.95f, 1f, 0.9f);
            HLine(t, 2, 15, 2, glow);
            HLine(t, 2, 15, 4, glow);
            HLine(t, 1, 16, 3, mid);
            HLine(t, 4, 15, 3, Color.white);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 18, 7), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildOrb(Color rim, Color mid, Color core)
        {
            int s = 12;
            var t = MakeTex(s, s);
            float c = (s - 1) * 0.5f;
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                    if (d <= 2.1f) t.SetPixel(x, y, core);
                    else if (d <= 3.6f) t.SetPixel(x, y, mid);
                    else if (d <= 4.7f) t.SetPixel(x, y, rim);
                    else if (d <= 5.4f) t.SetPixel(x, y, new Color(rim.r, rim.g, rim.b, 0.35f));
                }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildFlame(Color outer, Color mid, Color core)
        {
            var t = MakeTex(16, 11);
            // Đầu lửa tròn hướng +X, đuôi nhọn về -X
            FillRect(t, 6, 2, 12, 8, outer);
            FillRect(t, 7, 3, 13, 7, mid);
            FillRect(t, 9, 4, 12, 6, core);
            t.SetPixel(14, 5, mid);
            t.SetPixel(13, 5, core);
            // Đuôi lửa
            HLine(t, 2, 6, 5, mid);
            HLine(t, 4, 6, 4, outer);
            HLine(t, 3, 6, 6, outer);
            t.SetPixel(1, 5, outer);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 16, 11), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildShard(Color dark, Color mid, Color hi)
        {
            var t = MakeTex(15, 9);
            FillRect(t, 4, 3, 10, 5, dark);
            FillRect(t, 5, 3, 11, 5, mid);
            HLine(t, 6, 13, 4, hi);
            t.SetPixel(14, 4, Color.white);
            t.SetPixel(2, 4, mid); t.SetPixel(3, 4, mid);
            t.SetPixel(6, 2, dark); t.SetPixel(6, 6, dark);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 15, 9), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildLightning()
        {
            var t = MakeTex(16, 9);
            Color glow = new Color(1f, 0.85f, 0.2f, 0.5f);
            Color bolt = Hex(0xFDE047);
            for (int x = 1; x <= 14; x++)
            {
                int y = (x % 4 < 2) ? 5 : 3;
                t.SetPixel(x, y, Color.white);
                t.SetPixel(x, y - 1, bolt);
                t.SetPixel(x, y + 1, glow);
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 16, 9), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildSkull()
        {
            var t = MakeTex(14, 14);
            Color outl = Hex(0x2E1065);
            Color bone = Hex(0xE9D5FF);
            Color eye = Hex(0xC026D3);
            FillRect(t, 3, 4, 10, 11, outl);
            FillRect(t, 4, 5, 9, 10, bone);
            FillRect(t, 5, 2, 8, 4, bone);
            t.SetPixel(5, 7, eye); t.SetPixel(8, 7, eye);
            t.SetPixel(6, 3, outl); t.SetPixel(7, 3, outl);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 14, 14), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildShockWave()
        {
            var t = MakeTex(14, 16);
            Color outer = Hex(0xEA580C);
            Color mid = Hex(0xFB923C);
            Color hi = Hex(0xFEF08A);
            for (int y = 2; y <= 13; y++)
            {
                float dy = (y - 7.5f) / 6f;
                int x = Mathf.RoundToInt(11 - dy * dy * 5f);
                t.SetPixel(x - 2, y, outer);
                t.SetPixel(x - 1, y, mid);
                t.SetPixel(x, y, hi);
                t.SetPixel(x + 1, y, mid);
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 14, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildBoulder()
        {
            var t = MakeTex(16, 16);
            Color dk = Hex(0x334155), md = Hex(0x64748B), hi = Hex(0x94A3B8), core = Hex(0xF59E0B);
            FillRect(t, 4, 3, 11, 12, dk);
            FillRect(t, 3, 5, 12, 10, md);
            FillRect(t, 5, 7, 9, 10, hi);
            t.SetPixel(7, 7, core); t.SetPixel(8, 8, core);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildSlimeGlob()
        {
            var t = MakeTex(14, 12);
            Color dk = Hex(0x0369A1), md = Hex(0x0EA5E9), hi = Hex(0xBAE6FD);
            FillRect(t, 4, 3, 10, 8, dk);
            FillRect(t, 5, 4, 11, 7, md);
            t.SetPixel(8, 6, hi); t.SetPixel(9, 6, Color.white);
            t.SetPixel(2, 5, dk); t.SetPixel(3, 5, md);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 14, 12), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildReaperScythe()
        {
            var t = MakeTex(16, 16);
            Color shaft = Hex(0xCBD5E1), blade = Hex(0x5EEAD4), glow = Hex(0xA855F7);
            for (int i = 2; i < 14; i++) { t.SetPixel(i, i, shaft); t.SetPixel(i, 15 - i, shaft); }
            HLine(t, 4, 12, 13, blade); VLine(t, 13, 5, 12, blade);
            HLine(t, 3, 10, 2, glow); VLine(t, 2, 3, 10, glow);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildBloodBat()
        {
            var t = MakeTex(16, 12);
            Color dk = Hex(0x450A0A), red = Hex(0xEF4444);
            FillRect(t, 6, 4, 10, 7, red);
            FillRect(t, 2, 6, 6, 9, dk);
            FillRect(t, 2, 2, 6, 5, dk);
            t.SetPixel(11, 6, Color.white); t.SetPixel(11, 5, red);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 16, 12), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildVenomWeb()
        {
            var t = MakeTex(14, 14);
            Color purp = Hex(0x7E22CE), neon = Hex(0xA3E635);
            for (int i = 2; i < 12; i++)
            {
                t.SetPixel(i, 6, purp); t.SetPixel(6, i, purp);
                t.SetPixel(i, i, neon); t.SetPixel(i, 13 - i, neon);
            }
            FillRect(t, 5, 5, 8, 8, Color.white);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 14, 14), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildPhantomWave()
        {
            var t = MakeTex(16, 20);
            Color outer = Hex(0x0284C7), mid = Hex(0x38BDF8), hi = Color.white;
            for (int y = 1; y < 19; y++)
            {
                float dy = (y - 9.5f) / 9f;
                int x = Mathf.RoundToInt(13 - dy * dy * 7f);
                t.SetPixel(x - 2, y, outer);
                t.SetPixel(x - 1, y, mid);
                t.SetPixel(x, y, hi);
                t.SetPixel(x + 1, y, mid);
            }
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 16, 20), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildAnubisAnkh()
        {
            var t = MakeTex(16, 12);
            Color gold = Hex(0xFACC15), red = Hex(0xEF4444);
            HLine(t, 2, 13, 5, gold); HLine(t, 2, 13, 6, Color.white);
            VLine(t, 8, 2, 9, gold);
            FillRect(t, 11, 4, 14, 7, red);
            t.SetPixel(13, 6, Color.white);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 16, 12), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildShadowShuriken()
        {
            var t = MakeTex(14, 14);
            Color dk = Hex(0x312E81), rim = Hex(0xF43F5E);
            HLine(t, 1, 12, 6, rim); HLine(t, 1, 12, 7, Color.white);
            VLine(t, 6, 1, 12, rim); VLine(t, 7, 1, 12, Color.white);
            FillRect(t, 5, 5, 8, 8, dk);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 14, 14), new Vector2(0.5f, 0.5f), 16f);
        }

        private static Sprite BuildGoldBomb()
        {
            var t = MakeTex(14, 14);
            Color dk = Hex(0x78350F), gold = Hex(0xFACC15), fuse = Hex(0xEF4444);
            FillRect(t, 4, 3, 9, 9, dk);
            FillRect(t, 5, 4, 8, 8, gold);
            t.SetPixel(6, 7, Color.white);
            t.SetPixel(7, 10, fuse); t.SetPixel(8, 11, Hex(0xFEF08A));
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, 14, 14), new Vector2(0.5f, 0.5f), 16f);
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

        private static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }

        private static void FillRect(Texture2D t, int x0, int y0, int x1, int y1, Color c)
        {
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    if (x >= 0 && x < t.width && y >= 0 && y < t.height) t.SetPixel(x, y, c);
        }

        private static void HLine(Texture2D t, int x0, int x1, int y, Color c) => FillRect(t, x0, y, x1, y, c);
        private static void VLine(Texture2D t, int x, int y0, int y1, Color c) => FillRect(t, x, y0, x, y1, c);
    }
}
