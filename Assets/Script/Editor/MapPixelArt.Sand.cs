using System;
using System.Collections.Generic;
using MergeBoss.Core;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// 5 MAP SA MAC (map 11..15, khu chien dau doc 360x396): nen cat cam, duong cat KEM co vien sang, song xanh o tren,
    /// xuong rong, nui da cat, xuong thu, lu. Hinh duong cat theo DUNG anh mau (luoi 2px trong MapPixelArt.SandData.cs sinh tu .claudetools/SandTrace).
    /// </summary>
    public static partial class MapPixelArt
    {
        // Cong / thap da (toa do pixel anh mau 460x360): { x, y chan, loai: 0 = cong vom, 1 = thap da }
        static readonly int[][][] SandGates =
        {
            new[] { new[] { 75, 50, 0 }, new[] { 148, 88, 1 } },
            new[] { new[] { 45, 128, 1 } },
            new[] { new[] { 55, 126, 1 }, new[] { 385, 138, 0 } },
            new[] { new[] { 410, 92, 1 }, new[] { 165, 215, 0 } },
            new[] { new[] { 45, 80, 1 } },
        };

        // CONG DICH CHUYEN (hang dong / da nut): { x, y chan, loai: 0 = hang dong, 1 = da nut quay mat sang TRAI, 2 = da nut quay mat sang PHAI } theo anh mau 460x360
        static readonly int[][][] SandPortals =
        {
            new[] { new[] { 425, 118, 1 }, new[] { 425, 288, 1 }, new[] { 258, 290, 2 }, new[] { 210, 135, 0 } },
            new[] { new[] { 247, 74, 1 }, new[] { 390, 226, 0 } },   // map 12: da nut tren (vao) -> hang dong ben phai (ra)
            new[] { new[] { 345, 298, 2 }, new[] { 162, 298, 1 }, new[] { 75, 182, 0 }, new[] { 127, 78, 2 } },   // map 13: theo chieu kim dong ho: da duoi-phai -> da duoi-trai ; hang dong -> da tren-trai
            new[] { new[] { 424, 162, 1 }, new[] { 40, 250, 2 } },   // map 14: da nut ben phai (vao) <-> da nut ben trai (ra)
            new[] { new[] { 165, 76, 1 }, new[] { 297, 272, 0 } },   // map 15: da nut tren (vao) -> hang dong (ra)
        };

        static void PortalGlow(Color32[] px, int x, int y, float rx, float ry)
        {
            DiskM(px, x, y, rx + 2.5f, ry + 2.5f, new Color(0.62f, 0.32f, 0.95f, 0.38f));
            DiskM(px, x, y, rx, ry, new Color(0.22f, 0.08f, 0.32f, 1f));
            DiskM(px, x, y - 1, rx * 0.62f, ry * 0.62f, new Color(0.55f, 0.28f, 0.88f, 0.85f));
            DiskM(px, x, y - 2, rx * 0.30f, ry * 0.30f, new Color(0.95f, 0.78f, 1f, 0.9f));
        }

        static void DrawSandCave(Color32[] px, int cx, int by)
        {
            Color ink = Hex(0x3E2410), lt = Hex(0xE2A55C), md = Hex(0xB87A38), dk = Hex(0x8A5524);
            DiskM(px, cx + 3, by - 2, 26f, 5f, new Color(0.30f, 0.17f, 0.04f, 0.32f));
            for (int dy = 0; dy < 40; dy++)
            {
                float f = dy / 40f;
                int hw = Mathf.RoundToInt(25f * Mathf.Sqrt(Mathf.Max(0f, 1f - f * f * 0.92f)));
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = dx == -hw || dx == hw || dy == 39;
                    Color c = edge ? ink : (dy > 30 ? lt : (dx < -6 ? md : (dx > 8 ? dk : md)));
                    PutM(px, cx + dx, by + dy, c);
                }
            }
            PortalGlow(px, cx, by + 9, 11f, 11f);
        }

        static void DrawPortalRock(Color32[] px, int cx, int by, bool faceLeft)
        {
            DrawSandRock(px, cx, by, 40, 54);
            int sgn = faceLeft ? -1 : 1;
            int fx = cx + sgn * 12;
            PortalGlow(px, fx, by + 18, 5f, 14f);
        }

        static int[] DecodeSandGrid(int idx)
        {
            var st = new int[SandGridW * SandGridH];
            string[] runs = SandGrid[idx].Split(';');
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

        static float SandBilinear(int[] st, float rx, float ry)
        {
            float gx = rx / SandCell - 0.5f, gy = ry / SandCell - 0.5f;
            int x0 = Mathf.FloorToInt(gx), y0 = Mathf.FloorToInt(gy);
            float fx = gx - x0, fy = gy - y0;
            float V(int x, int y)
            {
                x = Mathf.Clamp(x, 0, SandGridW - 1); y = Mathf.Clamp(y, 0, SandGridH - 1);
                return st[y * SandGridW + x] > 0 ? 1f : 0f;
            }
            return Mathf.Lerp(Mathf.Lerp(V(x0, y0), V(x0 + 1, y0), fx), Mathf.Lerp(V(x0, y0 + 1), V(x0 + 1, y0 + 1), fx), fy);
        }

        static Color SandRiverColor(int x, int y, int riverTop)
        {
            int top = MapH - 1 - y;
            int depth = y - riverTop;
            const int bankH = 10;
            if (top < bankH)
            {
                int row = top / 5, off = (row % 2) * 4;
                int cx = (x + off) % 9, cy = top % 5;
                float ex = (cx - 4f) / 4.3f, ey = (cy - 2f) / 2.7f;
                float e = ex * ex + ey * ey;
                int sid = Hash((x + off) / 9, row);
                if (e <= 1f)
                {
                    if (e > 0.70f) return Hex(0x5A3410);
                    if (cx <= 3 && cy <= 1) return (sid % 3 == 0) ? Hex(0xF2B35A) : Hex(0xE09A3E);
                    return (sid % 3 == 0) ? Hex(0xC9792E) : ((sid % 3 == 1) ? Hex(0xB26A26) : Hex(0x9C5A1E));
                }
                return (Hash(x, y) % 9 == 0) ? Hex(0xE8B050) : Hex(0x6E4018);
            }
            if (depth < 2) return Hex(0xF6FDFF);
            if (depth < 4) return Hex(0xB8EEFA);
            int hh = Hash(x / 3, y);
            int band = (y + (int)(Mathf.Sin(x * 0.13f) * 1.8f)) % 7;
            if (hh % 83 == 0) return Hex(0xFFFFFF);
            if (band == 0 && (x / 9 + y) % 3 != 0) return Hex(0x1C95BF);
            if (band == 3 && hh % 4 == 0) return Hex(0x8FE6F8);
            return (y % 2 == 0) ? Hex(0x2CB6E0) : Hex(0x26ABD6);
        }

        static void DrawCactus(Color32[] px, int cx, int by, int h)
        {
            Color ink = Hex(0x14461F), dk = Hex(0x1F7A38), md = Hex(0x34A04C), lt = Hex(0x6CD07A);
            DiskM(px, cx + 2, by - 1, h * 0.35f, 3f, new Color(0.35f, 0.2f, 0.05f, 0.30f));
            int w = Mathf.Max(3, h / 4);
            for (int dy = 0; dy < h; dy++)
                for (int dx = -w; dx <= w; dx++)
                {
                    bool edge = dx == -w || dx == w || dy == h - 1;
                    PutM(px, cx + dx, by + dy, edge ? ink : (dx < -w / 3 ? lt : (dx > w / 3 ? dk : md)));
                }
            int armY = by + h / 2;
            for (int s = -1; s <= 1; s += 2)
            {
                int ax = cx + s * (w + 1);
                for (int dx = 0; dx < w + 3; dx++)
                    for (int dy = 0; dy < 4; dy++)
                        PutM(px, ax + s * dx, armY + dy, (dy == 0 || dy == 3) ? ink : md);
                for (int dy = 0; dy < h / 3; dy++)
                    for (int dx = -2; dx <= 2; dx++)
                    {
                        bool edge = dx == -2 || dx == 2 || dy == h / 3 - 1;
                        PutM(px, ax + s * (w + 2) + dx, armY + 3 + dy, edge ? ink : (dx < 0 ? lt : md));
                    }
            }
        }

        static void DrawSandRock(Color32[] px, int cx, int by, int w, int h)
        {
            Color ink = Hex(0x3E2410), lt = Hex(0xE2A55C), md = Hex(0xB87A38), dk = Hex(0x8A5524), dd = Hex(0x5A3416);
            DiskM(px, cx + 3, by - 2, w * 0.7f, 5f, new Color(0.30f, 0.17f, 0.04f, 0.32f));
            for (int dy = 0; dy < h; dy++)
            {
                float f = dy / (float)h;
                int hw = Mathf.RoundToInt(w * 0.5f * (1f - 0.22f * f) + Mathf.Sin(dy * 0.8f) * 1.2f);
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = dx == -hw || dx == hw || dy == 0 || dy == h - 1;
                    Color c;
                    if (edge) c = ink;
                    else if (dy > h - 5) c = lt;                       // mat tren sang
                    else if (dx < -hw * 0.25f) c = ((dy / 4) % 2 == 0) ? md : lt;
                    else if (dx > hw * 0.35f) c = ((dy / 4) % 2 == 0) ? dd : dk;
                    else c = ((dy / 5) % 2 == 0) ? dk : md;
                    PutM(px, cx + dx, by + dy, c);
                }
            }
        }

        static void DrawBones(Color32[] px, int x, int y)
        {
            Color b = Hex(0xFFF8E6), bd = Hex(0xCDBE9A), ink = Hex(0x5A4A30);
            for (int dx = -5; dx <= 5; dx++) { PutM(px, x + dx, y, b); PutM(px, x + dx, y - 1, bd); }
            DiskM(px, x - 6, y, 2.2f, 2.2f, b); DiskM(px, x + 6, y, 2.2f, 2.2f, b);
            PutM(px, x - 6, y - 1, bd); PutM(px, x + 6, y - 1, bd);
            for (int dx = -4; dx <= 4; dx++) PutM(px, x + dx, y - 2, ink);
            DiskM(px, x + 1, y + 6, 4f, 3.4f, b); PutM(px, x - 1, y + 6, ink); PutM(px, x + 3, y + 6, ink);
        }

        static void DrawSandSign(Color32[] px, int cx, int by)
        {
            Color ink = Hex(0x4A2E14);
            for (int dy = 0; dy < 12; dy++) { PutM(px, cx, by + dy, Hex(0x9A6A34)); PutM(px, cx + 1, by + dy, Hex(0x6B4420)); }
            for (int dy = 0; dy < 9; dy++)
                for (int dx = -5; dx <= 5; dx++)
                {
                    bool edge = dx == -5 || dx == 5 || dy == 0 || dy == 8;
                    PutM(px, cx + dx, by + 10 + dy, edge ? ink : (dy > 5 ? Hex(0xFFFBEC) : Hex(0xF2E6C4)));
                }
            PutM(px, cx - 1, by + 14, Hex(0xD23A2A)); PutM(px, cx, by + 14, Hex(0xD23A2A)); PutM(px, cx + 1, by + 14, Hex(0xD23A2A));
            PutM(px, cx, by + 13, Hex(0xD23A2A)); PutM(px, cx, by + 15, Hex(0xD23A2A));
        }

        public static Sprite GenerateSandMap(int mapId)
        {
            string key = "sand_map_" + mapId;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            int idx = Mathf.Clamp(mapId - 11, 0, SandGrid.Length - 1);
            MapDef def = GameBalance.GetMapDef(mapId);
            var px = new Color32[MapW * MapH];
            var rng = new System.Random(20271211 + mapId * 811);

            Color gA = Hex(0xD7A532), gB = Hex(0xE0B03C), gC = Hex(0xCF9A28), gD = Hex(0xEABA4C), gEdgeDk = Hex(0xBE8420);
            Color roadC = Hex(0xFFEDA2), roadL = Hex(0xFFF4C4), roadSp = Hex(0xF4DE8C), roadEdge = Hex(0xF2CB74), roadEdgeDk = Hex(0xE2AC52);
            Color rimA = Hex(0xF3D472), rimB = Hex(0xECC561), rimC = Hex(0xE5B650), outline = Hex(0xC9902E);

            // 1) Mat na duong tu luoi anh mau (noi suy mem)
            int[] st = DecodeSandGrid(idx);
            var road = new bool[MapW * MapH];
            var roadF = new float[MapW * MapH];
            for (int y = 0; y < MapH; y++)
                for (int x = 0; x < MapW; x++)
                {
                    float rx = x * 460f / MapW, ry = (MapH - 1 - y) * 360f / MapH;
                    roadF[y * MapW + x] = SandBilinear(st, rx, ry);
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
                    if (y >= riverTop) { px[p] = SandRiverColor(x, y, riverTop); continue; }
                    Color c;
                    if (road[p])
                    {
                        float di = dIn[p];
                        c = (di > 9f && hh % 9 != 0) ? roadL : roadC;
                        if (hh % 37 == 0) c = roadSp;
                        if (di <= 1.8f) c = roadEdgeDk;
                        else if (di <= 4f) c = roadEdge;
                    }
                    else
                    {
                        float n = Mathf.Sin(x * 0.07f) * Mathf.Cos(y * 0.06f) + Mathf.Sin((x + y) * 0.045f) * 0.5f;
                        c = n > 0.6f ? gD : (n > 0.0f ? gB : (n > -0.5f ? gA : gC));
                        if (hh % 41 == 0) c = gD; else if (hh % 61 == 0) c = gEdgeDk;
                        if (Mathf.Sin(y * 0.55f + Mathf.Sin(x * 0.04f) * 3f) > 0.93f) c = Color.Lerp(c, gD, 0.5f);   // vet cat
                        float d = dOut[p];
                        if (d <= 1.8f) c = outline;
                        else if (d <= 5f) c = ((hh + x) % 3 == 0) ? rimB : rimA;
                        else if (d <= 8f) c = Color.Lerp(c, rimC, ((hh & 1) == 0) ? 0.55f : 0.3f);
                    }
                    px[p] = c;
                }

            // 3) Bai cat kem + bang chi dan duoi moi o
            for (int s = 0; s < def.SlotAnchors.Length; s++)
            {
                int sx = Mathf.RoundToInt(def.SlotAnchors[s][0] * MapW);
                int sy = Mathf.RoundToInt(def.SlotAnchors[s][1] * MapH) - 2;
                DrawSlotMound(px, sx, sy, outline, rimB, Hex(0xFAE6A6), Hex(0xFFF4CC));
            }

            // 4) Cat chi, soi nho, bui kho (tranh duong)
            for (int i = 0; i < 380; i++)
            {
                int gx = rng.Next(4, MapW - 4), gy = rng.Next(4, MapH - RiverH - 8);
                int gp = gy * MapW + gx;
                if (road[gp] || dOut[gp] < 9f) continue;
                Color tc = (i % 3 == 0) ? gEdgeDk : gD;
                PutM(px, gx, gy, tc); PutM(px, gx + 1, gy, tc);
            }
            for (int i = 0; i < 90; i++)   // gon cat
            {
                int rx0 = rng.Next(6, MapW - 30), ry0 = rng.Next(6, MapH - RiverH - 14);
                int rp = ry0 * MapW + rx0;
                if (road[rp] || dOut[rp] < 10f) continue;
                DrawSandRipples(px, rx0, ry0, rng.Next(8, 16), (i % 2 == 0) ? gEdgeDk : gD);
            }
            for (int i = 0; i < 46; i++)
            {
                int cx = rng.Next(8, MapW - 8), cy = rng.Next(8, MapH - RiverH - 10);
                int cp = cy * MapW + cx;
                if (road[cp] || dOut[cp] < 12f) continue;
                DrawPebbles(px, cx, cy, rng.Next(2, 4));
            }

            // 5) Cong / thap da
            var gates = new List<Vector3Int>();
            int[][] gt = SandGates[idx];
            for (int g = 0; g < gt.Length; g++)
            {
                int gx = Mathf.RoundToInt(gt[g][0] * MapW / 460f), gy = MapH - Mathf.RoundToInt(gt[g][1] * MapH / 360f);
                gates.Add(new Vector3Int(gx, gy, gt[g][2]));
            }

            // 5b) Cong dich chuyen (hang dong / da nut): ve truoc cac vat trang tri de khong bi de len
            var portals = new List<Vector3Int>();
            int[][] pt = SandPortals[idx];
            for (int g = 0; g < pt.Length; g++)
                portals.Add(new Vector3Int(Mathf.RoundToInt(pt[g][0] * MapW / 460f), MapH - Mathf.RoundToInt(pt[g][1] * MapH / 360f), pt[g][2]));

            // 6) Xuong rong, nui da cat, xuong thu rai thua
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
                for (int g = 0; g < gates.Count; g++)
                    if (Mathf.Abs(tx - gates[g].x) < 48 && Mathf.Abs(ty - gates[g].y) < 60) return false;
                for (int g = 0; g < portals.Count; g++)
                    if (Mathf.Abs(tx - portals[g].x) < 44 + tr && Mathf.Abs(ty - portals[g].y) < 66) return false;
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
            while (scattered < 46 && tries++ < 6000)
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
                int kind = (i * 5 + r) % 11;
                if (kind == 0 || kind == 8) DrawSandRock(px, tx, ty, r + 12, r + 14);
                else if (kind == 1) DrawBones(px, tx, ty);
                else if (kind == 2 || kind == 9) DrawCactus(px, tx, ty, r + 6);
                else if (kind == 4) DrawPalm(px, tx, ty, r + 18);
                else if (kind == 5) DrawDryBush(px, tx, ty);
                else if (kind == 6) DrawBrokenColumn(px, tx, ty, r + 8, Hex(0xF6E4B8), Hex(0xD2B47C), Hex(0x9A7A48), Hex(0x4A2E12));
                else if (kind == 7) DrawCowSkull(px, tx, ty);
                else if (kind == 10) { if (i % 3 == 0) DrawTent(px, tx, ty); else DrawCrate(px, tx, ty, true); }
                else DrawRock45(px, tx, ty, Mathf.Max(5, r - 3), Hex(0xF6D9A0), Hex(0xC8985A), Hex(0x8A5D2A), Hex(0x4A2E12));
            }

            var psorted = new List<Vector3Int>(portals);
            psorted.Sort((a, b) => b.y.CompareTo(a.y));
            for (int g = 0; g < psorted.Count; g++)
            {
                if (psorted[g].z == 0) DrawSandCave(px, psorted[g].x, psorted[g].y);
                else DrawPortalRock(px, psorted[g].x, psorted[g].y, psorted[g].z == 1);
            }

            // 7) Cong vom / thap da noi quai xuat hien
            var gsorted = new List<Vector3Int>(gates);
            gsorted.Sort((a, b) => b.y.CompareTo(a.y));
            for (int g = 0; g < gsorted.Count; g++)
            {
                if (gsorted[g].z == 0) DrawStoneArch(px, gsorted[g].x, gsorted[g].y + 54);
                else DrawIceTower(px, gsorted[g].x, gsorted[g].y, g * 3);
            }

            // 8) Vach cham dut + co xanh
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
