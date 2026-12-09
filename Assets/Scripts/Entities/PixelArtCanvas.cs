using UnityEngine;

namespace InfiniteDungeon.Entities
{
    /// <summary>
    /// Bảng màu 5 sắc độ chuyển sắc (Hue-Shifted Ramp): Tối hắt bóng tím -> Đậm -> Nền -> Sáng -> Phản quang.
    /// </summary>
    public readonly struct ColorRamp
    {
        public readonly Color deep;
        public readonly Color shadow;
        public readonly Color baseCol;
        public readonly Color midHi;
        public readonly Color spec;

        public ColorRamp(int shadowHex, int baseHex, int midHiHex, int specHex)
        {
            shadow = Hex(shadowHex);
            deep = Color.Lerp(shadow, Hex(0x140B24), 0.45f);
            baseCol = Hex(baseHex);
            midHi = Hex(midHiHex);
            spec = Hex(specHex);
        }

        public ColorRamp(int deepHex, int shadowHex, int baseHex, int midHiHex, int specHex)
        {
            deep = Hex(deepHex);
            shadow = Hex(shadowHex);
            baseCol = Hex(baseHex);
            midHi = Hex(midHiHex);
            spec = Hex(specHex);
        }

        public ColorRamp(Color s, Color b, Color h, Color sp)
        {
            shadow = s;
            deep = Color.Lerp(s, Hex(0x140B24), 0.45f);
            baseCol = b;
            midHi = h;
            spec = sp;
        }

        public static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 0xFF) / 255f, ((rgb >> 8) & 0xFF) / 255f, (rgb & 0xFF) / 255f, 1f);
        }
    }

    /// <summary>
    /// Động cơ Pixel-Art hiện đại (80x80 Quái & 128x128 Boss):
    /// tạo hình hữu cơ thắt eo/xòe vai/nếp gấp vải, bóng AO tiếp xúc, khắc cổ ngữ, lông xù, cánh lông vũ và viền rim-light.
    /// </summary>
    public sealed class PixelArtCanvas
    {
        public readonly int W;
        public readonly int H;
        private readonly Color[] _px;
        private readonly int[] _group;

        public PixelArtCanvas(int width, int height)
        {
            W = width;
            H = height;
            _px = new Color[width * height];
            _group = new int[width * height];
        }

        public Color Get(int x, int y) => (x >= 0 && x < W && y >= 0 && y < H) ? _px[y * W + x] : Color.clear;

        public void Plot(int x, int y, Color c, int grp = 1)
        {
            if (x < 0 || x >= W || y < 0 || y >= H) return;
            _px[y * W + x] = c;
            if (grp > 0) _group[y * W + x] = grp;
        }

        public void BlendPlot(int x, int y, Color c, float alpha, int grp = 0)
        {
            if (x < 0 || x >= W || y < 0 || y >= H) return;
            int idx = y * W + x;
            if (_px[idx].a < 0.05f) _px[idx] = new Color(c.r, c.g, c.b, alpha);
            else _px[idx] = Color.Lerp(_px[idx], new Color(c.r, c.g, c.b, 1f), alpha);
            if (grp > 0) _group[idx] = grp;
        }

        public void FillRectShaded(int x0, int y0, int x1, int y1, ColorRamp ramp, int grp = 1)
        {
            if (x1 < x0) { int t = x0; x0 = x1; x1 = t; }
            if (y1 < y0) { int t = y0; y0 = y1; y1 = t; }
            int cw = Mathf.Max(1, x1 - x0), ch = Mathf.Max(1, y1 - y0);
            for (int y = y0; y <= y1; y++)
            {
                float ny = (y - y0) / (float)ch;
                for (int x = x0; x <= x1; x++)
                {
                    float nx = (x - x0) / (float)cw;
                    float light = (1f - nx) * 0.42f + ny * 0.58f;
                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
            }
        }

        /// <summary>Vẽ thân giáp/áo thắt eo xòe vai tự nhiên (tapered silhouette + nếp gấp dọc + viền rim sáng trên).</summary>
        public void FillSculptedTorso(float cx, float botY, float topY, float waistW, float shoulderW, ColorRamp ramp, int grp = 2, bool clothFolds = false)
        {
            int y0 = Mathf.FloorToInt(botY), y1 = Mathf.CeilToInt(topY);
            float h = Mathf.Max(1f, y1 - y0);
            for (int y = y0; y <= y1; y++)
            {
                float ny = (y - y0) / h;
                // Vai mở rộng ở ny ~0.78, bo vòm ở cổ ny > 0.88, eo thon ở ny ~0.25
                float curve = ny < 0.82f
                    ? Mathf.Lerp(waistW, shoulderW, Mathf.Sin((ny / 0.82f) * (Mathf.PI * 0.5f)))
                    : Mathf.Lerp(shoulderW, shoulderW * 0.68f, (ny - 0.82f) / 0.18f);
                int hw = Mathf.RoundToInt(curve);
                for (int x = Mathf.RoundToInt(cx) - hw; x <= Mathf.RoundToInt(cx) + hw; x++)
                {
                    float nx = (x - cx) / Mathf.Max(1f, hw);
                    float light = -nx * 0.36f + ny * 0.54f + 0.48f;
                    if (clothFolds) light += Mathf.Sin(nx * 9.5f) * 0.12f;
                    if (y <= y0 + 1) light -= 0.30f;
                    else if (y >= y1 - 1 && nx < 0.35f) light += 0.20f;
                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
            }
        }

        /// <summary>Vẽ đầu chibi hoặc mũ giáp bo cằm mềm mại, hốc má & highlight đỉnh đầu.</summary>
        public void FillChibiDome(float cx, float cy, float rx, float ry, ColorRamp ramp, int grp = 3, bool spikyFur = false)
        {
            int minX = Mathf.FloorToInt(cx - rx - 2), maxX = Mathf.CeilToInt(cx + rx + 2);
            int minY = Mathf.FloorToInt(cy - ry - 2), maxY = Mathf.CeilToInt(cy + ry + 2);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = (x - cx) / rx;
                    float dy = (y - cy) / ry;
                    float rMod = spikyFur ? (1f + Mathf.Sin(Mathf.Atan2(dy, dx) * 9f) * 0.11f) : 1f;
                    float eff = dy < 0f ? (dx * dx * 0.82f + dy * dy * 1.18f) : (dx * dx + dy * dy);
                    if (eff > rMod) continue;

                    float light = -dx * 0.38f + dy * 0.56f + 0.50f;
                    if (eff > 0.72f * rMod && dy < 0.15f) light -= 0.32f;
                    if (eff < 0.78f && dy > 0.52f && dx < 0.2f) light = 0.88f;
                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
            }
        }

        public void FillEllipseShaded(float cx, float cy, float rx, float ry, ColorRamp ramp, int grp = 1, bool specArc = false)
        {
            if (rx <= 0.2f || ry <= 0.2f) return;
            int minX = Mathf.FloorToInt(cx - rx - 1), maxX = Mathf.CeilToInt(cx + rx + 1);
            int minY = Mathf.FloorToInt(cy - ry - 1), maxY = Mathf.CeilToInt(cy + ry + 1);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = (x - cx) / rx;
                    float dy = (y - cy) / ry;
                    float d2 = dx * dx + dy * dy;
                    if (d2 > 1.0f) continue;

                    float light = -dx * 0.42f + dy * 0.58f + 0.50f;
                    if (d2 > 0.72f && light < 0.56f) light -= 0.28f;
                    if (specArc && d2 > 0.35f && d2 < 0.74f && dx < -0.10f && dy > 0.22f) light = 0.96f;
                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
            }
        }

        public void FillBevelBox(float cx, float cy, float rx, float ry, float cornerCut, ColorRamp ramp, int grp = 1)
        {
            int x0 = Mathf.FloorToInt(cx - rx), x1 = Mathf.CeilToInt(cx + rx);
            int y0 = Mathf.FloorToInt(cy - ry), y1 = Mathf.CeilToInt(cy + ry);
            float cw = Mathf.Max(1f, x1 - x0), ch = Mathf.Max(1f, y1 - y0);
            for (int y = y0; y <= y1; y++)
            {
                float ny = (y - y0) / ch;
                float dyAbs = Mathf.Abs(y - cy) - (ry - cornerCut);
                for (int x = x0; x <= x1; x++)
                {
                    float dxAbs = Mathf.Abs(x - cx) - (rx - cornerCut);
                    if (dxAbs > 0f && dyAbs > 0f && dxAbs + dyAbs > cornerCut * 1.12f) continue;
                    float nx = (x - x0) / cw;
                    float light = (1f - nx) * 0.40f + ny * 0.60f;
                    if (y <= y0 + 1 || x >= x1 - 1) light -= 0.28f;
                    else if (y >= y1 - 1 && nx < 0.75f) light += 0.16f;
                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
            }
        }

        public void DrawCapsule(float x0, float y0, float x1, float y1, float r0, float r1, ColorRamp ramp, int grp = 3)
        {
            float pad = Mathf.Max(r0, r1) + 2f;
            int minX = Mathf.FloorToInt(Mathf.Min(x0, x1) - pad), maxX = Mathf.CeilToInt(Mathf.Max(x0, x1) + pad);
            int minY = Mathf.FloorToInt(Mathf.Min(y0, y1) - pad), maxY = Mathf.CeilToInt(Mathf.Max(y0, y1) + pad);
            Vector2 a = new Vector2(x0, y0), ab = new Vector2(x1 - x0, y1 - y0);
            float lenSq = Mathf.Max(0.001f, ab.sqrMagnitude);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
                    Vector2 closest = a + ab * t;
                    float r = Mathf.Lerp(r0, r1, t);
                    float dist = Vector2.Distance(p, closest);
                    if (dist <= r)
                    {
                        Vector2 n = (dist > 0.01f) ? (p - closest) / Mathf.Max(0.5f, r) : new Vector2(0f, 1f);
                        float light = -n.x * 0.44f + n.y * 0.62f + 0.50f;
                        Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                    }
                }
            }
        }

        public void DrawQuadraticBlade(Vector2 p0, Vector2 p1, Vector2 p2, float w0, float w2, ColorRamp blade, int grp = 6, int steps = 36)
        {
            for (int i = 0; i < steps; i++)
            {
                float t0 = i / (float)steps, t1 = (i + 1) / (float)steps;
                Vector2 a = Quad(p0, p1, p2, t0), b = Quad(p0, p1, p2, t1);
                DrawCapsule(a.x, a.y, b.x, b.y, Mathf.Lerp(w0, w2, t0), Mathf.Lerp(w0, w2, t1), blade, grp);
            }
        }

        /// <summary>Vẽ kiếm/đại đao hiện đại có rãnh sống thép ở giữa, chuôi quấn da và chắn kiếm trang trí.</summary>
        public void DrawOrnateSword(Vector2 hilt, Vector2 tip, float halfWidth, ColorRamp blade, ColorRamp guardGold, int grp = 7)
        {
            Vector2 d = (tip - hilt);
            float len = Mathf.Max(4f, d.magnitude);
            Vector2 u = d / len;
            Vector2 perp = new Vector2(-u.y, u.x);

            // Chắn kiếm & chuôi
            Vector2 gA = hilt - perp * (halfWidth * 2.1f);
            Vector2 gB = hilt + perp * (halfWidth * 2.1f);
            DrawCapsule(hilt.x - u.x * 6f, hilt.y - u.y * 6f, hilt.x, hilt.y, 2.0f, 2.0f, new ColorRamp(0x2D160B, 0x5C3317, 0x854D27, 0xB45309), grp);
            FillEllipseShaded(hilt.x - u.x * 7f, hilt.y - u.y * 7f, 2.8f, 2.8f, guardGold, grp, true);

            // Lưỡi kiếm vát 2 mặt sáng/tối + mũi nhọn
            Vector2 bladeStart = hilt + u * 2.5f;
            Vector2 shoulderL = bladeStart - perp * halfWidth;
            Vector2 shoulderR = bladeStart + perp * halfWidth;
            Vector2 midL = bladeStart + u * (len * 0.78f) - perp * (halfWidth * 0.85f);
            Vector2 midR = bladeStart + u * (len * 0.78f) + perp * (halfWidth * 0.85f);
            FillPoly(new[] { shoulderL, midL, tip, midR, shoulderR }, blade, grp);
            // Sống kiếm sáng ở chính giữa
            DrawCapsule(bladeStart.x, bladeStart.y, hilt.x + u.x * (len * 0.86f), hilt.y + u.y * (len * 0.86f), 0.8f, 0.4f, new ColorRamp(blade.midHi, blade.spec, Color.white, Color.white), grp);
            DrawCapsule(gA.x, gA.y, gB.x, gB.y, 2.1f, 2.1f, guardGold, grp);
        }

        public void FillPoly(Vector2[] pts, ColorRamp ramp, int grp = 4, bool clothFolds = false)
        {
            if (pts == null || pts.Length < 3) return;
            float minX = pts[0].x, maxX = pts[0].x, minY = pts[0].y, maxY = pts[0].y;
            for (int i = 1; i < pts.Length; i++)
            {
                if (pts[i].x < minX) minX = pts[i].x; if (pts[i].x > maxX) maxX = pts[i].x;
                if (pts[i].y < minY) minY = pts[i].y; if (pts[i].y > maxY) maxY = pts[i].y;
            }
            float cw = Mathf.Max(1f, maxX - minX), ch = Mathf.Max(1f, maxY - minY);
            for (int y = Mathf.FloorToInt(minY); y <= Mathf.CeilToInt(maxY); y++)
                for (int x = Mathf.FloorToInt(minX); x <= Mathf.CeilToInt(maxX); x++)
                {
                    if (!PointInPoly(x + 0.25f, y + 0.25f, pts)) continue;
                    float nx = (x - minX) / cw, ny = (y - minY) / ch;
                    float light = (1f - nx) * 0.36f + ny * 0.64f;
                    if (clothFolds) light += Mathf.Sin(nx * 14f) * 0.14f;
                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
        }

        public void DrawCrystalSpike(float bx, float by, float tx, float ty, float halfW, ColorRamp ramp, int grp = 5)
        {
            Vector2 dir = new Vector2(tx - bx, ty - by);
            float len = Mathf.Max(1f, dir.magnitude);
            Vector2 u = dir / len, perp = new Vector2(-u.y, u.x);
            Vector2[] poly =
            {
                new Vector2(bx, by) - perp * halfW,
                new Vector2(bx, by) + perp * halfW,
                new Vector2(bx, by) + u * (len * 0.62f) + perp * (halfW * 0.62f),
                new Vector2(tx, ty),
                new Vector2(bx, by) + u * (len * 0.62f) - perp * (halfW * 0.62f)
            };
            FillPoly(poly, ramp, grp);
            DrawCapsule(bx, by, tx, ty, 0.8f, 0.2f, new ColorRamp(ramp.midHi, ramp.spec, Color.white, Color.white), grp);
        }

        public void DrawBatWing(int rootX, int rootY, int tipX, int tipY, int midY, ColorRamp bone, ColorRamp web, int grp = 1)
        {
            int dir = tipX >= rootX ? 1 : -1;
            Vector2 pTip = new Vector2(tipX, tipY);
            Vector2 pMid = new Vector2(rootX + dir * Mathf.Abs(tipX - rootX) * 0.64f, midY);
            Vector2 pLow = new Vector2(rootX + dir * Mathf.Abs(tipX - rootX) * 0.32f, midY - 8);
            Vector2 pRoot = new Vector2(rootX, rootY), pHip = new Vector2(rootX, rootY - 15);
            FillPoly(new[] { pRoot, pTip, pMid, pLow, pHip }, web, grp, true);
            ClearCircle(Mathf.RoundToInt((pTip.x + pMid.x) * 0.5f), Mathf.RoundToInt(pMid.y - 5), 6);
            ClearCircle(Mathf.RoundToInt((pMid.x + pLow.x) * 0.5f), Mathf.RoundToInt(pLow.y - 5), 5);
            DrawCapsule(rootX, rootY, tipX, tipY, 2.5f, 1.0f, bone, grp);
            DrawCapsule(rootX + dir * 7, rootY + 2, pMid.x, pMid.y, 1.6f, 0.8f, bone, grp);
            DrawCapsule(rootX + dir * 4, rootY - 4, pLow.x, pLow.y, 1.4f, 0.7f, bone, grp);
        }

        private void ClearCircle(int cx, int cy, int r)
        {
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r && x >= 0 && x < W && y >= 0 && y < H)
                    { _px[y * W + x] = Color.clear; _group[y * W + x] = 0; }
        }

        public void DrawChibiFeet(int cx, int botY, int halfSpan, int wFoot, int hFoot, ColorRamp boot, ColorRamp trim, int stride, int grp = 1)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                int fx = cx + side * halfSpan + (side < 0 ? -stride : stride);
                FillBevelBox(fx, botY + hFoot * 0.5f, wFoot * 0.55f, hFoot * 0.55f, 1.5f, boot, grp);
                FillRectShaded(fx - wFoot / 2, botY + hFoot - 2, fx + wFoot / 2, botY + hFoot, trim, grp);
            }
        }

        /// <summary>Vẽ đai lưng + khóa thắt lưng trang trí tạo điểm nhấn trung tâm nhân vật.</summary>
        public void DrawBeltAndBuckle(int cx, int y, int halfW, ColorRamp leather, ColorRamp gold, int grp = 4)
        {
            FillRectShaded(cx - halfW, y - 2, cx + halfW, y + 1, leather, grp);
            FillBevelBox(cx, y, 3.5f, 2.5f, 1, gold, grp + 1);
            Plot(cx, y, leather.deep, grp + 1);
        }

        /// <summary>Vẽ mắt biểu cảm có quầng sáng (eyeType: 0=hung dữ nghiêng, 1=tròn tinh anh, 2=khe sáng ẩn).</summary>
        public void DrawExpressiveEye(int cx, int cy, int w, int h, int slantDir, Color iris, Color brow, int grp = 9)
        {
            for (int y = cy - 1; y <= cy + h + 1; y++)
                for (int x = cx - 1; x <= cx + w + 1; x++)
                    Plot(x, y, ColorRamp.Hex(0x090710), grp);
            for (int y = cy; y < cy + h; y++)
                for (int x = cx; x < cx + w; x++)
                    Plot(x, y, iris, grp);
            Plot(cx + (slantDir > 0 ? w - 1 : 0), cy + h - 1, Color.white, grp);
            if (brow.a > 0.1f)
            {
                for (int i = 0; i <= w + 1; i++)
                {
                    int by = cy + h + 1 + (slantDir > 0 ? (w + 1 - i) / 2 : i / 2);
                    Plot(cx - 1 + i, by, brow, grp);
                    Plot(cx - 1 + i, by + 1, brow, grp);
                }
            }
        }

        /// <summary>Rắc hạt phép thuật / đom đóm phát sáng nhỏ quanh vũ khí & Boss.</summary>
        public void AddMagicMote(int cx, int cy, Color core, Color halo)
        {
            BlendPlot(cx - 1, cy, halo, 0.55f); BlendPlot(cx + 1, cy, halo, 0.55f);
            BlendPlot(cx, cy - 1, halo, 0.55f); BlendPlot(cx, cy + 1, halo, 0.55f);
            Plot(cx, cy, core, 9);
        }

        public void ApplySurfaceTexture(int grpTarget, Color darkSpeck, Color lightSpeck, int densityMod = 17)
        {
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int idx = y * W + x;
                    if (_group[idx] != grpTarget || _px[idx].a < 0.5f) continue;
                    int h = (x * 73856093 ^ y * 19349663) & 0x7FFFFFFF;
                    if (h % densityMod == 0) _px[idx] = Color.Lerp(_px[idx], darkSpeck, 0.55f);
                    else if (h % (densityMod + 6) == 1) _px[idx] = Color.Lerp(_px[idx], lightSpeck, 0.42f);
                }
        }

        /// <summary>Viền ink đậm bên ngoài + viền AO mảnh tách biệt từng lớp bộ phận.</summary>
        public void FinalizeOutline(Color outerInk, bool innerCreases = true)
        {
            Color[] src = (Color[])_px.Clone();
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int idx = y * W + x;
                    Color cur = src[idx];
                    if (cur.a < 0.1f)
                    {
                        bool touch = false;
                        for (int k = 0; k < 4; k++)
                        {
                            int nx = x + dx[k], ny = y + dy[k];
                            if (nx >= 0 && nx < W && ny >= 0 && ny < H && src[ny * W + nx].a > 0.25f) { touch = true; break; }
                        }
                        if (touch) _px[idx] = outerInk;
                    }
                    else if (innerCreases)
                    {
                        int myGrp = _group[idx];
                        if (myGrp > 0 && myGrp != 9 && y > 0)
                        {
                            int below = _group[(y - 1) * W + x];
                            if (below > 0 && below != myGrp && below != 9)
                                _px[idx] = Color.Lerp(cur, outerInk, 0.58f);
                        }
                    }
                }
        }

        public Texture2D ToTexture()
        {
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            t.SetPixels(_px);
            t.Apply();
            return t;
        }

        public Sprite ToSprite(float pixelsPerUnit, float pivotY = 0.5f)
            => Sprite.Create(ToTexture(), new Rect(0, 0, W, H), new Vector2(0.5f, pivotY), pixelsPerUnit);

        private static Color SampleRamp(ColorRamp r, float light, int x, int y)
        {
            float dither = (((x + y) & 1) == 0 ? 0.025f : -0.025f);
            float l = Mathf.Clamp01(light + dither);
            if (l < 0.18f) return r.deep;
            if (l < 0.36f) return r.shadow;
            if (l < 0.64f) return r.baseCol;
            if (l < 0.87f) return r.midHi;
            return r.spec;
        }

        private static Vector2 Quad(Vector2 a, Vector2 b, Vector2 c, float t)
        {
            float u = 1f - t;
            return a * (u * u) + b * (2f * u * t) + c * (t * t);
        }

        private static bool PointInPoly(float px, float py, Vector2[] poly)
        {
            bool inside = false;
            int n = poly.Length;
            for (int i = 0, j = n - 1; i < n; j = i++)
                if (((poly[i].y > py) != (poly[j].y > py)) &&
                    (px < (poly[j].x - poly[i].x) * (py - poly[i].y) / (poly[j].y - poly[i].y + 0.0001f) + poly[i].x))
                    inside = !inside;
            return inside;
        }
    }
}
