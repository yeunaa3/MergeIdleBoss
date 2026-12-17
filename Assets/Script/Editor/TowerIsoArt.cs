using System;
using System.Collections.Generic;
using MergeBoss.Core;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Bo sinh Thap HD Pixel-Art 48x48 phong cach Kingdom Rush & Empire Warriors TD:
    /// - Goc nhin 3/4 cao cheo (ro 3 mat sang / trung / toi + vien muc dam 1px + bong do tron duoi chan)
    /// - Hinh khoi day dan (chunky silhouette): 4 cot go goc, bia ngam do-trang, kiem bat cheo, thanh da rang cua,
    ///   Golem da co ngu cam, dai bac Big Bertha, lo dung nham, suoi bang vong mana, phao doi, Tesla 3 tang, thap Pha le!
    /// - Moi cap Thap (Tier 1..10) co du 8 FRAME ANIMATION tan cong (0..7) cuc ro net.
    /// - Kem be dat thap tron (SlotPad) phong cach Kingdom Rush (bai dat tron co bien go / bi khoa da).
    /// </summary>
    public static class TowerIsoArt
    {
        public const int Size = 48;
        public const int FrameCount = 8;

        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void ClearCache()
        {
            Cache.Clear();
        }

        static Color Hex(int rgb, float a = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);
        }

        sealed class Canvas48
        {
            public readonly Color32[] Px = new Color32[Size * Size];
            public readonly bool[] Solid = new bool[Size * Size];
            public readonly bool[] NoOutline = new bool[Size * Size];

            public void Put(int x, int y, Color c, bool outline = true)
            {
                if (x < 1 || y < 1 || x >= Size - 1 || y >= Size - 1) return;
                int idx = y * Size + x;
                if (c.a >= 0.99f)
                {
                    Px[idx] = c;
                    if (outline) Solid[idx] = true;
                    else NoOutline[idx] = true;
                }
                else if (c.a > 0.01f)
                {
                    Color dst = Px[idx];
                    float outA = c.a + dst.a * (1f - c.a);
                    if (outA > 0.001f)
                    {
                        Color blended = new Color(
                            (c.r * c.a + dst.r * dst.a * (1f - c.a)) / outA,
                            (c.g * c.a + dst.g * dst.a * (1f - c.a)) / outA,
                            (c.b * c.a + dst.b * dst.a * (1f - c.a)) / outA,
                            outA);
                        Px[idx] = blended;
                    }
                }
            }

            public void ShadowOval(float cx, float cy, float rx, float ry, float alpha = 0.44f)
            {
                Color sh = new Color(0.06f, 0.09f, 0.07f, alpha);
                for (int y = 0; y < Size; y++)
                {
                    for (int x = 0; x < Size; x++)
                    {
                        float dx = (x - cx) / rx;
                        float dy = (y - cy) / ry;
                        float d = dx * dx + dy * dy;
                        if (d <= 1f)
                        {
                            int idx = y * Size + x;
                            if (!Solid[idx] && !NoOutline[idx])
                            {
                                Color c = sh;
                                c.a = d > 0.72f ? alpha * 0.55f : alpha;
                                Put(x, y, c, false);
                            }
                        }
                    }
                }
            }

            public void Ellipse(float cx, float cy, float rx, float ry, Color c, bool outline = true)
            {
                int x0 = Mathf.Max(1, Mathf.FloorToInt(cx - rx - 1));
                int x1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cx + rx + 1));
                int y0 = Mathf.Max(1, Mathf.FloorToInt(cy - ry - 1));
                int y1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cy + ry + 1));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = (x - cx) / rx;
                        float dy = (y - cy) / ry;
                        if (dx * dx + dy * dy <= 1f) Put(x, y, c, outline);
                    }
            }

            /// <summary>Khoi cau 3D co anh sang tu tren-trai va bong toi duoi-phai (cuc dep cho Golem / da / qua cau).</summary>
            public void ShadedOrb(float cx, float cy, float rx, float ry, Color lt, Color mid, Color dk, bool outline = true)
            {
                int x0 = Mathf.Max(1, Mathf.FloorToInt(cx - rx - 1));
                int x1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cx + rx + 1));
                int y0 = Mathf.Max(1, Mathf.FloorToInt(cy - ry - 1));
                int y1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cy + ry + 1));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float nx = (x - cx) / rx;
                        float ny = (y - cy) / ry;
                        if (nx * nx + ny * ny > 1f) continue;
                        float light = -nx * 0.55f + ny * 0.55f;
                        Color c = light > 0.25f ? lt : (light < -0.22f ? dk : mid);
                        Put(x, y, c, outline);
                    }
            }

            public void Ring(float cx, float cy, float rx, float ry, float thickness, Color c)
            {
                for (int y = 1; y < Size - 1; y++)
                    for (int x = 1; x < Size - 1; x++)
                    {
                        float dx = (x - cx) / rx;
                        float dy = (y - cy) / ry;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        if (d >= 1f - thickness && d <= 1f) Put(x, y, c, false);
                    }
            }

            /// <summary>Khoi hop 3/4 Isometric (ro 3 mat + mach gach / van go + vien sang).</summary>
            public void IsoBox(int cx, int baseY, int leftW, int rightW, int depthY, int h,
                Color topCol, Color leftCol, Color rightCol, Color rimCol, bool brickPattern = false)
            {
                for (int dx = -leftW; dx <= 0; dx++)
                {
                    float t = (dx + leftW) / (float)Mathf.Max(1, leftW);
                    int yBot = baseY + Mathf.RoundToInt((1f - t) * depthY);
                    for (int dy = 0; dy < h; dy++)
                    {
                        Color c = leftCol;
                        if (dy == h - 1) c = rimCol;
                        else if (dy == 0) c = Color.Lerp(leftCol, rightCol, 0.35f);
                        else if (brickPattern && ((dy % 4 == 0) || (((dx + (dy / 4) * 3) & 3) == 0 && dy % 4 != 3)))
                            c = Color.Lerp(leftCol, rightCol, 0.38f);
                        else if (dx == -leftW || dx == -leftW + 1) c = Color.Lerp(leftCol, Color.white, 0.14f);
                        Put(cx + dx, yBot + dy, c);
                    }
                }
                for (int dx = 1; dx <= rightW; dx++)
                {
                    float t = dx / (float)Mathf.Max(1, rightW);
                    int yBot = baseY + Mathf.RoundToInt(t * depthY);
                    for (int dy = 0; dy < h; dy++)
                    {
                        Color c = rightCol;
                        if (dy == h - 1) c = Color.Lerp(rimCol, rightCol, 0.45f);
                        else if (brickPattern && ((dy % 4 == 0) || (((dx + (dy / 4) * 3) & 3) == 0 && dy % 4 != 3)))
                            c = Color.Lerp(rightCol, Color.black, 0.25f);
                        Put(cx + dx, yBot + dy, c);
                    }
                }
                int topCenterY = baseY + h + depthY;
                for (int dy = -depthY; dy <= depthY; dy++)
                {
                    float frac = 1f - Mathf.Abs(dy) / (float)Mathf.Max(1, depthY);
                    int xl = -Mathf.RoundToInt(leftW * frac);
                    int xr = Mathf.RoundToInt(rightW * frac);
                    for (int dx = xl; dx <= xr; dx++)
                    {
                        Color c = topCol;
                        if (dx < 0 && dy > 0) c = Color.Lerp(topCol, Color.white, 0.14f);
                        else if (dx > 0 && dy < 0) c = Color.Lerp(topCol, rightCol, 0.20f);
                        if (brickPattern && (dx + dy) % 5 == 0) c = Color.Lerp(c, rightCol, 0.12f);
                        Put(cx + dx, topCenterY + dy, c);
                    }
                }
            }

            /// <summary>Khoi tru tron 3/4 (co vien van go/da & shading 3 bac muot ma).</summary>
            public void IsoCylinder(int cx, int baseY, float rx, float ry, int h,
                Color topCol, Color litCol, Color midCol, Color darkCol, bool planks = false, bool stones = false)
            {
                for (int dy = 0; dy < h; dy++)
                {
                    for (int dx = -Mathf.CeilToInt(rx); dx <= Mathf.CeilToInt(rx); dx++)
                    {
                        float nx = dx / rx;
                        if (Mathf.Abs(nx) > 1f) continue;
                        int yOff = -Mathf.RoundToInt(Mathf.Sqrt(Mathf.Max(0f, 1f - nx * nx)) * ry);
                        int py = baseY + dy + yOff;
                        Color c = nx < -0.22f ? litCol : (nx > 0.30f ? darkCol : midCol);
                        if (planks && Mathf.Abs(dx) % 4 == 0) c = Color.Lerp(c, darkCol, 0.42f);
                        if (stones && (dy % 4 == 0 || ((dx + (dy / 4) * 3) % 5 == 0))) c = Color.Lerp(c, darkCol, 0.35f);
                        if (dy == 0) c = Color.Lerp(c, darkCol, 0.30f);
                        Put(cx + dx, py, c);
                    }
                }
                Ellipse(cx, baseY + h, rx, ry, topCol);
                // Rim sang mep truoc-trai
                for (int dx = -Mathf.FloorToInt(rx * 0.85f); dx <= Mathf.FloorToInt(rx * 0.2f); dx++)
                {
                    float nx = dx / rx;
                    int yOff = -Mathf.RoundToInt(Mathf.Sqrt(Mathf.Max(0f, 1f - nx * nx)) * ry);
                    Put(cx + dx, baseY + h + yOff, Color.Lerp(topCol, Color.white, 0.24f));
                }
            }

            /// <summary>Ve ong/nong phao day 3D theo doan thang voi shading sang-toi.</summary>
            public void Tube(int x0, int y0, int x1, int y1, float radius, Color lt, Color mid, Color dk, bool outline = true)
            {
                int steps = Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) * 2 + 1;
                for (int i = 0; i <= steps; i++)
                {
                    float t = i / (float)steps;
                    float cx = Mathf.Lerp(x0, x1, t);
                    float cy = Mathf.Lerp(y0, y1, t);
                    ShadedOrb(cx, cy, radius, radius, lt, mid, dk, outline);
                }
            }

            public void Line(int x0, int y0, int x1, int y1, Color c, int thick = 1, bool outline = true)
            {
                int dx = Mathf.Abs(x1 - x0);
                int dy = Mathf.Abs(y1 - y0);
                int sx = x0 < x1 ? 1 : -1;
                int sy = y0 < y1 ? 1 : -1;
                int err = dx - dy;
                while (true)
                {
                    if (thick <= 1) Put(x0, y0, c, outline);
                    else
                    {
                        for (int oy = 0; oy < thick; oy++)
                            for (int ox = 0; ox < thick; ox++)
                                Put(x0 + ox, y0 + oy, c, outline);
                    }
                    if (x0 == x1 && y0 == y1) break;
                    int e2 = 2 * err;
                    if (e2 > -dy) { err -= dy; x0 += sx; }
                    if (e2 < dx) { err += dx; y0 += sy; }
                }
            }

            public void Rect(int x0, int y0, int x1, int y1, Color c, bool outline = true)
            {
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                        Put(x, y, c, outline);
            }

            public void Star(int cx, int cy, int r, Color core, Color ray)
            {
                for (int i = -r; i <= r; i++)
                {
                    Put(cx + i, cy, Mathf.Abs(i) <= 1 ? core : ray, false);
                    Put(cx, cy + i, Mathf.Abs(i) <= 1 ? core : ray, false);
                }
                int d = Mathf.Max(1, r - 1);
                for (int i = -d; i <= d; i++)
                {
                    Put(cx + i, cy + i, Mathf.Abs(i) <= 1 ? core : ray, false);
                    Put(cx + i, cy - i, Mathf.Abs(i) <= 1 ? core : ray, false);
                }
                Put(cx, cy, Color.white, false);
            }

            public void ApplyOutline(Color ink)
            {
                var outPx = (Color32[])Px.Clone();
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        int idx = y * Size + x;
                        if (Solid[idx] || NoOutline[idx]) continue;
                        bool adj = (x > 0 && Solid[idx - 1])
                            || (x < Size - 1 && Solid[idx + 1])
                            || (y > 0 && Solid[idx - Size])
                            || (y < Size - 1 && Solid[idx + Size]);
                        if (adj) outPx[idx] = ink;
                    }
                Array.Copy(outPx, Px, Px.Length);
            }
        }

        /// <summary>Cac thap tach rieng DE CO DINH + DAU/NHAN VAT QUAY 4 HUONG: T1, T2, T3, T5 (Phu thuy), T7 (Tien Bang), T8 (Xa thu Trang).
        /// Con T4 (Golem Da), T6 (Nguoi Lua), T9 (Tesla), T10 (Pha Le) la nguyen khoi quay 4 huong!</summary>
        public static bool IsSplitTower(int tier)
        {
            return tier == 1 || tier == 2 || tier == 3 || tier == 5 || tier == 7 || tier == 8;
        }

        /// <summary>Xuat phan DE THAP CO DINH (khong bao gio lat nguoc thang/cua/bia ngam khi nhin 4 huong!).</summary>
        public static Sprite TowerBase(int tier)
        {
            tier = Mathf.Clamp(tier, 1, GameBalance.MaxTier);
            if (!IsSplitTower(tier)) return TowerFrame(tier, 0, false);
            string key = "ew_tbase_" + tier;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new Canvas48();
            DrawSplitParts(c, tier, 0, false, drawBase: true, drawTop: false);
            c.ApplyOutline(Hex(0x1D1626));
            Sprite s = BuildSprite(c.Px);
            Cache[key] = s;
            return s;
        }

        /// <summary>Xuat RIENG PHAN TREN (No / May ban da / Phu thuy / Tien Bang / 2 Xa thu) de xoay 4 huong doc lap tren De Co Dinh!</summary>
        public static Sprite TowerTopFrame(int tier, int frame, bool backView)
        {
            tier = Mathf.Clamp(tier, 1, GameBalance.MaxTier);
            frame = ((frame % FrameCount) + FrameCount) % FrameCount;
            if (!IsSplitTower(tier)) return TowerFrame(tier, frame, backView);

            string key = "ew_ttop_" + tier + (backView ? "_b" : "_f") + frame;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new Canvas48();
            DrawSplitParts(c, tier, frame, backView, drawBase: false, drawTop: true);
            c.ApplyOutline(Hex(0x1D1626));
            Sprite s = BuildSprite(c.Px);
            Cache[key] = s;
            return s;
        }

        /// <summary>Xuat anh GHEP HOAN CHINH (De + Dau) cho Ghost keo-tha, Preview, va cac thap nguyen khoi (T4, T6, T9, T10).</summary>
        public static Sprite TowerFrame(int tier, int frame, bool backView = false)
        {
            tier = Mathf.Clamp(tier, 1, GameBalance.MaxTier);
            frame = ((frame % FrameCount) + FrameCount) % FrameCount;
            string key = "ew_tfull_" + tier + (backView ? "_b" : "_f") + frame;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new Canvas48();
            DrawSplitParts(c, tier, frame, backView, drawBase: true, drawTop: true);
            c.ApplyOutline(Hex(0x1D1626));
            Sprite s = BuildSprite(c.Px);
            Cache[key] = s;
            return s;
        }

        static void DrawSplitParts(Canvas48 c, int tier, int frame, bool backView, bool drawBase, bool drawTop)
        {
            switch (tier)
            {
                case 1: DrawTier1RangerStump(c, frame, backView, drawBase, drawTop); break;
                case 2: DrawTier2TimberFort(c, frame, backView, drawBase, drawTop); break;
                case 3: DrawTier3CitadelCatapult(c, frame, backView, drawBase, drawTop); break;
                case 4: DrawTier4RockGolem(c, frame, backView); break;
                case 5: DrawTier5ArcaneWizardTower(c, frame, backView, drawBase, drawTop); break;
                case 6: DrawTier6AncientOfFire(c, frame, backView); break;
                case 7: DrawTier7IcePriestess(c, frame, backView, drawBase, drawTop); break;
                case 8: DrawTier8HuntersOfMoon(c, frame, backView, drawBase, drawTop); break;
                case 9: DrawTier9TeslaStorm(c, frame, backView); break;
                default: DrawTier10ArcaneCitadel(c, frame, backView); break;
            }
        }

        /// <summary>Be dat thap tron (mo san) giong y het bai dat vang co bien bao xay thap trong Kingdom Rush!</summary>
        public static Sprite SlotPadOpen()
        {
            const string key = "kr_slot_open";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new Canvas48();
            // Vien co xanh quanh bai dat
            c.Ellipse(24f, 18f, 21f, 12.5f, Hex(0x3E7D2B), false);
            c.Ellipse(24f, 19f, 19.5f, 11.2f, Hex(0x9E7B3A));
            c.Ellipse(24f, 20f, 18f, 9.8f, Hex(0xE8C96D));
            c.Ellipse(23f, 21f, 14f, 7.2f, Hex(0xF5DD8E), false);
            // Vai vien da nho quanh bo bai dat
            c.ShadedOrb(8f, 16f, 2.4f, 1.8f, Hex(0xD8D2C5), Hex(0xA6A096), Hex(0x6E6A63));
            c.ShadedOrb(40f, 17f, 2.2f, 1.6f, Hex(0xD8D2C5), Hex(0xA6A096), Hex(0x6E6A63));
            c.ShadedOrb(14f, 10f, 1.8f, 1.3f, Hex(0xD8D2C5), Hex(0xA6A096), Hex(0x6E6A63));
            // Bien go nho cam giua bai (y het Kingdom Rush!)
            c.ShadowOval(25f, 18f, 4.5f, 2.0f, 0.3f);
            c.Rect(23, 18, 25, 25, Hex(0x8C5226));
            c.Rect(18, 24, 30, 31, Hex(0xD99B5A));
            c.Rect(19, 25, 29, 30, Hex(0xF2C98A));
            c.Line(21, 27, 27, 27, Hex(0x8C5226)); // hinh cay bua/xay dung tren bien
            c.Rect(23, 26, 25, 29, Hex(0x8C5226));
            c.ApplyOutline(Hex(0x241B2E));
            Sprite s = BuildSprite(c.Px);
            Cache[key] = s;
            return s;
        }

        /// <summary>Be dat thap bi khoa (bai da xam + rao go chan).</summary>
        public static Sprite SlotPadLocked()
        {
            const string key = "kr_slot_locked";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new Canvas48();
            c.Ellipse(24f, 18f, 20.5f, 12f, Hex(0x2B3028), false);
            c.Ellipse(24f, 19f, 19f, 10.8f, Hex(0x635E5A));
            c.Ellipse(24f, 20f, 17f, 9.2f, Hex(0x87807A));
            // Hang rao go chan cheo
            c.Line(12, 16, 36, 24, Hex(0x6E3E19), 3);
            c.Line(12, 24, 36, 16, Hex(0x8C5226), 3);
            c.ApplyOutline(Hex(0x1D1626));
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

        // =====================================================================
        // TIER 1: Ranger Tree-Stump Ballista (TACH RIENG: De Goc Cay co dinh + No Go quay 4 huong!)
        // =====================================================================
        static void DrawTier1RangerStump(Canvas48 c, int f, bool backView, bool drawBase, bool drawTop)
        {
            Color barkLt = Hex(0xC99754);
            Color barkMid = Hex(0xA67438);
            Color barkDk = Hex(0x69451E);
            Color deck = Hex(0xE8C178);
            Color woodDk = Hex(0x523114);

            if (drawBase)
            {
                c.ShadowOval(24f, 9f, 18f, 7.5f);
                c.Ellipse(13f, 11f, 5.5f, 3.2f, barkMid);
                c.Ellipse(34f, 11f, 5.5f, 3.2f, barkDk);
                c.Ellipse(24f, 8.5f, 7f, 3.2f, barkMid);
                c.IsoCylinder(24, 11, 14f, 6.2f, 14, deck, barkLt, barkMid, barkDk, true);
                c.IsoCylinder(13, 24, 3.2f, 1.6f, 4, deck, barkLt, barkMid, barkDk);
                c.IsoCylinder(35, 24, 3.2f, 1.6f, 4, deck, barkLt, barkMid, barkDk);
                c.IsoCylinder(24, 19, 3.2f, 1.6f, 4, deck, barkLt, barkMid, barkDk);
                c.Line(11, 11, 14, 24, Hex(0xE0B06A), 2);
                c.Line(15, 10, 17, 23, Hex(0xB87E3C), 2);
                for (int y = 13; y <= 21; y += 3) c.Line(12, y, 16, y - 1, Hex(0xE0B06A), 1);
                c.Ellipse(32f, 16f, 4.6f, 5.2f, Hex(0xE03131));
                c.Ellipse(32f, 16f, 3.1f, 3.6f, Color.white);
                c.Ellipse(32f, 16f, 1.6f, 1.9f, Hex(0xE03131));
            }

            if (!drawTop) return;

            int pull = f == 0 ? 1 : (f == 1 ? 3 : (f == 2 ? 6 : (f == 3 ? -3 : (f == 4 ? -1 : (f == 5 ? 0 : 1)))));
            int rec = f == 3 ? 3 : (f == 4 ? 1 : 0);
            int nx = 17 + rec;
            int ny = backView ? 35 : 32;
            int dyAim = backView ? 3 : -2;

            c.IsoCylinder(24, 25, 4.2f, 2.0f, 4, Hex(0x868E96), Hex(0xCED4DA), Hex(0x6C757D), Hex(0x2B3036));
            c.Tube(33 + rec, ny - dyAim, nx - 2, ny + dyAim, 1.8f, Hex(0x8C5226), Hex(0x5E3418), Hex(0x2E180B));
            c.ShadedOrb(34 + rec, ny - dyAim, 2.2f, 2.2f, Hex(0xFFE066), Hex(0xF5B928), Hex(0x9C650A));

            int topTipX = nx + 5 + pull / 2, topTipY = ny + 9 + dyAim / 2;
            int botTipX = nx + 4 + pull / 2, botTipY = ny - 9 + dyAim / 2;
            c.Tube(nx, ny + 1, nx + 2, ny + 6, 1.8f, Hex(0xE8B978), Hex(0xB8763C), woodDk);
            c.Tube(nx + 2, ny + 6, topTipX, topTipY, 1.5f, Hex(0xFFE066), Hex(0xC98245), woodDk);
            c.Tube(nx, ny, nx + 2, ny - 5, 1.8f, Hex(0xE8B978), Hex(0xB8763C), woodDk);
            c.Tube(nx + 2, ny - 5, botTipX, botTipY, 1.5f, Hex(0xFFE066), Hex(0xC98245), woodDk);

            int strX = nx + 7 + pull, strY = ny - dyAim / 2;
            c.Line(topTipX, topTipY, strX, strY, Color.white, 2, false);
            c.Line(botTipX, botTipY, strX, strY, Color.white, 2, false);

            if (f <= 2 || f >= 6)
            {
                int tipX = nx - 8 + pull / 2;
                int tipY = ny + dyAim;
                c.Line(strX, strY, strX + 3, strY + 2, Hex(0xFF3B3B), 2);
                c.Line(strX, strY, strX + 3, strY - 2, Hex(0xC91A2A), 2);
                c.Line(strX, strY, tipX + 2, tipY, Hex(0xFFF3DB), 2);
                c.Put(tipX - 1, tipY + 1, Color.white);
                c.Rect(tipX, tipY, tipX + 2, tipY + 2, Hex(0xE9ECEF));
                if (f == 2) c.Star(tipX, tipY + 1, 3, Color.white, Hex(0xFFE066));
            }
            if (f == 3)
            {
                c.Line(nx - 2, ny + dyAim, 3, ny + dyAim * 2, Color.white, 3, false);
                c.Star(nx - 7, ny + dyAim, 4, Color.white, Hex(0xFFE066));
            }
            else if (f == 4)
            {
                c.Star(nx - 5, ny + dyAim, 2, Color.white, Hex(0xDEE2E6));
            }
        }

        // =====================================================================
        // TIER 2: Fortified Timber Keep (TACH RIENG: De Phao Dai Go co dinh + No Thep 2 tang quay 4 huong!)
        // =====================================================================
        static void DrawTier2TimberFort(Canvas48 c, int f, bool backView, bool drawBase, bool drawTop)
        {
            Color logTop = Hex(0xF2C98A);
            Color logLt = Hex(0xD48B4B);
            Color logMid = Hex(0xAE642D);
            Color logDk = Hex(0x6E3B19);
            Color steelLt = Hex(0xE2EAF2);
            Color steel = Hex(0x7C8FA6);
            Color steelDk = Hex(0x2F3B4C);
            Color gold = Hex(0xFCC419);

            if (drawBase)
            {
                c.ShadowOval(24f, 9f, 19f, 7.8f);
                c.IsoBox(24, 7, 13, 13, 6, 13, Hex(0xE8BC76), logLt, logDk, logTop, true);
                c.IsoCylinder(11, 14, 4.2f, 2.2f, 14, logTop, logLt, logMid, logDk, true);
                c.IsoCylinder(37, 14, 4.2f, 2.2f, 14, logTop, logLt, logMid, logDk, true);
                c.IsoCylinder(24, 9, 4.4f, 2.2f, 15, logTop, logLt, logMid, logDk, true);
                c.Rect(15, 11, 20, 17, Hex(0x331E12));
                c.Line(20, 18, 28, 23, Color.white, 2);
                c.Line(28, 18, 20, 23, Hex(0xE9ECEF), 2);
                c.Put(24, 20, gold);
            }

            if (!drawTop) return;

            int pull = f == 0 ? 1 : (f == 1 ? 3 : (f == 2 ? 6 : (f == 3 ? -3 : (f == 4 ? -1 : 1))));
            int rec = f == 3 ? 3 : (f == 4 ? 1 : 0);
            int nx = 16 + rec;
            int ny = backView ? 35 : 32;
            int dyAim = backView ? 3 : -2;

            c.IsoCylinder(24, 25, 5.0f, 2.3f, 4, steelLt, steelLt, steel, steelDk);
            c.Tube(34 + rec, ny - dyAim, nx - 2, ny + dyAim, 2.2f, steelLt, steel, steelDk);
            c.Rect(26 + rec, ny, 32 + rec, ny + 4, gold);
            c.Rect(27 + rec, ny + 1, 31 + rec, ny + 3, Hex(0xC97B12));

            int topTipX = nx + 6 + pull / 2, topTipY = ny + 10 + dyAim / 2;
            int botTipX = nx + 5 + pull / 2, botTipY = ny - 9 + dyAim / 2;
            c.Tube(nx, ny + 1, nx + 3, ny + 7, 2.1f, steelLt, steel, steelDk);
            c.Tube(nx + 3, ny + 7, topTipX, topTipY, 1.7f, Hex(0xFFE066), gold, steelDk);
            c.Tube(nx, ny, nx + 2, ny - 5, 2.1f, steelLt, steel, steelDk);
            c.Tube(nx + 2, ny - 5, botTipX, botTipY, 1.7f, Hex(0xFFE066), gold, steelDk);

            int strX = nx + 8 + pull, strY = ny - dyAim / 2;
            c.Line(topTipX, topTipY, strX, strY, Hex(0xFFE066), 2, false);
            c.Line(botTipX, botTipY, strX, strY, Hex(0xFFE066), 2, false);

            if (f <= 2 || f >= 6)
            {
                int tipX = nx - 9 + pull / 2;
                int tipY = ny + dyAim;
                c.Line(strX, strY + 2, tipX + 2, tipY + 2, gold, 2);
                c.Line(strX, strY - 1, tipX + 2, tipY - 1, gold, 2);
                c.Rect(tipX - 1, tipY + 1, tipX + 2, tipY + 3, Color.white);
                c.Rect(tipX - 1, tipY - 2, tipX + 2, tipY, Color.white);
                c.Put(strX + 2, strY + 2, Hex(0x339AF0));
                c.Put(strX + 2, strY - 1, Hex(0x339AF0));
                if (f == 2) c.Star(tipX, tipY + 1, 4, Color.white, gold);
            }
            if (f == 3)
            {
                c.Line(nx - 2, ny + dyAim + 2, 2, ny + dyAim * 2 + 2, Hex(0xFFF3BF), 2, false);
                c.Line(nx - 2, ny + dyAim - 2, 2, ny + dyAim * 2 - 2, Hex(0xFFF3BF), 2, false);
                c.Star(nx - 8, ny + dyAim, 5, Color.white, Hex(0xFF922B));
            }
            if (f == 4) c.Star(nx - 6, ny + dyAim, 3, Hex(0xFFE066), Hex(0xFF922B));
        }

        // =====================================================================
        // TIER 3: Royal Stone Citadel Catapult (TACH RIENG: Phao Dai Da co dinh + May Ban Da quay 4 huong!)
        // =====================================================================
        static void DrawTier3CitadelCatapult(Canvas48 c, int f, bool backView, bool drawBase, bool drawTop)
        {
            Color stTop = Hex(0xECEEF2);
            Color stLt = Hex(0xCBD2DC);
            Color stDk = Hex(0x5E6A7A);
            Color blue = Hex(0x2B6CB0);
            Color gold = Hex(0xFFD43B);
            Color woodLt = Hex(0xC98245);
            Color woodDk = Hex(0x6E3B19);

            if (drawBase)
            {
                c.ShadowOval(24f, 9f, 20f, 8f);
                c.IsoBox(24, 7, 14, 14, 7, 14, stTop, stLt, stDk, Color.white, true);
                c.IsoBox(12, 22, 4, 4, 2, 5, Color.white, stLt, stDk, Color.white);
                c.IsoBox(36, 22, 4, 4, 2, 5, Color.white, stLt, stDk, Color.white);
                c.IsoBox(24, 16, 4, 4, 2, 5, Color.white, stLt, stDk, Color.white);
                c.Rect(14, 11, 17, 19, blue);
                c.Rect(15, 12, 16, 18, Hex(0x4299E1));
                c.Rect(27, 11, 30, 19, Hex(0x1E4E8C));
                c.Rect(21, 10, 26, 16, Hex(0x2A2F3A));
                c.Ellipse(23.5f, 18f, 2.4f, 2.8f, gold);
                c.Ellipse(23.5f, 18f, 1.5f, 1.8f, blue);
            }

            if (!drawTop) return;

            c.Tube(18, 28, 22, 35, 1.5f, woodLt, woodLt, woodDk);
            c.Tube(29, 29, 25, 35, 1.5f, woodLt, woodLt, woodDk);
            c.Tube(20, 34, 27, 35, 1.4f, Hex(0xE0B070), woodLt, woodDk);

            int[] armX = { 34, 36, 36, 22, 16, 21, 29, 33 };
            int[] armY = { 32, 27, 29, 41, 41, 38, 35, 32 };
            int ex = armX[f], ey = armY[f] + (backView ? 2 : 0);
            c.Tube(24, 28, ex, ey, 1.6f, Hex(0xE0B070), woodLt, woodDk);
            c.ShadedOrb(ex, ey, 3.6f, 2.8f, woodLt, Hex(0x8C5226), woodDk);

            if (f <= 2 || f == 7)
                c.ShadedOrb(ex, ey + 2, 3.6f, 3.4f, Hex(0xCED4DA), Hex(0x868E96), Hex(0x495057));
            else if (f == 3)
            {
                c.ShadedOrb(ex - 6, ey + 4, 3.6f, 3.4f, Hex(0xDEE2E6), Hex(0x868E96), Hex(0x495057));
                c.Line(ex, ey + 1, ex - 5, ey + 3, Color.white, 2, false);
            }
            else if (f == 4)
            {
                c.Ellipse(18f, 38f, 5.5f, 4.2f, Hex(0xE9ECEF, 0.85f), false);
                c.Star(19, 38, 4, Color.white, Hex(0xFFD43B));
            }
            else if (f == 5)
            {
                c.Ellipse(17f, 39f, 3.6f, 2.8f, Hex(0xDEE2E6, 0.55f), false);
            }
        }

        // =====================================================================
        // TIER 4: Ancient Rock Golem Tower (Thap Da 2 - 2 mat Truoc / Lung!)
        // =====================================================================
        static void DrawTier4RockGolem(Canvas48 c, int f, bool backView)
        {
            Color rkLt = Hex(0xD4CEC2);
            Color rkMid = Hex(0xA69F93);
            Color rkDk = Hex(0x5E5952);
            Color rune = (f == 2 || f == 3) ? Color.white : Hex(0xFF8811);
            Color runeMid = Hex(0xFF5400);

            c.ShadowOval(24f, 9f, 20f, 8.2f);
            c.IsoCylinder(24, 9, 17f, 7.2f, 7, rkLt, rkLt, rkMid, rkDk, false, true);
            c.Rect(14, 8, 17, 13, runeMid); c.Rect(15, 9, 16, 12, rune);
            c.Rect(23, 6, 26, 11, runeMid); c.Rect(24, 7, 25, 10, rune);
            c.Rect(31, 8, 34, 13, runeMid); c.Rect(32, 9, 33, 12, rune);

            int by = (f == 1 || f == 2) ? 2 : (f == 3 ? 3 : (f == 4 ? -2 : 0));
            c.ShadedOrb(24f, 21f + by, 11.5f, 9.5f, rkLt, rkMid, rkDk);
            if (!backView)
            {
                c.Ellipse(23f, 20f + by, 3.5f, 3.5f, runeMid);
                c.Ellipse(23f, 20f + by, 2.0f, 2.0f, rune);
                c.ShadedOrb(24f, 30f + by, 6.2f, 5.2f, rkLt, rkMid, rkDk);
                c.Rect(20, 29 + by, 22, 30 + by, rune);
                c.Rect(25, 29 + by, 27, 30 + by, rune);
            }
            else
            {
                // Mat LUNG: song lung da lom chom + vet co ngu cam chay doc lung, KHONG ve mat!
                c.ShadedOrb(24f, 30f + by, 6.2f, 5.2f, rkMid, rkDk, Hex(0x3D3934));
                c.Line(24, 16 + by, 24, 27 + by, runeMid, 3);
                c.Line(24, 17 + by, 24, 26 + by, rune, 1);
                c.ShadedOrb(19f, 24f + by, 3.6f, 3.2f, rkLt, rkMid, rkDk);
                c.ShadedOrb(29f, 24f + by, 3.6f, 3.2f, rkMid, rkDk, Hex(0x3D3934));
            }

            int[] lx = { 10, 10, 13, 8, 9, 10, 10, 10 };
            int[] ly = { 19, 28, 35, 31, 14, 16, 18, 19 };
            int[] rx = { 38, 37, 34, 32, 37, 38, 38, 38 };
            int[] ry = { 21, 29, 36, 32, 16, 18, 20, 21 };

            c.ShadedOrb(14f, 26f + by, 5.5f, 4.8f, rkLt, rkMid, rkDk);
            c.ShadedOrb(lx[f], ly[f], 5.6f, 5.0f, rkLt, rkMid, rkDk);
            c.ShadedOrb(34f, 27f + by, 5.2f, 4.6f, rkMid, rkDk, Hex(0x3D3934));
            c.ShadedOrb(rx[f], ry[f], 5.2f, 4.6f, rkMid, rkDk, Hex(0x3D3934));

            if (f == 1 || f == 2)
            {
                int rockY = f == 1 ? 37 : 40;
                c.ShadedOrb(23f, rockY, 5.8f, 5.0f, Hex(0x8D867B), Hex(0x57524B), Hex(0x2E2B27));
                c.Line(21, rockY - 1, 25, rockY + 1, rune, 2);
                if (f == 2) c.Star(23, rockY + 1, 4, Color.white, Hex(0xFF922B));
            }
            else if (f == 3)
            {
                c.ShadedOrb(13f, 39f, 5.2f, 4.5f, rkLt, Hex(0x6E6A63), Hex(0x3D3934));
                c.Star(17, 36, 5, Color.white, Hex(0xFF922B));
            }
            else if (f == 4)
            {
                c.Ring(24f, 10f, 19.5f, 8.2f, 0.24f, Hex(0xFFA94D));
                c.ShadedOrb(9f, 12f, 2.2f, 2.0f, rkLt, rkMid, rkDk, false);
                c.ShadedOrb(39f, 13f, 2.0f, 1.8f, rkLt, rkMid, rkDk, false);
            }
        }

        // =====================================================================
        // TIER 5 (MOI THEO YEU CAU!): THAP PHU THUY DA TIM (De Thap Da Tim co dinh + Phu Thuy ao tim dung tren quay 4 huong!)
        // =====================================================================
        static void DrawTier5ArcaneWizardTower(Canvas48 c, int f, bool backView, bool drawBase, bool drawTop)
        {
            Color stTop = Hex(0xD5CFE0);
            Color stLt = Hex(0xABA4BA);
            Color stMid = Hex(0x7B748A);
            Color stDk = Hex(0x484254);
            Color purpBright = Hex(0xF3D9FA);
            Color purpLt = Hex(0xCC5DE8);
            Color purpMid = Hex(0x862E9C);
            Color purpDk = Hex(0x4A1559);
            Color gold = Hex(0xFFD43B);

            if (drawBase)
            {
                c.ShadowOval(24f, 9f, 19.5f, 8.0f);
                // Vong phep tim phat sang duoi chan thap da
                c.Ring(24f, 10f, 18.8f, 7.6f, 0.20f, new Color(purpLt.r, purpLt.g, purpLt.b, 0.72f));
                // Than thap da xam-tim cao kien co (co vong co ngu tim va cua vom tim!)
                c.IsoCylinder(24, 10, 14.5f, 6.4f, 16, stTop, stLt, stMid, stDk, false, true);
                // Vien da tim quanh dinh thap
                c.IsoCylinder(24, 24, 15.8f, 6.8f, 3, purpLt, stLt, purpMid, purpDk);
                c.Ellipse(24f, 27f, 12.5f, 5.2f, stTop);
                c.Ellipse(24f, 27f, 9.5f, 3.8f, purpDk);
                // Cua vom co ngu tim + 2 dai co tim 2 ben than da
                c.Rect(21, 10, 27, 17, purpDk);
                c.Rect(22, 11, 26, 16, purpMid);
                c.Put(24, 14, purpBright);
                c.Rect(14, 14, 17, 22, purpMid);
                c.Put(15, 18, gold);
                c.Rect(31, 14, 34, 22, purpDk);
                c.Put(32, 18, gold);
            }

            if (!drawTop) return;

            // PHU THUY AO TIM DUNG TREN DINH THAP DA (QUAY 4 HUONG DOC LAP!)
            int lift = (f == 2 || f == 3) ? 2 : (f == 1 ? 1 : 0);
            int wy = 26 + lift;
            // Ao choang phu thuy tim than duoi
            c.ShadedOrb(24f, wy + 4, 5.2f, 5.8f, purpLt, purpMid, purpDk);
            c.Line(21, wy + 1, 27, wy + 1, gold, 1); // vien ao vang

            // Gay phep pha le tim (tay trai vung len khi ban f=2..3!)
            int sx = (f == 2) ? 14 : (f == 3 ? 11 : 16);
            int sy = (f == 2 || f == 3) ? wy + 15 : wy + 12;
            c.Line(18, wy + 4, sx, sy, Hex(0x6E4226), 2);
            c.ShadedOrb(sx, sy + 2, (f == 2 || f == 3) ? 3.4f : 2.5f, (f == 2 || f == 3) ? 3.4f : 2.5f,
                Color.white, purpBright, purpLt);

            if (!backView)
            {
                // Mat TRUOC: mat toi trum mu + 2 mat phat sang tim-trang + rau bac nho!
                c.Ellipse(24f, wy + 10, 3.6f, 3.2f, Hex(0x1E1426));
                c.Put(22, wy + 10, Color.white);
                c.Put(25, wy + 10, Color.white);
                c.Rect(23, wy + 7, 25, wy + 8, Hex(0xE9ECEF)); // rau phu thuy
            }
            else
            {
                // Mat LUNG: ao choang phu thuy tim dam phu kin lung + vien vang!
                c.ShadedOrb(24f, wy + 6, 5.4f, 6.2f, purpMid, purpDk, Hex(0x280A36));
                c.Line(24, wy + 2, 24, wy + 9, gold, 1);
            }

            // Mu phu thuy chop nhon mau tim vien vang!
            c.Ellipse(24f, wy + 13, 6.4f, 2.2f, purpDk);
            c.Ellipse(24f, wy + 13.5f, 5.6f, 1.8f, purpMid);
            for (int dy = 0; dy <= 7; dy++)
            {
                int hw = Mathf.Max(1, 4 - dy / 2);
                for (int dx = -hw; dx <= hw; dx++)
                    c.Put(24 + dx + (dy > 4 ? 1 : 0), wy + 14 + dy, dx < 0 ? purpLt : purpMid);
            }
            c.Line(21, wy + 14, 27, wy + 14, gold, 1);

            if (f == 2) c.Star(sx, sy + 2, 5, Color.white, purpLt);
            else if (f == 3)
            {
                c.Star(sx - 2, sy + 2, 7, Color.white, purpBright);
                c.Line(sx, sy + 2, 3, sy + (backView ? 6 : -3), Color.white, 3, false);
            }
            else if (f == 4)
            {
                c.Ring(24f, wy + 6, 14f, 6f, 0.22f, purpBright);
                c.Star(13, wy + 14, 3, Color.white, purpLt);
            }
        }

        // =====================================================================
        // TIER 6 (MOI - EMPIRE WARRIORS): ANCIENT OF FIRE (Nguoi Lua Dung Nham khong lo!)
        // =====================================================================
        static void DrawTier6AncientOfFire(Canvas48 c, int f, bool backView)
        {
            Color obsLt = Hex(0x635B66);
            Color obsMid = Hex(0x3D3640);
            Color obsDk = Hex(0x1E1A22);
            Color armorLt = Hex(0x9EA5B0);
            Color lava = Hex(0xFF4500);
            Color lavaMid = Hex(0xFF922B);
            Color lavaHot = Hex(0xFFE066);

            c.ShadowOval(24f, 9f, 19.5f, 8.0f);
            // Chan de dung nham + vien da den boc quanh chan (Anh ANCIENT OF FIRE!)
            c.IsoCylinder(24, 9, 13.5f, 5.8f, 7, lavaHot, lavaMid, lava, obsDk);
            c.ShadedOrb(14f, 11f, 4.2f, 3.4f, obsLt, obsMid, obsDk);
            c.ShadedOrb(24f, 8.5f, 4.4f, 3.2f, obsLt, obsMid, obsDk);
            c.ShadedOrb(34f, 11f, 4.2f, 3.4f, obsMid, obsDk, Hex(0x141018));

            int bob = (f == 1 || f == 2) ? 2 : (f == 3 ? 3 : (f == 4 ? -1 : 0));
            // Than Nguoi Lua: loi dung nham vang-cam ruc chay ben trong, giap da den ben ngoai!
            c.ShadedOrb(24f, 22f + bob, 9.5f, 9.5f, lavaHot, lavaMid, lava);
            // That lung da xam
            c.Rect(17, 15 + bob, 31, 18 + bob, obsMid);
            c.Put(24, 16 + bob, lavaHot);

            if (!backView)
            {
                // Mat TRUOC: nguc ruc lua + dau da den co sung lua + 2 mat vang sac!
                c.ShadedOrb(24f, 31f + bob, 5.8f, 5.4f, obsLt, obsMid, obsDk);
                c.Line(20, 35 + bob, 18, 40 + bob, lavaHot, 2);
                c.Line(28, 35 + bob, 30, 40 + bob, lavaMid, 2);
                c.Put(24, 37 + bob, Color.white);
                c.Rect(21, 30 + bob, 22, 31 + bob, Color.white);
                c.Rect(26, 30 + bob, 27, 31 + bob, Color.white);
                c.Rect(22, 23 + bob, 26, 25 + bob, Color.white);
            }
            else
            {
                // Mat LUNG: mai da obsidian lom chom sau lung + song lung nut dung nham ruc!
                c.ShadedOrb(24f, 24f + bob, 9.2f, 8.2f, obsLt, obsMid, obsDk);
                c.Line(24, 16 + bob, 24, 30 + bob, lava, 3);
                c.Line(24, 17 + bob, 24, 29 + bob, lavaHot, 1);
                c.ShadedOrb(24f, 32f + bob, 5.8f, 5.2f, obsMid, obsDk, Hex(0x141018));
                c.Line(20, 36 + bob, 18, 40 + bob, lavaHot, 2);
                c.Line(28, 36 + bob, 30, 40 + bob, lavaMid, 2);
            }

            // Vai giap da den co gai ben PHAI + nam dam dung nham
            c.ShadedOrb(34f, 28f + bob, 5.8f, 5.2f, armorLt, obsLt, obsDk);
            c.ShadedOrb(38f, 21f + bob, 4.6f, 4.4f, lavaHot, lavaMid, lava);

            // TAY TRAI CAM QUA CAU NHAM THACH KHONG LO (8-frame vung tay nem cau lua ruc!)
            int[] fx = { 13, 15, 17, 9, 11, 13, 13, 13 };
            int[] fy = { 24, 29, 35, 34, 26, 24, 24, 24 };
            c.ShadedOrb(14f, 28f + bob, 5.5f, 4.8f, obsLt, obsMid, obsDk);
            float orbR = (f == 2 || f == 3) ? 6.8f : 5.6f;
            c.ShadedOrb(fx[f], fy[f], orbR, orbR, (f == 2 || f == 3) ? Color.white : lavaHot, lavaMid, lava);
            c.Line(fx[f] - 2, fy[f] - 1, fx[f] + 2, fy[f] + 2, obsDk, 1);

            if (f == 2) c.Star(fx[f], fy[f], 5, Color.white, lavaHot);
            else if (f == 3)
            {
                c.Star(fx[f] - 4, fy[f] + 2, 7, Color.white, lavaHot);
                c.Line(fx[f], fy[f], 3, fy[f] + (backView ? 6 : -3), Color.white, 3, false);
            }
            else if (f == 4)
            {
                c.Ring(24f, 10f, 19f, 7.8f, 0.22f, lavaHot);
                c.Star(11, 36, 3, Color.white, lavaMid);
            }
        }

        // =====================================================================
        // TIER 7: ICE PRIESTESS (TACH RIENG: Dai Sen Pha Le Bang co dinh + Tien Bang quay 4 huong!)
        // =====================================================================
        static void DrawTier7IcePriestess(Canvas48 c, int f, bool backView, bool drawBase, bool drawTop)
        {
            Color iceBright = Hex(0xE7F5FF);
            Color iceLt = Hex(0x74C0FC);
            Color iceMid = Hex(0x228BE6);
            Color iceDk = Hex(0x1864AB);
            Color stoneDk = Hex(0x2E3A4D);
            Color robe = Hex(0x1C7ED6);
            Color robeDk = Hex(0x134E8A);
            Color skin = Hex(0xFFE3C8);

            int hover = (f == 1 || f == 5) ? 1 : ((f == 2 || f == 3 || f == 4) ? 2 : 0);
            int ty = 22;

            if (drawBase)
            {
                c.ShadowOval(24f, 9f, 19.5f, 8.0f);
                c.Ellipse(24f, 11f, 16.5f, 7.2f, stoneDk);
                c.Ellipse(24f, 11.5f, 13.5f, 5.4f, iceDk);
                c.Ellipse(24f, 12f, 9.5f, 3.6f, iceMid);
                c.ShadedOrb(11f, 12f, 4.4f, 2.8f, iceBright, iceLt, iceMid);
                c.ShadedOrb(37f, 12f, 4.4f, 2.8f, iceLt, iceMid, iceDk);
                c.ShadedOrb(24f, 7.5f, 5.0f, 2.8f, iceBright, iceLt, iceMid);

                c.Tube(24, ty - 6, 24, ty + 2, 2.8f, iceBright, iceLt, iceMid);
                c.Tube(24, ty - 2, 10, ty + 10, 3.0f, iceBright, iceLt, iceMid);
                c.Tube(24, ty - 2, 38, ty + 10, 3.0f, iceLt, iceMid, iceDk);
                c.Tube(18, ty, 14, ty + 14, 2.2f, Color.white, iceBright, iceLt);
                c.Tube(30, ty, 34, ty + 14, 2.2f, iceBright, iceLt, iceMid);
                c.Ellipse(24f, ty + 2, 9.5f, 4.2f, stoneDk);
                c.Ellipse(24f, ty + 3, 7.8f, 3.2f, iceLt);
            }

            if (!drawTop) return;

            int py = ty + 4 + hover;
            c.ShadedOrb(24f, py + 4, 4.8f, 5.2f, iceLt, robe, robeDk);
            int armUp = (f == 2 || f == 3) ? 3 : 0;
            c.Line(20, py + 6, 16, py + 9 + armUp, iceBright, 2);
            c.Line(28, py + 6, 32, py + 9 + armUp, iceLt, 2);

            if (!backView)
            {
                c.ShadedOrb(24f, py + 11, 4.0f, 3.8f, Color.white, skin, Hex(0xE0B090));
                c.Put(22, py + 11, Hex(0x1864AB));
                c.Put(25, py + 11, Hex(0x1864AB));
                c.ShadedOrb(24f, py + 14, 4.8f, 3.6f, Color.white, iceBright, iceLt);
                c.Tube(24, py + 16, 26, py + 19, 1.8f, Color.white, iceBright, iceLt);
            }
            else
            {
                c.ShadedOrb(24f, py + 11, 4.4f, 4.2f, Color.white, iceBright, iceLt);
                c.ShadedOrb(24f, py + 6, 4.4f, 5.0f, iceBright, iceLt, robeDk);
                c.Tube(24, py + 15, 25, py + 19, 1.8f, Color.white, iceBright, iceLt);
            }

            if (f == 2)
                c.Star(24, py + 10, 6, Color.white, iceBright);
            else if (f == 3)
            {
                c.Star(15, py + 11, 6, Color.white, iceLt);
                c.Line(18, py + 11, 3, py + (backView ? 16 : 6), Color.white, 3, false);
            }
            else if (f == 4)
            {
                c.Ring(24f, ty + 6, 17.5f, 7.6f, 0.24f, iceBright);
                c.Star(10, 36, 3, Color.white, iceLt);
                c.Star(38, 35, 3, Color.white, iceLt);
            }
        }

        // =====================================================================
        // TIER 8: HUNTERS OF THE MOON (TACH RIENG: Dien Tho Trang Khuyet co dinh + 2 Xa Thu So Trang quay 4 huong!)
        // =====================================================================
        static void DrawTier8HuntersOfMoon(Canvas48 c, int f, bool backView, bool drawBase, bool drawTop)
        {
            Color rockLt = Hex(0xAEB8C2);
            Color rockDk = Hex(0x525B66);
            Color voidLt = Hex(0x7950F2);
            Color voidMid = Hex(0x4C2A85);
            Color voidDk = Hex(0x231442);
            Color moonBright = Hex(0xE3FAFC);
            Color moonLt = Hex(0x66D9E8);
            Color moonMid = Hex(0x339AF0);
            Color gold = Hex(0xFFD43B);

            if (drawBase)
            {
                c.ShadowOval(24f, 9f, 20.5f, 8.2f);
                c.Ring(24f, 10f, 19.8f, 8.2f, 0.18f, new Color(gold.r, gold.g, gold.b, 0.55f));
                c.ShadedOrb(14f, 11f, 5.0f, 3.8f, rockLt, Hex(0x828C96), rockDk);
                c.ShadedOrb(34f, 11f, 5.0f, 3.8f, Hex(0x828C96), rockDk, Hex(0x323840));
                c.ShadedOrb(24f, 9f, 5.6f, 3.4f, rockLt, Hex(0x828C96), rockDk);
                c.IsoCylinder(24, 12, 13.5f, 6.0f, 14, voidLt, voidLt, voidMid, voidDk);
                c.Ellipse(23.5f, 17f, 4.5f, 5.8f, gold);
                c.Ellipse(23.5f, 17f, 3.0f, 4.2f, voidMid);
                c.Ellipse(23.5f, 17f, 1.8f, 2.6f, Color.white);
                c.Tube(13, 18, 8, 28, 2.8f, moonBright, moonLt, moonMid);
                c.Tube(8, 28, 15, 39, 2.4f, moonBright, moonLt, voidLt);
                c.Tube(35, 18, 40, 28, 2.8f, moonLt, moonMid, voidLt);
                c.Tube(40, 28, 33, 39, 2.4f, moonBright, moonLt, voidLt);
            }

            if (!drawTop) return;

            int drawPull = (f == 1 || f == 2) ? 2 : (f == 3 ? -2 : 0);
            int[] hx = { 19, 29 };
            int[] hy = { 30, 31 };
            for (int k = 0; k < 2; k++)
            {
                int ax = hx[k], ay = hy[k];
                c.ShadedOrb(ax, ay - 1, 3.6f, 4.0f, voidLt, voidMid, voidDk);
                if (!backView)
                {
                    c.ShadedOrb(ax, ay + 4, 3.3f, 3.2f, Color.white, Hex(0xE9ECEF), Hex(0xADB5BD));
                    c.Put(ax - 1, ay + 4, voidDk);
                    c.Put(ax + 1, ay + 4, voidDk);
                }
                else
                {
                    c.ShadedOrb(ax, ay + 4, 3.4f, 3.3f, voidLt, voidMid, voidDk);
                }
                c.Line(ax - 4 + drawPull / 2, ay + 6, ax - 5 + drawPull / 2, ay, moonBright, 1);
            }

            if (f == 2)
            {
                c.Star(15, 33, 4, Color.white, moonLt);
                c.Star(25, 34, 4, Color.white, moonLt);
            }
            else if (f == 3)
            {
                int yOff = backView ? 6 : -3;
                c.Line(15, 33, 2, 33 + yOff, Color.white, 2, false);
                c.Line(25, 34, 6, 36 + yOff, moonBright, 2, false);
                c.Star(13, 33, 5, Color.white, voidLt);
            }
            else if (f == 4)
            {
                c.Star(11, 35, 3, Color.white, moonLt);
                c.Star(36, 35, 3, Color.white, voidLt);
            }
        }

        // =====================================================================
        // TIER 9: Tesla Storm Coil (Giu nguyen + Ho tro 2 mat Truoc / Lung!)
        // =====================================================================
        static void DrawTier9TeslaStorm(Canvas48 c, int f, bool backView)
        {
            Color stTop = Hex(0xD8CFF0);
            Color stLt = Hex(0x9782BA);
            Color stDk = Hex(0x473866);
            Color copLt = Hex(0xFFD08A);
            Color cop = Hex(0xE08E45);
            Color copDk = Hex(0x8A4F1E);
            Color elec = Hex(0x22B8CF);
            Color elecLt = Hex(0x99E9F2);

            c.ShadowOval(24f, 9f, 19f, 7.8f);
            c.Ring(24f, 10f, 18.5f, 7.5f, 0.18f, new Color(elecLt.r, elecLt.g, elecLt.b, f == 3 ? 0.95f : 0.45f));
            c.IsoBox(24, 7, 13, 13, 6, 10, stTop, stLt, stDk, elecLt, true);
            if (!backView)
            {
                c.Rect(21, 9, 26, 14, elec);
                c.Rect(22, 10, 25, 13, Color.white);
            }
            else
            {
                c.Rect(17, 10, 30, 15, copDk);
                c.Line(17, 12, 30, 12, copLt, 1);
            }

            c.IsoCylinder(24, 17, 3.8f, 2.0f, 20, copLt, copLt, cop, copDk);
            Color r1 = (f == 1 || f == 4 || f == 6) ? Color.white : copLt;
            Color r2 = (f == 2 || f == 4 || f == 5) ? Color.white : copLt;
            Color r3 = (f == 2 || f == 3 || f == 4) ? Color.white : copLt;
            c.IsoCylinder(24, 21, 9.6f, 3.6f, 2, r1, copLt, cop, copDk);
            c.IsoCylinder(24, 26, 8.0f, 3.0f, 2, r2, copLt, cop, copDk);
            c.IsoCylinder(24, 31, 6.4f, 2.5f, 2, r3, copLt, cop, copDk);

            float orbR = (f == 2 || f == 3) ? 5.6f : 4.4f;
            c.ShadedOrb(24f, 37f, orbR, orbR, Color.white, (f == 2 || f == 3) ? elecLt : elec, Hex(0x1098AD));

            if (f == 1)
            {
                c.Line(14, 22, 11, 26, elecLt, 2, false);
                c.Line(34, 22, 37, 25, elecLt, 2, false);
            }
            else if (f == 2)
            {
                c.Line(16, 31, 12, 37, Color.white, 2, false);
                c.Line(32, 31, 36, 37, Color.white, 2, false);
                c.Star(24, 37, 6, Color.white, elecLt);
            }
            else if (f == 3)
            {
                c.Line(24, 39, 17, 44, Color.white, 2, false);
                c.Line(17, 44, 9, 40, elecLt, 2, false);
                c.Line(24, 39, 32, 44, Color.white, 2, false);
                c.Line(32, 44, 39, 38, elec, 2, false);
                c.Line(24, 36, 11, 31, Color.white, 2, false);
                c.Line(24, 36, 37, 30, elecLt, 2, false);
                c.Star(24, 38, 8, Color.white, elecLt);
            }
            else if (f == 4)
            {
                c.Ring(24f, 30f, 15f, 7.0f, 0.22f, elecLt);
                c.Line(13, 21, 18, 33, Color.white, 2, false);
                c.Line(35, 21, 30, 33, elecLt, 2, false);
            }
            else if (f == 5)
            {
                c.Star(14, 38, 2, Color.white, elecLt);
                c.Star(34, 34, 2, Color.white, elecLt);
            }
        }

        // =====================================================================
        // TIER 10: Arcane Sovereign Citadel (Ho tro 2 mat Truoc / Lung!)
        // =====================================================================
        static void DrawTier10ArcaneCitadel(Canvas48 c, int f, bool backView)
        {
            Color goldTop = Hex(0xFFF3BF);
            Color goldLt = Hex(0xFFD43B);
            Color goldDk = Hex(0xB37400);
            Color marble = Hex(0xF1EEF7);
            Color marbleDk = Hex(0x8A829E);
            Color gem = Hex(0xD6336C);
            Color gemLt = Hex(0xFF8FAB);

            c.ShadowOval(24f, 9f, 20.5f, 8.5f);
            Color aura = (f >= 2 && f <= 4) ? Color.white : goldLt;
            c.Ring(24f, 10f, 20.5f, 8.4f, 0.24f, new Color(aura.r, aura.g, aura.b, 0.90f));
            c.Ring(24f, 10f, 15.5f, 6.2f, 0.16f, new Color(gemLt.r, gemLt.g, gemLt.b, 0.75f));

            c.IsoBox(24, 7, 15, 15, 7, 10, goldTop, marble, marbleDk, goldLt, true);
            c.IsoBox(24, 17, 9, 9, 4, 6, goldTop, goldLt, goldDk, Color.white);
            if (!backView)
            {
                c.Rect(22, 9, 26, 15, gem);
                c.Put(24, 12, Color.white);
            }
            else
            {
                c.Rect(19, 10, 29, 16, goldDk);
                c.Line(24, 10, 24, 16, goldTop, 2);
            }

            int[] spread = { 0, 2, 4, 6, 4, 3, 1, 0 };
            int sp = spread[f];
            int lift = (f == 2 || f == 3) ? 3 : ((f == 1 || f == 4) ? 2 : 0);

            c.Tube(15 - sp, 22, 11 - sp, 35 + lift, 2.2f, goldTop, goldLt, goldDk);
            c.Tube(33 + sp, 22, 37 + sp, 35 + lift, 2.2f, goldLt, goldDk, Hex(0x734900));

            int cy = 31 + lift;
            Color coreO = (f == 2 || f == 3) ? Color.white : gem;
            Color coreI = (f == 2 || f == 3) ? goldTop : gemLt;
            for (int dy = -7; dy <= 7; dy++)
            {
                int hw = 5 - Mathf.Abs(dy) * 5 / 7;
                for (int dx = -hw; dx <= hw; dx++)
                {
                    Color pc = (Mathf.Abs(dx) <= 1 && Mathf.Abs(dy) <= 2) ? Color.white : (dx < 0 ? coreI : coreO);
                    c.Put(24 + dx, cy + dy, pc);
                }
            }

            if (f == 2)
                c.Star(24, cy, 7, Color.white, goldLt);
            else if (f == 3)
            {
                c.Tube(24, cy, 24, 45, 2.4f, Color.white, gemLt, goldLt, false);
                c.Star(24, cy + 3, 9, Color.white, gemLt);
            }
            else if (f == 4)
            {
                c.Ring(24f, cy, 16.5f, 7.2f, 0.24f, goldTop);
                c.Ring(24f, cy, 11.5f, 5.0f, 0.20f, gemLt);
            }
            else if (f == 5 || f == 6)
            {
                c.Star(14, 39, 2, Color.white, goldTop);
                c.Star(34, 38, 2, Color.white, gemLt);
            }
        }
    }
}
