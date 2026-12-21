using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Art DAU TRUONG (pixel, loc Point): icon nut (hai kiem bat cheo + sao) va nen san dau 360x314 cho man DOC:
    /// san cat oval co vong ky hieu + dau chan, hang rao da, khan dai nhieu tang dong nguoi mau sac, tuong gach co cong vom
    /// o giua phia tren, bang ron treo, duoc tren tuong, toi dan o mep (vignette).
    /// </summary>
    public static class ArenaArt
    {
        const int BW = 360, BH = 314;
        static Sprite _icon, _bg, _trophy, _quest;

        public static void ClearCache() { _icon = null; _bg = null; _trophy = null; _quest = null; }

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
        // ICON CUP VANG (24x24): diem xep hang
        // =====================================================================
        public static Sprite IconTrophy()
        {
            if (_trophy != null) return _trophy;
            string[] rows =
            {
                "........................",
                ".....kkkkkkkkkkkkkk.....",
                ".....kyygggggggggdk.....",
                "..kkkkyygggggggggdkkkk..",
                "..kggkyygggyyggggdkggk..",
                "..k.kkyygggyyggggdkk.k..",
                "..k.kkyygggyyggggdkk.k..",
                "..kgkkyygggggggggdkkgk..",
                "..kkkkyygggggggggdkkkk..",
                ".....kyygggggggggdk.....",
                "......kyggggggggdk......",
                ".......kyggggggdk.......",
                "..........kggk..........",
                "..........kggk..........",
                "..........kdgk..........",
                ".......kkkkkkkkkk.......",
                ".......kyggggggdk.......",
                "......kkkkkkkkkkkk......",
                "......kddddddddddk......",
                "......kkkkkkkkkkkk......",
                "........................",
                "........................",
                "........................",
                "........................",
            };
            const int S = 24;
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
            {
                string row = rows[S - 1 - y].PadRight(S, '.');
                for (int x = 0; x < S; x++)
                {
                    switch (row[x])
                    {
                        case 'k': px[y * S + x] = C(0x24170A); break;
                        case 'g': px[y * S + x] = C(0xF5B928); break;
                        case 'y': px[y * S + x] = C(0xFFF3BF); break;
                        case 'd': px[y * S + x] = C(0xB37400); break;
                    }
                }
            }
            _trophy = ToSprite(px, S, S);
            return _trophy;
        }

        // =====================================================================
        // ICON NHIEM VU (24x24): cuon giay da cam, vien nau, cac dong tick xanh la
        // =====================================================================
        public static Sprite IconQuest()
        {
            if (_quest != null) return _quest;
            string[] rows =
            {
                "........................",
                "...kkkkkkkkkkkkkkkkkk...",
                "..kccccccccccccccccrrk..",
                "..kkkkkkkkkkkkkkkkkkkk..",
                "....kcccccccccccccsk....",
                "....kcddcgggggggccsk....",
                "....kcddcgggggccccsk....",
                "....kcccccccccccccsk....",
                "....kcddcgggggggccsk....",
                "....kcddcgggggccccsk....",
                "....kcccccccccccccsk....",
                "....kcddcgggggggccsk....",
                "....kcddcgggggccccsk....",
                "....kcccccccccccccsk....",
                "....kcddcgggggggccsk....",
                "....kcddcgggggccccsk....",
                "....kcccccccccccccsk....",
                "....kcccccccccccccsk....",
                "..kkkkkkkkkkkkkkkkkkkk..",
                "..kccccccccccccccccrrk..",
                "...kkkkkkkkkkkkkkkkkk...",
                "........................",
                "........................",
                "........................",
            };
            const int S = 24;
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
            {
                string row = rows[S - 1 - y].PadRight(S, '.');
                for (int x = 0; x < S; x++)
                {
                    switch (row[x])
                    {
                        case 'k': px[y * S + x] = C(0x4A2C14); break;
                        case 'c': px[y * S + x] = C(0xFFF1CC); break;
                        case 's': px[y * S + x] = C(0xE0C48A); break;
                        case 'r': px[y * S + x] = C(0xC9A25E); break;
                        case 'g': px[y * S + x] = C(0x3DBE55); break;
                        case 'd': px[y * S + x] = C(0x1E8A38); break;
                    }
                }
            }
            _quest = ToSprite(px, S, S);
            return _quest;
        }

        // =====================================================================
        // NEN SAN DAU 360x314 (doc / gan vuong, goc nhin nang nhe tu tren cao)
        // Hien 3x = 1080x942. Bo cuc (y tinh tu duoi len): san cat oval + vong ky hieu o giua, hang rao da, khan dai
        // nhieu tang (dong nguoi mau sac, co, duoc), tuong gach + cong vom o chinh giua phia tren, bang ron treo.
        // =====================================================================
        const float Cx = 180f, Cy = 104f;     // tam san
        const float Rx = 160f, Ry = 104f;     // ban kinh san (nua tren)
        const float RyLow = 230f;             // nua duoi: bau ra cham hon de san cham day anh
        const int WallY = 262;                // tu day len la tuong gach + cong

        static float Ev(float x, float y)
        {
            float dx = (x - Cx) / Rx;
            float dy = y >= Cy ? (y - Cy) / Ry : (y - Cy) / RyLow;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        static void Torch(Color32[] px, int x, int baseY, int poleTop)
        {
            Rect(px, BW, BH, x - 1, baseY, x + 1, poleTop, C(0x3A2412));
            Rect(px, BW, BH, x - 1, baseY, x - 1, poleTop, C(0x5A3A1E));
            Rect(px, BW, BH, x - 3, poleTop, x + 3, poleTop + 2, C(0x2A1A0E));
            Ellipse(px, BW, BH, x, poleTop + 8, 4f, 6f, C(0xE8590C));
            Ellipse(px, BW, BH, x, poleTop + 9, 2.8f, 4.4f, C(0xFFA94D));
            Ellipse(px, BW, BH, x, poleTop + 9, 1.4f, 2.6f, C(0xFFE066));
        }

        static void Banner(Color32[] px, int x, int top, int w, int len, Color32 main, Color32 trim)
        {
            Rect(px, BW, BH, x - w, top - len, x + w, top, main);
            Rect(px, BW, BH, x - w, top - len, x + w, top - len + 2, trim);
            Rect(px, BW, BH, x - w, top - 2, x + w, top, trim);
            Rect(px, BW, BH, x - w, top - len, x - w, top, Mul(main, 0.7f));
            Rect(px, BW, BH, x + w, top - len, x + w, top, Mul(main, 0.7f));
            for (int i = 0; i < w; i++) Rect(px, BW, BH, x - w + i, top - len - 1 - i / 2, x + w - i, top - len - 1 - i / 2, main);
            float cy = top - len * 0.5f;
            Ellipse(px, BW, BH, x, cy, w * 0.28f, w * 0.28f, trim);
            Line(px, BW, BH, x - w * 0.7f, cy + w * 0.5f, x - w * 0.25f, cy - w * 0.1f, 0.7f, trim);
            Line(px, BW, BH, x + w * 0.7f, cy + w * 0.5f, x + w * 0.25f, cy - w * 0.1f, 0.7f, trim);
            Line(px, BW, BH, x - w * 0.4f, cy - w * 0.4f, x + w * 0.4f, cy - w * 0.4f, 0.6f, trim);
        }

        static void Fan(Color32[] px, int x, int y, Color32 shirt, Color32 skin, Color32 hair, bool armsUp, float lit)
        {
            shirt = Mul(shirt, lit); skin = Mul(skin, lit); hair = Mul(hair, lit);
            Rect(px, BW, BH, x - 3, y, x + 3, y + 4, shirt);
            Rect(px, BW, BH, x - 3, y, x - 3, y + 4, Mul(shirt, 0.8f));
            Rect(px, BW, BH, x - 2, y + 5, x + 2, y + 8, skin);
            Rect(px, BW, BH, x - 2, y + 8, x + 2, y + 9, hair);
            if (armsUp)
            {
                Rect(px, BW, BH, x - 4, y + 4, x - 4, y + 9, skin);
                Rect(px, BW, BH, x + 4, y + 4, x + 4, y + 9, skin);
            }
        }

        public static Sprite Backdrop()
        {
            if (_bg != null) return _bg;
            var px = new Color32[BW * BH];

            // ---- 1. Nen: san cat / rao da / bac khan dai (theo gia tri elip) ----
            for (int y = 0; y < BH; y++)
                for (int x = 0; x < BW; x++)
                {
                    float e = Ev(x, y);
                    int hsh = Hash(x, y, 33);
                    float dx = (x - Cx) / Rx;
                    float th = Mathf.Atan2(y >= Cy ? (y - Cy) / Ry : (y - Cy) / RyLow, dx);
                    if (e > 1.09f)
                    {
                        // bac khan dai: da toi, moi tang co 1 gan sang
                        float tf = (e - 1.09f) / 0.085f;
                        float fr = tf - Mathf.Floor(tf);
                        Color32 c = fr < 0.16f ? C(0x6B574A) : (fr < 0.30f ? C(0x2B1F1A) : C(0x45342B));
                        if ((hsh & 7) == 0) c = Mul(c, 0.88f);
                        px[y * BW + x] = c;
                    }
                    else if (e > 1.0f)
                    {
                        // hang rao da bao san: mat tren sang, mat truoc co khoi da
                        int bid = Mathf.FloorToInt(th * Rx / 15f);
                        if (e > 1.065f) px[y * BW + x] = ((Hash(bid, 1, 2) & 3) == 0) ? C(0xD9C298) : C(0xC9B089);
                        else
                        {
                            Color32 c = ((Hash(bid, 2, 9) & 3) == 0) ? C(0x7C6350) : C(0x8E7560);
                            float seam = th * Rx / 15f - Mathf.Floor(th * Rx / 15f);
                            if (seam < 0.07f) c = C(0x4A382C);
                            if (e > 1.045f) c = Mul(c, 1.12f);
                            px[y * BW + x] = c;
                        }
                    }
                    else
                    {
                        float bright = Mathf.Clamp(1.10f - 0.36f * e * e, 0.66f, 1.10f);
                        if (e > 0.90f) bright *= 0.80f + 2.0f * (1f - e);                    // bong do chan rao
                        if (((int)(e * 17f) & 1) == 0) bright *= 0.975f;                    // vet cao rake dong tam
                        if (y < 34) bright *= 0.78f + 0.22f * (y / 34f);                     // tien canh toi dan
                        float n = ((hsh & 15) - 7) * 0.008f;
                        Color c = new Color(Mathf.Clamp01(0.87f * bright + n), Mathf.Clamp01(0.66f * bright + n), Mathf.Clamp01(0.40f * bright + n), 1f);
                        if ((hsh & 127) == 0) c = c * 0.78f;
                        if ((hsh & 511) == 3) c = new Color(Mathf.Min(1f, c.r + 0.12f), Mathf.Min(1f, c.g + 0.12f), Mathf.Min(1f, c.b + 0.10f), 1f);
                        c.a = 1f;
                        px[y * BW + x] = c;
                    }
                }

            // ---- 2. Dong nguoi tren khan dai (tung tang theo duong cong elip, tang ngoai ve truoc) ----
            Color32[] shirts = { C(0xD9482B), C(0xE8A317), C(0x3FA34D), C(0x8E5BD0), C(0xF2E3C0), C(0xC2410C), C(0xD6336C), C(0xF08C00), C(0x74B816), C(0xB5483A) };
            Color32[] skins = { C(0xE0AC84), C(0xC98A5E), C(0xA8693F), C(0x8C5A38), C(0xF0C8A0) };
            Color32[] hairs = { C(0x2A1A10), C(0x4A2E1A), C(0x8A5A2A), C(0xD9B25A), C(0x1A1414), C(0x9A9A9A) };
            for (int t = 9; t >= 0; t--)
            {
                float E = 1.12f + 0.085f * t;
                float lit = Mathf.Clamp(1.0f - 0.04f * t, 0.62f, 1f);
                float th = -0.5f + (t & 1) * 0.02f;
                int guard = 0;
                while (th < Mathf.PI + 0.5f && guard++ < 2000)
                {
                    float sn = Mathf.Sin(th), cs = Mathf.Cos(th);
                    float rr = sn >= 0f ? Ry : RyLow;
                    float x = Cx + Rx * E * cs, y = Cy + rr * E * sn;
                    float sp = Mathf.Sqrt((Rx * E * sn) * (Rx * E * sn) + (rr * E * cs) * (rr * E * cs));
                    th += 9.3f / Mathf.Max(20f, sp);
                    if (y > WallY - 9 || y < -2 || x < -8 || x > BW + 8) continue;
                    int ix = Mathf.RoundToInt(x), iy = Mathf.RoundToInt(y);
                    int h = Hash(ix, iy, 21 + t);
                    if ((h & 15) == 0) continue;                                           // cho trong
                    int py = iy + (h >> 4) % 2;
                    bool arms = ((h >> 8) & 7) == 0;
                    if (((h >> 11) & 15) == 0)                                              // nguoi cam co
                    {
                        Color32 pole = C(0x3A2412);
                        Rect(px, BW, BH, ix + 4, py + 2, ix + 4, py + 16, pole);
                        Color32 fc = shirts[(h >> 14) % shirts.Length];
                        Rect(px, BW, BH, ix + 5, py + 12, ix + 9, py + 16, fc);
                        Rect(px, BW, BH, ix + 5, py + 12, ix + 9, py + 12, Mul(fc, 0.75f));
                    }
                    Fan(px, ix, py, shirts[h % shirts.Length], skins[(h >> 5) % skins.Length], hairs[(h >> 9) % hairs.Length], arms, lit);
                }
            }

            // ---- 3. Dai bong do duoi tuong (chuan bi cho cornice) ----
            for (int y = WallY - 14; y < WallY; y++)
                for (int x = 0; x < BW; x++)
                {
                    float k = 0.80f + 0.20f * (WallY - 1 - y) / 13f;
                    px[y * BW + x] = Mul(px[y * BW + x], k);
                }

            // ---- 4. Tuong gach phia tren + go cornice ----
            for (int y = WallY; y < BH; y++)
                for (int x = 0; x < BW; x++)
                {
                    int row = y / 8;
                    int off = (row & 1) * 8;
                    int bx = (x + off) / 16;
                    bool mortar = (y % 8 == 0) || ((x + off) % 16 == 0);
                    Color32 c = ((Hash(bx, row, 4) & 3) == 0) ? C(0x6A5646) : C(0x7A6454);
                    if ((Hash(x, y, 6) & 15) == 0) c = Mul(c, 0.92f);
                    if (mortar) c = C(0x3A2E27);
                    float dark = 1f - 0.40f * (y - WallY) / (float)(BH - WallY);
                    px[y * BW + x] = Mul(c, dark);
                }
            Rect(px, BW, BH, 0, WallY, BW - 1, WallY + 1, C(0x8C7458));
            Rect(px, BW, BH, 0, WallY + 2, BW - 1, WallY + 2, C(0xD2B88F));
            Rect(px, BW, BH, 0, WallY - 1, BW - 1, WallY - 1, C(0x1E1511));

            // ---- 5. Cong vom o chinh giua ----
            for (int y = WallY; y < BH; y++)
                for (int x = 140; x <= 220; x++)
                {
                    float dx = x - Cx, dy = y - 282f;
                    float rOuter = 28f, rInner = 22f;
                    bool inOuter, inInner;
                    if (y <= 282) { inOuter = Mathf.Abs(dx) <= rOuter; inInner = Mathf.Abs(dx) <= rInner; }
                    else { float d = Mathf.Sqrt(dx * dx + dy * dy); inOuter = d <= rOuter; inInner = d <= rInner; }
                    if (!inOuter) continue;
                    if (!inInner)
                    {
                        float ang = Mathf.Atan2(dy, dx);
                        Color32 c = (Hash(Mathf.FloorToInt(ang * 7f) + (y <= 282 ? y / 8 : 99), 3, 12) & 1) == 0 ? C(0xB09878) : C(0x9A8264);
                        if (Mathf.Abs(dx) > rOuter - 1.5f) c = Mul(c, 0.8f);
                        px[y * BW + x] = c;
                    }
                    else
                    {
                        float g = 1f - (y - WallY) / 44f;
                        Color32 c = Color32.Lerp(C(0x140C0A), C(0x6A3012), Mathf.Clamp01(g) * 0.55f);
                        if ((x % 6) == 0 || y == 270 || y == 282 || y == 294) c = C(0x4A382C);
                        px[y * BW + x] = c;
                    }
                }
            Rect(px, BW, BH, 176, 304, 184, 307, C(0xD9C298));    // da chu vom
            Glow(px, Cx, 268f, 34f, C(0xFF9A3C), 0.30f);

            // ---- 6. Vong tron / dau vet tren san ----
            const float RingCx = 180f, RingCy = 116f;
            for (int y = 0; y < BH; y++)
                for (int x = 0; x < BW; x++)
                {
                    if (Ev(x, y) > 0.96f) continue;
                    float dx = (x - RingCx) / 120f, dy = (y - RingCy) / 66f;
                    float v = Mathf.Sqrt(dx * dx + dy * dy);
                    if (Mathf.Abs(v - 1f) * 66f < 1.4f)
                        px[y * BW + x] = Color32.Lerp(px[y * BW + x], C(0x8A5A30), 0.6f);
                    float dx2 = (x - RingCx) / 76f, dy2 = (y - RingCy) / 41f;
                    float v2 = Mathf.Sqrt(dx2 * dx2 + dy2 * dy2);
                    int dash = Mathf.FloorToInt(Mathf.Atan2(dy2, dx2) * 14f);
                    if (Mathf.Abs(v2 - 1f) * 41f < 0.9f && (dash & 1) == 0)
                        px[y * BW + x] = Color32.Lerp(px[y * BW + x], C(0x8A5A30), 0.45f);
                }
            // vach xuat phat: ben ban (xanh la) va doi thu (do)
            Ellipse(px, BW, BH, 47f, 112f, 28f, 10f, C(0xB98A55));
            Ellipse(px, BW, BH, 47f, 112f, 24f, 8f, C(0xD2A56E));
            Ellipse(px, BW, BH, 47f, 112f, 24f, 8f, Color32.Lerp(C(0xD2A56E), C(0x3FA34D), 0.30f));
            Ellipse(px, BW, BH, 313f, 112f, 28f, 10f, C(0xB98A55));
            Ellipse(px, BW, BH, 313f, 112f, 24f, 8f, Color32.Lerp(C(0xD2A56E), C(0xD9482B), 0.30f));
            // dau chan
            for (int k = 0; k < 110; k++)
            {
                int fx = 24 + Hash(k, 1, 77) % 312, fy = 10 + Hash(k, 2, 77) % 190;
                if (Ev(fx, fy) > 0.88f) continue;
                int dir = (Hash(k, 3, 77) & 1) == 0 ? 1 : -1;
                Color32 fc = C(0x9C6B3C);
                Rect(px, BW, BH, fx, fy, fx + 1, fy + 2, Color32.Lerp(px[fy * BW + fx], fc, 0.55f));
                Rect(px, BW, BH, fx + dir * 3, fy + 2, fx + dir * 3 + 1, fy + 4, Color32.Lerp(px[fy * BW + fx], fc, 0.55f));
            }
            // vet cao / vet trai dai
            for (int k = 0; k < 70; k++)
            {
                int sx = 30 + Hash(k, 1, 51) % 300, sy = 12 + Hash(k, 2, 51) % 190;
                if (Ev(sx, sy) > 0.84f || Ev(sx + 12, sy) > 0.88f) continue;
                Line(px, BW, BH, sx, sy, sx + 6 + (Hash(k, 3, 51) & 7), sy + ((Hash(k, 4, 51) & 3) - 1), 0.5f, C(0x8C5E34));
            }
            // soi / da nho o tien canh
            for (int k = 0; k < 14; k++)
            {
                int sx = 24 + Hash(k, 5, 91) % 312, sy = 3 + Hash(k, 6, 91) % 22;
                Ellipse(px, BW, BH, sx, sy, 3f, 2f, C(0x6E5238));
                Ellipse(px, BW, BH, sx, sy + 0.6f, 2f, 1f, C(0xA88460));
            }

            // ---- 7. Bang ron + duoc tren tuong ----
            Banner(px, 100, BH - 1, 14, 44, C(0x9E1F1F), C(0xE9B63C));
            Banner(px, 260, BH - 1, 14, 44, C(0x9E1F1F), C(0xE9B63C));
            Banner(px, 132, BH - 1, 8, 36, C(0xE9B63C), C(0x7A1616));
            Banner(px, 228, BH - 1, 8, 36, C(0xE9B63C), C(0x7A1616));
            Banner(px, 40, BH - 1, 10, 38, C(0x5A2E86), C(0xE9B63C));
            Banner(px, 320, BH - 1, 10, 38, C(0x5A2E86), C(0xE9B63C));
            int[] torchX = { 16, 70, 290, 344 };
            for (int i = 0; i < torchX.Length; i++)
            {
                Torch(px, torchX[i], WallY + 4, WallY + 14);
                Glow(px, torchX[i], WallY + 24, 40f, C(0xFF9A3C), 0.42f);
            }

            // ---- 8. Anh sang: tam san sang am, goc tren sang hon nhe ----
            Glow(px, Cx, 125f, 210f, C(0xFFC678), 0.26f);
            Glow(px, Cx, 250f, 90f, C(0xFFD9A0), 0.10f);

            // ---- 9. Toi dan o mep (vignette) ----
            for (int y = 0; y < BH; y++)
                for (int x = 0; x < BW; x++)
                {
                    float dx = (x - 180f) / 215f, dy = (y - 135f) / 215f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float k = Mathf.Clamp01((d - 0.70f) / 0.60f);
                    if (k <= 0f) continue;
                    px[y * BW + x] = Mul(px[y * BW + x], 1f - 0.48f * k * k);
                }

            _bg = ToSprite(px, BW, BH);
            return _bg;
        }
    }
}
