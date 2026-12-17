using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Procedural Pixel-Art generator for:
    ///   1) Hero Active Skill AoE Zones & Sky Beam VFX (96x96 & 64x192)
    ///   2) Full-Screen 16:9 Fantasy Kingdom Defense Start Screen Art (480x270) + Royal Title Crest
    /// </summary>
    public static class SkillAndStartArt
    {
        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void ClearCache()
        {
            Cache.Clear();
        }

        static Color Hex(int rgb, float a = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);
        }

        static void Blend(Color32[] px, int w, int h, int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= w || y >= h || c.a <= 0.001f) return;
            int i = y * w + x;
            if (c.a >= 0.99f) { px[i] = c; return; }
            Color dst = px[i];
            float outA = c.a + dst.a * (1f - c.a);
            if (outA > 0.001f)
            {
                Color b = (c * c.a + dst * dst.a * (1f - c.a)) / outA;
                b.a = outA;
                px[i] = b;
            }
        }

        static void DrawLine(Color32[] px, int w, int h, float x0, float y0, float x1, float y1, float thick, Color c)
        {
            int steps = Mathf.Max(8, Mathf.CeilToInt(Mathf.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) * 2f));
            int r = Mathf.CeilToInt(thick);
            float r2 = thick * thick;
            for (int i = 0; i <= steps; i++)
            {
                float t = i / (float)steps;
                float cx = Mathf.Lerp(x0, x1, t);
                float cy = Mathf.Lerp(y0, y1, t);
                for (int oy = -r; oy <= r; oy++)
                    for (int ox = -r; ox <= r; ox++)
                        if (ox * ox + oy * oy <= r2)
                            Blend(px, w, h, Mathf.RoundToInt(cx + ox), Mathf.RoundToInt(cy + oy), c);
            }
        }

        static void DrawTri(Color32[] px, int w, int h, float x0, float y0, float x1, float y1, float x2, float y2, Color c)
        {
            int minX = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(x0, Mathf.Min(x1, x2))));
            int maxX = Mathf.Min(w - 1, Mathf.CeilToInt(Mathf.Max(x0, Mathf.Max(x1, x2))));
            int minY = Mathf.Max(0, Mathf.FloorToInt(Mathf.Min(y0, Mathf.Min(y1, y2))));
            int maxY = Mathf.Min(h - 1, Mathf.CeilToInt(Mathf.Max(y0, Mathf.Max(y1, y2))));
            float area = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2);
            if (Mathf.Abs(area) < 0.001f) return;
            for (int y = minY; y <= maxY; y++)
                for (int x = minX; x <= maxX; x++)
                {
                    float a = ((y1 - y2) * (x - x2) + (x2 - x1) * (y - y2)) / area;
                    float b = ((y2 - y0) * (x - x2) + (x0 - x2) * (y - y2)) / area;
                    float g = 1f - a - b;
                    if (a >= -0.02f && b >= -0.02f && g >= -0.02f) Blend(px, w, h, x, y, c);
                }
        }

        static void DrawRect(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, Color c)
        {
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                    Blend(px, w, h, x, y, c);
        }

        static void DrawEllipse(Color32[] px, int w, int h, float cx, float cy, float rx, float ry, Color c)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 1));
            int x1 = Mathf.Min(w - 1, Mathf.CeilToInt(cx + rx + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 1));
            int y1 = Mathf.Min(h - 1, Mathf.CeilToInt(cy + ry + 1));
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float nx = (x - cx) / rx, ny = (y - cy) / ry;
                    if (nx * nx + ny * ny <= 1f) Blend(px, w, h, x, y, c);
                }
        }

        static Sprite Build(string key, int w, int h, Color32[] px, FilterMode filter = FilterMode.Point)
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

        // =========================================================================
        // 1. ALDRIC SKILL ZONE (96x96): Golden Shattered Impact Crater + Stun Runes
        // =========================================================================
        public static Sprite SkillZoneKnight()
        {
            const string key = "sk_zone_knight_v2";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int S = 96;
            var px = new Color32[S * S];
            float cx = 47.5f, cy = 47.5f;

            // Soft blended golden shockwave fill + crisp outer rim
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / 45f;
                    if (d > 1f) continue;
                    float fillA = d < 0.88f ? (0.09f + (1f - d) * 0.14f) : 0f;
                    if (fillA > 0f) Blend(px, S, S, x, y, Hex(0xE8A820, fillA));
                    if (Mathf.Abs(d - 0.94f) < 0.045f) Blend(px, S, S, x, y, Hex(0xF6D365, 0.72f));
                    if (Mathf.Abs(d - 0.62f) < 0.025f) Blend(px, S, S, x, y, Hex(0xFDE68A, 0.45f));
                }

            Color crackInk = Hex(0x3B200B, 0.72f);
            Color crackGlow = Hex(0xFDE68A, 0.65f);
            for (int i = 0; i < 8; i++)
            {
                float ang = i * Mathf.PI * 0.25f + 0.18f;
                float midR = 22f + (i % 2) * 5f;
                float endR = 39f + (i % 3) * 2f;
                float mx = cx + Mathf.Cos(ang + 0.14f) * midR;
                float my = cy + Mathf.Sin(ang + 0.14f) * midR;
                float ex = cx + Mathf.Cos(ang - 0.06f) * endR;
                float ey = cy + Mathf.Sin(ang - 0.06f) * endR;
                DrawLine(px, S, S, cx, cy, mx, my, 2.2f, crackInk);
                DrawLine(px, S, S, mx, my, ex, ey, 1.6f, crackInk);
                DrawLine(px, S, S, cx, cy, mx, my, 1.0f, crackGlow);
                DrawLine(px, S, S, mx, my, ex, ey, 0.7f, crackGlow);
            }
            DrawEllipse(px, S, S, cx, cy, 8f, 8f, Hex(0xFDE68A, 0.55f));
            return Build(key, S, S, px);
        }

        public static Sprite SkillZoneFrost()
        {
            const string key = "sk_zone_frost_v2";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int S = 96;
            var px = new Color32[S * S];
            float cx = 47.5f, cy = 47.5f;

            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float d = Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy)) / 45f;
                    if (d > 1f) continue;
                    float fillA = 0.12f + (1f - d) * 0.16f;
                    Blend(px, S, S, x, y, Hex(0x38BDF8, fillA));
                    if (Mathf.Abs(d - 0.95f) < 0.045f) Blend(px, S, S, x, y, Hex(0xBAE6FD, 0.76f));
                    if (Mathf.Abs(d - 0.56f) < 0.025f) Blend(px, S, S, x, y, Hex(0x7DD3FC, 0.52f));
                }

            Color iceEdge = Hex(0x0E4A72, 0.68f);
            Color iceBody = Hex(0x7DD3FC, 0.68f);
            Color iceHi = Hex(0xE0F2FE, 0.75f);
            for (int i = 0; i < 6; i++)
            {
                float a = i * Mathf.PI / 3f;
                float ex = cx + Mathf.Cos(a) * 40f;
                float ey = cy + Mathf.Sin(a) * 40f;
                DrawLine(px, S, S, cx, cy, ex, ey, 1.6f, iceHi);
                float bx = cx + Mathf.Cos(a) * 26f;
                float by = cy + Mathf.Sin(a) * 26f;
                DrawLine(px, S, S, bx, by, bx + Mathf.Cos(a + 0.75f) * 11f, by + Mathf.Sin(a + 0.75f) * 11f, 1.2f, iceHi);
                DrawLine(px, S, S, bx, by, bx + Mathf.Cos(a - 0.75f) * 11f, by + Mathf.Sin(a - 0.75f) * 11f, 1.2f, iceHi);

                float sa = a + Mathf.PI / 6f;
                float sx = cx + Mathf.Cos(sa) * 31f;
                float sy = cy + Mathf.Sin(sa) * 31f;
                float tx = cx + Mathf.Cos(sa) * 43f;
                float ty = cy + Mathf.Sin(sa) * 43f;
                float px0 = -Mathf.Sin(sa) * 5.0f, py0 = Mathf.Cos(sa) * 5.0f;
                DrawTri(px, S, S, sx - px0, sy - py0, sx + px0, sy + py0, tx, ty, iceEdge);
                DrawTri(px, S, S, sx - px0 * 0.65f, sy - py0 * 0.65f, sx + px0 * 0.65f, sy + py0 * 0.65f, tx, ty, iceBody);
            }
            DrawEllipse(px, S, S, cx, cy, 6.5f, 6.5f, iceHi);
            return Build(key, S, S, px);
        }

        public static Sprite SkillZoneBeamGround()
        {
            const string key = "sk_zone_beam_v2";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int S = 96;
            var px = new Color32[S * S];
            float cx = 47.5f, cy = 47.5f;

            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / 45f;
                    if (d > 1f) continue;
                    float fillA = 0.12f + (1f - d) * 0.18f;
                    Blend(px, S, S, x, y, Hex(0x10B981, fillA));
                    if (Mathf.Abs(d - 0.94f) < 0.045f) Blend(px, S, S, x, y, Hex(0x5EEAD4, 0.76f));
                    if (Mathf.Abs(d - 0.72f) < 0.025f) Blend(px, S, S, x, y, Hex(0xFDE047, 0.62f));
                    if (Mathf.Abs(d - 0.42f) < 0.03f) Blend(px, S, S, x, y, Hex(0xCCFBF1, 0.56f));
                }

            for (int k = 0; k < 2; k++)
            {
                float off = k * Mathf.PI;
                for (int i = 0; i < 3; i++)
                {
                    float a0 = off + i * Mathf.PI * 2f / 3f;
                    float a1 = off + (i + 1) * Mathf.PI * 2f / 3f;
                    DrawLine(px, S, S, cx + Mathf.Cos(a0) * 33f, cy + Mathf.Sin(a0) * 33f,
                        cx + Mathf.Cos(a1) * 33f, cy + Mathf.Sin(a1) * 33f, 1.3f, Hex(0xFDE047, 0.66f));
                }
            }
            DrawEllipse(px, S, S, cx, cy, 9f, 9f, Hex(0xA7F3D0, 0.55f));
            return Build(key, S, S, px);
        }

        public static Sprite SkillBeamColumn()
        {
            const string key = "sk_beam_col_v2";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int W = 64, H = 192;
            var px = new Color32[W * H];
            float cx = 31.5f;

            for (int y = 0; y < H; y++)
            {
                float ny = y / (float)(H - 1);
                float flare = ny < 0.16f ? Mathf.Lerp(1.38f, 1.0f, ny / 0.16f) : 1.0f;
                for (int x = 0; x < W; x++)
                {
                    float dx = Mathf.Abs(x - cx) / (25f * flare);
                    if (dx > 1f) continue;
                    Color c;
                    if (dx < 0.24f) c = Hex(0xE0F2FE, 0.72f);
                    else if (dx < 0.52f) c = Hex(0x5EEAD4, 0.56f);
                    else if (dx < 0.78f) c = Hex(0x10B981, 0.36f);
                    else c = Hex(0x059669, (1f - dx) * 0.85f);
                    Blend(px, W, H, x, y, c);
                }
            }
            for (int y = 6; y < H - 4; y += 2)
            {
                float s1 = cx + Mathf.Sin(y * 0.11f) * 15f;
                float s2 = cx - Mathf.Sin(y * 0.11f) * 15f;
                DrawEllipse(px, W, H, s1, y, 2.0f, 2.0f, Hex(0xFEF08A, 0.65f));
                DrawEllipse(px, W, H, s2, y, 1.6f, 1.6f, Hex(0xA7F3D0, 0.60f));
            }
            return Build(key, W, H, px);
        }

        public static Sprite SkillZoneShadowRage()
        {
            const string key = "sk_zone_rage_v2";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int S = 96;
            var px = new Color32[S * S];
            float cx = 47.5f, cy = 47.5f;

            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / 45f;
                    if (d > 1f) continue;
                    float ang = Mathf.Atan2(dy, dx);
                    float swirl = 0.5f + 0.5f * Mathf.Sin(ang * 5f + d * 10f);
                    Blend(px, S, S, x, y, Hex(0x6B21A8, (0.12f + swirl * 0.16f) * (1f - d * 0.45f)));
                    if (Mathf.Abs(d - 0.92f) < 0.05f) Blend(px, S, S, x, y, Hex(0xE879F9, 0.76f));
                    if (Mathf.Abs(d - 0.68f) < 0.03f) Blend(px, S, S, x, y, Hex(0xFDE047, 0.56f));
                }

            for (int i = 0; i < 8; i++)
            {
                float a = i * Mathf.PI * 0.25f;
                float x0 = cx + Mathf.Cos(a) * 24f, y0 = cy + Mathf.Sin(a) * 24f;
                float x1 = cx + Mathf.Cos(a + 0.22f) * 43f, y1 = cy + Mathf.Sin(a + 0.22f) * 43f;
                DrawLine(px, S, S, x0, y0, x1, y1, 2.0f, Hex(0xC084FC, 0.70f));
                DrawLine(px, S, S, x0, y0, x1, y1, 0.9f, Hex(0xF5D0FE, 0.68f));
            }
            return Build(key, S, S, px);
        }

        // =========================================================================
        // 5. TACTICAL SKILL TARGET RETICLE (96x96)
        // =========================================================================
        public static Sprite SkillTargetReticle()
        {
            const string key = "sk_target_reticle_v1";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int S = 96;
            var px = new Color32[S * S];
            float cx = 47.5f, cy = 47.5f;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / 45f;
                    if (d > 1f) continue;
                    float ang = Mathf.Atan2(dy, dx);
                    bool dash = Mathf.Sin(ang * 12f) > -0.25f;
                    if (d < 0.92f) Blend(px, S, S, x, y, new Color(1f, 1f, 1f, 0.14f));
                    if (dash && Mathf.Abs(d - 0.94f) < 0.055f) Blend(px, S, S, x, y, Color.white);
                }
            DrawLine(px, S, S, cx - 12f, cy, cx + 12f, cy, 1.5f, Color.white);
            DrawLine(px, S, S, cx, cy - 12f, cx, cy + 12f, 1.5f, Color.white);
            return Build(key, S, S, px);
        }

        // =========================================================================
        // 6. BRIGHT COMIC-FANTASY START SCREEN BACKDROP (480x270 — Exact Empire Warriors TD Ref!)
        //    Bright Turquoise-Mint Daylight Sky + Fluffy White Clouds + Left Archer Tower & Charging
        //    Golden Knight vs Right Frost Yeti Behemoth, Goblin, Wraith, Flying Eye & Roaring Orc!
        // =========================================================================
        public static Sprite StartScreenBackdrop()
        {
            const string key = "start_screen_bg_v2";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int W = 480, H = 270;
            var px = new Color32[W * H];
            Color ink = Hex(0x221B18);

            // 1. Bright Daylight Turquoise -> Mint-Cyan Sky Gradient!
            Color skyTop = Hex(0x46C4EA), skyMid = Hex(0x88ECDF), skyBot = Hex(0xE4FFF6);
            for (int y = 0; y < H; y++)
            {
                float ny = y / (float)(H - 1);
                Color row = ny > 0.55f
                    ? Color.Lerp(skyMid, skyTop, (ny - 0.55f) / 0.45f)
                    : Color.Lerp(skyBot, skyMid, ny / 0.55f);
                for (int x = 0; x < W; x++) px[y * W + x] = row;
            }

            // 2. Huge Fluffy White Comic Clouds billowing on Left & Right!
            Color cld = Hex(0xF6FFFE), cldSh = Hex(0xC6F2EC);
            float[,] clouds =
            {
                { 42, 210, 56, 44 }, { 96, 178, 48, 38 }, { 142, 132, 42, 30 }, { 70, 128, 52, 34 },
                { 425, 206, 62, 46 }, { 370, 172, 46, 36 }, { 338, 128, 40, 28 }, { 406, 122, 54, 34 },
                { 225, 118, 48, 26 }, { 285, 126, 44, 24 },
            };
            for (int i = 0; i < clouds.GetLength(0); i++)
            {
                DrawEllipse(px, W, H, clouds[i, 0], clouds[i, 1] - 4, clouds[i, 2], clouds[i, 3], cldSh);
                DrawEllipse(px, W, H, clouds[i, 0], clouds[i, 1], clouds[i, 2] * 0.94f, clouds[i, 3] * 0.90f, cld);
            }

            // 3. Distant Misty Blue-Grey Fortress & Rock Spire Silhouettes (Background Depth!)
            Color bgSil = Hex(0x88A6B2), bgSilDk = Hex(0x648092);
            DrawTri(px, W, H, 108, 30, 188, 30, 138, 146, bgSil);
            DrawRect(px, W, H, 128, 30, 152, 112, bgSilDk);
            DrawTri(px, W, H, 310, 30, 410, 30, 355, 142, bgSil);

            // 4. LEFT SIDE: WOODEN ARCHER TOWER + RED/WHITE BULLSEYE TARGET + GREEN ARCHER!
            Color wdLt = Hex(0xA6743E), wdMid = Hex(0x7E5228), wdDk = Hex(0x4E3016);
            Color grLt = Hex(0x88B838), grMid = Hex(0x5A8824), grDk = Hex(0x365814);
            // Tower base logs & leafy platform
            DrawRect(px, W, H, 0, 24, 96, 156, ink);
            DrawRect(px, W, H, 0, 28, 92, 152, wdMid);
            DrawRect(px, W, H, 12, 32, 34, 144, wdLt);
            DrawRect(px, W, H, 40, 32, 62, 144, grMid);
            DrawEllipse(px, W, H, 38f, 156f, 66f, 22f, ink);
            DrawEllipse(px, W, H, 38f, 156f, 62f, 18f, grLt);
            // Iconic Red & White Bullseye Target on tower side with 2 arrows stuck in it!
            DrawEllipse(px, W, H, 76f, 124f, 30f, 36f, ink);
            DrawEllipse(px, W, H, 76f, 124f, 26f, 32f, Hex(0xFFF6E0));
            DrawEllipse(px, W, H, 76f, 124f, 18f, 22f, Hex(0xD83828));
            DrawEllipse(px, W, H, 76f, 124f, 10f, 13f, Hex(0xFFF6E0));
            DrawEllipse(px, W, H, 76f, 124f, 4.5f, 5.5f, Hex(0xD83828));
            DrawLine(px, W, H, 76, 124, 114, 150, 2.2f, ink);
            DrawLine(px, W, H, 76, 124, 114, 150, 1.1f, Hex(0xE8C478));
            DrawLine(px, W, H, 82, 116, 118, 136, 2.2f, ink);
            DrawLine(px, W, H, 82, 116, 118, 136, 1.1f, Hex(0xE8C478));
            // Green hooded archer drawing bow atop the tower!
            DrawEllipse(px, W, H, 50f, 186f, 16f, 18f, ink);
            DrawEllipse(px, W, H, 50f, 186f, 13f, 15f, grMid);
            DrawEllipse(px, W, H, 53f, 206f, 14f, 14f, ink);
            DrawEllipse(px, W, H, 53f, 206f, 11f, 11f, grLt);
            DrawEllipse(px, W, H, 58f, 204f, 6.5f, 7f, Hex(0xF6CE9E));
            // Curved brown longbow + taut string + aimed arrow
            DrawLine(px, W, H, 54, 248, 86, 220, 4.2f, ink);
            DrawLine(px, W, H, 86, 220, 94, 174, 4.2f, ink);
            DrawLine(px, W, H, 54, 248, 86, 220, 2.2f, wdLt);
            DrawLine(px, W, H, 86, 220, 94, 174, 2.2f, wdLt);
            DrawLine(px, W, H, 54, 246, 54, 198, 1.2f, ink);
            DrawLine(px, W, H, 54, 198, 92, 176, 1.2f, ink);
            DrawLine(px, W, H, 54, 198, 98, 204, 2.0f, ink);

            // 5. BOTTOM-LEFT FOREGROUND: IRON KNIGHT HELMET!
            DrawEllipse(px, W, H, 54f, 44f, 46f, 42f, ink);
            DrawEllipse(px, W, H, 54f, 44f, 42f, 38f, Hex(0x8896A4));
            DrawEllipse(px, W, H, 48f, 52f, 30f, 22f, Hex(0xB8C6D4));
            DrawRect(px, W, H, 42, 32, 82, 42, ink); // knight visor slit
            DrawRect(px, W, H, 58, 18, 66, 52, ink);

            // 6. CENTER-LEFT: CHARGING GOLDEN HERO (ALDRIC) THRUSTING GIANT GOLDEN SPEAR!
            Color gdHi = Hex(0xFFF098), gdMid = Hex(0xD89828), gdDk = Hex(0x8E5A12);
            // Charging legs & red waistcloth
            DrawLine(px, W, H, 198, 56, 174, 24, 6f, ink);
            DrawLine(px, W, H, 212, 56, 226, 24, 6f, ink);
            DrawTri(px, W, H, 194, 60, 224, 60, 220, 34, Hex(0xC83424));
            // Golden armored torso, pauldrons & horned helm
            DrawEllipse(px, W, H, 206f, 70f, 18f, 18f, ink);
            DrawEllipse(px, W, H, 206f, 70f, 15f, 15f, gdMid);
            DrawEllipse(px, W, H, 212f, 90f, 13f, 13f, ink);
            DrawEllipse(px, W, H, 212f, 90f, 10f, 10f, gdHi);
            // Giant Golden Spear thrust dramatically up-left!
            DrawLine(px, W, H, 218, 56, 154, 114, 4.5f, ink);
            DrawLine(px, W, H, 218, 56, 154, 114, 2.2f, wdLt);
            DrawTri(px, W, H, 162, 92, 182, 114, 124, 146, ink);
            DrawTri(px, W, H, 162, 96, 178, 114, 129, 142, gdHi);
            DrawTri(px, W, H, 162, 96, 170, 106, 129, 142, Hex(0xFFFCE4));

            // 7. CENTER-RIGHT: HUGE BLUE-GREY FROST YETI BEHEMOTH RAISING MASSIVE FIST!
            Color ytHi = Hex(0xA6C6D8), ytMid = Hex(0x6E8FA4), ytDk = Hex(0x3D5668);
            // Massive gorilla torso & legs
            DrawLine(px, W, H, 272, 68, 256, 24, 11f, ink);
            DrawLine(px, W, H, 272, 68, 256, 24, 8f, ytMid);
            DrawLine(px, W, H, 304, 68, 316, 24, 11f, ink);
            DrawLine(px, W, H, 304, 68, 316, 24, 8f, ytMid);
            DrawEllipse(px, W, H, 288f, 84f, 34f, 32f, ink);
            DrawEllipse(px, W, H, 288f, 84f, 30f, 28f, ytMid);
            DrawEllipse(px, W, H, 288f, 92f, 22f, 18f, ytHi);
            // Skull belt
            DrawEllipse(px, W, H, 286f, 64f, 9f, 9f, ink);
            DrawEllipse(px, W, H, 286f, 64f, 6.5f, 6.5f, Color.white);
            // Raised giant left fist!
            DrawLine(px, W, H, 308, 92, 334, 118, 12f, ink);
            DrawLine(px, W, H, 308, 92, 334, 118, 9f, ytMid);
            DrawEllipse(px, W, H, 334f, 126f, 17f, 15f, ink);
            DrawEllipse(px, W, H, 334f, 126f, 14f, 12f, ytHi);
            // Yeti fierce tusked head!
            DrawEllipse(px, W, H, 282f, 116f, 20f, 18f, ink);
            DrawEllipse(px, W, H, 282f, 116f, 17f, 15f, ytHi);
            DrawTri(px, W, H, 272, 108, 278, 108, 274, 118, Color.white);
            DrawTri(px, W, H, 286, 108, 292, 108, 290, 118, Color.white);

            // 8. RIGHT MIDGROUND: GREEN GOBLIN + FLOATING DARK WRAITH + FLYING ONE-EYED DEMON ORB!
            // Green Goblin crouching
            DrawEllipse(px, W, H, 360f, 52f, 16f, 16f, ink);
            DrawEllipse(px, W, H, 360f, 52f, 13f, 13f, Hex(0x649E32));
            DrawTri(px, W, H, 344, 62, 356, 56, 332, 68, Hex(0x7CC03C));
            // Tall Dark Purple Wraith floating mid-right
            DrawTri(px, W, H, 376, 62, 424, 62, 394, 176, ink);
            DrawTri(px, W, H, 380, 66, 420, 66, 394, 170, Hex(0x4E3A64));
            DrawEllipse(px, W, H, 396f, 178f, 14f, 16f, Hex(0xCBD5E1));
            DrawEllipse(px, W, H, 398f, 196f, 8f, 10f, Hex(0x991B1B));
            // Flying One-Eyed Spiky Demon Orb in sky!
            DrawEllipse(px, W, H, 354f, 198f, 14f, 13f, ink);
            DrawEllipse(px, W, H, 354f, 198f, 11f, 10f, Hex(0xA83232));
            DrawEllipse(px, W, H, 354f, 198f, 6.5f, 6.5f, Color.white);
            DrawEllipse(px, W, H, 353f, 198f, 3.0f, 3.0f, ink);

            // 9. BOTTOM-RIGHT FOREGROUND: HUGE ROARING SPIKY-HELMETED ORC WARLORD!
            DrawEllipse(px, W, H, 444f, 64f, 54f, 62f, ink);
            DrawEllipse(px, W, H, 444f, 64f, 50f, 58f, Hex(0x8C5838)); // spiked copper-brown orc helm!
            DrawTri(px, W, H, 422, 106, 442, 106, 432, 144, ink);
            DrawTri(px, W, H, 425, 108, 439, 108, 432, 140, Hex(0xCBD5E1)); // helmet spike!
            // Roaring green orc face, wide red mouth & tusks!
            DrawEllipse(px, W, H, 436f, 48f, 34f, 28f, Hex(0x6E9A48));
            DrawEllipse(px, W, H, 432f, 42f, 22f, 16f, Hex(0x6E1818));
            DrawTri(px, W, H, 412, 34, 422, 34, 416, 52, Color.white);
            DrawTri(px, W, H, 442, 34, 452, 34, 448, 52, Color.white);

            // Subtle dark footer strip for crisp bottom loading bar contrast
            for (int y = 0; y < 34; y++)
            {
                float a = (1f - y / 34f) * 0.45f;
                for (int x = 0; x < W; x++) Blend(px, W, H, x, y, new Color(0.06f, 0.05f, 0.08f, a));
            }

            return Build(key, W, H, px);
        }

        // =========================================================================
        // 7. BOLD COMIC CROSSED-SWORDS TITLE CREST (240x104 — Matching Reference Top-Center Logo!)
        // =========================================================================
        public static Sprite StartTitleCrest()
        {
            const string key = "start_title_crest_v2";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int W = 240, H = 104;
            var px = new Color32[W * H];
            Color ink = Hex(0x221612);
            Color bldHi = Hex(0xF8FAFC), bldMid = Hex(0xCBD5E1), bldDk = Hex(0x64748B);
            Color hil = Hex(0x9A6434), gd = Hex(0xF6C638);
            Color navy = Hex(0x2D3748), navyHi = Hex(0x4A5568);
            Color red = Hex(0xDC2626), redHi = Hex(0xF87171);

            // 1. Giant Crossed Steel Broadswords behind logo!
            DrawLine(px, W, H, 34, 96, 206, 12, 11f, ink);
            DrawLine(px, W, H, 34, 96, 206, 12, 7f, bldMid);
            DrawLine(px, W, H, 34, 96, 206, 12, 3f, bldHi);
            DrawLine(px, W, H, 206, 96, 34, 12, 11f, ink);
            DrawLine(px, W, H, 206, 96, 34, 12, 7f, bldMid);
            DrawLine(px, W, H, 206, 96, 34, 12, 3f, bldHi);
            // Sword Hilts & Pommels at upper-left & upper-right!
            DrawLine(px, W, H, 26, 96, 52, 78, 8f, ink);
            DrawLine(px, W, H, 26, 96, 52, 78, 5f, hil);
            DrawLine(px, W, H, 214, 96, 188, 78, 8f, ink);
            DrawLine(px, W, H, 214, 96, 188, 78, 5f, hil);
            DrawEllipse(px, W, H, 54f, 76f, 11f, 8f, ink);
            DrawEllipse(px, W, H, 54f, 76f, 8f, 5f, bldDk);
            DrawEllipse(px, W, H, 186f, 76f, 11f, 8f, ink);
            DrawEllipse(px, W, H, 186f, 76f, 8f, 5f, bldDk);

            // 2. Top Arched Steel-Navy Banner ("KINGDOM" / "MERGE IDLE")
            DrawRect(px, W, H, 58, 66, 182, 88, ink);
            DrawRect(px, W, H, 61, 69, 179, 85, navy);
            DrawRect(px, W, H, 61, 80, 179, 85, navyHi);

            // 3. Center Bold Golden-Orange Title Backing Plaque
            DrawRect(px, W, H, 30, 28, 210, 68, ink);
            DrawRect(px, W, H, 34, 32, 206, 64, Hex(0xB45309));
            DrawRect(px, W, H, 36, 36, 204, 62, gd);

            // 4. Bottom Vivid Crimson-Red "TD" Crest Tag!
            DrawRect(px, W, H, 78, 8, 162, 32, ink);
            DrawRect(px, W, H, 81, 11, 159, 29, red);
            DrawRect(px, W, H, 81, 23, 159, 29, redHi);

            return Build(key, W, H, px);
        }
    }
}
