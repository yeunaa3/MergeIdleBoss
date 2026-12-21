using System;
using System.Collections.Generic;
using MergeBoss.Core;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// 5 MAP BANG (map 6..10, khu chien dau doc 360x396): nen tuyet xanh nhat, duong da xam + duong bang xanh ngoc cat theo DUNG HINH anh mau
    /// (luoi 3px trong MapPixelArt.IceData.cs sinh tu .claudetools/IceTrace), vien bot tuyet, song dong bang o tren, thong phu tuyet, bien chi dan go.
    /// </summary>
    public static partial class MapPixelArt
    {
        // Cong / thap da (toa do pixel anh mau 453x342): { x, y chan, loai: 0 = cong vom, 1 = thap da }
        static readonly int[][][] IceGates =
        {
            new[] { new[] { 390, 48, 0 }, new[] { 45, 210, 1 } },
            new[] { new[] { 45, 80, 1 }, new[] { 318, 78, 1 } },
            new[] { new[] { 45, 80, 1 }, new[] { 205, 46, 0 } },
            new[] { new[] { 45, 250, 1 }, new[] { 405, 250, 1 } },
            new[] { new[] { 75, 135, 0 }, new[] { 75, 305, 0 } },
        };

        static int[] DecodeIceGrid(int idx)
        {
            var st = new int[IceGridW * IceGridH];
            string[] runs = IceGrid[idx].Split(';');
            int p = 0;
            for (int r = 0; r < runs.Length; r++)
            {
                int xi = runs[r].IndexOf('x');
                int s = int.Parse(runs[r].Substring(0, xi));
                int n = int.Parse(runs[r].Substring(xi + 1));
                for (int k = 0; k < n && p < st.Length; k++) st[p++] = s;
            }
            return st;
        }

        static float[] Chamfer(bool[] seed)
        {
            var d = new float[MapW * MapH];
            for (int i = 0; i < d.Length; i++) d[i] = seed[i] ? 0f : 9999f;
            for (int y = 0; y < MapH; y++)
                for (int x = 0; x < MapW; x++)
                {
                    int p = y * MapW + x; float v = d[p];
                    if (x > 0) v = Mathf.Min(v, d[p - 1] + 1f);
                    if (y > 0) v = Mathf.Min(v, d[p - MapW] + 1f);
                    if (x > 0 && y > 0) v = Mathf.Min(v, d[p - MapW - 1] + 1.414f);
                    if (x < MapW - 1 && y > 0) v = Mathf.Min(v, d[p - MapW + 1] + 1.414f);
                    d[p] = v;
                }
            for (int y = MapH - 1; y >= 0; y--)
                for (int x = MapW - 1; x >= 0; x--)
                {
                    int p = y * MapW + x; float v = d[p];
                    if (x < MapW - 1) v = Mathf.Min(v, d[p + 1] + 1f);
                    if (y < MapH - 1) v = Mathf.Min(v, d[p + MapW] + 1f);
                    if (x < MapW - 1 && y < MapH - 1) v = Mathf.Min(v, d[p + MapW + 1] + 1.414f);
                    if (x > 0 && y < MapH - 1) v = Mathf.Min(v, d[p + MapW - 1] + 1.414f);
                    d[p] = v;
                }
            return d;
        }

        static float[] BoxBlur(float[] src, int r)
        {
            var tmp = new float[src.Length];
            var dst = new float[src.Length];
            for (int y = 0; y < MapH; y++)
                for (int x = 0; x < MapW; x++)
                {
                    float s = 0f; int n = 0;
                    for (int k = -r; k <= r; k++) { int xx = Mathf.Clamp(x + k, 0, MapW - 1); s += src[y * MapW + xx]; n++; }
                    tmp[y * MapW + x] = s / n;
                }
            for (int y = 0; y < MapH; y++)
                for (int x = 0; x < MapW; x++)
                {
                    float s = 0f; int n = 0;
                    for (int k = -r; k <= r; k++) { int yy = Mathf.Clamp(y + k, 0, MapH - 1); s += tmp[yy * MapW + x]; n++; }
                    dst[y * MapW + x] = s / n;
                }
            return dst;
        }

        static float GridBilinear(int[] st, float rx, float ry, bool iceOnly)
        {
            float gx = rx / IceCell - 0.5f, gy = ry / IceCell - 0.5f;
            int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
            float fx = gx - x0, fy = gy - y0;
            float V(int x, int y)
            {
                x = Mathf.Clamp(x, 0, IceGridW - 1); y = Mathf.Clamp(y, 0, IceGridH - 1);
                int s = st[y * IceGridW + x];
                return iceOnly ? (s == 2 ? 1f : 0f) : (s > 0 ? 1f : 0f);
            }
            return Mathf.Lerp(Mathf.Lerp(V(x0, y0), V(x0 + 1, y0), fx), Mathf.Lerp(V(x0, y0 + 1), V(x0 + 1, y0 + 1), fx), fy);
        }

        static Color IceRiverColor(int x, int y, int riverTop)
        {
            int top = MapH - 1 - y;      // 0 = mep tren
            int depth = y - riverTop;
            const int bankH = 10;
            if (top < bankH)
            {
                // bo da xam xanh xep le (nhu anh mau)
                int row = top / 5, off = (row % 2) * 4;
                int cx = (x + off) % 9, cy = top % 5;
                float ex = (cx - 4f) / 4.3f, ey = (cy - 2f) / 2.7f;
                float e = ex * ex + ey * ey;
                int sid = Hash((x + off) / 9, row);
                if (e <= 1f)
                {
                    if (e > 0.70f) return Hex(0x2F3A4A);
                    if (cx <= 3 && cy <= 1) return (sid % 3 == 0) ? Hex(0xA8B8C8) : Hex(0x8FA3B6);
                    return (sid % 3 == 0) ? Hex(0x6C8296) : ((sid % 3 == 1) ? Hex(0x5C7288) : Hex(0x4E6378));
                }
                return (Hash(x, y) % 9 == 0) ? Hex(0xE8F4FA) : Hex(0x3A4A5C);
            }
            if (depth < 2) return Hex(0xF2FAFF);          // bot tuyet sat bo
            if (depth < 4) return Hex(0xBFE6F4);
            int hh = Hash(x / 3, y);
            int band = (y + (int)(Mathf.Sin(x * 0.13f) * 1.8f)) % 7;
            if (hh % 83 == 0) return Hex(0xFFFFFF);
            if (band == 0 && (x / 9 + y) % 3 != 0) return Hex(0x2A7FA8);
            if (band == 3 && hh % 4 == 0) return Hex(0x9ADCF0);
            return (y % 2 == 0) ? Hex(0x3C97C0) : Hex(0x358DB6);
        }

        static void DrawSnowPine(Color32[] px, int cx, int by, int r)
        {
            Color ink = Hex(0x1B4552), dk = Hex(0x2F7A78), md = Hex(0x3E9690), lt = Hex(0x63B8AB), sn = Hex(0xF4FBFF), snDk = Hex(0xBFE0EE);
            DiskM(px, cx + 2, by - 1, r * 0.9f, r * 0.32f, new Color(0.10f, 0.25f, 0.32f, 0.30f));
            for (int dy = 0; dy <= r / 3; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    PutM(px, cx + dx, by + dy, dx < 0 ? Hex(0x8A5A32) : Hex(0x5E3A1C));
            for (int t = 0; t < 3; t++)
            {
                int baseY = by + r / 3 + t * Mathf.RoundToInt(r * 0.62f);
                int h = Mathf.RoundToInt(r * 1.05f);
                float halfBase = r * (1.0f - 0.2f * t);
                for (int dy = 0; dy <= h; dy++)
                {
                    float f = 1f - dy / (float)h;
                    int hw = Mathf.RoundToInt(halfBase * f);
                    for (int dx = -hw; dx <= hw; dx++)
                    {
                        bool edge = dx == -hw || dx == hw || dy == 0 || dy == h;
                        Color c;
                        if (edge) c = ink;
                        else if (dy > h * 0.55f) c = dx < hw * 0.25f ? sn : snDk;
                        else c = dx < -hw * 0.2f ? lt : (dx > hw * 0.3f ? dk : md);
                        PutM(px, cx + dx, baseY + dy, c);
                    }
                }
            }
        }

        static void DrawBareShrub(Color32[] px, int cx, int by)
        {
            Color wd = Hex(0x7A5A3A), wl = Hex(0xB08A5E), sn = Hex(0xF4FBFF);
            for (int dy = 0; dy < 9; dy++) PutM(px, cx, by + dy, dy % 2 == 0 ? wd : wl);
            for (int dy = 3; dy < 9; dy++) { PutM(px, cx - (dy - 2) / 2, by + dy, wd); PutM(px, cx + (dy - 2) / 2, by + dy, wl); }
            PutM(px, cx - 3, by + 9, sn); PutM(px, cx + 3, by + 9, sn); PutM(px, cx, by + 10, sn); PutM(px, cx - 1, by + 10, sn);
        }

        static void DrawSnowStump(Color32[] px, int x, int y)
        {
            DiskM(px, x, y - 3, 8f, 3.5f, new Color(0.10f, 0.25f, 0.32f, 0.30f));
            for (int dy = 0; dy < 8; dy++)
                for (int dx = -6; dx <= 6; dx++)
                    PutM(px, x + dx, y + dy - 4, (dx == -6 || dx == 6) ? Hex(0x4A2E1A) : (dx < 0 ? Hex(0xA2682F) : Hex(0x7A4A22)));
            DiskM(px, x, y + 4, 6.8f, 3.4f, Hex(0x4A2E1A));
            DiskM(px, x, y + 5, 6.0f, 3.0f, Hex(0xF4FBFF));
            DiskM(px, x + 1, y + 4, 3.0f, 1.4f, Hex(0xBFE0EE));
        }

        static void DrawSnowPeak(Color32[] px, int cx, int by, int w, int h)
        {
            Color ink = Hex(0x2B3C4C), lt = Hex(0xA9BED0), dk = Hex(0x6E869C), sn = Hex(0xFFFFFF), snDk = Hex(0xCFE5F1);
            DiskM(px, cx + 4, by - 1, w * 0.55f, 4f, new Color(0.10f, 0.25f, 0.32f, 0.28f));
            for (int dy = 0; dy <= h; dy++)
            {
                float f = 1f - dy / (float)h;
                int hw = Mathf.RoundToInt(w * 0.5f * f * (1f + 0.12f * Mathf.Sin(dy * 0.7f)));
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = dx == -hw || dx == hw || dy == 0;
                    Color c;
                    if (edge) c = ink;
                    else if (dy > h * 0.62f) c = dx < hw * 0.1f ? sn : snDk;
                    else if ((dx + dy / 2) % 9 == 0) c = Hex(0x56708A);
                    else c = dx < -hw * 0.1f ? lt : dk;
                    PutM(px, cx + dx, by + dy, c);
                }
            }
        }

        static void DrawSnowLog(Color32[] px, int x, int y)
        {
            DiskM(px, x + 2, y - 3, 11f, 3.5f, new Color(0.10f, 0.25f, 0.32f, 0.30f));
            for (int dy = 0; dy < 7; dy++)
                for (int dx = -9; dx <= 9; dx++)
                {
                    bool edge = dx == -9 || dx == 9 || dy == 0 || dy == 6;
                    PutM(px, x + dx, y + dy - 3, edge ? Hex(0x4A2E1A) : (dy > 3 ? Hex(0xB4783E) : Hex(0x8A5A2E)));
                }
            DiskM(px, x - 9, y, 3.2f, 3.6f, Hex(0x4A2E1A));
            DiskM(px, x - 9, y, 2.4f, 2.8f, Hex(0xE8C27A));
            for (int dx = -6; dx <= 7; dx++) { PutM(px, x + dx, y + 3, Color.white); if (dx % 2 == 0) PutM(px, x + dx, y + 4, Hex(0xE4F4FB)); }
        }

        static void DrawIceSign(Color32[] px, int cx, int by)
        {
            Color ink = Hex(0x3A2412);
            for (int dy = 0; dy < 12; dy++) { PutM(px, cx, by + dy, Hex(0x8A5A2E)); PutM(px, cx + 1, by + dy, Hex(0x5E3A1C)); }
            for (int dy = 0; dy < 8; dy++)
                for (int dx = -5; dx <= 5; dx++)
                {
                    bool edge = dx == -5 || dx == 5 || dy == 0 || dy == 7;
                    PutM(px, cx + dx, by + 10 + dy, edge ? ink : (dy > 4 ? Hex(0xF2DDA6) : Hex(0xDDBE7C)));
                }
            PutM(px, cx - 1, by + 14, Hex(0x8A5A2E)); PutM(px, cx, by + 14, Hex(0x8A5A2E)); PutM(px, cx + 1, by + 14, Hex(0x8A5A2E));
            PutM(px, cx, by + 13, Hex(0x8A5A2E)); PutM(px, cx, by + 15, Hex(0x8A5A2E));
        }

        static void DrawIceTower(Color32[] px, int cx, int baseY, int seed)
        {
            Color moss = Hex(0xD8EEF6);
            const int w = 15, h = 46;
            DiskM(px, cx + 2, baseY, 13f, 4f, new Color(0.10f, 0.25f, 0.32f, 0.36f));
            for (int v = 0; v < h; v++)
            {
                int cut = v > h - 6 ? (v - (h - 6)) / 2 + 1 : 0;
                for (int u = cut; u < w - cut; u++)
                {
                    Color c = StoneShade(u, v, w, h, seed);
                    if (v >= h - 14 && v <= h - 12) c = (u == 0 || u == w - 1) ? Hex(0x2B3038) : Hex(0x4B525B);   // dai thap toi
                    PutM(px, cx - w / 2 + u, baseY + v, c);
                }
            }
            // mu tuyet tren dinh
            for (int u = 2; u < w - 2; u++) { PutM(px, cx - w / 2 + u, baseY + h - 2, Color.white); PutM(px, cx - w / 2 + u, baseY + h - 3, moss); }
            for (int u = 3; u < w - 3; u++) PutM(px, cx - w / 2 + u, baseY + h - 1, Color.white);
        }

        public static Sprite GenerateIceMap(int mapId)
        {
            string key = "ice_map_" + mapId;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            int idx = Mathf.Clamp(mapId - 6, 0, IceGrid.Length - 1);
            MapDef def = GameBalance.GetMapDef(mapId);
            var px = new Color32[MapW * MapH];
            var rng = new System.Random(20271001 + mapId * 733);

            Color ink = Hex(0x1B4552);
            Color snowA = Hex(0x8EC9DB), snowB = Hex(0x9FD3E2), snowC = Hex(0x80BED3), snowD = Hex(0xB4DEEA);
            Color foam = Hex(0xF8FDFF), foamMid = Hex(0xD6EEF8), foamDk = Hex(0xB4DAEA);
            Color stoneA = Hex(0xBBC9C9), stoneB = Hex(0xB1BFC0), stoneC = Hex(0xCAD6D6), stoneEdge = Hex(0x93A6AB);
            Color iceA = Hex(0x9BF1EF), iceB = Hex(0x86E3E6), iceC = Hex(0xC5FAFA), iceEdge = Hex(0x5FC4D2);

            // 1) Mat na duong tu luoi anh mau (noi suy mem + nhieu bien)
            int[] st = DecodeIceGrid(idx);
            var road = new bool[MapW * MapH];
            var roadF = new float[MapW * MapH];
            var iceV = new float[MapW * MapH];
            for (int y = 0; y < MapH; y++)
                for (int x = 0; x < MapW; x++)
                {
                    float rx = x / 0.7947f, ry = (MapH - 1 - y) / 1.1579f;
                    roadF[y * MapW + x] = GridBilinear(st, rx, ry, false);
                    iceV[y * MapW + x] = GridBilinear(st, rx, ry, true);
                }
            // lam tron goc / bo rang cua cua luoi 3px (mep cong bo tron nhu anh mau)
            roadF = BoxBlur(BoxBlur(roadF, 3), 3);   // bo tron goc nhe, giu hinh dang nhu anh goc
            iceV = BoxBlur(BoxBlur(iceV, 3), 3);
            for (int y = 0; y < MapH; y++)
                for (int x = 0; x < MapW; x++)
                {
                    float wob = Mathf.Sin(x * 0.29f + y * 0.17f) * 0.012f + Mathf.Cos(y * 0.25f - x * 0.11f) * 0.01f;   // gan nhu khong rung: mep thang, vuong gon
                    road[y * MapW + x] = roadF[y * MapW + x] + wob > 0.5f;
                    iceV[y * MapW + x] += wob * 0.6f;
                }
            int riverBase = MapH - RiverH;
            for (int y = riverBase - 2; y < MapH; y++) for (int x = 0; x < MapW; x++) road[y * MapW + x] = false;   // song thay duong o day
            var inv = new bool[MapW * MapH];
            for (int i = 0; i < inv.Length; i++) inv[i] = !road[i];
            float[] dOut = Chamfer(road);   // khoang cach tu pixel (ngoai duong) toi duong
            float[] dIn = Chamfer(inv);     // khoang cach tu pixel (trong duong) toi mep

            // 2) To mau nen
            for (int y = 0; y < MapH; y++)
            {
                for (int x = 0; x < MapW; x++)
                {
                    int p = y * MapW + x;
                    int hh = Hash(x, y);
                    int riverTop = MapH - RiverH + (int)(Mathf.Sin(x * 0.09f) * 2f);
                    if (y >= riverTop) { px[p] = IceRiverColor(x, y, riverTop); continue; }

                    Color c;
                    if (road[p])
                    {
                        float di = dIn[p];
                        if (iceV[p] > 0.5f)
                        {
                            // duong BANG: xanh ngoc, vet xuoc cheo trang, mep dam
                            c = ((x + y) % 11 < 5) ? iceA : iceB;
                            if ((x * 2 + y) % 17 == 0 || (x * 2 + y) % 17 == 1) c = iceC;
                            if (hh % 31 == 0) c = iceC;
                            if (di <= 2.2f) c = iceEdge;
                            else if (di <= 4f) c = Color.Lerp(c, iceEdge, 0.28f);
                        }
                        else
                        {
                            // duong DA xam: dom nhe, mep dam
                            c = (hh % 7 == 0) ? stoneB : ((hh % 5 == 0) ? stoneC : stoneA);
                            if (hh % 53 == 0) c = stoneEdge;
                            if (di <= 2.2f) c = stoneEdge;
                            else if (di <= 4f) c = Color.Lerp(c, stoneEdge, 0.25f);
                        }
                    }
                    else
                    {
                        float n = Mathf.Sin(x * 0.07f) * Mathf.Cos(y * 0.06f) + Mathf.Sin((x + y) * 0.045f) * 0.5f;
                        c = n > 0.55f ? snowD : (n > 0.0f ? snowB : (n > -0.5f ? snowA : snowC));
                        if (hh % 47 == 0) c = snowD;
                        else if (hh % 59 == 0) c = snowC;
                        float d = dOut[p];
                        float wob = Mathf.Sin(x * 0.31f + y * 0.17f) * 0.9f + Mathf.Cos(y * 0.27f - x * 0.11f) * 0.7f;
                        if (d <= 2.4f + wob * 0.5f) c = (hh % 3 == 0) ? foamMid : foam;
                        else if (d <= 4.4f + wob * 0.6f) c = ((hh + x) % 3 == 0) ? foamMid : foamDk;
                    }
                    px[p] = c;
                }
            }

            // 2b) Bo song: dai tuyet o sat bo (tren duong dong bang)
            for (int x = 0; x < MapW; x++)
            {
                int riverTop = MapH - RiverH + (int)(Mathf.Sin(x * 0.09f) * 2f);
                for (int y = riverTop - 4; y < riverTop; y++)
                    if (y >= 0 && !road[y * MapW + x]) px[y * MapW + x] = (y >= riverTop - 2) ? foam : ((Hash(x, y) % 3 == 0) ? foamMid : foamDk);
            }

            // 3) Mo tuyet + bang chi dan go duoi moi o dat thap
            for (int s = 0; s < def.SlotAnchors.Length; s++)
            {
                int sx = Mathf.RoundToInt(def.SlotAnchors[s][0] * MapW);
                int sy = Mathf.RoundToInt(def.SlotAnchors[s][1] * MapH) - 2;
                DrawSlotMound(px, sx, sy, foamDk, foam, Hex(0xDCF0F8), Color.white);
            }

            // 4) Soi / tuyet lap lanh / vet bang nho (tranh duong)
            for (int i = 0; i < 420; i++)
            {
                int gx = rng.Next(4, MapW - 4), gy = rng.Next(4, MapH - RiverH - 8);
                int gp = gy * MapW + gx;
                if (road[gp] || dOut[gp] < 7f) continue;
                Color tc = (i % 3 == 0) ? Color.white : snowD;
                PutM(px, gx, gy, tc); PutM(px, gx + 1, gy, tc); if (i % 5 == 0) PutM(px, gx, gy + 1, tc);
            }
            for (int i = 0; i < 40; i++)
            {
                int cx = rng.Next(8, MapW - 8), cy = rng.Next(8, MapH - RiverH - 10);
                int cp = cy * MapW + cx;
                if (road[cp] || dOut[cp] < 12f) continue;
                DrawPebbles(px, cx, cy, rng.Next(2, 4));
            }
            // go tuyet nho (mo tuyet day) rai khap nen cho dep
            for (int i = 0; i < 60; i++)
            {
                int mx = rng.Next(10, MapW - 10), my = rng.Next(10, MapH - RiverH - 12);
                int mp = my * MapW + mx;
                if (road[mp] || dOut[mp] < 16f) continue;
                float mr = rng.Next(4, 9);
                DiskM(px, mx + 1, my - 1, mr + 1f, mr * 0.45f + 1f, foamDk);
                DiskM(px, mx, my, mr, mr * 0.45f, foam);
                DiskM(px, mx - 1, my + 1, mr * 0.6f, mr * 0.25f, Color.white);
            }

            // 5) Vi tri cong / thap da, co (de tranh rai cay len tren)
            var gates = new List<Vector3Int>();
            int[][] gt = IceGates[idx];
            for (int g = 0; g < gt.Length; g++)
            {
                int gx = Mathf.RoundToInt(gt[g][0] * 0.7947f), gy = MapH - Mathf.RoundToInt(gt[g][1] * 1.1579f);
                gates.Add(new Vector3Int(gx, gy, gt[g][2]));
            }

            // 6) Rung thong tuyet + da + bui: vien duoi day, 2 ben, ro rac thua
            var props = new List<Vector3Int>();
            bool Free(int tx, int ty, int tr, float roadClear, bool strict)
            {
                if (tx < 0 || ty < 0 || tx >= MapW || ty >= MapH) return false;
                if (ty > MapH - RiverH - 12) return false;
                int tp = ty * MapW + tx;
                if (road[tp] || dOut[tp] < roadClear) return false;
                int topY = Mathf.Min(MapH - 1, ty + 2 * tr);
                if (road[topY * MapW + tx] || dOut[topY * MapW + tx] < 5f) return false;   // tan cay khong de len duong
                for (int s = 0; s < def.SlotAnchors.Length; s++)
                {
                    float sx = def.SlotAnchors[s][0] * MapW, sy = def.SlotAnchors[s][1] * MapH;
                    if (Mathf.Abs(tx - sx) < 26 + tr && ty < sy + 46 && ty + 2 * tr + 4 > sy - 24) return false;
                }
                for (int d = 0; d < def.DefensePoints.Length; d++)
                {
                    float fx = def.DefensePoints[d][0] * MapW, fy = def.DefensePoints[d][1] * MapH;
                    if (Mathf.Abs(tx - fx) < 28 + tr && ty < fy + 44 && ty + 2 * tr > fy - 12) return false;
                }
                for (int g = 0; g < gates.Count; g++)
                    if (Mathf.Abs(tx - gates[g].x) < 48 && Mathf.Abs(ty - gates[g].y) < 60) return false;
                if (strict)
                    for (int k = 0; k < props.Count; k++)
                        if (Mathf.Abs(props[k].x - tx) < 17 && Mathf.Abs(props[k].y - ty) < 12) return false;
                return true;
            }

            // nui da phu tuyet o day man hinh (phia sau cay thong)
            var peaks = new List<Vector3Int>();
            for (int pk = 0; pk < 6; pk++)
            {
                int tx = 20 + pk * 58 + rng.Next(-12, 13), ty = 4 + rng.Next(0, 10);
                int pw = rng.Next(46, 66), ph = rng.Next(44, 64);
                if (Free(tx, ty, 16, 14f, false) && Free(tx - pw / 2, ty, 4, 6f, false) && Free(tx + pw / 2, ty, 4, 6f, false)) peaks.Add(new Vector3Int(tx, ty, pw * 100 + ph));
            }
            for (int pk = 0; pk < peaks.Count; pk++) DrawSnowPeak(px, peaks[pk].x, peaks[pk].y, peaks[pk].z / 100, peaks[pk].z % 100);

            for (int x = 6; x < MapW; x += 19)
                for (int row = 0; row < 2; row++)
                {
                    int tx = x + rng.Next(-5, 6) + row * 9;
                    int ty = 8 + row * 15 + rng.Next(-3, 4);
                    int tr0 = rng.Next(13, 17);
                    if (Free(tx, ty, tr0, 12f, false)) props.Add(new Vector3Int(tx, ty, tr0));
                }
            for (int y = 50; y < MapH - RiverH - 30; y += 34)
            {
                int lx = 3 + rng.Next(0, 6), rx = MapW - 3 - rng.Next(0, 6);
                int trl = rng.Next(12, 15), trr = rng.Next(12, 15);
                if (Free(lx, y, trl, 12f, false)) props.Add(new Vector3Int(lx, y, trl));
                if (Free(rx, y + 10, trr, 12f, false)) props.Add(new Vector3Int(rx, y + 10, trr));
            }
            int tries = 0, scattered = 0;
            while (scattered < 52 && tries++ < 5000)
            {
                int tx = rng.Next(14, MapW - 14);
                int ty = rng.Next(14, MapH - RiverH - 16);
                int trs = rng.Next(8, 12);
                if (!Free(tx, ty, trs, 15f, true)) continue;
                props.Add(new Vector3Int(tx, ty, trs));
                scattered++;
            }
            props.Sort((a, b) => b.y.CompareTo(a.y));
            for (int i = 0; i < props.Count; i++)
            {
                int tx = props[i].x, ty = props[i].y, r = props[i].z;
                if (r <= 9 && i % 3 == 0)
                    DrawRock45(px, tx, ty, Mathf.Max(5, r - 3), Hex(0xF2FAFE), Hex(0xB6D2E0), Hex(0x7592A6), Hex(0x2F4455));
                else if (r <= 10 && i % 3 == 1)
                    DrawSnowStump(px, tx, ty);
                else if (r <= 11 && i % 7 == 3)
                    DrawSnowLog(px, tx, ty);
                else if (r <= 10 && i % 5 == 2)
                    DrawBareShrub(px, tx, ty);
                else
                    DrawSnowPine(px, tx, ty, r);
            }

            // 7) Cong vom / thap da noi quai xuat hien
            var gsorted = new List<Vector3Int>(gates);
            gsorted.Sort((a, b) => b.y.CompareTo(a.y));
            for (int g = 0; g < gsorted.Count; g++)
            {
                if (gsorted[g].z == 0) DrawStoneArch(px, gsorted[g].x, gsorted[g].y + 54);
                else DrawIceTower(px, gsorted[g].x, gsorted[g].y, g * 3);
            }

            // 8) Vach cham dut net cat NGANG mat duong o dich + co xanh o hai dau (theo DefensePoints)
            float[] last = def.Paths[0][def.Paths[0].Length - 1], prevPt = def.Paths[0][def.Paths[0].Length - 2];
            float fex = last[0] * MapW, fey = last[1] * MapH;
            float fdx = (last[0] - prevPt[0]) * MapW, fdy = (last[1] - prevPt[1]) * MapH;
            float fdl = Mathf.Max(0.001f, Mathf.Sqrt(fdx * fdx + fdy * fdy));
            float fux = -fdy / fdl, fuy = fdx / fdl;
            float lineHalf = MeadowRoadR + 2f;
            for (float t = -lineHalf; t <= lineHalf; t += 4.5f)
            {
                int dx = Mathf.RoundToInt(fex + fux * t), dy = Mathf.RoundToInt(fey + fuy * t);
                PutM(px, dx, dy, Hex(0xB07A2E)); PutM(px, dx + 1, dy, Hex(0xB07A2E));
                PutM(px, dx, dy + 1, Hex(0xD9A441)); PutM(px, dx + 1, dy + 1, Hex(0xD9A441));
            }
            var flagPts = new List<Vector2Int2>();
            for (int d = 0; d < def.DefensePoints.Length; d++)
                flagPts.Add(new Vector2Int2(Mathf.RoundToInt(def.DefensePoints[d][0] * MapW), Mathf.RoundToInt(def.DefensePoints[d][1] * MapH)));
            flagPts.Sort((a, b) => b.y.CompareTo(a.y));
            for (int d = 0; d < flagPts.Count; d++) DrawBlueFlag(px, flagPts[d].x, flagPts[d].y);

            Sprite sp = BuildSprite(MapW, MapH, px);
            Cache[key] = sp;
            return sp;
        }
    }
}
