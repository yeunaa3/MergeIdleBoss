using System;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>Do trang tri them cho map SA MAC (11..15) va NUI LUA (16..20): co chan = (cx, by), by la y duoi cung (y len tren).</summary>
    public static partial class MapPixelArt
    {
        /// <summary>BAI DAT + BANG CHI DAN dung chung cho MOI map (chi doi mau theo chu de): be tron 4 lop + coc go + bang go.</summary>
        static void DrawSlotMound(Color32[] px, int sx, int sy, Color outline, Color rim, Color fill, Color hi)
        {
            DiskM(px, sx, sy - 1, 21f, 13.5f, outline);
            DiskM(px, sx, sy, 19f, 11.5f, rim);
            DiskM(px, sx, sy + 1, 17f, 9.5f, fill);
            DiskM(px, sx - 2, sy + 3, 11f, 5f, hi);
            DrawIceSign(px, sx, sy - 2);
        }

        // ---------- SA MAC ----------
        static void DrawPalm(Color32[] px, int cx, int by, int h)
        {
            Color ink = Hex(0x3A2410), tr1 = Hex(0xA8743A), tr2 = Hex(0x80531F), lf1 = Hex(0x2E9A3C), lf2 = Hex(0x1C6E2A), lf3 = Hex(0x5CCB58), lInk = Hex(0x0F3A18);
            DiskM(px, cx + 3, by - 1, h * 0.35f, 3.5f, new Color(0.30f, 0.17f, 0.04f, 0.30f));
            for (int dy = 0; dy < h; dy++)
            {
                int bend = Mathf.RoundToInt(Mathf.Sin(dy / (float)h * 2.2f) * 3f);
                for (int dx = -1; dx <= 1; dx++)
                    PutM(px, cx + bend + dx, by + dy, dx == -1 ? ink : (dx == 0 ? ((dy / 3) % 2 == 0 ? tr1 : tr2) : tr2));
            }
            int topX = cx + Mathf.RoundToInt(Mathf.Sin(2.2f) * 3f), topY = by + h;
            for (int a = 0; a < 7; a++)
            {
                float ang = (a / 6f) * Mathf.PI;      // nua tren
                float dxn = Mathf.Cos(ang), dyn = Mathf.Sin(ang) * 0.55f - 0.25f;
                int len = 11 + (a % 2) * 3;
                for (int k = 0; k < len; k++)
                {
                    int x = topX + Mathf.RoundToInt(dxn * k);
                    int y = topY + Mathf.RoundToInt(dyn * k - (k * k) * 0.018f * (dxn < 0 ? 1 : 1)) + 2;
                    Color c = (k < 2) ? lInk : (a % 3 == 0 ? lf3 : (a % 2 == 0 ? lf1 : lf2));
                    PutM(px, x, y, c); PutM(px, x, y + 1, lf1); PutM(px, x, y - 1, lInk);
                }
            }
            DiskM(px, topX, topY, 2.2f, 2.2f, Hex(0x6A3E18));
        }

        static void DrawDryBush(Color32[] px, int cx, int by)
        {
            Color a = Hex(0x8A5A22), b = Hex(0xB57C34), ink = Hex(0x4A2E10);
            DiskM(px, cx + 2, by - 1, 8f, 2.5f, new Color(0.30f, 0.17f, 0.04f, 0.25f));
            for (int s = -3; s <= 3; s++)
            {
                int len = 6 + (Mathf.Abs(s) == 0 ? 3 : 0) + (s & 1);
                for (int k = 0; k < len; k++)
                {
                    int x = cx + s * (k / 3 + 1) / 2 + (s * k) / 5, y = by + k;
                    PutM(px, x, y, (k + s) % 3 == 0 ? b : a);
                }
                PutM(px, cx + s * 2, by + len, ink);
            }
        }

        static void DrawTent(Color32[] px, int cx, int by)
        {
            Color ink = Hex(0x3E2410), c1 = Hex(0xE9D3A0), c2 = Hex(0xC9A86A), c3 = Hex(0xA9453A), dk = Hex(0x6A4A2A);
            DiskM(px, cx + 4, by - 2, 24f, 5f, new Color(0.30f, 0.17f, 0.04f, 0.30f));
            int h = 24, w = 20;
            for (int dy = 0; dy < h; dy++)
            {
                int hw = Mathf.RoundToInt(w * (1f - dy / (float)h));
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = dx == -hw || dx == hw || dy == h - 1;
                    Color c = edge ? ink : (dx < -1 ? c1 : c2);
                    if (!edge && dy < 3) c = c3;
                    PutM(px, cx + dx, by + dy, c);
                }
            }
            for (int dy = 0; dy < 9; dy++) for (int dx = -2; dx <= 2; dx++) PutM(px, cx + dx, by + dy, (dx == -2 || dx == 2) ? ink : dk);
            for (int dx = -w; dx <= w; dx += 3) PutM(px, cx + dx, by + 1, c3);
            for (int dy = 0; dy < 5; dy++) PutM(px, cx, by + h + dy, ink);
            for (int k = 0; k < 5; k++) PutM(px, cx + 1 + k, by + h + 3 - k / 2, c3);
        }

        static void DrawBrokenColumn(Color32[] px, int cx, int by, int h, Color lt, Color md, Color dk, Color ink)
        {
            DiskM(px, cx + 3, by - 1, 14f, 4f, new Color(0f, 0f, 0f, 0.25f));
            int w = 5;
            for (int dy = 0; dy < h; dy++)
            {
                int top = h - 1 - ((cx + dy) % 4 == 0 && dy > h - 5 ? 2 : 0);
                if (dy > top) continue;
                for (int dx = -w; dx <= w; dx++)
                {
                    bool edge = dx == -w || dx == w || dy == top;
                    Color c = edge ? ink : (dx < -1 ? lt : (dx > 2 ? dk : md));
                    if (!edge && dy % 6 == 0) c = dk;
                    PutM(px, cx + dx, by + dy, c);
                }
            }
            // manh vo nam canh
            for (int dy = 0; dy < 4; dy++) for (int dx = 0; dx < 8; dx++) PutM(px, cx + 9 + dx, by + dy, (dy == 0 || dx == 7 || dy == 3) ? ink : md);
        }

        static void DrawCrate(Color32[] px, int cx, int by, bool sand)
        {
            Color ink = sand ? Hex(0x3E2410) : Hex(0x1C1618), wd = sand ? Hex(0xB07838) : Hex(0x5C4A40), wl = sand ? Hex(0xD9A25A) : Hex(0x7E6A5E);
            DiskM(px, cx + 3, by - 1, 12f, 3f, new Color(0f, 0f, 0f, 0.22f));
            for (int dy = 0; dy < 12; dy++)
                for (int dx = -7; dx <= 7; dx++)
                {
                    bool edge = dx == -7 || dx == 7 || dy == 0 || dy == 11;
                    bool band = dy == 5 || dy == 6 || Mathf.Abs(Mathf.Abs(dx) - 4) == 0 && false;
                    PutM(px, cx + dx, by + dy, edge ? ink : (band ? wd : ((dy > 8) ? wl : wd)));
                }
            for (int k = -5; k <= 5; k++) PutM(px, cx + k, by + 6 + (k / 2), ink);
        }

        static void DrawCowSkull(Color32[] px, int x, int y)
        {
            Color b = Hex(0xFFF8E6), bd = Hex(0xCDBE9A), ink = Hex(0x5A4A30);
            for (int dx = -5; dx <= 5; dx++) { PutM(px, x + dx, y + 3, b); PutM(px, x + dx, y + 2, bd); }
            DiskM(px, x, y, 5f, 4.5f, b); DiskM(px, x, y - 1, 4f, 3f, bd);
            PutM(px, x - 2, y, ink); PutM(px, x - 1, y, ink); PutM(px, x + 1, y, ink); PutM(px, x + 2, y, ink);
            for (int k = 0; k < 4; k++) { PutM(px, x - 6 - k, y + 4 + k / 2, b); PutM(px, x + 6 + k, y + 4 + k / 2, b); }
            PutM(px, x - 1, y - 3, ink); PutM(px, x + 1, y - 3, ink);
        }

        static void DrawSandRipples(Color32[] px, int cx, int cy, int len, Color c)
        {
            for (int k = 0; k < len; k++)
            {
                int y = cy + Mathf.RoundToInt(Mathf.Sin(k * 0.45f) * 1.2f);
                PutM(px, cx + k, y, c);
            }
        }

        // ---------- NUI LUA ----------
        static void DrawLavaPool(Color32[] px, int cx, int cy, float rx, float ry)
        {
            DiskM(px, cx, cy - 1, rx + 3f, ry + 3f, Hex(0x1C1618));
            DiskM(px, cx, cy, rx + 1.5f, ry + 1.5f, Hex(0x4A3030));
            DiskM(px, cx, cy, rx, ry, Hex(0xC4401A));
            DiskM(px, cx - 1, cy, rx * 0.72f, ry * 0.7f, Hex(0xF2641E));
            DiskM(px, cx - 2, cy + 1, rx * 0.4f, ry * 0.38f, Hex(0xFFB340));
            for (int k = 0; k < 4; k++) PutM(px, cx - 3 + k * 2, cy + 2 - (k % 2), Hex(0xFFE08A));
        }

        static void DrawObsidian(Color32[] px, int cx, int by, int h)
        {
            Color ink = Hex(0x120C18), dk = Hex(0x2A1C3A), md = Hex(0x4A3466), lt = Hex(0x8A68B8);
            DiskM(px, cx + 3, by - 1, h * 0.55f, 3.5f, new Color(0f, 0f, 0f, 0.35f));
            for (int s = -1; s <= 1; s++)
            {
                int hh = h - Mathf.Abs(s) * (h / 3), w = 4 - Mathf.Abs(s), ox = cx + s * 6;
                for (int dy = 0; dy < hh; dy++)
                {
                    int hw = Mathf.Max(0, Mathf.RoundToInt(w * (1f - dy / (float)hh)));
                    for (int dx = -hw; dx <= hw; dx++)
                        PutM(px, ox + dx, by + dy, (dx == -hw || dx == hw) ? ink : (dx < 0 ? lt : (dx > 0 ? dk : md)));
                }
                PutM(px, ox, by + hh, ink);
            }
            DiskM(px, cx, by + 1, 5f, 1.8f, new Color(0.95f, 0.4f, 0.1f, 0.55f));
        }

        static void DrawBrazier(Color32[] px, int cx, int by)
        {
            Color ink = Hex(0x1C1618), md = Hex(0x4E4848), lt = Hex(0x7E7676);
            DiskM(px, cx + 2, by - 1, 9f, 2.8f, new Color(0f, 0f, 0f, 0.3f));
            for (int dy = 0; dy < 9; dy++) PutM(px, cx, by + dy, dy % 2 == 0 ? md : lt);
            for (int dx = -5; dx <= 5; dx++) { PutM(px, cx + dx, by + 9, ink); PutM(px, cx + dx, by + 10, (Mathf.Abs(dx) == 5) ? ink : md); PutM(px, cx + dx, by + 11, ink); }
            DiskM(px, cx, by + 14, 4f, 5f, Hex(0xD9441A));
            DiskM(px, cx, by + 15, 2.8f, 4f, Hex(0xFF9A2A));
            DiskM(px, cx, by + 16, 1.4f, 2.4f, Hex(0xFFE08A));
            DiskM(px, cx, by + 14, 8f, 8f, new Color(1f, 0.55f, 0.15f, 0.12f));
        }

        static void DrawBonePile(Color32[] px, int cx, int by)
        {
            Color b = Hex(0xE8DDC4), bd = Hex(0xA89C84), ink = Hex(0x2E2A2C);
            DiskM(px, cx + 2, by - 1, 12f, 3f, new Color(0f, 0f, 0f, 0.28f));
            for (int k = 0; k < 4; k++)
            {
                int ox = (k - 2) * 4, oy = (k % 2) * 3;
                for (int dx = -4; dx <= 4; dx++) PutM(px, cx + ox + dx, by + oy + dx / 3, dx < 0 ? b : bd);
                DiskM(px, cx + ox - 4, by + oy - 1, 1.6f, 1.6f, b); DiskM(px, cx + ox + 4, by + oy + 1, 1.6f, 1.6f, b);
            }
            DiskM(px, cx + 1, by + 6, 4.4f, 4f, b); PutM(px, cx - 1, by + 6, ink); PutM(px, cx + 2, by + 6, ink); PutM(px, cx, by + 4, ink);
        }

        static void DrawEmbers(Color32[] px, int cx, int cy, System.Random rng)
        {
            for (int k = 0; k < 5; k++)
            {
                int x = cx + rng.Next(-6, 7), y = cy + rng.Next(-3, 4);
                PutM(px, x, y, (k % 2 == 0) ? Hex(0xFF9A2A) : Hex(0xFFD070));
            }
        }
    }
}
