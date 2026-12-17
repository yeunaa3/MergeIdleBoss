using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Art DAU TRUONG (pixel, loc Point): icon nut (hai kiem bat cheo + sao) va nen san dau 640x360 goc nhin rong:
    /// san cat tron to duoc chieu sang tu tren, rao go bao quanh, khan dai dong nguoi toi mau, duoc cam tren coc, bang ron do o giua,
    /// co do o 2 goc, bong khan gia cam vu khi o hang truoc, toi dan o mep (vignette).
    /// </summary>
    public static class ArenaArt
    {
        const int BW = 640, BH = 360;
        static Sprite _icon, _bg;

        public static void ClearCache() { _icon = null; _bg = null; }

        static Color32 C(int rgb)
        {
            return new Color32((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255), 255);
        }

        static Color32 Mul(Color32 c, float k)
        {
            return new Color32((byte)Mathf.Clamp(c.r * k, 0, 255), (byte)Mathf.Clamp(c.g * k, 0, 255), (byte)Mathf.Clamp(c.b * k, 0, 255), 255);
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

        static void Rect(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, Color32 c)
        {
            for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) Put(px, w, h, x, y, c);
        }

        static void Ellipse(Color32[] px, int w, int h, float cx, float cy, float rx, float ry, Color32 c)
        {
            for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - ry)); y <= Mathf.Min(h - 1, Mathf.CeilToInt(cy + ry)); y++)
                for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - rx)); x <= Mathf.Min(w - 1, Mathf.CeilToInt(cx + rx)); x++)
                {
                    float dx = (x - cx) / rx, dy = (y - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) px[y * w + x] = c;
                }
        }

        static void Line(Color32[] px, int w, int h, float x0, float y0, float x1, float y1, float thick, Color32 c)
        {
            float len = Mathf.Max(1f, Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)));
            int steps = Mathf.CeilToInt(len * 2f);
            int r = Mathf.CeilToInt(thick);
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float x = Mathf.Lerp(x0, x1, t), y = Mathf.Lerp(y0, y1, t);
                for (int oy = -r; oy <= r; oy++)
                    for (int ox = -r; ox <= r; ox++)
                        if (ox * ox + oy * oy <= thick * thick) Put(px, w, h, Mathf.RoundToInt(x) + ox, Mathf.RoundToInt(y) + oy, c);
            }
        }

        static void Glow(Color32[] px, float cx, float cy, float r, Color32 col, float strength)
        {
            for (int y = Mathf.Max(0, Mathf.FloorToInt(cy - r)); y <= Mathf.Min(BH - 1, Mathf.CeilToInt(cy + r)); y++)
                for (int x = Mathf.Max(0, Mathf.FloorToInt(cx - r)); x <= Mathf.Min(BW - 1, Mathf.CeilToInt(cx + r)); x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / r;
                    if (d >= 1f) continue;
                    Color32 o = px[y * BW + x];
                    px[y * BW + x] = Color32.Lerp(o, col, (1f - d) * (1f - d) * strength);
                }
        }

        static Sprite ToSprite(Color32[] px, int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        // =====================================================================
        // ICON NUT DAU TRUONG (32x32): hai kiem bat cheo + ngoi sao vang tren dinh
        // =====================================================================
        static void Blade(Color32[] px, int w, int h, float tipX, float tipY, float baseX, float baseY)
        {
            Color32 ink = C(0x18141E);
            float dx = baseX - tipX, dy = baseY - tipY;
            float len = Mathf.Sqrt(dx * dx + dy * dy);
            float nx = dx / len, ny = dy / len;
            float gx = tipX + dx * 0.68f, gy = tipY + dy * 0.68f;
            Line(px, w, h, tipX, tipY, gx, gy, 2.4f, ink);
            Line(px, w, h, tipX, tipY, gx, gy, 1.4f, C(0xD6DEEA));
            Line(px, w, h, tipX + nx * 2f, tipY + ny * 2f, gx, gy, 0.5f, C(0xFFFFFF));
            float qx = -ny, qy = nx;
            Line(px, w, h, gx - qx * 5f, gy - qy * 5f, gx + qx * 5f, gy + qy * 5f, 1.8f, ink);
            Line(px, w, h, gx - qx * 4.5f, gy - qy * 4.5f, gx + qx * 4.5f, gy + qy * 4.5f, 0.9f, C(0xF5B928));
            Line(px, w, h, gx, gy, baseX, baseY, 1.9f, ink);
            Line(px, w, h, gx, gy, baseX, baseY, 1.0f, C(0x8A5A30));
            Ellipse(px, w, h, baseX, baseY, 2.6f, 2.6f, ink);
            Ellipse(px, w, h, baseX, baseY, 1.6f, 1.6f, C(0xF5B928));
        }

        static void Star(Color32[] px, int w, int h, float cx, float cy, float r, Color32 fill, Color32 ink)
        {
            for (int pass = 0; pass < 2; pass++)
            {
                float rr = pass == 0 ? r + 1.2f : r;
                Color32 col = pass == 0 ? ink : fill;
                for (int y = Mathf.FloorToInt(cy - rr); y <= Mathf.CeilToInt(cy + rr); y++)
                    for (int x = Mathf.FloorToInt(cx - rr); x <= Mathf.CeilToInt(cx + rr); x++)
                    {
                        float dx = x - cx, dy = y - cy;
                        float ang = Mathf.Atan2(dy, dx);
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float k = Mathf.Abs(Mathf.Cos(ang * 2.5f - Mathf.PI * 1.25f));
                        float edge = rr * (0.42f + 0.58f * Mathf.Pow(k, 1.6f));
                        if (d <= edge) Put(px, w, h, x, y, col);
                    }
            }
        }

        public static Sprite Icon()
        {
            if (_icon != null) return _icon;
            const int S = 32;
            var px = new Color32[S * S];
            Blade(px, S, S, 4f, 24f, 24f, 4f);
            Blade(px, S, S, 28f, 24f, 8f, 4f);
            Star(px, S, S, 16f, 26f, 4.6f, C(0xFFD43B), C(0x18141E));
            _icon = ToSprite(px, S, S);
            return _icon;
        }

        // =====================================================================
        // NEN SAN DAU 640x360 (goc nhin rong, toi am, duoc sang)
        // =====================================================================
        const float Cx = 320f, Cy = 112f;           // tam san
        const float OuterRx = 360f, OuterRy = 124f;  // mep ngoai rao go
        const float InnerRx = 338f, InnerRy = 108f;  // mep trong rao go = mep san

        static float EllipseVal(int x, int y, float rx, float ry)
        {
            float dx = (x - Cx) / rx, dy = (y - Cy) / ry;
            return dx * dx + dy * dy;
        }

        static void Torch(Color32[] px, int x, int baseY, int poleTop)
        {
            Rect(px, BW, BH, x - 1, baseY, x + 1, poleTop, C(0x3A2412));
            Rect(px, BW, BH, x - 1, baseY, x - 1, poleTop, C(0x5A3A1E));
            Rect(px, BW, BH, x - 3, poleTop, x + 3, poleTop + 3, C(0x2A1A0E));
            Ellipse(px, BW, BH, x, poleTop + 11, 5f, 8f, C(0xE8590C));
            Ellipse(px, BW, BH, x, poleTop + 12, 3.4f, 5.8f, C(0xFFA94D));
            Ellipse(px, BW, BH, x, poleTop + 12, 1.8f, 3.4f, C(0xFFE066));
        }

        static void Banner(Color32[] px, int x, int top, int w, int len, Color32 main, Color32 trim)
        {
            Rect(px, BW, BH, x - w, top - len, x + w, top, main);
            Rect(px, BW, BH, x - w, top - len, x + w, top - len + 2, trim);
            Rect(px, BW, BH, x - w, top - 2, x + w, top, trim);
            for (int i = 0; i < w; i++) Rect(px, BW, BH, x - w + i, top - len - 1 - i / 2, x + w - i, top - len - 1 - i / 2, main);
            // huy hieu: sung + vong vang
            float cy = top - len * 0.5f;
            Ellipse(px, BW, BH, x, cy, w * 0.28f, w * 0.28f, trim);
            Line(px, BW, BH, x - w * 0.7f, cy + w * 0.5f, x - w * 0.25f, cy - w * 0.1f, 1.2f, trim);
            Line(px, BW, BH, x + w * 0.7f, cy + w * 0.5f, x + w * 0.25f, cy - w * 0.1f, 1.2f, trim);
            Line(px, BW, BH, x - w * 0.4f, cy - w * 0.4f, x + w * 0.4f, cy - w * 0.4f, 1.0f, trim);
        }

        public static Sprite Backdrop()
        {
            if (_bg != null) return _bg;
            var px = new Color32[BW * BH];
            Color32 black = C(0x0E0806);
            for (int i = 0; i < px.Length; i++) px[i] = black;

            // 1. Tuong da toi phia tren (gach mo) + vom
            for (int y = 232; y < BH; y++)
                for (int x = 0; x < BW; x++)
                {
                    int row = y / 10;
                    int bx = (x + (row & 1) * 10) / 20;
                    bool mortar = (y % 10 == 0) || ((x + (row & 1) * 10) % 20 == 0);
                    Color32 c = ((Hash(bx, row, 4) & 3) == 0) ? C(0x2A1E1A) : C(0x34261F);
                    px[y * BW + x] = mortar ? C(0x1C1411) : c;
                }
            for (int ax = 40; ax < BW; ax += 80)
            {
                Ellipse(px, BW, BH, ax, 300f, 22f, 30f, C(0x120B0A));
                Rect(px, BW, BH, ax - 22, 232, ax + 22, 300, C(0x120B0A));
            }

            // 2. Khan dai: cac hang nguoi xem toi mau (nhieu tang bac thang)
            Color32[] shirts = { C(0x5A2A2A), C(0x2A4560), C(0x6B5420), C(0x2F5A38), C(0x4C3566), C(0x6B3E1C), C(0x555555), C(0x3B2D5A) };
            Color32[] skins = { C(0x9C7456), C(0x85603F), C(0x6E4A2E), C(0x8C6A4A) };
            for (int row = 0; row < 12; row++)
            {
                int y = 168 + row * 11;
                float lit = 1f - row * 0.04f;
                for (int x = -4 + ((row & 1) * 5); x < BW + 6; x += 10)
                {
                    int hsh = Hash(x, row, 21);
                    int hx = x + (hsh & 3) - 1;
                    // chi ve ben ngoai rao go
                    if (EllipseVal(hx, y, OuterRx + 6f, OuterRy + 6f) <= 1f && y < 150) continue;
                    if (y < Cy + 40 && EllipseVal(hx, y, OuterRx + 4f, OuterRy + 4f) <= 1f) continue;
                    Color32 shirt = Mul(shirts[hsh % shirts.Length], lit);
                    Color32 skin = Mul(skins[(hsh >> 6) % skins.Length], lit);
                    Rect(px, BW, BH, hx - 3, y, hx + 3, y + 6, shirt);
                    Ellipse(px, BW, BH, hx, y + 9, 3.2f, 3.2f, skin);
                    Rect(px, BW, BH, hx - 3, y + 10, hx + 3, y + 12, Mul(C(0x2A1A10), lit));
                    if (((hsh >> 12) & 7) == 0) Line(px, BW, BH, hx + 4, y + 5, hx + 6, y + 15, 0.8f, Mul(C(0xB8B0A8), lit)); // gio vu khi
                }
            }

            // 3. Rao go bao quanh san (nua tren cua elip)
            for (int y = 60; y < 252; y++)
                for (int x = 0; x < BW; x++)
                {
                    float eo = EllipseVal(x, y, OuterRx, OuterRy);
                    float ei = EllipseVal(x, y, InnerRx, InnerRy);
                    if (eo > 1f || ei <= 1f || y < Cy - 6) continue;
                    int plank = (x / 7);
                    float rel = Mathf.InverseLerp(1f, 0.82f, ei < 1f ? 1f : ei);
                    Color32 c = ((Hash(plank, 3, 8) & 3) == 0) ? C(0x6B4022) : C(0x7E4E2A);
                    // ria tren sang hon, chan toi hon
                    float depth = Mathf.InverseLerp(InnerRy * InnerRy, OuterRy * OuterRy, ei * InnerRy * InnerRy) ;
                    if (eo > 0.90f) c = C(0xA06A3A);
                    else if (ei < 1.06f) c = C(0x4A2C16);
                    if (x % 7 == 0) c = Mul(c, 0.7f);
                    px[y * BW + x] = c;
                }

            // 4. San cat (ben trong elip + moi thu o duoi tam)
            for (int y = 0; y < BH; y++)
                for (int x = 0; x < BW; x++)
                {
                    float ei = EllipseVal(x, y, InnerRx, InnerRy);
                    bool floor = ei <= 1f || y < Cy - 6;
                    if (!floor) continue;
                    float dx = (x - Cx) / 360f, dy = (y - (Cy - 12f)) / 175f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float bright = Mathf.Clamp(1.05f - 0.65f * Mathf.Pow(d, 1.5f), 0.22f, 1.05f);
                    int hsh = Hash(x, y, 33);
                    float n = ((hsh & 15) - 7) * 0.007f;
                    Color base1 = new Color(0.84f, 0.58f, 0.32f);
                    Color c = new Color(Mathf.Clamp01(base1.r * bright + n), Mathf.Clamp01(base1.g * bright + n), Mathf.Clamp01(base1.b * bright + n), 1f);
                    if ((hsh & 127) == 0) c = new Color(c.r * 0.7f, c.g * 0.7f, c.b * 0.7f, 1f);       // hat toi
                    if ((hsh & 511) == 3) c = new Color(Mathf.Min(1f, c.r + 0.15f), Mathf.Min(1f, c.g + 0.15f), Mathf.Min(1f, c.b + 0.12f), 1f); // soi sang
                    px[y * BW + x] = c;
                }
            // vet chan / vet cao tren cat
            for (int k = 0; k < 90; k++)
            {
                int sx = 30 + Hash(k, 1, 51) % 580, sy = 14 + Hash(k, 2, 51) % 150;
                if (EllipseVal(sx, sy, InnerRx - 10, InnerRy - 8) > 1f && sy > Cy - 6) continue;
                Line(px, BW, BH, sx, sy, sx + 6 + (Hash(k, 3, 51) & 7), sy + ((Hash(k, 4, 51) & 3) - 1), 0.5f, C(0x8C5E34));
            }
            // vong tron mo giua san
            for (int y = 0; y < BH; y++)
                for (int x = 0; x < BW; x++)
                {
                    float e = EllipseVal(x, y, 200f, 62f * 1.0f);
                    float e2 = EllipseVal(x, y + 10, 200f, 62f);
                    if (Mathf.Abs(Mathf.Sqrt(e2) - 1f) * 62f < 1.2f && y < Cy + 60)
                        px[y * BW + x] = Color32.Lerp(px[y * BW + x], C(0x8A5A30), 0.7f);
                }
            // 2 vach xuat phat
            Ellipse(px, BW, BH, 130f, 96f, 34f, 9f, Color32.Lerp(C(0xB88650), C(0x3F66F0), 0.55f));
            Ellipse(px, BW, BH, 130f, 96f, 27f, 6.5f, C(0xC8935A));
            Ellipse(px, BW, BH, 510f, 96f, 34f, 9f, Color32.Lerp(C(0xB88650), C(0xE03131), 0.55f));
            Ellipse(px, BW, BH, 510f, 96f, 27f, 6.5f, C(0xC8935A));

            // 5. Bang ron do o giua tuong (nhu anh mau) + co do 2 goc
            Banner(px, 320, 296, 34, 62, C(0x9E1F1F), C(0xE9B63C));
            Banner(px, 22, 358, 16, 70, C(0x8A1A1A), C(0xE9B63C));
            Banner(px, 618, 358, 16, 70, C(0x8A1A1A), C(0xE9B63C));
            Banner(px, 120, 330, 12, 44, C(0x1F3F7A), C(0xE9B63C));
            Banner(px, 520, 330, 12, 44, C(0x1F3F7A), C(0xE9B63C));

            // 6. Duoc cam tren coc (cao hon khan gia) + quang sang
            int[] torchX = { 72, 170, 466, 568, 250, 392 };
            for (int i = 0; i < torchX.Length; i++)
            {
                // coc duoc dung tren mep ngoai cua rao go
                float rel = (torchX[i] - Cx) / OuterRx;
                int baseY = Mathf.RoundToInt(Cy + OuterRy * Mathf.Sqrt(Mathf.Max(0f, 1f - rel * rel))) - 4;
                int top = baseY + 58;
                Torch(px, torchX[i], baseY, top);
                Glow(px, torchX[i], top + 12, 46f, C(0xFF9A3C), 0.45f);
            }

            // 7. Chum sang chieu xuong tu tren cao (2 goc) + anh sang tam san
            for (int y = 60; y < BH; y++)
                for (int x = 0; x < BW; x++)
                {
                    for (int s = 0; s < 2; s++)
                    {
                        float srcX = s == 0 ? 60f : 580f;
                        float t = (BH - y) / 300f;                 // 0 o tren cung
                        float cxl = srcX + (s == 0 ? 1f : -1f) * t * 240f;
                        float wdt = 18f + t * 60f;
                        float dd = Mathf.Abs(x - cxl) / wdt;
                        if (dd >= 1f) continue;
                        float a = (1f - dd) * 0.20f * (1f - t * 0.55f);
                        px[y * BW + x] = Color32.Lerp(px[y * BW + x], C(0xFFE0A8), a);
                    }
                }
            Glow(px, Cx, 110f, 240f, C(0xFFC678), 0.26f);

            // 8. Khan gia hang truoc (bong den) cam vu khi o mep duoi
            for (int x = 6; x < BW; x += 26)
            {
                int hsh = Hash(x, 9, 61);
                int hx = x + (hsh & 7);
                int top = 18 + (hsh >> 3) % 22;
                Color32 sil = C(0x0A0605);
                Rect(px, BW, BH, hx - 9, 0, hx + 9, top - 8, sil);
                Ellipse(px, BW, BH, hx, top, 8f, 9f, sil);
                if (((hsh >> 9) & 3) != 0)
                {
                    float ax = hx + (((hsh >> 12) & 1) == 0 ? -11 : 11);
                    Line(px, BW, BH, hx + (ax > hx ? 6 : -6), top - 8, ax, top + 22, 1.6f, sil);
                    if (((hsh >> 14) & 1) == 0) Line(px, BW, BH, ax, top + 22, ax + (ax > hx ? 4 : -4), top + 44, 1.0f, sil);
                }
            }

            // 9. Toi dan o mep (vignette)
            for (int y = 0; y < BH; y++)
                for (int x = 0; x < BW; x++)
                {
                    float dx = (x - 320f) / 340f, dy = (y - 150f) / 230f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float k = Mathf.Clamp01((d - 0.62f) / 0.55f);
                    if (k <= 0f) continue;
                    px[y * BW + x] = Mul(px[y * BW + x], 1f - 0.5f * k * k);
                }

            _bg = ToSprite(px, BW, BH);
            return _bg;
        }
    }
}
