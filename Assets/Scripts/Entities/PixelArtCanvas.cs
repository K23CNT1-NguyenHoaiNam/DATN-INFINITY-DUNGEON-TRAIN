using UnityEngine;

namespace InfiniteDungeon.Entities
{
    /// <summary>
    /// Bảng màu 4 sắc độ chuẩn pixel-art (Tối hắt bóng tím/chàm -> Đậm -> Sáng -> Phản chiếu).
    /// </summary>
    public readonly struct ColorRamp
    {
        public readonly Color shadow;
        public readonly Color baseCol;
        public readonly Color midHi;
        public readonly Color spec;

        public ColorRamp(int shadowHex, int baseHex, int midHiHex, int specHex)
        {
            shadow = Hex(shadowHex);
            baseCol = Hex(baseHex);
            midHi = Hex(midHiHex);
            spec = Hex(specHex);
        }

        public ColorRamp(Color s, Color b, Color h, Color sp)
        {
            shadow = s;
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
    /// Bộ công cụ vẽ Pixel-Art độ phân giải cao (64x64 & 96x96) mô phỏng ngôn ngữ tạo hình
    /// Soul Knight / Dead Cells / Minecraft Dungeons:
    /// hình khối bo tròn, chân tay thon nhọn, đổ bóng định hướng ánh sáng trên-trái, vết nứt/creases và viền ink có chọn lọc.
    /// </summary>
    public sealed class PixelArtCanvas
    {
        public readonly int W;
        public readonly int H;
        private readonly Color[] _px;
        private readonly int[] _group; // Đánh dấu ID nhóm khối để vẽ viền ranh giới bên trong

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

        public void FillRectShaded(int x0, int y0, int x1, int y1, ColorRamp ramp, int grp = 1)
        {
            if (x1 < x0) { int t = x0; x0 = x1; x1 = t; }
            if (y1 < y0) { int t = y0; y0 = y1; y1 = t; }
            int cw = Mathf.Max(1, x1 - x0);
            int ch = Mathf.Max(1, y1 - y0);
            for (int y = y0; y <= y1; y++)
            {
                float ny = (y - y0) / (float)ch;
                for (int x = x0; x <= x1; x++)
                {
                    float nx = (x - x0) / (float)cw;
                    float light = (1f - nx) * 0.45f + ny * 0.55f;
                    Color c = SampleRamp(ramp, light, x, y);
                    Plot(x, y, c, grp);
                }
            }
        }

        /// <summary>Vẽ khối elip đổ bóng định hướng trên-trái (có bo viền bóng tối dưới-phải).</summary>
        public void FillEllipseShaded(float cx, float cy, float rx, float ry, ColorRamp ramp, int grp = 1, bool specDot = false)
        {
            if (rx <= 0.2f || ry <= 0.2f) return;
            int minX = Mathf.FloorToInt(cx - rx - 1);
            int maxX = Mathf.CeilToInt(cx + rx + 1);
            int minY = Mathf.FloorToInt(cy - ry - 1);
            int maxY = Mathf.CeilToInt(cy + ry + 1);

            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = (x - cx) / rx;
                    float dy = (y - cy) / ry;
                    float d2 = dx * dx + dy * dy;
                    if (d2 > 1.0f) continue;

                    // Ánh sáng chiếu từ trên-trái (-0.55, +0.83)
                    float light = (-dx * 0.45f + dy * 0.60f + 0.50f);
                    // Vùng lùi gần biên dưới-phải chuyển tối sâu hơn tạo độ dày khối
                    if (d2 > 0.72f && light < 0.58f) light -= 0.25f;
                    if (specDot && dx < -0.15f && dx > -0.55f && dy > 0.25f && dy < 0.65f) light = 0.96f;

                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
            }
        }

        /// <summary>Vẽ khối tròn vòm đầu kiểu Soul Knight (trên tròn, dưới vuông hơi vát cằm).</summary>
        public void FillChibiDome(float cx, float cy, float rx, float ry, ColorRamp ramp, int grp = 2)
        {
            int minX = Mathf.FloorToInt(cx - rx - 1);
            int maxX = Mathf.CeilToInt(cx + rx + 1);
            int minY = Mathf.FloorToInt(cy - ry - 1);
            int maxY = Mathf.CeilToInt(cy + ry + 1);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = (x - cx) / rx;
                    float dy = (y - cy) / ry;
                    // Cằm hơi bẹt hơn đỉnh đầu để đúng dáng chibi
                    float effectiveR = dy < 0f ? (dx * dx * 0.85f + dy * dy * 1.15f) : (dx * dx + dy * dy);
                    if (effectiveR > 1.0f) continue;

                    float light = (-dx * 0.42f + dy * 0.58f + 0.52f);
                    if (effectiveR > 0.78f && dy < 0.2f) light -= 0.28f;
                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
            }
        }

        /// <summary>Vẽ đoạn chi/sừng/kiếm/đuôi/chân thon từ điểm A (r0) tới B (r1) kèm đổ bóng.</summary>
        public void DrawCapsule(float x0, float y0, float x1, float y1, float r0, float r1, ColorRamp ramp, int grp = 3)
        {
            float pad = Mathf.Max(r0, r1) + 2f;
            int minX = Mathf.FloorToInt(Mathf.Min(x0, x1) - pad);
            int maxX = Mathf.CeilToInt(Mathf.Max(x0, x1) + pad);
            int minY = Mathf.FloorToInt(Mathf.Min(y0, y1) - pad);
            int maxY = Mathf.CeilToInt(Mathf.Max(y0, y1) + pad);

            Vector2 a = new Vector2(x0, y0);
            Vector2 ab = new Vector2(x1 - x0, y1 - y0);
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
                        float light = (-n.x * 0.45f + n.y * 0.65f + 0.52f);
                        Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                    }
                }
            }
        }

        /// <summary>Vẽ đa giác lồi/tùy ý có đổ bóng trên-trái (cho mũ trùm, cánh dơi, tinh thể, áo choàng rách).</summary>
        public void FillPoly(Vector2[] pts, ColorRamp ramp, int grp = 4)
        {
            if (pts == null || pts.Length < 3) return;
            float minX = pts[0].x, maxX = pts[0].x, minY = pts[0].y, maxY = pts[0].y;
            for (int i = 1; i < pts.Length; i++)
            {
                if (pts[i].x < minX) minX = pts[i].x;
                if (pts[i].x > maxX) maxX = pts[i].x;
                if (pts[i].y < minY) minY = pts[i].y;
                if (pts[i].y > maxY) maxY = pts[i].y;
            }
            float cw = Mathf.Max(1f, maxX - minX);
            float ch = Mathf.Max(1f, maxY - minY);

            for (int y = Mathf.FloorToInt(minY); y <= Mathf.CeilToInt(maxY); y++)
            {
                for (int x = Mathf.FloorToInt(minX); x <= Mathf.CeilToInt(maxX); x++)
                {
                    if (!PointInPoly(x + 0.25f, y + 0.25f, pts)) continue;
                    float nx = (x - minX) / cw;
                    float ny = (y - minY) / ch;
                    float light = (1f - nx) * 0.38f + ny * 0.62f;
                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
            }
        }

        /// <summary>Vẽ tinh thể nhọn đa cạnh (cho Crystal Beetle, Ice Spikes, Crystal Crown).</summary>
        public void DrawCrystalSpike(float bx, float by, float tx, float ty, float halfW, ColorRamp ramp, int grp = 5)
        {
            Vector2 dir = new Vector2(tx - bx, ty - by);
            float len = Mathf.Max(1f, dir.magnitude);
            Vector2 u = dir / len;
            Vector2 perp = new Vector2(-u.y, u.x);
            Vector2[] poly =
            {
                new Vector2(bx, by) - perp * halfW,
                new Vector2(bx, by) + perp * halfW,
                new Vector2(bx, by) + u * (len * 0.62f) + perp * (halfW * 0.65f),
                new Vector2(tx, ty),
                new Vector2(bx, by) + u * (len * 0.62f) - perp * (halfW * 0.65f)
            };
            FillPoly(poly, ramp, grp);
            // Đường sống sáng tinh thể ở giữa
            DrawCapsule(bx, by, tx, ty, 0.7f, 0.2f, new ColorRamp(ramp.midHi, ramp.spec, Color.white, Color.white), grp);
        }

        /// <summary>Vẽ đường gân/mắt/vẽ mặt phát sáng kèm viền hốc mắt.</summary>
        /// <summary>Vẽ khối giáp / đá vát cạnh (không tròn kiểu quả trứng, chuẩn phong cách Soul Knight / Minecraft Dungeons).</summary>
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
                    if (dxAbs > 0f && dyAbs > 0f && dxAbs + dyAbs > cornerCut * 1.15f) continue;
                    float nx = (x - x0) / cw;
                    float light = (1f - nx) * 0.42f + ny * 0.58f;
                    // Tối viền đáy & mép phải tạo chiều sâu khối 2.5D
                    if (y <= y0 + 1 || x >= x1 - 1) light -= 0.25f;
                    else if (y >= y1 - 1) light += 0.14f;
                    Plot(x, y, SampleRamp(ramp, light, x, y), grp);
                }
            }
        }

        /// <summary>Vẽ lưỡi kiếm/lưỡi hái cong theo đường Bezier bậc 2 có sống kiếm và độ dày thuôn nhọn.</summary>
        public void DrawQuadraticBlade(Vector2 p0, Vector2 p1, Vector2 p2, float w0, float w2, ColorRamp blade, int grp = 6, int steps = 36)
        {
            for (int i = 0; i < steps; i++)
            {
                float t0 = i / (float)steps;
                float t1 = (i + 1) / (float)steps;
                Vector2 a = Quad(p0, p1, p2, t0);
                Vector2 b = Quad(p0, p1, p2, t1);
                float r0 = Mathf.Lerp(w0, w2, t0);
                float r1 = Mathf.Lerp(w0, w2, t1);
                DrawCapsule(a.x, a.y, b.x, b.y, r0, r1, blade, grp);
            }
        }

        /// <summary>Vẽ cánh dơi/quỷ có xương sống và màng cánh lượn cong lõm vào trong.</summary>
        public void DrawBatWing(int rootX, int rootY, int tipX, int tipY, int midY, ColorRamp bone, ColorRamp web, int grp = 1)
        {
            int dir = tipX >= rootX ? 1 : -1;
            Vector2 pTip = new Vector2(tipX, tipY);
            Vector2 pMid = new Vector2(rootX + dir * Mathf.Abs(tipX - rootX) * 0.65f, midY);
            Vector2 pLow = new Vector2(rootX + dir * Mathf.Abs(tipX - rootX) * 0.35f, midY - 6);
            Vector2 pRoot = new Vector2(rootX, rootY);
            Vector2 pHip = new Vector2(rootX, rootY - 12);
            FillPoly(new[] { pRoot, pTip, pMid, pLow, pHip }, web, grp);
            // Khoét 2 cung lõm dưới màng cánh để ra dáng cánh dơi thật
            ClearSemiCircle(Mathf.RoundToInt((pTip.x + pMid.x) * 0.5f), Mathf.RoundToInt(pMid.y - 4), 5);
            ClearSemiCircle(Mathf.RoundToInt((pMid.x + pLow.x) * 0.5f), Mathf.RoundToInt(pLow.y - 4), 4);
            DrawCapsule(rootX, rootY, tipX, tipY, 2.2f, 1.0f, bone, grp);
            DrawCapsule(rootX + dir * 6, rootY + 2, pMid.x, pMid.y, 1.5f, 0.8f, bone, grp);
        }

        private void ClearSemiCircle(int cx, int cy, int r)
        {
            for (int y = cy - r; y <= cy + r; y++)
                for (int x = cx - r; x <= cx + r; x++)
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) <= r * r && x >= 0 && x < W && y >= 0 && y < H)
                    {
                        _px[y * W + x] = Color.clear;
                        _group[y * W + x] = 0;
                    }
        }

        /// <summary>Vẽ chân bàn phẳng kiểu chibi Soul Knight (thay cho chân xúc xích).</summary>
        public void DrawChibiFeet(int cx, int botY, int halfSpan, int wFoot, int hFoot, ColorRamp ramp, int stride, int grp = 1)
        {
            FillRectShaded(cx - halfSpan - wFoot / 2 - stride, botY, cx - halfSpan + wFoot / 2 - stride, botY + hFoot, ramp, grp);
            FillRectShaded(cx + halfSpan - wFoot / 2 + stride, botY, cx + halfSpan + wFoot / 2 + stride, botY + hFoot, ramp, grp);
        }

        /// <summary>Vẽ khe mắt/lông mày sắc cạnh biểu cảm (bỏ kiểu mắt kim cương 4 cánh giống hệt nhau).</summary>
        public void DrawExpressiveEye(int cx, int cy, int w, int h, int slantDir, Color iris, Color brow, int grp = 9)
        {
            // Viền tối hốc mắt
            for (int y = cy - 1; y <= cy + h + 1; y++)
                for (int x = cx - 1; x <= cx + w + 1; x++)
                    Plot(x, y, ColorRamp.Hex(0x090710), grp);
            for (int y = cy; y < cy + h; y++)
                for (int x = cx; x < cx + w; x++)
                    Plot(x, y, iris, grp);
            Plot(cx + (slantDir > 0 ? w - 1 : 0), cy + h - 1, Color.white, grp);
            // Lông mày nghiêng tạo vẻ hung dữ (\  / chúi vào giữa, vì y tăng dần lên trên)
            if (brow.a > 0.1f)
            {
                for (int i = 0; i <= w + 1; i++)
                {
                    int by = cy + h + 1 + (slantDir > 0 ? (w + 1 - i) / 2 : i / 2);
                    Plot(cx - 1 + i, by, brow, grp);
                }
            }
        }

        private static Vector2 Quad(Vector2 a, Vector2 b, Vector2 c, float t)
        {
            float u = 1f - t;
            return a * (u * u) + b * (2f * u * t) + c * (t * t);
        }

        public void DrawGlowingEye(int cx, int cy, int rx, int ry, Color eyeCore, Color eyeGlow, bool withSocket = true)
        {
            if (withSocket)
                FillEllipseShaded(cx, cy, rx + 1.2f, ry + 1.2f, new ColorRamp(0x090710, 0x161124, 0x161124, 0x161124), 9);
            FillEllipseShaded(cx, cy, rx, ry, new ColorRamp(eyeGlow, eyeGlow, eyeCore, Color.white), 9, true);
        }

        /// <summary>Vẽ vết nứt / mảng rêu / vết rỉ sét ngẫu nhiên có hạt cố định.</summary>
        public void ApplySurfaceTexture(int grpTarget, Color darkSpeck, Color lightSpeck, int densityMod = 17)
        {
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int idx = y * W + x;
                    if (_group[idx] != grpTarget || _px[idx].a < 0.5f) continue;
                    int h = (x * 73856093 ^ y * 19349663) & 0x7FFFFFFF;
                    if (h % densityMod == 0) _px[idx] = Color.Lerp(_px[idx], darkSpeck, 0.55f);
                    else if (h % (densityMod + 6) == 1) _px[idx] = Color.Lerp(_px[idx], lightSpeck, 0.40f);
                }
        }

        /// <summary>Vẽ viền mực tối bên ngoài VÀ viền mảnh tách biệt các nhóm bộ phận (đầu/giáp/vũ khí).</summary>
        public void FinalizeOutline(Color outerInk, bool innerCreases = true)
        {
            Color[] src = (Color[])_px.Clone();
            int[] dx = { -1, 1, 0, 0 };
            int[] dy = { 0, 0, -1, 1 };

            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    int idx = y * W + x;
                    Color cur = src[idx];
                    if (cur.a < 0.1f)
                    {
                        bool touchOpaque = false;
                        for (int k = 0; k < 4; k++)
                        {
                            int nx = x + dx[k], ny = y + dy[k];
                            if (nx >= 0 && nx < W && ny >= 0 && ny < H && src[ny * W + nx].a > 0.2f)
                            {
                                touchOpaque = true;
                                break;
                            }
                        }
                        if (touchOpaque) _px[idx] = outerInk;
                    }
                    else if (innerCreases)
                    {
                        // Chỉ vẽ viền tối mảnh phía trên/dưới giữa hai bộ phận khác group (vd: mũ với thân)
                        int myGrp = _group[idx];
                        if (myGrp > 0 && y > 0 && _px[(y - 1) * W + x].a > 0.2f && _group[(y - 1) * W + x] > 0 && _group[(y - 1) * W + x] != myGrp)
                        {
                            // Đừng làm tối màu mắt phát sáng (group 9)
                            if (myGrp != 9 && _group[(y - 1) * W + x] != 9)
                                _px[idx] = Color.Lerp(cur, outerInk, 0.52f);
                        }
                    }
                }
            }
        }

        public Texture2D ToTexture()
        {
            var t = new Texture2D(W, H, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Point,
                wrapMode = TextureWrapMode.Clamp
            };
            t.SetPixels(_px);
            t.Apply();
            return t;
        }

        public Sprite ToSprite(float pixelsPerUnit, float pivotY = 0.5f)
        {
            return Sprite.Create(ToTexture(), new Rect(0, 0, W, H), new Vector2(0.5f, pivotY), pixelsPerUnit);
        }

        private static Color SampleRamp(ColorRamp r, float light, int x, int y)
        {
            // Checkerboard dither nhẹ ở biên chuyển sắc độ để mượt mắt đúng chất pixel-art cổ điển
            float dither = (((x + y) & 1) == 0 ? 0.03f : -0.03f);
            float l = Mathf.Clamp01(light + dither);
            if (l < 0.30f) return r.shadow;
            if (l < 0.62f) return r.baseCol;
            if (l < 0.87f) return r.midHi;
            return r.spec;
        }

        private static bool PointInPoly(float px, float py, Vector2[] poly)
        {
            bool inside = false;
            int n = poly.Length;
            for (int i = 0, j = n - 1; i < n; j = i++)
            {
                if (((poly[i].y > py) != (poly[j].y > py)) &&
                    (px < (poly[j].x - poly[i].x) * (py - poly[i].y) / (poly[j].y - poly[i].y + 0.0001f) + poly[i].x))
                {
                    inside = !inside;
                }
            }
            return inside;
        }
    }
}
