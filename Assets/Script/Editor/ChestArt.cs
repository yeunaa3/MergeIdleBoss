using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// 4 loai RUONG pixel-art 64x56 (go / bac / vang / hoang kim), moi loai co ban DONG va ban MO (lid mo + nui xu loe sang).
    /// Ve hoan toan bang code: van go, dai kim loai co bong, dinh tan, o khoa, vien ngoc; Hoang Kim co vuong mien + ngoc + lap lanh.
    /// </summary>
    public static class ChestArt
    {
        public const int W = 64;
        public const int H = 56;
        public const int TierCount = 4;   // 0 Go, 1 Bac, 2 Vang, 3 Hoang Kim

        struct Pal
        {
            public Color32 Wood, BandHi, BandMid, BandDk, LockHi, LockMid, Gem, Gem2, Lining, Ink;
            public bool Ornate;
        }

        static Color32 C(int rgb)
        {
            return new Color32((byte)((rgb >> 16) & 255), (byte)((rgb >> 8) & 255), (byte)(rgb & 255), 255);
        }

        static Color32 Mul(Color32 c, float k)
        {
            return new Color32(
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.r * k), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.g * k), 0, 255),
                (byte)Mathf.Clamp(Mathf.RoundToInt(c.b * k), 0, 255), c.a);
        }

        static int Hash(int x, int y, int s)
        {
            unchecked
            {
                int h = x * 374761393 + y * 668265263 + s * 982451653;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h ^ (h >> 16)) & 0x7fffffff;
            }
        }

        static Pal PalOf(int tier)
        {
            switch (tier)
            {
                case 0:
                    return new Pal
                    {
                        Wood = C(0xA2602C), BandHi = C(0xD3DAE4), BandMid = C(0x939DAD), BandDk = C(0x56606F),
                        LockHi = C(0xFFE98A), LockMid = C(0xE0A92C), Gem = C(0xFFE98A), Gem2 = C(0xFFE98A),
                        Lining = C(0x3A2312), Ink = C(0x24140A), Ornate = false,
                    };
                case 1:
                    return new Pal
                    {
                        Wood = C(0x56708F), BandHi = C(0xFFFFFF), BandMid = C(0xC3CFDD), BandDk = C(0x7A8BA2),
                        LockHi = C(0xFFFFFF), LockMid = C(0xB4C2D4), Gem = C(0x5CE1FF), Gem2 = C(0xB6F4FF),
                        Lining = C(0x1F2A3D), Ink = C(0x131A27), Ornate = false,
                    };
                case 2:
                    return new Pal
                    {
                        Wood = C(0x8A4B1E), BandHi = C(0xFFF3A8), BandMid = C(0xFFC93C), BandDk = C(0xB4700E),
                        LockHi = C(0xFFF6C0), LockMid = C(0xFFD43B), Gem = C(0xE63946), Gem2 = C(0xFF8A94),
                        Lining = C(0x4A1E0C), Ink = C(0x2B1606), Ornate = true,
                    };
                default:
                    return new Pal
                    {
                        Wood = C(0xB3202E), BandHi = C(0xFFFAD2), BandMid = C(0xFFD84A), BandDk = C(0xC4860E),
                        LockHi = C(0xFFFAD2), LockMid = C(0xFFD84A), Gem = C(0x4FE3FF), Gem2 = C(0xD2FBFF),
                        Lining = C(0x5A0F2E), Ink = C(0x2A0C10), Ornate = true,
                    };
            }
        }

        public static Sprite Closed(int tier) { return Make(tier, false); }
        public static Sprite Open(int tier) { return Make(tier, true); }

        // ------------------------------------------------------------------
        sealed class Buf
        {
            public readonly Color32[] Px = new Color32[W * H];
            public void Set(int x, int y, Color32 c)
            {
                if (x < 0 || y < 0 || x >= W || y >= H) return;
                Px[y * W + x] = c;
            }
            public bool Filled(int x, int y)
            {
                if (x < 0 || y < 0 || x >= W || y >= H) return false;
                return Px[y * W + x].a > 200;
            }
            public Color32 Get(int x, int y) { return Px[y * W + x]; }
            public void Rect(int x0, int y0, int x1, int y1, Color32 c)
            {
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++) Set(x, y, c);
            }
        }

        const int BX0 = 7, BX1 = 56;        // be ngang than ruong
        const int BodyBot = 4, BodyTop = 27;
        const float Cx = 31.5f;

        static Color32 WoodAt(Pal p, int x, int y, int bot, int top)
        {
            float t = Mathf.InverseLerp(bot, top, y);
            float k = 0.76f + 0.36f * t;
            int plank = (x - BX0) / 10;
            int seam = (x - BX0) % 10;
            float pk = 0.93f + 0.035f * ((plank * 7) % 3);
            Color32 c = Mul(p.Wood, k * pk);
            int h = Hash(x, y, plank);
            if (seam == 0) c = Mul(c, 0.58f);
            else if (seam == 1) c = Mul(c, 1.14f);
            else if ((h & 31) == 0) c = Mul(c, 0.80f);
            else if (y % 5 == 2 && (h & 3) == 0) c = Mul(c, 0.90f);
            return c;
        }

        static void VBand(Buf b, Pal p, int x0, int w, int y0, int y1, bool ornate)
        {
            for (int y = y0; y <= y1; y++)
                for (int i = 0; i < w; i++)
                {
                    if (!b.Filled(x0 + i, y)) continue;
                    Color32 c = i == 0 ? p.BandHi : (i >= w - 1 ? p.BandDk : (i == 1 ? Mul(p.BandHi, 0.92f) : p.BandMid));
                    if (ornate && i == w / 2 && (y % 3) == 0) c = p.BandHi;
                    b.Set(x0 + i, y, c);
                }
        }

        static void HBand(Buf b, Pal p, int y0, int h, int x0, int x1)
        {
            for (int j = 0; j < h; j++)
            {
                int y = y0 + j;
                Color32 c = j == h - 1 ? p.BandHi : (j == 0 ? p.BandDk : p.BandMid);
                for (int x = x0; x <= x1; x++) if (b.Filled(x, y)) b.Set(x, y, c);
            }
        }

        static void Rivet(Buf b, Pal p, int x, int y)
        {
            b.Set(x, y, p.BandHi);
            b.Set(x + 1, y, p.BandMid);
            b.Set(x, y - 1, p.BandMid);
            b.Set(x + 1, y - 1, p.BandDk);
        }

        static void Gem(Buf b, int cx, int cy, int r, Color32 main, Color32 hi)
        {
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                {
                    if (Mathf.Abs(dx) + Mathf.Abs(dy) > r) continue;
                    Color32 c = (dx < 0 && dy > 0) ? hi : (dx + dy < -r / 2 ? Mul(main, 0.7f) : main);
                    b.Set(cx + dx, cy + dy, c);
                }
            b.Set(cx - r / 2, cy + r / 2, Color.white);
        }

        static Sprite Make(int tier, bool open)
        {
            tier = Mathf.Clamp(tier, 0, TierCount - 1);
            Pal p = PalOf(tier);
            var b = new Buf();

            if (!open) DrawClosed(b, p, tier);
            else DrawOpen(b, p, tier);

            // vien muc 1px quanh toan hinh
            var src = (Color32[])b.Px.Clone();
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    if (src[y * W + x].a > 200) continue;
                    bool near = (x > 0 && src[y * W + x - 1].a > 200) || (x < W - 1 && src[y * W + x + 1].a > 200)
                        || (y > 0 && src[(y - 1) * W + x].a > 200) || (y < H - 1 && src[(y + 1) * W + x].a > 200);
                    if (near) b.Px[y * W + x] = p.Ink;
                }

            // lap lanh (sau vien) cho ruong vang / hoang kim
            if (p.Ornate)
            {
                int[,] st = tier == 3
                    ? new[,] { { 4, 47 }, { 59, 41 }, { 3, 18 }, { 60, 53 }, { 57, 12 } }
                    : new[,] { { 4, 46 }, { 59, 42 } };
                for (int i = 0; i < st.GetLength(0); i++) Sparkle(b, st[i, 0], st[i, 1]);
            }

            var tex = new Texture2D(W, H, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(b.Px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, W, H), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        static void Sparkle(Buf b, int x, int y)
        {
            Color32 w = new Color32(255, 250, 214, 255);
            b.Set(x, y, w);
            b.Set(x - 1, y, new Color32(255, 236, 150, 255));
            b.Set(x + 1, y, new Color32(255, 236, 150, 255));
            b.Set(x, y - 1, new Color32(255, 236, 150, 255));
            b.Set(x, y + 1, new Color32(255, 236, 150, 255));
            b.Set(x, y + 2, new Color32(255, 220, 110, 255));
            b.Set(x, y - 2, new Color32(255, 220, 110, 255));
        }

        // ------------------------------------------------------------------
        static bool BodyPx(int x, int y)
        {
            if (x < BX0 || x > BX1 || y < BodyBot || y > BodyTop) return false;
            // bo tron 2 goc day
            if (y == BodyBot && (x < BX0 + 2 || x > BX1 - 2)) return false;
            if (y == BodyBot + 1 && (x < BX0 + 1 || x > BX1 - 1)) return false;
            return true;
        }

        static int ArchTop(int x, int baseY, float height)
        {
            float u = (x - Cx) / 25f;
            if (Mathf.Abs(u) >= 1f) return baseY;
            return baseY + Mathf.RoundToInt(height * Mathf.Sqrt(1f - u * u));
        }

        static void DrawBody(Buf b, Pal p, int top, bool withTopBand)
        {
            for (int y = BodyBot; y <= top; y++)
                for (int x = BX0; x <= BX1; x++)
                    if (BodyPx(x, y) && y <= top) b.Set(x, y, WoodAt(p, x, y, BodyBot, top));

            // dai doc 2 ben + dai ngang day
            VBand(b, p, 13, 6, BodyBot, top, p.Ornate);
            VBand(b, p, 44, 6, BodyBot, top, p.Ornate);
            HBand(b, p, BodyBot, 4, BX0, BX1);
            if (withTopBand) HBand(b, p, top - 3, 4, BX0, BX1);
            Rivet(b, p, 15, 11); Rivet(b, p, 46, 11);
            Rivet(b, p, 15, 20); Rivet(b, p, 46, 20);
            // bong hong ben phai
            for (int y = BodyBot + 4; y <= top - 4; y++)
                if (b.Filled(BX1 - 1, y) && (b.Get(BX1 - 1, y).r > 0)) b.Set(BX1 - 1, y, Mul(b.Get(BX1 - 1, y), 0.78f));
        }

        static void DrawLock(Buf b, Pal p, int cy, bool keyhole)
        {
            // tam khoa 10x13
            for (int y = cy - 6; y <= cy + 6; y++)
                for (int x = 27; x <= 36; x++)
                {
                    bool edge = x == 27 || x == 36 || y == cy - 6 || y == cy + 6;
                    Color32 c = edge ? Mul(p.LockMid, 0.62f) : ((x < 31 && y > cy) ? p.LockHi : p.LockMid);
                    if (x == 27 || y == cy + 6) c = Mul(p.LockMid, 0.62f);
                    b.Set(x, y, c);
                }
            // goc bo tron
            b.Set(27, cy + 6, new Color32(0, 0, 0, 0)); b.Set(36, cy + 6, new Color32(0, 0, 0, 0));
            b.Set(27, cy - 6, new Color32(0, 0, 0, 0)); b.Set(36, cy - 6, new Color32(0, 0, 0, 0));
            if (keyhole)
            {
                Color32 k = new Color32(40, 22, 10, 255);
                b.Set(31, cy + 1, k); b.Set(32, cy + 1, k);
                b.Set(31, cy, k); b.Set(32, cy, k);
                b.Set(31, cy - 1, k); b.Set(32, cy - 1, k);
                b.Set(30, cy - 3, k); b.Set(31, cy - 3, k); b.Set(32, cy - 3, k); b.Set(33, cy - 3, k);
                b.Set(31, cy - 2, k); b.Set(32, cy - 2, k);
            }
        }

        static void DrawClosed(Buf b, Pal p, int tier)
        {
            DrawBody(b, p, BodyTop, false);

            // NAP: vom cung
            const int lidBase = BodyTop + 1;
            for (int x = BX0; x <= BX1; x++)
            {
                int top = ArchTop(x, lidBase, 16f);
                for (int y = lidBase; y <= top; y++)
                {
                    float t = Mathf.InverseLerp(lidBase, top, y);
                    Color32 c = WoodAt(p, x, y, lidBase - 6, lidBase + 17);
                    c = Mul(c, 0.94f + 0.18f * t);
                    if (y >= top - 1) c = Mul(c, 1.28f);   // sang o mep cong
                    b.Set(x, y, c);
                }
            }
            VBand(b, p, 13, 6, lidBase, lidBase + 17, p.Ornate);
            VBand(b, p, 44, 6, lidBase, lidBase + 17, p.Ornate);
            HBand(b, p, BodyTop - 2, 4, BX0, BX1);   // dai noi nap - than
            Rivet(b, p, 15, lidBase + 8); Rivet(b, p, 46, lidBase + 8);

            // vet bong tren nap
            for (int x = BX0 + 3; x <= BX0 + 11; x++)
            {
                int top = ArchTop(x, lidBase, 16f) - 3;
                if (b.Filled(x, top) && x % 4 != 3) b.Set(x, top, Mul(b.Get(x, top), 1.35f));
            }

            DrawLock(b, p, BodyTop - 1, true);

            if (tier == 1) Gem(b, 31, BodyTop + 8, 3, p.Gem, p.Gem2);
            if (tier >= 2)
            {
                Gem(b, 31, BodyTop + 9, 4, p.Gem, p.Gem2);
                Gem(b, 20, BodyTop + 7, 2, p.Gem2, Color.white);
                Gem(b, 43, BodyTop + 7, 2, p.Gem2, Color.white);
            }
            if (tier == 3)
            {
                // vuong mien tren dinh nap
                int baseY = ArchTop(31, lidBase, 16f) + 1;
                for (int x = 24; x <= 39; x++)
                    for (int y = baseY; y <= baseY + 2; y++)
                        b.Set(x, y, y == baseY + 2 ? p.BandHi : (y == baseY ? p.BandDk : p.BandMid));
                int[] spikes = { 24, 28, 31, 35, 39 };
                int[] hs = { 4, 6, 8, 6, 4 };
                for (int i = 0; i < spikes.Length; i++)
                    for (int h = 0; h < hs[i]; h++)
                    {
                        int w = h < hs[i] - 2 ? 1 : 0;
                        for (int dx = -w; dx <= w; dx++)
                            b.Set(spikes[i] + dx + (spikes[i] == 31 ? 0 : 0), baseY + 3 + h, h == hs[i] - 1 ? p.BandHi : p.BandMid);
                    }
                Gem(b, 31, baseY + 5, 1, p.Gem, p.Gem2);
                b.Set(24, baseY + 7, p.Gem2); b.Set(39, baseY + 7, p.Gem2);
            }
        }

        static void DrawOpen(Buf b, Pal p, int tier)
        {
            // 1. Nap dua ra sau (mat trong), vom cung cao len
            for (int x = 9; x <= 54; x++)
            {
                float u = (x - Cx) / 23f;
                int top = 44 + (Mathf.Abs(u) >= 1f ? 0 : Mathf.RoundToInt(10f * Mathf.Sqrt(1f - u * u)));
                for (int y = 30; y <= top; y++)
                {
                    bool border = x <= 11 || x >= 52 || y >= top - 2;
                    if (border) b.Set(x, y, Mul(WoodAt(p, x, y, 30, 54), 0.95f + 0.2f * Mathf.InverseLerp(30, top, y)));
                    else
                    {
                        float cd = Mathf.Abs(x - Cx) / 20f;
                        Color32 c = Color32.Lerp(Mul(p.Lining, 1.55f), Mul(p.Lining, 0.75f), Mathf.Clamp01(cd));
                        if (((x + y) & 7) == 0) c = Mul(c, 1.12f);
                        b.Set(x, y, c);
                    }
                }
            }
            VBand(b, p, 13, 4, 30, 52, p.Ornate);
            VBand(b, p, 47, 4, 30, 52, p.Ornate);
            if (tier == 3)
            {
                Gem(b, 31, 47, 3, p.Gem, p.Gem2);
                for (int x = 25; x <= 38; x += 1) b.Set(x, 52, p.BandMid);
            }

            // 2. Anh sang phut len tu trong ruong
            for (int y = 24; y < H; y++)
                for (int x = 6; x <= 57; x++)
                {
                    float dx = (x - Cx) / 24f, dy = (y - 30f) / 17f;
                    float d = dx * dx + dy * dy;
                    if (d >= 1f || !b.Filled(x, y)) continue;
                    Color32 g = new Color32(255, 240, 150, 255);
                    b.Set(x, y, Color32.Lerp(b.Get(x, y), g, (1f - d) * 0.75f));
                }

            // 3. Nui xu / ngoc day mieng ruong
            for (int x = 10; x <= 53; x++)
            {
                float u = (x - Cx) / 22f;
                if (Mathf.Abs(u) >= 1f) continue;
                int top = 25 + Mathf.RoundToInt(11f * (1f - u * u));
                for (int y = 22; y <= top; y++)
                {
                    int h = Hash(x / 3, y / 2, 5);
                    Color32 c = ((x / 3 + y / 2) & 1) == 0 ? new Color32(255, 214, 64, 255) : new Color32(236, 168, 30, 255);
                    if (y >= top - 1) c = new Color32(255, 246, 170, 255);
                    else if ((h & 7) == 0) c = new Color32(255, 250, 200, 255);
                    if (x % 3 == 2 && y % 2 == 0) c = Mul(c, 0.78f);
                    b.Set(x, y, c);
                }
            }
            if (tier >= 1)
            {
                Gem(b, 24, 33, 2, p.Gem, p.Gem2);
                Gem(b, 39, 34, 3, tier >= 2 ? p.Gem2 : p.Gem, Color.white);
            }
            if (tier == 3)
            {
                Gem(b, 32, 36, 2, new Color32(230, 57, 70, 255), new Color32(255, 140, 150, 255));
                Gem(b, 16, 29, 2, new Color32(168, 100, 255, 255), new Color32(224, 190, 255, 255));
            }

            // 4. Than ruong phia truoc (thap hon, co mieng vien tren)
            const int top2 = 25;
            for (int y = BodyBot; y <= top2; y++)
                for (int x = BX0; x <= BX1; x++)
                    if (BodyPx(x, y)) b.Set(x, y, WoodAt(p, x, y, BodyBot, top2));
            VBand(b, p, 13, 6, BodyBot, top2, p.Ornate);
            VBand(b, p, 44, 6, BodyBot, top2, p.Ornate);
            HBand(b, p, BodyBot, 4, BX0, BX1);
            HBand(b, p, top2 - 3, 4, BX0, BX1);
            Rivet(b, p, 15, 11); Rivet(b, p, 46, 11);
            Rivet(b, p, 15, 19); Rivet(b, p, 46, 19);
            DrawLock(b, p, 14, false);
        }
    }
}
