using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Anh nen MAN START (key art pixel 480x270, hien o 1920x1080 = pixel to gap 4, loc Point), phong cach tranh minh hoa SANG - TUOI
    /// nhu man hinh chinh cua game phong thu thap: bau troi xanh co may, nui xa xanh mo, da bay, doi co xanh + con duong dat.
    /// Nhan vat (4 Tuong, Trum, quai, thap) va logo la cac lop UI dat len tren (HudScreen.BuildStartPoster + builder).
    /// </summary>
    public static class StartArtV2
    {
        public const int W = 480;
        public const int H = 270;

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

            // ---- 1. Bau troi xanh sang (dither pixel) ----
            Color top = C(0x2E9CE6), mid = C(0x6CC4F2), low = C(0xBFEAFA);
            for (int y = 0; y < H; y++)
            {
                float t = y / (float)(H - 1);
                Color col = t > 0.55f ? Color.Lerp(mid, top, (t - 0.55f) / 0.45f) : Color.Lerp(low, mid, t / 0.55f);
                for (int x = 0; x < W; x++)
                {
                    float d = (Bayer[x & 1, y & 1] - 0.4f) * 0.03f;
                    px[y * W + x] = new Color(Mathf.Clamp01(col.r + d), Mathf.Clamp01(col.g + d), Mathf.Clamp01(col.b + d), 1f);
                }
            }
            GlowAt(px, 70f, 235f, 90f, C(0xFFF9D0), 0.55f);

            // ---- 2. May cuc to, nhieu tang ----
            Cloud(px, 110f, 205f, 1.2f);
            Cloud(px, 300f, 238f, 1.0f);
            Cloud(px, 430f, 196f, 1.35f);
            Cloud(px, 40f, 150f, 0.8f);
            Cloud(px, 235f, 160f, 0.95f);
            Cloud(px, 360f, 128f, 0.7f);

            // ---- 3. Nui xa xanh mo (2 lop co suong) ----
            for (int x = 0; x < W; x++)
            {
                float a = x / (float)W * Mathf.PI * 2f;
                int hA = 140 + Mathf.RoundToInt(14f * Mathf.Sin(a * 2f + 0.8f) + 7f * Mathf.Sin(a * 5f + 2f) + 3f * Mathf.Sin(a * 11f));
                for (int y = 100; y < hA; y++) Put(px, W, H, x, y, y > hA - 3 ? C(0xA9D6EE) : C(0x93C6E6));
                int hB = 124 + Mathf.RoundToInt(10f * Mathf.Sin(a * 3f + 2.2f) + 5f * Mathf.Sin(a * 7f + 1f));
                for (int y = 90; y < hB; y++) Put(px, W, H, x, y, y > hB - 2 ? C(0x7FB6DA) : C(0x6BA4CE));
            }
            // lop suong mong o chan nui
            for (int y = 96; y < 122; y++)
                for (int x = 0; x < W; x++)
                    Blend(px, W, H, x, y, C(0xDDF4FF), 0.22f * (1f - (y - 96) / 26f));

            // ---- 4. Hon da bay (goc tren trai) co lap lanh ----
            FillEllipse(px, W, H, 92f, 206f, 15f, 11f, C(0x4F5A72));
            FillEllipse(px, W, H, 90f, 208f, 13f, 9f, C(0x8591AB));
            FillEllipse(px, W, H, 88f, 210f, 8f, 5f, C(0xB4BFD4));
            FillEllipse(px, W, H, 138f, 188f, 8f, 6f, C(0x4F5A72));
            FillEllipse(px, W, H, 137f, 189f, 6f, 4f, C(0x8591AB));
            FillEllipse(px, W, H, 108f, 196f, 4f, 3f, C(0x6B7690));
            Put(px, W, H, 104, 226, C(0xFFFFFF)); Put(px, W, H, 103, 226, C(0xE8F8FF)); Put(px, W, H, 105, 226, C(0xE8F8FF)); Put(px, W, H, 104, 227, C(0xE8F8FF)); Put(px, W, H, 104, 225, C(0xE8F8FF));

            // ---- 5. Doi co xanh phia sau + doi truoc voi con duong dat ----
            for (int x = 0; x < W; x++)
            {
                float a = x / (float)W * Mathf.PI * 2f;
                int hh = 106 + Mathf.RoundToInt(9f * Mathf.Sin(a * 1.5f + 1.2f) + 4f * Mathf.Sin(a * 4f));
                for (int y = 60; y < hh; y++)
                {
                    Color32 c = y > hh - 2 ? C(0xA8EE6A) : (y > hh - 5 ? C(0x7DD04A) : C(0x58B53A));
                    Put(px, W, H, x, y, c);
                }
            }
            // doi truoc (thap hon, dam hon) + duong dat uon luon
            for (int x = 0; x < W; x++)
            {
                float a = x / (float)W * Mathf.PI * 2f;
                int hf = 74 + Mathf.RoundToInt(8f * Mathf.Sin(a * 2f + 3f) + 3f * Mathf.Sin(a * 6f));
                for (int y = 0; y < hf; y++)
                {
                    Color32 c = y > hf - 2 ? C(0xBDF47A) : (y > hf - 6 ? C(0x86D94E) : (y > 14 ? C(0x5FBD3E) : C(0x3F9A34)));
                    if ((Hash(x, y, 4) % 23) == 0 && y < hf - 6) c = C(0x4DAA38);
                    Put(px, W, H, x, y, c);
                }
            }
            // con duong dat: tu goc duoi giua cong len phia nui ben phai
            for (int y = 0; y < 80; y++)
            {
                float t = y / 80f;
                float cxp = 235f + 120f * t * t + 28f * Mathf.Sin(t * 3.2f);
                float half = Mathf.Lerp(62f, 6f, t);
                for (int x = Mathf.RoundToInt(cxp - half); x <= Mathf.RoundToInt(cxp + half); x++)
                {
                    float dd = Mathf.Abs(x - cxp) / half;
                    Color32 c = dd > 0.9f ? C(0x9C7440) : (dd > 0.78f ? C(0xB88C52) : ((Hash(x, y, 6) % 9 == 0) ? C(0xE0BC80) : C(0xCFA466)));
                    Put(px, W, H, x, y, c);
                }
            }

            // ---- 6. Tru bien chi duong go + co dai hoa dai ----
            int[] postX = { 300, 360 };
            int[] postY = { 58, 68 };
            for (int i = 0; i < postX.Length; i++)
            {
                for (int y = postY[i] - 2; y < postY[i] + 14; y++) { Put(px, W, H, postX[i], y, C(0x6B4423)); Put(px, W, H, postX[i] + 1, y, C(0x8A5A30)); }
                for (int k = 0; k < 14; k++)
                {
                    Put(px, W, H, postX[i] - 2 + k, postY[i] + 10 + k / 4, C(0x7B4E2A));
                    Put(px, W, H, postX[i] - 2 + k, postY[i] + 11 + k / 4, C(0xA77440));
                }
            }
            for (int i = 0; i < 70; i++)   // hoa dai
            {
                int fx = Hash(i, 1, 33) % W, fy = 4 + Hash(i, 2, 33) % 66;
                Put(px, W, H, fx, fy, C(i % 3 == 0 ? 0xFFF27A : (i % 3 == 1 ? 0xFFFFFF : 0xFF8FB0)));
            }

            // ---- 7. Vignette nhe cho chu va nhan vat noi bat ----
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float dx = (x - W * 0.5f) / (W * 0.5f), dy = (y - H * 0.5f) / (H * 0.5f);
                    float v = Mathf.Clamp01(Mathf.Pow(dx * dx * 0.5f + dy * dy * 0.5f, 1.5f) * 0.25f);
                    Blend(px, W, H, x, y, C(0x0A1830), v);
                }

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
