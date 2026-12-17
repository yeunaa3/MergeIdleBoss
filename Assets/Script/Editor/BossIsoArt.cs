using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// 5 ULTRA-CLEAR PIXEL-ART MAP BOSSES (96x96 x 8 frames: 0..3 Walk, 4..7 Special Skill)
    /// Per-part dark ink outlines clearly separate Head, Eyes, Horns/Crown, Torso/Belt, Arms, Legs, and Giant Weapons!
    /// Ve lai theo anh tham chieu cua nguoi dung (chibi tron, nhieu muc sang toi):
    ///   0: Tu Truong Sung        (chien binh man ro mu xuong co sung, rau do, cam chuy go)  - Map 1
    ///   1: Tuong Giap Do         (to beo bung do cam co dinh, vai giap nga gai nhon)        - Map 2
    ///   2: Quai Tuyet Khong Lo   (long trang day, mu co sung, goggles nau)                  - Map 3
    ///   3: Dai Phap Su Bong Toi  (ao choang tim dai, gac huou, nang luong xanh lam)         - Map 4
    ///   4: Chua Quy Giap Den     (giap den vien cam, sung vang, ao choang do, kiem lua)     - Map 5
    /// </summary>
    public static class BossIsoArt
    {
        public const int Size = 96;
        public const int BossCount = 5;
        public const int FrameCount = 8; // 0..3 Walk, 4..7 Special Skill

        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void ClearCache()
        {
            Cache.Clear();
        }

        static Color Hex(int rgb, float a = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);
        }

        sealed class Canvas96
        {
            public readonly Color32[] Px = new Color32[Size * Size];
            public readonly bool[] Solid = new bool[Size * Size];
            public readonly bool[] NoOutline = new bool[Size * Size];

            public void Put(int x, int y, Color c, bool outline = true)
            {
                if (x < 0 || y < 0 || x >= Size || y >= Size) return;
                int i = y * Size + x;
                if (c.a >= 0.99f)
                {
                    Px[i] = c;
                    if (outline) { Solid[i] = true; NoOutline[i] = false; }
                    else if (!Solid[i]) NoOutline[i] = true;
                }
                else
                {
                    Color dst = Px[i];
                    float outA = c.a + dst.a * (1f - c.a);
                    if (outA > 0.001f)
                    {
                        Color blended = (c * c.a + dst * dst.a * (1f - c.a)) / outA;
                        blended.a = outA;
                        Px[i] = blended;
                    }
                    if (!Solid[i]) NoOutline[i] = true;
                }
            }

            public void Shadow(float cx, float cy, float rx, float ry)
            {
                Color sh = new Color(0.05f, 0.04f, 0.09f, 0.48f);
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        float dx = (x - cx) / rx, dy = (y - cy) / ry;
                        if (dx * dx + dy * dy <= 1f && !Solid[y * Size + x]) Put(x, y, sh, false);
                    }
            }

            public void Glow(float cx, float cy, float rx, float ry, Color col)
            {
                int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 1));
                int x1 = Mathf.Min(Size - 1, Mathf.CeilToInt(cx + rx + 1));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 1));
                int y1 = Mathf.Min(Size - 1, Mathf.CeilToInt(cy + ry + 1));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = (x - cx) / rx, dy = (y - cy) / ry;
                        float d2 = dx * dx + dy * dy;
                        if (d2 >= 1f) continue;
                        Color c = col;
                        c.a *= (1f - Mathf.Sqrt(d2));
                        Put(x, y, c, false);
                    }
            }

            public void Ring(float cx, float cy, float rx, float ry, float thick, Color col, bool outline = false)
            {
                int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - thick - 1));
                int x1 = Mathf.Min(Size - 1, Mathf.CeilToInt(cx + rx + thick + 1));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - thick - 1));
                int y1 = Mathf.Min(Size - 1, Mathf.CeilToInt(cy + ry + thick + 1));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = (x - cx) / rx, dy = (y - cy) / ry;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float band = thick / Mathf.Max(4f, Mathf.Min(rx, ry));
                        if (Mathf.Abs(d - 1f) <= band) Put(x, y, col, outline);
                    }
            }

            public void Rect(int x0, int y0, int x1, int y1, Color c, bool outline = true)
            {
                if (x0 > x1) { int t = x0; x0 = x1; x1 = t; }
                if (y0 > y1) { int t = y0; y0 = y1; y1 = t; }
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                        Put(x, y, c, outline);
            }

            public void BoxInk(int x0, int y0, int x1, int y1, Color fill, Color hi, Color dk, Color ink)
            {
                if (x0 > x1) { int t = x0; x0 = x1; x1 = t; }
                if (y0 > y1) { int t = y0; y0 = y1; y1 = t; }
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        bool edge = x <= x0 + 1 || x >= x1 - 1 || y <= y0 + 1 || y >= y1 - 1;
                        if (edge) Put(x, y, ink, true);
                        else if (y >= y1 - 3) Put(x, y, hi, true);
                        else if (y <= y0 + 3) Put(x, y, dk, true);
                        else Put(x, y, fill, true);
                    }
            }

            public void OrbInk(float cx, float cy, float rx, float ry, Color hi, Color lt, Color mid, Color dk, Color ink)
            {
                int x0 = Mathf.Max(1, Mathf.FloorToInt(cx - rx - 2.5f));
                int x1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cx + rx + 2.5f));
                int y0 = Mathf.Max(1, Mathf.FloorToInt(cy - ry - 2.5f));
                int y1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cy + ry + 2.5f));
                float orx = rx + 1.8f, ory = ry + 1.8f;
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float ox = (x - cx) / orx, oy = (y - cy) / ory;
                        if (ox * ox + oy * oy > 1f) continue;
                        float nx = (x - cx) / rx, ny = (y - cy) / ry;
                        if (nx * nx + ny * ny > 1f)
                        {
                            Put(x, y, ink, true);
                            continue;
                        }
                        float l = -nx * 0.46f + ny * 0.62f;
                        Put(x, y, l > 0.50f ? hi : (l > 0.12f ? lt : (l < -0.28f ? dk : mid)), true);
                    }
            }

            public void Line(int x0, int y0, int x1, int y1, Color c, int thick = 3, bool outline = true)
            {
                int dx = Mathf.Abs(x1 - x0), dy = Mathf.Abs(y1 - y0);
                int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1;
                int err = dx - dy;
                int r0 = -thick / 2, r1 = r0 + thick - 1;
                while (true)
                {
                    for (int oy = r0; oy <= r1; oy++)
                        for (int ox = r0; ox <= r1; ox++)
                            Put(x0 + ox, y0 + oy, c, outline);
                    if (x0 == x1 && y0 == y1) break;
                    int e2 = 2 * err;
                    if (e2 > -dy) { err -= dy; x0 += sx; }
                    if (e2 < dx) { err += dx; y0 += sy; }
                }
            }

            public void LimbInk(int x0, int y0, int x1, int y1, int thick, Color fill, Color ink)
            {
                Line(x0, y0, x1, y1, ink, thick + 4, true);
                Line(x0, y0, x1, y1, fill, thick, true);
            }

            public void Tri(float x0, float y0, float x1, float y1, float x2, float y2, Color c, bool outline = true)
            {
                int minX = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(x0, Mathf.Min(x1, x2))));
                int maxX = Mathf.Min(Size - 2, Mathf.CeilToInt(Mathf.Max(x0, Mathf.Max(x1, x2))));
                int minY = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(y0, Mathf.Min(y1, y2))));
                int maxY = Mathf.Min(Size - 2, Mathf.CeilToInt(Mathf.Max(y0, Mathf.Max(y1, y2))));
                float area = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2);
                if (Mathf.Abs(area) < 0.001f) return;
                for (int y = minY; y <= maxY; y++)
                    for (int x = minX; x <= maxX; x++)
                    {
                        float a = ((y1 - y2) * (x - x2) + (x2 - x1) * (y - y2)) / area;
                        float b = ((y2 - y0) * (x - x2) + (x0 - x2) * (y - y2)) / area;
                        float g = 1f - a - b;
                        if (a >= -0.02f && b >= -0.02f && g >= -0.02f) Put(x, y, c, outline);
                    }
            }

            public void TriInk(float x0, float y0, float x1, float y1, float x2, float y2, Color fill, Color ink)
            {
                Tri(x0, y0, x1, y1, x2, y2, fill, true);
                Line(Mathf.RoundToInt(x0), Mathf.RoundToInt(y0), Mathf.RoundToInt(x1), Mathf.RoundToInt(y1), ink, 2, true);
                Line(Mathf.RoundToInt(x1), Mathf.RoundToInt(y1), Mathf.RoundToInt(x2), Mathf.RoundToInt(y2), ink, 2, true);
                Line(Mathf.RoundToInt(x2), Mathf.RoundToInt(y2), Mathf.RoundToInt(x0), Mathf.RoundToInt(y0), ink, 2, true);
            }

            public void ApplyThickOutline(Color ink)
            {
                var outPx = (Color32[])Px.Clone();
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        int i = y * Size + x;
                        if (Solid[i] || NoOutline[i]) continue;
                        bool adj = false;
                        for (int oy = -1; oy <= 1 && !adj; oy++)
                            for (int ox = -1; ox <= 1 && !adj; ox++)
                            {
                                int nx = x + ox, ny = y + oy;
                                if (nx >= 0 && ny >= 0 && nx < Size && ny < Size && Solid[ny * Size + nx])
                                    adj = true;
                            }
                        if (adj) outPx[i] = ink;
                    }
                Array.Copy(outPx, Px, Px.Length);
            }
        }

        public static Sprite GenerateBossFrame(int bossIndex, int frame, bool backView)
        {
            int bi = ((bossIndex % BossCount) + BossCount) % BossCount;
            int fr = ((frame % FrameCount) + FrameCount) % FrameCount;
            string key = "ew96_v2_boss_" + bi + "_f" + fr + (backView ? "_b" : "_f");
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new Canvas96();
            switch (bi)
            {
                case 0: DrawBoss01_HornedChieftain(c, fr, backView); break;
                case 1: DrawBoss02_CrimsonBrute(c, fr, backView); break;
                case 2: DrawBoss03_SnowYeti(c, fr, backView); break;
                case 3: DrawBoss04_ShadowArchmage(c, fr, backView); break;
                default: DrawBoss05_BlackArmorDemon(c, fr, backView); break;
            }

            c.ApplyThickOutline(Hex(0x160F1E));
            Sprite s = BuildSprite(c.Px);
            Cache[key] = s;
            return s;
        }

        static Sprite BuildSprite(Color32[] px)
        {
            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f / ArtGenerator.PixelScale, 0, SpriteMeshType.FullRect);
        }

        static void Motion(int frame, out int bobY, out int stepL, out int stepR, out float skillCharge, out float skillBurst)
        {
            bobY = 0; stepL = 0; stepR = 0; skillCharge = 0f; skillBurst = 0f;
            if (frame < 4)
            {
                int[] bobs = { 0, 2, 0, 2 };
                int[] lSteps = { 0, 5, 0, -3 };
                int[] rSteps = { 0, -3, 0, 5 };
                bobY = bobs[frame];
                stepL = lSteps[frame];
                stepR = rSteps[frame];
            }
            else if (frame == 4) { bobY = -2; skillCharge = 0.45f; }
            else if (frame == 5) { bobY = 4; skillCharge = 1.0f; }
            else if (frame == 6) { bobY = -3; skillCharge = 0.7f; skillBurst = 1.0f; }
            else { bobY = 1; skillBurst = 0.35f; }
        }

        // =====================================================================
        // DUNG CHUNG: ve khoi tron co 4 muc sang toi + vien muc, sung, tay chan
        // =====================================================================
        static readonly Color Ink = new Color(0x16 / 255f, 0x0F / 255f, 0x1E / 255f, 1f);

        static int R(float v) { return Mathf.RoundToInt(v); }

        /// <summary>Khoi tron/oval 4 muc sang (hi, lt, mid, dk) + vien muc.</summary>
        static void O(Canvas96 c, float cx, float cy, float rx, float ry, int hi, int lt, int mid, int dk)
        {
            c.OrbInk(cx, cy, rx, ry, Hex(hi), Hex(lt), Hex(mid), Hex(dk), Ink);
        }

        /// <summary>Chi tiet nho (dinh, ngoc, mat): khoi tron nho co vien.</summary>
        static void Dot(Canvas96 c, float cx, float cy, float r, int hi, int mid, int dk)
        {
            c.OrbInk(cx, cy, r, r, Hex(hi), Hex(hi), Hex(mid), Hex(dk), Ink);
        }

        /// <summary>Chi cong gom 2 doan (goc -> giua -> ngon).</summary>
        static void Horn(Canvas96 c, float bx, float by, float mx, float my, float tx, float ty, int th, int fill, int hi)
        {
            c.LimbInk(R(bx), R(by), R(mx), R(my), th, Hex(fill), Ink);
            c.LimbInk(R(mx), R(my), R(tx), R(ty), Mathf.Max(2, th - 2), Hex(fill), Ink);
            c.Line(R(bx), R(by) + 1, R(mx), R(my) + 1, Hex(hi), 1, false);
            c.Line(R(mx), R(my) + 1, R(tx), R(ty), Hex(hi), 1, false);
        }

        /// <summary>Gai nhon: tam giac co vien tu goc (bx,by) huong (dx,dy) dai len.</summary>
        static void Spike(Canvas96 c, float bx, float by, float dx, float dy, float len, float w, int fill)
        {
            float l = Mathf.Sqrt(dx * dx + dy * dy);
            float ux = dx / l, uy = dy / l, px = -uy, py = ux;
            c.TriInk(bx + px * w, by + py * w, bx - px * w, by - py * w, bx + ux * len, by + uy * len, Hex(fill), Ink);
        }

        // =====================================================================
        // BOSS 1 (Map 1 - Dong Xanh): TU TRUONG SUNG - chien binh man ro thap to, mu xuong co sung, rau do, cam chuy go
        // =====================================================================
        static void DrawBoss01_HornedChieftain(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);

            // Tu the chuy: (tay cam, dau chuy) theo khung
            float hx = 21f, hy = 34f, tx = 12f, ty = 66f;
            if (frame == 4) { hx = 24f; hy = 50f; tx = 20f; ty = 80f; }
            else if (frame == 5) { hx = 30f; hy = 60f; tx = 44f; ty = 90f; }
            else if (frame == 6) { hx = 22f; hy = 24f; tx = 7f; ty = 52f; }
            else if (frame == 7) { hx = 21f; hy = 30f; tx = 11f; ty = 60f; }

            c.Shadow(48f, 10f, 34f, 9f);
            if (chg > 0.1f) c.Glow(30f, 60f, 34f * chg, 30f * chg, new Color(1f, 0.55f, 0.16f, 0.5f * chg));

            // Ao choang long phia sau
            c.TriInk(26, 56 + bob, 16, 18 + bob, 80, 18 + bob, Hex(0x5A3A1E), Ink);
            c.Tri(30, 54 + bob, 22, 20 + bob, 74, 20 + bob, Hex(0x7A5230));

            // Chan lun + giay da
            O(c, 36 + sl / 2f, 18, 9f, 8f, 0xB88A58, 0x9A6C3C, 0x70482A, 0x4A2E1A);
            O(c, 60 + sr / 2f, 18, 9f, 8f, 0xB88A58, 0x9A6C3C, 0x70482A, 0x4A2E1A);
            O(c, 35 + sl / 2f, 11, 10f, 5.5f, 0x7A4E2C, 0x5E3A20, 0x452A16, 0x2C1A0E);
            O(c, 61 + sr / 2f, 11, 10f, 5.5f, 0x7A4E2C, 0x5E3A20, 0x452A16, 0x2C1A0E);

            // Than: lung gu phu long nau
            O(c, 48, 38 + bob, 25f, 21f, 0xD8A468, 0xB67C42, 0x8A5A2C, 0x5E3A1C);
            // dam long ria vai
            for (int i = 0; i < 7; i++)
            {
                float fx = 28f + i * 6.6f;
                c.TriInk(fx - 3.5f, 22 + bob, fx + 3.5f, 22 + bob, fx, 14 + bob + (i % 2) * 2, Hex(0x8A5A2C), Ink);
            }
            // giap nguc dong vang
            O(c, 51, 41 + bob, 14f, 12f, 0xFFF0A0, 0xEDC24E, 0xC48A22, 0x8A5A12);
            Dot(c, 51, 41 + bob, 3.6f, 0xFFFFE0, 0xF4D060, 0x9A6A18);
            for (int i = 0; i < 4; i++) Dot(c, 41f + i * 6.4f, 49 + bob + (i == 1 || i == 2 ? 1 : 0), 1.6f, 0xFFF6C0, 0xE0A834, 0x8A5A12);
            // dai lung
            c.Line(26, 27 + bob, 70, 27 + bob, Hex(0x4A2E1A), 5);
            Dot(c, 48, 27 + bob, 4.4f, 0xFFF3A0, 0xE0A834, 0x8A5A12);

            // Tay phai
            c.LimbInk(70, 52 + bob, 79, 38 + bob, 9, Hex(0x9A6C3C), Ink);
            O(c, 79, 36 + bob, 6.5f, 6.5f, 0xF0C898, 0xD6A070, 0xB07C4C, 0x7A5030);

            // Vai giap long + dinh vang (trai/phai)
            O(c, 27, 54 + bob, 12f, 9.5f, 0xB07A44, 0x8E5E30, 0x6A4422, 0x45290F);
            O(c, 69, 54 + bob, 12f, 9.5f, 0xB07A44, 0x8E5E30, 0x6A4422, 0x45290F);
            Dot(c, 24, 57 + bob, 2.2f, 0xFFF3A0, 0xE0A834, 0x8A5A12);
            Dot(c, 72, 57 + bob, 2.2f, 0xFFF3A0, 0xE0A834, 0x8A5A12);

            // Dau + mu xuong (mu dat CAO de lo mat)
            if (!back)
            {
                O(c, 48, 62 + bob, 13.5f, 11.5f, 0xF6D2A4, 0xDDAA78, 0xB88050, 0x825632);
                // rau do nau
                O(c, 48, 53 + bob, 11f, 8.5f, 0xE0743A, 0xC25226, 0x93381A, 0x5E2210);
                c.TriInk(41, 49 + bob, 55, 49 + bob, 48, 41 + bob, Hex(0x93381A), Ink);
                // mat + long may
                c.Rect(38, 62 + bob, 44, 66 + bob, Hex(0xFFFFFF), false);
                c.Rect(52, 62 + bob, 58, 66 + bob, Hex(0xFFFFFF), false);
                c.Rect(40, 62 + bob, 43, 65 + bob, Hex(0x2A1810), false);
                c.Rect(53, 62 + bob, 56, 65 + bob, Hex(0x2A1810), false);
                c.Line(36, 69 + bob, 45, 66 + bob, Hex(0x3A2210), 2, false);
                c.Line(60, 69 + bob, 51, 66 + bob, Hex(0x3A2210), 2, false);
                c.Rect(46, 56 + bob, 50, 58 + bob, Hex(0x5A1C10), false);
            }
            else
            {
                O(c, 48, 62 + bob, 13.5f, 11.5f, 0xB07A44, 0x8E5E30, 0x6A4422, 0x45290F);
            }
            // Mu giap xuong/kem
            O(c, 48, 75 + bob, 15.5f, 8.5f, 0xFFFBEA, 0xF3E6C4, 0xD2BD90, 0x9A845A);
            c.Rect(35, 68 + bob, 61, 70 + bob, Hex(0xD2BD90), true);
            Dot(c, 48, 75 + bob, 3.2f, 0xFFF3A0, 0xE0A834, 0x8A5A12);
            // Sung cong 2 ben
            Horn(c, 36, 76 + bob, 25, 78 + bob, 20, 91 + bob, 5, 0xF3E6C4, 0xFFFFFF);
            Horn(c, 60, 76 + bob, 71, 78 + bob, 76, 91 + bob, 5, 0xF3E6C4, 0xFFFFFF);

            // Tay trai cam chuy (ve SAU CUNG de chuy luon hien ro phia truoc)
            c.LimbInk(27, 52 + bob, R(hx), R(hy), 9, Hex(0x9A6C3C), Ink);
            O(c, hx, hy, 6.5f, 6.5f, 0xF0C898, 0xD6A070, 0xB07C4C, 0x7A5030);
            c.LimbInk(R(hx), R(hy), R(tx), R(ty), 6, Hex(0x8A5A2C), Ink);
            c.Line(R(hx) - 1, R(hy) + 2, R(tx) - 1, R(ty) - 2, Hex(0xC08A50), 1, false);
            O(c, tx, ty + 3, 8.5f, 10f, 0xC8985C, 0xA8743A, 0x7E5028, 0x55341A);
            Spike(c, tx - 8, ty + 4, -1f, 0.4f, 6f, 2.2f, 0xE8E0C8);
            Spike(c, tx + 8, ty + 4, 1f, 0.4f, 6f, 2.2f, 0xE8E0C8);
            Spike(c, tx, ty + 12, 0f, 1f, 6f, 2.2f, 0xE8E0C8);

            if (bst > 0.5f)
            {
                c.Ring(14f, 13f, 30f, 7f, 3.2f, Hex(0xFFB050));
                c.Ring(14f, 13f, 20f, 5f, 2.4f, Hex(0xFFF0A0));
                c.Glow(14f, 18f, 26f, 18f, new Color(1f, 0.6f, 0.2f, 0.65f));
            }
        }

        // =====================================================================
        // BOSS 2 (Map 2 - Thao Nguyen Vang): TUONG GIAP DO - tay to beo, bung tron do cam co dinh, vai giap ngà gai nhon, dau nho mu xam
        // =====================================================================
        static void DrawBoss02_CrimsonBrute(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);
            c.Shadow(48f, 10f, 36f, 10f);

            // Tu the nam dam: 2 nam dam nang cao roi dap xuong
            float lift = 0f;
            if (frame == 4) lift = 12f; else if (frame == 5) lift = 24f; else if (frame == 6) lift = -10f; else if (frame == 7) lift = -2f;
            if (chg > 0.1f) c.Glow(48f, 40f, 44f * chg, 36f * chg, new Color(1f, 0.3f, 0.1f, 0.4f * chg));

            // Chan ngan + giay xam thep
            O(c, 33 + sl / 2f, 15, 10f, 9f, 0xA8B4C0, 0x8090A0, 0x5C6A78, 0x38424E);
            O(c, 63 + sr / 2f, 15, 10f, 9f, 0xA8B4C0, 0x8090A0, 0x5C6A78, 0x38424E);
            c.Rect(26 + sl / 2, 8, 41 + sl / 2, 11, Hex(0x38424E), true);
            c.Rect(56 + sr / 2, 8, 71 + sr / 2, 11, Hex(0x38424E), true);

            // Bung tron to do cam
            O(c, 48, 36 + bob, 28f, 24f, 0xFFA878, 0xF26A3C, 0xC83A24, 0x8A2018);
            // vien giap quanh bung + dinh tan
            c.Ring(48f, 36f + bob, 25f, 21f, 2.6f, Hex(0x7A1C14), true);
            for (int i = 0; i < 9; i++)
            {
                float a = 3.4f + i * 0.34f;
                Dot(c, 48f + Mathf.Cos(a) * 23f, 36f + bob + Mathf.Sin(a) * 19f, 1.7f, 0xFFF3C0, 0xE8C060, 0x8A6A20);
            }
            // tam bung sang
            O(c, 50, 34 + bob, 14f, 11f, 0xFFD2B0, 0xFF9468, 0xE8542C, 0xB03018);
            // dai/that lung do dam
            c.Line(22, 26 + bob, 74, 26 + bob, Hex(0x6A1810), 5);
            Dot(c, 48, 26 + bob, 4.6f, 0xFFF0B0, 0xE0A834, 0x8A5A12);

            // Canh tay phai/trai: to tron do, nam dam giap thep
            float aL = 12f + lift, aR = 12f + lift;
            c.LimbInk(24, 54 + bob, 13, R(34 + aL), 12, Hex(0xE8542C), Ink);
            c.LimbInk(72, 54 + bob, 83, R(34 + aR), 12, Hex(0xE8542C), Ink);
            O(c, 12, 32 + aL, 9.5f, 9f, 0xE0E8F0, 0xB4C2CE, 0x8494A4, 0x56626E);
            O(c, 84, 32 + aR, 9.5f, 9f, 0xE0E8F0, 0xB4C2CE, 0x8494A4, 0x56626E);
            c.Rect(7, 38 + R(aL), 17, 40 + R(aL), Hex(0xCBA24A), true);
            c.Rect(79, 38 + R(aR), 89, 40 + R(aR), Hex(0xCBA24A), true);

            // Vai giap nga voi gai nhon
            O(c, 24, 58 + bob, 15f, 12f, 0xFFFFF4, 0xF2E8CE, 0xCFC09A, 0x9C8C68);
            O(c, 72, 58 + bob, 15f, 12f, 0xFFFFF4, 0xF2E8CE, 0xCFC09A, 0x9C8C68);
            Spike(c, 14, 64 + bob, -1f, 1.2f, 12f, 3.2f, 0xFAF2DC);
            Spike(c, 22, 69 + bob, -0.2f, 1f, 13f, 3.4f, 0xFAF2DC);
            Spike(c, 30, 68 + bob, 0.6f, 1f, 11f, 3.0f, 0xFAF2DC);
            Spike(c, 82, 64 + bob, 1f, 1.2f, 12f, 3.2f, 0xFAF2DC);
            Spike(c, 74, 69 + bob, 0.2f, 1f, 13f, 3.4f, 0xFAF2DC);
            Spike(c, 66, 68 + bob, -0.6f, 1f, 11f, 3.0f, 0xFAF2DC);

            // Dau nho + mu giap xam
            if (!back)
            {
                O(c, 48, 66 + bob, 9.5f, 8.5f, 0xE8B890, 0xC89868, 0x9A6C44, 0x6A4628);
                c.Rect(43, 66 + bob, 46, 69 + bob, Hex(0xFFFFFF), false);
                c.Rect(51, 66 + bob, 54, 69 + bob, Hex(0xFFFFFF), false);
                c.Rect(44, 66 + bob, 45, 68 + bob, Hex(0xC8281C), false);
                c.Rect(52, 66 + bob, 53, 68 + bob, Hex(0xC8281C), false);
                c.Rect(45, 61 + bob, 51, 62 + bob, Hex(0x3A1C10), false);
            }
            else
            {
                O(c, 48, 66 + bob, 9.5f, 8.5f, 0xA8B4C0, 0x8090A0, 0x5C6A78, 0x38424E);
            }
            O(c, 48, 72 + bob, 11f, 8f, 0xE8EEF4, 0xB8C4CC, 0x8896A2, 0x5A6672);
            c.Rect(38, 66 + bob, 58, 68 + bob, Hex(0x5A6672), true);
            Spike(c, 48, 78 + bob, 0f, 1f, 8f, 3f, 0xB8C4CC);
            Dot(c, 48, 74 + bob, 2.2f, 0xFFF3A0, 0xE0A834, 0x8A5A12);

            if (bst > 0.5f)
            {
                c.Ring(48f, 11f, 38f, 8f, 3.4f, Hex(0xFFB060));
                c.Ring(48f, 11f, 26f, 6f, 2.6f, Hex(0xFFF0B0));
                c.Glow(48f, 15f, 34f, 14f, new Color(1f, 0.55f, 0.2f, 0.65f));
            }
        }

        // =====================================================================
        // BOSS 3 (Map 3 - Thung Lung Bang): QUAI TUYET KHONG LO - long trang day, mu giap trang co sung, goggles nau, vai long khong lo
        // =====================================================================
        static void DrawBoss03_SnowYeti(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);
            c.Shadow(48f, 10f, 36f, 10f);
            if (chg > 0.1f) c.Glow(48f, 40f, 44f * chg, 36f * chg, new Color(0.5f, 0.85f, 1f, 0.5f * chg));

            float lift = 0f;
            if (frame == 4) lift = 10f; else if (frame == 5) lift = 24f; else if (frame == 6) lift = -12f; else if (frame == 7) lift = -2f;

            // Chan long + giay da nau
            O(c, 34 + sl / 2f, 17, 11f, 9.5f, 0xFFFFFF, 0xEEF4FA, 0xC6D6E8, 0x8EA4C0);
            O(c, 62 + sr / 2f, 17, 11f, 9.5f, 0xFFFFFF, 0xEEF4FA, 0xC6D6E8, 0x8EA4C0);
            O(c, 34 + sl / 2f, 10, 11f, 5f, 0xA87A4C, 0x86593A, 0x5E3C24, 0x3A2214);
            O(c, 62 + sr / 2f, 10, 11f, 5f, 0xA87A4C, 0x86593A, 0x5E3C24, 0x3A2214);

            // Than long xu
            O(c, 48, 38 + bob, 27f, 23f, 0xFFFFFF, 0xF0F6FC, 0xC8D8EA, 0x8EA4C0);
            // long bung xu (cac cum long tron nho, khong dung tam giac de khong giong rang)
            for (int i = 0; i < 6; i++) O(c, 30f + i * 7.2f, 22f + bob + (i % 2) * 2f, 4.6f, 4f, 0xFFFFFF, 0xF0F6FC, 0xC8D8EA, 0x8EA4C0);
            // dai da cheo nguc + khoa
            c.Line(28, 56 + bob, 68, 26 + bob, Hex(0x7A4E2C), 5);
            c.Line(68, 56 + bob, 28, 26 + bob, Hex(0x6A4224), 5);
            Dot(c, 48, 41 + bob, 4.8f, 0xFFF3A0, 0xE0A834, 0x8A5A12);

            // Canh tay long khong lo
            float aL = 10f + lift, aR = 10f + lift;
            c.LimbInk(22, 56 + bob, 11, R(34 + aL), 14, Hex(0xEEF4FA), Ink);
            c.LimbInk(74, 56 + bob, 85, R(34 + aR), 14, Hex(0xEEF4FA), Ink);
            O(c, 10, 30 + aL, 10.5f, 10f, 0xFFFFFF, 0xEEF4FA, 0xC6D6E8, 0x8EA4C0);
            O(c, 86, 30 + aR, 10.5f, 10f, 0xFFFFFF, 0xEEF4FA, 0xC6D6E8, 0x8EA4C0);
            // dai co tay nau
            c.Line(4, R(36 + aL), 16, R(36 + aL), Hex(0x7A4E2C), 4);
            c.Line(80, R(36 + aR), 92, R(36 + aR), Hex(0x7A4E2C), 4);
            // moong bang
            c.TriInk(4, R(22 + aL), 8, R(24 + aL), 3, R(15 + aL), Hex(0x9AE0FF), Ink);
            c.TriInk(92, R(22 + aR), 88, R(24 + aR), 93, R(15 + aR), Hex(0x9AE0FF), Ink);

            // Vai long to
            O(c, 25, 58 + bob, 15f, 12.5f, 0xFFFFFF, 0xF4F8FC, 0xCEDCEC, 0x92A8C4);
            O(c, 71, 58 + bob, 15f, 12.5f, 0xFFFFFF, 0xF4F8FC, 0xCEDCEC, 0x92A8C4);
            // Mu giap trang (ve truoc, dat cao) roi moi ve mat o phia truoc de lo kinh
            O(c, 48, 76 + bob, 14f, 8.5f, 0xFFFFFF, 0xF4F8FC, 0xD0DEEE, 0x98AECA);
            Horn(c, 36, 77 + bob, 27, 79 + bob, 23, 91 + bob, 5, 0xEEF4FA, 0xFFFFFF);
            Horn(c, 60, 77 + bob, 69, 79 + bob, 73, 91 + bob, 5, 0xEEF4FA, 0xFFFFFF);
            if (!back)
            {
                O(c, 48, 65 + bob, 12.5f, 10.5f, 0xC8E8F8, 0x9CCBE4, 0x6A9CC0, 0x436E92);
                // goggles nau: 2 mat kinh tron lo ro
                O(c, 41, 68 + bob, 5.8f, 5.8f, 0xB8E8FF, 0x6AB8E8, 0x8A5A32, 0x4A2E1A);
                O(c, 55, 68 + bob, 5.8f, 5.8f, 0xB8E8FF, 0x6AB8E8, 0x8A5A32, 0x4A2E1A);
                Dot(c, 41, 68 + bob, 2.4f, 0xFFFFFF, 0x9CE0FF, 0x4A8CB8);
                Dot(c, 55, 68 + bob, 2.4f, 0xFFFFFF, 0x9CE0FF, 0x4A8CB8);
                c.Rect(46, 68 + bob, 50, 69 + bob, Hex(0x4A2E1A), true);
                c.Line(30, 69 + bob, 36, 69 + bob, Hex(0x6A4228), 2, false);
                c.Line(60, 69 + bob, 66, 69 + bob, Hex(0x6A4228), 2, false);
                // mom + rang
                c.Rect(43, 58 + bob, 53, 60 + bob, Hex(0x2A1830), false);
                c.Rect(44, 60 + bob, 45, 61 + bob, Hex(0xFFFFFF), false);
                c.Rect(51, 60 + bob, 52, 61 + bob, Hex(0xFFFFFF), false);
            }
            else
            {
                O(c, 48, 65 + bob, 12.5f, 10.5f, 0xF4F8FC, 0xD8E6F4, 0xAAC0DA, 0x7890B0);
                c.Line(34, 68 + bob, 62, 68 + bob, Hex(0x8A5A32), 3);
            }

            if (bst > 0.5f)
            {
                c.Ring(48f, 11f, 38f, 8f, 3.4f, Hex(0xA8E8FF));
                c.Ring(48f, 11f, 25f, 6f, 2.6f, Hex(0xFFFFFF));
                for (int i = 0; i < 6; i++)
                {
                    float sx = 14f + i * 13.5f;
                    c.TriInk(sx - 3, 12, sx + 3, 12, sx, 24 + (i % 2) * 6, Hex(0xB8ECFF), Ink);
                }
                c.Glow(48f, 15f, 36f, 14f, new Color(0.6f, 0.9f, 1f, 0.65f));
            }
        }

        // =====================================================================
        // BOSS 4 (Map 4 - Rung Bong Toi): DAI PHAP SU BONG TOI - cao gay ao choang tim dai, gac huou, nang luong xanh lam, vai gai
        // =====================================================================
        static void DrawBoss04_ShadowArchmage(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);
            bob = bob / 2 + 1;   // phap su troi nhe (khong dam chan)
            c.Shadow(48f, 9f, 26f, 8f);

            float orbR = 4f + chg * 5f + bst * 3f;
            if (chg > 0.1f || bst > 0.1f) c.Glow(22f, 62f + bob, 28f, 28f, new Color(0.3f, 0.7f, 1f, 0.5f * Mathf.Max(chg, bst)));

            // Ao choang dai (hinh thang rong o duoi): 2 tam giac + than
            c.TriInk(48, 70 + bob, 16 + sl / 3, 8, 80 + sr / 3, 8, Hex(0x3C1C6A), Ink);
            c.Tri(48, 66 + bob, 22 + sl / 3, 11, 74 + sr / 3, 11, Hex(0x5E2F9A));
            c.Tri(44, 64 + bob, 28 + sl / 3, 14, 52, 14, Hex(0x7A44BC));
            // ria ao + hoa van vang
            c.Line(18 + sl / 3, 9, 78 + sr / 3, 9, Hex(0xD8B04A), 2, false);
            for (int i = 0; i < 5; i++) c.Rect(24 + i * 11, 18 + bob / 2, 26 + i * 11, 20 + bob / 2, Hex(0xE8C860), false);

            // Than tren + that lung
            O(c, 48, 52 + bob, 14f, 14f, 0xB890F8, 0x8650C8, 0x5E2F9A, 0x3C1C6A);
            c.Line(34, 40 + bob, 62, 40 + bob, Hex(0xD8B04A), 4);
            Dot(c, 48, 40 + bob, 4.2f, 0x9CF0FF, 0x38B4F0, 0x1C6AA8);

            // Vai gai (2 ben)
            O(c, 31, 60 + bob, 8.5f, 7f, 0x7A44BC, 0x5E2F9A, 0x44207A, 0x2C124E);
            O(c, 65, 60 + bob, 8.5f, 7f, 0x7A44BC, 0x5E2F9A, 0x44207A, 0x2C124E);
            Spike(c, 26, 64 + bob, -0.7f, 1f, 11f, 3f, 0x9A6AD8);
            Spike(c, 34, 66 + bob, 0f, 1f, 12f, 3f, 0x9A6AD8);
            Spike(c, 70, 64 + bob, 0.7f, 1f, 11f, 3f, 0x9A6AD8);
            Spike(c, 62, 66 + bob, 0f, 1f, 12f, 3f, 0x9A6AD8);

            // Tay ao rong + qua cau nang luong xanh lam
            float lx = 24f, ly = 48f + bob;
            float rx = 74f, ry = 50f + bob;
            if (frame == 4) { ly += 8f; ry += 8f; }
            else if (frame == 5) { ly += 20f; ry += 20f; lx -= 3f; rx += 3f; }
            else if (frame == 6) { ly += 12f; ry += 12f; lx -= 8f; rx += 8f; }
            c.LimbInk(34, 54 + bob, R(lx), R(ly), 9, Hex(0x5E2F9A), Ink);
            c.LimbInk(62, 54 + bob, R(rx), R(ry), 9, Hex(0x5E2F9A), Ink);
            O(c, lx, ly, 5.5f, 5.5f, 0xE0D0FF, 0xB89AF0, 0x8A66D0, 0x5E3F9A);
            O(c, rx, ry, 5.5f, 5.5f, 0xE0D0FF, 0xB89AF0, 0x8A66D0, 0x5E3F9A);
            c.Glow(rx, ry + 4f, 11f, 11f, new Color(0.35f, 0.75f, 1f, 0.8f));
            O(c, rx, ry + 8f + bst * 3f, orbR, orbR, 0xE8FFFF, 0x7CE0FF, 0x34B0F0, 0x1C6AA8);

            // Gay phep ben trai: than go dai + ngoc xanh lam phat sang
            c.LimbInk(R(lx), 8, R(lx), 84 + bob, 3, Hex(0x5A3A24), Ink);
            Spike(c, lx - 6f, 76 + bob, -0.5f, 1f, 8f, 2f, 0x8A5A32);
            Spike(c, lx + 6f, 76 + bob, 0.5f, 1f, 8f, 2f, 0x8A5A32);
            c.Glow(lx, 88f + bob, 13f, 13f, new Color(0.35f, 0.75f, 1f, 0.8f));
            O(c, lx, 88f + bob, 5.5f, 5.5f, 0xE8FFFF, 0x7CE0FF, 0x34B0F0, 0x1C6AA8);

            // Dau + mu trum + gac huou
            if (!back)
            {
                O(c, 48, 70 + bob, 10f, 10.5f, 0xB890F8, 0x8650C8, 0x5E2F9A, 0x3C1C6A);
                O(c, 48, 69 + bob, 6.8f, 7.5f, 0x4A3A68, 0x30244A, 0x1E1432, 0x100A20);
                c.Rect(43, 69 + bob, 46, 71 + bob, Hex(0x7CE0FF), false);
                c.Rect(51, 69 + bob, 54, 71 + bob, Hex(0x7CE0FF), false);
                c.Put(44, 70 + bob, Hex(0xFFFFFF), false);
                c.Put(52, 70 + bob, Hex(0xFFFFFF), false);
            }
            else
            {
                O(c, 48, 70 + bob, 10f, 10.5f, 0x7A44BC, 0x5E2F9A, 0x44207A, 0x2C124E);
            }
            // gac huou phan nhanh
            int ax = 38, bx2 = 58;
            c.LimbInk(ax, 78 + bob, 30, 88 + bob, 3, Hex(0xE8D8A8), Ink);
            c.LimbInk(30, 88 + bob, 24, 92 + bob, 2, Hex(0xE8D8A8), Ink);
            c.LimbInk(31, 85 + bob, 36, 92 + bob, 2, Hex(0xE8D8A8), Ink);
            c.LimbInk(bx2, 78 + bob, 66, 88 + bob, 3, Hex(0xE8D8A8), Ink);
            c.LimbInk(66, 88 + bob, 72, 92 + bob, 2, Hex(0xE8D8A8), Ink);
            c.LimbInk(65, 85 + bob, 60, 92 + bob, 2, Hex(0xE8D8A8), Ink);

            if (bst > 0.5f)
            {
                c.Ring(48f, 50f + bob, 34f, 34f, 2.4f, Hex(0x7CE0FF));
                c.Ring(48f, 50f + bob, 22f, 22f, 2f, Hex(0xE8FFFF));
            }
        }

        // =====================================================================
        // BOSS 5 (Map 5 - Nui Lua): CHUA QUY GIAP DEN - giap den vien do cam, sung vang to, ao choang do, mat lua
        // =====================================================================
        static void DrawBoss05_BlackArmorDemon(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);
            c.Shadow(48f, 10f, 36f, 10f);
            if (chg > 0.1f) c.Glow(48f, 42f, 46f * chg, 38f * chg, new Color(1f, 0.35f, 0.08f, 0.55f * chg));

            float wx = 80f, wy = 52f;   // vi tri tay cam kiem
            float tipX = 84f, tipY = 90f;
            if (frame == 4) { wy = 60f; tipY = 94f; tipX = 80f; }
            else if (frame == 5) { wx = 72f; wy = 68f; tipX = 60f; tipY = 95f; }
            else if (frame == 6) { wx = 78f; wy = 36f; tipX = 90f; tipY = 70f; }
            else if (frame == 7) { wx = 80f; wy = 44f; tipX = 88f; tipY = 80f; }

            // Ao choang do phia sau
            c.TriInk(24, 62 + bob, 10, 12 + bob, 86, 12 + bob, Hex(0x7A1018), Ink);
            c.Tri(28, 60 + bob, 18, 15 + bob, 78, 15 + bob, Hex(0xC8281E));
            c.Tri(34, 58 + bob, 28, 18 + bob, 70, 18 + bob, Hex(0xE04030));

            // Chan giap den + giay vien cam
            O(c, 35 + sl / 2f, 18, 10f, 10f, 0x6A5A6A, 0x453A48, 0x2C2430, 0x181420);
            O(c, 61 + sr / 2f, 18, 10f, 10f, 0x6A5A6A, 0x453A48, 0x2C2430, 0x181420);
            c.Rect(26 + sl / 2, 8, 44 + sl / 2, 10, Hex(0xE86A1E), true);
            c.Rect(52 + sr / 2, 8, 70 + sr / 2, 10, Hex(0xE86A1E), true);

            // Than giap den
            O(c, 48, 40 + bob, 24f, 21f, 0x726272, 0x4A3E4E, 0x2E2634, 0x1A1522);
            // duong vien do cam tren giap
            c.Ring(48f, 40f + bob, 20f, 17f, 1.6f, Hex(0xE04A22), false);
            // loi lua o nguc
            O(c, 48, 42 + bob, 8f, 8.5f, 0xFFF0A0, 0xFFC040, 0xF2701A, 0xB03010);
            c.Glow(48f, 42f + bob, 15f, 15f, new Color(1f, 0.55f, 0.15f, 0.55f));
            // dai lung
            c.Line(26, 27 + bob, 70, 27 + bob, Hex(0x3A2430), 5);
            Dot(c, 48, 27 + bob, 4.2f, 0xFFF0A0, 0xF2A024, 0xA05A10);

            // Tay trai buong + tay phai cam kiem lua
            c.LimbInk(26, 54 + bob, 14, 36 + bob, 11, Hex(0x3A3040), Ink);
            O(c, 13, 33 + bob, 7.5f, 7.5f, 0x6A5A6A, 0x453A48, 0x2C2430, 0x181420);
            c.Rect(8, 36 + bob, 18, 37 + bob, Hex(0xE86A1E), false);
            c.LimbInk(70, 54 + bob, R(wx), R(wy) + bob / 2, 11, Hex(0x3A3040), Ink);
            O(c, wx, wy + bob / 2, 7.5f, 7.5f, 0x6A5A6A, 0x453A48, 0x2C2430, 0x181420);
            // kiem dai bung chay
            c.LimbInk(R(wx), R(wy), R(tipX), R(tipY), 4, Hex(0xC8D0D8), Ink);
            c.Line(R(wx), R(wy) + 1, R(tipX), R(tipY) + 1, Hex(0xFFFFFF), 1, false);
            c.Glow(tipX, tipY - 6f, 12f, 16f, new Color(1f, 0.5f, 0.1f, 0.65f));
            Spike(c, tipX, tipY, tipX - wx, tipY - wy, 7f, 2.4f, 0xFFD060);
            O(c, wx, wy - 1, 4f, 4f, 0xFFF0A0, 0xE8A030, 0xA05A10, 0x603008);

            // Vai gai khong lo
            O(c, 22, 59 + bob, 13.5f, 10.5f, 0x726272, 0x4A3E4E, 0x2E2634, 0x1A1522);
            O(c, 74, 59 + bob, 13.5f, 10.5f, 0x726272, 0x4A3E4E, 0x2E2634, 0x1A1522);
            Spike(c, 12, 64 + bob, -1f, 1f, 13f, 3.6f, 0x2E2634);
            Spike(c, 20, 69 + bob, -0.3f, 1f, 14f, 3.6f, 0x2E2634);
            Spike(c, 84, 64 + bob, 1f, 1f, 13f, 3.6f, 0x2E2634);
            Spike(c, 76, 69 + bob, 0.3f, 1f, 14f, 3.6f, 0x2E2634);
            c.Line(12, 58 + bob, 30, 66 + bob, Hex(0xE04A22), 2, false);
            c.Line(84, 58 + bob, 66, 66 + bob, Hex(0xE04A22), 2, false);

            // Dau + sung vang to
            if (!back)
            {
                O(c, 48, 67 + bob, 11.5f, 10.5f, 0x7A6A7A, 0x52465A, 0x342C3C, 0x1E1826);
                // mat lua + mieng
                c.Rect(40, 68 + bob, 45, 71 + bob, Hex(0xFF8A20), false);
                c.Rect(51, 68 + bob, 56, 71 + bob, Hex(0xFF8A20), false);
                c.Rect(41, 69 + bob, 44, 70 + bob, Hex(0xFFF0A0), false);
                c.Rect(52, 69 + bob, 55, 70 + bob, Hex(0xFFF0A0), false);
                c.Rect(43, 60 + bob, 53, 62 + bob, Hex(0xFF7A1A), false);
                c.Rect(45, 60 + bob, 46, 61 + bob, Hex(0x2A1820), false);
                c.Rect(50, 60 + bob, 51, 61 + bob, Hex(0x2A1820), false);
            }
            else
            {
                O(c, 48, 67 + bob, 11.5f, 10.5f, 0x726272, 0x4A3E4E, 0x2E2634, 0x1A1522);
            }
            Horn(c, 38, 73 + bob, 26, 74 + bob, 20, 90 + bob, 5, 0xF2C038, 0xFFF3A0);
            Horn(c, 58, 73 + bob, 70, 74 + bob, 76, 90 + bob, 5, 0xF2C038, 0xFFF3A0);
            O(c, 48, 76 + bob, 4f, 3.2f, 0xFFF0A0, 0xF2C038, 0xC48A22, 0x8A5A12);

            if (bst > 0.5f)
            {
                c.Ring(48f, 11f, 40f, 8f, 3.6f, Hex(0xFF7A20));
                c.Ring(48f, 11f, 28f, 6f, 2.6f, Hex(0xFFE070));
                for (int i = 0; i < 5; i++)
                {
                    float sx = 16f + i * 16f;
                    c.TriInk(sx - 4, 12, sx + 4, 12, sx, 26 + (i % 2) * 8, Hex(0xFF8A20), Ink);
                }
                c.Glow(48f, 16f, 40f, 16f, new Color(1f, 0.45f, 0.1f, 0.7f));
            }
        }
    }
}
