using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// 5 ULTRA-CLEAR PIXEL-ART MAP BOSSES (96x96 x 8 frames: 0..3 Walk, 4..7 Special Skill)
    /// Per-part dark ink outlines clearly separate Head, Eyes, Horns/Crown, Torso/Belt, Arms, Legs, and Giant Weapons!
    ///   0: Orc Warlord King       (Warcry Cleave)
    ///   1: Frost Yeti Behemoth    (Glacial Quake)
    ///   2: Sylvan Wraith Empress  (Spirit Nova)
    ///   3: Abyssal Skull Reaper   (Soul Reap)
    ///   4: Volcanic Demon Overlord(Magma Cataclysm)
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
                case 0: DrawBoss01_OrcWarlordKing(c, fr, backView); break;
                case 1: DrawBoss02_FrostYetiBehemoth(c, fr, backView); break;
                case 2: DrawBoss03_SylvanWraithEmpress(c, fr, backView); break;
                case 3: DrawBoss04_AbyssalSkullReaper(c, fr, backView); break;
                default: DrawBoss05_VolcanicDemonOverlord(c, fr, backView); break;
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
        // BOSS 1 (Map 1): ORC WARLORD KING — Distinct Armored Boots, Chest, Horned Pauldrons, Tusked Orc Head, Giant Axe!
        // =====================================================================
        static void DrawBoss01_OrcWarlordKing(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);
            Color ink = Hex(0x160F1E);
            Color skHi = Hex(0x9CE068), skLt = Hex(0x6EB842), skMid = Hex(0x4A8C2A), skDk = Hex(0x2B5918);
            Color irHi = Hex(0xB4C2D2), irLt = Hex(0x7C8C9E), irMid = Hex(0x525E6E), irDk = Hex(0x2E3642);
            Color gdHi = Hex(0xFFF3A4), gdMid = Hex(0xDDA024), gdDk = Hex(0x885A10);
            Color redLt = Hex(0xE03A2E), redDk = Hex(0x821814);

            c.Shadow(48f, 12f, 30f, 9f);
            if (chg > 0.1f) c.Glow(48f, 44f, 40f * chg, 36f * chg, new Color(1f, 0.32f, 0.14f, 0.45f * chg));

            // Crimson war cape behind back
            c.TriInk(28, 56 + bob, 18, 16 + bob, 78, 16 + bob, redDk, ink);
            c.Tri(31, 54 + bob, 23, 18 + bob, 73, 18 + bob, redLt);

            // 1. DISTINCT HEAVY SPIKED IRON BOOTS & LEGS
            c.BoxInk(30, 10 + sl, 44, 28 + bob, irMid, irLt, irDk, ink);
            c.BoxInk(52, 10 + sr, 66, 28 + bob, irMid, irLt, irDk, ink);
            c.BoxInk(32, 20 + sl, 42, 27 + bob, skMid, skLt, skDk, ink);
            c.BoxInk(54, 20 + sr, 64, 27 + bob, skMid, skLt, skDk, ink);

            // 2. DISTINCT MUSCULAR ORC TORSO + CROSS STRAPS + GOLDEN SKULL BELT
            c.BoxInk(29, 26 + bob, 67, 56 + bob, skMid, skLt, skDk, ink);
            c.BoxInk(28, 25 + bob, 68, 34 + bob, irMid, irLt, irDk, ink);
            c.OrbInk(48, 30 + bob, 5.5f, 5.5f, gdHi, gdMid, gdMid, gdDk, ink);
            c.Line(32, 54 + bob, 64, 34 + bob, redDk, 5);
            c.Line(64, 54 + bob, 32, 34 + bob, redDk, 5);

            // 3. DISTINCT HUGE ARMS + HORNED IRON PAULDRONS
            int axeLift = frame == 4 ? 14 : (frame == 5 ? 20 : (frame == 6 ? -14 : 0));
            c.OrbInk(24, 54 + bob, 11f, 9.5f, irHi, irLt, irMid, irDk, ink);
            c.TriInk(15, 58 + bob, 22, 62 + bob, 10, 72 + bob, Color.white, ink);
            c.BoxInk(16, 30 + bob + axeLift / 3, 28, 48 + bob, skMid, skLt, skDk, ink);

            c.OrbInk(72, 54 + bob, 11f, 9.5f, irHi, irLt, irMid, irDk, ink);
            c.TriInk(81, 58 + bob, 74, 62 + bob, 86, 72 + bob, Color.white, ink);
            c.BoxInk(68, 28 + bob, 80, 48 + bob, skMid, skLt, skDk, ink);
            c.BoxInk(69, 24 + bob, 81, 34 + bob, irMid, irHi, irDk, ink); // Armored right fist

            // 4. BIG FIERCE ORC WARLORD HEAD + HORNED CROWN + TUSKS + GLOWING RED EYES
            c.OrbInk(48, 66 + bob, 13.5f, 12.5f, skHi, skLt, skMid, skDk, ink);
            c.BoxInk(34, 72 + bob, 62, 81 + bob, irMid, irHi, irDk, ink);
            c.TriInk(35, 78 + bob, 41, 78 + bob, 27, 92 + bob, Hex(0xF6F0DC), ink);
            c.TriInk(61, 78 + bob, 55, 78 + bob, 69, 92 + bob, Hex(0xF6F0DC), ink);
            c.OrbInk(48, 77 + bob, 4.2f, 4.2f, gdHi, gdMid, gdMid, gdDk, ink);

            if (!back)
            {
                // Glowing red orc eyes + angry furrowed brow
                c.Rect(38, 65 + bob, 44, 69 + bob, ink, false);
                c.Rect(40, 66 + bob, 43, 68 + bob, Hex(0xFF3828), false);
                c.Put(41, 68 + bob, Hex(0xFFF098), false);
                c.Rect(52, 65 + bob, 58, 69 + bob, ink, false);
                c.Rect(53, 66 + bob, 56, 68 + bob, Hex(0xFF3828), false);
                c.Put(54, 68 + bob, Hex(0xFFF098), false);
                // Jaw + jutting ivory tusks!
                c.Rect(39, 57 + bob, 57, 61 + bob, ink, false);
                c.TriInk(40, 57 + bob, 44, 57 + bob, 42, 64 + bob, Color.white, ink);
                c.TriInk(52, 57 + bob, 56, 57 + bob, 54, 64 + bob, Color.white, ink);
            }

            // 5. GIANT DOUBLE-HEADED WAR CLEAVER AXE
            int ax = 15, ay = 40 + bob + axeLift;
            c.LimbInk(ax, 12 + bob, ax, Mathf.Min(88, ay + 30), 4, Hex(0x6E3E1C), ink);
            c.TriInk(ax, ay + 24, ax, ay + 4, Mathf.Max(2, ax - 14), ay + 14, irLt, ink);
            c.TriInk(ax, ay + 24, ax, ay + 4, ax + 14, ay + 14, irHi, ink);
            if (bst > 0.5f)
            {
                c.Ring(48f, 38f, 38f, 22f, 4f, Hex(0xFF7030));
                c.Glow(20f, 34f, 22f, 22f, new Color(1f, 0.55f, 0.15f, 0.65f));
            }
        }

        // =====================================================================
        // BOSS 2 (Map 2): FROST YETI BEHEMOTH — Massive Snowy Fur Body, Ice Crystal Fists, Roaring Yeti Head!
        // =====================================================================
        static void DrawBoss02_FrostYetiBehemoth(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);
            Color ink = Hex(0x141C2C);
            Color fHi = Hex(0xFFFFFF), fLt = Hex(0xDFF2FA), fMid = Hex(0xA6CCE2), fDk = Hex(0x688EA8);
            Color icHi = Hex(0xE0FAFF), icLt = Hex(0x64D6FA), icMid = Hex(0x2884C8), icDk = Hex(0x164A82);

            c.Shadow(48f, 12f, 33f, 10f);
            if (chg > 0.1f) c.Glow(48f, 44f, 42f * chg, 36f * chg, new Color(0.35f, 0.85f, 1f, 0.45f * chg));

            // 1. DISTINCT MASSIVE FURRY LEGS + ICE-CLAWED FEET
            c.BoxInk(26, 10 + sl, 43, 30 + bob, fMid, fLt, fDk, ink);
            c.BoxInk(53, 10 + sr, 70, 30 + bob, fMid, fLt, fDk, ink);
            c.BoxInk(24, 9 + sl, 43, 16 + sl, icMid, icLt, icDk, ink);
            c.BoxInk(53, 9 + sr, 72, 16 + sr, icMid, icLt, icDk, ink);

            // 2. DISTINCT BARREL-CHESTED SNOWY TORSO + GLOWING ICE CORE!
            c.OrbInk(48, 46 + bob, 23f, 20f, fHi, fLt, fMid, fDk, ink);
            if (!back)
            {
                c.OrbInk(48, 45 + bob, 7.5f, 7.5f, icHi, icLt, icMid, icDk, ink);
            }
            else
            {
                c.TriInk(38, 52 + bob, 46, 52 + bob, 40, 74 + bob, icLt, ink);
                c.TriInk(50, 52 + bob, 58, 52 + bob, 56, 74 + bob, icLt, ink);
            }

            // 3. DISTINCT HUGE GORILLA ARMS + GLACIAL CRYSTAL FISTS (slam down on frame 6!)
            int fistY = frame == 4 ? 14 : (frame == 5 ? 24 : (frame == 6 ? -14 : 0));
            c.BoxInk(12, 26 + bob + fistY, 27, 56 + bob + fistY / 2, fMid, fHi, fDk, ink);
            c.BoxInk(69, 26 + bob + fistY, 84, 56 + bob + fistY / 2, fMid, fHi, fDk, ink);
            // Giant blue ice-crystal gauntlets
            c.OrbInk(19, 24 + bob + fistY, 10f, 9f, icHi, icLt, icMid, icDk, ink);
            c.OrbInk(77, 24 + bob + fistY, 10f, 9f, icHi, icLt, icMid, icDk, ink);

            // 4. BIG FIERCE YETI HEAD + GLACIAL HORNS + GLOWING CYAN EYES + FANGS
            c.OrbInk(48, 69 + bob, 14f, 13f, fHi, fLt, fMid, fDk, ink);
            c.TriInk(34, 74 + bob, 40, 77 + bob, 24, 92 + bob, icLt, ink);
            c.TriInk(62, 74 + bob, 56, 77 + bob, 72, 92 + bob, icLt, ink);

            if (!back)
            {
                c.OrbInk(48, 67 + bob, 10f, 8f, Hex(0xB8D8EE), Hex(0x7CA4C4), Hex(0x4E7498), Hex(0x344E6E), ink);
                c.Rect(40, 68 + bob, 45, 72 + bob, ink, false);
                c.Rect(41, 69 + bob, 44, 71 + bob, icHi, false);
                c.Rect(51, 68 + bob, 56, 72 + bob, ink, false);
                c.Rect(52, 69 + bob, 55, 71 + bob, icHi, false);
                // Roaring jaw + white fangs
                c.Rect(41, 60 + bob, 55, 65 + bob, Hex(0x281428), false);
                c.Rect(42, 63 + bob, 45, 65 + bob, Color.white, false);
                c.Rect(51, 63 + bob, 54, 65 + bob, Color.white, false);
            }

            if (bst > 0.5f)
            {
                c.Ring(48f, 22f, 40f, 14f, 5f, icHi);
                c.Glow(48f, 26f, 42f, 20f, new Color(0.4f, 0.9f, 1f, 0.55f));
            }
        }

        // =====================================================================
        // BOSS 3 (Map 3): SYLVAN WRAITH EMPRESS — Floating Emerald Gown, Graceful Arms, Antler Crown, Spirit Staff!
        // =====================================================================
        static void DrawBoss03_SylvanWraithEmpress(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);
            int hover = (frame % 2 == 0) ? 3 : 6;
            bob += hover;

            Color ink = Hex(0x0E201C);
            Color spHi = Hex(0xC8FFF2), spLt = Hex(0x52E2C2), spMid = Hex(0x1E9882), spDk = Hex(0x104E44);
            Color rbLt = Hex(0x2C6C62), rbMid = Hex(0x184640), rbDk = Hex(0x0C2624);
            Color gdHi = Hex(0xFFF3A8), gdMid = Hex(0xD8A430), gdDk = Hex(0x7E5A14);

            c.Shadow(48f, 10f, 24f, 7f);
            c.Glow(48f, 22f, 26f, 14f, new Color(0.25f, 0.95f, 0.75f, 0.40f));
            if (chg > 0.1f) c.Glow(48f, 48f, 40f * chg, 38f * chg, new Color(0.30f, 1f, 0.80f, 0.45f * chg));

            // 1. FLOATING SPECTRAL EMERALD GOWN (clearly separated upper bodice & lower dress)
            c.TriInk(24, 14 + bob / 2, 72, 14 + bob / 2, 48, 54 + bob, rbMid, ink);
            c.Tri(30, 16 + bob / 2, 66, 16 + bob / 2, 48, 52 + bob, rbLt);
            c.BoxInk(36, 36 + bob, 60, 56 + bob, rbLt, spMid, rbDk, ink);
            c.BoxInk(35, 35 + bob, 61, 41 + bob, gdMid, gdHi, gdDk, ink);

            // 2. DISTINCT OUTSTRETCHED ARMS + JADE PAULDRONS
            int castLift = frame >= 4 && frame <= 6 ? 10 : 0;
            c.OrbInk(32, 54 + bob, 7f, 6f, gdHi, gdMid, gdMid, gdDk, ink);
            c.OrbInk(64, 54 + bob, 7f, 6f, gdHi, gdMid, gdMid, gdDk, ink);
            c.LimbInk(32, 52 + bob, 18, 40 + bob + castLift, 6, spMid, ink);
            c.LimbInk(64, 52 + bob, 78, 44 + bob + castLift, 6, spMid, ink);
            c.OrbInk(18, 40 + bob + castLift, 5f, 5f, spHi, spLt, spMid, spDk, ink);
            c.OrbInk(78, 44 + bob + castLift, 5f, 5f, spHi, spLt, spMid, spDk, ink);

            // 3. DISTINCT CROWNED ELVEN WRAITH HEAD + FLOWING MINT HAIR + CRYSTAL ANTLER CROWN
            c.OrbInk(48, 67 + bob, 12.5f, 12f, spHi, spLt, spMid, spDk, ink);
            // Tall golden-crystal antler crown
            c.LimbInk(38, 75 + bob, 28, 90 + bob, 3, gdHi, ink);
            c.LimbInk(58, 75 + bob, 68, 90 + bob, 3, gdHi, ink);
            c.OrbInk(48, 79 + bob, 5f, 5f, spHi, spLt, spMid, spDk, ink);

            if (!back)
            {
                c.OrbInk(48, 65 + bob, 9.5f, 9f, Hex(0xEEFFF8), Hex(0xBCEEE0), Hex(0x7CC8B8), spDk, ink);
                c.Rect(42, 65 + bob, 46, 68 + bob, ink, false);
                c.Rect(43, 66 + bob, 45, 67 + bob, spHi, false);
                c.Rect(50, 65 + bob, 54, 68 + bob, ink, false);
                c.Rect(51, 66 + bob, 53, 67 + bob, spHi, false);
            }

            // 4. TALL SPIRIT CRESCENT STAFF (in right hand)
            int sx = 79, sy = 44 + bob + castLift;
            c.LimbInk(sx, 14 + bob / 2, sx, Mathf.Min(88, sy + 28), 3, gdMid, ink);
            c.OrbInk(sx, Mathf.Min(86, sy + 30), 7.5f, 7.5f, Color.white, spHi, spLt, spMid, ink);
            if (bst > 0.5f)
            {
                c.Ring(48f, 48f, 38f, 26f, 4f, spHi);
                c.Glow(48f, 48f, 36f, 32f, new Color(0.35f, 1f, 0.85f, 0.55f));
            }
        }

        // =====================================================================
        // BOSS 4 (Map 4): ABYSSAL SKULL REAPER — Distinct Armored Legs, Ribbed Chest, Giant Horned Skull, Soul Scythe!
        // =====================================================================
        static void DrawBoss04_AbyssalSkullReaper(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);
            Color ink = Hex(0x120A1E);
            Color boneHi = Hex(0xFFFFFF), boneLt = Hex(0xEBE4D8), boneMid = Hex(0xBEB4A4), boneDk = Hex(0x7E7468);
            Color armHi = Hex(0x7E649E), armLt = Hex(0x523A72), armMid = Hex(0x32204A), armDk = Hex(0x1C102C);
            Color soulHi = Hex(0xF8B8FF), soulLt = Hex(0xC848F8), soulDk = Hex(0x641898);

            c.Shadow(48f, 12f, 30f, 9f);
            if (chg > 0.1f) c.Glow(48f, 48f, 42f * chg, 38f * chg, new Color(0.75f, 0.25f, 1f, 0.45f * chg));

            // Tattered shadow cloak behind legs
            c.TriInk(26, 56 + bob, 16, 14 + bob, 80, 14 + bob, armDk, ink);

            // 1. DISTINCT DARK-ARMORED LEGS & BOOTS
            c.BoxInk(31, 10 + sl, 43, 28 + bob, armMid, armLt, armDk, ink);
            c.BoxInk(53, 10 + sr, 65, 28 + bob, armMid, armLt, armDk, ink);

            // 2. DISTINCT RIBCAGE ARMOR TORSO + GLOWING VIOLET SOUL CORE
            c.BoxInk(31, 27 + bob, 65, 56 + bob, armMid, armLt, armDk, ink);
            if (!back)
            {
                for (int r = 0; r < 3; r++)
                {
                    int ry = 34 + r * 7 + bob;
                    c.BoxInk(35, ry, 61, ry + 4, boneLt, boneHi, boneDk, ink);
                }
                c.OrbInk(48, 43 + bob, 6.5f, 6.5f, soulHi, soulLt, soulDk, soulDk, ink);
            }

            // 3. DISTINCT ARMS + SKULL PAULDRONS
            int sw = frame == 4 ? 14 : (frame == 5 ? 20 : (frame == 6 ? -14 : 0));
            c.OrbInk(25, 54 + bob, 9.5f, 8.5f, armHi, armLt, armMid, armDk, ink);
            c.OrbInk(71, 54 + bob, 9.5f, 8.5f, armHi, armLt, armMid, armDk, ink);
            c.LimbInk(25, 50 + bob, 18, 34 + bob + sw / 2, 7, armMid, ink);
            c.LimbInk(71, 50 + bob, 78, 34 + bob, 7, armMid, ink);
            c.OrbInk(18, 34 + bob + sw / 2, 5.5f, 5.5f, boneHi, boneLt, boneMid, boneDk, ink);
            c.OrbInk(78, 34 + bob, 5.5f, 5.5f, boneHi, boneLt, boneMid, boneDk, ink);

            // 4. UNMISTAKABLE GIANT HORNED SKULL HEAD + BLAZING AMETHYST EYES!
            c.OrbInk(48, 69 + bob, 13.5f, 13f, boneHi, boneLt, boneMid, boneDk, ink);
            c.BoxInk(40, 56 + bob, 56, 64 + bob, boneLt, boneHi, boneMid, ink); // Distinct skull jaw
            c.TriInk(35, 74 + bob, 40, 78 + bob, 24, 92 + bob, armLt, ink);
            c.TriInk(61, 74 + bob, 56, 78 + bob, 72, 92 + bob, armLt, ink);
            if (!back)
            {
                // Hollow black eye sockets with blazing violet pupils!
                c.OrbInk(42, 69 + bob, 4.5f, 4.2f, soulHi, soulLt, ink, ink, ink);
                c.OrbInk(54, 69 + bob, 4.5f, 4.2f, soulHi, soulLt, ink, ink, ink);
                c.Rect(42, 57 + bob, 54, 60 + bob, ink, false);
                for (int tx = 44; tx <= 52; tx += 3) c.Rect(tx, 58 + bob, tx + 1, 60 + bob, boneHi, false);
            }

            // 5. COLOSSAL PURPLE-STEEL SOUL SCYTHE!
            int sx = 18, sy = 34 + bob + sw;
            c.LimbInk(sx, 10 + bob, sx, Mathf.Min(88, sy + 44), 4, armLt, ink);
            c.TriInk(sx, Mathf.Min(88, sy + 44), sx, Mathf.Min(78, sy + 30), Mathf.Min(68, sx + 44), Mathf.Min(82, sy + 36), soulLt, ink);
            c.Line(sx + 2, Mathf.Min(86, sy + 42), Mathf.Min(64, sx + 40), Mathf.Min(80, sy + 36), soulHi, 3);
            if (bst > 0.5f)
            {
                c.Ring(48f, 42f, 40f, 22f, 4f, soulHi);
                c.Glow(48f, 42f, 36f, 24f, new Color(0.8f, 0.3f, 1f, 0.55f));
            }
        }

        // =====================================================================
        // BOSS 5 (Map 5): VOLCANIC DEMON OVERLORD — Demon Wings, Lava-Veined Torso, Flaming Horns, Magma Cleaver!
        // =====================================================================
        static void DrawBoss05_VolcanicDemonOverlord(Canvas96 c, int frame, bool back)
        {
            int bob, sl, sr; float chg, bst;
            Motion(frame, out bob, out sl, out sr, out chg, out bst);
            Color ink = Hex(0x160808);
            Color obHi = Hex(0x6E585A), obLt = Hex(0x4C3438), obMid = Hex(0x301C20), obDk = Hex(0x1C0E12);
            Color lvHi = Hex(0xFFF6A0), lvLt = Hex(0xFF9E22), lvMid = Hex(0xE83814), lvDk = Hex(0x88140C);

            c.Shadow(48f, 12f, 34f, 10f);
            if (chg > 0.1f) c.Glow(48f, 48f, 44f * chg, 40f * chg, new Color(1f, 0.42f, 0.08f, 0.50f * chg));

            // 1. HUGE FLARED BAT-LIKE DEMON WINGS BEHIND SHOULDERS!
            int wFlap = frame % 2 == 0 ? 0 : 4;
            c.TriInk(34, 58 + bob, 4, 84 + bob + wFlap, 14, 34 + bob, lvDk, ink);
            c.Tri(30, 56 + bob, 10, 76 + bob + wFlap, 18, 38 + bob, lvMid);
            c.TriInk(62, 58 + bob, 92, 84 + bob + wFlap, 82, 34 + bob, lvDk, ink);
            c.Tri(66, 56 + bob, 86, 76 + bob + wFlap, 78, 38 + bob, lvMid);

            // 2. DISTINCT OBSIDIAN DEMON LEGS & CLOVEN HOOVES
            c.BoxInk(29, 10 + sl, 44, 28 + bob, obMid, obLt, obDk, ink);
            c.BoxInk(52, 10 + sr, 67, 28 + bob, obMid, obLt, obDk, ink);
            c.BoxInk(28, 9 + sl, 44, 15 + sl, lvMid, lvLt, lvDk, ink);
            c.BoxInk(52, 9 + sr, 68, 15 + sr, lvMid, lvLt, lvDk, ink);

            // 3. DISTINCT TOWERING MOLTEN-CORE DEMON TORSO
            c.BoxInk(28, 26 + bob, 68, 58 + bob, obMid, obLt, obDk, ink);
            if (!back)
            {
                // Glowing lava fissures & molten core on chest
                c.OrbInk(48, 44 + bob, 9f, 8.5f, lvHi, lvLt, lvMid, lvDk, ink);
                c.Line(34, 52 + bob, 44, 46 + bob, lvLt, 3);
                c.Line(62, 52 + bob, 52, 46 + bob, lvLt, 3);
                c.Line(36, 32 + bob, 60, 32 + bob, lvMid, 4);
            }

            // 4. DISTINCT MUSCULAR DEMON ARMS + FLAMING PAULDRONS
            int lift = frame == 4 ? 14 : (frame == 5 ? 20 : (frame == 6 ? -14 : 0));
            c.OrbInk(23, 55 + bob, 10.5f, 9.5f, obHi, obLt, obMid, obDk, ink);
            c.OrbInk(73, 55 + bob, 10.5f, 9.5f, obHi, obLt, obMid, obDk, ink);
            c.BoxInk(14, 28 + bob + lift / 2, 27, 48 + bob, obMid, obLt, obDk, ink);
            c.BoxInk(69, 28 + bob, 82, 48 + bob, obMid, obLt, obDk, ink);
            c.OrbInk(75, 27 + bob, 6.5f, 6.5f, lvHi, lvLt, lvMid, lvDk, ink); // Flaming right demon fist

            // 5. UNMISTAKABLE HORNED DEMON OVERLORD HEAD + BLAZING YELLOW EYES!
            c.OrbInk(48, 69 + bob, 13.5f, 12.5f, obHi, obLt, obMid, obDk, ink);
            // Sweeping curved demon horns
            c.LimbInk(36, 76 + bob, 22, 86 + bob, 5, obLt, ink);
            c.LimbInk(22, 86 + bob, 26, 94 + bob, 4, lvLt, ink);
            c.LimbInk(60, 76 + bob, 74, 86 + bob, 5, obLt, ink);
            c.LimbInk(74, 86 + bob, 70, 94 + bob, 4, lvLt, ink);
            if (!back)
            {
                // Fiery blazing eyes + snarling magma mouth
                c.Rect(39, 68 + bob, 45, 72 + bob, ink, false);
                c.Rect(40, 69 + bob, 44, 71 + bob, lvHi, false);
                c.Rect(51, 68 + bob, 57, 72 + bob, ink, false);
                c.Rect(52, 69 + bob, 56, 71 + bob, lvHi, false);
                c.Rect(41, 60 + bob, 55, 64 + bob, lvMid, false);
                c.Rect(43, 61 + bob, 53, 63 + bob, lvHi, false);
            }

            // 6. COLOSSAL FLAMING LAVA GREATHAMMER / CLEAVER!
            int wx = 16, wy = 36 + bob + lift;
            c.LimbInk(wx, 12 + bob, wx, Mathf.Min(88, wy + 34), 4, obLt, ink);
            c.BoxInk(Mathf.Max(2, wx - 12), Mathf.Min(72, wy + 18), wx + 12, Mathf.Min(88, wy + 36), lvMid, lvHi, lvDk, ink);
            if (bst > 0.5f)
            {
                c.Glow(48f, 44f, 44f, 38f, new Color(1f, 0.45f, 0.10f, 0.55f));
                c.Ring(48f, 36f, 38f, 20f, 5f, lvHi);
            }
        }
    }
}
