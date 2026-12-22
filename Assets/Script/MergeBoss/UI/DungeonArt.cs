using UnityEngine;

namespace MergeBoss.UI
{
    /// <summary>Ve san dau HAM NGUC bang code (pixel-art 360x314, cache), dung chay-luc-choi nen khong can dung Editor.</summary>
    public static class DungeonArt
    {
        const int W = 360, H = 314;
        static Sprite _bg, _icon;

        public static Sprite Backdrop()
        {
            if (_bg != null) return _bg;
            var px = new Color32[W * H];
            DrawWall(px);
            DrawFloor(px);
            Cracks(px);
            Moss(px);
            CellWindow(px, 62, 200);
            CellWindow(px, 298, 200);
            DrawDoor(px, 180, 118);
            SkullPillar(px, 20);
            SkullPillar(px, 340);
            WallSkull(px, 118, 236);
            WallSkull(px, 242, 236);
            WallSkull(px, 180, 288);
            Torch(px, 104, 150);
            Torch(px, 256, 150);
            Torch(px, 40, 128);
            Torch(px, 320, 128);
            Chain(px, 18, 314, 200);
            Chain(px, 340, 314, 230);
            Chain(px, 70, 314, 260);
            Chain(px, 292, 314, 250);
            Chain(px, 150, 314, 280);
            Chain(px, 210, 314, 270);
            Cobweb(px, 0, 314, 1);
            Cobweb(px, 359, 314, -1);
            Blood(px);
            Bones(px);
            Rubble(px);
            Fog(px);
            Vignette(px);

            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply(false, true);
            _bg = Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), 100f);
            _bg.name = "DungeonBg";
            return _bg;
        }

        static int Hash(int x, int y, int seed)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + seed * 144665;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h ^ (h >> 16)) & 0x7fffffff;
            }
        }

        static Color32 Rgb(int r, int g, int b) { return new Color32((byte)r, (byte)g, (byte)b, 255); }

        static void Put(Color32[] px, int x, int y, Color32 c)
        {
            if (x < 0 || y < 0 || x >= W || y >= H) return;
            px[y * W + x] = c;
        }

        static Color32 Get(Color32[] px, int x, int y) { return px[y * W + x]; }

        static Color32 Shade(Color32 c, float k)
        {
            return new Color32((byte)Mathf.Clamp(c.r * k, 0f, 255f), (byte)Mathf.Clamp(c.g * k, 0f, 255f), (byte)Mathf.Clamp(c.b * k, 0f, 255f), 255);
        }

        static void Glow(Color32[] px, float cx, float cy, float r, Color32 col, float strength)
        {
            int x0 = Mathf.Max(0, (int)(cx - r)), x1 = Mathf.Min(W - 1, (int)(cx + r));
            int y0 = Mathf.Max(0, (int)(cy - r)), y1 = Mathf.Min(H - 1, (int)(cy + r));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / r;
                    if (d >= 1f) continue;
                    float a = (1f - d) * (1f - d) * strength;
                    Color32 o = Get(px, x, y);
                    px[y * W + x] = new Color32(
                        (byte)Mathf.Min(255f, o.r + col.r * a),
                        (byte)Mathf.Min(255f, o.g + col.g * a),
                        (byte)Mathf.Min(255f, o.b + col.b * a), 255);
                }
        }

        const int FloorTop = 128;   // y (tu duoi len) cua mep tren san

        static void DrawWall(Color32[] px)
        {
            // Tuong gach xam xanh toi
            for (int y = FloorTop; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int row = y / 14;
                    int off = (row % 2) * 12;
                    int bx = (x + off) / 24;
                    bool mortarH = y % 14 == 0;
                    bool mortarV = (x + off) % 24 == 0;
                    int n = Hash(bx, row, 7) % 100;
                    float k = 0.80f + n / 100f * 0.35f;
                    Color32 c = Rgb(46, 44, 60);
                    c = Shade(c, k);
                    if (mortarH || mortarV) c = Rgb(26, 24, 34);
                    else if (y % 14 == 13 || (x + off) % 24 == 1) c = Shade(c, 1.18f);   // mep sang
                    else if (Hash(x, y, 3) % 23 == 0) c = Shade(c, 0.82f);
                    Put(px, x, y, c);
                }
        }

        static void DrawFloor(Color32[] px)
        {
            // San da: cac phien da chay ve phia truoc
            for (int y = 0; y < FloorTop; y++)
                for (int x = 0; x < W; x++)
                {
                    float depth = 1f - y / (float)FloorTop;           // 1 = xa, 0 = gan
                    int tileH = 10 + (int)((1f - depth) * 14f);
                    int row = (y + 100) / tileH;
                    int tileW = 26 + (int)((1f - depth) * 22f);
                    int off = (row % 2) * (tileW / 2);
                    int col = (x + off) / tileW;
                    bool edgeH = (y + 100) % tileH == 0;
                    bool edgeV = (x + off) % tileW == 0;
                    int n = Hash(col, row, 11) % 100;
                    float k = 0.70f + n / 100f * 0.30f;
                    Color32 c = Shade(Rgb(66, 58, 68), k * (0.72f + 0.2f * (1f - depth)));
                    if (edgeH || edgeV) c = Rgb(30, 26, 34);
                    else if (Hash(x, y, 5) % 31 == 0) c = Shade(c, 0.8f);
                    Put(px, x, y, c);
                }
            // Vet mau do nhat va vong tron "dau truong" duoi chan
            for (int a = 0; a < 720; a++)
            {
                float t = a / 720f * Mathf.PI * 2f;
                int x = 180 + (int)(Mathf.Cos(t) * 150f);
                int y = 56 + (int)(Mathf.Sin(t) * 40f);
                Put(px, x, y, Rgb(120, 44, 44));
                Put(px, x, y + 1, Rgb(96, 34, 36));
            }
        }

        static void DrawDoor(Color32[] px, int cx, int baseY)
        {
            // Cong vom lon o giua tuong, ben trong toi + anh do
            int halfW = 40, archTop = baseY + 98;
            for (int y = baseY - 6; y <= archTop + halfW / 2 + 4; y++)
                for (int x = cx - halfW - 8; x <= cx + halfW + 8; x++)
                {
                    float dx = x - cx;
                    float limit;
                    int arcStart = archTop - halfW;
                    if (y <= arcStart) limit = halfW;
                    else
                    {
                        float dy = y - arcStart;
                        limit = dy > halfW ? -1f : Mathf.Sqrt(Mathf.Max(0f, halfW * halfW - dy * dy));
                    }
                    float ax = Mathf.Abs(dx);
                    if (limit >= 0f && ax <= limit)
                    {
                        float depth = 1f - ax / (float)halfW;
                        Put(px, x, y, Rgb((int)(10 + 10 * depth), 6, (int)(12 + 6 * depth)));
                    }
                    else if (limit >= 0f && ax <= limit + 8f)
                    {
                        int n = Hash(x / 4, y / 4, 19) % 100;
                        Put(px, x, y, Shade(Rgb(96, 92, 108), 0.8f + n / 250f));
                    }
                    else if (limit < 0f && y <= arcStart + halfW + 7 && ax <= halfW + 8)
                    {
                        int n = Hash(x / 4, y / 4, 19) % 100;
                        float dy2 = y - arcStart;
                        if (Mathf.Sqrt(dx * dx + dy2 * dy2) <= halfW + 8f) Put(px, x, y, Shade(Rgb(96, 92, 108), 0.8f + n / 250f));
                    }
                }
            // Song sat cong
            for (int bx = -30; bx <= 30; bx += 10)
                for (int y = baseY - 4; y < baseY + 92; y++)
                {
                    float c0 = Mathf.Abs(bx) / 40f;
                    if (y > baseY + 40 + (int)(Mathf.Sqrt(Mathf.Max(0f, 1f - c0 * c0)) * 50f)) break;
                    Put(px, cx + bx, y, Rgb(52, 50, 60));
                    Put(px, cx + bx + 1, y, Rgb(86, 84, 98));
                }
            Glow(px, cx, baseY + 30, 70f, Rgb(200, 40, 30), 0.35f);
        }

        static void Torch(Color32[] px, int x, int y)
        {
            for (int yy = y - 30; yy < y + 4; yy++)
            {
                Put(px, x, yy, Rgb(70, 44, 26));
                Put(px, x + 1, yy, Rgb(110, 72, 40));
                Put(px, x - 1, yy, Rgb(46, 30, 20));
            }
            for (int xx = -5; xx <= 6; xx++) Put(px, x + xx, y + 4, Rgb(92, 90, 100));
            Glow(px, x, y + 14, 62f, Rgb(255, 150, 50), 0.55f);
            // Lua
            for (int yy = 0; yy < 16; yy++)
            {
                int w = Mathf.Max(0, 5 - yy / 3);
                for (int xx = -w; xx <= w; xx++)
                {
                    Color32 c = yy < 5 ? Rgb(255, 235, 140) : (yy < 10 ? Rgb(255, 160, 50) : Rgb(220, 70, 30));
                    Put(px, x + xx, y + 5 + yy, c);
                }
            }
        }

        static void Chain(Color32[] px, int x, int top, int length)
        {
            for (int i = 0; i < length; i++)
            {
                int y = top - 1 - i;
                bool link = (i / 4) % 2 == 0;
                Put(px, x, y, link ? Rgb(120, 120, 134) : Rgb(60, 60, 72));
                Put(px, x + (link ? 1 : -1), y, Rgb(80, 80, 94));
            }
        }

        static void Rubble(Color32[] px)
        {
            for (int k = 0; k < 40; k++)
            {
                int x = 6 + Hash(k, 1, 31) % (W - 12);
                int y = 4 + Hash(k, 2, 31) % 24;
                int s = 2 + Hash(k, 3, 31) % 5;
                for (int yy = 0; yy < s; yy++)
                    for (int xx = 0; xx < s + 1; xx++)
                        Put(px, x + xx, y + yy, yy == s - 1 ? Rgb(120, 112, 124) : Rgb(66, 60, 72));
            }
        }

        static void Disc(Color32[] px, float cx, float cy, float rx, float ry, Color32 c)
        {
            for (int y = (int)(cy - ry) - 1; y <= (int)(cy + ry) + 1; y++)
                for (int x = (int)(cx - rx) - 1; x <= (int)(cx + rx) + 1; x++)
                {
                    float dx = (x - cx) / rx, dy = (y - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) Put(px, x, y, c);
                }
        }

        static void Skull(Color32[] px, int cx, int cy, float s)
        {
            Color32 bone = Rgb(208, 200, 180), shade = Rgb(140, 132, 120), dark = Rgb(14, 8, 12);
            Disc(px, cx, cy + 3 * s, 8 * s, 7 * s, shade);
            Disc(px, cx, cy + 3.5f * s, 7 * s, 6 * s, bone);
            Disc(px, cx, cy - 3 * s, 5 * s, 3.5f * s, bone);
            Disc(px, cx - 3 * s, cy + 3 * s, 2.2f * s, 2.4f * s, dark);
            Disc(px, cx + 3 * s, cy + 3 * s, 2.2f * s, 2.4f * s, dark);
            Glow(px, cx - 3 * s, cy + 3 * s, 8f * s, Rgb(255, 40, 30), 0.22f);
            Glow(px, cx + 3 * s, cy + 3 * s, 8f * s, Rgb(255, 40, 30), 0.22f);
            Put(px, cx, cy, dark); Put(px, cx - 1, cy + 1, dark); Put(px, cx + 1, cy + 1, dark);
            for (int t = -3; t <= 3; t += 2) for (int y = 0; y < (int)(3 * s); y++) Put(px, cx + (int)(t * s * 0.9f), cy - 5 - y, dark);
        }

        static void WallSkull(Color32[] px, int cx, int cy)
        {
            Disc(px, cx, cy, 14, 13, Rgb(26, 24, 34));
            Skull(px, cx, cy, 1.1f);
        }

        static void SkullPillar(Color32[] px, int cx)
        {
            for (int y = 0; y < H; y++)
                for (int x = cx - 14; x <= cx + 14; x++)
                {
                    float edge = Mathf.Abs(x - cx) / 14f;
                    float k = 0.55f + 0.5f * (1f - edge);
                    int n = Hash(x / 3, y / 6, 41) % 100;
                    Put(px, x, y, Shade(Rgb(60, 56, 72), k * (0.85f + n / 400f)));
                }
            for (int y = 20; y < H; y += 46) { Skull(px, cx, y + 24, 1.0f); }
            for (int y = 0; y < H; y += 46) for (int x = cx - 15; x <= cx + 15; x++) { Put(px, x, y, Rgb(22, 20, 28)); Put(px, x, y + 1, Rgb(96, 92, 108)); }
        }

        static void CellWindow(Color32[] px, int cx, int cy)
        {
            for (int y = cy - 26; y <= cy + 26; y++)
                for (int x = cx - 18; x <= cx + 18; x++)
                {
                    bool arch = y > cy + 8 && Mathf.Pow((x - cx) / 18f, 2f) + Mathf.Pow((y - cy - 8) / 18f, 2f) > 1f;
                    if (!arch) Put(px, x, y, Rgb(6, 4, 10));
                }
            for (int y = cy - 26; y <= cy + 26; y++) for (int x = cx - 20; x <= cx + 20; x++)
            {
                float dx = (x - cx) / 18f, dy = (y - cy - 8) / 18f;
                bool inside = (y <= cy + 8 && Mathf.Abs(x - cx) <= 18) || dx * dx + dy * dy <= 1f;
                bool rim = !inside && ((y <= cy + 8 && Mathf.Abs(x - cx) <= 21) || dx * dx + dy * dy <= 1.3f) && y >= cy - 28;
                if (rim) Put(px, x, y, Rgb(88, 84, 100));
            }
            // Mat do phat sang trong toi
            Disc(px, cx - 5, cy + 2, 2.2f, 1.6f, Rgb(255, 60, 40));
            Disc(px, cx + 5, cy + 2, 2.2f, 1.6f, Rgb(255, 60, 40));
            Glow(px, cx - 5, cy + 2, 9f, Rgb(255, 40, 30), 0.5f);
            Glow(px, cx + 5, cy + 2, 9f, Rgb(255, 40, 30), 0.5f);
            for (int bx = -12; bx <= 12; bx += 6)
                for (int y = cy - 26; y <= cy + 22; y++)
                {
                    if (Mathf.Abs(bx) > 16) continue;
                    Put(px, cx + bx, y, Rgb(40, 40, 50)); Put(px, cx + bx + 1, y, Rgb(110, 110, 124));
                }
        }

        static void Cracks(Color32[] px)
        {
            for (int k = 0; k < 14; k++)
            {
                float x = 10 + Hash(k, 0, 51) % (W - 20), y = 6 + Hash(k, 1, 51) % (FloorTop - 10);
                if (k < 5) y = FloorTop + 10 + Hash(k, 2, 51) % 120;
                float ang = Hash(k, 3, 51) % 628 / 100f;
                for (int i = 0; i < 26; i++)
                {
                    Put(px, (int)x, (int)y, Rgb(14, 10, 16));
                    ang += (Hash(k, i, 52) % 100 - 50) / 120f;
                    x += Mathf.Cos(ang) * 1.4f; y += Mathf.Sin(ang) * 0.9f;
                }
            }
        }

        static void Moss(Color32[] px)
        {
            for (int k = 0; k < 90; k++)
            {
                int x = Hash(k, 5, 61) % W, y = FloorTop + Hash(k, 6, 61) % 60;
                int len = 3 + Hash(k, 7, 61) % 12;
                for (int i = 0; i < len; i++) Put(px, x + i % 3, y - i, Rgb(34 + i * 2, 62 + i * 3, 36));
            }
        }

        static void Cobweb(Color32[] px, int x0, int y0, int dir)
        {
            Color32 c = Rgb(150, 150, 164);
            for (int r = 18; r <= 54; r += 12)
                for (int a = 0; a < 90; a++)
                {
                    float t = a / 90f * Mathf.PI / 2f;
                    Put(px, x0 + dir * (int)(Mathf.Cos(t) * r), y0 - (int)(Mathf.Sin(t) * r) - (r > 18 ? (int)(Mathf.Sin(t * 2f) * 3f) : 0), c);
                }
            for (int s = 0; s < 5; s++)
            {
                float t = s / 4f * Mathf.PI / 2f;
                for (int r = 0; r < 56; r++) Put(px, x0 + dir * (int)(Mathf.Cos(t) * r), y0 - (int)(Mathf.Sin(t) * r), c);
            }
        }

        static void Blood(Color32[] px)
        {
            for (int k = 0; k < 7; k++)
            {
                float cx = 30 + Hash(k, 8, 71) % (W - 60), cy = 8 + Hash(k, 9, 71) % (FloorTop - 20);
                float r = 5 + Hash(k, 10, 71) % 12;
                Disc(px, cx, cy, r * 1.6f, r * 0.55f, Rgb(92, 14, 20));
                Disc(px, cx - 1, cy + 1, r * 1.2f, r * 0.4f, Rgb(128, 22, 28));
            }
            for (int k = 0; k < 5; k++)
            {
                int x = 40 + Hash(k, 11, 72) % (W - 80), y = FloorTop + 4 + Hash(k, 12, 72) % 90;
                for (int i = 0; i < 12 + Hash(k, 13, 72) % 22; i++) Put(px, x, y - i, Rgb(98, 16, 22));
            }
        }

        static void Bones(Color32[] px)
        {
            Color32 b = Rgb(190, 182, 164), d = Rgb(100, 94, 86);
            for (int k = 0; k < 9; k++)
            {
                int x = 14 + Hash(k, 14, 81) % (W - 28), y = 6 + Hash(k, 15, 81) % 40;
                int len = 8 + Hash(k, 16, 81) % 9;
                bool up = Hash(k, 17, 81) % 2 == 0;
                for (int i = 0; i < len; i++) { Put(px, x + i, y + (up ? i / 4 : -i / 4), b); Put(px, x + i, y + (up ? i / 4 : -i / 4) - 1, d); }
                Disc(px, x, y, 2f, 2f, b); Disc(px, x + len, y + (up ? len / 4 : -len / 4), 2f, 2f, b);
            }
            Skull(px, 46, 30, 0.9f);
            Skull(px, 318, 22, 0.8f);
        }

        static void Fog(Color32[] px)
        {
            for (int y = 0; y < FloorTop + 30; y++)
                for (int x = 0; x < W; x++)
                {
                    float band = 1f - Mathf.Abs(y - 70f) / 100f;
                    if (band <= 0f) continue;
                    float n = (Hash(x / 6, y / 3, 91) % 100) / 100f;
                    float a = band * band * (0.10f + 0.12f * n);
                    Color32 o = Get(px, x, y);
                    px[y * W + x] = new Color32((byte)(o.r + (88 - o.r) * a), (byte)(o.g + (60 - o.g) * a), (byte)(o.b + (110 - o.b) * a), 255);
                }
        }

        public static Sprite Icon()
        {
            if (_icon != null) return _icon;
            const int S = 32;
            var px = new Color32[S * S];
            Color32 stone = Rgb(120, 116, 136), stoneDk = Rgb(60, 56, 76), ink = Rgb(18, 14, 24);
            for (int y = 0; y < 30; y++)
                for (int x = 3; x < 29; x++)
                {
                    float dx = (x - 15.5f) / 12.5f;
                    bool inArch = y < 18 || dx * dx + ((y - 18) / 12f) * ((y - 18) / 12f) <= 1f;
                    if (!inArch) continue;
                    bool edge = x == 3 || x == 28 || y == 0;
                    px[y * S + x] = edge ? ink : (((x + y / 3) % 7 == 0) ? stoneDk : stone);
                }
            for (int y = 1; y < 24; y++)
                for (int x = 8; x < 24; x++)
                {
                    float dx = (x - 15.5f) / 7.5f;
                    bool inArch = y < 15 || dx * dx + ((y - 15) / 8f) * ((y - 15) / 8f) <= 1f;
                    if (inArch) px[y * S + x] = Rgb(28, 8, 14);
                }
            for (int y = 1; y < 22; y++) for (int x = 11; x < 21; x += 3) px[y * S + x] = Rgb(150, 150, 166);
            for (int x = 10; x < 22; x++) { px[6 * S + x] = Rgb(255, 150, 40); px[7 * S + x] = Rgb(255, 80, 30); }
            // So nho tren dinh cong
            for (int y = 24; y < 29; y++) for (int x = 13; x < 19; x++) px[y * S + x] = Rgb(236, 230, 210);
            px[26 * S + 14] = ink; px[26 * S + 17] = ink;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply(false, true);
            _icon = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), 32f);
            _icon.name = "DungeonIcon";
            return _icon;
        }

        static void Vignette(Color32[] px)
        {
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float dx = (x - W * 0.5f) / (W * 0.5f);
                    float dy = (y - H * 0.5f) / (H * 0.5f);
                    float d = Mathf.Clamp01(dx * dx * 0.6f + dy * dy * 0.5f - 0.25f);
                    float k = 1f - d * 0.82f;
                    px[y * W + x] = Shade(px[y * W + x], k);
                }
        }
    }
}
