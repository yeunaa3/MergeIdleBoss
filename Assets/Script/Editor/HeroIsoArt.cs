using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// 4 ULTRA-HD PIXEL-ART HEROES (64x64 x 8 frames: 0..3 Idle/Walk, 4..7 Attack/Skill)
    /// Designed to match Empire Warriors chibi-heroic style:
    ///   0: ALDRIC — Royal Knight    (Golden crown & pauldrons, purple lapels, massive golden greatsword, gold aura)
    ///   1: SYLVA  — Elven Archer    (White ponytail & elf ears, curved ice-gold crescent warbow, sky-blue aura)
    ///   2: AELIN  — High Archmage   (Golden horned crown, blonde hair, emerald-white robe, jagged gold staff, teal aura)
    ///   3: VEXIA  — Shadow Assassin (White ponytail, dark-violet armor, twin curved silver crescent blades, purple aura)
    /// </summary>
    public static class HeroIsoArt
    {
        public const int Size = 64;
        public const int HeroCount = 4;
        public const int StepsPerClip = 8;
        public const int FrameCount = StepsPerClip * 4; // 0..7 IDLE | 8..15 WALK | 16..23 ATTACK | 24..31 SKILL
        static int CurS8; // khung 0..7 dang ve trong clip (cho tu the can do muot, vd cung thu)

        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void ClearCache()
        {
            Cache.Clear();
        }

        static Color Hex(int rgb, float a = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);
        }

        sealed class Canvas64
        {
            public readonly Color32[] Px = new Color32[Size * Size];
            public readonly bool[] Solid = new bool[Size * Size];

            public void Put(int x, int y, Color c, bool outline = true)
            {
                if (x < 0 || y < 0 || x >= Size || y >= Size) return;
                int i = y * Size + x;
                if (c.a >= 0.99f)
                {
                    Px[i] = c;
                    if (outline) Solid[i] = true;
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
                }
            }

            public void AuraGround(float cx, float cy, float rx, float ry, Color auraCol)
            {
                // Soft colored hero aura + dark center contact shadow (matches reference images!)
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        float dx = (x - cx) / rx, dy = (y - cy) / ry;
                        float d2 = dx * dx + dy * dy;
                        if (d2 > 1f) continue;
                        float d = Mathf.Sqrt(d2);
                        Color g = auraCol;
                        g.a = Mathf.Clamp01((1f - d) * 1.15f) * 0.65f;
                        Put(x, y, g, false);
                        if (d < 0.64f)
                        {
                            Put(x, y, new Color(0.08f, 0.06f, 0.04f, 0.36f), false);
                        }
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

            public void Orb(float cx, float cy, float rx, float ry, Color hi, Color lt, Color mid, Color dk, bool outline = true)
            {
                int x0 = Mathf.Max(1, Mathf.FloorToInt(cx - rx - 1));
                int x1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cx + rx + 1));
                int y0 = Mathf.Max(1, Mathf.FloorToInt(cy - ry - 1));
                int y1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cy + ry + 1));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float nx = (x - cx) / rx, ny = (y - cy) / ry;
                        if (nx * nx + ny * ny > 1f) continue;
                        float l = -nx * 0.50f + ny * 0.60f;
                        Put(x, y, l > 0.50f ? hi : (l > 0.14f ? lt : (l < -0.26f ? dk : mid)), outline);
                    }
            }

            public void Rect(int x0, int y0, int x1, int y1, Color c, bool outline = true)
            {
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                        Put(x, y, c, outline);
            }

            public void Line(int x0, int y0, int x1, int y1, Color c, int thick = 2, bool outline = true)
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

            public void Arc(float cx, float cy, float rx, float ry, float aStartDeg, float aEndDeg, int thick, Color c, bool outline = true)
            {
                int steps = 36;
                int prevX = -999, prevY = -999;
                for (int i = 0; i <= steps; i++)
                {
                    float a = Mathf.Lerp(aStartDeg, aEndDeg, i / (float)steps) * Mathf.Deg2Rad;
                    int x = Mathf.RoundToInt(cx + Mathf.Cos(a) * rx);
                    int y = Mathf.RoundToInt(cy + Mathf.Sin(a) * ry);
                    if (prevX != -999) Line(prevX, prevY, x, y, c, thick, outline);
                    prevX = x; prevY = y;
                }
            }

            /// <summary>Hinh chu nhat co vien muc den 1px + sang tren/toi duoi giup tach ro tung bo phan co the!</summary>
            public void BoxInk(int x0, int y0, int x1, int y1, Color fill, Color hi, Color dk, Color ink)
            {
                if (x0 > x1) { int t = x0; x0 = x1; x1 = t; }
                if (y0 > y1) { int t = y0; y0 = y1; y1 = t; }
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        bool edge = x == x0 || x == x1 || y == y0 || y == y1;
                        if (edge) Put(x, y, ink, true);
                        else if (y == y1 - 1) Put(x, y, hi, true);
                        else if (y == y0 + 1) Put(x, y, dk, true);
                        else Put(x, y, fill, true);
                    }
            }

            /// <summary>Hinh bau duc/dau/vai co vien muc den 1px sach se tach biet voi than nguoi!</summary>
            public void OrbInk(float cx, float cy, float rx, float ry, Color hi, Color lt, Color mid, Color dk, Color ink)
            {
                int x0 = Mathf.Max(1, Mathf.FloorToInt(cx - rx - 1.5f));
                int x1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cx + rx + 1.5f));
                int y0 = Mathf.Max(1, Mathf.FloorToInt(cy - ry - 1.5f));
                int y1 = Mathf.Min(Size - 2, Mathf.CeilToInt(cy + ry + 1.5f));
                float orx = rx + 1.0f, ory = ry + 1.0f;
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
                        float l = -nx * 0.45f + ny * 0.62f;
                        Put(x, y, l > 0.50f ? hi : (l > 0.12f ? lt : (l < -0.28f ? dk : mid)), true);
                    }
            }

            /// <summary>Tay / chan / can vu khi co vien muc den tach biet!</summary>
            public void LimbInk(int x0, int y0, int x1, int y1, int thick, Color fill, Color ink)
            {
                Line(x0, y0, x1, y1, ink, thick + 2, true);
                Line(x0, y0, x1, y1, fill, thick, true);
            }

            public void InkOutline(Color ink)
            {
                var border = new bool[Size * Size];
                for (int y = 1; y < Size - 1; y++)
                    for (int x = 1; x < Size - 1; x++)
                    {
                        int i = y * Size + x;
                        if (Solid[i]) continue;
                        if (Solid[i - 1] || Solid[i + 1] || Solid[i - Size] || Solid[i + Size])
                            border[i] = true;
                    }
                for (int i = 0; i < border.Length; i++)
                    if (border[i]) Px[i] = ink;
            }

            public Sprite Build(string key)
            {
                var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.SetPixels32(Px);
                tex.Apply(false, false);
                Sprite s = Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 64f, 0, SpriteMeshType.FullRect);
                Cache[key] = s;
                return s;
            }
        }

        // =========================================================================
        // 96x96 ORGANIC PART-INKED CHIBI RENDERER (Empire Warriors / Kingdom Rush style!)
        // Every body part is drawn into a clean PartBuffer using smooth Capsules,
        // Bezier Ribbons, Crescent Blades, and Ellipses, then stamped with a crisp
        // uniform 2px dark-brown cartoon ink outline via EndPart(ink)!
        // =========================================================================
        const int HeroTexSize = 96;

        sealed class CanvasHero
        {
            public readonly Color32[] Px = new Color32[HeroTexSize * HeroTexSize];
            readonly Color32[] _partPx = new Color32[HeroTexSize * HeroTexSize];
            readonly bool[] _partMask = new bool[HeroTexSize * HeroTexSize];
            bool _inPart;

            public void BeginPart()
            {
                Array.Clear(_partMask, 0, _partMask.Length);
                _inPart = true;
            }

            public void EndPart(Color ink, int outlineR = 2)
            {
                if (!_inPart) return;
                _inPart = false;
                Color32 ink32 = ink;
                int r2 = outlineR * outlineR + 1;
                // 1. Stamp smooth dark cartoon outline around part silhouette
                for (int y = 0; y < HeroTexSize; y++)
                {
                    int row = y * HeroTexSize;
                    for (int x = 0; x < HeroTexSize; x++)
                    {
                        if (_partMask[row + x]) continue;
                        bool hit = false;
                        int y0 = Math.Max(0, y - outlineR), y1 = Math.Min(HeroTexSize - 1, y + outlineR);
                        int x0 = Math.Max(0, x - outlineR), x1 = Math.Min(HeroTexSize - 1, x + outlineR);
                        for (int ny = y0; ny <= y1 && !hit; ny++)
                        {
                            int nrow = ny * HeroTexSize;
                            int dy = ny - y;
                            for (int nx = x0; nx <= x1; nx++)
                            {
                                int dx = nx - x;
                                if (dx * dx + dy * dy <= r2 && _partMask[nrow + nx]) { hit = true; break; }
                            }
                        }
                        if (hit) Px[row + x] = ink32;
                    }
                }
                // 2. Composite part interior pixels
                for (int i = 0; i < _partMask.Length; i++)
                    if (_partMask[i]) Px[i] = _partPx[i];
            }

            public void Put(int x, int y, Color c)
            {
                if (x < 0 || y < 0 || x >= HeroTexSize || y >= HeroTexSize) return;
                int i = y * HeroTexSize + x;
                if (_inPart)
                {
                    _partPx[i] = c;
                    _partMask[i] = true;
                    return;
                }
                if (c.a >= 0.99f)
                {
                    Px[i] = c;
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
                }
            }

            public void AuraGround(float cx, float cy, float rx, float ry, Color auraCol)
            {
                for (int y = 0; y < HeroTexSize; y++)
                    for (int x = 0; x < HeroTexSize; x++)
                    {
                        float dx = (x - cx) / rx, dy = (y - cy) / ry;
                        float d2 = dx * dx + dy * dy;
                        if (d2 > 1f) continue;
                        float d = Mathf.Sqrt(d2);
                        Color g = auraCol;
                        g.a = Mathf.Clamp01((1f - d) * 1.25f) * 0.72f;
                        Put(x, y, g);
                        if (d < 0.65f) Put(x, y, new Color(0.08f, 0.06f, 0.04f, 0.42f));
                    }
            }

            public void Glow(float cx, float cy, float rx, float ry, Color col)
            {
                int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 1));
                int x1 = Mathf.Min(HeroTexSize - 1, Mathf.CeilToInt(cx + rx + 1));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 1));
                int y1 = Mathf.Min(HeroTexSize - 1, Mathf.CeilToInt(cy + ry + 1));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = (x - cx) / rx, dy = (y - cy) / ry;
                        float d2 = dx * dx + dy * dy;
                        if (d2 >= 1f) continue;
                        Color c = col;
                        c.a *= (1f - Mathf.Sqrt(d2));
                        Put(x, y, c);
                    }
            }

            public void Ellipse(float cx, float cy, float rx, float ry, Color hi, Color mid, Color dk)
            {
                int x0 = Mathf.Max(1, Mathf.FloorToInt(cx - rx - 1));
                int x1 = Mathf.Min(HeroTexSize - 2, Mathf.CeilToInt(cx + rx + 1));
                int y0 = Mathf.Max(1, Mathf.FloorToInt(cy - ry - 1));
                int y1 = Mathf.Min(HeroTexSize - 2, Mathf.CeilToInt(cy + ry + 1));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float nx = (x - cx) / rx, ny = (y - cy) / ry;
                        if (nx * nx + ny * ny > 1f) continue;
                        float l = -nx * 0.42f + ny * 0.58f;
                        Put(x, y, l > 0.36f ? hi : (l < -0.26f ? dk : mid));
                    }
            }

            public void Disc(float cx, float cy, float r, Color c)
            {
                int x0 = Mathf.Max(1, Mathf.FloorToInt(cx - r - 1));
                int x1 = Mathf.Min(HeroTexSize - 2, Mathf.CeilToInt(cx + r + 1));
                int y0 = Mathf.Max(1, Mathf.FloorToInt(cy - r - 1));
                int y1 = Mathf.Min(HeroTexSize - 2, Mathf.CeilToInt(cy + r + 1));
                float r2 = r * r;
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = x - cx, dy = y - cy;
                        if (dx * dx + dy * dy <= r2) Put(x, y, c);
                    }
            }

            /// <summary>Smooth tapered rounded limb / horn / strap / handle from (x0,y0) to (x1,y1).</summary>
            public void Capsule(float x0, float y0, float x1, float y1, float r0, float r1, Color hi, Color mid, Color dk)
            {
                int steps = Mathf.Max(8, Mathf.CeilToInt(Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) * 2f));
                for (int i = 0; i <= steps; i++)
                {
                    float t = i / (float)steps;
                    float px = Mathf.Lerp(x0, x1, t);
                    float py = Mathf.Lerp(y0, y1, t);
                    float r = Mathf.Lerp(r0, r1, t);
                    Ellipse(px, py, r, r, hi, mid, dk);
                }
            }

            /// <summary>Smooth quadratic Bezier curve with tapered thickness (ideal for crescent blades, bangs, bows, horns!).</summary>
            public void Bezier(float x0, float y0, float cx, float cy, float x1, float y1,
                float rStart, float rMid, float rEnd, Color hi, Color mid, Color dk)
            {
                int steps = 42;
                for (int i = 0; i <= steps; i++)
                {
                    float t = i / (float)steps;
                    float u = 1f - t;
                    float px = u * u * x0 + 2f * u * t * cx + t * t * x1;
                    float py = u * u * y0 + 2f * u * t * cy + t * t * y1;
                    float r = t < 0.5f ? Mathf.Lerp(rStart, rMid, t * 2f) : Mathf.Lerp(rMid, rEnd, (t - 0.5f) * 2f);
                    Ellipse(px, py, r, r, hi, mid, dk);
                }
            }

            public void Tri(float x0, float y0, float x1, float y1, float x2, float y2, Color c)
            {
                int minX = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(x0, Mathf.Min(x1, x2))));
                int maxX = Mathf.Min(HeroTexSize - 2, Mathf.CeilToInt(Mathf.Max(x0, Mathf.Max(x1, x2))));
                int minY = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(y0, Mathf.Min(y1, y2))));
                int maxY = Mathf.Min(HeroTexSize - 2, Mathf.CeilToInt(Mathf.Max(y0, Mathf.Max(y1, y2))));
                float area = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2);
                if (Mathf.Abs(area) < 0.001f) return;
                for (int y = minY; y <= maxY; y++)
                    for (int x = minX; x <= maxX; x++)
                    {
                        float a = ((y1 - y2) * (x - x2) + (x2 - x1) * (y - y2)) / area;
                        float b = ((y2 - y0) * (x - x2) + (x0 - x2) * (y - y2)) / area;
                        float g = 1f - a - b;
                        if (a >= -0.02f && b >= -0.02f && g >= -0.02f) Put(x, y, c);
                    }
            }

            public void Line(float x0, float y0, float x1, float y1, float r, Color c)
            {
                int steps = Mathf.Max(6, Mathf.CeilToInt(Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) * 2f));
                for (int i = 0; i <= steps; i++)
                {
                    float t = i / (float)steps;
                    Disc(Mathf.Lerp(x0, x1, t), Mathf.Lerp(y0, y1, t), r, c);
                }
            }

            public Sprite Build(string key)
            {
                var tex = new Texture2D(HeroTexSize, HeroTexSize, TextureFormat.RGBA32, false);
                tex.filterMode = FilterMode.Point;
                tex.wrapMode = TextureWrapMode.Clamp;
                tex.SetPixels32(Px);
                tex.Apply(false, false);
                Sprite s = Sprite.Create(tex, new Rect(0, 0, HeroTexSize, HeroTexSize), new Vector2(0.5f, 0.5f), HeroTexSize, 0, SpriteMeshType.FullRect);
                Cache[key] = s;
                return s;
            }
        }

        static float KeyLerp(float[] k, float t, bool loop)
        {
            int i = Mathf.FloorToInt(t);
            float fr = t - i;
            int a = Mathf.Clamp(i, 0, k.Length - 1);
            int b = loop ? (a + 1) % k.Length : Mathf.Min(a + 1, k.Length - 1);
            return Mathf.Lerp(k[a], k[b], fr);
        }

        public static Sprite GenerateHeroFrame(int heroIndex, int frame)
        {
            int h = ((heroIndex % HeroCount) + HeroCount) % HeroCount;
            int f = ((frame % FrameCount) + FrameCount) % FrameCount;
            string key = "hero_v8_96_" + h + "_f" + f;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new CanvasHero();
            int clip = f / StepsPerClip; // 0=IDLE, 1=WALK, 2=ATTACK, 3=SKILL
            int s8 = f % StepsPerClip;
            CurS8 = s8;
            int step = s8 / 2;           // tu the goc 0..3 cho cac ham ve chi tiet
            float bob, stride;
            // Bang khoa 4 diem, noi suy tuyen tinh giua cac khung de chuyen dong muot (idle/walk lap vong)
            float kt = s8 / 2f;
            bool loop = clip <= 1;
            if (clip == 0) { bob = KeyLerp(new[] { 0f, 1.5f, 1.5f, 0f }, kt, loop); stride = 0f; }
            else if (clip == 1) { bob = KeyLerp(new[] { 0f, 3f, 0f, 3f }, kt, loop); stride = KeyLerp(new[] { -6f, 0f, 6f, 0f }, kt, loop); }
            else if (clip == 2) { bob = KeyLerp(new[] { 0f, 2.5f, 1f, 0f }, kt, loop); stride = KeyLerp(new[] { 0f, 4f, 2f, 0f }, kt, loop); }
            else { bob = KeyLerp(new[] { 1.5f, 4f, 5f, 0f }, kt, loop); stride = KeyLerp(new[] { 0f, 0f, 4f, 0f }, kt, loop); }

            switch (h)
            {
                case 0: DrawRoyalKnight(c, bob, stride, clip, step); break;
                case 1: DrawElvenArcher(c, bob, stride, clip, step); break;
                case 2: DrawHighArchmage(c, bob, stride, clip, step); break;
                default: DrawShadowAssassin(c, bob, stride, clip, step); break;
            }

            return c.Build(key);
        }

        // =====================================================================
        // 0. ALDRIC — ROYAL KNIGHT (Exact Empire Warriors Chibi Silhouette — Ref 4!)
        // =====================================================================
        static void DrawRoyalKnight(CanvasHero c, float bob, float stride, int clip, int step)
        {
            Color ink = Hex(0x2B1910);
            Color gdHi = Hex(0xFFF6B2), gdLt = Hex(0xF6CB4A), gdMid = Hex(0xD29422), gdDk = Hex(0x8E5A12);
            Color wHi = Hex(0xFFFFFF), wMid = Hex(0xECE6D8), wDk = Hex(0xBFB6A4);
            Color purpLt = Hex(0x6C5C9A), purp = Hex(0x4A3E70), purpDk = Hex(0x2C224A);
            Color skinHi = Hex(0xFFEBD4), skin = Hex(0xFAD3AA), skinDk = Hex(0xCFA07A);
            Color boot = Hex(0x4C3122), bootDk = Hex(0x2D1A10);
            Color bladeHi = Hex(0xFFFCE2), bladeMid = Hex(0xE8D698), bladeDk = Hex(0xAC9252);

            c.AuraGround(50f, 16f, 30f, 11f, Hex(0xF5B818));
            if (clip == 3 && step >= 1 && step <= 2)
                c.Glow(50f, 46f, 38f, 32f, Hex(0xFFE066, 0.55f));

            float lean = clip == 1 ? 2f : (clip >= 2 && step == 1 ? 3f : 0f);
            float lLift = (clip == 1 && step == 1) ? 4f : 0f;
            float rLift = (clip == 1 && step == 3) ? 4f : 0f;

            // 1. Wide squat sturdy brown boots/trousers (exact ref 4 A-stance!)
            c.BeginPart();
            c.Capsule(40f + stride, 28f + bob, 37f + stride, 16f + lLift, 6.2f, 6.8f, boot, boot, bootDk);
            c.Capsule(59f - stride, 28f + bob, 62f - stride, 16f + rLift, 6.2f, 6.8f, boot, boot, bootDk);
            c.EndPart(ink, 2);

            // 2. Rounded Cream-White Royal Tunic + Purple Surcoat Lapels
            c.BeginPart();
            c.Ellipse(50f + lean, 38f + bob, 14f, 13f, wHi, wMid, wDk);
            c.Tri(37f + lean, 48f + bob, 46f + lean, 48f + bob, 39f + lean, 33f + bob, purp);
            c.Tri(55f + lean, 48f + bob, 64f + lean, 48f + bob, 61f + lean, 33f + bob, purp);
            c.Line(50f + lean, 28f + bob, 50f + lean, 46f + bob, 1.0f, wDk);
            c.EndPart(ink, 2);

            // 3. Golden Belt + Center Medallion + Hip Tassets
            c.BeginPart();
            c.Capsule(36f + lean, 28f + bob, 64f + lean, 28f + bob, 4.2f, 4.2f, gdHi, gdMid, gdDk);
            c.Capsule(37f + lean, 30f + bob, 35f + lean, 21f + bob, 4.5f, 4.0f, gdHi, gdLt, gdMid);
            c.Capsule(63f + lean, 30f + bob, 65f + lean, 21f + bob, 4.5f, 4.0f, gdHi, gdLt, gdMid);
            c.Ellipse(50f + lean, 28f + bob, 5.2f, 5.2f, gdHi, gdLt, gdMid);
            c.EndPart(ink, 2);

            // 4. Chunky Golden Right Gauntlet (lower-right like ref 4!)
            float armSwing = clip == 1 ? -stride * 0.5f : 0f;
            c.BeginPart();
            c.Ellipse(69f + lean + armSwing, 33f + bob, 7.5f, 8.5f, gdHi, gdLt, gdMid);
            c.EndPart(ink, 2);

            // 5. Huge Round Golden Shoulder Pauldrons with Purple Gem Insets!
            c.BeginPart();
            c.Ellipse(33f + lean, 48f + bob, 10.5f, 9.2f, gdHi, gdLt, gdMid);
            c.Ellipse(31f + lean, 48f + bob, 4.2f, 4.5f, purpLt, purp, purpDk);
            c.EndPart(ink, 2);

            c.BeginPart();
            c.Ellipse(67f + lean, 48f + bob, 10.5f, 9.2f, gdHi, gdLt, gdMid);
            c.Ellipse(69f + lean, 48f + bob, 4.2f, 4.5f, purpLt, purp, purpDk);
            c.EndPart(ink, 2);

            // 6. Clean Faceless Royal Head + 3-Point Golden Crown (exact ref 4!)
            c.BeginPart();
            c.Ellipse(51f + lean, 55f + bob, 9.5f, 8.2f, skinHi, skin, skinDk);
            c.Line(43f + lean, 58f + bob, 59f + lean, 58f + bob, 1.5f, skinDk); // subtle crown brow shadow
            c.EndPart(ink, 2);

            c.BeginPart();
            c.Capsule(40f + lean, 61f + bob, 62f + lean, 61f + bob, 4.2f, 4.2f, gdHi, gdLt, gdMid);
            c.Tri(40f + lean, 62f + bob, 46f + lean, 62f + bob, 42f + lean, 71f + bob, gdMid);
            c.Tri(46f + lean, 60f + bob, 57f + lean, 60f + bob, 52f + lean, 75f + bob, gdHi);
            c.Tri(56f + lean, 62f + bob, 62f + lean, 62f + bob, 60f + lean, 70f + bob, gdMid);
            c.Tri(49f + lean, 61f + bob, 55f + lean, 61f + bob, 52f + lean, 56f + bob, gdMid); // crown center dip!
            c.EndPart(ink, 2);

            // 7. MASSIVE CREAM-GOLD SPEAR-GREATSWORD (exact ref 4 upright + bold attacks!)
            if (clip == 0 || (clip >= 2 && step == 3))
            {
                float sx = 20f, sy = 42f + bob;
                c.BeginPart();
                c.Capsule(sx, 14f + bob, sx, sy + 2f, 2.5f, 2.5f, Hex(0xA46830), Hex(0x7A4B1E), Hex(0x4E2D10));
                c.EndPart(ink, 2);

                c.BeginPart();
                c.Tri(sx - 10f, sy + 8f, sx + 10f, sy + 8f, sx, sy + 48f, bladeMid);
                c.Tri(sx - 8f, sy + 10f, sx + 1f, sy + 10f, sx, sy + 46f, bladeHi);
                c.Tri(sx - 11f, sy + 6f, sx + 11f, sy + 6f, sx, sy + 17f, gdLt);
                c.Ellipse(sx, sy + 12f, 3.8f, 4.8f, purpLt, purp, purpDk);
                c.EndPart(ink, 2);

                // Armored fist gripping shaft
                c.BeginPart();
                c.Ellipse(sx + 1f, sy - 1f, 5.2f, 5.2f, wHi, wMid, wDk);
                c.EndPart(ink, 2);
            }
            else if (clip == 1)
            {
                float sx = 22f + stride * 0.4f, sy = 40f + bob;
                c.BeginPart();
                c.Capsule(sx + 2f, 24f + bob, sx - 2f, sy + 6f, 2.4f, 2.4f, Hex(0xA46830), Hex(0x7A4B1E), Hex(0x4E2D10));
                c.Tri(sx - 12f, sy + 6f, sx + 6f, sy + 12f, sx - 16f, sy + 44f, bladeMid);
                c.Tri(sx - 10f, sy + 8f, sx - 1f, sy + 10f, sx - 15f, sy + 42f, bladeHi);
                c.Capsule(sx - 11f, sy + 6f, sx + 6f, sy + 11f, 3.0f, 3.0f, gdHi, gdLt, gdMid);
                c.EndPart(ink, 2);
            }
            else if (clip == 2) // ATTACK
            {
                if (step == 0)
                {
                    c.BeginPart();
                    c.Capsule(26f, 48f + bob, 36f, 58f + bob, 2.5f, 2.5f, Hex(0x9E642C), Hex(0x7A4B1E), Hex(0x4E2D10));
                    c.Tri(28f, 56f + bob, 44f, 66f + bob, 16f, 88f + bob, bladeHi);
                    c.EndPart(ink, 2);
                }
                else if (step == 1)
                {
                    c.Bezier(54f, 76f, 86f, 54f, 62f, 20f, 3f, 6f, 2f, Color.white, gdHi, gdLt);
                    c.BeginPart();
                    c.Tri(54f, 36f, 66f, 48f, 92f, 38f, bladeHi);
                    c.EndPart(ink, 2);
                }
                else
                {
                    c.Bezier(62f, 58f, 84f, 38f, 62f, 18f, 2f, 4f, 1.5f, gdHi, gdLt, gdMid);
                    c.BeginPart();
                    c.Tri(52f, 28f, 64f, 36f, 86f, 18f, bladeMid);
                    c.EndPart(ink, 2);
                }
            }
            else // SKILL
            {
                if (step <= 1)
                {
                    c.Glow(50f, 76f, 20f + step * 6f, 20f + step * 6f, Hex(0xFFE066, 0.72f));
                    c.BeginPart();
                    c.Tri(40f, 62f + bob, 60f, 62f + bob, 50f, 93f, gdHi);
                    c.EndPart(ink, 2);
                }
                else
                {
                    c.Bezier(36f, 84f, 92f, 58f, 54f, 14f, 4f, 9f, 3f, Color.white, gdHi, gdLt);
                    c.BeginPart();
                    c.Tri(56f, 34f, 68f, 48f, 93f, 26f, bladeHi);
                    c.EndPart(ink, 2);
                }
            }
        }

        // =====================================================================
        // 1. SYLVA — ELVEN ARCHER (Exact Empire Warriors Dynamic Shooting Pose — Ref 2!)
        // =====================================================================
        static void DrawElvenArcher(CanvasHero c, float bob, float stride, int clip, int step)
        {
            Color ink = Hex(0x221A26);
            Color wHi = Hex(0xFFFFFF), wLt = Hex(0xEAF4F6), wMid = Hex(0xB8CDD8);
            Color skinHi = Hex(0xFFEED8), skin = Hex(0xF6CEAA), skinDk = Hex(0xCE9C76);
            Color slateHi = Hex(0x889EB4), slateMid = Hex(0x5E7288), slateDk = Hex(0x364454);
            Color gdHi = Hex(0xFFF098), gdLt = Hex(0xE8B430), gdMid = Hex(0xC28618), gdDk = Hex(0x7E500E);
            Color iceHi = Hex(0xE2FBFF), iceLt = Hex(0x80D8FA), iceMid = Hex(0x4692C4), iceDk = Hex(0x26547C);
            Color bracer = Hex(0x867CA6), bracerDk = Hex(0x524A70);
            Color boot = Hex(0x7C4832), bootDk = Hex(0x48261A);

            c.AuraGround(48f, 16f, 30f, 11f, Hex(0x1EA7FD));
            if (clip == 3 && step >= 1 && step <= 2)
                c.Glow(52f, 48f, 38f, 30f, Hex(0x38BDF8, 0.52f));

            bool shooting = clip >= 2;
            float lLift = (clip == 1 && step == 1) ? 4f : 0f;
            float rLift = (clip == 1 && step == 3) ? 4f : 0f;

            // Dark slate-navy back cloak hem
            c.BeginPart();
            c.Tri(42f, 44f + bob, 24f - stride * 0.4f, 16f + bob, 44f, 18f + bob, slateDk);
            c.EndPart(ink, 2);

            // 1. Wide agile ranger boots (exact Ref 2 dynamic archer footing!)
            c.BeginPart();
            if (shooting)
            {
                c.Capsule(40f, 28f + bob, 28f, 16f, 5.2f, 5.6f, boot, boot, bootDk);
                c.Capsule(54f, 28f + bob, 66f, 16f, 5.2f, 5.6f, boot, boot, bootDk);
            }
            else
            {
                c.Capsule(41f + stride, 28f + bob, 37f + stride, 16f + lLift, 5.2f, 5.6f, boot, boot, bootDk);
                c.Capsule(55f - stride, 28f + bob, 59f - stride, 16f + rLift, 5.2f, 5.6f, boot, boot, bootDk);
            }
            c.EndPart(ink, 2);

            // 2. Slate-blue Ranger Tunic + Flared Skirt + Golden Waist Belt
            c.BeginPart();
            c.Tri(31f, 25f + bob, 65f, 25f + bob, 48f, 42f + bob, slateMid);
            c.Ellipse(48f, 38f + bob, 11.5f, 11f, slateHi, slateMid, slateDk);
            c.Capsule(36f, 32f + bob, 60f, 32f + bob, 3.2f, 3.2f, gdHi, gdLt, gdMid); // golden waist belt!
            c.Tri(41f, 47f + bob, 55f, 47f + bob, 48f, 40f + bob, gdLt); // golden collar trim
            c.EndPart(ink, 2);

            if (shooting)
            {
                // === TU THE BAN CUNG (nhin sang phai): 8 khung/clip ===
                //   khung 0-2: keo day (tay keo tu nguc ve toi ma) | khung 3: THA DAY, mui ten roi cung
                //   khung 4-5: giu dang / day rung | khung 6-7: ha cung ve
                int s8 = CurS8;
                float[] pullT = { 0.30f, 0.70f, 1.00f, 0f, 0f, 0f, 0f, 0f };
                float[] aimT = { 0.75f, 0.90f, 1f, 1f, 1f, 0.85f, 0.55f, 0.25f };
                float pull = pullT[s8];
                float aim = aimT[s8];
                bool arrowOn = s8 <= 2;
                float hx = Mathf.Lerp(64f, 70f, aim);          // tay cam cung (phia truoc)
                float hy = Mathf.Lerp(40f, 50f, aim) + bob;
                float stringRestX = hx - 5f;
                float nx = Mathf.Lerp(stringRestX, 53f, pull);  // tay keo day (ve toi ma)
                float ny = hy - Mathf.Lerp(0f, 2f, pull);
                float tipY = 25f;                               // nua chieu cao cung

                // Duoi toc trang bay ra sau
                c.BeginPart();
                float tailSwing = (s8 == 3 || s8 == 4) ? 5f : 0f;
                c.Bezier(36f, 58f + bob, 21f, 66f + bob + tailSwing, 11f, 55f + bob, 8.5f, 9.0f, 4.5f, wHi, wLt, wMid);
                c.Capsule(34f, 56f + bob, 39f, 61f + bob, 3.2f, 3.2f, Hex(0x4A7868), Hex(0x2E5046), Hex(0x1C342E));
                c.EndPart(ink, 2);

                // Dau + tai nhon + mai trang
                c.BeginPart();
                c.Ellipse(46f, 54f + bob, 10f, 9.5f, skinHi, skin, skinDk);
                c.EndPart(ink, 2);
                c.BeginPart();
                c.Bezier(55f, 60f + bob, 44f, 65f + bob, 36f, 47f + bob, 5.5f, 9.5f, 4.0f, wHi, wLt, wMid);
                c.EndPart(ink, 2);
                c.BeginPart();
                c.Tri(38f, 56f + bob, 40f, 50f + bob, 24f, 60f + bob, skin);
                c.EndPart(ink, 2);

                // Canh tay CAM CUNG duoi thang ve phia truoc
                c.BeginPart();
                c.Capsule(50f, 44f + bob, hx, hy, 4.4f, 4.0f, skinHi, skin, skinDk);
                c.EndPart(ink, 2);

                // CUNG DUNG DOC truoc mat, bung ra phia truoc, canh vang o 2 dau
                c.BeginPart();
                c.Bezier(hx - 5f, hy + tipY, hx + 22f, hy, hx - 5f, hy - tipY, 3.0f, 5.6f, 3.0f, iceHi, iceLt, iceMid);
                c.Capsule(hx - 5f, hy + tipY, hx - 1f, hy + tipY - 7f, 3.6f, 3.2f, gdHi, gdLt, gdMid);
                c.Capsule(hx - 5f, hy - tipY, hx - 1f, hy - tipY + 7f, 3.6f, 3.2f, gdHi, gdLt, gdMid);
                c.Ellipse(hx + 2f, hy, 4.8f, 5.4f, iceLt, bracer, bracerDk);   // bao tay cam cung
                c.EndPart(ink, 2);

                // DAY CUNG: 2 nua noi dau cung -> diem moc day (tay keo)
                c.BeginPart();
                c.Line(hx - 5f, hy + tipY, nx, ny, 1.2f, iceHi);
                c.Line(nx, ny, hx - 5f, hy - tipY, 1.2f, iceHi);
                c.EndPart(ink, 1);

                // MUI TEN dat tren tay cam cung, huong thang ve phia truoc (chi co khi dang keo)
                if (arrowOn)
                {
                    c.BeginPart();
                    c.Capsule(nx, ny, hx + 9f, hy, 1.3f, 1.5f, wHi, iceLt, iceMid);
                    c.Tri(hx + 8f, hy + 3.2f, hx + 8f, hy - 3.2f, hx + 16f, hy, iceHi);
                    c.Tri(nx, ny, nx + 4f, ny + 3f, nx + 4f, ny, iceMid);   // long vu
                    c.EndPart(ink, 1);
                }

                // Canh tay KEO DAY: tu vai ve tay keo
                c.BeginPart();
                c.Capsule(46f, 43f + bob, nx, ny, 4.2f, 4.0f, skinHi, skin, skinDk);
                c.Ellipse(nx, ny, 4.2f, 4.0f, bracer, bracer, bracerDk);
                c.EndPart(ink, 2);

                // Hieu ung tha day: loe sang dau cung + vet gio
                if (s8 == 3)
                {
                    c.Glow(hx + 15f, hy, 12f, 11f, Hex(0x67E8F9, 0.80f));
                    c.Line(hx + 10f, hy, hx + 22f, hy, 1.4f, wHi);
                }
                else if (clip == 3 && s8 >= 2 && s8 <= 4)
                {
                    c.Glow(hx + 8f, hy, 15f, 15f, Hex(0x38BDF8, 0.62f));
                }
            }
            else
            {
                // === IDLE / WALK POSE (Matching Ref 2 Sylva Idle!) ===
                // Fluffy high white ponytail behind head
                c.BeginPart();
                c.Ellipse(44f, 68f + bob, 11f, 8.5f, wHi, wLt, wMid);
                c.Capsule(40f, 62f + bob, 50f, 62f + bob, 3.0f, 3.0f, Hex(0x4A7868), Hex(0x2E5046), Hex(0x1C342E));
                c.EndPart(ink, 2);

                // Pointed elf ears + clean faceless peach head + sweeping white bangs!
                c.BeginPart();
                c.Tri(37f, 58f + bob, 40f, 51f + bob, 24f, 64f + bob, skin);
                c.Tri(58f, 58f + bob, 55f, 51f + bob, 68f, 63f + bob, skinDk);
                c.EndPart(ink, 2);

                c.BeginPart();
                c.Ellipse(48f, 53f + bob, 10.2f, 9.6f, skinHi, skin, skinDk);
                c.EndPart(ink, 2);

                c.BeginPart();
                c.Bezier(36f, 58f + bob, 48f, 66f + bob, 60f, 54f + bob, 4.5f, 8.5f, 5.2f, wHi, wLt, wMid);
                c.Bezier(38f, 59f + bob, 38f, 49f + bob, 44f, 43f + bob, 6.2f, 5.5f, 2.5f, wHi, wLt, wMid);
                c.EndPart(ink, 2);

                // Signature curved ice-blue & twin-gold-wing crescent bow held low across front!
                float bx = clip == 1 ? stride * 0.4f : 0f;
                c.BeginPart();
                c.Bezier(19f + bx, 46f + bob, 44f + bx, 18f + bob, 78f + bx, 36f + bob, 3.2f, 6.4f, 3.0f, iceHi, iceLt, iceMid);
                c.Capsule(36f + bx, 32f + bob, 42f + bx, 24f + bob, 4.5f, 4.2f, gdHi, gdLt, gdMid);
                c.Capsule(47f + bx, 30f + bob, 54f + bx, 23f + bob, 4.5f, 4.2f, gdHi, gdLt, gdMid);
                c.Ellipse(44f + bx, 29f + bob, 5.5f, 5.0f, iceLt, bracer, bracerDk);
                c.EndPart(ink, 2);
            }
        }

        // =====================================================================
        // 2. AELIN — HIGH ARCHMAGE (Exact Empire Warriors Battle Lunge — Ref 3!)
        // =====================================================================
        static void DrawHighArchmage(CanvasHero c, float bob, float stride, int clip, int step)
        {
            Color ink = Hex(0x281B12);
            Color gdHi = Hex(0xFFF6B0), gdLt = Hex(0xF6CA48), gdMid = Hex(0xCC901E), gdDk = Hex(0x80540E);
            Color hairHi = Hex(0xFFF5B8), hairMid = Hex(0xF0CE6C), hairDk = Hex(0xC2983C);
            Color robeHi = Hex(0xFFFFFF), robeMid = Hex(0xEAECE8), robeDk = Hex(0xB8C2BC);
            Color tealHi = Hex(0x469888), tealMid = Hex(0x2A6B5E), tealDk = Hex(0x18423A);
            Color skinHi = Hex(0xFFEED8), skin = Hex(0xF8D2AE), skinDk = Hex(0xCE9C78);
            Color smoke = Hex(0x262024), ember = Hex(0xE88224);

            c.AuraGround(48f, 16f, 30f, 11f, Hex(0x22D3EE));
            if (clip == 3 && step >= 1 && step <= 2)
                c.Glow(50f, 50f, 38f, 34f, Hex(0x22D3EE, 0.55f));

            bool casting = (clip == 2 && step <= 2) || (clip == 3 && step <= 2);
            float sway = clip == 1 ? stride * 0.4f : 0f;

            // 1. Flowing Emerald-Teal Open Archmage Coat + White Inner Skirt & Agile Legs (exact Ref 3!)
            c.BeginPart();
            if (casting)
            {
                // Wide heroic casting lunge like Ref 3!
                c.Tri(38f, 48f + bob, 14f, 26f + bob, 44f, 24f + bob, tealMid); // coat billowing left!
                c.Capsule(36f, 30f + bob, 24f, 16f, 5.2f, 5.2f, robeHi, robeMid, robeDk);
                c.Capsule(50f, 30f + bob, 60f, 16f, 5.2f, 5.2f, robeHi, robeMid, robeDk);
                c.Tri(26f, 20f + bob, 58f, 20f + bob, 44f, 46f + bob, robeHi);
            }
            else
            {
                c.Tri(24f - sway, 18f + bob, 72f - sway, 18f + bob, 48f, 50f + bob, tealMid);
                c.Tri(33f, 17f + bob, 63f, 17f + bob, 48f, 46f + bob, robeHi);
                c.Capsule(40f + stride * 0.5f, 22f + bob, 39f + stride * 0.5f, 14f, 4.4f, 4.6f, robeMid, robeMid, robeDk);
                c.Capsule(56f - stride * 0.5f, 22f + bob, 57f - stride * 0.5f, 14f, 4.4f, 4.6f, robeMid, robeMid, robeDk);
            }
            c.EndPart(ink, 2);

            // Emerald-Teal Coat lapels + Bold Golden V-Chestplate!
            float cx = casting ? 44f : 48f;
            c.BeginPart();
            c.Tri(cx - 14f, 48f + bob, cx - 3f, 48f + bob, cx - 10f, 30f + bob, tealHi);
            c.Tri(cx + 3f, 48f + bob, cx + 14f, 48f + bob, cx + 10f, 30f + bob, tealMid);
            c.Tri(cx - 8f, 48f + bob, cx + 8f, 48f + bob, cx, 30f + bob, gdLt);
            c.Tri(cx - 6f, 47f + bob, cx + 4f, 47f + bob, cx, 33f + bob, gdHi);
            c.EndPart(ink, 2);

            if (casting)
            {
                // === EXACT IMAGE 3 CASTING POSE! ===
                // Rear left arm with dark smoke & golden ember swirl!
                c.BeginPart();
                c.Bezier(24f, 40f + bob, 14f, 52f + bob, 18f, 66f + bob, 6.5f, 7.5f, 3.0f, smoke, smoke, ink);
                c.Tri(14f, 60f + bob, 24f, 60f + bob, 16f, 73f + bob, ember);
                c.EndPart(ink, 2);

                c.BeginPart();
                c.Capsule(34f, 46f + bob, 24f, 43f + bob, 4.6f, 4.2f, tealHi, tealMid, tealDk);
                c.Ellipse(23f, 43f + bob, 4.5f, 4.2f, skinHi, skin, skinDk);
                c.EndPart(ink, 2);

                // Front right arm thrusting LONG JAGGED GOLDEN STAFF diagonally forward-right!
                c.BeginPart();
                c.Capsule(50f, 46f + bob, 66f, 48f + bob, 4.6f, 4.2f, tealHi, tealMid, tealDk);
                c.EndPart(ink, 2);

                c.BeginPart();
                c.Capsule(48f, 36f + bob, 82f, 62f + bob, 2.2f, 2.4f, Hex(0xA46A28), Hex(0x7C4C1A), Hex(0x4E2E0E));
                // Ornate jagged golden staff blade-head thrust forward!
                c.Tri(72f, 54f + bob, 82f, 66f + bob, 94f, 73f + bob, gdHi);
                c.Tri(74f, 58f + bob, 84f, 62f + bob, 76f, 46f + bob, gdMid);
                c.Bezier(78f, 64f + bob, 86f, 72f + bob, 94f, 72f + bob, 3.0f, 3.6f, 1.8f, gdHi, gdLt, gdMid);
                c.EndPart(ink, 2);

                c.BeginPart();
                c.Ellipse(66f, 48f + bob, 4.6f, 4.4f, skinHi, skin, skinDk);
                c.EndPart(ink, 2);

                if (step == 1 || clip == 3)
                {
                    c.Glow(88f, 68f + bob, 14f, 14f, Hex(0x38BDF8, 0.72f));
                    c.Disc(88f, 68f + bob, 4.5f, Color.white);
                }
            }
            else
            {
                // Idle / Walk: Tall upright jagged golden staff on left + golden pauldrons
                c.BeginPart();
                c.Ellipse(34f, 49f + bob, 6.5f, 5.2f, gdHi, gdLt, gdMid);
                c.Ellipse(62f, 49f + bob, 6.5f, 5.2f, gdHi, gdLt, gdMid);
                c.EndPart(ink, 2);

                c.BeginPart();
                c.Ellipse(68f, 44f + bob, 4.6f, 4.2f, skinHi, skin, skinDk);
                c.EndPart(ink, 2);

                float sx = 24f + stride * 0.25f;
                c.BeginPart();
                c.Capsule(sx, 14f + bob, sx, 64f + bob, 2.2f, 2.2f, Hex(0xA46A28), Hex(0x7C4C1A), Hex(0x4E2E0E));
                c.Tri(sx - 6f, 58f + bob, sx + 6f, 64f + bob, sx - 2f, 84f + bob, gdLt);
                c.Tri(sx - 8f, 64f + bob, sx + 2f, 70f + bob, sx - 8f, 78f + bob, gdHi);
                c.EndPart(ink, 2);

                c.BeginPart();
                c.Ellipse(sx + 1f, 44f + bob, 4.4f, 4.2f, skinHi, skin, skinDk);
                c.EndPart(ink, 2);
            }

            // 2. Clean Faceless Peach Head + Long Pointed Elf Ears + Flowing Blonde Hair + TALL ZIGZAG GOLDEN HORNS!
            float hx = casting ? 44f : 48f;
            float hy = 56f + bob;
            c.BeginPart();
            c.Tri(hx - 8f, hy + 4f, hx - 7f, hy - 2f, hx - 22f, hy + 10f, skin);
            c.Tri(hx + 8f, hy + 4f, hx + 7f, hy - 2f, hx + 20f, hy + 10f, skin);
            c.EndPart(ink, 2);

            c.BeginPart();
            c.Ellipse(hx, hy, 9.5f, 9.2f, skinHi, skin, skinDk);
            c.EndPart(ink, 2);

            // Flowing golden-blonde hair curtains!
            c.BeginPart();
            c.Bezier(hx - 2f, hy + 10f, hx - 14f, hy + 2f, hx - 16f - (casting ? 8f : 0f), hy - 10f, 5.2f, 6.2f, 3.6f, hairHi, hairMid, hairDk);
            c.Bezier(hx + 2f, hy + 10f, hx + 12f, hy + 2f, hx + 12f, hy - 10f, 5.2f, 5.5f, 3.2f, hairHi, hairMid, hairDk);
            c.Tri(hx - 5f, hy + 6f, hx + 5f, hy + 6f, hx, hy + 13f, gdLt); // golden forehead tiara point!
            c.EndPart(ink, 2);

            // ICONIC TWIN ZIGZAG GOLDEN HORNS (exact Ref 3!)
            c.BeginPart();
            c.Capsule(hx - 5f, hy + 10f, hx - 12f, hy + 20f, 3.6f, 3.2f, gdHi, gdMid, gdDk);
            c.Capsule(hx - 12f, hy + 20f, hx - 5f, hy + 32f, 3.2f, 2.2f, gdHi, gdLt, gdMid);
            c.Capsule(hx + 5f, hy + 10f, hx + 12f, hy + 20f, 3.6f, 3.2f, gdHi, gdMid, gdDk);
            c.Capsule(hx + 12f, hy + 20f, hx + 5f, hy + 32f, 3.2f, 2.2f, gdHi, gdLt, gdMid);
            c.EndPart(ink, 2);
        }

        // =====================================================================
        // 3. VEXIA — SHADOW ASSASSIN (Ref 1 Crouched Stance + Fierce Whirlwind & Razor Dash Slashes!)
        // =====================================================================
        static void DrawShadowAssassin(CanvasHero c, float bob, float stride, int clip, int step)
        {
            Color ink = Hex(0x1E1226);
            Color wHi = Hex(0xFFFFFF), wLt = Hex(0xF0EAF4), wMid = Hex(0xC2B8CC);
            Color skinHi = Hex(0xFFEED8), skin = Hex(0xF4CFAF), skinDk = Hex(0xC69A7C);
            Color purpHi = Hex(0x745882), purpMid = Hex(0x523A60), purpDk = Hex(0x301E3A);
            Color bootLt = Hex(0x4E3852), bootDk = Hex(0x28182C);
            Color bldHi = Hex(0xFFFFFF), bldLt = Hex(0xE2E8F0), bldMid = Hex(0xA4B2C2);
            Color slashLt = Hex(0xFAF4FF), slashMid = Hex(0xC8A4F2), slashDk = Hex(0x8848CC);
            Color neonMag = Hex(0xF068FF);

            c.AuraGround(48f, 16f, 31f, 11.5f, Hex(0x9333EA));
            bool isSpinSlash = (clip == 2 && step == 1) || (clip == 3 && step == 1);
            bool isDashSlash = (clip == 2 && step == 2) || (clip == 3 && step == 2);
            bool isCoil = (clip == 2 && step == 0) || (clip == 3 && step == 0);

            if (clip == 3 && step >= 1 && step <= 2)
                c.Glow(48f, 46f, 44f, 36f, Hex(0xA855F7, 0.62f));

            float drop = isCoil ? -4f : (isSpinSlash ? -5f : (isDashSlash ? -3f : 0f));
            float lean = clip == 1 ? 3f : (isCoil ? -4f : (isSpinSlash ? 3f : (isDashSlash ? 9f : 0f)));
            float lLift = (clip == 1 && step == 1) ? 5f : 0f;
            float rLift = (clip == 1 && step == 3) ? 5f : 0f;
            float by = bob + drop;

            // BACK HALF of 360° Whirlwind Crescent Ring (behind Vexia on spin frames — exact Ref 1 & 3!)
            if (isSpinSlash)
            {
                c.BeginPart();
                c.Bezier(8f, 42f, 42f, 84f, 88f, 54f, 2.5f, 10.5f, 3.0f, slashLt, slashMid, slashDk);
                c.Bezier(12f, 44f, 44f, 78f, 84f, 54f, 1.8f, 5.5f, 1.8f, Color.white, slashLt, slashMid);
                c.EndPart(ink, 2);
            }

            // 1. HUGE PUFFY BILLOWING WHITE PONYTAIL (whips dramatically during spin/dash!)
            c.BeginPart();
            if (isSpinSlash || isDashSlash)
            {
                c.Bezier(46f + lean, 66f + by, 22f, 74f + by, 8f, 52f + by, 10f, 11.5f, 4.5f, wHi, wLt, wMid);
            }
            else
            {
                c.Ellipse(44f - lean * 0.4f, 70f + by, 14.5f, 12.5f, wHi, wLt, wMid);
                c.Capsule(36f - lean * 0.4f, 68f + by, 36f - lean * 0.4f, 52f + by, 8.5f, 6.5f, wHi, wLt, wMid);
            }
            c.EndPart(ink, 2);

            // 2. WIDE CROUCHED A-STANCE LEGS (dynamic lunge on dash/spin!)
            c.BeginPart();
            if (isDashSlash)
            {
                c.Capsule(40f + lean, 32f + by, 20f, 16f, 5.4f, 5.0f, skinHi, skin, skinDk);
                c.Capsule(30f, 24f + by, 14f, 14f, 5.6f, 5.0f, bootLt, bootLt, bootDk);
            }
            else
            {
                c.Capsule(40f + lean, 34f + by, 31f + stride, 25f + by * 0.5f, 5.2f, 5.0f, skinHi, skin, skinDk);
                c.Capsule(32f + stride, 26f + by * 0.5f, 23f + stride, 15f + lLift, 5.6f, 5.2f, bootLt, bootLt, bootDk);
            }
            c.EndPart(ink, 2);

            c.BeginPart();
            if (isDashSlash)
            {
                c.Capsule(56f + lean, 32f + by, 76f, 20f, 5.4f, 5.0f, skinHi, skin, skinDk);
                c.Capsule(66f, 25f + by, 80f, 14f, 5.6f, 5.2f, bootLt, bootLt, bootDk);
            }
            else
            {
                c.Capsule(58f + lean, 34f + by, 67f - stride, 25f + by * 0.5f, 5.2f, 5.0f, skinHi, skin, skinDk);
                c.Capsule(66f - stride, 26f + by * 0.5f, 75f - stride, 15f + rLift, 5.6f, 5.2f, bootLt, bootLt, bootDk);
            }
            c.EndPart(ink, 2);

            // 3. PURPLE CORSET + EXPOSED PEACH MIDRIFF + POINTED LOINCLOTH
            c.BeginPart();
            c.Ellipse(49f + lean, 36f + by, 10.5f, 6.5f, skinHi, skin, skinDk);
            c.Ellipse(49f + lean, 44f + by, 11.5f, 7.5f, purpHi, purpMid, purpDk);
            c.Tri(40f + lean, 34f + by, 58f + lean, 34f + by, 49f + lean, 18f + by, purpMid);
            c.EndPart(ink, 2);

            // 4. IDLE / WALK / COIL BLADES (behind arms)
            if (clip == 0 || (clip >= 2 && step == 3))
            {
                c.BeginPart();
                c.Bezier(24f, 30f + by, 6f, 52f + by, 22f, 80f + by, 4.5f, 8.8f, 1.6f, bldHi, bldLt, bldMid);
                c.EndPart(ink, 2);
                c.BeginPart();
                c.Bezier(74f, 32f + by, 86f, 52f + by, 75f, 76f + by, 4.2f, 6.8f, 1.6f, bldHi, bldLt, bldMid);
                c.EndPart(ink, 2);
            }
            else if (clip == 1)
            {
                float sw = stride * 0.4f;
                c.BeginPart();
                c.Bezier(26f + sw, 32f + by, 8f + sw, 44f + by, 14f + sw, 68f + by, 4.0f, 7.2f, 1.5f, bldHi, bldLt, bldMid);
                c.Bezier(68f - sw, 30f + by, 82f - sw, 42f + by, 76f - sw, 64f + by, 3.8f, 6.4f, 1.5f, bldHi, bldLt, bldMid);
                c.EndPart(ink, 2);
            }
            else if (isCoil)
            {
                // Deadly coiled wind-up: both silver blades crossed tight + violet spark!
                c.Glow(48f + lean, 46f + by, 22f, 18f, Hex(0xA855F7, 0.48f));
                c.BeginPart();
                c.Bezier(28f + lean, 34f + by, 12f + lean, 54f + by, 38f + lean, 76f + by, 4.2f, 8.0f, 1.6f, bldHi, bldLt, bldMid);
                c.EndPart(ink, 2);
                c.BeginPart();
                c.Bezier(66f + lean, 34f + by, 82f + lean, 54f + by, 56f + lean, 76f + by, 4.2f, 8.0f, 1.6f, bldHi, bldLt, bldMid);
                c.EndPart(ink, 2);
            }

            // 5. ARMS WITH STRIPED WRAPS & DARK GAUNTLETS
            c.BeginPart();
            if (isSpinSlash)
            {
                c.Capsule(38f + lean, 46f + by, 18f, 38f + by, 5.2f, 5.0f, wLt, bootLt, bootDk);
            }
            else if (isDashSlash)
            {
                c.Capsule(38f + lean, 46f + by, 20f, 44f + by, 5.0f, 4.8f, wLt, bootLt, bootDk);
            }
            else
            {
                c.Capsule(38f + lean, 48f + by, 27f + lean, 34f + by, 5.2f, 5.2f, wLt, bootLt, bootDk);
                c.Capsule(36f + lean, 47f + by, 31f + lean, 42f + by, 3.6f, 3.6f, wHi, wLt, wMid);
            }
            c.EndPart(ink, 2);

            c.BeginPart();
            if (isSpinSlash || isDashSlash)
            {
                c.Capsule(58f + lean, 46f + by, 78f, 38f + by, 5.0f, 5.2f, bootLt, bootLt, bootDk);
            }
            else
            {
                c.Capsule(60f + lean, 47f + by, 72f + lean, 36f + by, 5.0f, 5.2f, bootLt, bootLt, bootDk);
            }
            c.EndPart(ink, 2);

            // 6. HEAD + ELF EARS + SWEEPING WHITE ASYMMETRIC BANGS (clean faceless chibi!)
            float hx = 52f + lean, hy = 56f + by;
            c.BeginPart();
            c.Tri(hx - 8f, hy + 5f, hx - 7f, hy - 1f, hx - 25f, hy + 14f, skin);
            c.Tri(hx + 7f, hy + 8f, hx + 11f, hy + 4f, hx + 16f, hy + 19f, skinDk);
            c.EndPart(ink, 2);

            c.BeginPart();
            c.Ellipse(hx, hy, 11.2f, 10.6f, skinHi, skin, skinDk);
            c.Tri(hx + 1f, hy + 6f, hx + 9f, hy + 4f, hx + 4f, hy - 2f, Hex(0x362C28));
            c.EndPart(ink, 2);

            c.BeginPart();
            c.Capsule(hx - 11f, hy + 12f, hx + 6f, hy + 14f, 4.2f, 4.0f, purpHi, purpMid, purpDk);
            c.EndPart(ink, 2);

            c.BeginPart();
            c.Bezier(hx + 4f, hy + 11f, hx - 9f, hy + 9f, hx - 7f, hy - 11f, 6.8f, 8.2f, 3.0f, wHi, wLt, wMid);
            c.Bezier(hx + 2f, hy + 11f, hx + 12f, hy + 8f, hx + 10f, hy - 4f, 5.2f, 5.4f, 2.6f, wHi, wLt, wMid);
            c.EndPart(ink, 2);

            // 7. FOREGROUND ASSASSIN SLASH SMEARS & RAZOR TRAILS (EXACT REF 1, 2, 3, 4!)
            if (isSpinSlash)
            {
                // HUGE SWEEPING FRONT CRESCENT WHIRLWIND ARC + SILVER BLADE TIP (Ref 1 & 3!)
                c.BeginPart();
                c.Bezier(6f, 38f, 52f, 10f, 92f, 48f, 3.0f, 11.5f, 2.8f, slashLt, slashMid, slashDk);
                c.Bezier(12f, 36f, 54f, 15f, 89f, 46f, 2.2f, 6.2f, 2.0f, Color.white, slashLt, bldLt);
                c.EndPart(ink, 2);
                // Bright razor gleam along leading blade edge!
                c.Bezier(22f, 28f, 58f, 16f, 92f, 46f, 1.5f, 3.2f, 1.2f, Color.white, Color.white, neonMag);

                if (clip == 3)
                {
                    // Skill extra upper-front purple blitz arc!
                    c.Bezier(8f, 62f, 52f, 88f, 92f, 56f, 2.2f, 5.0f, 2.0f, Color.white, neonMag, slashDk);
                }
            }
            else if (isDashSlash)
            {
                // BLAZING HORIZONTAL ASSASSIN SPEED-SLASH STREAKS + TWIN RAZOR SMEARS (Ref 2 & 4!)
                c.BeginPart();
                // Sleek rear blade trailing back
                c.Bezier(22f, 42f + by, 6f, 56f + by, 18f, 76f + by, 3.5f, 6.5f, 1.5f, bldHi, bldLt, bldMid);
                // Extended forward curved blade slicing clean across!
                c.Bezier(68f, 42f + by, 86f, 46f + by, 93f, 32f + by, 4.0f, 6.2f, 1.6f, bldHi, bldLt, bldMid);
                c.EndPart(ink, 2);

                // Electric violet + white razor speed-slash ribbons across enemy! (Exact Ref 2 & 4!)
                c.Glow(58f, 34f, 38f, 14f, new Color(0.75f, 0.22f, 1f, 0.55f));
                c.Bezier(8f, 24f, 50f, 32f, 94f, 40f, 2.5f, 5.5f, 2.2f, neonMag, slashDk, slashDk);
                c.Bezier(12f, 25f, 52f, 33f, 94f, 41f, 1.4f, 2.6f, 1.2f, Color.white, Color.white, slashLt);
                if (clip == 3)
                {
                    c.Bezier(10f, 52f, 52f, 44f, 94f, 26f, 2.2f, 5.0f, 2.0f, neonMag, slashDk, slashDk);
                    c.Bezier(14f, 51f, 52f, 44f, 94f, 27f, 1.2f, 2.4f, 1.2f, Color.white, Color.white, slashLt);
                }
            }
        }

        // =========================================================================
        // 4 CLOSE-UP HERO AVATAR PORTRAITS (64x64 Pixel-Art matching user references!)
        //   0: ALDRIC — Royal Knight    (Golden crown + violet gem, blonde hair, fierce blue eyes, gold cape)
        //   1: SYLVA  — Elven Archer    (White swept hair + maroon ribbon, elf ears, blue eye, steel arrow)
        //   2: AELIN  — High Archmage   (Long blonde hair, golden upswept brows, emerald eyes, teal-gold collar)
        //   3: VEXIA  — Shadow Assassin (Silver hair, dark steel V-tiara, glowing violet eyes, dark cloak)
        // =========================================================================
        public static Sprite GenerateHeroAvatar(int heroIndex, bool circleClip)
        {
            int h = ((heroIndex % HeroCount) + HeroCount) % HeroCount;
            string key = "hero_avatar_v1_" + h + (circleClip ? "_c" : "_s");
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new Canvas64();
            switch (h)
            {
                case 0: DrawAvatarAldric(c); break;
                case 1: DrawAvatarSylva(c); break;
                case 2: DrawAvatarAelin(c); break;
                default: DrawAvatarVexia(c); break;
            }

            // Clean silhouette framing (circular for bottom-left HUD medallion, crisp rounded square for Hero roster)
            Color ink = Hex(0x1E1418);
            if (circleClip)
            {
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        float dx = x - 31.5f;
                        float dy = y - 31.5f;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        int i = y * Size + x;
                        if (d > 30.8f) c.Px[i] = new Color32(0, 0, 0, 0);
                        else if (d > 29.2f) c.Px[i] = ink;
                    }
            }
            else
            {
                for (int y = 0; y < Size; y++)
                    for (int x = 0; x < Size; x++)
                    {
                        bool corner = (x < 2 || x > Size - 3) && (y < 2 || y > Size - 3);
                        bool edge = x == 0 || x == Size - 1 || y == 0 || y == Size - 1
                            || ((x == 1 || x == Size - 2) && (y == 2 || y == Size - 3))
                            || ((y == 1 || y == Size - 2) && (x == 2 || x == Size - 3));
                        int i = y * Size + x;
                        if (corner) c.Px[i] = new Color32(0, 0, 0, 0);
                        else if (edge) c.Px[i] = ink;
                    }
            }
            return c.Build(key);
        }

        static void FillBgGrad(Canvas64 c, Color topLeft, Color mid, Color botRight)
        {
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                {
                    float t = Mathf.Clamp01((x * 0.45f + (Size - 1 - y) * 0.55f) / (Size - 1f));
                    Color col = t < 0.5f ? Color.Lerp(topLeft, mid, t * 2f) : Color.Lerp(mid, botRight, (t - 0.5f) * 2f);
                    c.Put(x, y, col, false);
                }
        }

        static void DrawAvatarAldric(Canvas64 c)
        {
            Color ink = Hex(0x2E180B);
            Color skinHi = Hex(0xE8A86C), skinLt = Hex(0xD48A4C), skinMid = Hex(0xBA7038), skinDk = Hex(0x884820);
            Color hairHi = Hex(0xF6C652), hairMid = Hex(0xD28E28), hairDk = Hex(0x8E5016);
            Color gHi = Hex(0xFFF098), gLt = Hex(0xF4BE3C), gMid = Hex(0xC9881E), gDk = Hex(0x7A480E);
            Color gemHi = Hex(0xBEB8E8), gemMid = Hex(0x7B78A6), gemDk = Hex(0x4A476E);
            Color cloakLt = Hex(0xFAF4E4), cloakMid = Hex(0xD2C4A8);

            FillBgGrad(c, Hex(0xFAE29A), Hex(0xDDA048), Hex(0x9C5A22));

            // Back spiky golden hair sweeping left
            c.Tri(2, 34, 16, 46, 18, 22, hairMid, false);
            c.Tri(4, 24, 16, 32, 16, 10, hairDk, false);
            c.Tri(3, 44, 15, 52, 19, 36, hairHi, false);
            c.Line(3, 34, 15, 45, ink, 1, false);
            c.Line(5, 22, 15, 11, ink, 1, false);

            // Neck & golden collar at bottom-left
            c.Rect(14, 0, 38, 15, skinDk, false);
            c.Rect(18, 0, 34, 14, skinMid, false);
            c.Tri(8, 0, 26, 0, 18, 12, gMid, false);
            c.Line(12, 8, 26, 2, gHi, 2, false);
            c.Line(11, 9, 25, 3, ink, 1, false);

            // Face 3/4 turned fiercely right
            c.Orb(34, 30, 18, 21, skinHi, skinLt, skinMid, skinDk, false);
            // Jawline & chin contour
            c.Tri(20, 20, 48, 22, 41, 8, skinMid, false);
            c.Tri(23, 18, 44, 20, 39, 10, skinLt, false);
            c.Line(19, 22, 26, 10, ink, 2, false);
            c.Line(26, 10, 41, 8, ink, 2, false);
            c.Line(41, 8, 50, 19, ink, 2, false);

            // Left ear + sideburn
            c.Orb(16, 28, 4.5f, 6.5f, skinLt, skinMid, skinDk, skinDk, false);
            c.Arc(16, 28, 4.5f, 6.5f, 110f, 260f, 1, ink, false);
            c.Tri(14, 42, 22, 44, 19, 26, hairMid, false);
            c.Line(19, 41, 18, 26, ink, 1, false);

            // Brow shadow & fierce nose bridge
            c.Rect(24, 33, 49, 40, skinDk, false);
            c.Tri(37, 36, 44, 36, 45, 22, skinLt, false);
            c.Line(42, 34, 46, 24, skinHi, 2, false);
            c.Line(46, 24, 42, 21, ink, 2, false);
            c.Put(41, 22, ink, false);

            // Intense left eye (steel blue) + shadowed right eye
            c.Rect(28, 30, 37, 34, Hex(0xF5F7FA), false);
            c.Rect(31, 30, 35, 34, Hex(0x88A8DC), false);
            c.Rect(33, 31, 34, 33, Hex(0x1E2A40), false);
            c.Put(32, 33, Color.white, false);
            c.Line(27, 34, 38, 33, ink, 2, false);
            c.Line(29, 29, 36, 30, ink, 1, false);

            // Shadowed right eye glimpse
            c.Rect(45, 30, 50, 33, Hex(0x4E3224), false);
            c.Put(47, 31, Hex(0x88A8DC), false);

            // Heavy angled golden eyebrows
            c.Line(22, 39, 38, 35, hairDk, 3, false);
            c.Line(23, 40, 38, 36, hairMid, 2, false);
            c.Line(22, 38, 38, 34, ink, 1, false);
            c.Line(43, 35, 53, 38, hairDk, 3, false);
            c.Line(43, 34, 53, 37, ink, 1, false);

            // Resolute frowning mouth
            c.Line(32, 14, 45, 17, ink, 2, false);
            c.Line(34, 12, 42, 13, skinDk, 1, false);

            // Top golden hair dome above crown
            c.Orb(31, 51, 19, 12, hairHi, hairMid, hairMid, hairDk, false);
            c.Arc(31, 51, 19, 12, 15f, 165f, 2, ink, false);

            // Royal Golden Crown with central violet-slate gem!
            c.Arc(33, 48, 22, 9, 195f, 345f, 6, gMid, false);
            c.Arc(33, 49, 22, 9, 200f, 340f, 3, gLt, false);
            // 3 crown spires (left, central tall peak, right)
            c.Tri(11, 45, 20, 44, 13, 59, gLt, false);
            c.Tri(13, 45, 19, 45, 14, 57, gHi, false);
            c.Tri(23, 43, 32, 42, 27, 52, gMid, false);
            c.Tri(33, 42, 54, 43, 45, 62, gLt, false);
            c.Tri(36, 43, 50, 44, 45, 59, gHi, false);
            // Crown ink outline
            c.Line(11, 45, 13, 59, ink, 2, false);
            c.Line(13, 59, 22, 46, ink, 2, false);
            c.Line(22, 46, 27, 52, ink, 2, false);
            c.Line(27, 52, 34, 44, ink, 2, false);
            c.Line(34, 44, 45, 62, ink, 2, false);
            c.Line(45, 62, 55, 44, ink, 2, false);
            c.Arc(33, 47, 22, 9, 198f, 342f, 2, ink, false);
            // Violet-slate gem on crown front
            c.Orb(44, 49, 4.2f, 5.5f, gemHi, gemMid, gemMid, gemDk, false);
            c.Arc(44, 49, 4.5f, 5.8f, 0f, 360f, 1, ink, false);
            c.Put(43, 51, Color.white, false);

            // Foreground right white-gold cape & pauldron edge
            c.Tri(42, 0, 63, 0, 63, 30, cloakLt, false);
            c.Tri(48, 0, 63, 0, 63, 22, cloakMid, false);
            c.Tri(53, 0, 63, 0, 63, 18, gLt, false);
            c.Line(42, 0, 63, 30, ink, 2, false);
            c.Line(53, 0, 63, 18, ink, 2, false);
        }

        static void DrawAvatarSylva(Canvas64 c)
        {
            Color ink = Hex(0x281B30);
            Color skinHi = Hex(0xFFF0DC), skinLt = Hex(0xFAD0AE), skinMid = Hex(0xE2A884), skinDk = Hex(0xAF7456);
            Color blush = Hex(0xF6A6A6);
            Color hairHi = Hex(0xF6FCFE), hairLt = Hex(0xDCF0F6), hairMid = Hex(0xA8C8D8), hairDk = Hex(0x6C8CA2);
            Color ribLt = Hex(0xB85C90), ribDk = Hex(0x6E2E54);
            Color arrowHi = Hex(0xE2F5FF), arrowMid = Hex(0x60A5FA), arrowDk = Hex(0x264D8A);
            Color gloveLt = Hex(0x645A88), gloveDk = Hex(0x322B4C);

            FillBgGrad(c, Hex(0xDCEEFB), Hex(0x7EA0CE), Hex(0x3B4D7A));

            // Delicate pointed elf ears peeking gracefully from silver hair
            c.Tri(4, 49, 17, 42, 13, 33, skinLt, false);
            c.Tri(7, 47, 15, 42, 13, 36, skinMid, false);
            c.Line(4, 49, 17, 42, ink, 1, false);
            c.Line(4, 49, 13, 33, ink, 1, false);
            c.Tri(58, 56, 46, 47, 52, 39, skinLt, false);
            c.Line(58, 56, 46, 47, ink, 1, false);
            c.Line(58, 56, 52, 39, ink, 1, false);

            // Voluminous silky silver-white back hair
            c.Orb(31, 38, 22, 23, hairHi, hairLt, hairMid, hairDk, false);

            // Graceful delicate feminine elven face oval
            c.Orb(30, 30, 15.5f, 18.5f, skinHi, skinLt, skinLt, skinMid, false);
            c.Tri(17, 24, 42, 24, 31, 10, skinLt, false);
            c.Tri(20, 24, 39, 24, 31, 11, skinHi, false);
            // Soft rosy cheek blush
            c.Orb(22, 23, 3.5f, 2.2f, blush, blush, skinLt, skinLt, false);
            // Crisp slender jawline & chin
            c.Line(16, 25, 23, 13, ink, 1, false);
            c.Line(23, 13, 31, 10, ink, 1, false);
            c.Line(31, 10, 40, 15, ink, 1, false);
            c.Line(40, 15, 44, 24, ink, 1, false);

            // Gorgeous large sapphire-blue anime eye with dark curled lash & twin starlight glints!
            c.Orb(26, 31, 5.6f, 4.4f, Color.white, Color.white, Hex(0xE8F0FA), Hex(0xC6D6EA), false);
            c.Orb(27, 30.5f, 3.6f, 3.8f, Hex(0x98D4FF), Hex(0x4E94F2), Hex(0x285AB2), Hex(0x183474), false);
            c.Rect(26, 30, 28, 32, Hex(0x122042), false);
            // Twin bright eye highlights
            c.Rect(24, 32, 25, 33, Color.white, false);
            c.Put(28, 29, Hex(0xD6F2FF), false);
            // Curled upper eyelashes & soft lower lid
            c.Line(19, 34, 32, 33, ink, 2, false);
            c.Put(19, 35, ink, false);
            c.Line(22, 26, 30, 27, skinDk, 1, false);
            // Delicate arched eyebrow
            c.Line(19, 39, 32, 37, Hex(0x7C5442), 2, false);

            // Dainty nose & pretty confident rose lips!
            c.Put(34, 24, skinDk, false);
            c.Put(35, 23, ink, false);
            c.Line(29, 17, 36, 17, Hex(0xC85A64), 2, false);
            c.Line(30, 16, 35, 16, Hex(0xE8828A), 1, false);
            c.Line(29, 17, 36, 17, ink, 1, false);

            // Left silky hair strand framing cheek
            c.Tri(8, 43, 19, 45, 15, 9, hairLt, false);
            c.Tri(10, 41, 17, 43, 15, 14, hairHi, false);
            c.Line(16, 44, 15, 11, ink, 1, false);
            c.Line(8, 43, 11, 9, ink, 1, false);

            // Top luminous crown & sweeping right silver bangs across right eye!
            c.Orb(32, 53, 20, 10, hairHi, hairHi, hairLt, hairMid, false);
            c.Tri(31, 56, 56, 47, 41, 15, hairLt, false);
            c.Tri(34, 54, 51, 46, 42, 20, hairHi, false);
            c.Tri(44, 43, 60, 31, 45, 25, hairMid, false);
            c.Line(32, 55, 41, 16, ink, 1, false);
            c.Line(54, 46, 45, 17, ink, 1, false);

            // Signature diagonal plum-berry braided ribbon across hair!
            c.Line(39, 61, 46, 19, ribDk, 3, false);
            c.Line(39, 61, 46, 19, ribLt, 1, false);
            for (int k = 0; k < 6; k++)
            {
                int ry = 23 + k * 6;
                int rx = 45 - k;
                c.Put(rx - 1, ry, ink, false);
                c.Put(rx + 1, ry + 1, ink, false);
            }

            // Sleek gleaming sapphire-tipped arrow + dark gauntlet at bottom!
            c.Line(4, 4, 51, 11, arrowDk, 3, false);
            c.Line(4, 5, 51, 12, arrowMid, 2, false);
            c.Line(6, 5, 48, 12, arrowHi, 1, false);
            c.Tri(4, 5, 12, 8, 11, 2, arrowHi, false);
            c.Orb(53, 12, 6.5f, 7.5f, gloveLt, gloveLt, gloveDk, gloveDk, false);
            c.Rect(46, 0, 62, 11, gloveDk, false);
            c.Line(46, 12, 57, 17, ink, 1, false);
            c.Put(49, 14, Color.white, false);
        }

        static void DrawAvatarAelin(Canvas64 c)
        {
            Color ink = Hex(0x362212);
            Color skinHi = Hex(0xFCE0BC), skinLt = Hex(0xF0BE92), skinMid = Hex(0xD29266), skinDk = Hex(0x985E3A);
            Color hairHi = Hex(0xFFF3A8), hairLt = Hex(0xF2D46E), hairMid = Hex(0xCE9E38), hairDk = Hex(0x8C5E1A);
            Color eyeHi = Hex(0xB8FFF0), eyeMid = Hex(0x3EC4A4), eyeDk = Hex(0x165E52);
            Color robeLt = Hex(0x28806E), robeDk = Hex(0x144C42);
            Color gHi = Hex(0xFFF2A4), gMid = Hex(0xD49B2A);

            FillBgGrad(c, Hex(0xF6ECC2), Hex(0xC2B274), Hex(0x646E4A));

            // Flowing long golden-blonde hair curtains left & right
            c.Rect(0, 0, 17, 56, hairMid, false);
            c.Rect(46, 0, 63, 58, hairMid, false);
            c.Tri(0, 56, 18, 63, 14, 16, hairLt, false);
            c.Tri(45, 63, 63, 56, 50, 14, hairLt, false);
            c.Line(6, 48, 4, 4, hairHi, 2, false);
            c.Line(56, 52, 58, 6, hairHi, 2, false);

            // Sculpted noble elven face
            c.Orb(31, 33, 17, 23, skinHi, skinLt, skinMid, skinDk, false);
            c.Tri(15, 28, 47, 28, 30, 5, skinLt, false);
            c.Line(15, 36, 18, 16, ink, 2, false);
            c.Line(18, 16, 29, 6, ink, 2, false);
            c.Line(29, 6, 43, 14, ink, 2, false);
            c.Line(43, 14, 48, 34, ink, 2, false);

            // Piercing emerald-cyan eyes!
            // Left eye
            c.Orb(22, 38, 5.2f, 3.4f, Color.white, Color.white, Hex(0xDCEAE4), Hex(0xB6CCC6), false);
            c.Orb(22, 38, 2.8f, 2.8f, eyeHi, eyeMid, eyeMid, eyeDk, false);
            c.Rect(21, 37, 22, 39, Hex(0x0E2E28), false);
            c.Put(21, 39, Color.white, false);
            c.Line(16, 41, 28, 39, ink, 2, false);
            c.Line(18, 35, 26, 35, ink, 1, false);
            // Right eye
            c.Orb(40, 36, 5.8f, 3.6f, Color.white, Color.white, Hex(0xDCEAE4), Hex(0xB6CCC6), false);
            c.Orb(40, 36, 3.1f, 3.1f, eyeHi, eyeMid, eyeMid, eyeDk, false);
            c.Rect(39, 35, 40, 37, Hex(0x0E2E28), false);
            c.Put(39, 37, Color.white, false);
            c.Line(34, 38, 47, 39, ink, 2, false);
            c.Line(36, 33, 45, 33, ink, 1, false);

            // Signature dramatic long upswept golden elven eyebrows!
            c.Line(27, 42, 10, 56, hairDk, 4, false);
            c.Line(27, 43, 11, 56, hairHi, 2, false);
            c.Line(27, 41, 10, 55, ink, 1, false);
            c.Line(33, 40, 58, 47, hairDk, 4, false);
            c.Line(33, 41, 57, 47, hairHi, 2, false);
            c.Line(33, 39, 58, 46, ink, 1, false);

            // Tall noble nose & serene parted mouth
            c.Line(28, 36, 22, 24, skinDk, 2, false);
            c.Line(22, 24, 27, 21, ink, 2, false);
            c.Orb(27, 15, 4.4f, 2.5f, Hex(0xB26856), Hex(0x8A423A), Hex(0x5A2622), Hex(0x5A2622), false);
            c.Rect(25, 15, 29, 16, Color.white, false);
            c.Line(23, 16, 31, 15, ink, 1, false);
            c.Line(24, 12, 30, 12, ink, 1, false);

            // Golden forehead bangs + emerald circlet gem at top!
            c.Tri(16, 63, 48, 63, 30, 50, hairMid, false);
            c.Tri(20, 63, 42, 63, 30, 53, hairLt, false);
            c.Line(17, 56, 26, 51, ink, 1, false);
            c.Line(44, 56, 35, 51, ink, 1, false);
            c.Orb(30, 60, 4.2f, 4.0f, eyeHi, eyeMid, eyeDk, eyeDk, false);
            c.Arc(30, 60, 4.5f, 4.2f, 180f, 360f, 1, ink, false);

            // Deep emerald-teal & gold high collar at bottom
            c.Tri(0, 0, 22, 0, 12, 18, robeDk, false);
            c.Tri(3, 0, 19, 0, 12, 15, robeLt, false);
            c.Line(0, 14, 12, 18, gMid, 3, false);
            c.Line(12, 18, 22, 0, gHi, 2, false);
            c.Line(0, 15, 12, 19, ink, 1, false);
            c.Line(12, 19, 23, 0, ink, 1, false);
            c.Tri(40, 0, 63, 0, 63, 20, gHi, false);
            c.Tri(46, 0, 63, 0, 63, 14, gMid, false);
            c.Line(40, 0, 63, 20, ink, 2, false);
        }

        static void DrawAvatarVexia(Canvas64 c)
        {
            Color ink = Hex(0x1C1124);
            Color skinHi = Hex(0xF0D2B8), skinLt = Hex(0xDCBA9E), skinMid = Hex(0xB68E74), skinDk = Hex(0x7E5A48);
            Color hairHi = Hex(0xEEF4F8), hairLt = Hex(0xC8D4DE), hairMid = Hex(0x8C9AA8);
            Color steelHi = Hex(0xD8E0EA), steelLt = Hex(0xA4AEBA), steelMid = Hex(0x6E7886), steelDk = Hex(0x3E4450);
            Color eyeGlow = Hex(0xFF9EFF), eyeMid = Hex(0xC444EC), eyeDk = Hex(0x5E1680);
            Color cloakLt = Hex(0x584472), cloakDk = Hex(0x2C1E3C);

            FillBgGrad(c, Hex(0x5E4A74), Hex(0x36284A), Hex(0x1A1128));

            // Silver-white swept hair top
            c.Orb(32, 52, 24, 14, hairHi, hairLt, hairMid, steelDk, false);

            // Sharp feline assassin face
            c.Orb(31, 30, 18, 20, skinHi, skinLt, skinMid, skinDk, false);
            c.Tri(15, 24, 48, 24, 30, 6, skinLt, false);
            c.Line(14, 32, 17, 16, ink, 2, false);
            c.Line(17, 16, 30, 6, ink, 2, false);
            c.Line(30, 6, 44, 14, ink, 2, false);
            c.Line(44, 14, 50, 32, ink, 2, false);

            // Glowing amethyst-violet eyes with dark smoky lashes!
            // Left eye
            c.Orb(21, 33, 5.5f, 3.8f, Hex(0xFBE8FF), Hex(0xECC8F6), Hex(0xC8A0D8), Hex(0x986EB0), false);
            c.Orb(22, 33, 3.2f, 3.0f, eyeGlow, eyeMid, eyeMid, eyeDk, false);
            c.Rect(21, 32, 22, 34, Hex(0x3A0C56), false);
            c.Put(20, 34, Color.white, false);
            c.Line(14, 37, 27, 34, ink, 2, false);
            c.Line(16, 29, 25, 30, ink, 1, false);
            // Right eye
            c.Orb(41, 32, 6.0f, 4.0f, Hex(0xFBE8FF), Hex(0xECC8F6), Hex(0xC8A0D8), Hex(0x986EB0), false);
            c.Orb(41, 32, 3.4f, 3.2f, eyeGlow, eyeMid, eyeMid, eyeDk, false);
            c.Rect(40, 31, 41, 33, Hex(0x3A0C56), false);
            c.Put(39, 33, Color.white, false);
            c.Line(34, 34, 49, 37, ink, 2, false);
            c.Line(36, 28, 46, 29, ink, 1, false);

            // Sharp arched brows
            c.Line(14, 40, 28, 36, Hex(0x523440), 2, false);
            c.Line(34, 36, 50, 41, Hex(0x523440), 2, false);

            // Nose & sly confident assassin smirk!
            c.Line(29, 30, 27, 23, skinDk, 1, false);
            c.Line(27, 23, 31, 22, ink, 1, false);
            c.Line(25, 15, 31, 13, ink, 2, false);
            c.Line(31, 13, 37, 16, ink, 2, false);
            c.Line(28, 11, 33, 11, skinDk, 1, false);

            // Iconic dark metallic silver V-shaped forehead tiara/diadem!
            c.Tri(4, 54, 30, 50, 29, 37, steelMid, false);
            c.Tri(58, 56, 30, 50, 29, 37, steelMid, false);
            c.Tri(8, 53, 30, 49, 29, 41, steelLt, false);
            c.Tri(54, 54, 30, 49, 29, 41, steelLt, false);
            c.Line(10, 52, 29, 44, steelHi, 2, false);
            c.Line(52, 53, 29, 44, steelHi, 2, false);
            // Tiara crisp V-outline
            c.Line(3, 54, 29, 37, ink, 2, false);
            c.Line(29, 37, 59, 55, ink, 2, false);
            c.Line(8, 58, 29, 49, ink, 2, false);
            c.Line(29, 49, 54, 59, ink, 2, false);

            // Dark plum-violet shadow cloak & armor framing lower corners
            c.Tri(0, 0, 20, 0, 8, 22, cloakDk, false);
            c.Tri(2, 0, 16, 0, 8, 17, cloakLt, false);
            c.Line(8, 22, 20, 0, ink, 2, false);
            c.Tri(44, 0, 63, 0, 58, 24, cloakDk, false);
            c.Tri(48, 0, 61, 0, 56, 18, cloakLt, false);
            c.Line(58, 24, 44, 0, ink, 2, false);
        }
    }
}
