using System;
using System.Collections.Generic;
using MergeBoss.Core;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Khu chien dau MAN DOC (360x396 px, hien thi x3 = 1080x1188), phong cach "dong co xanh" nhu anh mau:
    /// co 3 sac, duong cat vang vien dam, song o mep tren, cong da (noi quai xuat hien), 2 co xanh nuoc bien (diem thu thanh).
    /// Tam thoi ca 5 map dung chung moi truong dong co xanh - chi khac bo cuc duong di (xem GameBalance.Maps).
    /// </summary>
    public static partial class MapPixelArt
    {
        const int RiverH = 32;
        const float MeadowRoadR = 19.5f;

        public static Sprite GenerateMap(int mapId)
        {
            mapId = Mathf.Clamp(mapId, 1, GameBalance.TotalMaps);
            if (mapId >= 16) return GenerateLavaMap(mapId);   // map 16..20: chu de NUI LUA (MapPixelArt.Lava.cs)
            if (mapId >= 11) return GenerateSandMap(mapId);   // map 11..15: chu de SA MAC (MapPixelArt.Sand.cs)
            if (mapId >= 6) return GenerateIceMap(mapId);   // map 6..10: chu de BANG (MapPixelArt.Ice.cs)
            string key = "meadow_map_" + mapId;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            MapDef def = GameBalance.GetMapDef(mapId);
            var px = new Color32[MapW * MapH];
            var rng = new System.Random(20261218 + mapId * 977);

            Color ink = Hex(0x20401C);
            Color gHi = Hex(0x9EDB4C), gLt = Hex(0x88CD3F), gMid = Hex(0x74BA35), gDk = Hex(0x61A52C);
            Color fringeDk = Hex(0x4A9628), fringeMid = Hex(0x5FAA2F);
            Color roadLt = Hex(0xFBEDAA), roadMid = Hex(0xF4DA7A), roadEdge = Hex(0xE4B84D), roadDk = Hex(0xC9923A);

            // 1) Duong cong Catmull-Rom (cung du lieu voi quai di) doi sang pixel
            var segs = new List<Vector4>();
            for (int p = 0; p < def.Paths.Length; p++)
            {
                float[] sx, sy;
                GameBalance.SampleSmoothPath(def.Paths[p], 16, out sx, out sy);
                for (int k = 0; k < sx.Length - 1; k++)
                    segs.Add(new Vector4(sx[k] * MapW, sy[k] * MapH, sx[k + 1] * MapW, sy[k + 1] * MapH));
                // Chi de VE: keo dai duong lui ve phia sau diem dau (de duong cham sat cong da)
                float bx0 = (sx[0] - sx[5]) * MapW, by0 = (sy[0] - sy[5]) * MapH;
                float bl = Mathf.Max(0.001f, Mathf.Sqrt(bx0 * bx0 + by0 * by0));
                segs.Add(new Vector4(sx[0] * MapW, sy[0] * MapH, sx[0] * MapW + bx0 / bl * 16f, sy[0] * MapH + by0 / bl * 16f));
                // Chi de VE: keo dai duong them ra khoi diem cuoi (qua co) toi mep man hinh nhu anh mau
                int n = sx.Length;
                float ex = (sx[n - 1] - sx[n - 6]) * MapW, ey = (sy[n - 1] - sy[n - 6]) * MapH;
                float el = Mathf.Max(0.001f, Mathf.Sqrt(ex * ex + ey * ey));
                segs.Add(new Vector4(sx[n - 1] * MapW, sy[n - 1] * MapH, sx[n - 1] * MapW + ex / el * 90f, sy[n - 1] * MapH + ey / el * 90f));
            }

            float DistToRoad(float x, float y)
            {
                float best = 9999f;
                for (int i = 0; i < segs.Count; i++)
                {
                    Vector4 s = segs[i];
                    float vx = s.z - s.x, vy = s.w - s.y;
                    float wx = x - s.x, wy = y - s.y;
                    float len2 = vx * vx + vy * vy;
                    float t = len2 > 0.001f ? Mathf.Clamp01((wx * vx + wy * vy) / len2) : 0f;
                    float qx = s.x + vx * t, qy = s.y + vy * t;
                    float d = Mathf.Sqrt((x - qx) * (x - qx) + (y - qy) * (y - qy));
                    if (d < best) best = d;
                }
                return best;
            }

            // 2) Nen co 4 tang + duong cat + vien co dam + song o mep tren
            for (int y = 0; y < MapH; y++)
            {
                for (int x = 0; x < MapW; x++)
                {
                    float n = Mathf.Sin(x * 0.065f) * Mathf.Cos(y * 0.058f) + Mathf.Sin((x + y) * 0.04f) * 0.5f
                            + Mathf.Cos(x * 0.19f - y * 0.13f) * 0.18f;
                    Color gCol = n > 0.62f ? gHi : (n > 0.05f ? gLt : (n > -0.5f ? gMid : gDk));
                    int hh = Hash(x, y);
                    if (hh % 41 == 0) gCol = gHi;
                    else if (hh % 53 == 0) gCol = gDk;

                    float d = DistToRoad(x, y);
                    float wob = Mathf.Sin(x * 0.31f + y * 0.17f) * 1.1f + Mathf.Cos(y * 0.27f - x * 0.11f) * 0.9f;
                    float lim = MeadowRoadR + wob;

                    Color c = gCol;
                    int riverTop = MapH - RiverH + (int)(Mathf.Sin(x * 0.09f) * 2f);
                    bool inRiver = y >= riverTop;
                    if (inRiver)
                    {
                        c = RiverColor(x, y, riverTop);
                    }
                    else if (y >= riverTop - 4)
                    {
                        // bo co sat song: vien xanh dam + dai xanh chanh co la
                        c = (y >= riverTop - 1) ? Hex(0x2F6B1E) : ((y >= riverTop - 3) ? ((hh % 3 == 0) ? Hex(0xA9E03E) : Hex(0x86CC3E)) : fringeMid);
                    }

                    if (d <= lim)
                    {
                        if (d > lim - 2.6f) c = roadEdge;
                        else if (d > lim - 4.2f) c = Color.Lerp(roadEdge, roadMid, 0.5f);
                        else
                        {
                            c = roadMid;
                            if (d < lim * 0.5f && (hh % 5 != 0)) c = roadLt;
                            if (hh % 29 == 0) c = roadEdge;
                            if (hh % 47 == 0) c = roadDk;
                        }
                    }
                    else if (!inRiver && d <= lim + 3.4f)
                    {
                        c = (hh % 7 == 0) ? Hex(0xA2CE38) : Hex(0xB9DD4C);   // dai xanh chanh sat mep duong (nhu anh mau)
                    }
                    else if (!inRiver && d <= lim + 5.8f)
                    {
                        // vien co dam rang cua
                        c = ((hh + x) % 3 == 0) ? gMid : ((hh % 2 == 0) ? fringeDk : fringeMid);
                    }
                    px[y * MapW + x] = c;
                }
            }

            // 3) Bai dat dat thap (mo dat vang nau) duoi moi o
            for (int s = 0; s < def.SlotAnchors.Length; s++)
            {
                int sx = Mathf.RoundToInt(def.SlotAnchors[s][0] * MapW);
                int sy = Mathf.RoundToInt(def.SlotAnchors[s][1] * MapH) - 2;
                DrawSlotMound(px, sx, sy, fringeDk, Hex(0xB98A3A), Hex(0xE6C45E), Hex(0xF3DC8A));
            }

            // 3a) Cum co nho (cai 'v' sang) rai khap nen
            for (int i = 0; i < 420; i++)
            {
                int tx = rng.Next(4, MapW - 4), ty = rng.Next(4, MapH - RiverH - 8);
                if (DistToRoad(tx, ty) < MeadowRoadR + 7f) continue;
                Color tc = (i % 4 == 0) ? Hex(0xC2EE66) : Hex(0xA9DD52);
                PutM(px, tx, ty, tc); PutM(px, tx - 1, ty + 1, tc); PutM(px, tx + 1, ty + 1, tc); PutM(px, tx, ty + 2, tc);
            }

            // 3b) Do trang tri dac trung tung anh mau (toa do theo anh mau 453x342 -> pixel map); chong cay moc de len
            var decorKeep = new List<Vector4>();
            Color treeInk = Hex(0x20401C);
            void Hay(int rx, int ry, int r)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                DrawBulbTree(px, x, y - r / 2, r, Hex(0xB86A1E), Hex(0xE08F2A), Hex(0xF5B93F), Hex(0xFFDB78), Hex(0x6B3A12));
                decorKeep.Add(new Vector4(x, y, r + 6, r + 8));
            }
            void Hut(int rx, int ry)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                DrawWoodenHut(px, x, y, treeInk);
                decorKeep.Add(new Vector4(x, y + 12, 32, 30));
            }
            void Boulder(int rx, int ry, int r)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                DrawRock45(px, x, y, r, Hex(0xE2E6E8), Hex(0xA9B1B8), Hex(0x6E7780), Hex(0x3A4048));
                DrawRock45(px, x + r, y - 3, r / 2 + 2, Hex(0xE2E6E8), Hex(0xA9B1B8), Hex(0x6E7780), Hex(0x3A4048));
                decorKeep.Add(new Vector4(x + r / 2, y + r / 2, r + 10, r + 10));
            }
            void Field(int rx, int ry, int w, int h)
            {
                int x0 = Mathf.RoundToInt(rx * 0.7947f), y0 = MapH - Mathf.RoundToInt(ry * 1.1579f);
                for (int dy = 0; dy < h; dy++)
                    for (int dx = 0; dx < w; dx++)
                    {
                        bool edge = dx == 0 || dy == 0 || dx == w - 1 || dy == h - 1;
                        Color c = edge ? Hex(0x4A2E1A) : ((dy % 6) < 3 ? Hex(0x8A5A32) : Hex(0x6B4224));
                        if (!edge && (dy % 6) == 1 && (dx % 5) == 2) c = Hex(0x6BC13F);
                        PutM(px, x0 + dx, y0 - dy, c);
                    }
                decorKeep.Add(new Vector4(x0 + w / 2, y0 - h / 2, w / 2 + 8, h / 2 + 8));
            }
            void Bush(int rx, int ry, int r)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                DrawBulbTree(px, x, y - r / 2, r, Hex(0x2F8A2B), Hex(0x4FB236), Hex(0x7ED550), Hex(0xB4F07A), treeInk);
                decorKeep.Add(new Vector4(x, y, r + 5, r + 6));
            }
            void FlowerBush(int rx, int ry)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                DrawBulbTree(px, x, y - 3, 7, Hex(0x2F8A2B), Hex(0x4FB236), Hex(0x7ED550), Hex(0xB4F07A), treeInk);
                for (int i = 0; i < 6; i++) { PutM(px, x - 6 + i * 2, y + (i % 3) - 1, Hex(0xFF8FB0)); PutM(px, x - 5 + i * 2, y + (i % 2), Hex(0xFFD1E0)); }
                decorKeep.Add(new Vector4(x, y, 14, 12));
            }
            void Stump(int rx, int ry)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                DiskM(px, x, y - 3, 8f, 3.5f, new Color(0.06f, 0.18f, 0.08f, 0.35f));
                for (int dy = 0; dy < 8; dy++) for (int dx = -6; dx <= 6; dx++) PutM(px, x + dx, y + dy - 4, (dx == -6 || dx == 6) ? Hex(0x4A2E1A) : (dx < 0 ? Hex(0xA2682F) : Hex(0x7A4A22)));
                DiskM(px, x, y + 4, 6.5f, 3.2f, Hex(0x4A2E1A)); DiskM(px, x, y + 4, 5.2f, 2.4f, Hex(0xE8C27A)); DiskM(px, x, y + 4, 2.6f, 1.2f, Hex(0xC79A55));
                decorKeep.Add(new Vector4(x, y, 12, 10));
            }
            void Pitchfork(int rx, int ry)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                for (int dy = 0; dy < 16; dy++) PutM(px, x, y + dy - 6, Hex(0x8A5A2E));
                for (int dx = -2; dx <= 2; dx += 2) for (int dy = 0; dy < 4; dy++) PutM(px, x + dx, y + 10 + dy, Hex(0xB8C0C8));
                PutM(px, x - 1, y + 10, Hex(0xB8C0C8)); PutM(px, x + 1, y + 10, Hex(0xB8C0C8));
                decorKeep.Add(new Vector4(x, y + 4, 6, 12));
            }
            void CrystalCrate(int rx, int ry)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                for (int dy = 0; dy < 8; dy++) for (int dx = -6; dx <= 6; dx++) PutM(px, x + dx, y + dy - 4, (dx == -6 || dx == 6 || dy == 0) ? Hex(0x4A2E1A) : (dy % 3 == 0 ? Hex(0x8A5A2E) : Hex(0xB3824A)));
                for (int i = -1; i <= 1; i++) for (int dy = 0; dy < 8 - Mathf.Abs(i) * 3; dy++) { PutM(px, x + i * 3, y + 4 + dy, Hex(0x7FE3F5)); PutM(px, x + i * 3 + 1, y + 4 + dy, Hex(0x2FA9D3)); }
                decorKeep.Add(new Vector4(x, y + 4, 10, 12));
            }
            void Shard(int rx, int ry)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                for (int i = 0; i < 6; i++) { PutM(px, x + i, y + i / 3, Hex(0x7FE3F5)); PutM(px, x + i, y + i / 3 - 1, Hex(0x2FA9D3)); }
            }
            void Logs(int rx, int ry)
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - Mathf.RoundToInt(ry * 1.1579f);
                DrawLogPile(px, x, y, treeInk);
                decorKeep.Add(new Vector4(x, y + 8, 18, 16));
            }
            void Pebbles(int rx0, int ry0, int rx1, int ry1, int count)
            {
                for (int i = 0; i < count; i++)
                {
                    int x = Mathf.RoundToInt(Mathf.Lerp(rx0, rx1, (float)rng.NextDouble()) * 0.7947f);
                    int y = MapH - Mathf.RoundToInt(Mathf.Lerp(ry0, ry1, (float)rng.NextDouble()) * 1.1579f);
                    if (DistToRoad(x, y) < MeadowRoadR + 8f) continue;
                    DrawPebbles(px, x, y, 1 + (i % 2));
                }
            }

            if (mapId == 1)
            {
                Hay(418, 40, 15); Hay(385, 72, 11); Hay(397, 92, 9); Hay(411, 84, 10); Hut(412, 138); Pitchfork(377, 145); Hay(428, 152, 8); Hay(445, 166, 8);
                Boulder(58, 258, 14); Pebbles(5, 70, 130, 330, 70); Boulder(124, 44, 5); Pebbles(95, 40, 135, 60, 5);
                Bush(80, 148, 6); Bush(12, 186, 6); Bush(250, 98, 6); Bush(405, 172, 6); Bush(385, 286, 6);
            }
            else if (mapId == 2)
            {
                Hay(225, 32, 15); Hay(170, 48, 9); Hay(186, 56, 8); Hut(366, 56); Hay(405, 44, 13);
                Hay(418, 84, 12); Hay(432, 96, 9); Hay(446, 92, 9); Hay(386, 116, 11); Hay(340, 122, 8); Pitchfork(356, 134);
                Bush(220, 56, 6); Bush(430, 44, 6); Bush(210, 206, 6); Boulder(42, 46, 6); Boulder(62, 306, 10); Boulder(356, 322, 6);
                Pebbles(20, 270, 200, 330, 30); Pebbles(280, 20, 330, 60, 6);
            }
            else if (mapId == 3)
            {
                Field(0, 98, 27, 26); Field(0, 142, 29, 30); FlowerBush(30, 178); Pitchfork(14, 125);
                Boulder(420, 206, 14); Pebbles(380, 175, 450, 335, 48);
                Bush(36, 46, 6); Bush(400, 96, 6); Bush(404, 286, 6); Bush(250, 232, 5);
            }
            else if (mapId == 4)
            {
                Hut(76, 40); CrystalCrate(50, 52); CrystalCrate(66, 56); CrystalCrate(128, 42);
                Shard(104, 34); Shard(240, 40); Shard(264, 34); Shard(278, 32);
                Stump(18, 78); Stump(108, 332); Logs(436, 262);
                Bush(20, 46, 6); Bush(74, 162, 6); Bush(296, 188, 6); Bush(428, 214, 6); Bush(430, 44, 6);
                Pebbles(150, 60, 230, 90, 8); Pebbles(90, 295, 150, 330, 8);
            }
            else
            {
                Field(8, 54, 40, 32); Field(24, 122, 46, 32); FlowerBush(44, 92); FlowerBush(16, 164); Pitchfork(66, 70);
                Boulder(386, 54, 10); Boulder(420, 252, 16); Pebbles(395, 140, 450, 300, 62);
                Bush(50, 42, 6); Bush(100, 136, 6); Bush(246, 96, 5); Bush(300, 255, 6);
            }
            // cay sau ben bo song (dai la thang dung nho)
            for (int rx = 20; rx < 440; rx += 41 + (rx * 7 % 23))
            {
                int x = Mathf.RoundToInt(rx * 0.7947f), y = MapH - RiverH - 4;
                if (DistToRoad(x, y) < MeadowRoadR + 3f) continue;
                for (int b = -2; b <= 2; b++) for (int dy = 0; dy < 6 - Mathf.Abs(b) * 1; dy++) PutM(px, x + b * 2 + (dy > 3 ? b : 0), y + dy, (b == 0) ? Hex(0x9EDB4C) : Hex(0x4FA82A));
            }

            // 4) Soi trang, bui co, hoa nho (chi noi trong, tranh duong)
            for (int i = 0; i < 520; i++)
            {
                int gx = rng.Next(4, MapW - 4), gy = rng.Next(4, MapH - RiverH - 8);
                if (DistToRoad(gx, gy) < MeadowRoadR + 8f) continue;
                Color tc = (i % 3 == 0) ? gDk : gHi;
                PutM(px, gx, gy, tc);
                PutM(px, gx - 1, gy + 1, tc);
                PutM(px, gx + 1, gy + 1, tc);
            }
            Color[] flowers = { Color.white, Hex(0xFFD43B), Hex(0xFF8FAB), Hex(0x74C0FC) };
            for (int i = 0; i < 70; i++)
            {
                int fx = rng.Next(6, MapW - 6), fy = rng.Next(6, MapH - RiverH - 10);
                if (DistToRoad(fx, fy) < MeadowRoadR + 9f) continue;
                Color fc = flowers[rng.Next(flowers.Length)];
                PutM(px, fx, fy, fc);
                PutM(px, fx + 1, fy, fc);
            }
            for (int i = 0; i < 46; i++)
            {
                int cx = rng.Next(8, MapW - 8), cy = rng.Next(8, MapH - RiverH - 10);
                if (DistToRoad(cx, cy) < MeadowRoadR + 10f) continue;
                DrawPebbles(px, cx, cy, rng.Next(2, 5));
            }

            // 5) Vi tri cong / co (de tranh rai cay len tren)
            var gates = new List<Vector3Int>(); // x, y, loai (0 = cong tren song, 1 = tru ben trai, 2 = tru ben phai)
            for (int p = 0; p < def.Paths.Length; p++)
            {
                float[] st = def.Paths[p][0];
                int gx = Mathf.RoundToInt(st[0] * MapW), gy = Mathf.RoundToInt(st[1] * MapH);
                if (gx >= 310) gates.Add(new Vector3Int(gx + 10, gy, 2));                                  // tru da phai (sat dau duong)
                else if (gx <= 60 && gy <= MapH - 95) gates.Add(new Vector3Int(gx - 10, gy, 1));                              // tru da trai (sat dau duong)
                else gates.Add(new Vector3Int(Mathf.Clamp(gx, 30, MapW - 30), Mathf.Min(MapH, gy + 62), 0)); // vom da dung ngay tren dau duong
            }

            // 6) Rung cay & da: vien rung day duoi day, thua o giua
            var props = new List<Vector3Int>();
            bool Free(int tx, int ty, int tr, float roadClear, bool strict)
            {
                if (DistToRoad(tx, ty) < roadClear) return false;
                if (ty > MapH - RiverH - 12) return false;
                // tan cay vuon len tren goc (cao ~2r): khong de ô thap (41x37 px + than thap cao them) che mat chan/tan cay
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
                for (int dk = 0; dk < decorKeep.Count; dk++)
                    if (Mathf.Abs(tx - decorKeep[dk].x) < decorKeep[dk].z + tr && Mathf.Abs(ty - decorKeep[dk].y) < decorKeep[dk].w + tr) return false;
                for (int g = 0; g < gates.Count; g++)
                {
                    if (Mathf.Abs(tx - gates[g].x) < 50 && Mathf.Abs(ty - gates[g].y) < 56) return false;
                }
                if (strict)
                {
                    for (int k = 0; k < props.Count; k++)
                        if (Mathf.Abs(props[k].x - tx) < 17 && Mathf.Abs(props[k].y - ty) < 12) return false;
                }
                return true;
            }

            // 6a) vien rung duoi day
            for (int x = 6; x < MapW; x += 19)
            {
                for (int row = 0; row < 2; row++)
                {
                    int tx = x + rng.Next(-5, 6) + row * 9;
                    int ty = 8 + row * 15 + rng.Next(-3, 4);
                    int tr0 = rng.Next(13, 17);
                    if (Free(tx, ty, tr0, MeadowRoadR + 14f, false)) props.Add(new Vector3Int(tx, ty, tr0));
                }
            }
            // 6b) vien rung 2 ben
            for (int y = 50; y < MapH - RiverH - 30; y += 34)
            {
                int lx = 3 + rng.Next(0, 6), rx = MapW - 3 - rng.Next(0, 6);
                int trl = rng.Next(12, 15), trr = rng.Next(12, 15);
                if (Free(lx, y, trl, MeadowRoadR + 14f, false)) props.Add(new Vector3Int(lx, y, trl));
                if (Free(rx, y + 10, trr, MeadowRoadR + 14f, false)) props.Add(new Vector3Int(rx, y + 10, trr));
            }
            // 6c) cay/da rai thua trong cac khoang trong
            int tries = 0, scattered = 0;
            while (scattered < 34 && tries++ < 3000)
            {
                int tx = rng.Next(14, MapW - 14);
                int ty = rng.Next(14, MapH - RiverH - 16);
                int trs = rng.Next(8, 12);
                if (!Free(tx, ty, trs, MeadowRoadR + 16f, true)) continue;
                props.Add(new Vector3Int(tx, ty, trs));
                scattered++;
            }
            props.Sort((a, b) => b.y.CompareTo(a.y));
            for (int i = 0; i < props.Count; i++)
            {
                int tx = props[i].x, ty = props[i].y, r = props[i].z;
                if (r <= 9 && i % 3 == 0)
                    DrawRock45(px, tx, ty, Mathf.Max(5, r - 3), Hex(0xE2E6E8), Hex(0xA9B1B8), Hex(0x6E7780), Hex(0x3A4048));
                else if (r <= 9 && i % 3 == 1)
                    DrawBulbTree(px, tx, ty, r - 2, Hex(0x2F8A2B), Hex(0x4FB236), Hex(0x7ED550), Hex(0xB4F07A), ink); // bui
                else if (r <= 11 && i % 7 == 0)
                    DrawBulbTree(px, tx, ty, r, Hex(0xB86A1E), Hex(0xE08F2A), Hex(0xF5B93F), Hex(0xFFDB78), Hex(0x6B3A12)); // bui vang
                else
                    DrawBulbTree(px, tx, ty, r, Hex(0x1F6B27), Hex(0x2F8F2F), Hex(0x4DB536), Hex(0x86DD52), ink);
            }

            // 7) Cong da noi quai xuat hien
            for (int g = 0; g < gates.Count; g++)
            {
                if (gates[g].z == 0) DrawStoneArch(px, gates[g].x, gates[g].y);
                else DrawStonePillars(px, gates[g].x, gates[g].y);
            }

            // 8) Vach cham dut net cat NGANG mat duong o dich; 2 dau vach la chan co xanh (nhu anh mau)
            float[] last = def.Paths[0][def.Paths[0].Length - 1], prevPt = def.Paths[0][def.Paths[0].Length - 2];
            float fex = last[0] * MapW, fey = last[1] * MapH;
            float fdx = (last[0] - prevPt[0]) * MapW, fdy = (last[1] - prevPt[1]) * MapH;
            float fdl = Mathf.Max(0.001f, Mathf.Sqrt(fdx * fdx + fdy * fdy));
            float fux = -fdy / fdl, fuy = fdx / fdl;      // phap tuyen (ngang qua duong)
            float lineHalf = MeadowRoadR + 2f;
            for (float t = -lineHalf; t <= lineHalf; t += 4.5f)
            {
                int dx = Mathf.RoundToInt(fex + fux * t), dy = Mathf.RoundToInt(fey + fuy * t);
                PutM(px, dx, dy, Hex(0xB07A2E)); PutM(px, dx + 1, dy, Hex(0xB07A2E));
                PutM(px, dx, dy + 1, Hex(0xD9A441)); PutM(px, dx + 1, dy + 1, Hex(0xD9A441));
            }
            // ve co xa truoc (y lon truoc) de dung thu tu chieu sau; co dat o 2 dau vach (phia cua du lieu DefensePoints)
            var flagPts = new List<Vector2Int2>();
            for (int d = 0; d < def.DefensePoints.Length; d++)
            {
                float f = (def.DefensePoints[d][0] * MapW - fex) * fux + (def.DefensePoints[d][1] * MapH - fey) * fuy;
                float sgn = f >= 0f ? 1f : -1f;
                flagPts.Add(new Vector2Int2(Mathf.RoundToInt(fex + fux * sgn * (lineHalf + 5f)), Mathf.RoundToInt(fey + fuy * sgn * (lineHalf + 5f))));
            }
            flagPts.Sort((a, b) => b.y.CompareTo(a.y));
            for (int d = 0; d < flagPts.Count; d++) DrawBlueFlag(px, flagPts[d].x, flagPts[d].y);

            Sprite sp = BuildSprite(MapW, MapH, px);
            Cache[key] = sp;
            return sp;
        }

        struct Vector2Int2
        {
            public int x, y;
            public Vector2Int2(int x, int y) { this.x = x; this.y = y; }
        }

        /// <summary>Dai song o mep tren (theo anh mau): bo da tron cam-nau xep le 2 hang, nuoc xanh ngoc co vet song + da nho, mep co co la xanh chanh.</summary>
        static Color RiverColor(int x, int y, int riverTop)
        {
            int top = MapH - 1 - y;      // 0 = mep tren man hinh
            int depth = y - riverTop;    // 0 = sat mep co duoi song
            const int bankH = 10;

            if (top < bankH)
            {
                // da tron xep le: o 9x5, hang le lech 4px; tam da (4,2)
                int row = top / 5, off = (row % 2) * 4;
                int cx = (x + off) % 9, cy = top % 5;
                float ex = (cx - 4f) / 4.3f, ey = (cy - 2f) / 2.7f;
                float e = ex * ex + ey * ey;
                int sid = Hash((x + off) / 9, row);
                if (e <= 1f)
                {
                    if (e > 0.70f) return Hex(0x4B2E18);
                    if (cx <= 3 && cy <= 1) return (sid % 3 == 0) ? Hex(0xF6C27E) : Hex(0xE8A45A);   // vet sang tren-trai
                    return (sid % 3 == 0) ? Hex(0xDC8E44) : ((sid % 3 == 1) ? Hex(0xC67536) : Hex(0xB2632C));
                }
                // dat toi giua cac vien da, thinh thoang co co
                return (Hash(x, y) % 8 == 0) ? Hex(0x6FB83C) : Hex(0x3B2716);
            }

            // mep co duoi song: la co xanh chanh vuon len
            if (depth < 2) return (Hash(x, 5) % 3 == 0) ? Hex(0xA9E03E) : Hex(0x2F6B1E);
            if (depth < 4) return Hex(0xD6F8FF);     // bot trang sat bo

            // da nho giua dong nuoc (thua, theo cot 31px)
            int cell = x / 31;
            if (Hash(cell, 7) % 3 == 0)
            {
                int rcx = cell * 31 + 8 + Hash(cell, 11) % 15;
                int rcy = MapH - 15 - Hash(cell, 3) % 6;
                float rx = (x - rcx) / 5.2f, ry = (y - rcy) / 3.1f;
                float re = rx * rx + ry * ry;
                if (re <= 1f) return re > 0.66f ? Hex(0x4B2E18) : ((x < rcx && y > rcy) ? Hex(0xF0B068) : Hex(0xC9783A));
            }

            int band = (y + (int)(Mathf.Sin(x * 0.13f) * 1.8f)) % 7;
            int hh = Hash(x / 3, y);
            if (hh % 83 == 0) return Hex(0xFFFFFF);                              // long lanh
            if (band == 0 && (x / 9 + y) % 3 != 0) return Hex(0x1C95BF);        // vet song toi dai
            if (band == 3 && hh % 4 == 0) return Hex(0xA3F0FF);                  // vet song sang ngan
            return (y % 2 == 0) ? Hex(0x35BEDF) : Hex(0x2DB3D6);
        }

        static void DrawPebbles(Color32[] px, int cx, int cy, int n)
        {
            for (int i = 0; i < n; i++)
            {
                int ox = cx + (i * 5 % 9) - 4, oy = cy + (i * 7 % 5) - 2;
                PutM(px, ox, oy, Hex(0xF0F0EA));
                PutM(px, ox + 1, oy, Hex(0xD3D6D2));
                PutM(px, ox, oy - 1, Hex(0x9AA09A));
                PutM(px, ox + 1, oy - 1, Hex(0x9AA09A));
            }
        }

        // Khoi da xep gach: mau theo vi tri trong khoi (sang tren-trai, toi duoi-phai), ranh vua, reu
        static Color StoneShade(int u, int v, int w, int h, int seed)
        {
            Color ink = Hex(0x2B3038), hi = Hex(0xD6DBDF), mid = Hex(0xAAB2B9), dk = Hex(0x737C86), dd = Hex(0x565E68);
            if (u == 0 || u == w - 1 || v == 0 || v == h - 1) return ink;
            int bh = 8, bw = 13;
            int row = v / bh;
            int off = (row % 2) * (bw / 2) + seed;
            bool seamH = (v % bh) == 0;
            bool seamV = ((u + off) % bw) == 0;
            if (seamH || seamV) return dd;
            if (v >= h - 3 || u >= w - 3) return dk;
            if (v <= 2 || u <= 2) return hi;
            return ((u * 7 + v * 13 + seed) % 11 == 0) ? dk : (((u + v) % 9 == 0) ? hi : mid);
        }

        /// <summary>Cong da tren song: 2 tru da day xep gach + vom da tron o tren + reu; cx la tam duong, topY la mep tren man hinh.</summary>
        static void DrawStoneArch(Color32[] px, int cx, int topY)
        {
            // CONG DA VOM CUON: 2 tru co de + dau cot, vom nua tron xep tung vien da hinh quat, VIEN DA CHOT giua gan ngoc vang,
            // reu + day leo xanh, vien muc quanh toan hinh. Mat cong de trong (quai di xuyen qua).
            Color ink = Hex(0x232830);
            Color hi = Hex(0xE4E8EA), lt = Hex(0xC3CBD0), mid = Hex(0xA0A9B0), dk = Hex(0x737C86), dd = Hex(0x4F5761);
            Color moss = Hex(0x6DB93C), mossDk = Hex(0x3F8A2A), gold = Hex(0xFFD43B), goldDk = Hex(0xC4860E);

            int baseY = topY - 54;
            int cyc = baseY + 36;                 // tam nua duong tron vom
            const float rIn = 20f, rOut = 35f;    // ban kinh trong (long cong) / ngoai
            DiskM(px, cx, baseY + 1, 40f, 7f, new Color(0.06f, 0.18f, 0.08f, 0.42f));

            const int W = 90, H = 80;
            int ox = cx - W / 2, oy = baseY - 4;
            var col = new Color[W * H];
            var on = new bool[W * H];

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int wx = ox + x, wy = oy + y;
                    float dx = wx - cx, dy = wy - cyc;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    bool filled = false;
                    Color c = mid;

                    // --- Vom cung: vien da hinh quat, xen ke 2 do sang ---
                    if (dy >= 0f && r >= rIn && r <= rOut)
                    {
                        filled = true;
                        float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;           // 0..180
                        float seg = ang / 12f;
                        int sid = Mathf.FloorToInt(seg);
                        float frac = seg - sid;
                        bool seam = frac < 0.07f || frac > 0.95f;
                        bool keystone = ang > 82f && ang < 98f;
                        c = ((sid & 1) == 0) ? lt : mid;
                        if (ang > 120f) c = ((sid & 1) == 0) ? hi : lt;               // sang ben trai (nguon sang tren-trai)
                        else if (ang < 60f) c = ((sid & 1) == 0) ? mid : dk;           // toi ben phai
                        if (r > rOut - 2.2f) c = Color.Lerp(c, hi, 0.45f);            // mep tren sang
                        if (r < rIn + 2f) c = Color.Lerp(c, dd, 0.5f);                // long cong toi
                        if (seam) c = dd;
                        if (keystone)
                        {
                            c = r > rIn + 2f ? hi : lt;
                            if (frac < 0.05f || ang < 83f || ang > 97f) c = dd;
                        }
                    }
                    // --- Hai tru ---
                    else if (dy < 0f && wy >= baseY)
                    {
                        float adx = Mathf.Abs(dx);
                        int u = dx < 0 ? Mathf.RoundToInt(dx + rOut) : Mathf.RoundToInt(rOut - dx);   // 0 = mep ngoai
                        bool inShaft = adx >= rIn && adx <= rOut;
                        bool inPlinth = wy < baseY + 6 && adx >= rIn - 2f && adx <= rOut + 3f;
                        bool inCap = dy > -6f && adx >= rIn - 1f && adx <= rOut + 2f;
                        if (inPlinth || inCap || inShaft)
                        {
                            filled = true;
                            int v = wy - baseY;
                            c = StoneShade(Mathf.Clamp(u, 0, 14), v, 15, 40, dx < 0 ? 0 : 5);
                            // rang chia doc than tru
                            if (inShaft && !inPlinth && !inCap && u == 7) c = Color.Lerp(c, dd, 0.35f);
                            if (inPlinth) c = (wy == baseY + 5) ? hi : (u < 4 ? lt : dk);
                            if (inCap) c = (dy > -2f) ? hi : (dx < 0 ? lt : mid);
                        }
                    }

                    // --- Dai trang tri ngay tren dinh vom (de cong) ---
                    if (!filled && dy > rOut - 1f && dy <= rOut + 3f && Mathf.Abs(dx) <= 7f)
                    {
                        filled = true;
                        c = dy > rOut + 1.5f ? hi : lt;
                        if (Mathf.Abs(dx) >= 6f) c = dd;
                    }

                    on[y * W + x] = filled;
                    col[y * W + x] = c;
                }

            // Ngoc vang tren vien da chot
            Color gemC = gold;
            for (int gy = -2; gy <= 2; gy++)
                for (int gx = -2; gx <= 2; gx++)
                {
                    if (Mathf.Abs(gx) + Mathf.Abs(gy) > 2) continue;
                    int x = cx + gx - ox, y = Mathf.RoundToInt(cyc + 27f) + gy - oy;
                    if (x < 0 || y < 0 || x >= W || y >= H) continue;
                    on[y * W + x] = true;
                    col[y * W + x] = (gx < 0 && gy > 0) ? Hex(0xFFF6C0) : ((gx + gy > 0) ? goldDk : gold);
                }

            // Vien muc quanh toan hinh (4 huong)
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    if (on[y * W + x]) continue;
                    bool near = (x > 0 && on[y * W + x - 1]) || (x < W - 1 && on[y * W + x + 1]) || (y > 0 && on[(y - 1) * W + x]) || (y < H - 1 && on[(y + 1) * W + x]);
                    if (near) PutM(px, ox + x, oy + y, ink);
                }
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                    if (on[y * W + x]) PutM(px, ox + x, oy + y, col[y * W + x]);

            // Reu tren dinh vom, chan tru + day leo buong xuong tu long cong
            for (int dx = -28; dx <= 28; dx++)
            {
                float top = cyc + Mathf.Sqrt(Mathf.Max(0f, rOut * rOut - dx * (float)dx)) ;
                if (Mathf.Abs(dx) > rOut - 1f) continue;
                int yy = Mathf.RoundToInt(top);
                if (((dx * 5 + 3) & 3) != 0) PutM(px, cx + dx, yy, moss);
                if (((dx * 3) % 5) == 0) { PutM(px, cx + dx, yy - 1, mossDk); PutM(px, cx + dx, yy + 1, moss); }
            }
            for (int s = 0; s < 2; s++)
                for (int u = -1; u < 15; u += 2)
                {
                    int vx = s == 0 ? cx - (int)rOut + u : cx + (int)rOut - u;
                    PutM(px, vx, baseY + 6, moss);
                    if ((u & 3) == 1) PutM(px, vx, baseY + 7, mossDk);
                }
            int[] vineX = { -17, -11, 8, 14 };
            for (int k = 0; k < vineX.Length; k++)
            {
                float inner = Mathf.Sqrt(Mathf.Max(0f, rIn * rIn - vineX[k] * (float)vineX[k]));
                int top = Mathf.RoundToInt(cyc + inner);
                int len = 5 + (k * 3 % 6);
                for (int d = 0; d < len; d++) PutM(px, cx + vineX[k], top - d, d % 3 == 2 ? mossDk : moss);
            }
        }

        /// <summary>Hai tru da canh nhau 2 ben dau duong (cong quai o mep trai/phai): 1 tru cao tren duong, 1 tru thap duoi duong.</summary>
        static void DrawStonePillars(Color32[] px, int cx, int roadY)
        {
            Color moss = Hex(0x6DB93C);
            int[] ys = { roadY + 31, roadY - 31 };
            int[] hs = { 46, 32 };
            for (int p = 0; p < 2; p++)
            {
                int baseY = ys[p] - 6, h = hs[p], w = 15;
                DiskM(px, cx, baseY, 13f, 4f, new Color(0.06f, 0.18f, 0.08f, 0.4f));
                for (int v = 0; v < h; v++)
                {
                    int cut = v > h - 6 ? (v - (h - 6)) / 2 + 1 : 0; // dinh bo tron
                    for (int u = cut; u < w - cut; u++)
                        PutM(px, cx - w / 2 + u, baseY + v, StoneShade(u, v, w, h, p * 4));
                }
                for (int u = 2; u < w - 2; u += 2) PutM(px, cx - w / 2 + u, baseY + h - 2, moss);
                for (int u = 1; u < 6; u++) PutM(px, cx - w / 2 + u, baseY + h - 3 - u % 2, moss);
            }
        }

        /// <summary>Co xanh nuoc bien (diem thu thanh): cot go + co hinh khien + chan da.</summary>
        static void DrawBlueFlag(Color32[] px, int cx, int baseY)
        {
            Color ink = Hex(0x1B2A55), pole = Hex(0x7A4B28), poleDk = Hex(0x4E2E16);
            DiskM(px, cx, baseY, 9f, 4f, new Color(0.08f, 0.2f, 0.1f, 0.4f));
            DiskM(px, cx - 3, baseY + 1, 5f, 3f, Hex(0x6E7780));
            DiskM(px, cx - 3, baseY + 2, 4f, 2f, Hex(0xB7BFC6));
            DiskM(px, cx + 4, baseY + 1, 4f, 2.5f, Hex(0x8E979F));
            for (int dy = 0; dy < 34; dy++)
            {
                PutM(px, cx, baseY + dy, pole);
                PutM(px, cx + 1, baseY + dy, poleDk);
            }
            int topY = baseY + 33;
            // khien: rong 20, cao 22, nhon o duoi; dat canh cot (ben phai)
            for (int r = 0; r < 22; r++)
            {
                int hw = r < 14 ? 10 : Mathf.Max(0, 10 - (r - 13) * 10 / 9);
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = Mathf.Abs(dx) == hw || r == 0 || r == 21;
                    Color c;
                    if (edge) c = ink;
                    else if (dx < -3) c = Hex(0x7DB8FF);
                    else if (dx > 4) c = Hex(0x1F5FC8);
                    else c = Hex(0x3B82F6);
                    PutM(px, cx + dx, topY - r + 2, c);
                }
            }
            // bieu tuong: soc trang nho
            for (int dy = 6; dy <= 14; dy++) { PutM(px, cx, topY - dy + 2, Hex(0xEAF4FF)); }
            for (int dx = -3; dx <= 3; dx++) PutM(px, cx + dx, topY - 9 + 2, Hex(0xEAF4FF));
        }
    }
}
