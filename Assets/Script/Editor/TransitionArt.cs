using System.Collections.Generic;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Art bang code cho:
    ///  - CANH CHUYEN MAN "HANH TRINH" TOAN MAN HINH: troi, vat the tren troi (Far), may, doi nui xa, chi tiet
    ///    rieng tung map (Props), hang cay, con duong (cac dai tile ngang cuon vo han) + bang chi duong + hat hieu ung.
    ///  - CANH MO RUONG: tia sang xoay (Rays) va ngoi sao lap lanh (Sparkle).
    /// Cac dai Hills/Props/Trees/Road/Clouds co chieu rong 256 va TILE duoc theo chieu ngang.
    /// Map: 1 Dong Xanh, 2 Thao Nguyen Vang, 3 Thung Lung Bang, 4 Rung Bong Toi, 5 Nui Lua.
    /// </summary>
    public static class TransitionArt
    {
        public const int TileW = 256;
        public const int HillsH = 48;
        public const int TreesH = 48;
        public const int RoadH = 32;
        public const int PropsH = 40;
        public const int CloudsH = 32;
        public const int FarSize = 96;

        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void ClearCache()
        {
            Cache.Clear();
        }

        static Color Hex(int rgb, float a = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);
        }

        static Sprite Make(string key, int w, int h, Color32[] px, FilterMode filter)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = filter;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            Sprite s = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            Cache[key] = s;
            return s;
        }

        /// <summary>
        /// Ha do phan giai xuong 1/2 (o pixel TO gap doi khi phong len cung kich thuoc): dung phong cach pixel "mo mo"
        /// do phan giai thap nhu map va icon cu cua nguoi dung. Lay trung binh mau co trong so alpha va ep alpha 0/1
        /// de khong sinh vien den khi phong to (loi Bilinear truoc day).
        /// </summary>
        public static Sprite Half(Sprite src)
        {
            if (src == null) return null;
            Texture2D t = src.texture;
            int w = t.width / 2, h = t.height / 2;
            if (w < 1 || h < 1) return src;
            string key = "half_" + t.GetInstanceID();
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            Color32[] s = t.GetPixels32();
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    float r = 0f, g = 0f, b = 0f, a = 0f;
                    for (int oy = 0; oy < 2; oy++)
                        for (int ox = 0; ox < 2; ox++)
                        {
                            Color32 c = s[(y * 2 + oy) * t.width + (x * 2 + ox)];
                            float al = c.a / 255f;
                            r += c.r * al; g += c.g * al; b += c.b * al; a += al;
                        }
                    if (a < 2f) { px[y * w + x] = new Color32(0, 0, 0, 0); continue; }   // it hon 1/2 o dac: bo
                    px[y * w + x] = new Color32((byte)(r / a), (byte)(g / a), (byte)(b / a), 255);
                }
            return Make(key, w, h, px, FilterMode.Point);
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

        // Dat 1 diem, x duoc BAO VONG de dai tile duoc theo chieu ngang
        static void P(Color32[] px, int w, int h, int x, int y, Color c)
        {
            if (y < 0 || y >= h) return;
            x = ((x % w) + w) % w;
            px[y * w + x] = c;
        }

        // Dat 1 diem co tron mau (alpha) len tren, bao vong ngang
        static void B(Color32[] px, int w, int h, int x, int y, Color c, bool wrap)
        {
            if (y < 0 || y >= h) return;
            if (wrap) x = ((x % w) + w) % w;
            else if (x < 0 || x >= w) return;
            Color old = px[y * w + x];
            float a = c.a;
            Color res = new Color(
                Mathf.Lerp(old.r, c.r, a), Mathf.Lerp(old.g, c.g, a), Mathf.Lerp(old.b, c.b, a),
                Mathf.Clamp01(old.a + a * (1f - old.a)));
            px[y * w + x] = res;
        }

        static void Rect(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, Color c)
        {
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    P(px, w, h, x, y, c);
        }

        static void Ellipse(Color32[] px, int w, int h, float cx, float cy, float rx, float ry, Color c)
        {
            for (int y = Mathf.FloorToInt(cy - ry); y <= Mathf.CeilToInt(cy + ry); y++)
                for (int x = Mathf.FloorToInt(cx - rx); x <= Mathf.CeilToInt(cx + rx); x++)
                {
                    float dx = (x - cx) / rx, dy = (y - cy) / ry;
                    if (dx * dx + dy * dy <= 1f) P(px, w, h, x, y, c);
                }
        }

        static void Line(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, Color c)
        {
            int dx = Mathf.Abs(x1 - x0), dy = Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;
            while (true)
            {
                P(px, w, h, x0, y0, c);
                if (x0 == x1 && y0 == y1) break;
                int e2 = 2 * err;
                if (e2 > -dy) { err -= dy; x0 += sx; }
                if (e2 < dx) { err += dx; y0 += sy; }
            }
        }

        // Tam giac can (day o y0, dinh o y0+height), co vien muc
        static void Tri(Color32[] px, int w, int h, int cx, int y0, int halfW, int height, Color lt, Color mid, Color dk, Color ink)
        {
            for (int dy = 0; dy < height; dy++)
            {
                int hw = Mathf.RoundToInt(halfW * (1f - dy / (float)height));
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = Mathf.Abs(dx) == hw;
                    Color col = edge ? ink : (dx < -hw / 3 ? lt : (dx > hw / 3 ? dk : mid));
                    P(px, w, h, cx + dx, y0 + dy, col);
                }
            }
        }

        sealed class Theme
        {
            public int SkyTop, SkyBottom;
            public int HillDark, HillLight;
            public int Grass, GrassDark, Road, RoadDark, RoadLight;
            public int Trunk, LeafDark, LeafMid, LeafLight;
            public int Banner;
            public int Glow;
        }

        static Theme GetTheme(int map)
        {
            switch (Mathf.Clamp(map, 1, 5))
            {
                case 2: // Thao nguyen vang
                    return new Theme
                    {
                        SkyTop = 0xF2A65A, SkyBottom = 0xFFE3A1, HillDark = 0xC9A04D, HillLight = 0xE2BE6C,
                        Grass = 0xC8B24C, GrassDark = 0xA2903A, Road = 0xD39A5E, RoadDark = 0xAE7442, RoadLight = 0xE8B97C,
                        Trunk = 0x6B4423, LeafDark = 0x8A7A2E, LeafMid = 0xB8A038, LeafLight = 0xD9C150,
                        Banner = 0xE08A2A, Glow = 0xFFC24A,
                    };
                case 3: // Thung lung bang
                    return new Theme
                    {
                        SkyTop = 0x6FA6D8, SkyBottom = 0xDDEEFF, HillDark = 0xA9C4E2, HillLight = 0xE4F0FC,
                        Grass = 0xEAF3FF, GrassDark = 0xC6DAF0, Road = 0xB6CFEA, RoadDark = 0x8DADD0, RoadLight = 0xDCEBFA,
                        Trunk = 0x5A4636, LeafDark = 0x2E5E52, LeafMid = 0x3F7C6B, LeafLight = 0xF2F8FF,
                        Banner = 0x4A9AE0, Glow = 0x9AE0FF,
                    };
                case 4: // Rung bong toi
                    return new Theme
                    {
                        SkyTop = 0x241638, SkyBottom = 0x5B3F86, HillDark = 0x362552, HillLight = 0x4B3573,
                        Grass = 0x3C5A3A, GrassDark = 0x2A4230, Road = 0x77715A, RoadDark = 0x56513F, RoadLight = 0x938C70,
                        Trunk = 0x2B1F33, LeafDark = 0x2F2050, LeafMid = 0x4A2F7A, LeafLight = 0x6B48A8,
                        Banner = 0x8A4ACB, Glow = 0xC490FF,
                    };
                case 5: // Nui lua
                    return new Theme
                    {
                        SkyTop = 0x3A0F0C, SkyBottom = 0xD0502A, HillDark = 0x5C1E18, HillLight = 0x8A3524,
                        Grass = 0x4A3B3B, GrassDark = 0x332828, Road = 0x6E544B, RoadDark = 0x4A3A34, RoadLight = 0x8B6E62,
                        Trunk = 0x1E1616, LeafDark = 0x2A1E1E, LeafMid = 0x3B2A2A, LeafLight = 0xFF7A2A,
                        Banner = 0xE0482A, Glow = 0xFF8A2A,
                    };
                default: // Dong xanh
                    return new Theme
                    {
                        SkyTop = 0x5BB8F0, SkyBottom = 0xCFF0FF, HillDark = 0x4E9E4A, HillLight = 0x7CCB62,
                        Grass = 0x62C247, GrassDark = 0x3F9A3A, Road = 0xDDB86C, RoadDark = 0xB88F4A, RoadLight = 0xF0D58C,
                        Trunk = 0x6B4423, LeafDark = 0x2E7D32, LeafMid = 0x43A047, LeafLight = 0x7BCB5A,
                        Banner = 0x3FAA4A, Glow = 0xFFE68A,
                    };
            }
        }

        // ---------------- Troi (gradient doc) ----------------
        public static Sprite Sky(int map)
        {
            string key = "trans_sky_" + map;
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            Theme t = GetTheme(map);
            const int W = 4, H = 128;
            var px = new Color32[W * H];
            Color top = Hex(t.SkyTop), bot = Hex(t.SkyBottom);
            for (int y = 0; y < H; y++)
            {
                Color col = Color.Lerp(bot, top, Mathf.Pow(y / (float)(H - 1), 0.85f));
                for (int x = 0; x < W; x++) px[y * W + x] = col;
            }
            return Make(key, W, H, px, FilterMode.Bilinear);
        }

        // ---------------- Doi nui xa (tile ngang) ----------------
        public static Sprite Hills(int map)
        {
            string key = "trans_hills_" + map;
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            Theme t = GetTheme(map);
            int W = TileW, H = HillsH;
            var px = new Color32[W * H];
            Color dark = Hex(t.HillDark), light = Hex(t.HillLight);
            Color ink = Color.Lerp(dark, Color.black, 0.55f);
            float phase = map * 1.7f;
            for (int x = 0; x < W; x++)
            {
                float a = x / (float)W * Mathf.PI * 2f;
                float height = 24f + 9f * Mathf.Sin(a * 2f + phase) + 5f * Mathf.Sin(a * 5f + phase * 2.1f) + 2.5f * Mathf.Sin(a * 11f + phase);
                if (map == 3 || map == 5) height += 6f * Mathf.Abs(Mathf.Sin(a * 3f + phase));
                int top = Mathf.Clamp(Mathf.RoundToInt(height), 6, H - 2);
                for (int y = 0; y < top; y++)
                {
                    float f = y / (float)top;
                    Color col = f > 0.78f ? light : (f > 0.45f ? Color.Lerp(dark, light, 0.35f) : dark);
                    P(px, W, H, x, y, col);
                }
                P(px, W, H, x, top, ink);
                if (map == 5 && (Hash(x, 0, 7) % 23) == 0)
                    P(px, W, H, x, top - 2, Hex(0xFF8A2A));
            }
            return Make(key, W, H, px, FilterMode.Point);
        }

        // ---------------- Hang cay / da (tile ngang) ----------------
        public static Sprite Trees(int map)
        {
            string key = "trans_trees_" + map;
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            Theme t = GetTheme(map);
            int W = TileW, H = TreesH;
            var px = new Color32[W * H];
            Color ink = Hex(0x1B1424);
            int count = 11;
            for (int i = 0; i < count; i++)
            {
                int cx = Mathf.RoundToInt(i * (W / (float)count)) + (Hash(i, 3, map) % 9) - 4;
                int size = 9 + (Hash(i, 5, map) % 6);
                if (map == 3) DrawPine(px, W, H, cx, size, t, ink);
                else if (map == 5) DrawDeadTree(px, W, H, cx, size, t, ink, i);
                else if (map == 4) DrawTwistedTree(px, W, H, cx, size, t, ink);
                else DrawRoundTree(px, W, H, cx, size, t, ink);
            }
            return Make(key, W, H, px, FilterMode.Point);
        }

        static void DrawRoundTree(Color32[] px, int w, int h, int cx, int size, Theme t, Color ink)
        {
            Color trunk = Hex(t.Trunk), dk = Hex(t.LeafDark), mid = Hex(t.LeafMid), lt = Hex(t.LeafLight);
            int trunkH = 8 + size / 3;
            for (int y = 0; y < trunkH; y++)
            {
                P(px, w, h, cx - 1, y, ink);
                P(px, w, h, cx, y, trunk);
                P(px, w, h, cx + 1, y, Color.Lerp(trunk, Color.black, 0.3f));
                P(px, w, h, cx + 2, y, ink);
            }
            float ccy = trunkH + size * 0.55f;
            for (int y = 0; y < h; y++)
                for (int x = cx - size - 1; x <= cx + size + 1; x++)
                {
                    float dx = (x - cx) / (float)size, dy = (y - ccy) / (size * 0.85f);
                    float d2 = dx * dx + dy * dy;
                    if (d2 > 1f) continue;
                    if (d2 > 0.82f) { P(px, w, h, x, y, ink); continue; }
                    float l = -dx * 0.5f + dy * 0.6f;
                    P(px, w, h, x, y, l > 0.32f ? lt : (l < -0.18f ? dk : mid));
                }
        }

        // Cay xoan rung toi: than cong, tan la tim, khong vien tron
        static void DrawTwistedTree(Color32[] px, int w, int h, int cx, int size, Theme t, Color ink)
        {
            Color trunk = Hex(t.Trunk), dk = Hex(t.LeafDark), mid = Hex(t.LeafMid), lt = Hex(t.LeafLight);
            int trunkH = 12 + size / 2;
            for (int y = 0; y < trunkH; y++)
            {
                int off = Mathf.RoundToInt(Mathf.Sin(y * 0.55f + cx) * 2f);
                P(px, w, h, cx + off - 1, y, ink);
                P(px, w, h, cx + off, y, trunk);
                P(px, w, h, cx + off + 1, y, Color.Lerp(trunk, Color.black, 0.3f));
                P(px, w, h, cx + off + 2, y, ink);
            }
            // tan la dang dam may lech
            for (int k = 0; k < 3; k++)
            {
                float ccx = cx + (k - 1) * size * 0.8f;
                float ccy = trunkH + size * 0.4f + (k == 1 ? size * 0.4f : 0f);
                float rx = size * 0.85f, ry = size * 0.55f;
                for (int y = 0; y < h; y++)
                    for (int x = Mathf.FloorToInt(ccx - rx - 1); x <= Mathf.CeilToInt(ccx + rx + 1); x++)
                    {
                        float dx = (x - ccx) / rx, dy = (y - ccy) / ry;
                        float d2 = dx * dx + dy * dy;
                        if (d2 > 1f) continue;
                        if (d2 > 0.8f) { P(px, w, h, x, y, ink); continue; }
                        float l = -dx * 0.5f + dy * 0.6f;
                        P(px, w, h, x, y, l > 0.3f ? lt : (l < -0.2f ? dk : mid));
                    }
            }
        }

        static void DrawPine(Color32[] px, int w, int h, int cx, int size, Theme t, Color ink)
        {
            Color trunk = Hex(t.Trunk), dk = Hex(t.LeafDark), mid = Hex(t.LeafMid), snow = Hex(t.LeafLight);
            for (int y = 0; y < 5; y++)
            {
                P(px, w, h, cx - 1, y, ink);
                P(px, w, h, cx, y, trunk);
                P(px, w, h, cx + 1, y, ink);
            }
            int tiers = 3;
            for (int k = 0; k < tiers; k++)
            {
                int baseY = 4 + k * (size / 2 + 1);
                int half = Mathf.Max(3, size - k * 3);
                int tierH = size / 2 + 3;
                for (int dy = 0; dy < tierH; dy++)
                {
                    int hw = Mathf.RoundToInt(half * (1f - dy / (float)tierH));
                    for (int dx = -hw; dx <= hw; dx++)
                    {
                        bool edge = Mathf.Abs(dx) == hw;
                        Color col = edge ? ink : (dy >= tierH - 3 || dx < -hw / 2 ? snow : (dx > hw / 2 ? dk : mid));
                        P(px, w, h, cx + dx, baseY + dy, col);
                    }
                }
            }
        }

        static void DrawDeadTree(Color32[] px, int w, int h, int cx, int size, Theme t, Color ink, int idx)
        {
            Color trunk = Hex(t.LeafMid), ember = Hex(t.LeafLight);
            if (idx % 3 == 0)
            {
                for (int y = 0; y < size; y++)
                    for (int x = cx - size / 2; x <= cx + size / 2 - y / 3; x++)
                    {
                        bool edge = x == cx - size / 2 || y == size - 1;
                        P(px, w, h, x, y, edge ? ink : (Hash(x, y, 11) % 9 == 0 ? ember : Hex(t.LeafDark)));
                    }
                return;
            }
            int tall = size + 10;
            for (int y = 0; y < tall; y++)
            {
                P(px, w, h, cx - 1, y, ink);
                P(px, w, h, cx, y, trunk);
                P(px, w, h, cx + 1, y, ink);
            }
            for (int k = 0; k < 4; k++)
            {
                int by = 8 + k * 6;
                int dir = (k % 2 == 0) ? -1 : 1;
                for (int s = 1; s <= 5 - k / 2; s++)
                {
                    P(px, w, h, cx + dir * s, by + s, ink);
                    P(px, w, h, cx + dir * s, by + s - 1, trunk);
                }
            }
            P(px, w, h, cx, tall, ember);
        }

        // ---------------- Con duong (tile ngang) ----------------
        public static Sprite Road(int map)
        {
            string key = "trans_road_" + map;
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            Theme t = GetTheme(map);
            int W = TileW, H = RoadH;
            var px = new Color32[W * H];
            Color grass = Hex(t.Grass), grassDk = Hex(t.GrassDark);
            Color road = Hex(t.Road), roadDk = Hex(t.RoadDark), roadLt = Hex(t.RoadLight);
            const int roadBottom = 3, roadTop = 23;
            for (int x = 0; x < W; x++)
            {
                for (int y = 0; y < H; y++)
                {
                    Color col;
                    if (y < roadBottom - 1) col = grassDk;
                    else if (y == roadBottom - 1) col = roadDk;
                    else if (y < roadTop)
                    {
                        int hsh = Hash(x, y, map);
                        col = (hsh % 11 == 0) ? roadLt : ((hsh % 7 == 0) ? roadDk : road);
                        if ((y == 8 || y == 16) && (x / 6) % 2 == 0) col = Color.Lerp(col, roadDk, 0.55f);
                    }
                    else if (y == roadTop) col = roadDk;
                    else col = (Hash(x / 2, y, 3) % 5 == 0) ? grassDk : grass;
                    P(px, W, H, x, y, col);
                }
                if (Hash(x, 1, map + 20) % 13 == 0) { P(px, W, H, x, roadTop + 2, grassDk); P(px, W, H, x, roadTop + 3, grassDk); }
            }
            for (int i = 0; i < 18; i++)
            {
                int x = (i * 14 + Hash(i, 1, map) % 8) % W;
                int y = roadBottom + 2 + Hash(i, 2, map) % 15;
                P(px, W, H, x, y, roadLt);
                P(px, W, H, x + 1, y, roadDk);
            }
            if (map == 5)
            {
                for (int i = 0; i < 9; i++)
                {
                    int x = i * 28 + 5;
                    int y = roadBottom + 4 + (i % 3) * 5;
                    for (int s = 0; s < 6; s++) P(px, W, H, x + s, y + (s % 2), Hex(0xFF7A2A));
                }
            }
            if (map == 3)
            {
                for (int i = 0; i < 16; i++) P(px, W, H, i * 16 + 3, roadTop + 3 + (i % 3), Hex(0xFFFFFF));
            }
            return Make(key, W, H, px, FilterMode.Point);
        }

        // =====================================================================
        // MAY (tile ngang, nen trong suot)
        // =====================================================================
        public static Sprite Clouds(int map)
        {
            string key = "trans_clouds_" + map;
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            int W = TileW, H = CloudsH;
            var px = new Color32[W * H];
            Color lt, mid, dk;
            int n;
            float flat;
            switch (map)
            {
                case 2: lt = Hex(0xFFE2B0); mid = Hex(0xF7BE7A); dk = Hex(0xE79A55); n = 5; flat = 0.28f; break;
                case 3: lt = Hex(0xFFFFFF); mid = Hex(0xE3EEF9); dk = Hex(0xB6CBE4); n = 4; flat = 0.32f; break;
                case 4: lt = Hex(0x7A5FA8); mid = Hex(0x4B3573); dk = Hex(0x2F2150); n = 4; flat = 0.38f; break;
                case 5: lt = Hex(0x6A3A32); mid = Hex(0x3C2420); dk = Hex(0x201412); n = 5; flat = 0.42f; break;
                default: lt = Hex(0xFFFFFF); mid = Hex(0xEAF4FF); dk = Hex(0xBFD8F0); n = 4; flat = 0.5f; break;
            }
            for (int i = 0; i < n; i++)
            {
                int cx = Mathf.RoundToInt(i * (W / (float)n)) + (Hash(i, 9, map) % 14);
                int cy = 10 + (Hash(i, 4, map) % 12);
                float rx = 14f + (Hash(i, 6, map) % 10);
                float ry = rx * flat;
                for (int k = 0; k < 4; k++)
                {
                    float ox = (k - 1.5f) * rx * 0.55f;
                    float rr = ry * (k == 1 || k == 2 ? 1.25f : 0.85f);
                    float rrx = rx * (k == 1 || k == 2 ? 0.55f : 0.42f);
                    float ccy = cy + (k == 1 || k == 2 ? ry * 0.35f : 0f);
                    for (int y = Mathf.FloorToInt(ccy - rr); y <= Mathf.CeilToInt(ccy + rr); y++)
                        for (int x = Mathf.FloorToInt(cx + ox - rrx); x <= Mathf.CeilToInt(cx + ox + rrx); x++)
                        {
                            float dx = (x - (cx + ox)) / rrx, dy = (y - ccy) / rr;
                            if (dx * dx + dy * dy > 1f) continue;
                            float l = dy;
                            P(px, W, H, x, y, l > 0.2f ? lt : (l < -0.35f ? dk : mid));
                        }
                }
            }
            return Make(key, W, H, px, FilterMode.Point);
        }

        // =====================================================================
        // CHI TIET RIENG TUNG MAP (tile ngang, dung chan o y = 0)
        // =====================================================================
        public static Sprite Props(int map)
        {
            string key = "trans_props_" + map;
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            int W = TileW, H = PropsH;
            var px = new Color32[W * H];
            switch (Mathf.Clamp(map, 1, 5))
            {
                case 2: PropsSteppe(px, W, H); break;
                case 3: PropsFrozen(px, W, H); break;
                case 4: PropsShadow(px, W, H); break;
                case 5: PropsVolcano(px, W, H); break;
                default: PropsMeadow(px, W, H); break;
            }
            return Make(key, W, H, px, FilterMode.Point);
        }

        static void PropsMeadow(Color32[] px, int W, int H)
        {
            Color ink = Hex(0x1B1424);
            // --- Coi xay gio (x=34) ---
            int wx = 34;
            for (int y = 0; y < 22; y++)
            {
                int hw = 7 - y / 6;
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = Mathf.Abs(dx) == hw;
                    Color col = edge ? ink : (dx < -hw / 3 ? Hex(0xF2E8CE) : (dx > hw / 3 ? Hex(0xB9AD8E) : Hex(0xDCCFAF)));
                    P(px, W, H, wx + dx, y, col);
                }
            }
            Rect(px, W, H, wx - 1, 0, wx + 1, 5, Hex(0x6B4423));          // cua
            Tri(px, W, H, wx, 22, 8, 8, Hex(0xD9604C), Hex(0xB5483A), Hex(0x8A3228), ink);
            Ellipse(px, W, H, wx, 26, 1.6f, 1.6f, Hex(0x3C2A1A));
            for (int k = 0; k < 4; k++)
            {
                float ang = k * Mathf.PI * 0.5f + Mathf.PI * 0.25f;
                int ex = wx + Mathf.RoundToInt(Mathf.Cos(ang) * 11f);
                int ey = 26 + Mathf.RoundToInt(Mathf.Sin(ang) * 11f);
                Line(px, W, H, wx, 26, ex, ey, Hex(0x8A5A2B));
                Line(px, W, H, wx + (ex - wx) / 3, 26 + (ey - 26) / 3, ex, ey + 1, Hex(0xFFFFFF));
            }
            // --- Hang rao go (x=82..130) ---
            for (int x = 82; x <= 130; x += 8) Rect(px, W, H, x, 0, x + 1, 9, Hex(0x8A5A2B));
            Rect(px, W, H, 82, 3, 131, 3, Hex(0xB07A3E));
            Rect(px, W, H, 82, 7, 131, 7, Hex(0xB07A3E));
            // --- Dan cuu ---
            int[] sheepX = { 150, 168, 232 };
            for (int i = 0; i < sheepX.Length; i++)
            {
                int sx = sheepX[i];
                Ellipse(px, W, H, sx, 5, 5f, 3.6f, Hex(0xFFFFFF));
                Ellipse(px, W, H, sx - 1, 6, 3f, 2f, Hex(0xE8EEF5));
                Ellipse(px, W, H, sx + 5, 5, 2f, 2f, Hex(0x3C3036));
                P(px, W, H, sx - 3, 1, ink); P(px, W, H, sx - 3, 0, ink);
                P(px, W, H, sx + 2, 1, ink); P(px, W, H, sx + 2, 0, ink);
            }
            // --- Song nho + cau da xa (x=186..222) ---
            Rect(px, W, H, 180, 0, 224, 2, Hex(0x4FA3E0));
            for (int x = 180; x <= 224; x += 3) P(px, W, H, x, 1, Hex(0xBFE6FF));
            Rect(px, W, H, 188, 3, 216, 7, Hex(0xBDB6C6));
            Rect(px, W, H, 188, 7, 216, 7, Hex(0xE2DCEA));
            Rect(px, W, H, 188, 3, 188, 7, ink);
            Rect(px, W, H, 216, 3, 216, 7, ink);
            Ellipse(px, W, H, 202, 2, 5f, 3.5f, Hex(0x2F6DA8));
            // --- Leu doanh trai (x=248) ---
            Tri(px, W, H, 248, 0, 9, 15, Hex(0xF4E9C4), Hex(0xE0D0A0), Hex(0xB9A878), ink);
            Tri(px, W, H, 248, 0, 3, 7, Hex(0x3A2A20), Hex(0x2A1C14), Hex(0x1C120C), ink);
            Line(px, W, H, 248, 15, 248, 22, Hex(0x6B4423));
            Rect(px, W, H, 249, 19, 252, 22, Hex(0xD9604C));
            // --- Hoa dai ---
            Color[] fl = { Hex(0xE8453C), Hex(0xFFD54A), Hex(0xFFFFFF), Hex(0xF08ACB) };
            for (int i = 0; i < 22; i++)
            {
                int fx = (i * 11 + Hash(i, 2, 1) % 7);
                if ((fx > 24 && fx < 46) || (fx > 80 && fx < 132) || (fx > 178 && fx < 226)) continue;
                int fy = 1 + Hash(i, 3, 1) % 3;
                P(px, W, H, fx, fy - 1, Hex(0x3F9A3A));
                P(px, W, H, fx, fy, fl[i % fl.Length]);
            }
        }

        static void Cactus(Color32[] px, int W, int H, int cx, int height, bool dead)
        {
            Color ink = Hex(0x1B1424);
            Color lt = dead ? Hex(0x4A3A3A) : Hex(0x72B050);
            Color mid = dead ? Hex(0x2E2424) : Hex(0x4E8A3A);
            Color dk = dead ? Hex(0x1E1616) : Hex(0x35672A);
            for (int y = 0; y < height; y++)
            {
                P(px, W, H, cx - 2, y, ink); P(px, W, H, cx - 1, y, lt); P(px, W, H, cx, y, mid); P(px, W, H, cx + 1, y, dk); P(px, W, H, cx + 2, y, ink);
            }
            P(px, W, H, cx - 1, height, ink); P(px, W, H, cx, height, ink); P(px, W, H, cx + 1, height, ink);
            // 2 canh tay
            int a1 = height / 2 - 1, a2 = height / 2 + 3;
            for (int s = 3; s <= 7; s++) { P(px, W, H, cx - s, a1, mid); P(px, W, H, cx - s, a1 - 1, ink); P(px, W, H, cx - s, a1 + 1, ink); }
            for (int y = a1; y < a1 + 6; y++) { P(px, W, H, cx - 7, y, mid); P(px, W, H, cx - 8, y, ink); P(px, W, H, cx - 6, y, lt); }
            for (int s = 3; s <= 7; s++) { P(px, W, H, cx + s, a2, mid); P(px, W, H, cx + s, a2 - 1, ink); P(px, W, H, cx + s, a2 + 1, ink); }
            for (int y = a2; y < a2 + 6; y++) { P(px, W, H, cx + 7, y, mid); P(px, W, H, cx + 8, y, ink); P(px, W, H, cx + 6, y, dk); }
            if (dead) for (int y = 2; y < height; y += 5) P(px, W, H, cx, y, Hex(0xFF7A2A));
        }

        static void PropsSteppe(Color32[] px, int W, int H)
        {
            Color ink = Hex(0x1B1424);
            Cactus(px, W, H, 26, 26, false);
            Cactus(px, W, H, 212, 17, false);
            // --- Doi da vach phang dinh (mesa) x=70..118 ---
            for (int y = 0; y < 32; y++)
            {
                int l = 72 + y / 9, r = 116 - y / 11;
                for (int x = l; x <= r; x++)
                {
                    bool edge = x == l || x == r || y == 31;
                    Color band = (y / 5) % 2 == 0 ? Hex(0xC66E3A) : Hex(0xA85A2E);
                    Color col = edge ? ink : (x < l + 5 ? Hex(0xE08A4A) : (x > r - 6 ? Color.Lerp(band, Color.black, 0.3f) : band));
                    if (y > 27 && !edge) col = Hex(0xE8B070);
                    P(px, W, H, x, y, col);
                }
            }
            // --- Co kho lan (tumbleweed) ---
            foreach (int tx in new[] { 150, 238 })
            {
                for (int a = 0; a < 24; a++)
                {
                    float ang = a / 24f * Mathf.PI * 2f;
                    P(px, W, H, tx + Mathf.RoundToInt(Mathf.Cos(ang) * 5f), 5 + Mathf.RoundToInt(Mathf.Sin(ang) * 5f), Hex(0x8A6A3A));
                }
                Line(px, W, H, tx - 4, 2, tx + 4, 8, Hex(0xB48A4A));
                Line(px, W, H, tx - 4, 8, tx + 4, 2, Hex(0xB48A4A));
            }
            // --- Leu bo lac (teepee) x=184 ---
            Tri(px, W, H, 184, 0, 10, 24, Hex(0xF0A850), Hex(0xD98A3A), Hex(0xA8602A), ink);
            for (int y = 4; y < 22; y += 6) Rect(px, W, H, 184 - (24 - y) * 10 / 24 + 2, y, 184 + (24 - y) * 10 / 24 - 2, y, Hex(0x8A2E22));
            Tri(px, W, H, 184, 0, 3, 9, Hex(0x3A2A20), Hex(0x2A1C14), Hex(0x1C120C), ink);
            Line(px, W, H, 183, 24, 180, 31, Hex(0x6B4423));
            Line(px, W, H, 185, 24, 188, 31, Hex(0x6B4423));
            // --- Bui kho + soi ---
            foreach (int bx in new[] { 56, 140, 168, 198 })
            {
                for (int k = 0; k < 7; k++) Line(px, W, H, bx, 0, bx - 4 + k * 2, 5 + (k % 3), Hex(0x9A7A3A));
            }
        }

        static void Crystal(Color32[] px, int W, int H, int cx, int height, int halfW, Color lt, Color mid, Color dk, Color ink)
        {
            for (int dy = 0; dy < height; dy++)
            {
                float f = dy / (float)height;
                int hw = Mathf.RoundToInt(halfW * (f < 0.62f ? 1f : (1f - f) / 0.38f));
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = Mathf.Abs(dx) == hw || dy == 0;
                    Color col = edge ? ink : (dx < -hw / 3 ? lt : (dx > hw / 3 ? dk : mid));
                    P(px, W, H, cx + dx, dy, col);
                }
            }
            P(px, W, H, cx - halfW / 2, height / 2, Hex(0xFFFFFF));
            P(px, W, H, cx - halfW / 2, height / 2 + 1, Hex(0xFFFFFF));
        }

        static void PropsFrozen(Color32[] px, int W, int H)
        {
            Color ink = Hex(0x1B1424);
            Color lt = Hex(0xC8F2FF), mid = Hex(0x7AC8F0), dk = Hex(0x3E86C4);
            // --- Cum tinh the bang (x=30, 226) ---
            foreach (int cx in new[] { 30, 226 })
            {
                Crystal(px, W, H, cx, 26, 4, lt, mid, dk, ink);
                Crystal(px, W, H, cx - 8, 17, 3, lt, mid, dk, ink);
                Crystal(px, W, H, cx + 7, 14, 3, lt, mid, dk, ink);
            }
            // --- Nguoi tuyet (x=92) ---
            Color sn = Hex(0xFFFFFF), sd = Hex(0xCFE2F4);
            Ellipse(px, W, H, 92, 7, 8f, 7f, ink); Ellipse(px, W, H, 92, 7, 7f, 6f, sn); Ellipse(px, W, H, 94, 5, 4f, 4f, sd);
            Ellipse(px, W, H, 92, 17, 6f, 5f, ink); Ellipse(px, W, H, 92, 17, 5f, 4f, sn);
            Ellipse(px, W, H, 92, 25, 5f, 4.5f, ink); Ellipse(px, W, H, 92, 25, 4f, 3.5f, sn);
            P(px, W, H, 90, 26, ink); P(px, W, H, 94, 26, ink);
            Rect(px, W, H, 92, 24, 96, 24, Hex(0xFF8A2A));                        // mui ca rot
            Rect(px, W, H, 88, 21, 96, 22, Hex(0xD9453A));                         // khan quang
            Line(px, W, H, 86, 17, 80, 22, Hex(0x6B4423)); Line(px, W, H, 98, 17, 104, 22, Hex(0x6B4423));
            Rect(px, W, H, 89, 29, 95, 31, Hex(0x2A2A3A));                         // non
            // --- Doi tuyet ---
            Ellipse(px, W, H, 140, 2, 18f, 6f, Hex(0xEAF3FF));
            Ellipse(px, W, H, 138, 3, 12f, 4f, Hex(0xFFFFFF));
            Ellipse(px, W, H, 188, 2, 13f, 5f, Hex(0xEAF3FF));
            Ellipse(px, W, H, 186, 3, 9f, 3.5f, Hex(0xFFFFFF));
            // --- Hon da phu tuyet nho ---
            foreach (int rx in new[] { 64, 166 })
            {
                Ellipse(px, W, H, rx, 3, 5f, 4f, ink); Ellipse(px, W, H, rx, 3, 4f, 3f, Hex(0x8A93A8));
                Ellipse(px, W, H, rx, 5, 4f, 2f, Hex(0xFFFFFF));
            }
            // --- Ho bang nho ---
            Ellipse(px, W, H, 118, 1, 10f, 2f, Hex(0x9AD8F5));
        }

        static void GlowMushroom(Color32[] px, int W, int H, int cx, int capR, Color capLt, Color capMid, Color capDk, Color dot)
        {
            Color ink = Hex(0x1B1424);
            int stemH = capR + 2;
            for (int y = 0; y < stemH; y++)
            {
                int hw = 2 + (capR > 9 ? 1 : 0);
                for (int dx = -hw; dx <= hw; dx++)
                    P(px, W, H, cx + dx, y, Mathf.Abs(dx) == hw ? ink : (dx < 0 ? Hex(0xD8CCE8) : Hex(0xA89CC0)));
            }
            float ccy = stemH + capR * 0.15f;
            for (int y = Mathf.FloorToInt(ccy); y <= Mathf.CeilToInt(ccy + capR * 0.8f); y++)
                for (int x = cx - capR - 1; x <= cx + capR + 1; x++)
                {
                    float dx = (x - cx) / (float)capR, dy = (y - ccy) / (capR * 0.8f);
                    float d2 = dx * dx + dy * dy;
                    if (d2 > 1f || y < ccy - 1) continue;
                    if (d2 > 0.8f || y == Mathf.FloorToInt(ccy)) { P(px, W, H, x, y, ink); continue; }
                    float l = -dx * 0.5f + dy * 0.6f;
                    P(px, W, H, x, y, l > 0.3f ? capLt : (l < -0.15f ? capDk : capMid));
                }
            for (int k = 0; k < capR / 2 + 1; k++)
            {
                int dx = Mathf.RoundToInt(Mathf.Cos(k * 2.1f) * capR * 0.55f);
                int dy = Mathf.RoundToInt(ccy + 2 + Mathf.Abs(Mathf.Sin(k * 1.3f)) * capR * 0.45f);
                P(px, W, H, cx + dx, dy, dot);
            }
            // quang sang nhe quanh chan
            for (int dx = -capR; dx <= capR; dx++) B(px, W, H, cx + dx, 0, new Color(dot.r, dot.g, dot.b, 0.45f), true);
        }

        static void PropsShadow(Color32[] px, int W, int H)
        {
            Color ink = Hex(0x1B1424);
            GlowMushroom(px, W, H, 40, 12, Hex(0x9A6AD8), Hex(0x6B3FA0), Hex(0x442878), Hex(0x6FFFE0));
            GlowMushroom(px, W, H, 132, 8, Hex(0x5FD8CC), Hex(0x2FA39A), Hex(0x1C6A66), Hex(0xFFF29A));
            GlowMushroom(px, W, H, 222, 10, Hex(0xC474E0), Hex(0x8A3FB0), Hex(0x5A2878), Hex(0x8AFFC8));
            // --- Mang nhen giua 2 coc go (x=78..108) ---
            Rect(px, W, H, 78, 0, 79, 34, Hex(0x2B1F33));
            Rect(px, W, H, 107, 0, 108, 30, Hex(0x2B1F33));
            Color web = Hex(0xDAD2EE);
            int wcx = 93, wcy = 24;
            for (int k = 0; k < 8; k++)
            {
                float ang = k * Mathf.PI / 4f;
                Line(px, W, H, wcx, wcy, wcx + Mathf.RoundToInt(Mathf.Cos(ang) * 13f), wcy + Mathf.RoundToInt(Mathf.Sin(ang) * 11f), web);
            }
            foreach (float r in new[] { 5f, 9f, 13f })
                for (int k = 0; k < 8; k++)
                {
                    float a0 = k * Mathf.PI / 4f, a1 = (k + 1) * Mathf.PI / 4f;
                    Line(px, W, H, wcx + Mathf.RoundToInt(Mathf.Cos(a0) * r), wcy + Mathf.RoundToInt(Mathf.Sin(a0) * r * 0.85f),
                        wcx + Mathf.RoundToInt(Mathf.Cos(a1) * r), wcy + Mathf.RoundToInt(Mathf.Sin(a1) * r * 0.85f), web);
                }
            Ellipse(px, W, H, wcx + 3, wcy - 4, 2f, 1.6f, Hex(0x15101C));                 // con nhen
            // --- Cay xoan nho (x=172) ---
            for (int y = 0; y < 30; y++)
            {
                int off = Mathf.RoundToInt(Mathf.Sin(y * 0.42f) * 3f);
                P(px, W, H, 172 + off - 1, y, ink); P(px, W, H, 172 + off, y, Hex(0x3A2848)); P(px, W, H, 172 + off + 1, y, Hex(0x241830)); P(px, W, H, 172 + off + 2, y, ink);
            }
            Line(px, W, H, 172, 18, 164, 26, Hex(0x3A2848));
            Line(px, W, H, 174, 22, 182, 30, Hex(0x3A2848));
            Ellipse(px, W, H, 163, 27, 3f, 2f, Hex(0x6B48A8));
            Ellipse(px, W, H, 183, 31, 3f, 2f, Hex(0x6B48A8));
            // --- Bao tu phat sang ---
            for (int i = 0; i < 20; i++)
            {
                int sx = Hash(i, 5, 4) % W, sy = 2 + Hash(i, 6, 4) % 14;
                P(px, W, H, sx, sy, Hex(0xB6FFE4));
            }
        }

        static void PropsVolcano(Color32[] px, int W, int H)
        {
            Color ink = Hex(0x1B1424);
            Color lavaLt = Hex(0xFFD04A), lava = Hex(0xFF7A2A), lavaDk = Hex(0xD0381A);
            // --- Hai dong dung nham (x=48..92, 168..212) ---
            foreach (int lx in new[] { 48, 168 })
            {
                for (int x = lx; x <= lx + 44; x++)
                {
                    int top = 3 + Mathf.RoundToInt(Mathf.Sin((x - lx) * 0.4f) * 1.2f);
                    for (int y = 0; y <= top; y++)
                        P(px, W, H, x, y, y == top ? lavaLt : (y == top - 1 ? lava : lavaDk));
                    B(px, W, H, x, top + 1, new Color(1f, 0.5f, 0.1f, 0.45f), true);
                    B(px, W, H, x, top + 2, new Color(1f, 0.4f, 0.1f, 0.2f), true);
                }
            }
            // --- Da nham thach co khe lua (x=14, 112, 244) ---
            foreach (int rx in new[] { 14, 112, 244 })
            {
                for (int y = 0; y < 13; y++)
                {
                    int hw = Mathf.RoundToInt(8f * Mathf.Sqrt(1f - (y / 13f) * (y / 13f)));
                    for (int dx = -hw; dx <= hw; dx++)
                    {
                        bool edge = Mathf.Abs(dx) == hw || y == 12;
                        Color col = edge ? ink : (dx < -hw / 3 ? Hex(0x5A4646) : (dx > hw / 3 ? Hex(0x2A2020) : Hex(0x3E3030)));
                        P(px, W, H, rx + dx, y, col);
                    }
                }
                Line(px, W, H, rx - 3, 1, rx - 1, 6, lava);
                Line(px, W, H, rx - 1, 6, rx + 3, 9, lavaLt);
                Line(px, W, H, rx + 2, 2, rx + 4, 5, lava);
            }
            // --- Xuong rong chay den (x=136) ---
            Cactus(px, W, H, 136, 22, true);
            // --- Gai hac diem thach (x=150..166) ---
            for (int k = 0; k < 4; k++)
                Tri(px, W, H, 214 + k * 6, 0, 3, 14 + (k % 2) * 8, Hex(0x6A5A8A), Hex(0x3A2E52), Hex(0x1E1630), ink);
            // --- Duoc cam (x=100) ---
            Rect(px, W, H, 100, 0, 101, 13, Hex(0x5A3A22));
            Ellipse(px, W, H, 100.5f, 16, 2.6f, 3.6f, lava);
            Ellipse(px, W, H, 100.5f, 16, 1.4f, 2.4f, lavaLt);
            for (int dy = 12; dy < 24; dy++)
                for (int dx = -4; dx <= 5; dx++)
                    B(px, W, H, 100 + dx, dy, new Color(1f, 0.55f, 0.15f, 0.10f), true);
        }

        // =====================================================================
        // VAT THE LON TREN TROI (khong tile) - sprite 96x96
        // =====================================================================
        public static Sprite Far(int map)
        {
            string key = "trans_far_" + map;
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            const int S = FarSize;
            var px = new Color32[S * S];
            float cc = S * 0.5f;
            switch (Mathf.Clamp(map, 1, 5))
            {
                case 2: // Mat troi cam khong lo + quang
                    FarDisc(px, S, cc, cc, 26f, Hex(0xFFF0B0), Hex(0xFFB63A), Hex(0xE88A22), Hex(0xFFD070), 0.45f, 44f);
                    break;
                case 3: // Trang xanh + cuc quang
                    FarDisc(px, S, 30f, 66f, 14f, Hex(0xFFFFFF), Hex(0xDCEEFF), Hex(0xAECBE8), Hex(0xCFEFFF), 0.4f, 24f);
                    for (int band = 0; band < 3; band++)
                    {
                        Color col = band == 0 ? Hex(0x66FFB0) : (band == 1 ? Hex(0x59D8FF) : Hex(0xB07CFF));
                        for (int x = 0; x < S; x++)
                        {
                            float yc = 40f + band * 7f + Mathf.Sin(x * 0.12f + band * 1.4f) * 5f;
                            for (int dy = -7; dy <= 7; dy++)
                            {
                                float a = Mathf.Clamp01(1f - Mathf.Abs(dy) / 7f) * 0.34f;
                                B(px, S, S, x, Mathf.RoundToInt(yc) + dy, new Color(col.r, col.g, col.b, a), false);
                            }
                        }
                    }
                    break;
                case 4: // Trang tim khong lo co ho
                    FarDisc(px, S, cc, cc, 28f, Hex(0xF6EEFF), Hex(0xC9B8E8), Hex(0x9A86C6), Hex(0xB89AF0), 0.38f, 46f);
                    foreach (int[] cr in new[] { new[] { 38, 56, 6 }, new[] { 56, 42, 8 }, new[] { 44, 36, 4 }, new[] { 60, 62, 4 } })
                    {
                        for (int y = -cr[2]; y <= cr[2]; y++)
                            for (int x = -cr[2]; x <= cr[2]; x++)
                                if (x * x + y * y <= cr[2] * cr[2])
                                    B(px, S, S, cr[0] + x, cr[1] + y, new Color(0.45f, 0.38f, 0.65f, 0.55f), false);
                    }
                    break;
                case 5: // Trang mau (mat troi do rua) + vet khoi tro
                    FarDisc(px, S, cc, cc, 22f, Hex(0xFFD08A), Hex(0xFF7A2A), Hex(0xB02A18), Hex(0xFF5A1E), 0.5f, 42f);
                    for (int band = 0; band < 3; band++)
                        for (int x = 0; x < S; x++)
                        {
                            float yc = 40f + band * 9f + Mathf.Sin(x * 0.1f + band * 1.7f) * 3f;
                            for (int dy = -3; dy <= 3; dy++)
                                B(px, S, S, x, Mathf.RoundToInt(yc) + dy, new Color(0.16f, 0.07f, 0.06f, Mathf.Clamp01(1f - Mathf.Abs(dy) / 3f) * 0.5f), false);
                        }
                    break;
                default: // Mat troi vang
                    FarDisc(px, S, cc, cc, 15f, Hex(0xFFFBD0), Hex(0xFFE46A), Hex(0xF2B93A), Hex(0xFFF0A0), 0.5f, 34f);
                    for (int k = 0; k < 12; k++)
                    {
                        float ang = k / 12f * Mathf.PI * 2f;
                        for (int r = 19; r <= 26; r++)
                            B(px, S, S, Mathf.RoundToInt(cc + Mathf.Cos(ang) * r), Mathf.RoundToInt(cc + Mathf.Sin(ang) * r), new Color(1f, 0.93f, 0.45f, 0.85f - (r - 19) * 0.1f), false);
                    }
                    break;
            }
            return Make(key, S, S, px, FilterMode.Point);
        }

        static void FarDisc(Color32[] px, int S, float cx, float cy, float r, Color core, Color lt, Color dk, Color glow, float glowA, float glowR)
        {
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    if (d > glowR) continue;
                    if (d <= r)
                    {
                        float l = (-dx * 0.5f + dy * 0.6f) / r;
                        px[y * S + x] = d > r - 1.2f ? Color.Lerp(dk, Color.black, 0.2f) : (l > 0.45f ? core : (l < -0.35f ? dk : lt));
                    }
                    else
                    {
                        float a = glowA * Mathf.Pow(1f - (d - r) / (glowR - r), 1.8f);
                        B(px, S, S, x, y, new Color(glow.r, glow.g, glow.b, a), false);
                    }
                }
        }

        static void FarVolcano(Color32[] px, int S)
        {
            Color ink = Hex(0x1B1424);
            Color lava = Hex(0xFF7A2A), lavaLt = Hex(0xFFD04A);
            // than nui hinh non
            for (int y = 0; y < 60; y++)
            {
                float f = y / 60f;
                float hw = Mathf.Lerp(46f, 11f, Mathf.Pow(f, 0.8f));
                for (int x = Mathf.FloorToInt(S * 0.5f - hw); x <= Mathf.CeilToInt(S * 0.5f + hw); x++)
                {
                    bool edge = Mathf.Abs(x + 0.5f - S * 0.5f) >= hw - 1f;
                    Color col = edge ? ink : (x < S * 0.5f - hw * 0.35f ? Hex(0x6A3A32) : (x > S * 0.5f + hw * 0.4f ? Hex(0x2E1A18) : Hex(0x4A2A24)));
                    if (x >= 0 && x < S) px[y * S + x] = col;
                }
            }
            // mieng nui + dong dung nham chay xuong
            for (int x = 36; x <= 60; x++) { px[59 * S + x] = lavaLt; px[60 * S + x] = lava; }
            foreach (int sx in new[] { 41, 48, 56 })
                for (int y = 59; y > 22 + (sx % 7) * 3; y--)
                {
                    int off = Mathf.RoundToInt(Mathf.Sin(y * 0.3f + sx) * 2f);
                    px[y * S + Mathf.Clamp(sx + off, 0, S - 1)] = (y % 5 == 0) ? lavaLt : lava;
                }
            // khoi bay len
            for (int k = 0; k < 6; k++)
            {
                float cy = 64f + k * 5.5f;
                float cx = 48f + Mathf.Sin(k * 0.9f) * 8f + k * 2f;
                float rr = 6f + k * 1.7f;
                float a = 0.78f - k * 0.1f;
                for (int y = Mathf.FloorToInt(cy - rr); y <= Mathf.CeilToInt(cy + rr); y++)
                    for (int x = Mathf.FloorToInt(cx - rr); x <= Mathf.CeilToInt(cx + rr); x++)
                    {
                        float dx = x - cx, dy = y - cy;
                        if (dx * dx + dy * dy > rr * rr) continue;
                        B(px, S, S, x, y, new Color(0.22f, 0.15f, 0.15f, a), false);
                    }
            }
        }

        // ---------------- Bang chi duong go (khong tile, 32x48) ----------------
        public static Sprite Sign()
        {
            const string key = "trans_sign";
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            const int W = 32, H = 48;
            var px = new Color32[W * H];
            Color ink = Hex(0x1B1424);
            // coc
            for (int y = 0; y < 30; y++)
            {
                px[y * W + 15] = ink; px[y * W + 16] = Hex(0xB07A3E); px[y * W + 17] = Hex(0x8A5A2B); px[y * W + 18] = ink;
            }
            // tam bang
            for (int y = 24; y < 46; y++)
                for (int x = 2; x < 30; x++)
                {
                    bool edge = x == 2 || x == 29 || y == 24 || y == 45;
                    Color col = edge ? ink : (y > 41 ? Hex(0xE0B070) : (y < 28 ? Hex(0x8A5A2B) : ((y + x / 8) % 6 == 0 ? Hex(0xB98245) : Hex(0xCC9650))));
                    px[y * W + x] = col;
                }
            // dinh
            foreach (int[] n in new[] { new[] { 5, 28 }, new[] { 26, 28 }, new[] { 5, 41 }, new[] { 26, 41 } }) px[n[1] * W + n[0]] = Hex(0xFFF3B0);
            // mui ten nho phia duoi
            for (int k = 0; k < 5; k++) { px[(20 - k) * W + 8 + k] = ink; px[(20 - k) * W + 22 - k] = ink; }
            return Make(key, W, H, px, FilterMode.Point);
        }

        // ---------------- Hat hieu ung mem (16x16) ----------------
        public static Sprite Particle()
        {
            const string key = "trans_particle";
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            const int S = 16;
            var px = new Color32[S * S];
            float cc = S * 0.5f;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = (x + 0.5f - cc) / cc, dy = (y + 0.5f - cc) / cc;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - d);
                    a = a * a * (3f - 2f * a);
                    px[y * S + x] = new Color(1f, 1f, 1f, a);
                }
            return Make(key, S, S, px, FilterMode.Bilinear);
        }

        // ---------------- Cong cu cho canh mo ruong ----------------
        /// <summary>Tia sang xoay (256x256, mem): dung 2 lop xoay nguoc chieu sau ruong.</summary>
        public static Sprite Rays()
        {
            const string key = "reveal_rays_256";
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            const int S = 256;
            var px = new Color32[S * S];
            float cc = S * 0.5f;
            const int rays = 14;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - cc, dy = y + 0.5f - cc;
                    float r = Mathf.Sqrt(dx * dx + dy * dy) / cc;
                    if (r >= 1f) continue;
                    float ang = Mathf.Atan2(dy, dx);
                    float wave = 0.5f + 0.5f * Mathf.Cos(ang * rays);
                    float ray = Mathf.Pow(wave, 5f);
                    float fall = Mathf.Pow(1f - r, 1.1f);
                    float a = ray * fall * 0.95f;
                    px[y * S + x] = new Color(1f, 1f, 1f, Mathf.Clamp01(a));
                }
            return Make(key, S, S, px, FilterMode.Bilinear);
        }

        /// <summary>Ngoi sao lap lanh 4 canh (32x32, mem).</summary>
        public static Sprite Sparkle()
        {
            const string key = "reveal_sparkle_32";
            Sprite c;
            if (Cache.TryGetValue(key, out c)) return c;
            const int S = 32;
            var px = new Color32[S * S];
            float cc = S * 0.5f;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = Mathf.Abs(x + 0.5f - cc) / cc;
                    float dy = Mathf.Abs(y + 0.5f - cc) / cc;
                    float v = Mathf.Pow(dx, 0.55f) + Mathf.Pow(dy, 0.55f);
                    float a = Mathf.Clamp01(1.25f - v);
                    float core = Mathf.Clamp01(1f - (dx * dx + dy * dy) * 14f);
                    a = Mathf.Max(a, core);
                    px[y * S + x] = new Color(1f, 1f, 1f, a);
                }
            return Make(key, S, S, px, FilterMode.Bilinear);
        }
    }
}
