using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Bo sinh DAY DU 32 chung loai Quai Vat (32x32 HD Pixel-Art) + 5 Boss Ban Do (48x48 HD Pixel-Art)
    /// ve theo bo Bestiary & 5 Boss mau cua Empire Warriors TD!
    /// Moi quai va moi Boss deu co DU 2 MAT:
    ///   - Front (backView = false): nhin mat truoc + vu khi (huong Xuong-Trai; lat ngang -> Xuong-Phai)
    ///   - Back  (backView = true):  nhin mat lung + ao choang/giap lung (huong Len-Trai; lat ngang -> Len-Phai)
    /// => 2 mat x 2 chieu lat = 4 HUONG DI CHUYEN CHUAN XEO 45 DO!
    /// </summary>
    public static class MonsterIsoArt
    {
        public const int Size = 32;
        public const int BossSize = 48;
        public const int SpeciesCount = 32;
        public const int MapBossCount = 5;

        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static void ClearCache()
        {
            Cache.Clear();
        }

        static Color Hex(int rgb, float a = 1f)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, a);
        }

        sealed class CanvasPx
        {
            public readonly int S;
            public readonly Color32[] Px;
            public readonly bool[] Solid;
            public readonly bool[] NoOutline;

            public CanvasPx(int size)
            {
                S = size;
                Px = new Color32[S * S];
                Solid = new bool[S * S];
                NoOutline = new bool[S * S];
            }

            public void Put(int x, int y, Color c, bool outline = true)
            {
                if (x < 0 || y < 0 || x >= S || y >= S) return;
                int i = y * S + x;
                if (c.a >= 0.99f)
                {
                    Px[i] = c;
                    if (outline) { Solid[i] = true; NoOutline[i] = false; }
                    else if (!Solid[i]) NoOutline[i] = true;
                }
                else
                {
                    Px[i] = Color.Lerp(Px[i], c, c.a);
                    if (!Solid[i]) NoOutline[i] = true;
                }
            }

            public void Shadow(float cx, float cy, float rx, float ry)
            {
                Color sh = new Color(0.06f, 0.05f, 0.10f, 0.42f);
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        float dx = (x - cx) / rx, dy = (y - cy) / ry;
                        if (dx * dx + dy * dy <= 1f && !Solid[y * S + x]) Put(x, y, sh, false);
                    }
            }

            public void Glow(float cx, float cy, float rx, float ry, Color col)
            {
                int x0 = Mathf.Max(0, Mathf.FloorToInt(cx - rx - 1));
                int x1 = Mathf.Min(S - 1, Mathf.CeilToInt(cx + rx + 1));
                int y0 = Mathf.Max(0, Mathf.FloorToInt(cy - ry - 1));
                int y1 = Mathf.Min(S - 1, Mathf.CeilToInt(cy + ry + 1));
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

            public void Orb(float cx, float cy, float rx, float ry, Color lt, Color mid, Color dk, bool outline = true)
            {
                int x0 = Mathf.Max(1, Mathf.FloorToInt(cx - rx - 1));
                int x1 = Mathf.Min(S - 2, Mathf.CeilToInt(cx + rx + 1));
                int y0 = Mathf.Max(1, Mathf.FloorToInt(cy - ry - 1));
                int y1 = Mathf.Min(S - 2, Mathf.CeilToInt(cy + ry + 1));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float nx = (x - cx) / rx, ny = (y - cy) / ry;
                        if (nx * nx + ny * ny > 1f) continue;
                        float l = -nx * 0.55f + ny * 0.55f;
                        Put(x, y, l > 0.24f ? lt : (l < -0.22f ? dk : mid), outline);
                    }
            }

            public void Ellipse(float cx, float cy, float rx, float ry, Color c, bool outline = true)
            {
                int x0 = Mathf.Max(1, Mathf.FloorToInt(cx - rx - 1));
                int x1 = Mathf.Min(S - 2, Mathf.CeilToInt(cx + rx + 1));
                int y0 = Mathf.Max(1, Mathf.FloorToInt(cy - ry - 1));
                int y1 = Mathf.Min(S - 2, Mathf.CeilToInt(cy + ry + 1));
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        float dx = (x - cx) / rx, dy = (y - cy) / ry;
                        if (dx * dx + dy * dy <= 1f) Put(x, y, c, outline);
                    }
            }

            public void Rect(int x0, int y0, int x1, int y1, Color c, bool outline = true)
            {
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                        Put(x, y, c, outline);
            }

            public void Line(int x0, int y0, int x1, int y1, Color c, int thick = 1, bool outline = true)
            {
                int dx = Mathf.Abs(x1 - x0), dy = Mathf.Abs(y1 - y0);
                int sx = x0 < x1 ? 1 : -1, sy = y0 < y1 ? 1 : -1;
                int err = dx - dy;
                while (true)
                {
                    for (int oy = 0; oy < thick; oy++)
                        for (int ox = 0; ox < thick; ox++)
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
                int maxX = Mathf.Min(S - 2, Mathf.CeilToInt(Mathf.Max(x0, Mathf.Max(x1, x2))));
                int minY = Mathf.Max(1, Mathf.FloorToInt(Mathf.Min(y0, Mathf.Min(y1, y2))));
                int maxY = Mathf.Min(S - 2, Mathf.CeilToInt(Mathf.Max(y0, Mathf.Max(y1, y2))));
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

            public void Hood(int cx, int baseY, int halfW, int h, Color lt, Color mid, Color dk, float tipFrac = 0.22f)
            {
                for (int dy = 0; dy <= h; dy++)
                {
                    float frac = Mathf.Lerp(1f, tipFrac, dy / (float)Mathf.Max(1, h));
                    int hw = Mathf.Max(1, Mathf.RoundToInt(halfW * frac));
                    for (int dx = -hw; dx <= hw; dx++)
                    {
                        Color col = dx < -hw / 3 ? lt : (dx > hw / 3 ? dk : mid);
                        Put(cx + dx, baseY + dy, col);
                    }
                }
            }

            public void ApplyOutline(Color ink)
            {
                var outPx = (Color32[])Px.Clone();
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        int i = y * S + x;
                        if (Solid[i] || NoOutline[i]) continue;
                        bool adj = (x > 0 && Solid[i - 1]) || (x < S - 1 && Solid[i + 1])
                            || (y > 0 && Solid[i - S]) || (y < S - 1 && Solid[i + S]);
                        if (adj) outPx[i] = ink;
                    }
                Array.Copy(outPx, Px, Px.Length);
            }
        }

        public static Sprite GenerateMonster(int speciesIndex, bool backView)
        {
            int sp = ((speciesIndex % SpeciesCount) + SpeciesCount) % SpeciesCount;
            string key = "ew32_mon_" + sp + (backView ? "_b" : "_f");
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new CanvasPx(Size);
            DrawSpecies(c, sp, backView);

            c.ApplyOutline(Hex(0x1B1424));
            Sprite s = BuildSprite(c.Px, Size);
            Cache[key] = s;
            return s;
        }

        static void DrawSpecies(CanvasPx c, int sp, bool backView)
        {
            switch (sp)
            {
                // Strip 1 (0..4)
                case 0: Draw00_GrandoSwordsman(c, backView); break;
                case 1: Draw01_GrandoMage(c, backView); break;
                case 2: Draw02_GrandoArcher(c, backView); break;
                case 3: Draw03_OrcGrunt(c, backView); break;
                case 4: Draw04_GoblinDualBlade(c, backView); break;
                // Strip 2 (5..9)
                case 5: Draw05_ArmoredSiegeBrute(c, backView); break;
                case 6: Draw06_OrcShaman(c, backView); break;
                case 7: Draw07_BlueFrostYeti(c, backView); break;
                case 8: Draw08_CrimsonFrostYeti(c, backView); break;
                case 9: Draw09_ArmoredYetiTitan(c, backView); break;
                // Strip 3 (10..13)
                case 10: Draw10_BoneWyvern(c, backView); break;
                case 11: Draw11_OrcWolfRider(c, backView); break;
                case 12: Draw12_TorchColossus(c, backView); break;
                case 13: Draw13_EmberSpider(c, backView); break;
                // Strip 4 (14..17)
                case 14: Draw14_GreyOgreBrute(c, backView); break;
                case 15: Draw15_GoblinScout(c, backView); break;
                case 16: Draw16_DireWolf(c, backView); break;
                case 17: Draw17_ElderOrcWarlock(c, backView); break;
                // Strip 5 (18..22)
                case 18: Draw18_VenomSpider(c, backView); break;
                case 19: Draw19_Spiderling(c, backView); break;
                case 20: Draw20_HauntedTreant(c, backView); break;
                case 21: Draw21_BroodQueenSpider(c, backView); break;
                case 22: Draw22_CrimsonHarpy(c, backView); break;
                // Strip 6 (23..26)
                case 23: Draw23_FlameCentaurSorceress(c, backView); break;
                case 24: Draw24_ArmoredCentaurKnight(c, backView); break;
                case 25: Draw25_SylvanWraith(c, backView); break;
                case 26: Draw26_ObsidianShieldGuard(c, backView); break;
                // Strip 7 (27..31)
                case 27: Draw27_DarkFlameCultist(c, backView); break;
                case 28: Draw28_ShadowFlameAssassin(c, backView); break;
                case 29: Draw29_DrakeRider(c, backView); break;
                case 30: Draw30_SkullReaper(c, backView); break;
                default: Draw31_RedMagmaOrc(c, backView); break;
            }
        }

        // =====================================================================
        // TU THE (POSE) CHO QUAI THUONG: di bo 2 buoc + gong don + vung don
        // =====================================================================
        public const int PoseWalkB = 1;   // buoc chan thu 2 (khung 1 la anh goc)
        public const int PoseWindup = 2;  // gong don: ngua nguoi ra sau / tu phep
        public const int PosePunch = 3;   // vung don: lao nguoi ve truoc / phong phep

        static Color CastColor(int sp)
        {
            switch (sp)
            {
                case 1: return Hex(0xB07CFF);   // Phap su Grando: tim
                case 2: return Hex(0xFFE9A0);   // Cung thu: mui ten sang
                case 6: return Hex(0x78E04A);   // Orc Shaman: xanh la
                case 10: return Hex(0xFF8A2A);  // Rong xuong: lua
                case 17: return Hex(0xB6E03A);  // Orc Warlock: doc vang-xanh
                case 18: return Hex(0x9BEA3A);  // Nhen doc: nhua doc
                case 23: return Hex(0xFF7A1E);  // Nhan ma lua
                case 25: return Hex(0x4FEFD0);  // Linh hon rung: ngoc
                case 27: return Hex(0xFF6A1A);  // Giao phai hac hoa: lua
                default: return Hex(0xFFFFFF);
            }
        }

        /// <summary>pose: 1 = buoc chan thu 2, 2 = gong don, 3 = vung don. Dung chung cho ca mat Truoc/Lung.</summary>
        public static Sprite GenerateMonsterPose(int speciesIndex, bool backView, int pose)
        {
            int sp = ((speciesIndex % SpeciesCount) + SpeciesCount) % SpeciesCount;
            string key = "ew32_mon_" + sp + (backView ? "_b" : "_f") + "_p" + pose;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var src = new CanvasPx(Size);
            DrawSpecies(src, sp, backView);
            CanvasPx c = ApplyPose(src, sp, pose);
            c.ApplyOutline(Hex(0x1B1424));
            Sprite s = BuildSprite(c.Px, Size);
            Cache[key] = s;
            return s;
        }

        static CanvasPx ApplyPose(CanvasPx src, int sp, int pose)
        {
            int S = Size;
            var dst = new CanvasPx(S);
            for (int ny = 0; ny < S; ny++)
            {
                int sy = ny;
                int shift = 0;
                float h = ny / (float)(S - 1); // 0 = chan, 1 = dinh
                switch (pose)
                {
                    case PoseWalkB:
                        if (ny >= 11) sy = ny - 1;     // than nang len 1px
                        if (ny < 8) shift = 1;         // chan lech sang buoc khac
                        break;
                    case PoseWindup:
                        shift = Mathf.RoundToInt(h * h * 3.4f);   // nga nguoi ra sau
                        if (ny >= 3) sy = Mathf.Min(S - 1, ny + 1); // ha thap nguoi 1px (gong)
                        break;
                    case PosePunch:
                        shift = -Mathf.RoundToInt(h * 4.4f) - 1;  // lao nguoi ve truoc (huong trai cua anh)
                        break;
                }

                for (int nx = 0; nx < S; nx++)
                {
                    int sx = nx - shift;
                    if (sx < 0 || sx >= S) continue;
                    int si = sy * S + sx;
                    int di = ny * S + nx;
                    dst.Px[di] = src.Px[si];
                    dst.Solid[di] = src.Solid[si];
                    dst.NoOutline[di] = src.NoOutline[si];
                }
            }

            if (pose == PoseWindup || pose == PosePunch)
                DrawAttackFx(dst, sp, pose);
            return dst;
        }

        static void DrawAttackFx(CanvasPx c, int sp, int pose)
        {
            bool ranged = MergeBoss.Core.GameBalance.MonsterIsRanged(sp);
            Color cast = CastColor(sp);
            Color white = Hex(0xFFFFFF);
            if (ranged)
            {
                if (pose == PoseWindup)
                {
                    // Tu phep: qua cau nang luong dang gom truoc nguoi
                    c.Glow(6f, 17f, 5f, 5f, new Color(cast.r, cast.g, cast.b, 0.55f));
                    c.Orb(6f, 17f, 2.2f, 2.2f, white, cast, Color.Lerp(cast, Color.black, 0.45f), false);
                }
                else
                {
                    // Phong phep: tia/dan bay ve phia truoc
                    c.Line(10, 16, 3, 14, new Color(cast.r, cast.g, cast.b, 1f), 2, false);
                    c.Glow(3f, 14f, 4.5f, 4.5f, new Color(cast.r, cast.g, cast.b, 0.6f));
                    c.Orb(3f, 14f, 2.4f, 2.4f, white, cast, Color.Lerp(cast, Color.black, 0.4f), false);
                }
            }
            else if (pose == PosePunch)
            {
                // Vet chem cong trang phia truoc
                Color slash = Hex(0xFFF3B8);
                c.Line(5, 26, 2, 20, slash, 2, false);
                c.Line(2, 20, 2, 13, white, 2, false);
                c.Line(2, 13, 5, 7, slash, 2, false);
            }
            else
            {
                // Gong don can chien: tia sang nho o vu khi gio cao
                c.Put(9, 28, white, false);
                c.Put(10, 29, Hex(0xFFF3B8), false);
                c.Put(8, 29, Hex(0xFFF3B8), false);
            }
        }

        public static Sprite GenerateMapBoss(int bossIndex, bool backView)
        {
            int bi = ((bossIndex % MapBossCount) + MapBossCount) % MapBossCount;
            string key = "ew48_boss_" + bi + (backView ? "_b" : "_f");
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var c = new CanvasPx(BossSize);
            switch (bi)
            {
                case 0: DrawBoss01_OrcWarlordKing(c, backView); break;
                case 1: DrawBoss02_FrostYetiBehemoth(c, backView); break;
                case 2: DrawBoss03_SylvanWraithEmpress(c, backView); break;
                case 3: DrawBoss04_AbyssalSkullReaper(c, backView); break;
                default: DrawBoss05_VolcanicDemonOverlord(c, backView); break;
            }

            c.ApplyOutline(Hex(0x171020));
            Sprite s = BuildSprite(c.Px, BossSize);
            Cache[key] = s;
            return s;
        }

        static Sprite BuildSprite(Color32[] px, int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f / ArtGenerator.PixelScale, 0, SpriteMeshType.FullRect);
        }

        // =====================================================================
        // STRIP 1: 00..04
        // =====================================================================

        // 00: GRANDO SWORDSMAN (Ao choang trum dau kem/nau, mat toi, kiem ngan bac ngang bung)
        static void Draw00_GrandoSwordsman(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 7.5f, 3f);
            c.Rect(12, 6, 14, 9, Hex(0x4D2C1A));
            c.Rect(18, 6, 20, 9, Hex(0x361E11));
            c.Hood(16, 8, 7, 15, Hex(0xF3E2C7), Hex(0xD4B692), Hex(0x9C7A5B), 0.25f);
            if (!back)
            {
                c.Tri(15, 20, 12, 15, 18, 15, Hex(0x2D1B14));
                c.Put(10, 11, Hex(0x7A4B2A)); c.Put(21, 11, Hex(0x7A4B2A));
                // Kiem bac ban det ngang truoc bung
                c.Rect(12, 9, 20, 11, Hex(0xF1F3F5));
                c.Rect(12, 9, 20, 9, Hex(0xADB5BD));
                c.Rect(20, 9, 21, 11, Hex(0x7A4B2A));
            }
            else
            {
                c.Hood(16, 9, 7, 14, Hex(0xD4B692), Hex(0xB3926D), Hex(0x7A5E42), 0.25f);
                c.Line(21, 10, 25, 15, Hex(0xDEE2E6), 2);
            }
        }

        // 01: GRANDO MAGE (Mu nhon cao mau xam sang, ao choang xam, truong go cong ben trai)
        static void Draw01_GrandoMage(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 8f, 3.2f);
            c.Hood(16, 7, 7, 10, Hex(0xB8C0CC), Hex(0x8A93A2), Hex(0x555E6B), 0.65f);
            c.Hood(16, 13, 6, 14, Hex(0xE9ECEF), Hex(0xC5CBD3), Hex(0x8A93A2), 0.08f);
            // Truong go cong dau ben trai
            c.Line(7, 7, 7, 20, Hex(0x7A4B22), 2);
            c.Line(6, 20, 9, 22, Hex(0x9C6330), 2);
            c.Put(9, 20, Hex(0x593416));
            if (!back)
            {
                c.Tri(15, 19, 12, 14, 18, 14, Hex(0x23252A));
            }
            else
            {
                c.Hood(16, 13, 6, 14, Hex(0xC5CBD3), Hex(0x9AA2AE), Hex(0x6C7582), 0.08f);
            }
        }

        // 02: GRANDO ARCHER (Mu trum xanh-kem, khan quang co xanh ngoc, cung go ngang truoc)
        static void Draw02_GrandoArcher(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 7.5f, 3f);
            c.Rect(12, 6, 14, 9, Hex(0x4A3320));
            c.Rect(18, 6, 20, 9, Hex(0x332215));
            c.Hood(16, 8, 6, 15, Hex(0xE4EBD0), Hex(0xBCC9A4), Hex(0x7E8F6B), 0.35f);
            // Khan quang co xanh ngoc
            c.Rect(11, 13, 21, 15, Hex(0x7AC7A1));
            c.Rect(12, 13, 20, 13, Hex(0x4C9976));
            if (!back)
            {
                c.Tri(15, 20, 12, 15, 18, 15, Hex(0x2B241E));
                // Cung go uon cong ben phai-truoc
                c.Line(12, 10, 21, 10, Hex(0xB87333), 2);
                c.Line(21, 10, 24, 15, Hex(0x9C5A22), 2);
                c.Line(12, 11, 23, 15, Hex(0xF1E6D2), 1);
            }
            else
            {
                c.Line(13, 10, 21, 18, Hex(0x8C5226), 2); // ong ten sau lung
                c.Put(21, 19, Color.white); c.Put(20, 19, Hex(0xFF6B6B));
            }
        }

        // 03: ORC GRUNT (Orc xanh la map, giap vai da nau + dai cheo, luoi riu xam truoc bung)
        static void Draw03_OrcGrunt(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 9f, 3.6f);
            c.Rect(11, 6, 14, 10, Hex(0x4F311D));
            c.Rect(18, 6, 21, 10, Hex(0x362012));
            c.Orb(16f, 14f, 7.8f, 6.2f, Hex(0x98C964), Hex(0x6FA33E), Hex(0x436B20));
            c.Orb(15f, 21f, 5.2f, 4.2f, Hex(0xA8D672), Hex(0x7CB342), Hex(0x4A7324));
            // Tai nhon 2 ben
            c.Tri(9, 22, 11, 24, 12, 20, Hex(0x7CB342));
            c.Tri(22, 22, 20, 24, 19, 20, Hex(0x5A8C2A));
            // Giap vai da nau ben phai + dai cheo
            c.Orb(21f, 18f, 3.8f, 3.0f, Hex(0xB86B35), Hex(0x8A4A1F), Hex(0x542B10));
            c.Line(12, 12, 20, 17, Hex(0x7A3F1A), 2);
            if (!back)
            {
                c.Line(12, 21, 16, 21, Hex(0x2B4214), 1);
                // Luoi riu xam ban to truoc bung
                c.Orb(16f, 10f, 4.6f, 3.2f, Hex(0xE9ECEF), Hex(0x868E96), Hex(0x495057));
                c.Line(12, 8, 20, 8, Color.white, 1);
            }
            else
            {
                c.Line(12, 17, 21, 12, Hex(0x633315), 2);
                c.Orb(16f, 14f, 5.2f, 4.4f, Hex(0x7CB342), Hex(0x5A8C2A), Hex(0x3B5E1A));
            }
        }

        // 04: GOBLIN DUAL-BLADE (Goblin xanh non, chom toc vang, khan nhon, song dao cong bac)
        static void Draw04_GoblinDualBlade(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 8f, 3f);
            c.Rect(12, 6, 14, 9, Hex(0x4D3B19));
            c.Rect(18, 6, 20, 9, Hex(0x362810));
            c.Orb(16f, 12f, 4.8f, 4.2f, Hex(0xB5D959), Hex(0x82AB32), Hex(0x4E6B1A));
            // Toc vang nhon dinh dau + mu/tai xanh nhon
            c.Tri(15, 24, 13, 19, 18, 19, Hex(0xF5C542));
            c.Tri(19, 23, 16, 19, 20, 19, Hex(0xE0A826));
            c.Tri(10, 22, 13, 15, 19, 17, Hex(0xA3C947));
            c.Tri(23, 21, 14, 15, 19, 18, Hex(0x7AA12C));
            // Song dao cong 2 ben tay
            c.Line(10, 11, 5, 16, Hex(0xF1F3F5), 2);
            c.Line(5, 16, 6, 11, Hex(0xADB5BD), 2);
            c.Line(22, 11, 27, 15, Hex(0xF1F3F5), 2);
            c.Line(27, 15, 24, 10, Hex(0xADB5BD), 2);
            if (!back)
            {
                c.Line(13, 16, 18, 16, Hex(0x2B3D0E), 1);
            }
            else
            {
                c.Rect(13, 10, 19, 14, Hex(0x5C431C));
            }
        }

        // =====================================================================
        // STRIP 2: 05..09
        // =====================================================================

        // 05: ARMORED SIEGE BRUTE (Quai khong lo giap vai xuong-do gai, nga trang, giap cam-do)
        static void Draw05_ArmoredSiegeBrute(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 11f, 4f);
            Color boneLt = Hex(0xF0E6D2), boneMid = Hex(0xC7B89E), boneDk = Hex(0x82745E);
            Color redLt = Hex(0xE8593C), redMid = Hex(0xB82E18), redDk = Hex(0x6E180B);
            c.Rect(10, 6, 14, 11, redDk);
            c.Rect(18, 6, 22, 11, redDk);
            c.Orb(16f, 16f, 8.8f, 8.0f, redLt, redMid, redDk);
            // 2 khien vai tron khong lo vien xuong + tam do + gai nhon
            c.Orb(8f, 17f, 5.2f, 5.6f, boneLt, boneMid, boneDk);
            c.Orb(8f, 17f, 2.8f, 3.0f, redLt, redMid, redDk);
            c.Put(6, 22, boneLt); c.Put(5, 17, boneLt);
            c.Orb(24f, 17f, 5.2f, 5.6f, boneLt, boneMid, boneDk);
            c.Orb(24f, 17f, 2.8f, 3.0f, redLt, redMid, redDk);
            c.Put(26, 22, boneLt); c.Put(27, 17, boneLt);
            // Dau giap cam-do + 2 nga trang
            c.Orb(16f, 23f, 5.2f, 4.6f, boneLt, boneMid, boneDk);
            if (!back)
            {
                c.Rect(13, 21, 19, 25, redLt);
                c.Line(12, 20, 10, 24, Color.white, 2); // nga trai
                c.Line(20, 20, 22, 24, Color.white, 2); // nga phai
                c.Put(14, 23, Hex(0xFFE066)); c.Put(18, 23, Hex(0xFFE066));
            }
            else
            {
                c.Orb(16f, 18f, 6.2f, 5.8f, boneMid, boneDk, Hex(0x4F4536));
                c.Rect(14, 12, 18, 22, redMid);
            }
        }

        // 06: ORC SHAMAN (Orc xanh ao long trang kem, rau tam giac, vay do-nau, truong dau lau sung)
        static void Draw06_OrcShaman(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 8.5f, 3.4f);
            // Vay do-nau + dai vang
            c.Rect(11, 7, 21, 12, Hex(0x9E3D22));
            c.Rect(14, 7, 18, 10, Hex(0xE0A83B));
            c.Orb(16f, 15f, 6.8f, 5.2f, Hex(0x94C955), Hex(0x6A9E32), Hex(0x41661B));
            // Ao choang long kem phu vai
            c.Tri(16, 24, 9, 15, 23, 15, Hex(0xF2E5B8));
            c.Line(10, 16, 22, 16, Hex(0xC9B885), 1);
            // Tai nhon
            c.Put(11, 23, Hex(0x6A9E32)); c.Put(21, 23, Hex(0x6A9E32));
            // Truong go + dau lau co sung ben trai
            c.Line(7, 7, 7, 21, Hex(0x7A4B22), 2);
            c.Orb(7f, 23f, 2.8f, 2.5f, Color.white, Hex(0xE9DFC4), Hex(0x9E9173));
            c.Line(5, 25, 4, 28, Color.white, 1);
            c.Line(9, 25, 10, 28, Color.white, 1);
            if (!back)
            {
                // Rau tam giac kem dai
                c.Tri(16, 12, 13, 19, 19, 19, Hex(0xFFF3CF));
                c.Put(14, 21, Hex(0x2B4214)); c.Put(18, 21, Hex(0x2B4214));
            }
            else
            {
                c.Tri(16, 23, 10, 12, 22, 12, Hex(0xDFCFA0));
            }
        }

        // 07: BLUE FROST YETI (Nguoi tuyet long trang xu, mat/tai/nam dam xanh duong dam, 2 nga cong)
        static void Draw07_BlueFrostYeti(CanvasPx c, bool back)
        {
            DrawYetiBase(c, back, Hex(0x4E7396), Hex(0x2C4766), Hex(0x1B2D42));
        }

        // 08: CRIMSON FROST YETI (Nguoi tuyet long trang xu, sung/mat/nam dam do tham, 2 nga cong)
        static void Draw08_CrimsonFrostYeti(CanvasPx c, bool back)
        {
            DrawYetiBase(c, back, Hex(0xE05A47), Hex(0xB02F21), Hex(0x6E1910));
        }

        static void DrawYetiBase(CanvasPx c, bool back, Color accLt, Color accMid, Color accDk)
        {
            c.Shadow(16f, 6f, 10.5f, 3.8f);
            Color wLt = Color.white, wMid = Hex(0xDFEFF5), wDk = Hex(0x97B5C4);
            c.Rect(11, 6, 14, 11, wMid);
            c.Rect(18, 6, 21, 11, wDk);
            // Than long trang xu to
            c.Orb(16f, 16f, 8.8f, 7.8f, wLt, wMid, wDk);
            // 2 canh tay to ru xuong + nam dam mau accent
            c.Orb(8f, 14f, 3.6f, 5.4f, wLt, wMid, wDk);
            c.Orb(24f, 14f, 3.6f, 5.4f, wMid, wDk, Hex(0x6D8C9C));
            c.Orb(8f, 10f, 3.0f, 2.4f, accLt, accMid, accDk);
            c.Orb(24f, 10f, 3.0f, 2.4f, accLt, accMid, accDk);
            // Tai / sung mau accent
            c.Line(12, 23, 10, 27, accMid, 2);
            c.Line(19, 23, 21, 27, accMid, 2);
            if (!back)
            {
                c.Orb(14f, 19f, 3.2f, 2.8f, accLt, accMid, accDk);
                // Cap nga cong trang-xam lon 2 ben mom
                c.Line(11, 18, 6, 17, Hex(0xE0D7C5), 2);
                c.Line(6, 17, 7, 21, Color.white, 2);
                c.Line(17, 17, 19, 14, Hex(0xC2B7A3), 2);
                c.Line(19, 14, 18, 19, Hex(0xE0D7C5), 2);
            }
            else
            {
                c.Orb(16f, 19f, 7.2f, 5.4f, wLt, wMid, wDk);
                c.Line(13, 21, 19, 21, wDk, 2);
            }
        }

        // 09: ARMORED YETI TITAN (Yeti khong lo mu giap tim-xam, tai dai, nga cong buoc dai do, trong vai)
        static void Draw09_ArmoredYetiTitan(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 11.5f, 4f);
            Color wLt = Color.white, wMid = Hex(0xDCEAF2), wDk = Hex(0x8CA7BA);
            Color helmLt = Hex(0x9BA3BF), helmMid = Hex(0x6B728E), helmDk = Hex(0x3F455C);
            Color band = Hex(0xC94E28);
            c.Rect(10, 6, 14, 11, wDk);
            c.Rect(18, 6, 22, 11, wDk);
            c.Orb(16f, 15f, 9.6f, 8.4f, wLt, wMid, wDk);
            // 2 trong sung / go buoc dai do tren 2 vai
            c.Orb(7f, 18f, 4.4f, 4.8f, Hex(0xD9D4C7), Hex(0x9E998E), Hex(0x5E5B54));
            c.Line(5, 21, 10, 22, band, 2);
            c.Orb(25f, 18f, 4.4f, 4.8f, Hex(0xD9D4C7), Hex(0x9E998E), Hex(0x5E5B54));
            c.Line(22, 22, 27, 21, band, 2);
            // Tai dai vut len
            c.Line(12, 22, 10, 30, helmMid, 2);
            c.Line(20, 22, 23, 30, helmMid, 2);
            // Mu giap xam-tim
            c.Orb(16f, 22f, 5.5f, 4.4f, wLt, wMid, wDk);
            if (!back)
            {
                c.Orb(14f, 19f, 4.4f, 3.2f, helmLt, helmMid, helmDk);
                // Cap nga khong lo buoc dai do
                c.Line(10, 17, 5, 11, Hex(0xE8DEC8), 2);
                c.Line(5, 11, 9, 9, Color.white, 2);
                c.Line(18, 16, 22, 11, Hex(0xD4C9B2), 2);
                c.Line(22, 11, 17, 9, Hex(0xE8DEC8), 2);
                c.Put(19, 13, band);
            }
            else
            {
                c.Orb(16f, 18f, 7.5f, 6.2f, wLt, wMid, wDk);
                c.Rect(12, 20, 20, 23, helmMid);
            }
        }

        // =====================================================================
        // STRIP 3: 10..13
        // =====================================================================

        // 10: BONE WYVERN (Rong xuong bay canh doi nau-xam, dau lau trang co sung)
        static void Draw10_BoneWyvern(CanvasPx c, bool back)
        {
            c.Shadow(16f, 4f, 7f, 2.4f);
            Color drLt = Hex(0x998880), drMid = Hex(0x6E5D57), drDk = Hex(0x423531);
            // Canh doi xoe cao
            c.Tri(15, 17, 9, 29, 13, 21, drMid);
            c.Tri(13, 21, 9, 29, 16, 24, drLt);
            c.Tri(17, 17, 24, 28, 21, 19, drDk);
            c.Tri(21, 19, 24, 28, 18, 22, drMid);
            // Than & duoi rong
            c.Orb(17f, 15f, 4.8f, 3.8f, drLt, drMid, drDk);
            c.Line(21, 14, 26, 9, drDk, 2);
            c.Line(15, 12, 13, 9, drDk, 1);
            c.Line(19, 12, 20, 9, drDk, 1);
            if (!back)
            {
                // Dau lau trang co sung
                c.Orb(11f, 15f, 3.8f, 3.6f, Color.white, Hex(0xE8E2D5), Hex(0xACA496));
                c.Line(9, 17, 7, 22, Color.white, 2);
                c.Line(13, 17, 13, 21, Hex(0xE8E2D5), 2);
                c.Put(10, 15, Hex(0x2B1818));
                c.Line(10, 12, 12, 10, drDk, 2); // ham duoi
            }
            else
            {
                c.Orb(13f, 17f, 3.6f, 3.2f, Hex(0xE8E2D5), Hex(0xB8AFA0), drDk);
                c.Line(11, 19, 9, 23, Color.white, 1);
            }
        }

        // 11: ORC WOLF RIDER (Orc xanh giap vai nau + riu cuoi Soi xam mat vang ruc)
        static void Draw11_OrcWolfRider(CanvasPx c, bool back)
        {
            Draw16_DireWolf(c, back);
            // Orc xanh cuoi tren lung soi!
            c.Orb(17f, 20f, 4.4f, 4.2f, Hex(0x98C964), Hex(0x6FA33E), Hex(0x436B20));
            c.Orb(16f, 24f, 3.6f, 3.0f, Hex(0xA8D672), Hex(0x7CB342), Hex(0x4A7324));
            c.Orb(20f, 21f, 2.5f, 2.2f, Hex(0xB86B35), Hex(0x8A4A1F), Hex(0x542B10));
            c.Line(15, 18, 20, 22, Hex(0x7A3F1A), 1);
            // Riu bac ben hong
            c.Orb(22f, 16f, 2.6f, 2.4f, Hex(0xE9ECEF), Hex(0x868E96), Hex(0x495057));
            if (!back)
            {
                c.Line(14, 24, 17, 24, Hex(0x2B4214), 1);
            }
        }

        // 12: TORCH COLOSSUS (Nguoi khong lo ao trum xuong/da cong lung mang 2 lo duoc lua cam tren vai)
        static void Draw12_TorchColossus(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 11f, 4f);
            Color stLt = Hex(0xE3DEC9), stMid = Hex(0xB3AB96), stDk = Hex(0x6E6758);
            Color armDk = Hex(0x262930);
            c.Rect(10, 6, 14, 11, armDk);
            c.Rect(18, 6, 22, 11, armDk);
            // Than giap den + dai do + ao choang da trum dau dai
            c.Orb(16f, 15f, 9.2f, 8.2f, Hex(0x464B57), armDk, Hex(0x16181D));
            c.Line(11, 10, 21, 18, Hex(0xC93024), 2);
            c.Hood(16, 12, 8, 15, stLt, stMid, stDk, 0.35f);
            // 2 lo duoc chay ruc tren 2 vai
            c.Orb(8f, 20f, 3.2f, 2.4f, Hex(0xE0C275), Hex(0xA68338), Hex(0x5E471B));
            c.Orb(8f, 24f, 3.0f, 3.6f, Hex(0xFFF3BF), Hex(0xFF922B), Hex(0xE83E0A));
            c.Orb(24f, 20f, 3.2f, 2.4f, Hex(0xE0C275), Hex(0xA68338), Hex(0x5E471B));
            c.Orb(24f, 24f, 3.0f, 3.6f, Hex(0xFFF3BF), Hex(0xFF922B), Hex(0xE83E0A));
            if (!back)
            {
                c.Tri(15, 19, 13, 12, 18, 12, Hex(0x1A1C22));
                c.Put(14, 16, Hex(0xFFE066)); c.Put(17, 16, Hex(0xFFE066));
            }
            else
            {
                c.Hood(16, 10, 8, 17, stMid, stDk, Hex(0x454036), 0.35f);
            }
        }

        // 13: EMBER SPIDER (Nhen 6 chan giap tim-xam, mong do, bung cam-do chay ruc)
        static void Draw13_EmberSpider(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 10.5f, 3.6f);
            Color shLt = Hex(0x8E7A9C), shMid = Hex(0x5C4B6B), shDk = Hex(0x362B40);
            Color fireLt = Hex(0xFF922B), fireMid = Hex(0xE84118), fireDk = Hex(0x8C1D0B);
            // Bung lua nhieu dot cam-do o phia sau
            c.Orb(20f, 17f, 6.0f, 4.6f, fireLt, fireMid, fireDk);
            c.Line(18, 21, 24, 19, Hex(0xFFE066), 1);
            c.Line(17, 18, 23, 16, fireDk, 1);
            // 6 chan giap tim to co mong do
            int[] lx = { 7, 12, 17, 22 };
            for (int k = 0; k < lx.Length; k++)
            {
                c.Orb(lx[k], 13f, 2.8f, 4.4f, shLt, shMid, shDk);
                c.Tri(lx[k], 7, lx[k] - 2, 11, lx[k] + 2, 11, fireDk);
            }
            if (!back)
            {
                c.Orb(11f, 15f, 4.2f, 3.4f, fireLt, fireMid, fireDk);
                c.Put(9, 16, Hex(0xFFE066)); c.Put(12, 16, Hex(0xFFE066));
            }
            else
            {
                c.Orb(16f, 17f, 6.8f, 5.2f, fireLt, fireMid, fireDk);
                c.Line(12, 18, 20, 18, Hex(0xFFE066), 2);
            }
        }

        // =====================================================================
        // STRIP 4: 14..17
        // =====================================================================

        // 14: GREY OGRE BRUTE (Ogre xanh-xam nhat, nga trang to, bao tay da nau, chuy go dinh)
        static void Draw14_GreyOgreBrute(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 10.5f, 3.8f);
            Color skLt = Hex(0xC2D1D4), skMid = Hex(0x8BA0A6), skDk = Hex(0x52656B);
            c.Rect(10, 6, 14, 10, Hex(0x593420));
            c.Rect(18, 6, 22, 10, Hex(0x3D2214));
            c.Orb(16f, 16f, 8.6f, 7.6f, skLt, skMid, skDk);
            c.Orb(15f, 23f, 5.4f, 4.4f, skLt, skMid, skDk);
            // Tai nhon
            c.Tri(9, 25, 11, 22, 12, 26, skMid);
            c.Tri(23, 25, 20, 22, 19, 26, skDk);
            // Bao co tay da nau
            c.Rect(7, 11, 11, 15, Hex(0x9E6B43));
            c.Rect(21, 11, 25, 15, Hex(0x7A4F2F));
            if (!back)
            {
                // Cap nga trang to 2 ben
                c.Line(11, 21, 6, 22, Color.white, 2);
                c.Line(18, 21, 16, 19, Color.white, 2);
                c.Line(13, 24, 17, 24, Hex(0x2F3E42), 1);
                // Chuy go co gai trang ngang truoc
                c.Line(13, 11, 25, 11, Hex(0xB87B44), 3);
                c.Put(14, 13, Color.white); c.Put(16, 9, Color.white);
            }
            else
            {
                c.Orb(16f, 17f, 7.6f, 6.6f, skMid, skDk, Hex(0x38474D));
                c.Line(18, 12, 26, 16, Hex(0x8C582B), 3);
            }
        }

        // 15: GOBLIN SCOUT (Goblin xanh nho, mu nhon cao, khan quang co do, 1 dao bac)
        static void Draw15_GoblinScout(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 7f, 2.8f);
            c.Rect(12, 6, 14, 9, Hex(0x475E1D));
            c.Rect(18, 6, 20, 9, Hex(0x304013));
            c.Orb(16f, 12f, 4.4f, 4.0f, Hex(0x9BC748), Hex(0x6D9429), Hex(0x415916));
            // Khan quang co do
            c.Tri(16, 11, 12, 16, 20, 16, Hex(0xC92A2A));
            // Mu & tai xanh nhon cao
            c.Tri(14, 24, 11, 16, 19, 16, Hex(0xA8D455));
            c.Tri(23, 23, 15, 16, 19, 19, Hex(0x7DA632));
            // 1 dao bac ben phai
            c.Tri(26, 9, 21, 11, 22, 14, Hex(0xF1F3F5));
            if (!back)
            {
                c.Line(13, 17, 17, 17, Hex(0x26360A), 1);
            }
            else
            {
                c.Tri(16, 15, 13, 10, 19, 10, Hex(0x9C1F1F));
            }
        }

        // 16: DIRE WOLF (Soi xam-nau 4 chan long lung dung, mat cam ruc, nanh trang)
        static void Draw16_DireWolf(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 11f, 3.4f);
            Color fLt = Hex(0x9E9578), fMid = Hex(0x69614C), fDk = Hex(0x3D372A);
            c.Line(10, 11, 8, 6, fDk, 2);
            c.Line(14, 11, 14, 6, fMid, 2);
            c.Line(20, 11, 19, 6, fDk, 2);
            c.Line(24, 11, 25, 6, fDk, 2);
            // Than soi + bom lung gai nhon + duoi
            c.Orb(17f, 13f, 8.6f, 4.4f, fLt, fMid, fDk);
            c.Tri(12, 16, 15, 22, 18, 16, fLt);
            c.Tri(16, 16, 20, 20, 22, 15, fMid);
            c.Line(24, 13, 28, 16, fMid, 2);
            if (!back)
            {
                c.Orb(9f, 14f, 4.4f, 3.2f, fLt, fMid, fDk);
                c.Line(5, 13, 8, 15, fMid, 2); // mom soi
                c.Put(8, 15, Hex(0xFFE066));
                c.Put(9, 15, Hex(0xFF6B2B));
                c.Line(8, 12, 11, 11, Color.white, 1); // nanh trang
            }
            else
            {
                c.Orb(20f, 14f, 5.2f, 4.2f, fMid, fDk, Hex(0x262219));
                c.Orb(12f, 16f, 4.0f, 3.4f, fLt, fMid, fDk);
            }
        }

        // 17: ELDER ORC WARLOCK (Orc phap su ao trum cam-kem-do, truong dau lau sung + sach phep bia vang)
        static void Draw17_ElderOrcWarlock(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 9.5f, 3.6f);
            Color rLt = Hex(0xF0DFB8), rMid = Hex(0xC97D36), rDk = Hex(0x8C3118);
            c.Hood(17, 7, 8, 18, rLt, rMid, rDk, 0.45f);
            // Truong do + dau lau sung lon ben trai
            c.Line(7, 7, 7, 21, Hex(0xB82E1E), 2);
            c.Orb(7f, 23f, 3.2f, 2.8f, Color.white, Hex(0xEFE5C8), Hex(0xA69B7C));
            c.Line(4, 24, 3, 29, Color.white, 2);
            c.Line(10, 24, 11, 29, Color.white, 2);
            c.Put(6, 23, Hex(0x2B1D14)); c.Put(8, 23, Hex(0x2B1D14));
            if (!back)
            {
                // Mat orc xanh + rau dai kem
                c.Orb(16f, 18f, 4.4f, 3.4f, Hex(0x8DC44B), Hex(0x63942A), Hex(0x3B5E16));
                c.Tri(16, 10, 13, 17, 19, 17, Hex(0xFFF3CF));
                // Quyen sach phep bia cam vien vang
                c.Rect(18, 10, 25, 17, Hex(0xC95224));
                c.Line(18, 17, 25, 17, Hex(0xFFE066), 1);
                c.Line(18, 11, 18, 17, Hex(0xFFE066), 1);
                c.Orb(22f, 10f, 2.6f, 2.2f, Hex(0x8DC44B), Hex(0x63942A), Hex(0x3B5E16));
            }
            else
            {
                c.Hood(17, 8, 8, 17, rMid, rDk, Hex(0x52190B), 0.45f);
            }
        }

        // =====================================================================
        // STRIP 5: 18..22
        // =====================================================================

        // 18: VENOM SPIDER (Nhen doc xanh-ngoc dam, bung soc xanh la chanh + 3 gai cam-vang)
        static void Draw18_VenomSpider(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 10.5f, 3.6f);
            Color legLt = Hex(0x5B8CA3), legMid = Hex(0x2F5469), legDk = Hex(0x182E3B);
            // 6 chan dai sac nhon
            c.Line(12, 15, 5, 19, legMid, 2); c.Line(5, 19, 4, 8, legDk, 2);
            c.Line(14, 15, 9, 17, legLt, 2); c.Line(9, 17, 9, 7, legMid, 2);
            c.Line(16, 14, 15, 17, legLt, 2); c.Line(15, 17, 15, 6, legMid, 2);
            c.Line(20, 15, 25, 17, legDk, 2); c.Line(25, 17, 25, 8, legDk, 2);
            // Bung soc xanh la + 3 gai cam-vang
            c.Orb(21f, 16f, 6.2f, 5.4f, Hex(0x426E85), legMid, legDk);
            c.Line(18, 20, 23, 12, Hex(0x94D82D), 2);
            c.Line(22, 20, 25, 14, Hex(0x74B816), 2);
            c.Line(19, 21, 24, 24, Hex(0xFF922B), 2);
            c.Line(21, 19, 27, 21, Hex(0xFFD43B), 2);
            c.Line(22, 17, 27, 17, Hex(0xE8590C), 2);
            if (!back)
            {
                c.Orb(12f, 13f, 3.6f, 3.0f, legLt, legMid, legDk);
                c.Put(11, 14, Hex(0xA9E34B)); c.Put(13, 14, Hex(0xA9E34B));
            }
            else
            {
                c.Orb(16f, 16f, 6.8f, 5.6f, Hex(0x426E85), legMid, legDk);
                c.Line(13, 18, 19, 18, Hex(0x94D82D), 2);
                c.Line(14, 21, 18, 24, Hex(0xFF922B), 2);
            }
        }

        // 19: SPIDERLING (Nhen con xanh-xam nho nhan)
        static void Draw19_Spiderling(CanvasPx c, bool back)
        {
            c.Shadow(16f, 8f, 6.5f, 2.4f);
            Color sLt = Hex(0x8BA3B5), sMid = Hex(0x566D80), sDk = Hex(0x2B3945);
            c.Line(12, 12, 9, 9, sMid, 2);
            c.Line(15, 12, 13, 8, sLt, 2);
            c.Line(18, 12, 18, 8, sDk, 2);
            c.Line(20, 13, 23, 10, sDk, 2);
            c.Orb(19f, 14f, 4.2f, 3.6f, sLt, sMid, sDk);
            if (!back)
            {
                c.Orb(13f, 13f, 3.0f, 2.6f, sLt, sMid, sDk);
                c.Put(12, 14, Hex(0xFFE066));
            }
            else
            {
                c.Orb(16f, 14f, 4.6f, 3.8f, sLt, sMid, sDk);
            }
        }

        // 20: HAUNTED TREANT (Quai cay co thu nau, tan la reu xanh dam + canh kho, mat vang sang)
        static void Draw20_HauntedTreant(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 10.5f, 3.8f);
            Color bLt = Hex(0x9C6B4B), bMid = Hex(0x6E4730), bDk = Hex(0x42281A);
            Color lfLt = Hex(0x4E8AC7), lfMid = Hex(0x2B568A), lfDk = Hex(0x1C3459);
            c.Rect(11, 6, 14, 11, bDk);
            c.Rect(18, 6, 21, 11, bDk);
            // Than cay & 2 tay go to nhu bua
            c.Orb(16f, 14f, 7.2f, 6.6f, bLt, bMid, bDk);
            c.Line(9, 17, 6, 9, bMid, 4);
            c.Line(22, 17, 25, 9, bDk, 4);
            // Tan la xanh dam chom tren vai & dau + cac canh cay nhon
            c.Orb(16f, 22f, 9.6f, 4.8f, lfLt, lfMid, lfDk);
            c.Line(12, 24, 10, 29, bMid, 2);
            c.Line(16, 25, 16, 30, bLt, 2);
            c.Line(21, 24, 24, 28, bDk, 2);
            if (!back)
            {
                // Mat vo cay + 2 mat vang sang
                c.Tri(14, 13, 10, 20, 18, 20, bMid);
                c.Put(13, 18, Hex(0xFFE066)); c.Put(16, 18, Hex(0xFFE066));
            }
            else
            {
                c.Orb(16f, 18f, 7.6f, 5.4f, lfMid, lfDk, Hex(0x14223B));
            }
        }

        // 21: BROOD QUEEN SPIDER (Nhen chua giap xam-xanh khong lo, mat cam ruc, dau chan nhuom do)
        static void Draw21_BroodQueenSpider(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 11.5f, 4f);
            Color arLt = Hex(0x708394), arMid = Hex(0x43515E), arDk = Hex(0x232B33);
            Color red = Hex(0xB82525);
            // 6 chan giap to mong do tham
            int[] xs = { 6, 11, 16, 21, 26 };
            for (int k = 0; k < xs.Length; k++)
            {
                c.Line(xs[k], 17, xs[k] - 1, 9, arMid, 3);
                c.Line(xs[k] - 1, 11, xs[k] - 2, 7, red, 2);
            }
            // Giap lung sac nhon
            c.Orb(18f, 18f, 8.2f, 6.2f, arLt, arMid, arDk);
            c.Tri(15, 22, 18, 28, 23, 21, arMid);
            if (!back)
            {
                c.Orb(13f, 18f, 5.4f, 4.2f, arLt, arMid, arDk);
                c.Ellipse(11f, 18f, 2.2f, 1.5f, Hex(0xFF922B));
                c.Put(11, 18, Hex(0xFFE066));
                c.Put(15, 19, Hex(0xFF6B2B));
            }
            else
            {
                c.Orb(16f, 18f, 8.6f, 6.2f, arMid, arDk, Hex(0x161B21));
                c.Line(12, 20, 20, 20, red, 2);
            }
        }

        // 22: CRIMSON HARPY (Quai bay giap xanh-tim, canh long vu do-cam ruc lua)
        static void Draw22_CrimsonHarpy(CanvasPx c, bool back)
        {
            c.Shadow(16f, 4f, 6.8f, 2.4f);
            Color wLt = Hex(0xFF7B29), wMid = Hex(0xD9381E), wDk = Hex(0x7A1C1C);
            Color arLt = Hex(0x748FFC), arMid = Hex(0x4C529E), arDk = Hex(0x292C5E);
            // Doi canh long vu do-cam bung chay
            c.Tri(14, 16, 6, 28, 16, 22, wLt);
            c.Tri(16, 17, 25, 29, 23, 15, wMid);
            c.Tri(17, 18, 22, 24, 21, 17, Hex(0x4E3259));
            // Duoi lua & chan xanh
            c.Tri(19, 13, 23, 8, 17, 10, wLt);
            c.Line(15, 12, 14, 7, arDk, 2);
            c.Line(18, 12, 19, 7, arDk, 2);
            // Than & mu chim xanh-tim
            c.Orb(14f, 15f, 4.4f, 4.6f, arLt, arMid, arDk);
            c.Orb(11f, 19f, 3.8f, 3.2f, arLt, arMid, arDk);
            if (!back)
            {
                c.Put(10, 18, Hex(0xF5D0A9));
                c.Put(12, 18, Hex(0xFFE066));
            }
            else
            {
                c.Line(15, 13, 15, 22, wMid, 2);
            }
        }

        // =====================================================================
        // STRIP 6: 23..26
        // =====================================================================

        // 23: FLAME CENTAUR SORCERESS (Nhan ma nu than nau, giap xanh, toc xanh, sung cuu, tay boc lua)
        static void Draw23_FlameCentaurSorceress(CanvasPx c, bool back)
        {
            c.Shadow(16f, 5f, 8.5f, 3f);
            Color hLt = Hex(0xA6754B), hMid = Hex(0x7A4F2B), hDk = Hex(0x4A2E17);
            Color blLt = Hex(0x74A8F0), blMid = Hex(0x4668B8), blDk = Hex(0x283C75);
            // 4 chan ngua & than ngua nau
            c.Line(12, 10, 11, 6, hDk, 2);
            c.Line(16, 10, 16, 6, hMid, 2);
            c.Line(20, 10, 21, 6, hDk, 2);
            c.Orb(17f, 12f, 6.2f, 3.6f, hLt, hMid, hDk);
            c.Line(22, 13, 25, 16, hLt, 2);
            // Than tren nhan ma giap xanh + toc xanh
            c.Orb(14f, 18f, 3.8f, 4.4f, blLt, blMid, blDk);
            c.Orb(17f, 21f, 3.2f, 3.6f, blLt, blMid, blDk); // toc xanh sau lung
            c.Orb(14f, 23f, 2.8f, 2.6f, Hex(0xF5D7B8), Hex(0xD9B391), Hex(0x9E7A5B));
            // Sung cuu cong 2 ben dau
            c.Line(12, 25, 9, 28, hLt, 2);
            c.Line(16, 25, 21, 27, hLt, 2);
            if (!back)
            {
                // 2 ban tay boc lua ruc cam-vang
                c.Orb(9f, 16f, 2.2f, 2.2f, Hex(0xFFF3BF), Hex(0xFF922B), Hex(0xE83E0A));
                c.Orb(18f, 16f, 2.2f, 2.2f, Hex(0xFFF3BF), Hex(0xFF922B), Hex(0xE83E0A));
            }
            else
            {
                c.Orb(15f, 20f, 4.2f, 4.8f, blLt, blMid, blDk);
            }
        }

        // 24: ARMORED CENTAUR KNIGHT (Nhan ma ky si giap bac, mu sung kinh cam, cam kich dai)
        static void Draw24_ArmoredCentaurKnight(CanvasPx c, bool back)
        {
            c.Shadow(16f, 5f, 9.5f, 3.2f);
            Color hMid = Hex(0x6E4230), hDk = Hex(0x402419);
            Color stLt = Hex(0xE9ECEF), stMid = Hex(0x9AA3AD), stDk = Hex(0x4E555E);
            Color red = Hex(0xD94126);
            // Than ngua nau + yen do + duoi bac
            c.Rect(11, 6, 14, 10, hDk);
            c.Rect(19, 6, 22, 10, hDk);
            c.Orb(17f, 12f, 6.8f, 4.0f, hMid, hDk, Hex(0x2B160E));
            c.Rect(16, 14, 22, 16, red);
            c.Line(23, 14, 25, 10, stLt, 2);
            // Giap hiep si bac + mu sung
            c.Orb(14f, 19f, 4.8f, 5.0f, stLt, stMid, stDk);
            c.Orb(14f, 24f, 3.6f, 3.2f, stLt, stMid, stDk);
            c.Line(11, 25, 10, 29, stLt, 2);
            c.Line(17, 25, 18, 29, stLt, 2);
            // Cay kich/riu dai cheo
            c.Line(7, 12, 24, 26, Hex(0x5C3A21), 2);
            c.Tri(20, 28, 24, 23, 17, 23, stLt);
            if (!back)
            {
                c.Line(12, 23, 16, 23, Hex(0xFF7B29), 2);
                c.Put(14, 23, Hex(0xFFF3BF));
            }
            else
            {
                c.Rect(12, 15, 17, 22, red);
            }
        }

        // 25: SYLVAN WRAITH (Linh hon rung toc lua xanh ngoc, mat na sung, sung nhanh cay, canh hoa tim)
        static void Draw25_SylvanWraith(CanvasPx c, bool back)
        {
            c.Shadow(16f, 5f, 7.5f, 2.6f);
            Color pLt = Hex(0xD96EE8), pMid = Hex(0x9C36B5), pDk = Hex(0x4F1A61);
            Color cLt = Hex(0xE3FAFC), cMid = Hex(0x3BC9DB), cDk = Hex(0x1098AD);
            c.Glow(17f, 23f, 8f, 7f, new Color(0.23f, 0.85f, 0.95f, 0.35f));
            // Lua toc xanh ngoc phia sau dau
            c.Orb(18f, 23f, 6.2f, 5.4f, cLt, cMid, cDk);
            // Sung nhanh cay 2 ben
            c.Line(10, 23, 5, 27, Hex(0xA68356), 2);
            c.Line(21, 23, 27, 27, Hex(0xA68356), 2);
            // Co ao canh hoa tim nhieu lop
            c.Hood(16, 7, 7, 10, pLt, pMid, pDk, 0.45f);
            c.Tri(15, 14, 6, 20, 12, 12, pMid);
            c.Tri(17, 14, 27, 22, 20, 12, pLt);
            c.Tri(17, 12, 26, 17, 19, 10, pMid);
            // Dau mat na trang-xanh 2 tai sung
            c.Orb(14f, 20f, 4.2f, 4.2f, Color.white, Hex(0xC5D4E8), Hex(0x788AA6));
            c.Line(12, 23, 11, 28, Color.white, 2);
            c.Line(16, 23, 19, 27, Color.white, 2);
            if (!back)
            {
                c.Put(12, 20, cMid); c.Put(15, 20, cMid);
                c.Put(14, 23, cLt);
            }
            else
            {
                c.Orb(16f, 21f, 6.4f, 5.2f, cLt, cMid, cDk);
                c.Hood(16, 8, 8, 12, pMid, pDk, Hex(0x2E0D3B), 0.45f);
            }
        }

        // 26: OBSIDIAN SHIELD GUARD (Ve binh giap den-do, mat cam hinh tam giac, khien dung nham nut lua)
        static void Draw26_ObsidianShieldGuard(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 10.5f, 3.8f);
            Color obLt = Hex(0x575761), obMid = Hex(0x2E2E36), obDk = Hex(0x16161C);
            Color red = Hex(0xC93424), lava = Hex(0xFF7B1A), hot = Hex(0xFFE066);
            c.Rect(10, 6, 14, 11, obDk);
            c.Rect(18, 6, 22, 11, obDk);
            c.Orb(15f, 15f, 7.8f, 7.2f, obLt, obMid, obDk);
            c.Rect(11, 10, 19, 14, red); // vay giap do
            c.Orb(9f, 19f, 3.6f, 3.6f, Hex(0xE8593C), red, Hex(0x6E180B)); // vai do
            c.Orb(15f, 23f, 5.0f, 4.6f, obLt, obMid, obDk);
            if (!back)
            {
                // Mat cam tam giac ruc sang
                c.Tri(15, 25, 12, 22, 18, 22, lava);
                c.Put(15, 23, hot);
                // Khien den khong lo nut mach dung nham ben phai
                c.Rect(18, 8, 27, 23, obMid);
                c.Rect(19, 9, 26, 22, obDk);
                c.Line(18, 22, 27, 22, obLt, 1);
                c.Line(20, 18, 25, 15, red, 2);
                c.Line(25, 15, 22, 10, lava, 2);
                c.Put(24, 14, hot);
            }
            else
            {
                c.Rect(10, 9, 20, 21, obDk);
                c.Line(15, 10, 15, 21, red, 2);
                c.Rect(21, 9, 26, 22, obMid);
            }
        }

        // =====================================================================
        // STRIP 7: 27..31
        // =====================================================================

        // 27: DARK FLAME CULTIST (Phap su mu den nhon cao, mat tam giac lua cam, ve ao do, truong ngon lua)
        static void Draw27_DarkFlameCultist(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 8.5f, 3.2f);
            Color bkLt = Hex(0x4D4D57), bkMid = Hex(0x28282E), bkDk = Hex(0x141418);
            Color red = Hex(0xB82E2E);
            c.Hood(17, 7, 8, 22, bkLt, bkMid, bkDk, 0.12f);
            // Truong go dau ngon lua cam ben trai
            c.Line(7, 7, 7, 21, Hex(0x7A4B26), 2);
            c.Rect(6, 21, 8, 22, Hex(0x5E6470));
            c.Tri(7, 29, 5, 23, 9, 23, Hex(0xFF7B1A));
            c.Put(7, 25, Hex(0xFFE066));
            if (!back)
            {
                // Co ao be do 2 ben + mat tam giac lua
                c.Line(12, 18, 13, 10, red, 2);
                c.Line(22, 18, 21, 10, red, 2);
                c.Tri(17, 23, 14, 18, 20, 18, Hex(0xFF6B1A));
                c.Tri(17, 22, 15, 19, 19, 19, Hex(0xFFE066));
            }
            else
            {
                c.Line(17, 8, 17, 22, red, 2);
            }
        }

        // 28: SHADOW FLAME ASSASSIN (Sat thu trum dau den, khan/ao choang do, thanh dai dao lua den-cam)
        static void Draw28_ShadowFlameAssassin(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 8.5f, 3.2f);
            Color bkLt = Hex(0x4D4D57), bkMid = Hex(0x26262C), bkDk = Hex(0x141418);
            Color redLt = Hex(0xD94136), redMid = Hex(0x9E241E), redDk = Hex(0x5E1210);
            c.Rect(12, 6, 15, 11, bkDk);
            c.Rect(18, 6, 21, 11, bkDk);
            // Ao choang do tung bay phia sau
            c.Tri(17, 20, 24, 9, 14, 9, redDk);
            c.Orb(16f, 15f, 5.2f, 5.0f, bkLt, bkMid, bkDk);
            c.Rect(11, 17, 22, 20, redMid); // khan do
            c.Hood(16, 19, 6, 9, bkLt, bkMid, bkDk, 0.25f);
            // Dai dao lua rang cua den-cam ben trai
            c.Line(10, 12, 4, 24, bkMid, 3);
            c.Line(4, 24, 6, 17, Hex(0xFF6B1A), 2);
            c.Put(5, 22, Hex(0xFFE066)); c.Put(9, 11, Hex(0xFFE066));
            if (!back)
            {
                c.Tri(15, 24, 13, 20, 18, 20, Hex(0xFF7B1A));
                c.Put(15, 22, Hex(0xFFE066));
                c.Rect(20, 13, 22, 17, Hex(0xE8C49B)); // canh tay tran
            }
            else
            {
                c.Hood(16, 8, 7, 13, redLt, redMid, redDk, 0.5f);
            }
        }

        // 29: DRAKE RIDER (Ky si giap den cam thuong cuoi rong xam-nau co sung do)
        static void Draw29_DrakeRider(CanvasPx c, bool back)
        {
            c.Shadow(16f, 4f, 8f, 2.8f);
            Color drLt = Hex(0xA6998C), drMid = Hex(0x75695E), drDk = Hex(0x473F38);
            Color red = Hex(0xD9381E);
            // Canh rong xam-nau
            c.Tri(14, 16, 11, 27, 17, 20, drMid);
            c.Tri(17, 16, 23, 27, 21, 16, drLt);
            // Than & duoi rong
            c.Orb(16f, 13f, 5.4f, 4.0f, drLt, drMid, drDk);
            c.Line(20, 12, 25, 9, drDk, 2);
            // Ky si giap den + ngon lua do + cay thuong dai
            c.Orb(16f, 19f, 3.4f, 3.6f, Hex(0x4D4D57), Hex(0x26262C), Hex(0x141418));
            c.Put(17, 23, Hex(0xFF6B1A)); c.Put(17, 24, Hex(0xFFE066));
            c.Line(13, 18, 24, 12, Hex(0x3B3E47), 2); // thuong dai
            if (!back)
            {
                // Dau rong sung do + mat cam
                c.Orb(10f, 12f, 3.4f, 2.8f, drMid, drDk, Hex(0x26211D));
                c.Line(9, 14, 8, 19, red, 2);
                c.Line(12, 14, 12, 18, red, 2);
                c.Put(10, 12, Hex(0xFF922B));
                c.Put(15, 20, Hex(0xFF922B));
            }
            else
            {
                c.Orb(15f, 19f, 3.8f, 3.6f, Hex(0x26262C), Hex(0x141418), Hex(0x0D0D10));
            }
        }

        // 30: SKULL REAPER (Tu than ao choang bong dem, khung xuong trang, ho lua cam, vai dau lau + dai do)
        static void Draw30_SkullReaper(CanvasPx c, bool back)
        {
            c.Shadow(16f, 5f, 9.5f, 3.2f);
            Color clLt = Hex(0x4B525C), clMid = Hex(0x292D33), clDk = Hex(0x15171A);
            Color bnLt = Color.white, bnMid = Hex(0xD9D4C7), bnDk = Hex(0x8C877D);
            c.Hood(16, 6, 9, 22, clLt, clMid, clDk, 0.45f);
            // 2 vai dau lau xuong trang + dai vai do ruc
            c.Orb(23f, 19f, 4.4f, 5.2f, bnLt, bnMid, bnDk);
            c.Line(22, 23, 26, 21, Hex(0xFF5400), 2);
            c.Rect(21, 9, 24, 15, Hex(0xE03118));
            c.Put(22, 18, clDk); c.Put(24, 18, clDk);
            // Khung xuong trang cong quanh mu
            c.Line(8, 12, 12, 24, bnLt, 3);
            c.Line(12, 24, 18, 22, bnMid, 3);
            c.Line(18, 22, 19, 12, bnDk, 2);
            if (!back)
            {
                // Ho mat lua dung nham chay ruc
                c.Orb(14f, 17f, 3.4f, 4.4f, Hex(0xFFE066), Hex(0xFF6B1A), Hex(0x9E1F0A));
            }
            else
            {
                c.Hood(16, 7, 9, 20, clMid, clDk, Hex(0x0D0F12), 0.45f);
                c.Line(10, 21, 22, 21, bnMid, 2);
            }
        }

        // 31: RED MAGMA ORC (Orc do-cam chay ruc, mat trang gian du, giap vai nau + riu xam)
        static void Draw31_RedMagmaOrc(CanvasPx c, bool back)
        {
            c.Shadow(16f, 6f, 9f, 3.6f);
            c.Rect(11, 6, 14, 10, Hex(0x4F2A1A));
            c.Rect(18, 6, 21, 10, Hex(0x361B10));
            c.Orb(16f, 14f, 7.8f, 6.2f, Hex(0xFF7B3B), Hex(0xE84B18), Hex(0x99280B));
            c.Orb(15f, 21f, 5.2f, 4.2f, Hex(0xFF8C4D), Hex(0xF0541E), Hex(0xA62D0C));
            c.Tri(9, 22, 11, 24, 12, 20, Hex(0xF0541E));
            c.Tri(22, 22, 20, 24, 19, 20, Hex(0xB8320D));
            c.Orb(21f, 18f, 3.8f, 3.0f, Hex(0xA66232), Hex(0x75411D), Hex(0x47250E));
            c.Line(12, 12, 20, 17, Hex(0x633315), 2);
            if (!back)
            {
                // Doi mat trang sac lanh
                c.Line(11, 21, 13, 21, Color.white, 1);
                c.Line(16, 21, 18, 21, Color.white, 1);
                c.Orb(16f, 10f, 4.6f, 3.2f, Hex(0xE9ECEF), Hex(0x868E96), Hex(0x495057));
                c.Line(12, 8, 20, 8, Color.white, 1);
            }
            else
            {
                c.Line(12, 17, 21, 12, Hex(0x522910), 2);
                c.Orb(16f, 14f, 5.2f, 4.4f, Hex(0xE84B18), Hex(0xB8320D), Hex(0x731C06));
            }
        }

        // =====================================================================
        // 5 DEDICATED MAP BOSSES (48x48 ULTRA-HD PIXEL ART, FRONT + BACK!)
        // =====================================================================

        // BOSS 1 (Map 1): ORC WARLORD KING (Anh Boss 1 — Orc cam khong lo, toc bui trang, vai gai do-xuong, dai dao me!)
        static void DrawBoss01_OrcWarlordKing(CanvasPx c, bool back)
        {
            c.Shadow(24f, 8f, 17f, 6f);
            Color skLt = Hex(0xFF8C42), skMid = Hex(0xE05A1E), skDk = Hex(0x96310D);
            Color bnLt = Hex(0xF5EEDB), bnMid = Hex(0xC9BFA3), bnDk = Hex(0x7D745E);
            Color rdLt = Hex(0xE6493A), rdMid = Hex(0xB0251C), rdDk = Hex(0x69120D);
            Color brn = Hex(0x8A4E24);

            // Chan vung chai
            c.Rect(14, 8, 20, 16, Hex(0x4F2A17));
            c.Rect(27, 8, 33, 16, Hex(0x361C0E));

            // Than co bap cam khong lo
            c.Orb(24f, 23f, 13.5f, 11.5f, skLt, skMid, skDk);
            // That lung xuong + ngoc do
            c.Rect(13, 15, 34, 19, bnMid);
            c.Orb(19f, 17f, 3.2f, 2.8f, rdLt, rdMid, rdDk);
            // Dai da nau cheo nguc
            c.Line(15, 19, 27, 30, brn, 4);

            // 2 vai giap gai khong lo (vien xuong + nen do + gai trang nhon!)
            c.Orb(11f, 31f, 7.2f, 6.8f, bnLt, bnMid, bnDk);
            c.Orb(11f, 31f, 4.2f, 3.8f, rdLt, rdMid, rdDk);
            c.Tri(5, 35, 9, 34, 8, 31, bnLt);
            c.Tri(11, 39, 13, 35, 9, 35, bnLt);

            c.Orb(34f, 30f, 8.8f, 7.8f, bnLt, bnMid, bnDk);
            c.Orb(35f, 31f, 5.4f, 4.6f, rdLt, rdMid, rdDk);
            c.Tri(33, 35, 35, 31, 31, 31, bnLt);
            c.Tri(39, 36, 41, 32, 37, 32, bnLt);

            // 2 gang tay gai do-xuong
            c.Orb(9f, 19f, 4.5f, 4.2f, bnLt, bnMid, bnDk);
            c.Orb(36f, 18f, 6.2f, 5.2f, bnLt, bnMid, bnDk);
            c.Orb(37f, 18f, 3.6f, 3.0f, rdLt, rdMid, rdDk);
            c.Put(37, 17, bnLt); c.Put(41, 19, bnLt);

            // Dau + bui toc duoi ngua trang cao
            c.Orb(25f, 41f, 5.5f, 5.0f, bnLt, bnMid, bnDk);
            c.Line(21, 39, 27, 39, rdMid, 2); // day buoc toc do
            c.Orb(21f, 34f, 6.0f, 5.6f, skLt, skMid, skDk);

            if (!back)
            {
                // Mat na son chien trang + 2 nga nhon sac
                c.Orb(20f, 32f, 4.8f, 3.6f, bnLt, bnMid, bnDk);
                c.Rect(17, 33, 23, 36, skMid);
                c.Line(17, 33, 14, 37, Color.white, 2); // nga trai
                c.Line(22, 33, 22, 37, Color.white, 2); // nga phai
                c.Put(19, 34, Hex(0xFFE066)); c.Put(21, 34, Hex(0xFFE066));

                // DAI DAO ME CONG KHONG LO ngang truoc bung + chuoi kiem hinh thap!
                c.Line(9, 17, 14, 11, Hex(0xF1F3F5), 5);
                c.Line(14, 11, 29, 11, Hex(0xDEE2E6), 5);
                c.Line(11, 15, 29, 15, Hex(0x868E96), 3);
                // Chuoi kiem hinh thap ben phai
                c.Rect(29, 8, 32, 16, Hex(0xCED4DA));
                c.Rect(27, 11, 34, 13, Hex(0xADB5BD));
            }
            else
            {
                // Mat lung: dai lung cam rong + toc bui trang ru xuong + luoi dao tho ra ben phai
                c.Orb(24f, 26f, 11.5f, 9.5f, skMid, skDk, Hex(0x6E2208));
                c.Line(15, 29, 33, 19, brn, 4);
                c.Orb(24f, 38f, 6.2f, 5.8f, bnLt, bnMid, bnDk);
                c.Line(32, 13, 43, 17, Hex(0xCED4DA), 4);
            }
        }

        // BOSS 2 (Map 2 / Frost Boss): FROST YETI BEHEMOTH (Anh Boss 2 — Yeti chua khong lo mu giap tim, 2 trong sung vai buoc dai do!)
        static void DrawBoss02_FrostYetiBehemoth(CanvasPx c, bool back)
        {
            c.Shadow(24f, 8f, 18f, 6.2f);
            Color wLt = Color.white, wMid = Hex(0xDFEEF5), wDk = Hex(0x8FAEC2);
            Color hmLt = Hex(0x9BA3BF), hmMid = Hex(0x6B728E), hmDk = Hex(0x3D4259);
            Color hornLt = Hex(0xE8E0CC), hornMid = Hex(0xB8AF9B), hornDk = Hex(0x6E6759);
            Color band = Hex(0xC94722);

            // Chan & bung tuyet day
            c.Rect(13, 8, 20, 16, wDk);
            c.Rect(28, 8, 35, 16, wDk);
            c.Orb(24f, 23f, 15.5f, 13.5f, wLt, wMid, wDk);

            // 2 canh tay long xu khong lo + vuot xanh-tim sam
            c.Orb(11f, 20f, 6.4f, 9.2f, wLt, wMid, wDk);
            c.Orb(38f, 20f, 6.4f, 9.2f, wMid, wDk, Hex(0x698599));
            c.Orb(13f, 12f, 4.6f, 3.2f, hmMid, hmDk, Hex(0x252838));
            c.Orb(37f, 13f, 4.6f, 3.2f, hmMid, hmDk, Hex(0x252838));

            // 2 trong sung cong khong lo 2 ben vai buoc dai da do!
            c.Orb(13f, 31f, 8.2f, 6.4f, hornLt, hornMid, hornDk);
            c.Line(12, 36, 17, 26, band, 3);
            c.Orb(18f, 28f, 4.4f, 4.6f, hornMid, hornDk, Hex(0x454038));

            c.Orb(36f, 30f, 7.6f, 6.2f, hornLt, hornMid, hornDk);
            c.Line(33, 35, 38, 26, band, 3);

            // Mom tuyet + 2 tai nhon dai vut len troi
            c.Orb(26f, 33f, 8.2f, 7.2f, wLt, wMid, wDk);
            c.Line(22, 34, 19, 44, hmMid, 3);
            c.Line(33, 34, 36, 44, hmMid, 3);

            if (!back)
            {
                // Mat na giap tim-xam sac goc
                c.Orb(28f, 28f, 6.8f, 4.8f, hmLt, hmMid, hmDk);
                // Cap nga nga voi cong khong lo buoc dai do!
                c.Line(24, 26, 20, 18, hornLt, 4);
                c.Line(20, 18, 26, 17, Color.white, 3);
                c.Line(21, 22, 24, 21, band, 2);
                c.Line(33, 25, 38, 17, hornMid, 4);
                c.Line(38, 17, 34, 15, hornLt, 3);
            }
            else
            {
                c.Orb(24f, 27f, 13.5f, 11.2f, wLt, wMid, wDk);
                c.Line(17, 32, 31, 32, hmMid, 3);
            }
        }

        // BOSS 3 (Map 3 / Shadow Boss): SYLVAN WRAITH EMPRESS (Anh Boss 3 — Nu hoang linh hon re cay, ao tim, toc lua xanh, truong trang khuyet!)
        static void DrawBoss03_SylvanWraithEmpress(CanvasPx c, bool back)
        {
            c.Shadow(24f, 7f, 14f, 4.6f);
            Color rtLt = Hex(0x9E724D), rtMid = Hex(0x6E4B30), rtDk = Hex(0x3D2616);
            Color pLt = Hex(0xD96EE8), pMid = Hex(0x8E3AA8), pDk = Hex(0x4A1D5E);
            Color cLt = Hex(0xE3FAFC), cMid = Hex(0x3BC9DB), cDk = Hex(0x1098AD);

            // Hao quang xanh ngoc phia sau dau & ngoc truong
            c.Glow(26f, 38f, 10f, 9f, new Color(0.24f, 0.88f, 0.96f, 0.38f));
            c.Glow(10f, 38f, 6f, 6f, new Color(0.24f, 0.88f, 0.96f, 0.42f));

            // Chan vay re cay xoan cuon to
            c.Orb(24f, 10f, 11.5f, 5.4f, rtLt, rtMid, rtDk);
            c.Line(14, 11, 17, 20, rtMid, 3);
            c.Line(29, 10, 26, 22, rtLt, 3);
            c.Line(35, 10, 31, 15, rtDk, 3);

            // Than vay tim quy phai + ao choang tim tung bay ben phai
            c.Hood(23, 11, 6, 17, pLt, pMid, pDk, 0.72f);
            c.Tri(27, 29, 43, 18, 30, 14, pDk);
            c.Tri(27, 29, 42, 21, 31, 18, pMid);

            // Canh hoa tim xoe tren vai + tay trang thon
            c.Tri(23, 30, 36, 37, 27, 28, pLt);
            c.Tri(25, 29, 38, 32, 28, 26, pMid);
            c.Tri(22, 30, 15, 35, 19, 27, pMid);
            c.Line(28, 28, 39, 28, Color.white, 2); // tay phai dua ra

            // Lua toc xanh ngoc + cap sung nhanh cay rong
            c.Orb(26f, 39f, 6.2f, 5.6f, cLt, cMid, cDk);
            c.Line(19, 36, 13, 41, rtLt, 2); c.Line(15, 40, 15, 43, rtLt, 1);
            c.Line(28, 36, 36, 42, rtLt, 2); c.Line(33, 40, 33, 44, rtLt, 1);

            // Mat na sung trang-xanh
            c.Orb(22f, 34f, 4.2f, 4.4f, Color.white, Hex(0xC5D4E8), Hex(0x788AA6));
            c.Line(20, 37, 19, 41, Color.white, 2);
            c.Line(24, 37, 26, 41, Color.white, 2);

            // Truong bac luoi liem trang khuyet + ngoc xanh sang ruc ben trai
            c.Line(12, 8, 9, 35, Hex(0x6E5B7D), 2);
            c.Tri(8, 43, 5, 35, 11, 35, Hex(0xCED4DA));
            c.Tri(8, 42, 7, 36, 11, 38, Hex(0x495057));
            c.Orb(10f, 38f, 2.6f, 2.6f, Color.white, cLt, cMid);
            c.Orb(11f, 26f, 2.2f, 2.2f, Color.white, Hex(0xD8E2F0), Hex(0x8697B0)); // tay cam truong

            if (!back)
            {
                c.Put(21, 34, cMid); c.Put(23, 34, cMid);
                c.Orb(23f, 27f, 3.8f, 2.6f, pLt, pMid, pDk);
            }
            else
            {
                c.Hood(23, 11, 8, 20, pMid, pDk, Hex(0x2B0F38), 0.55f);
                c.Orb(24f, 37f, 6.8f, 5.4f, cLt, cMid, cDk);
            }
        }

        // BOSS 4 (Map 4 / Abyss Boss): ABYSSAL SKULL REAPER (Anh Boss 4 — Tu than bong dem ao choang khoi, 2 vai dau lau + dai do, tay xuong!)
        static void DrawBoss04_AbyssalSkullReaper(CanvasPx c, bool back)
        {
            c.Shadow(24f, 7f, 16f, 5f);
            Color clLt = Hex(0x4B525C), clMid = Hex(0x282C33), clDk = Hex(0x14161A);
            Color bnLt = Color.white, bnMid = Hex(0xDBD5C8), bnDk = Hex(0x8A8478);
            Color rd = Hex(0xE83418);

            // Khoi den lan toa duoi chan ao choang
            c.Orb(24f, 11f, 12.5f, 4.6f, clMid, clDk, Hex(0x0D0F12));
            c.Orb(10f, 10f, 3.6f, 2.2f, clDk, Hex(0x0D0F12), Hex(0x0D0F12));
            c.Orb(37f, 11f, 3.4f, 2.0f, clDk, Hex(0x0D0F12), Hex(0x0D0F12));

            // Than ao choang den gu lung khong lo
            c.Orb(22f, 27f, 13.5f, 13.5f, clLt, clMid, clDk);
            c.Hood(24, 10, 12, 26, clLt, clMid, clDk, 0.55f);

            // Vai dau lau xuong trang khong lo ben trai + ngon lua cam + dai do chay dai!
            c.Orb(16f, 30f, 7.2f, 6.6f, bnLt, bnMid, bnDk);
            c.Line(12, 35, 22, 32, Hex(0xFF5400), 3);
            c.Line(8, 32, 16, 34, bnLt, 3);
            c.Put(16, 28, clDk); c.Put(19, 28, clDk); // hoc mat dau lau
            c.Rect(19, 16, 22, 25, rd); // dai vai do

            // Khung mu xuong cong lon ben phai
            c.Line(26, 20, 30, 35, bnLt, 4);
            c.Line(30, 35, 37, 29, bnMid, 4);
            c.Line(37, 29, 36, 17, bnDk, 3);
            c.Line(29, 37, 36, 34, Hex(0xFF5400), 2);

            // 2 canh tay ao rong + ban tay xuong 4 mong vuot sac
            c.Line(12, 25, 16, 17, bnMid, 3);
            c.Line(16, 17, 13, 12, bnDk, 2);
            c.Line(16, 17, 18, 12, bnDk, 2);
            c.Line(16, 17, 21, 14, bnDk, 2);

            c.Line(34, 24, 40, 20, bnMid, 3);
            c.Line(40, 20, 42, 14, bnDk, 2);
            c.Line(40, 20, 38, 14, bnDk, 2);

            if (!back)
            {
                // Ho mat lua dung nham chay ruc ben trong mu!
                c.Orb(31f, 26f, 4.4f, 6.2f, Hex(0xFFE066), Hex(0xFF6B1A), Hex(0x8C1808));
            }
            else
            {
                c.Orb(24f, 26f, 14.5f, 13.5f, clMid, clDk, Hex(0x0D0F12));
                c.Line(11, 32, 37, 32, bnMid, 3);
                c.Rect(22, 14, 26, 28, rd);
            }
        }

        // BOSS 5 (Map 5 / Final Volcano Boss): VOLCANIC DEMON OVERLORD (Anh Boss 5 — Ma vuong giap tim-den, sung dong-vang chay lua, kiem dung nham do ruc!)
        static void DrawBoss05_VolcanicDemonOverlord(CanvasPx c, bool back)
        {
            c.Shadow(24f, 8f, 18f, 6.2f);
            Color dpLt = Hex(0x6E457A), dpMid = Hex(0x3E234A), dpDk = Hex(0x1E0F26);
            Color gdLt = Hex(0xFFCC66), gdMid = Hex(0xC97D2E), gdDk = Hex(0x753D12);
            Color lvLt = Hex(0xFFE066), lvMid = Hex(0xFF451A), lvDk = Hex(0x9E140B);

            c.Glow(24f, 34f, 12f, 10f, new Color(1f, 0.35f, 0.1f, 0.28f));

            // Ao choang do tham/den rong hai ben
            c.Tri(24, 34, 6, 13, 24, 12, Hex(0x521414));
            c.Tri(24, 34, 42, 13, 24, 12, Hex(0x360C10));

            // Than giap quy tim-den do so + gai trang truoc nguc
            c.Orb(24f, 22f, 13.5f, 12.2f, dpLt, dpMid, dpDk);
            c.Orb(13f, 26f, 6.8f, 6.2f, gdLt, gdMid, gdDk); // vai giap vang dong
            c.Orb(35f, 26f, 6.8f, 6.2f, dpLt, dpMid, dpDk);

            // Vuong mien lua cam + cap sung quy khong lo uon cong!
            c.Orb(26f, 35f, 6.2f, 5.4f, lvLt, lvMid, lvDk);
            c.Line(18, 32, 11, 43, gdLt, 4);
            c.Line(11, 43, 17, 45, gdMid, 3);
            c.Line(29, 33, 35, 44, gdLt, 4);
            c.Line(35, 44, 30, 45, gdMid, 3);

            // Dai kiem dung nham do ruc chay sang ben trai!
            c.Line(4, 14, 21, 16, lvMid, 5);
            c.Line(6, 15, 19, 16, lvLt, 2);
            c.Line(4, 14, 21, 13, lvDk, 2);

            if (!back)
            {
                // 3 cap nga xuong trang moc ra truoc nguc/mat nhu anh mau!
                c.Line(23, 25, 21, 35, Color.white, 3);
                c.Line(29, 25, 28, 35, Color.white, 3);
                c.Line(34, 24, 34, 32, Hex(0xE8DFD0), 2);
                // Mat & loi nguc dung nham do ruc
                c.Rect(22, 22, 31, 25, lvMid);
                c.Put(25, 23, lvLt); c.Put(28, 23, lvLt);
                c.Orb(37f, 17f, 4.2f, 3.8f, Color.white, Hex(0xD4C8BA), dpDk);
            }
            else
            {
                c.Hood(24, 10, 14, 22, Hex(0x9E241E), Hex(0x631414), Hex(0x33080C), 0.45f);
                c.Line(14, 29, 34, 29, gdMid, 3);
            }
        }
    }
}
