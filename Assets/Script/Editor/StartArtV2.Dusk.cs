using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>Nen MAN START ban hoang hon: bau troi tim - cam ruc, mat troi khong lo, nui lua phun khoi, lau dai tren doi sang den, duong dat dan vao thanh.</summary>
    public static partial class StartArtV2
    {
        static float Ridge(float x, float seed, float baseH, float amp)
        {
            float a = x / W * Mathf.PI * 2f;
            return baseH + amp * (0.55f * Mathf.Sin(a * 2f + seed) + 0.28f * Mathf.Sin(a * 5f + seed * 2.1f) + 0.12f * Mathf.Sin(a * 11f + seed * 3.3f));
        }

        static void Star(Color32[] px, int x, int y, float a)
        {
            Blend(px, W, H, x, y, C(0xFFFFFF), a);
            if (a > 0.7f)
            {
                Blend(px, W, H, x - 1, y, C(0xFFE8FF), 0.4f); Blend(px, W, H, x + 1, y, C(0xFFE8FF), 0.4f);
                Blend(px, W, H, x, y - 1, C(0xFFE8FF), 0.4f); Blend(px, W, H, x, y + 1, C(0xFFE8FF), 0.4f);
            }
        }

        static void DuskCloud(Color32[] px, float cx, float cy, float s, Color32 body, Color32 under, Color32 rim)
        {
            float[,] puffs = { { 0f, 0f, 24f, 7f }, { -20f, -1f, 14f, 6f }, { 22f, 0f, 15f, 6f }, { -4f, 4f, 15f, 6f }, { 12f, 3f, 11f, 5f } };
            for (int pass = 0; pass < 3; pass++)
            {
                Color32 col = pass == 0 ? under : (pass == 1 ? body : rim);
                float dy = pass == 0 ? -2.5f : (pass == 1 ? 0f : 1.6f);
                float sh = pass == 2 ? 0.72f : 1f;
                for (int i = 0; i < puffs.GetLength(0); i++)
                    FillEllipse(px, W, H, cx + puffs[i, 0] * s, cy + (puffs[i, 1] + dy) * s, puffs[i, 2] * s * sh, puffs[i, 3] * s * sh, col);
            }
        }

        static void Pine(Color32[] px, int cx, int by, int h, Color32 dark, Color32 light)
        {
            for (int y = 0; y < h; y++)
            {
                float t = y / (float)h;
                int hw = Mathf.RoundToInt((1f - t) * (h * 0.30f)) + ((y % 7) < 3 ? 2 : 0);
                for (int x = -hw; x <= hw; x++) Put(px, W, H, cx + x, by + y, x < -hw / 3 ? light : dark);
            }
            for (int y = -4; y < 3; y++) { Put(px, W, H, cx, by + y, dark); Put(px, W, H, cx + 1, by + y, dark); }
        }

        static void Torch(Color32[] px, int cx, int by)
        {
            for (int y = 0; y < 9; y++) { Put(px, W, H, cx, by + y, C(0x3A2418)); Put(px, W, H, cx + 1, by + y, C(0x5A3A24)); }
            FillEllipse(px, W, H, cx + 0.5f, by + 11f, 2.6f, 3.6f, C(0xFF7A2A));
            FillEllipse(px, W, H, cx + 0.5f, by + 11f, 1.6f, 2.4f, C(0xFFD060));
            GlowAt(px, cx + 0.5f, by + 11f, 16f, C(0xFF9A3A), 0.32f);
        }

        static void Castle(Color32[] px, int cx, int by, float sc, bool lit)
        {
            Color32 wall = C(0x2A1838), wallL = C(0x4A2C5E), roof = C(0x1B0F28), win = lit ? C(0xFFD060) : C(0x6A4A7A);
            int W0 = Mathf.RoundToInt(70 * sc);
            int wallH = Mathf.RoundToInt(26 * sc);
            for (int y = 0; y < wallH; y++)
                for (int x = -W0 / 2; x <= W0 / 2; x++) Put(px, W, H, cx + x, by + y, (x < -W0 / 2 + 3) ? wallL : wall);
            for (int x = -W0 / 2; x <= W0 / 2; x += 6)
                for (int y = 0; y < 4; y++)
                    for (int k = 0; k < 4; k++) Put(px, W, H, cx + x + k, by + wallH + y, wall);
            int[] tx = { -Mathf.RoundToInt(28 * sc), 0, Mathf.RoundToInt(28 * sc) };
            int[] th = { Mathf.RoundToInt(44 * sc), Mathf.RoundToInt(66 * sc), Mathf.RoundToInt(44 * sc) };
            int[] tw = { Mathf.RoundToInt(7 * sc), Mathf.RoundToInt(10 * sc), Mathf.RoundToInt(7 * sc) };
            for (int i = 0; i < 3; i++)
            {
                for (int y = 0; y < th[i]; y++)
                    for (int x = -tw[i]; x <= tw[i]; x++) Put(px, W, H, cx + tx[i] + x, by + y, x < -tw[i] + 2 ? wallL : wall);
                int rh = Mathf.RoundToInt(tw[i] * 2.4f);
                for (int y = 0; y < rh; y++)
                {
                    int hw = Mathf.RoundToInt((tw[i] + 2) * (1f - y / (float)rh));
                    for (int x = -hw; x <= hw; x++) Put(px, W, H, cx + tx[i] + x, by + th[i] + y, roof);
                }
                int fy = by + th[i] + rh;
                for (int y = 0; y < 8; y++) Put(px, W, H, cx + tx[i], fy + y, C(0x1B0F28));
                for (int k = 0; k < 7; k++)
                {
                    Put(px, W, H, cx + tx[i] + 1 + k, fy + 7 - k / 3, C(0xE0482A));
                    Put(px, W, H, cx + tx[i] + 1 + k, fy + 6 - k / 3, C(0xFF8A4A));
                }
                for (int w = 0; w < 2; w++)
                {
                    int wy = by + th[i] / 2 + w * 9;
                    Put(px, W, H, cx + tx[i], wy, win); Put(px, W, H, cx + tx[i], wy + 1, win); Put(px, W, H, cx + tx[i] + 1, wy, win);
                }
            }
            int gateH = Mathf.RoundToInt(13 * sc), gateW = Mathf.RoundToInt(5 * sc);
            for (int y = 0; y < gateH; y++)
                for (int x = -gateW; x <= gateW; x++) Put(px, W, H, cx + x, by + y, C(0xFFB84A));
            GlowAt(px, cx, by + 7, 26f * sc, C(0xFFB84A), 0.22f);
        }

        static void PaintDuskScene(Color32[] px)
        {
            // Tranh DOC 270x600 (9:20): vung an toan 9:16 nam giua (y 60..540); dau/cuoi tranh bi cat bot tren may 18:9 / 20:9
            // ---- 1. Bau troi hoang hon (dither) ----
            Color c0 = C(0x120C3A), c1 = C(0x3E1C7A), c2 = C(0x9A3A8A), c3 = C(0xF0606A), c4 = C(0xFFA84A), c5 = C(0xFFE49A);
            for (int y = 0; y < H; y++)
            {
                float t = y / (float)(H - 1);
                Color col;
                if (t < 0.42f) col = Color.Lerp(c5, c4, t / 0.42f);
                else if (t < 0.58f) col = Color.Lerp(c4, c3, (t - 0.42f) / 0.16f);
                else if (t < 0.78f) col = Color.Lerp(c3, c2, (t - 0.58f) / 0.20f);
                else col = Color.Lerp(c2, c1, Mathf.Clamp01((t - 0.78f) / 0.14f));
                if (t > 0.9f) col = Color.Lerp(c1, c0, (t - 0.9f) / 0.1f);
                for (int x = 0; x < W; x++)
                {
                    float d = (Bayer[x & 1, y & 1] - 0.4f) * 0.035f;
                    px[y * W + x] = new Color(Mathf.Clamp01(col.r + d), Mathf.Clamp01(col.g + d), Mathf.Clamp01(col.b + d), 1f);
                }
            }
            for (int i = 0; i < 80; i++)
            {
                int sx = Hash(i, 3, 71) % W, sy = 330 + Hash(i, 5, 71) % 270;
                float a = 0.35f + 0.65f * ((Hash(i, 7, 71) % 100) / 100f);
                Star(px, sx, sy, a * Mathf.Clamp01((sy - 326) / 60f));
            }

            // ---- 2. Mat troi khong lo + tia sang ----
            float sunX = 188f, sunY = 262f;
            GlowAt(px, sunX, sunY, 170f, C(0xFFB05A), 0.50f);
            GlowAt(px, sunX, sunY, 90f, C(0xFFE49A), 0.55f);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float dx = x - sunX, dy = y - sunY;
                    float ang = Mathf.Atan2(dy, dx);
                    float ray = Mathf.Pow(Mathf.Abs(Mathf.Sin(ang * 7f + 0.4f)), 10f);
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);
                    if (dist > 36f && dist < 420f && dy > -10f) Blend(px, W, H, x, y, C(0xFFE0A0), ray * 0.20f * (1f - dist / 420f));
                }
            FillEllipse(px, W, H, sunX, sunY, 37f, 37f, C(0xFFF2C0));
            FillEllipse(px, W, H, sunX, sunY, 33f, 33f, C(0xFFD76A));
            FillEllipse(px, W, H, sunX - 5f, sunY + 5f, 26f, 26f, C(0xFFE88E));

            // ---- 3. May hoang hon ----
            DuskCloud(px, 205f, 520f, 1.1f, C(0xB84A8A), C(0x7A2C70), C(0xFFA0A0));
            DuskCloud(px, 70f, 560f, 1.0f, C(0x9A3C8A), C(0x5A2470), C(0xF08090));
            DuskCloud(px, 215f, 405f, 1.0f, C(0xC85A8A), C(0x8A3478), C(0xFFB090));
            DuskCloud(px, 40f, 345f, 0.9f, C(0xF0707A), C(0xB04A7A), C(0xFFD090));
            DuskCloud(px, 140f, 320f, 0.7f, C(0xFF8A6A), C(0xC85A7A), C(0xFFE0A0));
            DuskCloud(px, 235f, 300f, 0.6f, C(0xFF8A6A), C(0xC85A7A), C(0xFFE0A0));

            // ---- 4. Dao bay + thanh nho ----
            FillEllipse(px, W, H, 70f, 455f, 26f, 7f, C(0x2A1838));
            for (int y = 0; y < 8; y++) for (int x = -24 + y; x <= 24 - y; x++) Put(px, W, H, 70 + x, 447 - y, C(0x2A1838));
            for (int x = -26; x <= 26; x++) Put(px, W, H, 70 + x, 461, C(0x4A8A3A));
            Castle(px, 70, 462, 0.45f, true);

            // ---- 5. Nui xa tim + nui lua phun khoi ----
            for (int x = 0; x < W; x++)
            {
                int h1 = Mathf.RoundToInt(Ridge(x, 0.7f, 262f, 26f));
                for (int y = 150; y < h1; y++) Put(px, W, H, x, y, y > h1 - 3 ? C(0xB8509A) : C(0x7A3A8A));
                int h2 = Mathf.RoundToInt(Ridge(x, 2.3f, 236f, 20f));
                for (int y = 130; y < h2; y++) Put(px, W, H, x, y, y > h2 - 2 ? C(0x7A3A86) : C(0x4E2A6E));
            }
            int vx = 222, vTop = 330;
            for (int y = 150; y < vTop; y++)
            {
                float t = (y - 150) / (float)(vTop - 150);
                int hw = Mathf.RoundToInt(Mathf.Lerp(58f, 11f, Mathf.Pow(t, 0.85f)));
                for (int x = -hw; x <= hw; x++)
                {
                    Color32 c = x < -hw * 0.3f ? C(0x6A3A66) : (x > hw * 0.45f ? C(0x2A1634) : C(0x4A2650));
                    if (Mathf.Abs(x) >= hw - 1) c = C(0x1E1028);
                    Put(px, W, H, vx + x, y, c);
                }
            }
            for (int x = -11; x <= 11; x++) { Put(px, W, H, vx + x, vTop, C(0xFFD060)); Put(px, W, H, vx + x, vTop + 1, C(0xFF7A2A)); }
            GlowAt(px, vx, vTop + 4, 34f, C(0xFF7A2A), 0.55f);
            foreach (int off in new[] { -7, 1, 8 })
                for (int y = vTop - 1; y > 210 + Mathf.Abs(off) * 3; y--)
                    Put(px, W, H, vx + off + Mathf.RoundToInt(Mathf.Sin(y * 0.3f + off) * 1.5f), y, (y % 5 == 0) ? C(0xFFD060) : C(0xFF6A22));
            for (int k = 0; k < 11; k++)
            {
                float cy = vTop + 12f + k * 9f, cxk = vx - 8f - k * 3.6f + Mathf.Sin(k) * 4f, rr = 6f + k * 2.0f;
                for (int y = Mathf.FloorToInt(cy - rr); y <= Mathf.CeilToInt(cy + rr); y++)
                    for (int x = Mathf.FloorToInt(cxk - rr); x <= Mathf.CeilToInt(cxk + rr); x++)
                        if ((x - cxk) * (x - cxk) + (y - cy) * (y - cy) <= rr * rr) Blend(px, W, H, x, y, C(0x3A2040), 0.78f - k * 0.06f);
            }
            for (int y = 130; y < 230; y++) for (int x = 0; x < W; x++) Blend(px, W, H, x, y, C(0xFF9A6A), 0.20f * (1f - (y - 130) / 100f));

            // ---- 6. Doi toi trung + THANH LON ----
            for (int x = 0; x < W; x++)
            {
                int hh = Mathf.RoundToInt(Ridge(x, 4.1f, 190f, 14f));
                for (int y = 80; y < hh; y++) Put(px, W, H, x, y, y > hh - 2 ? C(0x5A6A8A) : (y > hh - 6 ? C(0x2E3A66) : C(0x1E2650)));
            }
            Castle(px, 92, 186, 1.25f, true);
            for (int i = 0; i < 4; i++) Pine(px, 18 + i * 14 + Hash(i, 1, 9) % 6, 182 - Hash(i, 2, 9) % 10, 30 + Hash(i, 3, 9) % 14, C(0x14183A), C(0x232C5A));
            for (int i = 0; i < 5; i++) Pine(px, 160 + i * 20, 178 - Hash(i, 4, 9) % 8, 26 + Hash(i, 5, 9) % 14, C(0x14183A), C(0x232C5A));

            // ---- 7. Doi truoc toi + duong sang dan vao thanh ----
            for (int x = 0; x < W; x++)
            {
                int hf = Mathf.RoundToInt(Ridge(x, 1.9f, 168f, 12f));
                for (int y = 0; y < hf; y++)
                {
                    Color32 c = y > hf - 2 ? C(0x7AC85A) : (y > hf - 6 ? C(0x3E8A4A) : (y > 22 ? C(0x24603E) : C(0x153A34)));
                    if ((Hash(x, y, 4) % 19) == 0 && y < hf - 6) c = C(0x2C7448);
                    Put(px, W, H, x, y, c);
                }
            }
            for (int y = 0; y < 176; y++)
            {
                float t = y / 176f;
                float cxp = 150f - 64f * t * t + 26f * Mathf.Sin(t * 3.2f);
                float half = Mathf.Lerp(86f, 5f, Mathf.Pow(t, 0.9f));
                for (int x = Mathf.RoundToInt(cxp - half); x <= Mathf.RoundToInt(cxp + half); x++)
                {
                    float dd = Mathf.Abs(x - cxp) / half;
                    Color32 c = dd > 0.9f ? C(0x6A4A30) : (dd > 0.78f ? C(0xA8783E) : ((Hash(x, y, 6) % 9 == 0) ? C(0xFFD890) : C(0xE8B068)));
                    Put(px, W, H, x, y, c);
                }
            }
            Torch(px, 40, 140); Torch(px, 226, 132);
            for (int i = 0; i < 90; i++)
            {
                int fx = Hash(i, 1, 33) % W, fy = 30 + Hash(i, 2, 33) % 480;
                Color col = i % 4 == 0 ? C(0xFFF2A0) : (i % 4 == 1 ? C(0xFFB05A) : (i % 4 == 2 ? C(0xFF7A3A) : C(0xFFFFFF)));
                Blend(px, W, H, fx, fy, col, 0.9f);
                if (i % 5 == 0) { Blend(px, W, H, fx + 1, fy, col, 0.5f); Blend(px, W, H, fx, fy + 1, col, 0.5f); }
            }

            // ---- 8. Cay thong khung 2 ben + vignette ----
            for (int i = 0; i < 4; i++)
            {
                Pine(px, 6 + i * 12 + Hash(i, 6, 9) % 5, 6 + Hash(i, 7, 9) % 14, 70 + Hash(i, 8, 9) % 40, C(0x0C0E24), C(0x181C42));
                Pine(px, W - 8 - i * 12 - Hash(i, 9, 9) % 5, 6 + Hash(i, 10, 9) % 14, 70 + Hash(i, 11, 9) % 40, C(0x0C0E24), C(0x181C42));
            }
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float dx = (x - W * 0.5f) / (W * 0.5f), dy = (y - H * 0.5f) / (H * 0.5f);
                    float v = Mathf.Clamp01(Mathf.Pow(dx * dx * 0.5f + dy * dy * 0.5f, 1.5f) * 0.38f);
                    Blend(px, W, H, x, y, C(0x0A0620), v);
                }
        }
    }
}
