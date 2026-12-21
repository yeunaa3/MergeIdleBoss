using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Anh nen MAN START (key art pixel 480x270, hien o 1920x1080 = pixel to gap 4, loc Point), phong cach tranh minh hoa SANG - TUOI
    /// nhu man hinh chinh cua game phong thu thap: bau troi xanh co may, nui xa xanh mo, da bay, doi co xanh + con duong dat.
    /// Nhan vat (4 Tuong, Trum, quai, thap) va logo la cac lop UI dat len tren (HudScreen.BuildStartPoster + builder).
    /// </summary>
    public static partial class StartArtV2
    {
        public const int W = 270;
        public const int H = 600;

        static Sprite _cache;
        static Sprite _logo;

        public static void ClearCache()
        {
            _cache = null;
            _logo = null;
        }

        static Color32 C(int rgb, float a = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);
        }

        static int Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 1274126177;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h ^ (h >> 16)) & 0x7fffffff;
            }
        }

        static void Put(Color32[] px, int w, int h, int x, int y, Color32 c)
        {
            if (x < 0 || y < 0 || x >= w || y >= h) return;
            px[y * w + x] = c;
        }

        static void Blend(Color32[] px, int w, int h, int x, int y, Color c, float a)
        {
            if (x < 0 || y < 0 || x >= w || y >= h) return;
            Color old = px[y * w + x];
            px[y * w + x] = Color.Lerp(old, c, Mathf.Clamp01(a));
        }

        static void FillEllipse(Color32[] px, int w, int h, float cx, float cy, float rx, float ry, Color32 c)
        {
            for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - ry)); y <= Mathf.Min(h - 1, Mathf.CeilToInt(cy + ry)); y++)
                for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - rx)); x <= Mathf.Min(w - 1, Mathf.CeilToInt(cx + rx)); x++)
                {
                    float dx = (x - cx) / rx, dy = (y - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) px[y * w + x] = c;
                }
        }

        static void GlowAt(Color32[] px, float cx, float cy, float r, Color col, float strength)
        {
            for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - r)); y <= Mathf.Min(H - 1, Mathf.CeilToInt(cy + r)); y++)
                for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - r)); x <= Mathf.Min(W - 1, Mathf.CeilToInt(cx + r)); x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / r;
                    if (d >= 1f) continue;
                    Blend(px, W, H, x, y, col, Mathf.Pow(1f - d, 2f) * strength);
                }
        }

        static readonly float[,] Bayer = { { 0f, 0.5f }, { 0.75f, 0.25f } };

        static bool Eq(Color32 a, Color32 b)
        {
            return a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a;
        }

        static void Cloud(Color32[] px, float cx, float cy, float s)
        {
            Color32 white = C(0xFFFFFF), shade = C(0xD6EEFB), shade2 = C(0xB4DCF2);
            float[,] puffs = { { 0f, 0f, 22f, 12f }, { -22f, -3f, 15f, 9f }, { 21f, -2f, 17f, 10f }, { -6f, 8f, 16f, 11f }, { 11f, 7f, 13f, 9f } };
            // bong duoi truoc, mat sang sau
            for (int pass = 0; pass < 3; pass++)
            {
                Color32 col = pass == 0 ? shade2 : (pass == 1 ? shade : white);
                float dy = pass == 0 ? -4f : (pass == 1 ? -2f : 0f);
                for (int i = 0; i < puffs.GetLength(0); i++)
                    FillEllipse(px, W, H, cx + puffs[i, 0] * s, cy + (puffs[i, 1] + dy) * s, puffs[i, 2] * s, puffs[i, 3] * s, col);
            }
        }

        public static Sprite Backdrop()
        {
            if (_cache != null) return _cache;
            var px = new Color32[W * H];

            PaintDuskScene(px);

            // Phong len x2 bang thuat toan pixel-art EPX (Scale2x): canh cheo muot hon, anh 960x540 sac net hon mot chut
            int W2 = W * 2, H2 = H * 2;
            var big = new Color32[W2 * H2];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    Color32 p = px[y * W + x];
                    Color32 up = y + 1 < H ? px[(y + 1) * W + x] : p;
                    Color32 dn = y > 0 ? px[(y - 1) * W + x] : p;
                    Color32 rt = x + 1 < W ? px[y * W + x + 1] : p;
                    Color32 lf = x > 0 ? px[y * W + x - 1] : p;
                    Color32 tl = (Eq(lf, up) && !Eq(lf, dn) && !Eq(up, rt)) ? up : p;
                    Color32 tr = (Eq(up, rt) && !Eq(up, lf) && !Eq(rt, dn)) ? rt : p;
                    Color32 bl = (Eq(dn, lf) && !Eq(dn, rt) && !Eq(lf, up)) ? lf : p;
                    Color32 br = (Eq(rt, dn) && !Eq(rt, up) && !Eq(dn, lf)) ? dn : p;
                    big[(y * 2 + 1) * W2 + x * 2] = tl;
                    big[(y * 2 + 1) * W2 + x * 2 + 1] = tr;
                    big[(y * 2) * W2 + x * 2] = bl;
                    big[(y * 2) * W2 + x * 2 + 1] = br;
                }

            var tex = new Texture2D(W2, H2, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(big);
            tex.Apply(false, false);
            _cache = Sprite.Create(tex, new Rect(0, 0, W2, H2), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            return _cache;
        }

        // ---------------------------------------------------------------------
        // LOGO: 2 thanh kiem bat cheo (chu nam o lop UI ben tren)
        // ---------------------------------------------------------------------
        static void ThickLine(Color32[] px, int w, int h, float x0, float y0, float x1, float y1, float thick, Color32 c)
        {
            float len = Mathf.Max(1f, Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)));
            int steps = Mathf.CeilToInt(len * 2f);
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float x = Mathf.Lerp(x0, x1, t), y = Mathf.Lerp(y0, y1, t);
                for (int oy = -Mathf.CeilToInt(thick); oy <= Mathf.CeilToInt(thick); oy++)
                    for (int ox = -Mathf.CeilToInt(thick); ox <= Mathf.CeilToInt(thick); ox++)
                        if (ox * ox + oy * oy <= thick * thick) Put(px, w, h, Mathf.RoundToInt(x) + ox, Mathf.RoundToInt(y) + oy, c);
            }
        }

        static void Sword(Color32[] px, int w, int h, float tipX, float tipY, float baseX, float baseY)
        {
            Color32 ink = C(0x1B1424);
            float dx = baseX - tipX, dy = baseY - tipY;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            float nx = dx / len, ny = dy / len;
            // luoi kiem
            float bladeEnd = 0.70f;
            ThickLine(px, w, h, tipX, tipY, tipX + dx * bladeEnd, tipY + dy * bladeEnd, 5.2f, ink);
            ThickLine(px, w, h, tipX, tipY, tipX + dx * bladeEnd, tipY + dy * bladeEnd, 3.6f, C(0xAEB9C8));
            ThickLine(px, w, h, tipX + nx * 3f, tipY + ny * 3f - 1f, tipX + dx * bladeEnd, tipY + dy * bladeEnd - 1f, 1.3f, C(0xF2F7FF));
            // chan kiem + cung kiem + tay cam
            float gx = tipX + dx * bladeEnd, gy = tipY + dy * bladeEnd;
            float px2 = -ny, py2 = nx;
            ThickLine(px, w, h, gx - px2 * 9f, gy - py2 * 9f, gx + px2 * 9f, gy + py2 * 9f, 3.4f, ink);
            ThickLine(px, w, h, gx - px2 * 8f, gy - py2 * 8f, gx + px2 * 8f, gy + py2 * 8f, 2.0f, C(0xE9A62A));
            ThickLine(px, w, h, gx, gy, baseX, baseY, 3.6f, ink);
            ThickLine(px, w, h, gx, gy, baseX, baseY, 2.2f, C(0x8A5A30));
            FillEllipse(px, w, h, baseX, baseY, 4.6f, 4.6f, ink);
            FillEllipse(px, w, h, baseX, baseY, 3.2f, 3.2f, C(0xE9A62A));
        }

        /// <summary>Hai thanh kiem bat cheo (200x130) lam nen cho chu logo.</summary>
        public static Sprite LogoSwords()
        {
            if (_logo != null) return _logo;
            const int LW = 200, LH = 130;
            var px = new Color32[LW * LH];
            Sword(px, LW, LH, 22f, 118f, 168f, 8f);
            Sword(px, LW, LH, 178f, 118f, 32f, 8f);
            var tex = new Texture2D(LW, LH, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            _logo = Sprite.Create(tex, new Rect(0, 0, LW, LH), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            return _logo;
        }
    }
}
