using System;
using System.Collections.Generic;
using MergeBoss.Core;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Bo sinh 5 Ban Do Full-Screen HD Pixel-Art (384x216, chuan 16:9) theo mau Empire Warriors TD:
    /// 1: Dong Co Xanh (Green Meadow) | 2: Dong Co Vang (Golden Steppe) | 3: Thung Lung Tuyet (Frozen Valley)
    /// 4: Rung Bong Dem (Shadow Forest) | 5: Nui Dung Nham (Volcano Lava)
    /// Tat ca duong di, cong quai, diem thu thanh deu doc dung toa do tu GameBalance.Maps[] de quai di khop 100%!
    /// Kem bo Icon Pixel-Art 24x24 cho giao dien nut nen den (Update Hammer, Hero Helmet, Shop Stall, Gear, Heart, Skull, Blue Diamond, Purple Gem).
    /// </summary>
    public static class MapPixelArt
    {
        public const int MapW = 640;
        public const int MapH = 360;

        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void ClearCache()
        {
            Cache.Clear();
        }

        static Color Hex(int rgb, float a = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);
        }

        static int Hash(int x, int y)
        {
            unchecked
            {
                int v = x * 73856093 ^ y * 19349663;
                v ^= v >> 13;
                v *= 1274126177;
                return v & 0x7fffffff;
            }
        }

        static Sprite BuildSprite(int w, int h, Color32[] px)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f / ArtGenerator.PixelScale, 0, SpriteMeshType.FullRect);
        }

        // =====================================================================
        // 5 BAN DO FULL-SCREEN HD PIXEL-ART (480x270) GOC XEO 45 DO - GIAU CHI TIET!
        // =====================================================================
        public static Sprite GenerateMap(int mapId)
        {
            mapId = Mathf.Clamp(mapId, 1, GameBalance.TotalMaps);
            string key = "ew45_map_" + mapId;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            MapDef def = GameBalance.GetMapDef(mapId);
            var px = new Color32[MapW * MapH];
            var rng = new System.Random(20261216 + mapId * 991);
            Color ink = Hex(0x1E1824);

            // Bang mau 4 bac (Highlight / Mid / Shadow / Deep) bam sat 10 anh mau Empire Warriors!
            Color gHi, gLt, gMid, gDk, roadLt, roadMid, roadEdge, roadDk, cliffHi, cliffLt, cliffDk;
            bool lavaEdges = false;
            if (mapId == 1) // 1: Dong Co Xanh (Anh 1+2: duong dat vang am, co xanh tu nhien, song xanh & cau da!)
            {
                gHi = Hex(0x88CF50); gLt = Hex(0x69B53E); gMid = Hex(0x4F9632); gDk = Hex(0x326E23);
                roadLt = Hex(0xF5DD7E); roadMid = Hex(0xE8C862); roadEdge = Hex(0xC79E40); roadDk = Hex(0x8C6B26);
                cliffHi = Hex(0xB8C2C8); cliffLt = Hex(0x8B969E); cliffDk = Hex(0x4C545C);
            }
            else if (mapId == 2) // 2: Dong Co Vang (Anh 3+4: co vang ruc, duong dat nau am, nui da xam!)
            {
                gHi = Hex(0xF7E394); gLt = Hex(0xE6CC75); gMid = Hex(0xCCA954); gDk = Hex(0x9E7F38);
                roadLt = Hex(0xCFA46B); roadMid = Hex(0xB58852); roadEdge = Hex(0x8A6338); roadDk = Hex(0x5E4122);
                cliffHi = Hex(0xCFD6DE); cliffLt = Hex(0x98A2AD); cliffDk = Hex(0x525B64);
            }
            else if (mapId == 3) // 3: Thung Lung Tuyet (Anh 5+6: tuyet trang sang, duong bang xam xanh, vach nui bang!)
            {
                gHi = Color.white; gLt = Hex(0xEFF8FF); gMid = Hex(0xD8EDF8); gDk = Hex(0xA6CCE3);
                roadLt = Hex(0xBBD1DE); roadMid = Hex(0x98B2C2); roadEdge = Hex(0x6E8B9E); roadDk = Hex(0x4B677A);
                cliffHi = Hex(0xC2D4E3); cliffLt = Hex(0x829BB0); cliffDk = Hex(0x45596B);
            }
            else if (mapId == 4) // 4: Rung Bong Dem (Anh 7+8: nen rung xanh den lanh leo, duong xam reu sang, 2 o nhen lon!)
            {
                gHi = Hex(0x417E8F); gLt = Hex(0x2E6270); gMid = Hex(0x1E4754); gDk = Hex(0x112C38);
                roadLt = Hex(0xC4D6D2); roadMid = Hex(0xA3BAB6); roadEdge = Hex(0x6E8787); roadDk = Hex(0x42575B);
                cliffHi = Hex(0x69557D); cliffLt = Hex(0x483859); cliffDk = Hex(0x241A30);
            }
            else // 5: Phao Dai Nui Dung Nham (Anh 9+10: nen da nui lua xam tim, duong da xam nhat vien dung nham cam ruc!)
            {
                gHi = Hex(0x767887); gLt = Hex(0x5D5E6E); gMid = Hex(0x474857); gDk = Hex(0x2F303B);
                roadLt = Hex(0xDCDEE8); roadMid = Hex(0xC2C4D1); roadEdge = Hex(0x9496A6); roadDk = Hex(0x606270);
                cliffHi = Hex(0x6D6A78); cliffLt = Hex(0x4A4754); cliffDk = Hex(0x232029);
                lavaEdges = true;
            }

            // 1) Noi suy duong cong muot Catmull-Rom Spline (khong bao gio bi gap khuc!)
            var segs = new List<Vector4>();
            for (int p = 0; p < def.Paths.Length; p++)
            {
                float[] sx, sy;
                GameBalance.SampleSmoothPath(def.Paths[p], 16, out sx, out sy);
                for (int k = 0; k < sx.Length - 1; k++)
                    segs.Add(new Vector4(sx[k] * MapW, sy[k] * MapH, sx[k + 1] * MapW, sy[k + 1] * MapH));
            }

            float DistToRoad(float x, float y, out float dySign)
            {
                float best = 9999f;
                dySign = 0f;
                for (int i = 0; i < segs.Count; i++)
                {
                    Vector4 s = segs[i];
                    float vx = s.z - s.x, vy = s.w - s.y;
                    float wx = x - s.x, wy = y - s.y;
                    float len2 = vx * vx + vy * vy;
                    float t = len2 > 0.001f ? Mathf.Clamp01((wx * vx + wy * vy) / len2) : 0f;
                    float px0 = s.x + vx * t, py0 = s.y + vy * t;
                    float d = Mathf.Sqrt((x - px0) * (x - px0) + (y - py0) * (y - py0));
                    if (d < best) { best = d; dySign = y - py0; }
                }
                return best;
            }

            // 2) Nen dia hinh 4 tang mau + Con duong cong muot + Bo co gai 45 do + Bong do bo duong!
            float roadR = 23.5f;
            for (int y = 0; y < MapH; y++)
            {
                for (int x = 0; x < MapW; x++)
                {
                    float n1 = Mathf.Sin(x * 0.021f) * Mathf.Cos(y * 0.028f) + Mathf.Sin((x + y) * 0.014f) * 0.55f;
                    float n2 = Mathf.Cos(x * 0.055f - y * 0.042f) * 0.25f;
                    float nv = n1 + n2;
                    Color gCol = nv > 0.52f ? gHi : (nv > 0.04f ? gLt : (nv > -0.45f ? gMid : gDk));

                    float dySign;
                    float d = DistToRoad(x, y, out dySign);
                    // Bo co nhon sac net nhu Empire Warriors (Map 2 & 4 gai nhon hon!)
                    float tuftAmp = (mapId == 2 || mapId == 4) ? 5.2f : 3.8f;
                    float tuft = Mathf.Abs(Mathf.Sin((x * 0.18f) + Mathf.Cos(y * 0.12f))) * tuftAmp
                               + Mathf.Abs(Mathf.Cos((y * 0.16f) - (x * 0.10f))) * 1.8f;
                    float lim = roadR - tuft * 0.55f;

                    if (d <= lim)
                    {
                        Color rc = roadMid;
                        if (d > lim - 4.0f)
                        {
                            // Bong do 45 do tu bo co cao xuong long duong!
                            rc = dySign > 0f ? roadDk : roadEdge;
                        }
                        else
                        {
                            int hh = Hash(x / 3, y / 3);
                            if (Mathf.Abs(d - lim * 0.34f) < 1.8f) rc = Color.Lerp(roadMid, roadEdge, 0.24f);
                            else if (d < lim * 0.38f && hh % 5 == 0) rc = roadLt;
                            else if (hh % 23 == 0) rc = roadEdge;
                        }
                        px[y * MapW + x] = rc;
                    }
                    else if (d <= lim + 2.0f)
                    {
                        px[y * MapW + x] = ink;
                    }
                    else if (lavaEdges && d <= lim + 6.5f && Mathf.Sin(x * 0.09f + y * 0.08f) > -0.15f)
                    {
                        // Map 5: Vien dung nham nong chay cam-vang ruc doc toan bo mep da! (Anh 9+10!)
                        px[y * MapW + x] = d <= lim + 3.6f ? Hex(0xFFE066) : Hex(0xFF4500);
                    }
                    else if (d <= lim + 5.2f)
                    {
                        px[y * MapW + x] = dySign < 0f ? gHi : gDk;
                    }
                    else
                    {
                        px[y * MapW + x] = gCol;
                    }
                }
            }

            // 3) Rai bui co nhon nho (tufts) & soi nho khap mat dat
            for (int i = 0; i < 620; i++)
            {
                int gx = rng.Next(8, MapW - 8);
                int gy = rng.Next(8, MapH - 8);
                float ign;
                if (DistToRoad(gx, gy, out ign) < roadR + 5f) continue;
                Color tc = (i % 3 == 0) ? gDk : gHi;
                PutM(px, gx, gy, tc);
                PutM(px, gx - 1, gy + 1, tc);
                PutM(px, gx + 1, gy + 1, tc);
                if (i % 4 == 0) PutM(px, gx, gy + 2, gHi);
            }

            // 4) TAI TAO TRUNG THUC TOAN BO BOI CANH & DIA DANH CUA 10 ANH MAU (5 MAP x TREN + DUOI)!
            if (mapId == 1)
            {
                // === MAP 1: DONG CO XANH (GHEP TRON ANH 1 + ANH 2!) ===
                DrawWindingRiver(px, ink);
                // Duong quai cat song o y=94 (0.26*360). Mat cau nam o khoang cy..cy+11 nen HA cau 9px (cy=85)
                // de mat cau ngang dung duong quai di -> quai khong con di tren mat nuoc canh cau.
                // Duong quai cat song theo phuong NGANG o y~91..94; quai lech lan toi da ~10px (RoadLaneOffset 0.0155 / aspect)
                // va than quai ve LEN TREN/XUONG DUOI tam ~16px. Cau RONG (mat cau cao 52px, dai 124px) dat tam y=88
                // -> phu kin y=62..114 o dau cau va 68..120 o giua cau, ca 2 dau cau noi vao duong dat (x 384..512).
                int pathCrossY = 94;
                int bridgeY = 88;
                int bridgeX = RiverCenterX(pathCrossY);
                DrawCurvedStoneBridge(px, bridgeX, bridgeY, ink);
                int treeEndY = 236;
                DrawAncientGreatTree(px, RiverCenterX(treeEndY) + 8, treeEndY, ink);
                // Thap canh da xam giu NGUYEN vi tri cu (khong cham Slot 5 o 352,191!)
                DrawStoneWatchtower(px, bridgeX - 38, pathCrossY + 64, ink);
                DrawWoodenHut(px, 476, 198, ink);

                // Doanh trai quan doi goc TREN-TRAI: day dan cay coi, thung hang, 3 leu vai, hang rao go nhon, bia tap ban!
                DrawBulbTree(px, 20, 336, 15, Hex(0x1B4F22), Hex(0x2D7A31), Hex(0x50A83F), Hex(0x88D957), ink);
                DrawBulbTree(px, 68, 338, 16, Hex(0x1B4F22), Hex(0x2D7A31), Hex(0x50A83F), Hex(0x88D957), ink);
                DrawBulbTree(px, 108, 336, 14, Hex(0x1B4F22), Hex(0x2D7A31), Hex(0x50A83F), Hex(0x88D957), ink);
                DrawCanvasTent(px, 34, 286, ink);
                DrawCanvasTent(px, 74, 246, ink);
                DrawCanvasTent(px, 24, 204, ink);
                DrawCrateCluster(px, 90, 294, ink);
                DrawWoodenPalisade(px, 164, 344, 52, 176, ink);
                DrawArcheryTargets(px, 130, 326, ink);
                DrawLogPile(px, 118, 224, ink);
                DrawBulbTree(px, 18, 168, 13, Hex(0x1B4F22), Hex(0x2D7A31), Hex(0x50A83F), Hex(0x88D957), ink);

                // Phe tich thap da vo + thung go goc TREN-GIUA (khong bi cay de!)
                DrawBrokenStoneArch(px, 266, 292, ink);
                DrawCrateCluster(px, 318, 286, ink);

                // Goc DUOI-TRAI: Phe tich thap da vo + Dong cui + Lua trai + Thung go + Rung cay lap kin goc trong!
                DrawBrokenStoneArch(px, 48, 84, ink);
                DrawLogPile(px, 100, 92, ink);
                DrawCampfire(px, 114, 62, ink);
                DrawCrateCluster(px, 168, 50, ink);
                DrawBulbTree(px, 18, 34, 16, Hex(0x1B4F22), Hex(0x2D7A31), Hex(0x50A83F), Hex(0x88D957), ink);
                DrawBulbTree(px, 56, 26, 17, Hex(0x1B4F22), Hex(0x2D7A31), Hex(0x50A83F), Hex(0x88D957), ink);
                DrawBulbTree(px, 94, 18, 16, Hex(0x1B4F22), Hex(0x2D7A31), Hex(0x50A83F), Hex(0x88D957), ink);
                DrawBulbTree(px, 134, 14, 15, Hex(0x1B4F22), Hex(0x2D7A31), Hex(0x50A83F), Hex(0x88D957), ink);
                DrawRock45(px, 76, 54, 7, Hex(0xCFD6DC), Hex(0x8D99A6), Hex(0x525E6B), ink);
            }
            else if (mapId == 2)
            {
                // === MAP 2: DONG CO VANG (DA BO 2 CUC DO CHAN DUONG + CHAN NUI HOA NEN DAT TU NHIEN!) ===
                DrawMountainPeak(px, 36, 290, 52, 68, cliffHi, cliffLt, cliffDk, false, ink);
                DrawMountainPeak(px, 98, 302, 40, 48, cliffHi, cliffLt, cliffDk, false, ink);
                DrawMountainPeak(px, 36, 22, 56, 72, cliffHi, cliffLt, cliffDk, false, ink);
                DrawMountainPeak(px, 596, 18, 60, 82, cliffHi, cliffLt, cliffDk, false, ink);
                DrawMountainPeak(px, 534, 10, 44, 52, cliffHi, cliffLt, cliffDk, false, ink);
                // Phe tich phao dai da vien vang khong lo ben TRAI (Anh 4 trai!)
                DrawGoldenRuin(px, 48, 160, ink);
                // Thung go + Rung thong thu goc Tren-Phai & Duoi-Trai
                DrawCrateCluster(px, 544, 316, ink);
                DrawPineTree(px, 468, 308, 16, Hex(0x526925), Hex(0x809438), Hex(0xC9AD42), ink);
                DrawPineTree(px, 512, 314, 18, Hex(0x8C4A1C), Hex(0xBA6828), Hex(0xE89842), ink);
                DrawPineTree(px, 108, 118, 18, Hex(0x8C4A1C), Hex(0xBA6828), Hex(0xE89842), ink);
                DrawPineTree(px, 134, 104, 15, Hex(0x526925), Hex(0x809438), Hex(0xC9AD42), ink);
            }
            else if (mapId == 3)
            {
                // === MAP 3: THUNG LUNG TUYET (DAY VACH NUI BANG LIEN KHOI + 2 CONG HANG GO CO TUYET DONG + 2 DUONG DI!) ===
                DrawFrozenCliffWall(px, ink);
                // Vach nui tuyet goc Duoi-Phai & goc Duoi-Trai
                DrawMountainPeak(px, 608, 66, 54, 96, cliffHi, cliffLt, cliffDk, true, ink);
                DrawMountainPeak(px, 28, 12, 46, 62, cliffHi, cliffLt, cliffDk, true, ink);
                // 3 Xoay bang phat sang dat CHAC CHAN tren bai tuyet trong
                int[][] swirls = { new[] { 64, 152 }, new[] { 342, 76 }, new[] { 566, 174 } };
                for (int i = 0; i < swirls.Length; i++)
                {
                    float ignS;
                    if (DistToRoad(swirls[i][0], swirls[i][1], out ignS) > roadR + 22f)
                        DrawIceSwirl(px, swirls[i][0], swirls[i][1], ink);
                }
                // Cum thong tuyet dac trung canh vach nui
                DrawPineTree(px, 548, 102, 17, Hex(0x2B5E78), Hex(0x558EA8), Color.white, ink);
                DrawPineTree(px, 582, 68, 16, Hex(0x2B5E78), Hex(0x558EA8), Color.white, ink);
            }
            else if (mapId == 4)
            {
                // === MAP 4: RUNG BONG DEM (2 TO NHEN HOA MEM VAO DUONG + CUM CAY TREN CUNG VE TRUOC PROPS!) ===
                DrawGiantSpiderNest(px, 86, 196, 52, ink);
                DrawGiantSpiderNest(px, 412, 162, 50, ink);
                DrawThornyBriarCluster(px, 34, 290, 42, ink);
                DrawThornyBriarCluster(px, 598, 292, 46, ink);
                DrawHauntedTrunk(px, 474, 326, ink);
                DrawHauntedTrunk(px, 184, 328, ink);
                DrawGlowNest(px, 98, 304, Hex(0xE03131), Hex(0xFF922B), ink);
                DrawGlowNest(px, 536, 296, Hex(0xE03131), Hex(0xFF922B), ink);
            }
            else
            {
                // === MAP 5: PHAO DAI NUI DUNG NHAM (TUONG THANH HUNG VI + 2 CONG KHOP 100% DUONG + VUC LAVA DIEU KHAC!) ===
                int gate0X = Mathf.RoundToInt(def.Paths[0][0][0] * MapW);
                int gate1X = Mathf.RoundToInt(def.Paths[1][0][0] * MapW);
                DrawObsidianFortressWall(px, gate0X, gate1X, ink);
                DrawDemonSigilCircle(px, 286, 266, ink);
                DrawFireCrystal(px, 250, 276, ink);
                DrawFireCrystal(px, 306, 280, ink);
                DrawTreasureChest(px, 336, 278, ink);
                // Ho dung nham huu co 2 ben ria (tranh duong!)
                DrawLavaPool(px, 44, 188, 34, 17, ink);
                DrawLavaPool(px, 588, 228, 38, 19, ink);
                DrawFireCrystal(px, 26, 214, ink);
                DrawFireCrystal(px, 598, 252, ink);
                // VUC THAC DUNG NHAM HUU CO (het vo anh / het o vuong!)
                DrawCentralLavaChasm(px, 314, 0, ink);
                // Vach da den nhon hoa chan vao nen dat o 2 goc Duoi-Trai & Duoi-Phai
                DrawMountainPeak(px, 32, 10, 56, 68, cliffHi, cliffLt, cliffDk, false, ink);
                DrawMountainPeak(px, 586, 8, 64, 88, cliffHi, cliffLt, cliffDk, false, ink);
            }

            // 5) Rung cay & tang da 45 do DAY DAC (Map 1 tang mat do cay xanh um len 190 cay!)
            var props = new List<Vector3Int>();
            int maxProps = mapId == 1 ? 190 : 115;
            int minSpaceX = mapId == 1 ? 13 : 18;
            int minSpaceY = mapId == 1 ? 11 : 16;
            int tries = 0;
            while (props.Count < maxProps && tries++ < 6800)
            {
                int tx = rng.Next(12, MapW - 12);
                int ty = rng.Next(12, MapH - 16);
                float ign;
                if (DistToRoad(tx, ty, out ign) < roadR + (mapId == 1 ? 14f : 18f)) continue;
                bool blocked = false;
                for (int s = 0; s < def.SlotAnchors.Length; s++)
                {
                    float sx = def.SlotAnchors[s][0] * MapW, sy = def.SlotAnchors[s][1] * MapH;
                    if (Mathf.Abs(tx - sx) < 38 && Mathf.Abs(ty - sy) < 31) blocked = true;
                }
                for (int d = 0; d < def.DefensePoints.Length; d++)
                {
                    float dx = def.DefensePoints[d][0] * MapW, dy = def.DefensePoints[d][1] * MapH;
                    if (Mathf.Abs(tx - dx) < 54 && Mathf.Abs(ty - dy) < 44) blocked = true;
                }
                if (mapId == 1)
                {
                    if (tx < 176 && ty > 180) blocked = true;
                    if (Mathf.Abs(tx - 266) < 48 && Mathf.Abs(ty - 300) < 40) blocked = true;
                    if (Mathf.Abs(tx - 318) < 30 && Mathf.Abs(ty - 290) < 26) blocked = true;
                    if (tx < 185 && ty < 118) blocked = true;
                    if (ty <= 255 && Mathf.Abs(tx - RiverCenterX(ty)) < 56) blocked = true;
                    if (Mathf.Abs(tx - (RiverCenterX(94) - 38)) < 40 && Mathf.Abs(ty - 144) < 40) blocked = true;
                    if (Mathf.Abs(tx - 476) < 36 && Mathf.Abs(ty - 208) < 32) blocked = true;
                    if (tx > 505 && ty > 180) blocked = true;
                }
                if (mapId == 3 && ty > 235) blocked = true;
                if (mapId == 4)
                {
                    if ((Mathf.Abs(tx - 86) < 58 && Mathf.Abs(ty - 196) < 42) || (Mathf.Abs(tx - 412) < 54 && Mathf.Abs(ty - 162) < 40)) blocked = true;
                    // Tranh chong lan vao 4 cum cay gai goc & 2 hoc cay ma o 4 goc!
                    if (tx < 88 && ty > 246) blocked = true;
                    if (tx > 544 && ty > 246) blocked = true;
                    if (Mathf.Abs(tx - 164) < 58 && ty < 110) blocked = true;
                    if (tx > 540 && ty < 115) blocked = true;
                    if ((Mathf.Abs(tx - 474) < 36 && ty > 296) || (Mathf.Abs(tx - 184) < 36 && ty > 296)) blocked = true;
                }
                if (mapId == 5 && (ty > 240 || (Mathf.Abs(tx - 314) < 78 && ty < 165))) blocked = true;
                for (int k = 0; k < props.Count; k++)
                    if (Mathf.Abs(props[k].x - tx) < minSpaceX && Mathf.Abs(props[k].y - ty) < minSpaceY) blocked = true;
                if (blocked) continue;
                props.Add(new Vector3Int(tx, ty, rng.Next(10, 15)));
            }
            props.Sort((a, b) => b.y.CompareTo(a.y));
            for (int i = 0; i < props.Count; i++)
            {
                int tx = props[i].x, ty = props[i].y, r = props[i].z;
                if (mapId == 1)
                {
                    if (i % 6 == 0) DrawRock45(px, tx, ty, r - 4, Hex(0xCFD6DC), Hex(0x8D99A6), Hex(0x525E6B), ink);
                    else DrawBulbTree(px, tx, ty, r, Hex(0x1B4F22), Hex(0x2D7A31), Hex(0x50A83F), Hex(0x88D957), ink);
                }
                else if (mapId == 2)
                {
                    if (i % 3 == 0) DrawRock45(px, tx, ty, r - 3, cliffHi, cliffLt, cliffDk, ink);
                    else if (i % 4 == 1) DrawPineTree(px, tx, ty, r, Hex(0x8A481A), Hex(0xBF6B28), Hex(0xE89B42), ink);
                    else DrawPineTree(px, tx, ty, r, Hex(0x4A6324), Hex(0x788F34), Hex(0xBFA840), ink);
                }
                else if (mapId == 3)
                {
                    if (i % 4 == 0) DrawRock45(px, tx, ty, r - 3, Color.white, cliffLt, cliffDk, ink);
                    else DrawPineTree(px, tx, ty, r, Hex(0x2A5B73), Hex(0x5891AB), Color.white, ink);
                }
                else if (mapId == 4)
                {
                    if (i % 5 == 0) DrawRock45(px, tx, ty, r - 4, Hex(0x7A8C94), Hex(0x495B63), Hex(0x253238), ink);
                    else DrawBulbTree(px, tx, ty, r, Hex(0x16142E), Hex(0x2A2957), Hex(0x4B4987), Hex(0x7C79BF), ink);
                }
                else
                {
                    // Map 5: chi rai da nui lua & tinh the lua lon gon gang (KHONG rai cham cam nho!)
                    if (i % 5 == 0) DrawFireCrystal(px, tx, ty, ink);
                    else DrawRock45(px, tx, ty, r - 2, cliffHi, cliffLt, cliffDk, ink);
                }
            }

            // Map 4: Ve 2 cum cay tien canh o canh duoi SAU props de dung thu tu chieu sau Y (goc cay sau KHONG bao gio nhay len tan la truoc!)
            if (mapId == 4)
            {
                DrawGlowNest(px, 60, 126, Hex(0xE03131), Hex(0xFF922B), ink);
                DrawGlowNest(px, 558, 92, Hex(0xE03131), Hex(0xFF922B), ink);
                DrawThornyBriarCluster(px, 596, 62, 48, ink);
                DrawThornyBriarCluster(px, 164, 58, 54, ink);
            }

            // 6) Hoa dai nho tren nen co (BO han cham lua roi rac tren Map 5!)
            if (mapId != 5)
            {
                Color[] flowers = { Color.white, Hex(0xFFD43B), Hex(0xFF8FAB), Hex(0x74C0FC) };
                for (int i = 0; i < 120; i++)
                {
                    int fx = rng.Next(12, MapW - 12), fy = rng.Next(12, MapH - 12);
                    float ign;
                    if (DistToRoad(fx, fy, out ign) < roadR + 8f) continue;
                    Color fc = mapId == 4 ? Hex(0xB197FC) : flowers[rng.Next(flowers.Length)];
                    PutM(px, fx, fy, fc);
                    PutM(px, fx + 1, fy, fc);
                }
            }

            // 7) Ve 1..2 Diem Thu Thanh (Vong da Vuong Mien + 2 Co Xanh Hoang Gia)
            for (int d = 0; d < def.DefensePoints.Length; d++)
            {
                int dx = (int)(def.DefensePoints[d][0] * MapW);
                int dy = (int)(def.DefensePoints[d][1] * MapH);
                DrawCrownDefenseGoal(px, dx, dy, ink);
            }

            // (Da bo han cuc danh dau dau lau o cua sinh quai — duong di vuot thang ra ngoai mep man hinh!)

            // 9) Bong nen nhe duoi 8 bai dat thap
            for (int s = 0; s < def.SlotAnchors.Length; s++)
            {
                int sx = (int)(def.SlotAnchors[s][0] * MapW);
                int sy = (int)(def.SlotAnchors[s][1] * MapH) - 2;
                for (int dy = -15; dy <= 15; dy++)
                    for (int dx = -25; dx <= 25; dx++)
                        if (dx * dx / 625f + dy * dy / 225f <= 1f)
                            BlendM(px, sx + dx, sy + dy, new Color(0.05f, 0.08f, 0.06f, 0.25f));
            }

            Sprite sp = BuildSprite(MapW, MapH, px);
            Cache[key] = sp;
            return sp;
        }

        /// <summary>Bai dat dat thap 48x48 theo tung Map trong 5 Map (vang/nau/tuyet/xam reu/da nui lua).</summary>
        public static Sprite SlotPadForMap(int mapId, bool unlocked)
        {
            mapId = Mathf.Clamp(mapId, 1, GameBalance.TotalMaps);
            string key = "ew_pad_" + mapId + (unlocked ? "_o" : "_l");
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 48;
            var px = new Color32[N * N];
            Color ink = Hex(0x211926);

            Color edge, mid, hi;
            if (!unlocked)
            {
                edge = Hex(0x4C4A52); mid = Hex(0x72707A); hi = Hex(0x8D8B96);
            }
            else if (mapId == 1) { edge = Hex(0xB38B3A); mid = Hex(0xE8C85A); hi = Hex(0xF8E28A); }
            else if (mapId == 2) { edge = Hex(0x7D5C34); mid = Hex(0xBA935C); hi = Hex(0xD9B37A); }
            else if (mapId == 3) { edge = Hex(0x7A93A6); mid = Hex(0xC2D4E0); hi = Hex(0xE6F2FA); }
            else if (mapId == 4) { edge = Hex(0x526466); mid = Hex(0x8FA3A1); hi = Hex(0xB5C9C6); }
            else { edge = Hex(0x696875); mid = Hex(0xABAAB8); hi = Hex(0xD2D1DE); }

            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++)
                {
                    float dx = (x - 24f) / 21f;
                    float dy = (y - 19f) / 12.5f;
                    float r = dx * dx + dy * dy;
                    if (r > 1.0f) continue;
                    if (r > 0.85f) px[y * N + x] = ink;
                    else if (r > 0.68f) px[y * N + x] = edge;
                    else if (dy > 0.1f && dx < 0.25f) px[y * N + x] = hi;
                    else px[y * N + x] = mid;
                }
            }

            // Bien go nho cam giua bai (y het Empire Warriors!) hoac hang rao khoa
            if (unlocked)
            {
                for (int y = 17; y <= 25; y++) for (int x = 23; x <= 25; x++) px[y * N + x] = Hex(0x7A4720);
                for (int y = 24; y <= 31; y++)
                    for (int x = 18; x <= 30; x++)
                        px[y * N + x] = (x == 18 || x == 30 || y == 24 || y == 31) ? ink : Hex(0xF2D399);
                for (int x = 21; x <= 27; x++) px[27 * N + x] = Hex(0x7A4720);
                for (int y = 26; y <= 29; y++) px[y * N + 24] = Hex(0x7A4720);
            }
            else
            {
                for (int i = -10; i <= 10; i++)
                {
                    int x1 = 24 + i, y1 = 19 + i / 2;
                    int y2 = 19 - i / 2;
                    px[y1 * N + x1] = Hex(0x4A2E1A);
                    px[(y1 + 1) * N + x1] = Hex(0x7A4B28);
                    px[y2 * N + x1] = Hex(0x4A2E1A);
                    px[(y2 + 1) * N + x1] = Hex(0x7A4B28);
                }
            }

            Sprite sp = BuildSprite(N, N, px);
            Cache[key] = sp;
            return sp;
        }

        // =====================================================================
        // BO ICON PIXEL-ART 24x24 CHO NUT NEN DEN (THEO ANH 8 EMPIRE WARRIORS!)
        // =====================================================================
        public static Sprite IconUpdateHammer()
        {
            return BuildIcon("ico_update_hammer", new[]
            {
                "........................",
                "........kkkkkkkk........",
                ".......kssssssssk.......",
                "......kswwwwwwsssk......",
                "......kssssssssssk......",
                "......kssaaaaaaask......",
                "......kggggggggggk......",
                ".......kggggggggk.......",
                "........kkkbbkkk........",
                "..........kbbk..........",
                "..........kbbk..........",
                "..........kbbk..........",
                "..........kbbk..........",
                "..........kbbk..........",
                "..........kbbk..........",
                "..........kbbk..........",
                "..........kbbk..........",
                ".........kggggk.........",
                ".........kggggk.........",
                "..........kkkk..........",
                "........................",
                "........................",
                "........................",
                "........................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x18141E) }, { 's', Hex(0xB8C4D4) }, { 'w', Color.white },
                { 'a', Hex(0x6E7B8B) }, { 'g', Hex(0xF5B928) }, { 'b', Hex(0xA66230) },
            });
        }

        public static Sprite IconHeroHelmet()
        {
            return BuildIcon("ico_hero_helmet", new[]
            {
                "........................",
                ".........kkkkkk.........",
                "........krrrrrrk........",
                ".......krryyyrrrk.......",
                ".......kkggggggkk.......",
                "......kggyyyyyyggk......",
                ".....kggssssssssggk.....",
                ".....kgswwsssssssgk.....",
                ".....kgssssssssssgk.....",
                ".....kgsaaakkaaasgk.....",
                ".....kgsaaakkaaasgk.....",
                ".....kggssskksssggk.....",
                ".....kggssskksssggk.....",
                "......kgssskksssgk......",
                "......kgaaakkkaagk......",
                "......kggsskkssggk......",
                ".......kggkkkkggk.......",
                "........kkggggkk........",
                "..........kkkk..........",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x18141E) }, { 'r', Hex(0xE03131) }, { 'y', Hex(0xFFE066) },
                { 'g', Hex(0xF5B928) }, { 's', Hex(0xCFD8E3) }, { 'w', Color.white },
                { 'a', Hex(0x7B8794) },
            });
        }

        public static Sprite IconShopStall()
        {
            return BuildIcon("ico_shop_stall", new[]
            {
                "........................",
                "....kkkkkkkkkkkkkkkk....",
                "...kyyyrrryyyrrryyyyk...",
                "..kyyyrrrryyyrrrryyyyk..",
                "..krrryyyyrrryyyyrrrrk..",
                "..kkkkkkkkkkkkkkkkkkkk..",
                "...kbbk..kppppk..kbbk...",
                "...kbbk.kplwwppk.kbbk...",
                "...kbbk.kppppddk.kbbk...",
                "...kbbk..kppddk..kbbk...",
                "...kbbk...kddk...kbbk...",
                "..kggggggggggggggggggk..",
                "..kbbbbbbbbbbbbbbbbbbk..",
                "..kbbbbbggggggggbbbbbk..",
                "..kbbbbbgddddddgbbbbbk..",
                "..kbbbbbgddddddgbbbbbk..",
                "..kbbbbbbbbbbbbbbbbbbk..",
                "..kkkkkkkkkkkkkkkkkkkk..",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x18141E) }, { 'y', Hex(0xFFD43B) }, { 'r', Hex(0xE03131) },
                { 'b', Hex(0xA66230) }, { 'g', Hex(0xF5B928) }, { 'd', Hex(0x5E3418) },
                { 'p', Hex(0xAE3EC9) }, { 'l', Hex(0xF3D9FA) }, { 'w', Color.white },
            });
        }

        public static Sprite IconSettingsGear()
        {
            return BuildIcon("ico_settings_gear", new[]
            {
                "........................",
                ".........kkkkkk.........",
                ".........kssssk.........",
                "....kkk..kssssk..kkk....",
                "...kssskkksssskkksssk...",
                "...ksswwssssssssssssk...",
                "....kssssssssssssssk....",
                "....ksssaaakkaaasssk....",
                "..kkksaaak....kaaaskkk..",
                "..ksssaak......kaasssk..",
                "..ksssaak......kaasssk..",
                "..ksssaak......kaasssk..",
                "..ksssaak......kaasssk..",
                "..kkksaaak....kaaaskkk..",
                "....ksssaaakkaaasssk....",
                "....kssssssssssssssk....",
                "...ksssssaaaaaaassssk...",
                "...kssskkksssskkksssk...",
                "....kkk..kssssk..kkk....",
                ".........kssssk.........",
                ".........kkkkkk.........",
                "........................",
                "........................",
                "........................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x18141E) }, { 's', Hex(0xCFD8E3) }, { 'w', Color.white }, { 'a', Hex(0x7B8794) },
            });
        }

        public static Sprite IconHeart()
        {
            return BuildIcon("ico_heart", new[]
            {
                "........................",
                "........................",
                "....kkkkk......kkkkk....",
                "...krrrrrk....krrrrrk...",
                "..krwwrrrrk..krrrrrrrk..",
                "..krwwrrrrrkkrrmmmmmrk..",
                "..krrrrrrrrrrmmmmmmmrk..",
                "..krrrrrrrrrmmmmmmmmrk..",
                "...krrrrrrrmmmmmmmmrk...",
                "....krrrrrmmmmmmmmrk....",
                ".....krrrmmmmmmmmrk.....",
                "......krrmmmmmmmrk......",
                ".......krmmmmmmrk.......",
                "........kmmmmmrk........",
                ".........kmmmrk.........",
                "..........kmrk..........",
                "...........kk...........",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x2B0C14) }, { 'r', Hex(0xFF3B3B) }, { 'm', Hex(0xC91A2A) }, { 'w', Color.white },
            });
        }

        public static Sprite IconSkull()
        {
            return BuildIcon("ico_skull", new[]
            {
                "........................",
                ".......kkkkkkkkkk.......",
                ".....kkwwwwwwwwwwkk.....",
                "....kwwwwwwwwwwwwwwk....",
                "...kwwwwwwwwwwwwwwwwk...",
                "...kwwwwwwwwwwwwwwwwk...",
                "...kwwkkkkwwwwkkkkwwk...",
                "...kwwkkkkwwwwkkkkwwk...",
                "...kwwkkkkwwwwkkkkwwk...",
                "...kwwwwwwwkkwwwwwwwk...",
                "....kwwwwwwkkwwwwwwk....",
                ".....kkwwwwwwwwwwkk.....",
                "......ksswwsswwssk......",
                "......ksskksskkssk......",
                "......ksskksskkssk......",
                ".......kkkkkkkkkk.......",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x18141E) }, { 'w', Color.white }, { 's', Hex(0xCED4DA) },
            });
        }

        public static Sprite IconPurpleGem()
        {
            return BuildIcon("ico_purple_gem", new[]
            {
                "........................",
                ".........kkkkkk.........",
                ".......kkllllppkk.......",
                "......kllwwllppppk......",
                ".....klwwllllppppdk.....",
                ".....kllllppppppddk.....",
                ".....kllppppppppddk.....",
                ".....kllppppppppddk.....",
                ".....kpppppppppdddk.....",
                ".....kppppppppddddk.....",
                ".....kpppppppdddddk.....",
                ".....kppppppddddddk.....",
                "......kppppddddddk......",
                ".......kkppddddkk.......",
                ".........kkkkkk.........",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x280E40) }, { 'w', Color.white }, { 'l', Hex(0xE599F7) },
                { 'p', Hex(0xAE3EC9) }, { 'd', Hex(0x701A8C) },
            });
        }

        public static Sprite IconCrown()
        {
            return BuildIcon("ico_crown", new[]
            {
                "........................",
                "........................",
                "...........kk...........",
                "...kk.....kggk.....kk...",
                "..kggk...kgyygk...kggk..",
                "..kggk...kgyygk...kggk..",
                "...kggk..kggggk..kggk...",
                "...kgggk.kggggk.kgggk...",
                "...kggggkkggggkkggggk...",
                "...kgyyyyyyyyyyyyyygk...",
                "...kgggrrggbbggrrgggk...",
                "...kgggrrggbbggrrgggk...",
                "...kggggggggggggggggk...",
                "...kddddddddddddddddk...",
                "....kkkkkkkkkkkkkkkk....",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
                "........................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x24170A) }, { 'g', Hex(0xF5B928) }, { 'y', Hex(0xFFF3BF) },
                { 'd', Hex(0xB37400) }, { 'r', Hex(0xE03131) }, { 'b', Hex(0x339AF0) },
            });
        }

        static Sprite BuildIcon(string key, string[] rows, Dictionary<char, Color> palette)
        {
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;
            int h = rows.Length;
            int w = rows[0].Length;
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                string row = rows[h - 1 - y];
                for (int x = 0; x < w; x++)
                {
                    Color c;
                    if (palette.TryGetValue(row[x], out c)) px[y * w + x] = c;
                }
            }
            Sprite s = BuildSprite(w, h, px);
            Cache[key] = s;
            return s;
        }

        // =====================================================================
        // Props moi truong 3/4 (Cay, Vach da, Ho Lava, O nhen, Vong Vuong Mien)
        // =====================================================================
        static void PutM(Color32[] px, int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= MapW || y >= MapH) return;
            px[y * MapW + x] = c;
        }

        static void BlendM(Color32[] px, int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= MapW || y >= MapH) return;
            int i = y * MapW + x;
            px[i] = Color.Lerp(px[i], c, c.a);
        }

        static void DrawBulbTree(Color32[] px, int cx, int baseY, int rad, Color dk, Color mid, Color lt, Color hi, Color ink)
        {
            for (int dy = -rad / 2; dy <= rad / 2; dy++)
                for (int dx = -rad; dx <= rad; dx++)
                    if (dx * dx / (float)(rad * rad) + dy * dy / (float)Mathf.Max(1, rad * rad / 4) <= 1f)
                        BlendM(px, cx + dx + 2, baseY + dy, new Color(0.05f, 0.08f, 0.06f, 0.36f));

            Color tr = Hex(0x7A4B26), trD = Hex(0x472A14);
            for (int dy = 0; dy <= rad / 2 + 2; dy++)
            {
                PutM(px, cx - 2, baseY + dy, ink);
                PutM(px, cx - 1, baseY + dy, tr);
                PutM(px, cx, baseY + dy, tr);
                PutM(px, cx + 1, baseY + dy, trD);
                PutM(px, cx + 2, baseY + dy, ink);
            }
            int cy = baseY + rad + 2;
            int[] ox = { 0, -rad * 5 / 9, rad * 5 / 9, 0 };
            int[] oy = { 0, -2, -2, rad / 3 };
            float[] rr = { rad * 0.85f, rad * 0.65f, rad * 0.62f, rad * 0.68f };
            for (int k = 0; k < 4; k++)
            {
                int ir = Mathf.CeilToInt(rr[k] + 1.5f);
                float r2 = (rr[k] + 1.2f) * (rr[k] + 1.2f);
                for (int dy = -ir; dy <= ir; dy++)
                    for (int dx = -ir; dx <= ir; dx++)
                        if (dx * dx + dy * dy <= r2) PutM(px, cx + ox[k] + dx, cy + oy[k] + dy, ink);
            }
            for (int k = 0; k < 4; k++)
            {
                int ir = Mathf.CeilToInt(rr[k]);
                float r2 = rr[k] * rr[k];
                for (int dy = -ir; dy <= ir; dy++)
                    for (int dx = -ir; dx <= ir; dx++)
                    {
                        if (dx * dx + dy * dy > r2) continue;
                        float lit = (dy + oy[k]) / (float)Mathf.Max(1, rad) * 0.65f - (dx + ox[k]) / (float)Mathf.Max(1, rad) * 0.4f;
                        PutM(px, cx + ox[k] + dx, cy + oy[k] + dy, lit > 0.35f ? hi : (lit > 0.05f ? lt : (lit > -0.3f ? mid : dk)));
                    }
            }
        }

        static void DrawPineTree(Color32[] px, int cx, int baseY, int rad, Color dk, Color mid, Color hi, Color ink)
        {
            for (int dy = -3; dy <= 3; dy++)
                for (int dx = -rad; dx <= rad; dx++)
                    if (dx * dx + dy * dy * 4 <= rad * rad) BlendM(px, cx + dx + 2, baseY + dy, new Color(0f, 0f, 0f, 0.30f));
            for (int dy = 0; dy <= 4; dy++) { PutM(px, cx - 1, baseY + dy, Hex(0x5E3A1E)); PutM(px, cx, baseY + dy, Hex(0x5E3A1E)); }
            for (int layer = 0; layer < 3; layer++)
            {
                int y0 = baseY + 3 + layer * 4;
                int w0 = rad - layer * 2;
                for (int dy = 0; dy <= w0; dy++)
                {
                    int hw = Mathf.Max(0, w0 - dy);
                    for (int dx = -hw - 1; dx <= hw + 1; dx++)
                    {
                        if (Mathf.Abs(dx) == hw + 1 || dy == 0) PutM(px, cx + dx, y0 + dy, ink);
                        else PutM(px, cx + dx, y0 + dy, dx < -hw / 3 ? hi : (dx > hw / 3 ? dk : mid));
                    }
                }
            }
        }

        static void DrawRockCluster(Color32[] px, int cx, int cy, int rad, Color lt, Color dk, Color ink)
        {
            for (int dy = -rad; dy <= rad; dy++)
                for (int dx = -rad; dx <= rad; dx++)
                {
                    float e = (dx * dx) / (float)(rad * rad) + (dy * dy) / (float)Mathf.Max(1, (rad * rad * 6) / 10);
                    if (e > 1.0f) continue;
                    if (e > 0.84f) PutM(px, cx + dx, cy + dy, ink);
                    else PutM(px, cx + dx, cy + dy, (dy > dx * 0.4f) ? lt : dk);
                }
        }

        static void DrawSnowCliff(Color32[] px, int cx, int cy, int rad, Color lt, Color dk, Color ink)
        {
            DrawRockCluster(px, cx, cy, rad, lt, dk, ink);
            for (int dy = rad / 4; dy <= rad; dy++)
                for (int dx = -rad + 2; dx <= rad - 2; dx++)
                {
                    float e = (dx * dx) / (float)(rad * rad) + (dy * dy) / (float)Mathf.Max(1, (rad * rad * 6) / 10);
                    if (e < 0.80f) PutM(px, cx + dx, cy + dy, Color.white);
                }
        }

        static void DrawGlowNest(Color32[] px, int cx, int cy, Color outer, Color core, Color ink)
        {
            for (int dy = -7; dy <= 7; dy++)
                for (int dx = -9; dx <= 9; dx++)
                {
                    float e = dx * dx / 81f + dy * dy / 49f;
                    if (e > 1f) continue;
                    if (e > 0.78f) PutM(px, cx + dx, cy + dy, ink);
                    else if (e > 0.35f) PutM(px, cx + dx, cy + dy, outer);
                    else PutM(px, cx + dx, cy + dy, core);
                }
        }

        static void DrawLavaPool(Color32[] px, int cx, int cy, int rx, int ry, Color ink)
        {
            for (int dy = -ry; dy <= ry; dy++)
                for (int dx = -rx; dx <= rx; dx++)
                {
                    float e = (dx * dx) / (float)(rx * rx) + (dy * dy) / (float)(ry * ry);
                    if (e > 1f) continue;
                    if (e > 0.84f) PutM(px, cx + dx, cy + dy, ink);
                    else if (e > 0.55f) PutM(px, cx + dx, cy + dy, Hex(0xFF4D00));
                    else if (e > 0.25f) PutM(px, cx + dx, cy + dy, Hex(0xFF922B));
                    else PutM(px, cx + dx, cy + dy, Hex(0xFFE066));
                }
        }

        static void DrawSpiderWebNest(Color32[] px, int cx, int cy, int rad, Color ink)
        {
            for (int dy = -rad * 2 / 3; dy <= rad * 2 / 3; dy++)
                for (int dx = -rad; dx <= rad; dx++)
                {
                    float e = (dx * dx) / (float)(rad * rad) + (dy * dy) / (float)Mathf.Max(1, (rad * rad * 4) / 9);
                    if (e > 1f) continue;
                    bool strand = (Mathf.Abs(dx) % 5 == 0) || (Mathf.Abs(dy) % 4 == 0) || (Mathf.Abs(dx - dy) % 7 == 0);
                    if (e > 0.88f) PutM(px, cx + dx, cy + dy, ink);
                    else PutM(px, cx + dx, cy + dy, strand ? Color.white : Hex(0x9CB3BC));
                }
        }

        static void DrawFountain(Color32[] px, int cx, int cy, Color ink)
        {
            for (int dy = -11; dy <= 11; dy++)
                for (int dx = -15; dx <= 15; dx++)
                {
                    float e = dx * dx / 225f + dy * dy / 121f;
                    if (e > 1f) continue;
                    if (e > 0.84f) PutM(px, cx + dx, cy + dy, ink);
                    else if (e > 0.55f) PutM(px, cx + dx, cy + dy, Hex(0xDCE4DC));
                    else PutM(px, cx + dx, cy + dy, Hex(0x339AF0));
                }
            for (int y = cy; y <= cy + 14; y++)
                for (int x = cx - 4; x <= cx + 4; x++)
                    PutM(px, x, y, (Mathf.Abs(x - cx) == 4 || y == cy + 14) ? ink : Hex(0xECEFE8));
        }

        static void DrawCrownDefenseGoal(Color32[] px, int cx, int cy, Color ink)
        {
            // Vong da Vuong Mien + Co Xanh Hoang Gia (y het Anh 4, 6, 7!)
            for (int dy = -10; dy <= 10; dy++)
                for (int dx = -14; dx <= 14; dx++)
                {
                    float e = dx * dx / 196f + dy * dy / 100f;
                    if (e > 1f) continue;
                    if (e > 0.82f) PutM(px, cx + dx, cy + dy, ink);
                    else if (e > 0.65f) PutM(px, cx + dx, cy + dy, Hex(0xB8C2CC));
                    else PutM(px, cx + dx, cy + dy, Hex(0xE2E8F0));
                }
            // Co xanh hoang gia cam phia tren vong da
            for (int y = cy + 6; y <= cy + 22; y++) PutM(px, cx, y, Hex(0x5E3A1E));
            for (int y = cy + 12; y <= cy + 21; y++)
                for (int x = cx - 5; x <= cx + 5; x++)
                    PutM(px, x, y, (Mathf.Abs(x - cx) == 5 || y == cy + 21) ? ink : (y == cy + 16 ? Hex(0xFFD43B) : Hex(0x22B8CF)));
        }

        static void DiskM(Color32[] px, float cx, float cy, float rx, float ry, Color c)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 1));
            int x1 = Mathf.Min(MapW - 1, Mathf.CeilToInt(cx + rx + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 1));
            int y1 = Mathf.Min(MapH - 1, Mathf.CeilToInt(cy + ry + 1));
            bool blend = c.a < 0.99f;
            for (int y = y0; y <= y1; y++)
                for (int x = x0; x <= x1; x++)
                {
                    float dx = (x - cx) / rx, dy = (y - cy) / ry;
                    if (dx * dx + dy * dy <= 1f)
                    {
                        if (blend) BlendM(px, x, y, c);
                        else PutM(px, x, y, c);
                    }
                }
        }

        static void DrawGrandWhiteCastle(Color32[] px, int cx, int cy, Color ink)
        {
            // Bong do 45 do duoi thanh
            for (int dy = -40; dy <= 34; dy++)
                for (int dx = -68; dx <= 68; dx++)
                    if (dx * dx / 4624f + dy * dy / 1444f <= 1f)
                        BlendM(px, cx + dx + 6, cy + dy - 4, new Color(0.05f, 0.08f, 0.06f, 0.32f));

            // Hao nuoc xanh bao quanh thanh (co bot nuoc sang nhu Anh 1!)
            DiskM(px, cx - 6, cy + 12, 68f, 44f, ink);
            DiskM(px, cx - 6, cy + 12, 65f, 41f, Hex(0x227EC7));
            DiskM(px, cx - 6, cy + 14, 59f, 35f, Hex(0x3CA1ED));
            DiskM(px, cx - 6, cy + 16, 54f, 31f, Hex(0x74C0FC));

            // Tuong thanh da trang sang 45 do (2 tang)
            DiskM(px, cx - 14, cy + 24, 54f, 36f, ink);
            DiskM(px, cx - 14, cy + 24, 51f, 33f, Hex(0xB8C2BA));
            DiskM(px, cx - 16, cy + 29, 46f, 28f, Hex(0xDFE6DC));
            DiskM(px, cx - 18, cy + 33, 40f, 22f, Hex(0xF3F6EE));

            // Cau da cong ra duong (co lan can da 2 ben!)
            for (int i = 0; i < 34; i++)
            {
                int bx = cx - 8 + i;
                int by = cy + 10 - (i * 2) / 5;
                for (int j = -11; j <= 11; j++)
                {
                    Color bc = (Mathf.Abs(j) >= 10) ? ink : (Mathf.Abs(j) >= 8 ? Hex(0xECEFE8) : ((i % 6 == 0) ? Hex(0xB5BDB6) : Hex(0xD8DFD4)));
                    PutM(px, bx, by + j, bc);
                }
            }

            // Cong vom toi + 2 la co xanh vien vang
            DiskM(px, cx - 22, cy + 26, 15f, 14f, ink);
            DiskM(px, cx - 22, cy + 26, 13f, 12f, Hex(0x28201C));
            for (int y = cy + 10; y <= cy + 40; y++)
                for (int x = cx - 44; x <= cx - 35; x++)
                    PutM(px, x, y, (x == cx - 44 || x == cx - 35 || y == cy + 10) ? Hex(0xFFD43B) : Hex(0x2B6CB0));
            for (int y = cy + 22; y <= cy + 48; y++)
                for (int x = cx - 4; x <= cx + 5; x++)
                    PutM(px, x, y, (x == cx - 4 || x == cx + 5 || y == cy + 22) ? Hex(0xFFD43B) : Hex(0x2B6CB0));
        }

        static void DrawAngelFountain(Color32[] px, int cx, int cy, Color ink)
        {
            // Ho da tron + nuoc xanh + vien vang + tuong thien than trang 45 do (Anh 1!)
            DiskM(px, cx + 2, cy - 2, 24f, 16f, new Color(0.05f, 0.08f, 0.06f, 0.30f));
            DiskM(px, cx, cy, 22f, 15f, ink);
            DiskM(px, cx, cy, 20f, 13f, Hex(0xC6D0C8));
            DiskM(px, cx, cy + 1, 16f, 10f, Hex(0x2B8CD6));
            DiskM(px, cx, cy + 2, 12f, 7f, Hex(0x66C2FF));
            // 4 dau tru vang quanh ho
            DiskM(px, cx - 14, cy, 3.5f, 3f, Hex(0xF5B928));
            DiskM(px, cx + 14, cy, 3.5f, 3f, Hex(0xF5B928));
            DiskM(px, cx, cy - 9, 3.5f, 3f, Hex(0xF5B928));
            // Tuong thien than co canh trang
            for (int y = cy; y <= cy + 22; y++)
            {
                int hw = y > cy + 14 ? 4 : (y > cy + 6 ? 6 : 5);
                for (int dx = -hw; dx <= hw; dx++)
                    PutM(px, cx + dx, y, (Mathf.Abs(dx) == hw || y == cy + 22) ? ink : (dx < 0 ? Color.white : Hex(0xC8D0CC)));
            }
            // Doi canh thien than
            DiskM(px, cx - 6, cy + 16, 4f, 6f, Hex(0xECEFE8));
            DiskM(px, cx + 6, cy + 16, 4f, 6f, Hex(0xC8D0CC));
            DiskM(px, cx, cy + 24, 3f, 2f, Hex(0xFFE066)); // vong hao quang
        }

        static void DrawLogPileAndSheep(Color32[] px, int cx, int cy, Color ink)
        {
            // Dong khuc go xep chong 45 do
            for (int k = 0; k < 5; k++)
            {
                int lx = cx + (k % 3) * 6, ly = cy + (k / 3) * 4;
                DiskM(px, lx, ly, 8f, 3.5f, ink);
                DiskM(px, lx, ly, 6.8f, 2.4f, Hex(0x9C5E2D));
                DiskM(px, lx - 5, ly, 2.4f, 2.2f, Hex(0xE8C178));
            }
            // 3 con cuu trang dau den ngo nghinh (Anh 1!)
            int[] sx = { cx + 26, cx + 44, cx + 36 };
            int[] sy = { cy + 14, cy + 8, cy - 6 };
            for (int i = 0; i < 3; i++)
            {
                DiskM(px, sx[i], sy[i], 6.5f, 4.5f, ink);
                DiskM(px, sx[i], sy[i], 5.2f, 3.3f, Color.white);
                DiskM(px, sx[i] - 5, sy[i] - 1, 2.2f, 2.0f, Hex(0x2B2420));
            }
        }

        static void DrawFence(Color32[] px, int x0, int y0, int posts, Color ink)
        {
            for (int i = 0; i < posts; i++)
            {
                int px0 = x0 + i * 9;
                for (int y = y0; y <= y0 + 8; y++)
                {
                    PutM(px, px0 - 1, y, ink); PutM(px, px0, y, Hex(0xC9884B)); PutM(px, px0 + 1, y, Hex(0x7A4720)); PutM(px, px0 + 2, y, ink);
                }
                if (i < posts - 1)
                    for (int dx = 2; dx < 8; dx++)
                    {
                        PutM(px, px0 + dx, y0 + 3, Hex(0xB8763C)); PutM(px, px0 + dx, y0 + 6, Hex(0xD99B5A));
                    }
            }
        }

        /// <summary>Ngon nui da 45 do DUNG VUNG voi song nui goc canh, vai da 2 ben va chan nui cong hoa vao nen dat (KHONG bi nam bet!).</summary>
        static void DrawMountainPeak(Color32[] px, int cx, int baseY, int halfW, int height, Color hi, Color mid, Color dk, bool snowCap, Color ink)
        {
            // Bong do chan nui mem mai om vao mat dat (khong ve vach ngang cung!)
            DiskM(px, cx + 4, baseY, halfW * 1.05f, halfW * 0.24f, new Color(0.05f, 0.06f, 0.09f, 0.28f));

            // Ve dinh chinh + 2 vai nui phu 2 ben de nui co khoi 3D dung vung!
            for (int dy = -6; dy <= height; dy++)
            {
                float frac = Mathf.Clamp01(1f - Mathf.Max(0, dy) / (float)Mathf.Max(1, height));
                // Do doc hoi loe ra o chan nui (concave foothill!) de tao cam giac nui moc tu mat dat len
                float flare = Mathf.Pow(frac, 0.82f);
                int hw = Mathf.RoundToInt(halfW * flare);
                int ridge = Mathf.RoundToInt(Mathf.Sin(dy * 0.14f + cx * 0.05f) * 3.5f * frac);

                for (int dx = -hw - 1; dx <= hw + 1; dx++)
                {
                    int x = cx + dx, y = baseY + dy;
                    // Duong chan nui uon luon tu nhien theo song da -> hoa thang vao nen dat, KHONG cat ngang thang!
                    float skirt = Mathf.Sin(dx * 0.22f + cx) * 3.2f + Mathf.Cos(dx * 0.11f) * 2.4f - (dx * dx) / (float)Mathf.Max(1, halfW * halfW) * 5f;
                    if (dy < skirt) continue;

                    bool sideEdge = Mathf.Abs(dx) >= hw || dy == height;
                    if (sideEdge)
                    {
                        PutM(px, x, y, ink);
                    }
                    else if (snowCap && dy > height * 0.56f + Mathf.Sin(dx * 0.28f) * 5f)
                    {
                        PutM(px, x, y, dx < ridge ? Color.white : Hex(0xCFE6F5));
                    }
                    else
                    {
                        // Khe da doc goc canh + phan quang tren-trai / bong toi duoi-phai
                        bool cragLine = Mathf.Abs(dx - ridge) <= 1 && dy > 6;
                        Color col = cragLine ? dk : (dx < ridge - hw / 6 ? hi : (dx > ridge + hw / 6 ? dk : mid));
                        // Chan nui hoi blend nhe voi bong dat de hoa quyen tu nhien
                        if (dy < skirt + 4f) BlendM(px, x, y, new Color(col.r, col.g, col.b, 0.78f));
                        else PutM(px, x, y, col);
                    }
                }
            }
            // Them 2 khoi da chan nui nho 2 ben de dinh chat ngon nui vao dia hinh!
            DrawRock45(px, cx - halfW / 2, baseY + 2, Mathf.Max(5, halfW / 5), hi, mid, dk, ink);
            DrawRock45(px, cx + halfW / 2, baseY + 1, Mathf.Max(5, halfW / 6), mid, dk, Hex(0x282C34), ink);
        }

        /// <summary>DAY VACH NUI BANG LIEN KHOI (MAP 3 - BAM SAT ANH MAU):
        /// Suon nui tuyet xa ben Phai + Vach da bang dung dung xien doc co khe tuyet ben Trai + 2 O cua hang go dong tuyet + 3 Thong tuyet chan nui!</summary>
        static void DrawFrozenCliffWall(Color32[] px, Color ink)
        {
            // 1) Dinh nui tuyet xa mo ao goc Tren-Phai (x = 340..640, y = 252..360)
            for (int x = 320; x < MapW; x++)
            {
                float hDist = 270f + Mathf.Sin(x * 0.025f) * 32f + Mathf.Abs(Mathf.Cos(x * 0.017f)) * 46f;
                for (int y = 248; y < MapH; y++)
                {
                    if (y > hDist)
                        PutM(px, x, y, Hex(0xDDEEF7)); // bau troi suong mu bang
                    else
                    {
                        float shade = Mathf.Sin(x * 0.04f - y * 0.03f);
                        PutM(px, x, y, shade > 0.1f ? Hex(0xECF7FD) : Hex(0xCBE2F0));
                    }
                }
            }

            // 2) Suon tuyet trang lon do thoai tu Tren-Giua xuong Phai (hoa lien mach voi mat tuyet!)
            for (int x = 240; x < MapW; x++)
            {
                float slopeTop = Mathf.Lerp(358f, 256f, Mathf.Clamp01((x - 240f) / 360f)) + Mathf.Sin(x * 0.03f) * 14f;
                float slopeBot = 250f + Mathf.Sin(x * 0.022f) * 12f;
                for (int y = (int)slopeBot; y <= Mathf.Min(MapH - 1, (int)slopeTop); y++)
                {
                    bool driftLine = Mathf.Abs(y - (slopeBot + 8f + Mathf.Sin(x * 0.045f) * 6f)) < 1.3f;
                    PutM(px, x, y, driftLine ? Hex(0xA6C6DB) : (y > slopeBot + 14f ? Color.white : Hex(0xE8F5FC)));
                }
            }

            // 3) VACH NUI DA BANG DUNG DUNG LIEN KHOI (x = 0..410, y = 246..360, khe da xien tu tren-trai xuong duoi-phai!)
            int[] finBaseY = new int[420];
            for (int x = 0; x < 420; x++)
            {
                float fade = Mathf.Clamp01(1f - Mathf.Max(0, x - 330) / 85f);
                int jag = Mathf.RoundToInt(Mathf.Sin(x * 0.085f) * 10f + Mathf.Cos(x * 0.19f) * 6f);
                finBaseY[x] = 256 + jag + Mathf.RoundToInt((1f - fade) * 45f);
            }
            for (int x = 0; x < 415; x++)
            {
                int yBot = finBaseY[x];
                int yTop = x < 340 ? MapH - 1 : Mathf.Min(MapH - 1, 355 - (x - 340));
                if (yBot >= yTop) continue;

                // Bong do mem nhe cua chan vach nui xuong nen tuyet
                for (int sy = yBot - 7; sy < yBot; sy++)
                    BlendM(px, x, sy, new Color(0.45f, 0.62f, 0.74f, (sy - (yBot - 7)) / 7f * 0.45f));

                for (int y = yBot; y <= yTop; y++)
                {
                    // Khe da xien cheo (nhu anh mau!)
                    float slant = x + (y - yBot) * 0.32f;
                    int colIdx = Mathf.FloorToInt(slant / 18f);
                    float localF = (slant % 18f) / 18f;
                    bool isCrevasse = localF < 0.09f || y == yBot;
                    bool isSnowGully = (colIdx % 3 == 1) && (y > yBot + 18 + (colIdx * 7) % 24);
                    bool isTopSnow = y > yTop - 16 - Mathf.RoundToInt(Mathf.Sin(x * 0.11f) * 8f);

                    Color c;
                    if (isCrevasse && y > yBot + 1) c = Hex(0x3A4E61);
                    else if (y == yBot) c = Hex(0x465D73);
                    else if (isTopSnow || isSnowGully) c = (localF < 0.45f) ? Color.white : Hex(0xD4E8F5);
                    else c = (localF < 0.35f) ? Hex(0xB4C8D8) : (localF > 0.72f ? Hex(0x526A80) : Hex(0x829BB0));
                    PutM(px, x, y, c);
                }
            }

            // 4) 2 O CUA HANG GO KHUNG THANG DUNG CO TUYET DONG DUOI BO (y het Anh mau!)
            int[] ax = { 132, 232 };
            int[] ay = { 286, 290 };
            for (int k = 0; k < 2; k++)
            {
                int cx = ax[k], cy = ay[k];
                for (int y = cy; y <= cy + 40; y++)
                {
                    int slant = (y - cy) / 7; // hoi nghieng nhe theo mat vach nui!
                    for (int dx = -12; dx <= 12; dx++)
                    {
                        int px0 = cx + dx - slant;
                        bool outer = Mathf.Abs(dx) == 12 || y == cy || y == cy + 40;
                        bool frame = Mathf.Abs(dx) >= 8 || y >= cy + 35 || y <= cy + 4;
                        bool snowSill = (!frame && y <= cy + 12 + Mathf.RoundToInt(Mathf.Sin(dx * 0.6f) * 2f));
                        Color c = outer ? ink : (frame ? (dx < 0 ? Hex(0xB89C7A) : Hex(0x7A634A)) : (snowSill ? Color.white : (dx == 0 ? Hex(0x4D6073) : Hex(0x6D8296))));
                        PutM(px, px0, y, c);
                    }
                }
            }

            // 5) 3 Cay Thong Tuyet nho xinh dung ngay sat chan vach nui goc Tren-Trai (Anh mau!)
            DrawPineTree(px, 64, 248, 13, Hex(0x2B5E78), Hex(0x558EA8), Color.white, ink);
            DrawPineTree(px, 88, 240, 15, Hex(0x2B5E78), Hex(0x558EA8), Color.white, ink);
            DrawPineTree(px, 118, 246, 13, Hex(0x2B5E78), Hex(0x558EA8), Color.white, ink);
        }

        static void DrawGoldenRuin(Color32[] px, int cx, int cy, Color ink)
        {
            DiskM(px, cx, cy, 32f, 24f, ink);
            DiskM(px, cx, cy, 29f, 21f, Hex(0x9E9A8A));
            DiskM(px, cx - 4, cy + 4, 24f, 17f, Hex(0xCFCAB8));
            for (int dy = -12; dy <= 12; dy += 8)
                for (int dx = -22; dx <= 22; dx++)
                    if (dx * dx / 600f + dy * dy / 350f < 1f) PutM(px, cx + dx, cy + dy, Hex(0xD4AF37));
        }

        static void DrawIceSwirl(Color32[] px, int cx, int cy, Color ink)
        {
            DiskM(px, cx, cy, 13f, 8f, ink);
            DiskM(px, cx, cy, 11f, 6.5f, Hex(0xD8E8F2));
            DiskM(px, cx, cy + 1, 6f, 4f, Hex(0x339AF0));
            DiskM(px, cx, cy + 1, 3f, 2f, Color.white);
        }

        /// <summary>To Nhen Khong Lo KHONG VIEN DEN: to trang ban trong suot lan mem vao nen dat & duong + 6 ken to!</summary>
        static void DrawGiantSpiderNest(Color32[] px, int cx, int cy, int rad, Color ink)
        {
            // Lop mang to mem mai khong vien den -> hoa tu nhien vao ca nen rung lan con duong!
            for (int dy = -rad * 2 / 3; dy <= rad * 2 / 3; dy++)
                for (int dx = -rad; dx <= rad; dx++)
                {
                    float e = (dx * dx) / (float)(rad * rad) + (dy * dy) / (float)Mathf.Max(1, (rad * rad * 4) / 9);
                    if (e > 1f) continue;
                    float ang = Mathf.Atan2(dy, dx);
                    bool radial = Mathf.Abs(Mathf.Sin(ang * 7f)) < 0.14f;
                    bool ring = Mathf.Abs(Mathf.Sin(Mathf.Sqrt(e) * 14f)) < 0.22f;
                    float fade = Mathf.Clamp01(1f - e);
                    if (radial || ring)
                        BlendM(px, cx + dx, cy + dy, new Color(0.92f, 0.97f, 1f, fade * 0.85f));
                    else if (e < 0.62f)
                        BlendM(px, cx + dx, cy + dy, new Color(0.62f, 0.74f, 0.78f, (0.62f - e) * 0.95f));
                }
            // 6 ken to trang phinh tron co van to (vien xam xanh nhe, KHONG vien den cung!)
            int[] kx = { -15, 10, 0, -8, 15, 3 };
            int[] ky = { -5, -4, 6, 9, 5, -9 };
            Color softEdge = Hex(0x5A747E);
            for (int i = 0; i < 6; i++)
            {
                DiskM(px, cx + kx[i], cy + ky[i], 9.2f, 6.4f, softEdge);
                DiskM(px, cx + kx[i], cy + ky[i], 7.8f, 5.2f, Hex(0xC6DAE0));
                DiskM(px, cx + kx[i] - 2, cy + ky[i] + 1, 4.8f, 3.0f, Color.white);
            }
        }

        /// <summary>Cum tinh the lua hinh khoi da giac ruc sang tren de da den (khong bi vun!).</summary>
        static void DrawFireCrystal(Color32[] px, int cx, int cy, Color ink)
        {
            DiskM(px, cx, cy - 1, 13f, 5.5f, new Color(0.05f, 0.03f, 0.02f, 0.36f));
            DiskM(px, cx, cy, 11f, 5f, ink);
            DiskM(px, cx, cy, 9.5f, 3.8f, Hex(0x3B3845));
            int[] ox = { -6, 0, 6 };
            int[] hh = { 13, 21, 15 };
            int[] hw0 = { 3, 5, 4 };
            for (int k = 0; k < 3; k++)
            {
                int x0 = cx + ox[k], h = hh[k], wBase = hw0[k];
                for (int dy = 0; dy <= h; dy++)
                {
                    int hw = Mathf.Max(0, wBase - (dy * wBase) / h);
                    int lean = (k - 1) * (dy / 5);
                    for (int dx = -hw - 1; dx <= hw + 1; dx++)
                    {
                        bool edge = Mathf.Abs(dx) > hw || dy == h;
                        Color c = edge ? ink : (dx < 0 ? (dy > h / 2 ? Color.white : Hex(0xFFE066)) : (dy > h / 3 ? Hex(0xFF922B) : Hex(0xD93800)));
                        PutM(px, x0 + dx + lean, cy + dy, c);
                    }
                }
            }
        }

        static void DrawRock45(Color32[] px, int cx, int cy, int rad, Color hi, Color mid, Color dk, Color ink)
        {
            for (int dy = -rad / 2; dy <= rad / 2; dy++)
                for (int dx = -rad; dx <= rad; dx++)
                    if (dx * dx / (float)(rad * rad) + dy * dy / (float)Mathf.Max(1, rad * rad / 4) <= 1f)
                        BlendM(px, cx + dx + 3, cy + dy - 2, new Color(0.05f, 0.07f, 0.08f, 0.34f));
            for (int dy = -rad * 2 / 3; dy <= rad * 2 / 3; dy++)
                for (int dx = -rad; dx <= rad; dx++)
                {
                    float e = (dx * dx) / (float)(rad * rad) + (dy * dy) / (float)Mathf.Max(1, (rad * rad * 4) / 9);
                    if (e > 1f) continue;
                    if (e > 0.82f) PutM(px, cx + dx, cy + dy, ink);
                    else
                    {
                        float lit = dy * 0.7f - dx * 0.5f;
                        PutM(px, cx + dx, cy + dy, lit > rad * 0.15f ? hi : (lit < -rad * 0.15f ? dk : mid));
                    }
                }
        }

        static void DrawSpawnSkullMarker(Color32[] px, int cx, int cy, Color ink)
        {
            for (int dy = -10; dy <= 10; dy++)
                for (int dx = -10; dx <= 10; dx++)
                {
                    int r2 = dx * dx + dy * dy;
                    if (r2 > 100) continue;
                    if (r2 > 81) PutM(px, cx + dx, cy + dy, Color.white);
                    else if (r2 > 58) PutM(px, cx + dx, cy + dy, ink);
                    else
                    {
                        bool eye = (Mathf.Abs(dx) == 2 && dy == 1) || (dx == 0 && dy == -2);
                        PutM(px, cx + dx, cy + dy, eye ? ink : (r2 <= 24 ? Color.white : ink));
                    }
                }
        }

        // =====================================================================
        // CAC DIA DANH CHI TIET CAO THEO 10 ANH MAU EMPIRE WARRIORS (640x360)
        // =====================================================================
        /// <summary>Tam con song Map 1 theo do cao Y (dung chung cho Song, Cau Da, Cay Co Thu va vung tranh cay -> khop 100%!).</summary>
        static int RiverCenterX(int y)
        {
            float t = Mathf.Clamp01(y / 236f);
            return Mathf.RoundToInt(Mathf.Lerp(408f, 566f, t * t) + Mathf.Sin(t * Mathf.PI * 2f) * 14f);
        }

        static void DrawWindingRiver(Color32[] px, Color ink)
        {
            // Con song xanh uon luon chay lien mach len tan y=248 (KHONG ve hinh oval vien den cat ngang song!)
            for (int y = 0; y <= 248; y++)
            {
                int rx = RiverCenterX(Mathf.Min(y, 236));
                float taper = y > 224 ? Mathf.Clamp01(1f - (y - 224) / 28f) : 1f;
                int rw = Mathf.RoundToInt((30f + Mathf.Sin(y * 0.03f) * 4f) * (0.42f + 0.58f * taper));
                for (int dx = -rw - 5; dx <= rw + 5; dx++)
                {
                    int ad = Mathf.Abs(dx);
                    Color wc;
                    if (ad >= rw + 4) wc = Hex(0x3B5E28);       // bo co dam mem mai (KHONG vien den day!)
                    else if (ad >= rw + 1) wc = Hex(0xC99E48);  // bo cat vang ven song
                    else if (ad >= rw - 4) wc = Hex(0x8CE0FF);  // bot nuoc ven bo
                    else wc = (Hash((rx + dx) / 4, y / 3) % 9 == 0) ? Hex(0x66C2FF) : Hex(0x2B8CD6);
                    PutM(px, rx + dx, y, wc);
                }
            }
            // Da cuoi noi tren mat song (Anh 2!)
            int rx168 = RiverCenterX(168);
            DiskM(px, rx168 - 6, 168, 8f, 4.5f, ink); DiskM(px, rx168 - 6, 168, 6.2f, 3.2f, Hex(0xB8C2CC));
            DiskM(px, rx168 + 10, 160, 5.5f, 3.5f, ink); DiskM(px, rx168 + 10, 160, 4.0f, 2.4f, Hex(0xD8E0E8));
        }

        static void DrawCurvedStoneBridge(Color32[] px, int cx, int cy, Color ink)
        {
            // Cau da cong 1 nhip, RONG: noi bo TRAI (cx-62) qua bo PHAI (cx+62). Mat cau (phan di duoc) cao 2*deckHalf = 52px
            // de quai (lech lan ~10px + than quai ~16px) luon dung TREN mat cau, khong bao gio tut xuong nuoc.
            const int halfW = 62;
            const int deckHalf = 26;   // mat cau: dy -26..+26 quanh yMid
            const int railTop = 6;     // lan can tren day 6px
            const int vaultBot = 7;    // vom da mat duoi 7px
            DiskM(px, cx, cy - deckHalf - 6, halfW + 4f, 14f, new Color(0.04f, 0.09f, 0.14f, 0.42f));
            for (int dx = -halfW; dx <= halfW; dx++)
            {
                float arch = Mathf.Cos(dx / (float)halfW * Mathf.PI * 0.5f) * 7f;
                int yMid = cy + Mathf.RoundToInt(arch);
                for (int dy = -(deckHalf + vaultBot); dy <= deckHalf + railTop; dy++)
                {
                    Color c;
                    if (dy == -(deckHalf + vaultBot) || dy == deckHalf + railTop || Mathf.Abs(dx) >= halfW - 1) c = ink;
                    else if (dy >= deckHalf) c = Hex(0xA6B0A6); // lan can tren
                    else if (dy <= -deckHalf) c = Hex(0x788278); // vom da mat duoi cau
                    else if ((dx + halfW) % 20 == 0) c = Hex(0x9EA89E); // mach gach da
                    else c = dy > 0 ? Hex(0xD6DDD0) : Hex(0xBFC7BA);
                    PutM(px, cx + dx, yMid + dy, c);
                }
            }
            // 4 tru da o 4 goc cau, bam sat 2 ben bo dat
            DrawRock45(px, cx - halfW + 2, cy - deckHalf, 6, Hex(0xDDE3D8), Hex(0xA8B0A4), Hex(0x687066), ink);
            DrawRock45(px, cx + halfW - 2, cy - deckHalf, 6, Hex(0xDDE3D8), Hex(0xA8B0A4), Hex(0x687066), ink);
            DrawRock45(px, cx - halfW + 2, cy + deckHalf + railTop, 5, Hex(0xDDE3D8), Hex(0xA8B0A4), Hex(0x687066), ink);
            DrawRock45(px, cx + halfW - 2, cy + deckHalf + railTop, 5, Hex(0xDDE3D8), Hex(0xA8B0A4), Hex(0x687066), ink);
        }

        static void DrawStoneWatchtower(Color32[] px, int cx, int cy, Color ink)
        {
            // Thap canh da tron 45 do chi tiet cao: de da rong, tuong gach xep lop, lan can rang cua, cua go, duoc lua & co xanh!
            DiskM(px, cx + 5, cy - 10, 26f, 12f, new Color(0.05f, 0.08f, 0.05f, 0.36f));
            // Be da mong tron om sat mat co
            DiskM(px, cx, cy - 8, 19f, 8.5f, ink);
            DiskM(px, cx, cy - 8, 17f, 7.2f, Hex(0x88928C));
            DiskM(px, cx - 2, cy - 7, 14f, 5.5f, Hex(0xB4BEB8));
            // Than thap da xep gach 3/4 hoi thon len tren
            for (int y = cy - 7; y <= cy + 20; y++)
            {
                int dy = y - (cy - 7);
                int hw = 15 - dy / 10;
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = Mathf.Abs(dx) == hw;
                    bool mortar = (dy % 6 == 0) || (((dx + (dy / 6) * 5) & 7) == 0);
                    Color c = edge ? ink : (mortar ? Hex(0x707A74) : (dx < -4 ? Hex(0xE0E6DF) : (dx > 5 ? Hex(0x858F89) : Hex(0xB6C0BA))));
                    PutM(px, cx + dx, y, c);
                }
            }
            // Co go do tang tren (timber collar) + Dai gac da rong co 4 rang cua!
            for (int y = cy + 19; y <= cy + 23; y++)
                for (int dx = -15; dx <= 15; dx++)
                    PutM(px, cx + dx, y, (Mathf.Abs(dx) == 15) ? ink : (dx < 0 ? Hex(0x9C5E2D) : Hex(0x5E3418)));
            for (int y = cy + 23; y <= cy + 31; y++)
            {
                int hw = 18;
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool battlementGap = (y >= cy + 28) && ((Mathf.Abs(dx) % 9) < 3);
                    if (battlementGap) continue;
                    bool edge = Mathf.Abs(dx) == hw || y == cy + 31 || y == cy + 23;
                    Color c = edge ? ink : (dx < -5 ? Hex(0xE6ECE5) : (dx > 6 ? Hex(0x8C9690) : Hex(0xC2CCC6)));
                    PutM(px, cx + dx, y, c);
                }
            }
            // Cua vom go dong dinh + cua so nho + khien tron vang!
            DiskM(px, cx - 3, cy - 2, 5.5f, 7.5f, ink);
            DiskM(px, cx - 3, cy - 2, 4.0f, 6.0f, Hex(0x6E3E1C));
            PutM(px, cx - 1, cy - 2, Hex(0xFFD43B));
            DiskM(px, cx + 6, cy + 11, 2.5f, 3.5f, Hex(0x23282E));
            // Co hoang gia xanh vien vang bay nhe tren dinh
            for (int y = cy + 31; y <= cy + 48; y++) PutM(px, cx + 5, y, Hex(0x5E3418));
            for (int y = cy + 36; y <= cy + 46; y++)
                for (int x = cx + 6; x <= cx + 15; x++)
                    PutM(px, x, y, (y == cy + 36 || y == cy + 46 || x == cx + 15) ? ink : (y == cy + 41 ? Hex(0xFFD43B) : Hex(0x2B6CB0)));
            // Chau duoc lua cam soi sang ben canh cua thap
            DiskM(px, cx - 15, cy - 7, 5f, 4f, ink);
            DiskM(px, cx - 15, cy - 6, 4.2f, 4.5f, Hex(0xFF5400));
            DiskM(px, cx - 15, cy - 5, 2.4f, 2.8f, Hex(0xFFE066));
            // Bui co nho quanh chan thap de hoa vao nen dat
            for (int dx = -14; dx <= 14; dx += 7) { PutM(px, cx + dx, cy - 11, Hex(0x326E23)); PutM(px, cx + dx + 1, cy - 10, Hex(0x69B53E)); }
        }

        static void DrawCanvasTent(Color32[] px, int cx, int cy, Color ink)
        {
            DiskM(px, cx + 4, cy - 2, 24f, 10f, new Color(0.05f, 0.08f, 0.05f, 0.34f));
            for (int dy = 0; dy <= 28; dy++)
            {
                int hw = Mathf.RoundToInt(22f * (1f - dy / 29f));
                for (int dx = -hw - 1; dx <= hw + 1; dx++)
                {
                    Color c = (Mathf.Abs(dx) >= hw || dy == 0) ? ink : (dx < -2 ? Hex(0xE8DFCE) : (dx > 4 ? Hex(0x9E9584) : Hex(0xCFC6B4)));
                    PutM(px, cx + dx, cy + dy, c);
                }
            }
            // Cua leu toi + coc leu
            for (int dy = 0; dy <= 13; dy++)
                for (int dx = -5 + dy / 3; dx <= 5 - dy / 3; dx++)
                    PutM(px, cx + dx, cy + dy, Hex(0x3B2A1E));
        }

        static void DrawWoodenPalisade(Color32[] px, int x0, int y0, int x1, int y1, Color ink)
        {
            const int posts = 22;
            for (int i = 0; i <= posts; i++)
            {
                float t = i / (float)posts;
                int px0 = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
                int py0 = Mathf.RoundToInt(Mathf.Lerp(y0, y1, t));
                for (int dy = 0; dy <= 24; dy++)
                {
                    int hw = dy > 20 ? 1 : 3;
                    for (int dx = -hw; dx <= hw; dx++)
                    {
                        Color c = (Mathf.Abs(dx) == hw || dy == 24) ? ink : (dx < 0 ? Hex(0xC9884B) : Hex(0x7A4720));
                        PutM(px, px0 + dx, py0 + dy, c);
                    }
                }
            }
        }

        static void DrawArcheryTargets(Color32[] px, int cx, int cy, Color ink)
        {
            for (int k = 0; k < 2; k++)
            {
                int tx = cx + k * 20, ty = cy - k * 14;
                DiskM(px, tx, ty, 6f, 7f, ink);
                DiskM(px, tx, ty, 4.8f, 5.6f, Hex(0xE03131));
                DiskM(px, tx, ty, 3.0f, 3.6f, Color.white);
                DiskM(px, tx, ty, 1.5f, 1.8f, Hex(0xFFE066));
            }
        }

        static void DrawLogPile(Color32[] px, int cx, int cy, Color ink)
        {
            for (int k = 0; k < 5; k++)
            {
                int lx = cx + (k % 3) * 7, ly = cy + (k / 3) * 4;
                DiskM(px, lx, ly, 9f, 3.8f, ink);
                DiskM(px, lx, ly, 7.6f, 2.6f, Hex(0x9C5E2D));
                DiskM(px, lx - 6, ly, 2.6f, 2.4f, Hex(0xE8C178));
            }
        }

        static void DrawBrokenStoneArch(Color32[] px, int cx, int cy, Color ink)
        {
            // Phe tich thap da tron co dien 45 do: tuong cong xep gach, reu xanh bam chan, vet vo rang cua tu nhien, manh da do!
            DiskM(px, cx + 4, cy - 2, 26f, 11f, new Color(0.05f, 0.08f, 0.05f, 0.34f));
            // Manh vom da do nam nghieng ben trai
            DiskM(px, cx - 22, cy + 5, 11f, 8.5f, ink);
            DiskM(px, cx - 22, cy + 5, 9f, 6.6f, Hex(0xA8B3AC));
            DiskM(px, cx - 24, cy + 7, 5.5f, 4.0f, Hex(0xDFE6DF));
            // Mong da tron
            DiskM(px, cx, cy + 1, 16f, 6.5f, ink);
            DiskM(px, cx, cy + 1, 14f, 5.2f, Hex(0x8A948E));
            // Than thap da xep gach bi vo cheo tu nhien
            for (int y = cy + 1; y <= cy + 30; y++)
            {
                int dy = y - cy;
                int hw = 14 - (dy > 18 ? (dy - 18) / 3 : 0);
                for (int dx = -hw; dx <= hw; dx++)
                {
                    int roofH = dx < -6 ? 21 : (dx < -1 ? 15 : (dx < 5 ? 19 : 29));
                    if (dy > roofH) continue;
                    bool edge = Mathf.Abs(dx) == hw || dy == roofH;
                    bool mortar = (dy % 6 == 0) || (((dx + (dy / 6) * 4) & 7) == 0);
                    bool moss = dy < 6 && ((dx * 7 + dy * 3) & 3) == 0;
                    Color c = edge ? ink : (moss ? Hex(0x4F9632) : (mortar ? Hex(0x6E7872) : (dx < -3 ? Hex(0xE2E8E1) : (dx > 5 ? Hex(0x838D87) : Hex(0xB8C2BC)))));
                    PutM(px, cx + dx, y, c);
                }
            }
            // Cua vom da toi + bac them da
            DiskM(px, cx + 1, cy + 6, 5.8f, 7.8f, ink);
            DiskM(px, cx + 1, cy + 6, 4.2f, 6.2f, Hex(0x2E1F16));
            DrawRock45(px, cx - 14, cy - 4, 4, Hex(0xDCE2DC), Hex(0x9AA49E), Hex(0x5E6662), ink);
            DrawRock45(px, cx + 16, cy - 2, 4, Hex(0xDCE2DC), Hex(0x9AA49E), Hex(0x5E6662), ink);
        }

        static void DrawCrateCluster(Color32[] px, int cx, int cy, Color ink)
        {
            int[] ox = { 0, 14, 7 };
            int[] oy = { 0, 2, 10 };
            for (int k = 0; k < 3; k++)
            {
                int x0 = cx + ox[k], y0 = cy + oy[k];
                for (int dy = 0; dy <= 11; dy++)
                    for (int dx = 0; dx <= 11; dx++)
                    {
                        bool b = dx == 0 || dx == 11 || dy == 0 || dy == 11 || dx == dy;
                        PutM(px, x0 + dx, y0 + dy, b ? ink : (dy > 6 ? Hex(0xD99B5A) : Hex(0x9C5E2D)));
                    }
            }
        }

        static void DrawAncientGreatTree(Color32[] px, int cx, int cy, Color ink)
        {
            // CAY CO THU TRAM TUOI CO KINH cuoi con song:
            // - Bo re khong lo uon luon lan dai om lay dong song xanh (ve 2 luot vien -> ruot muot ma)
            // - Than cay to map loe chan hinh chuong, vo cay nut ne sau, mat go, reu xanh bam doc than
            // - Nhanh cay to xoe rong + day leo xanh buong ru + tan la 5 lop sum sue co kinh!
            DiskM(px, cx + 4, cy + 4, 44f, 16f, new Color(0.04f, 0.09f, 0.05f, 0.30f));

            // 1) 6 nhanh re co thu uon cong xoe rong om lay 2 ben dong song
            int[] rx = { -42, -26, -15, 16, 28, 42 };
            int[] ry = { 4, -8, -15, -14, -6, 5 };
            for (int pass = 0; pass < 2; pass++)
            {
                for (int k = 0; k < rx.Length; k++)
                {
                    int x0 = cx + (rx[k] < 0 ? -10 : 10);
                    int x1 = cx + rx[k], y1 = cy + ry[k];
                    for (int s = 0; s <= 22; s++)
                    {
                        float t = s / 22f;
                        // Re uon cong huu co thay vi thang bang!
                        float arch = Mathf.Sin(t * Mathf.PI) * 5.5f;
                        int mx = Mathf.RoundToInt(Mathf.Lerp(x0, x1, t));
                        int my = Mathf.RoundToInt(Mathf.Lerp(cy + 16, y1, t) + arch);
                        float rad = Mathf.Lerp(9.2f, 2.8f, t);
                        if (pass == 0) DiskM(px, mx, my, rad + 1.4f, rad * 0.72f + 1.4f, ink);
                        else
                        {
                            Color bc = rx[k] < 0 ? (t < 0.55f ? Hex(0x8A5630) : Hex(0x693F20)) : (t < 0.55f ? Hex(0x5E381D) : Hex(0x402411));
                            DiskM(px, mx, my, rad, rad * 0.72f, bc);
                            // Reu xanh co kinh bam mat tren bo re!
                            if (t > 0.25f && t < 0.8f && (k % 2 == 0))
                                DiskM(px, mx - 1, my + rad * 0.38f, rad * 0.55f, rad * 0.28f, Hex(0x4F9632));
                        }
                    }
                }
            }

            // 2) Than cay co thu tram tuoi: chan loe rong (28px), eo thon (19px), tren xoe canh to (26px) + van vo nut sau & reu xanh!
            for (int y = cy + 2; y <= cy + 62; y++)
            {
                float t = (y - cy) / 62f;
                // Dang than cay co thu loe o goc va xoe canh o dinh
                float bell = Mathf.Pow(1f - t, 2.2f) * 11f + Mathf.Pow(t, 2.4f) * 9f;
                int hw = Mathf.RoundToInt(18f + bell + Mathf.Sin(t * 7f) * 1.4f);
                int sway = Mathf.RoundToInt(Mathf.Sin(t * Mathf.PI) * -2.5f);
                for (int dx = -hw; dx <= hw; dx++)
                {
                    int x = cx + dx + sway;
                    bool edge = Mathf.Abs(dx) >= hw - 1;
                    // Van vo cay uon xoan doc theo than
                    float furrowWave = Mathf.Sin((dx + Mathf.Sin(y * 0.14f) * 2.5f) * 0.75f);
                    bool deepFurrow = furrowWave < -0.68f;
                    bool mossPatch = (dx < -hw / 3 && y > cy + 20 && y < cy + 46 && furrowWave > 0.35f)
                                  || (y > cy + 50 && furrowWave > 0.15f);

                    Color bark;
                    if (edge) bark = ink;
                    else if (mossPatch) bark = (dx < -hw / 2) ? Hex(0x6AB840) : Hex(0x3D8028);
                    else if (deepFurrow) bark = Hex(0x361E0F);
                    else if (dx < -hw / 3) bark = Hex(0x9E673B);
                    else if (dx > hw / 3) bark = Hex(0x4A2B16);
                    else bark = Hex(0x734625);
                    PutM(px, x, y, bark);
                }
            }
            // Mat go tron co kinh tren than cay
            DiskM(px, cx - 10, cy + 36, 4.5f, 5.5f, Hex(0x361E0F));
            DiskM(px, cx - 10, cy + 36, 2.6f, 3.4f, Hex(0x5E381D));

            // 3) Hoc re cay hinh vom toi noi con song xanh chay thang vao ben trong!
            for (int y = cy - 5; y <= cy + 21; y++)
            {
                int dy = y - cy;
                for (int dx = -13; dx <= 13; dx++)
                {
                    float e = (dx * dx) / 169f + (dy * dy) / (dy > 0 ? 400f : 30f);
                    if (e > 1f) continue;
                    if (dy <= 4)
                    {
                        Color w = (Mathf.Abs(dx) <= 6 && dy <= 2) ? Hex(0x9CE5FF) : (dy == 4 ? Hex(0x66C2FF) : Hex(0x2B8CD6));
                        PutM(px, cx + dx, y, w);
                    }
                    else if (e > 0.82f) PutM(px, cx + dx, y, ink);
                    else PutM(px, cx + dx, y, Hex(0x182129));
                }
            }

            // 4) Canh cay to xoe rong 2 ben duoi tan la (thay ro dang cay tram tuoi!)
            for (int side = -1; side <= 1; side += 2)
            {
                for (int s = 0; s <= 18; s++)
                {
                    float t = s / 18f;
                    int bx = cx + Mathf.RoundToInt(side * Mathf.Lerp(14f, 40f, t));
                    int by = cy + Mathf.RoundToInt(Mathf.Lerp(46f, 58f, t) + Mathf.Sin(t * Mathf.PI) * 4f);
                    float r = Mathf.Lerp(6.5f, 3.0f, t);
                    DiskM(px, bx, by, r + 1.2f, r + 1.2f, ink);
                    DiskM(px, bx, by, r, r, side < 0 ? Hex(0x784A24) : Hex(0x4F2F16));
                }
            }

            // 5) Tan la Co Thu 7 cum chong tang bat doi xung + day leo xanh buong ru + dom sang dom dom!
            int[] fx = { cx - 36, cx + 36, cx - 22, cx + 22, cx - 8, cx + 10, cx };
            int[] fy = { cy + 56, cy + 54, cy + 72, cy + 70, cy + 84, cy + 82, cy + 66 };
            int[] fr = { 21, 20, 24, 23, 25, 23, 26 };
            for (int k = 0; k < fx.Length; k++)
                DiskM(px, fx[k], fy[k], fr[k] + 1.6f, fr[k] * 0.84f + 1.6f, ink);
            for (int k = 0; k < fx.Length; k++)
            {
                int ir = fr[k];
                for (int dy = -ir; dy <= ir; dy++)
                    for (int dx = -ir; dx <= ir; dx++)
                    {
                        if (dx * dx / (float)(ir * ir) + dy * dy / (float)(ir * ir * 0.72f) > 1f) continue;
                        float lit = dy / (float)ir * 0.65f - dx / (float)ir * 0.42f;
                        // Tao khoi la lom chom co kinh bang song nho
                        float leafTex = Mathf.Sin((fx[k] + dx) * 0.35f) * Mathf.Cos((fy[k] + dy) * 0.35f) * 0.16f;
                        float lv = lit + leafTex;
                        Color lc = lv > 0.38f ? Hex(0x98E660) : (lv > 0.08f ? Hex(0x52AD40) : (lv > -0.26f ? Hex(0x2B752E) : Hex(0x16421C)));
                        PutM(px, fx[k] + dx, fy[k] + dy, lc);
                    }
            }
            // Day leo xanh & reu ru nhe xuong tu mep duoi tan la co thu!
            int[] vx = { cx - 44, cx - 32, cx - 18, cx + 20, cx + 34, cx + 44 };
            int[] vy = { cy + 44, cy + 42, cy + 46, cy + 44, cy + 42, cy + 44 };
            int[] vl = { 16, 22, 14, 18, 20, 13 };
            for (int i = 0; i < vx.Length; i++)
            {
                for (int d = 0; d < vl[i]; d++)
                {
                    int sway = Mathf.RoundToInt(Mathf.Sin(d * 0.35f + i) * 1.2f);
                    PutM(px, vx[i] + sway, vy[i] - d, d % 3 == 0 ? Hex(0x7ED44E) : Hex(0x3A852C));
                    if (d % 4 == 1) PutM(px, vx[i] + sway + 1, vy[i] - d, Hex(0x52AD40));
                }
            }
            // Vai dom sang dom dom vang nhe quanh tan cay co thu
            PutM(px, cx - 28, cy + 28, Hex(0xFFF3BF));
            PutM(px, cx + 26, cy + 32, Hex(0xFFF3BF));
            PutM(px, cx - 6, cy + 42, Hex(0xFFE066));
        }

        static void DrawWoodenHut(Color32[] px, int cx, int cy, Color ink)
        {
            // Nha go lang que 45 do chi tiet cao: tuong van go, cua so vang am, cua go, mai ngoi xep lop, ong khoi da & cui!
            DiskM(px, cx + 4, cy - 3, 25f, 10f, new Color(0.05f, 0.08f, 0.05f, 0.35f));
            // Ong khoi da phia sau mai
            for (int y = cy + 20; y <= cy + 34; y++)
                for (int x = cx + 6; x <= cx + 13; x++)
                    PutM(px, x, y, (x == cx + 6 || x == cx + 13 || y == cy + 34) ? ink : (x < cx + 10 ? Hex(0xB6C0BA) : Hex(0x78827C)));
            // Khoi trang bay nhe tu ong khoi
            DiskM(px, cx + 10, cy + 38, 3.5f, 2.5f, new Color(0.95f, 0.96f, 0.98f, 0.65f));
            DiskM(px, cx + 13, cy + 43, 4.5f, 3.0f, new Color(0.95f, 0.96f, 0.98f, 0.40f));
            // Tuong go 2 mat (trai sang, phai toi) + khung go
            for (int y = cy; y <= cy + 16; y++)
                for (int dx = -16; dx <= 16; dx++)
                {
                    bool edge = Mathf.Abs(dx) == 16 || y == cy || dx == 2;
                    bool plank = (y % 4 == 0);
                    Color c = edge ? ink : (dx < 2 ? (plank ? Hex(0xB37238) : Hex(0xD99B5A)) : (plank ? Hex(0x6E3E1C) : Hex(0x915628)));
                    PutM(px, cx + dx, y, c);
                }
            // Cua go + Cua so anh den vang am ap!
            for (int y = cy + 1; y <= cy + 11; y++)
                for (int x = cx - 10; x <= cx - 4; x++)
                    PutM(px, x, y, (x == cx - 10 || x == cx - 4 || y == cy + 11) ? ink : Hex(0x5E3418));
            for (int y = cy + 6; y <= cy + 12; y++)
                for (int x = cx + 6; x <= cx + 12; x++)
                    PutM(px, x, y, (x == cx + 6 || x == cx + 12 || y == cy + 6 || y == cy + 12 || x == cx + 9) ? ink : Hex(0xFFE066));
            // Mai ngoi 45 do xep lop co vien go vang!
            for (int dy = 0; dy <= 17; dy++)
            {
                int hw = 21 - dy;
                for (int dx = -hw; dx <= hw; dx++)
                {
                    bool edge = Mathf.Abs(dx) == hw || dy == 17 || dy == 0;
                    bool shingle = (dy % 4 == 0) || (((dx + dy) & 7) == 0);
                    Color c = edge ? ink : (dx < 0 ? (shingle ? Hex(0xC29860) : Hex(0xE0B87C)) : (shingle ? Hex(0x785634) : Hex(0x9E7548)));
                    PutM(px, cx + dx, cy + 14 + dy, c);
                }
            }
            // Dong cui nho ben hong nha
            DiskM(px, cx - 18, cy + 2, 5.5f, 3.2f, ink);
            DiskM(px, cx - 18, cy + 2, 4.2f, 2.2f, Hex(0x8C5226));
        }

        static void DrawCampfire(Color32[] px, int cx, int cy, Color ink)
        {
            DiskM(px, cx, cy, 11f, 7f, ink);
            DiskM(px, cx, cy, 9f, 5.5f, Hex(0x5C5A58));
            DiskM(px, cx, cy + 1, 5f, 4f, Hex(0xFF5400));
            DiskM(px, cx, cy + 2, 2.8f, 2.8f, Hex(0xFFE066));
        }

        static void DrawThornFireNest(Color32[] px, int cx, int cy, Color ink)
        {
            DiskM(px, cx, cy - 2, 20f, 12f, new Color(0.06f, 0.04f, 0.02f, 0.34f));
            DiskM(px, cx, cy, 17f, 11f, ink);
            DiskM(px, cx, cy, 14.5f, 9f, Hex(0x8C4A22));
            DiskM(px, cx, cy + 2, 9f, 6f, Hex(0xFF4500));
            DiskM(px, cx, cy + 3, 5f, 3.5f, Hex(0xFFE066));
            // 3 gai cong boc len quanh o lua (Anh 3!)
            DiskM(px, cx - 12, cy + 8, 5f, 8f, Hex(0xA65B2B));
            DiskM(px, cx + 12, cy + 7, 5f, 7f, Hex(0x733C19));
        }

        static void DrawThornyBriarCluster(Color32[] px, int cx, int cy, int rad, Color ink)
        {
            // Sap xep 5 cay trong cum theo thu tu Y giam dan (cay sau ve truoc, cay truoc ve sau) va ve re gai DUOI than cay!
            var pts = new List<Vector2Int>(5);
            for (int k = 0; k < 5; k++)
            {
                int ox = cx + Mathf.RoundToInt(Mathf.Cos(k * 1.3f) * rad * 0.55f);
                int oy = cy + Mathf.RoundToInt(Mathf.Sin(k * 1.3f) * rad * 0.45f);
                pts.Add(new Vector2Int(ox, oy));
            }
            pts.Sort((a, b) => b.y.CompareTo(a.y));

            for (int k = 0; k < pts.Count; k++)
            {
                DiskM(px, pts[k].x - 3, pts[k].y - 3, 12f, 5.5f, Hex(0x4A2E20));
                DiskM(px, pts[k].x - 3, pts[k].y - 2, 8.5f, 3.6f, Hex(0x734831));
            }
            for (int k = 0; k < pts.Count; k++)
            {
                DrawBulbTree(px, pts[k].x, pts[k].y, 13, Hex(0x16142E), Hex(0x2B2959), Hex(0x4D4B8C), Hex(0x7C79BF), ink);
            }
        }

        static void DrawHauntedTrunk(Color32[] px, int cx, int cy, Color ink)
        {
            DiskM(px, cx, cy, 26f, 18f, ink);
            DiskM(px, cx, cy, 23f, 15f, Hex(0x593B2A));
            DiskM(px, cx - 3, cy + 2, 18f, 11f, Hex(0x78523B));
            // Hoc cay co mat lua cam ruc (Anh 7 tren-phai!)
            DiskM(px, cx, cy - 2, 8f, 6f, Hex(0x1E1210));
            DiskM(px, cx - 3, cy - 1, 2.2f, 2f, Hex(0xFF922B));
            DiskM(px, cx + 3, cy - 1, 2.2f, 2f, Hex(0xFFE066));
        }

        static void DrawObsidianFortressWall(Color32[] px, int gate0X, int gate1X, Color ink)
        {
            // TUONG PHAO DAI HAC DIEN THACH HUNG VI doc canh tren (y = 286..360): tru chong gothic, rang cua, 2 cong khop 100% duong!
            for (int y = 270; y <= 288; y++)
                for (int x = 0; x < MapW; x++)
                    BlendM(px, x, y, new Color(0.03f, 0.02f, 0.05f, (y - 270) / 18f * 0.45f));

            for (int y = 286; y < MapH; y++)
            {
                int row = (y - 286) / 14;
                for (int x = 0; x < MapW; x++)
                {
                    bool isCrest = y >= 344;
                    bool crenelGap = isCrest && ((x % 32) < 12);
                    if (crenelGap) { PutM(px, x, y, Hex(0x281B24)); continue; }

                    bool mortar = ((y - 286) % 14 == 0) || (((x + row * 18) % 36) == 0);
                    bool trim = (y == 343 || y == 342 || y == 291 || y == 290);
                    Color wc;
                    if (y <= 288 || y == 359) wc = ink;
                    else if (trim) wc = Hex(0x7A768C);
                    else if (mortar) wc = Hex(0x211E2B);
                    else wc = (y > 328 ? Hex(0x635F73) : (y > 304 ? Hex(0x4D4A5C) : Hex(0x3B3847)));
                    PutM(px, x, y, wc);
                }
            }

            // 5 Tru chong Gothic noi khoi 3D hung vi doc theo mat tuong!
            int[] pillars = { 46, 224, 348, 524, 610 };
            for (int p = 0; p < pillars.Length; p++)
            {
                int px0 = pillars[p];
                for (int y = 282; y < MapH; y++)
                    for (int dx = -14; dx <= 14; dx++)
                    {
                        bool edge = Mathf.Abs(dx) == 14 || y == 282;
                        Color c = edge ? ink : (dx < -4 ? Hex(0x757187) : (dx > 5 ? Hex(0x2E2B38) : Hex(0x524E63)));
                        PutM(px, px0 + dx, y, c);
                    }
                DiskM(px, px0, 316, 8f, 6f, ink);
                DiskM(px, px0, 317, 6.2f, 5.2f, Hex(0xFF4500));
                DiskM(px, px0, 318, 3.6f, 3.4f, Hex(0xFFE066));
            }

            // 2 Thac dung nham nho chay tu mang dau rong 2 ben ria tuong!
            int[] spouts = { 14, 574 };
            for (int s = 0; s < spouts.Length; s++)
            {
                int sx = spouts[s];
                DiskM(px, sx, 312, 9f, 7f, ink);
                DiskM(px, sx, 312, 7f, 5f, Hex(0x383545));
                for (int y = 228; y <= 310; y++)
                {
                    int sway = Mathf.RoundToInt(Mathf.Sin(y * 0.14f) * 1.4f);
                    PutM(px, sx + sway - 3, y, Hex(0xC92A00));
                    PutM(px, sx + sway - 2, y, Hex(0xFF5400));
                    PutM(px, sx + sway - 1, y, Hex(0xFFE066));
                    PutM(px, sx + sway, y, Color.white);
                    PutM(px, sx + sway + 1, y, Hex(0xFFE066));
                    PutM(px, sx + sway + 2, y, Hex(0xFF5400));
                }
            }

            // 5) 2 CONG VOM PHAO DAI BAN NGUYET KHOP CHINH XAC 100% TAM 2 DUONG DI (gate0X & gate1X)!
            int[] gx = { gate0X, gate1X };
            const int floorY = 286;
            for (int i = 0; i < 2; i++)
            {
                int cx = gx[i];
                // Thang bac da noi muot tu long cong ra dung long duong ben duoi!
                for (int y = floorY - 14; y <= floorY; y++)
                    for (int dx = -22; dx <= 22; dx++)
                        PutM(px, cx + dx, y, (y == floorY || y == floorY - 7) ? Hex(0x767887) : Hex(0xC2C4D1));

                for (int y = floorY; y <= floorY + 58; y++)
                {
                    int dy = y - floorY;
                    for (int dx = -38; dx <= 38; dx++)
                    {
                        float adx = Mathf.Abs(dx);
                        float archDist = (dy <= 24) ? adx : Mathf.Sqrt(dx * dx + (dy - 24f) * (dy - 24f));
                        if (archDist > 37f) continue;

                        if (archDist < 23f)
                        {
                            float depth = 1f - archDist / 23f;
                            Color tunnel = (dy < 8 && depth > 0.3f) ? Hex(0x9E2B1E)
                                         : (depth > 0.55f ? Hex(0x6E1B18) : Hex(0x361216));
                            PutM(px, cx + dx, y, tunnel);
                        }
                        else if (archDist < 25f)
                        {
                            PutM(px, cx + dx, y, ink);
                        }
                        else
                        {
                            float ang = dy > 24 ? Mathf.Atan2(dy - 24f, dx) : (dx < 0 ? Mathf.PI : 0f);
                            bool joint = dy > 24 ? (Mathf.Abs(Mathf.Sin(ang * 7f)) < 0.08f) : (dy % 8 == 0);
                            bool outerSeam = archDist > 35.5f;
                            Color stone = outerSeam ? Hex(0x282533)
                                        : (joint ? Hex(0x2B2836)
                                        : (dx < -6 ? Hex(0x767288) : (dx > 10 ? Hex(0x413E4F) : Hex(0x5B576B))));
                            PutM(px, cx + dx, y, stone);
                        }
                    }
                }

                for (int b = -15; b <= 15; b += 6)
                    for (int y = floorY + 24; y <= floorY + 42; y++)
                        if ((b * b + (y - (floorY + 24)) * (y - (floorY + 24))) < 22 * 22)
                            PutM(px, cx + b, y, Hex(0x1E1B24));

                for (int side = -1; side <= 1; side += 2)
                {
                    int tx = cx + side * 31, ty = floorY + 18;
                    for (int y = ty - 6; y <= ty; y++) PutM(px, tx, y, Hex(0x23202B));
                    DiskM(px, tx, ty + 2, 4.2f, 5.2f, Hex(0xFF4D00));
                    DiskM(px, tx, ty + 3, 2.4f, 3.2f, Hex(0xFFE066));
                }
            }
        }

        static void DrawDemonSigilCircle(Color32[] px, int cx, int cy, Color ink)
        {
            DiskM(px, cx, cy, 48f, 26f, ink);
            DiskM(px, cx, cy, 44f, 23f, Hex(0x636675));
            DiskM(px, cx, cy, 34f, 17f, Hex(0x454754));
            DiskM(px, cx, cy, 22f, 11f, Hex(0x727585));
            DiskM(px, cx, cy - 2, 12f, 8f, Hex(0x2F313B));
        }

        static void DrawTreasureChest(Color32[] px, int cx, int cy, Color ink)
        {
            for (int dy = 0; dy <= 14; dy++)
                for (int dx = -10; dx <= 10; dx++)
                {
                    bool border = Mathf.Abs(dx) == 10 || dy == 0 || dy == 14 || dy == 7;
                    bool gold = Mathf.Abs(dx) == 9 || Mathf.Abs(dx) <= 2 && dy >= 5 && dy <= 9;
                    PutM(px, cx + dx, cy + dy, border ? ink : (gold ? Hex(0xFFD43B) : Hex(0x8C5226)));
                }
        }

        /// <summary>KHE VUC THAC DUNG NHAM DIEU KHAC LIEN KHOI (MAP 5 - KHONG HAT DA TRON, KHONG CAU VONG!):
        /// 1 khoi vach da nui lua goc canh dut khuc + Ho dung nham cam co mang vang noi tu nhien + 3 dong thac lava mem!</summary>
        static void DrawCentralLavaChasm(Color32[] px, int cx, int baseY, Color ink)
        {
            // 1) Khoi VACH DA NUI LUA LIEN KHOI (hinh khe vuc chu A mo xuong duoi, vach da xep bac goc canh, KHONG ve hinh tron!)
            for (int y = baseY; y <= baseY + 154; y++)
            {
                float t = (y - baseY) / 154f; // 0 = day, 1 = dinh da
                // Duong bao ngoai cua khoi nui lua: rong o duoi, thu gon goc canh len dinh
                float outerHalf = Mathf.Lerp(64f, 12f, Mathf.Pow(t, 1.35f)) + Mathf.Sin(y * 0.14f) * 3.5f;
                // Khe vuc dung nham o giua (tu y=0..108, phia tren y>108 la mom da lien!)
                float innerHalf = (y <= baseY + 106)
                    ? Mathf.Lerp(38f, 14f, Mathf.Pow((y - baseY) / 106f, 1.4f)) + Mathf.Sin(y * 0.18f) * 2.5f
                    : -1f;

                int xOut = Mathf.RoundToInt(outerHalf);
                int xIn = Mathf.RoundToInt(innerHalf);

                for (int dx = -xOut; dx <= xOut; dx++)
                {
                    int x = cx + dx;
                    int adx = Mathf.Abs(dx);

                    // Phan long khe vuc o giua (adx < xIn)
                    if (xIn > 0 && adx < xIn)
                    {
                        if (y >= baseY + 46)
                        {
                            // Ho dung nham cam sau (0xEE4D0A) co cac dom sang vang noi tu nhien (khong dong tam!)
                            float u = (x - cx) * 0.11f;
                            float v = (y - (baseY + 46)) * 0.11f;
                            float blob = Mathf.Sin(u + Mathf.Cos(v * 1.3f)) * Mathf.Cos(v - Mathf.Sin(u * 0.9f))
                                       + Mathf.Sin(u * 2.1f - v * 1.7f) * 0.35f;
                            bool nearWall = (xIn - adx) <= 3 || (baseY + 106 - y) <= 3;
                            Color lc;
                            if (nearWall) lc = Hex(0xB82908);               // mep lava nguoi sam
                            else if (blob > 0.62f) lc = Hex(0xFFE066);      // mang vang ruc noi tren mat ho
                            else if (blob > 0.20f) lc = Hex(0xFF922B);      // dai cam sang
                            else lc = Hex(0xED4C0C);                        // nen dung nham do cam
                            PutM(px, x, y, lc);
                        }
                        else
                        {
                            // Vach toi sau duoi mep thac
                            PutM(px, x, y, y > baseY + 40 ? Hex(0x4A1812) : Hex(0x1E1014));
                        }
                        continue;
                    }

                    // Phan KHOI VACH DA GOC CANH LIEN KHOI (khong bi tach thanh hat tron!)
                    bool outerEdge = adx >= xOut - 1 || y >= baseY + 153;
                    bool innerRim = (xIn > 0 && adx <= xIn + 1);
                    // Cac duong khe nut da doc goc canh + tang da bac thang (facet shading!)
                    int facetCol = (dx + 80 + (y / 22) * 5) / 14;
                    bool crack = ((dx + 80 + (y / 22) * 5) % 14 == 0) || ((y % 22 == 0) && (facetCol % 2 == 0));

                    Color rock;
                    if (outerEdge || innerRim) rock = ink;
                    else if (xIn > 0 && adx <= xIn + 4 && y >= baseY + 38) rock = Hex(0x9C4124); // anh lua cam hat len mep trong vach da!
                    else if (crack) rock = Hex(0x1F1C29);
                    else if (y > baseY + 108)
                        rock = dx < -8 ? Hex(0x78748A) : (dx > 12 ? Hex(0x363342) : Hex(0x524E63));
                    else
                        rock = dx < 0 ? (facetCol % 2 == 0 ? Hex(0x6E6A80) : Hex(0x4F4C5E)) : (facetCol % 2 == 0 ? Hex(0x444152) : Hex(0x2C2936));
                    PutM(px, x, y, rock);
                }
            }

            // 2) 2 tia dung nham manh chay tu khe da tren xuong mat ho lava (Anh 10!)
            for (int side = -1; side <= 1; side += 2)
            {
                int sx = cx + side * 10;
                for (int y = baseY + 94; y <= baseY + 116; y++)
                {
                    PutM(px, sx - 1, y, Hex(0xFF5400));
                    PutM(px, sx, y, Hex(0xFFE066));
                    PutM(px, sx + 1, y, Color.white);
                    PutM(px, sx + 2, y, Hex(0xFF5400));
                }
            }

            // 3) 3 dong thac dung nham mem mai tran qua bo da xuong mep duoi (khong ke soc cung!)
            int[] fx = { cx - 22, cx, cx + 22 };
            int[] fw = { 4, 11, 4 };
            for (int k = 0; k < 3; k++)
            {
                int bx = fx[k], hw0 = fw[k];
                for (int y = baseY; y <= baseY + 48; y++)
                {
                    int sx = bx + Mathf.RoundToInt(Mathf.Sin(y * 0.12f + k * 2f) * 1.2f);
                    int hw = hw0 + (y > baseY + 40 ? (y - (baseY + 40)) / 2 : 0);
                    for (int dx = -hw; dx <= hw; dx++)
                    {
                        float r = Mathf.Abs(dx) / (float)Mathf.Max(1, hw);
                        bool shimmer = ((y + dx * 3) % 11) < 2;
                        Color c;
                        if (r < 0.25f && shimmer) c = Color.white;
                        else if (r < 0.55f) c = Hex(0xFFE066);
                        else if (r < 0.85f) c = Hex(0xFF7B1A);
                        else c = Hex(0xD9380A);
                        PutM(px, sx + dx, y, c);
                    }
                }
            }
        }
    }
}
