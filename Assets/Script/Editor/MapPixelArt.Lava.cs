using System;
using System.Collections.Generic;
using MergeBoss.Core;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// 5 MAP NUI LUA (map 16..20, khu chien dau doc 360x396): nen da xam toi, duong da lat xam sang co vien, dung nham o tren,
    /// cay chet, da nui lua, khe nut phat sang. Hinh duong theo DUNG anh mau (luoi 2px trong MapPixelArt.LavaData.cs sinh tu .claudetools/LavaTrace).
    /// </summary>
    public static partial class MapPixelArt
    {
        // Cong / thap da (toa do pixel anh mau 453x342): { x, y chan, loai: 0 = cong vom, 1 = thap da }
        static readonly int[][][] LavaGates =
        {
            new[] { new[] { 375, 38, 0 }, new[] { 45, 205, 1 } },
            new[] { new[] { 70, 36, 0 }, new[] { 47, 250, 1 } },
            new[] { new[] { 46, 78, 1 } },
            new[] { new[] { 384, 38, 0 }, new[] { 384, 210, 0 } },
            new[] { new[] { 70, 38, 0 }, new[] { 384, 38, 0 } },
        };

        // Co trang tri them (khong phai diem phong thu) theo anh mau 453x342
        static readonly int[][][] LavaDecoFlags =
        {
            new int[0][],
            new int[0][],
            new int[0][],
            new int[0][],
            new int[0][],
        };

        static int[] DecodeLavaGrid(int idx)
        {
            var st = new int[LavaGridW * LavaGridH];
            string[] runs = LavaGrid[idx].Split(';');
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

        static float LavaBilinear(int[] st, float rx, float ry)
        {
            float gx = rx / LavaCell - 0.5f, gy = ry / LavaCell - 0.5f;
            int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
            float fx = gx - x0, fy = gy - y0;
            float V(int x, int y)
            {
                x = Mathf.Clamp(x, 0, LavaGridW - 1); y = Mathf.Clamp(y, 0, LavaGridH - 1);
                return st[y * LavaGridW + x] > 0 ? 1f : 0f;
            }
            return Mathf.Lerp(Mathf.Lerp(V(x0, y0), V(x0 + 1, y0), fx), Mathf.Lerp(V(x0, y0 + 1), V(x0 + 1, y0 + 1), fx), fy);
        }

        // Dong nham o tren: be da toi o dang cuoi, nham cam co vet sang va bot do
        static Color LavaRiverColor(int x, int y, int riverTop)
        {
            int depth = y - riverTop;
            int hh = Hash(x / 2, y);
            if (depth < 3) return Hex(0x3A2A28);
            if (depth < 5) return (hh % 3 == 0) ? Hex(0x6A3A22) : Hex(0x4C2E24);
            if (depth < 7) return Hex(0xB8431A);
            float w = Mathf.Sin(x * 0.21f + y * 0.35f) + Mathf.Sin(x * 0.07f - y * 0.2f);
            if (hh % 53 == 0) return Hex(0xFFE08A);
            if (w > 1.2f) return Hex(0xFF9A2A);
            if (w > 0.4f) return Hex(0xF2641E);
            if (w > -0.6f) return Hex(0xD9441A);
            return Hex(0xA92E16);
        }

        static void DrawDeadTree(Color32[] px, int cx, int by, int h)
        {
            Color ink = Hex(0x1A1416), dk = Hex(0x2E2528), md = Hex(0x4A3C3E), lt = Hex(0x6A5A58);
            DiskM(px, cx + 2, by - 1, h * 0.28f, 3f, new Color(0f, 0f, 0f, 0.28f));
            int w = Mathf.Max(2, h / 9);
            for (int dy = 0; dy < h; dy++)
            {
                int hw = Mathf.Max(1, Mathf.RoundToInt(w * (1f - dy / (float)h * 0.6f)));
                for (int dx = -hw; dx <= hw; dx++)
                    PutM(px, cx + dx + (dy > h / 2 ? 1 : 0), by + dy, (dx == -hw || dx == hw) ? ink : (dx < 0 ? lt : md));
            }
            // canh queo
            for (int s = -1; s <= 1; s += 2)
            {
                int bx = cx, bY = by + h / 2;
                for (int k = 0; k < h / 2; k++)
                {
                    bx += s * (k % 3 == 0 ? 0 : 1);
                    bY += (k % 2 == 0) ? 1 : 0;
                    PutM(px, bx, bY, dk); PutM(px, bx + s, bY, ink);
                    if (k == h / 5) { for (int q = 0; q < h / 6; q++) PutM(px, bx + s * q, bY + q, dk); }
                }
            }
            for (int dy = 0; dy < h / 3; dy++) PutM(px, cx + (dy % 2), by + h + dy, dk);
        }

        static void DrawLavaRock(Color32[] px, int cx, int by, int w, int h)
        {
            Color ink = Hex(0x1C1618), lt = Hex(0x6E6866), md = Hex(0x4E4848), dk = Hex(0x363030);
            DiskM(px, cx + 3, by - 2, w * 0.7f, 5f, new Color(0f, 0f, 0f, 0.30f));
            for (int dy = 0; dy < h; dy++)
            {
                float f = dy / (float)h;
                int hw = Mathf.RoundToInt(w * 0.5f * (1f - 0.28f * f) + Mathf.Sin(dy * 0.8f) * 1.2f);
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = dx == -hw || dx == hw || dy == 0 || dy == h - 1;
                    Color c;
                    if (edge) c = ink;
                    else if (dy > h - 5) c = lt;
                    else if (dx < -hw * 0.25f) c = ((dy / 4) % 2 == 0) ? md : lt;
                    else if (dx > hw * 0.35f) c = dk;
                    else c = ((dy / 5) % 2 == 0) ? dk : md;
                    // khe nham sang
                    if (!edge && (dx + dy * 2) % 17 == 0 && dy > 4 && dy < h - 6) c = Hex(0xF2641E);
                    PutM(px, cx + dx, by + dy, c);
                }
            }
        }

        static void DrawLavaCrack(Color32[] px, int x, int y, System.Random rng)
        {
            int len = rng.Next(6, 14), cx = x, cy = y;
            for (int i = 0; i < len; i++)
            {
                PutM(px, cx, cy, Hex(0xF2641E)); PutM(px, cx + 1, cy, Hex(0xFF9A2A));
                PutM(px, cx, cy - 1, Hex(0x7A2410));
                cx += rng.Next(0, 3) - 1 + 1; cy += rng.Next(0, 3) - 1;
            }
        }

        public static Sprite GenerateLavaMap(int mapId)
        {
            string key = "lava_map_" + mapId;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            int idx = Mathf.Clamp(mapId - 16, 0, LavaGrid.Length - 1);
            MapDef def = GameBalance.GetMapDef(mapId);
            var px = new Color32[MapW * MapH];
            var rng = new System.Random(20281218 + mapId * 977);

            Color gA = Hex(0x5A5658), gB = Hex(0x625E60), gC = Hex(0x4E4A4C), gD = Hex(0x6C6869), gEdgeDk = Hex(0x3C383A);
            Color roadC = Hex(0x9A968E), roadL = Hex(0xA6A29A), roadSp = Hex(0x8A867F), roadEdge = Hex(0x7C7873), roadEdgeDk = Hex(0x544F4E);
            Color rimA = Hex(0x716D6E), rimB = Hex(0x68646A), rimC = Hex(0x5E5A5C), outline = Hex(0x2E2A2C);

            // 1) Mat na duong tu luoi anh mau
            int[] st = DecodeLavaGrid(idx);
            var road = new bool[MapW * MapH];
            var roadF = new float[MapW * MapH];
            for (int y = 0; y < MapH; y++)
                for (int x = 0; x < MapW; x++)
                {
                    float rx = x * 453f / MapW, ry = (MapH - 1 - y) * 342f / MapH;
                    roadF[y * MapW + x] = LavaBilinear(st, rx, ry);
                }
            roadF = BoxBlur(BoxBlur(roadF, 3), 3);
            for (int i = 0; i < road.Length; i++) road[i] = roadF[i] > 0.5f;
            int riverBase = MapH - RiverH;
            for (int y = riverBase - 2; y < MapH; y++) for (int x = 0; x < MapW; x++) road[y * MapW + x] = false;
            var inv = new bool[MapW * MapH];
            for (int i = 0; i < inv.Length; i++) inv[i] = !road[i];
            float[] dOut = Chamfer(road);
            float[] dIn = Chamfer(inv);

            // 2) Mau nen
            for (int y = 0; y < MapH; y++)
                for (int x = 0; x < MapW; x++)
                {
                    int p = y * MapW + x;
                    int hh = Hash(x, y);
                    int riverTop = MapH - RiverH + (int)(Mathf.Sin(x * 0.09f) * 2f);
                    if (y >= riverTop) { px[p] = LavaRiverColor(x, y, riverTop); continue; }
                    Color c;
                    if (road[p])
                    {
                        float di = dIn[p];
                        // da lat luc giac gian luoc
                        int row = y / 9, off = (row % 2) * 7;
                        bool seam = ((x + off) % 14 == 0) || (y % 9 == 0);
                        c = (di > 9f && hh % 9 != 0) ? roadL : roadC;
                        if (seam && di > 4f) c = roadSp;
                        if (hh % 37 == 0) c = roadSp;
                        if (di <= 1.8f) c = roadEdgeDk;
                        else if (di <= 4f) c = roadEdge;
                    }
                    else
                    {
                        float n = Mathf.Sin(x * 0.07f) * Mathf.Cos(y * 0.06f) + Mathf.Sin((x + y) * 0.045f) * 0.5f;
                        c = n > 0.6f ? gD : (n > 0.0f ? gB : (n > -0.5f ? gA : gC));
                        if (hh % 41 == 0) c = gD; else if (hh % 61 == 0) c = gEdgeDk;
                        int hr = y / 10, ho = (hr % 2) * 8;
                        if (((x + ho) % 16 == 0 || y % 10 == 0) && hh % 3 != 0) c = Color.Lerp(c, gEdgeDk, 0.35f);   // nen da lat toi
                        float d = dOut[p];
                        if (d <= 1.8f) c = outline;
                        else if (d <= 5f) c = ((hh + x) % 3 == 0) ? rimB : rimA;
                        else if (d <= 8f) c = Color.Lerp(c, rimC, ((hh & 1) == 0) ? 0.55f : 0.3f);
                    }
                    px[p] = c;
                }

            // be tro nham sat dong nham (tren cung cua nen)
            for (int x = 0; x < MapW; x++)
            {
                int riverTop = MapH - RiverH + (int)(Mathf.Sin(x * 0.09f) * 2f);
                for (int k = 1; k <= 3; k++)
                {
                    int yy = riverTop - k;
                    if (yy < 0 || yy >= MapH) continue;
                    if (!road[yy * MapW + x]) px[yy * MapW + x] = (k == 1) ? Hex(0x2A2224) : Hex(0x403638);
                }
            }

            // 3) Bai tro + bang chi dan duoi moi o
            for (int s = 0; s < def.SlotAnchors.Length; s++)
            {
                int sx = Mathf.RoundToInt(def.SlotAnchors[s][0] * MapW);
                int sy = Mathf.RoundToInt(def.SlotAnchors[s][1] * MapH) - 2;
                DrawSlotMound(px, sx, sy, outline, Hex(0xA29C92), Hex(0xCFC6B4), Hex(0xE8DFC8));
            }

            // 4) Vet nham, soi, bui cay (tranh duong)
            for (int i = 0; i < 300; i++)
            {
                int gx = rng.Next(4, MapW - 4), gy = rng.Next(4, MapH - RiverH - 8);
                int gp = gy * MapW + gx;
                if (road[gp] || dOut[gp] < 9f) continue;
                Color tc = (i % 3 == 0) ? gEdgeDk : gD;
                PutM(px, gx, gy, tc); PutM(px, gx + 1, gy, tc);
            }
            for (int i = 0; i < 40; i++)
            {
                int cx = rng.Next(8, MapW - 8), cy = rng.Next(8, MapH - RiverH - 10);
                int cp = cy * MapW + cx;
                if (road[cp] || dOut[cp] < 12f) continue;
                DrawPebbles(px, cx, cy, rng.Next(2, 4));
            }
            int pools = 0;
            for (int i = 0; i < 400 && pools < 5; i++)   // ho nham nho
            {
                int cx = rng.Next(20, MapW - 20), cy = rng.Next(20, MapH - RiverH - 30);
                int cp = cy * MapW + cx;
                if (road[cp] || dOut[cp] < 22f) continue;
                bool nearSlot = false;
                for (int s = 0; s < def.SlotAnchors.Length; s++)
                    if (Mathf.Abs(cx - def.SlotAnchors[s][0] * MapW) < 44 && Mathf.Abs(cy - def.SlotAnchors[s][1] * MapH) < 36) nearSlot = true;
                for (int d = 0; d < def.DefensePoints.Length; d++)
                    if (Mathf.Abs(cx - def.DefensePoints[d][0] * MapW) < 40 && Mathf.Abs(cy - def.DefensePoints[d][1] * MapH) < 50) nearSlot = true;
                if (nearSlot) continue;
                DrawLavaPool(px, cx, cy, rng.Next(9, 15), rng.Next(5, 8));
                pools++;
            }
            for (int i = 0; i < 40; i++)   // tan lua
            {
                int cx = rng.Next(8, MapW - 8), cy = rng.Next(8, MapH - RiverH - 14);
                int cp = cy * MapW + cx;
                if (road[cp] || dOut[cp] < 10f) continue;
                DrawEmbers(px, cx, cy, rng);
            }
            for (int i = 0; i < 16; i++)
            {
                int cx = rng.Next(8, MapW - 14), cy = rng.Next(8, MapH - RiverH - 14);
                int cp = cy * MapW + cx;
                if (road[cp] || dOut[cp] < 14f) continue;
                DrawLavaCrack(px, cx, cy, rng);
            }

            // 5) Cong / thap da
            var gates = new List<Vector3Int>();
            int[][] gt = LavaGates[idx];
            for (int g = 0; g < gt.Length; g++)
            {
                int gx = Mathf.RoundToInt(gt[g][0] * MapW / 453f), gy = MapH - Mathf.RoundToInt(gt[g][1] * MapH / 342f);
                gates.Add(new Vector3Int(gx, gy, gt[g][2]));
            }
            var deco = new List<Vector2Int2>();
            int[][] df = LavaDecoFlags[idx];
            for (int g = 0; g < df.Length; g++)
                deco.Add(new Vector2Int2(Mathf.RoundToInt(df[g][0] * MapW / 453f), MapH - Mathf.RoundToInt(df[g][1] * MapH / 342f)));

            // 6) Cay chet, da nui lua rai thua
            var props = new List<Vector3Int>();
            bool Free(int tx, int ty, int tr, float roadClear, bool strict)
            {
                if (tx < 0 || ty < 0 || tx >= MapW || ty >= MapH) return false;
                if (ty > MapH - RiverH - 12) return false;
                int tp = ty * MapW + tx;
                if (road[tp] || dOut[tp] < roadClear) return false;
                int topY = Mathf.Min(MapH - 1, ty + 2 * tr);
                if (road[topY * MapW + tx] || dOut[topY * MapW + tx] < 5f) return false;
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
                for (int g = 0; g < deco.Count; g++)
                    if (Mathf.Abs(tx - deco[g].x) < 28 + tr && ty < deco[g].y + 44 && ty + 2 * tr > deco[g].y - 12) return false;
                for (int g = 0; g < gates.Count; g++)
                    if (Mathf.Abs(tx - gates[g].x) < 48 && Mathf.Abs(ty - gates[g].y) < 60) return false;
                if (strict)
                    for (int k = 0; k < props.Count; k++)
                        if (Mathf.Abs(props[k].x - tx) < 17 && Mathf.Abs(props[k].y - ty) < 12) return false;
                return true;
            }
            for (int x = 8; x < MapW; x += 34)
            {
                int tx = x + rng.Next(-8, 9), ty = 8 + rng.Next(0, 14);
                int tr0 = rng.Next(10, 16);
                if (Free(tx, ty, tr0, 12f, false)) props.Add(new Vector3Int(tx, ty, tr0));
            }
            for (int y = 50; y < MapH - RiverH - 30; y += 46)
            {
                int lx = 5 + rng.Next(0, 8), rx = MapW - 6 - rng.Next(0, 8);
                if (Free(lx, y, 10, 12f, false)) props.Add(new Vector3Int(lx, y, 10));
                if (Free(rx, y + 12, 10, 12f, false)) props.Add(new Vector3Int(rx, y + 12, 10));
            }
            int tries = 0, scattered = 0;
            while (scattered < 42 && tries++ < 6000)
            {
                int tx = rng.Next(14, MapW - 14);
                int ty = rng.Next(14, MapH - RiverH - 16);
                int trs = rng.Next(7, 13);
                if (!Free(tx, ty, trs, 14f, true)) continue;
                props.Add(new Vector3Int(tx, ty, trs));
                scattered++;
            }
            props.Sort((a, b) => b.y.CompareTo(a.y));
            for (int i = 0; i < props.Count; i++)
            {
                int tx = props[i].x, ty = props[i].y, r = props[i].z;
                int kind = (i * 5 + r) % 10;
                if (kind == 0 || kind == 7) DrawLavaRock(px, tx, ty, r + 10, r + 10);
                else if (kind == 1 || kind == 8) DrawDeadTree(px, tx, ty, r + 14);
                else if (kind == 3) DrawObsidian(px, tx, ty, r + 8);
                else if (kind == 4) DrawBrazier(px, tx, ty);
                else if (kind == 5) DrawBonePile(px, tx, ty);
                else if (kind == 6) DrawBrokenColumn(px, tx, ty, r + 8, Hex(0x8E8886), Hex(0x625C5C), Hex(0x3E3838), Hex(0x1C1618));
                else if (kind == 9) DrawCrate(px, tx, ty, false);
                else DrawRock45(px, tx, ty, Mathf.Max(5, r - 3), Hex(0x8A8484), Hex(0x5A5456), Hex(0x3A3436), Hex(0x1C1618));
            }

            // 7) Cong vom / thap da noi quai xuat hien
            var gsorted = new List<Vector3Int>(gates);
            gsorted.Sort((a, b) => b.y.CompareTo(a.y));
            for (int g = 0; g < gsorted.Count; g++)
            {
                if (gsorted[g].z == 0) DrawStoneArch(px, gsorted[g].x, gsorted[g].y + 54);
                else DrawIceTower(px, gsorted[g].x, gsorted[g].y, g * 3);
            }

            // 8) Vach cham dut o cuoi moi duong + co xanh
            for (int pi = 0; pi < def.Paths.Length; pi++)
            {
                float[][] pth = def.Paths[pi];
                float[] last = pth[pth.Length - 1], prevPt = pth[pth.Length - 2];
                if (pi > 0)
                {
                    float[] l0 = def.Paths[0][def.Paths[0].Length - 1];
                    if (Mathf.Abs(l0[0] - last[0]) < 0.02f && Mathf.Abs(l0[1] - last[1]) < 0.02f) continue;   // cung dich
                }
                float fex = last[0] * MapW, fey = last[1] * MapH;
                float fdx = (last[0] - prevPt[0]) * MapW, fdy = (last[1] - prevPt[1]) * MapH;
                float fdl = Mathf.Max(0.001f, Mathf.Sqrt(fdx * fdx + fdy * fdy));
                float fux = -fdy / fdl, fuy = fdx / fdl;
                float lineHalf = MeadowRoadR + 2f;
                for (float t = -lineHalf; t <= lineHalf; t += 4.5f)
                {
                    int dx = Mathf.RoundToInt(fex + fux * t), dy = Mathf.RoundToInt(fey + fuy * t);
                    PutM(px, dx, dy, Hex(0x2E2A2C)); PutM(px, dx + 1, dy, Hex(0x2E2A2C));
                    PutM(px, dx, dy + 1, Hex(0xD9D2C2)); PutM(px, dx + 1, dy + 1, Hex(0xD9D2C2));
                }
            }
            var flagPts = new List<Vector2Int2>();
            for (int d = 0; d < def.DefensePoints.Length; d++)
                flagPts.Add(new Vector2Int2(Mathf.RoundToInt(def.DefensePoints[d][0] * MapW), Mathf.RoundToInt(def.DefensePoints[d][1] * MapH)));
            flagPts.AddRange(deco);
            flagPts.Sort((a, b) => b.y.CompareTo(a.y));
            for (int d = 0; d < flagPts.Count; d++) DrawBlueFlag(px, flagPts[d].x, flagPts[d].y);

            Sprite sp = BuildSprite(MapW, MapH, px);
            Cache[key] = sp;
            return sp;
        }
    }
}
