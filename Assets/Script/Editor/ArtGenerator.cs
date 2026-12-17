using System.Collections.Generic;
using MergeBoss.Core;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Sinh sprite placeholder bang code (khong can file art): thap, Boss/quai pixel-art, khung UI mem,
    /// nen co/da, phong canh chien truong. Chi chay trong Editor de xuat PNG (MergeBossBuilder).
    /// </summary>
    public static class ArtGenerator
    {
        /// <summary>1 pixel art = 8 don vi canvas.</summary>
        public const float PixelScale = 8f;
        const float Ppu = 100f / PixelScale;

        static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        /// <summary>Xoa cache sprite trong bo nho (goi truoc moi lan build asset).</summary>
        public static void ClearCache()
        {
            Cache.Clear();
            TowerIsoArt.ClearCache();
            MapPixelArt.ClearCache();
        }

        public static Color Hex(int rgb)
        {
            return new Color(((rgb >> 16) & 255) / 255f, ((rgb >> 8) & 255) / 255f, (rgb & 255) / 255f, 1f);
        }

        public static readonly Color[] TowerColors =
        {
            Hex(0xFF6B6B), Hex(0xFFA94D), Hex(0xFFD43B), Hex(0x94D82D),
            Hex(0x38D9A9), Hex(0x22B8CF), Hex(0x4C6EF5), Hex(0x9775FA),
            Hex(0xE64980), Hex(0xFF8FAB), Hex(0xFFF3BF), Hex(0xFFC107),
        };

        static readonly Color[] BossPalette =
        {
            Hex(0xFF6B6B), Hex(0xFFA94D), Hex(0xFFD43B), Hex(0x94D82D), Hex(0x38D9A9),
            Hex(0x22B8CF), Hex(0x4C6EF5), Hex(0x9775FA), Hex(0xE64980),
        };

        public static Color TowerColor(int tier)
        {
            return TowerColors[Mathf.Clamp(tier, 1, GameBalance.MaxTier) - 1];
        }

        public static Color BossColor(int stage)
        {
            return BossPalette[(Mathf.Max(1, stage) - 1) % BossPalette.Length];
        }

        // =====================================================================
        // Tower Map 1 (20x20 pixel-art: 12 cap thap phong thu tien hoa ro ret)
        // =====================================================================
        /// <summary>
        /// 12 cap Thap Phong Thu (Map 1):
        /// 1: Choi gac go | 2: Thap cung thu | 3: Thap no (Ballista) | 4: Thap da rang cua |
        /// 5: Thap phao don | 6: Thap lua | 7: Thap phep thuat | 8: Phao doi |
        /// 9: Thap set (Tesla) | 10: Thap pha le | 11: Phao dai hoang kim | 12: Than thap toi thuong.
        /// </summary>
        public static Sprite Tower(int tier)
        {
            tier = Mathf.Clamp(tier, 1, GameBalance.MaxTier);
            string key = "tower" + tier;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 20;
            var px = new Color32[N * N];
            var solid = new bool[N * N];

            Color accent = TowerColor(tier);
            Color accentLt = Color.Lerp(accent, Color.white, 0.5f);
            Color accentDk = Color.Lerp(accent, new Color(0.14f, 0.08f, 0.22f, 1f), 0.35f);
            Color glow = Color.Lerp(accent, Color.white, 0.72f);
            Color wood = Hex(0xB87D4B);
            Color woodLt = Hex(0xDCA46E);
            Color woodDk = Hex(0x754A28);
            Color stone = Hex(0xCFC9C2);
            Color stoneLt = Hex(0xECE7E1);
            Color stoneDk = Hex(0x8D8682);
            Color iron = Hex(0x495057);
            Color ironLt = Hex(0x868E96);
            Color ironDk = Hex(0x2B2F36);
            Color gold = Hex(0xFFD43B);
            Color goldLt = Hex(0xFFF3BF);
            Color dark = Hex(0x241B30);

            void Fill(int x0, int y0, int x1, int y1, Color c)
            {
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        if (x < 1 || y < 1 || x >= N - 1 || y >= N - 1) continue;
                        px[y * N + x] = c;
                        solid[y * N + x] = true;
                    }
            }

            void Dot(int x, int y, Color c)
            {
                if (x < 1 || y < 1 || x >= N - 1 || y >= N - 1) return;
                px[y * N + x] = c;
                solid[y * N + x] = true;
            }

            void RoofTri(int cx, int baseY, int halfW, int roofH, Color mid, Color lt, Color dk)
            {
                for (int dy = 0; dy < roofH; dy++)
                {
                    int hw = Mathf.RoundToInt(Mathf.Lerp(halfW, 0f, dy / (float)Mathf.Max(1, roofH - 1)));
                    for (int dx = -hw; dx <= hw; dx++)
                    {
                        Color c = dx < 0 ? lt : (dx > 0 ? dk : mid);
                        if (dy == 0) c = dk;
                        Dot(cx + dx, baseY + dy, c);
                    }
                }
            }

            void StoneBody(int x0, int y0, int x1, int y1)
            {
                Fill(x0, y0, x1, y1, stone);
                Fill(x0, y0, x0 + 1, y1, stoneLt);
                Fill(x1 - 1, y0, x1, y1, stoneDk);
                for (int y = y0 + 2; y <= y1 - 1; y += 3)
                    for (int x = x0 + 1; x <= x1 - 1; x += 3)
                        Dot(x, y, stoneDk);
            }

            switch (tier)
            {
                case 1: // Choi gac go don gian
                    Fill(6, 2, 7, 9, woodDk);
                    Fill(12, 2, 13, 9, woodDk);
                    Fill(7, 5, 12, 6, wood);
                    Fill(5, 9, 14, 13, wood);
                    Fill(5, 9, 7, 13, woodLt);
                    Fill(12, 9, 14, 13, woodDk);
                    Fill(8, 10, 11, 12, dark);
                    RoofTri(10, 13, 6, 5, accent, accentLt, accentDk);
                    break;

                case 2: // Thap cung thu (than go + mai ngoi + khe ban)
                    Fill(5, 2, 14, 11, wood);
                    Fill(5, 2, 7, 11, woodLt);
                    Fill(12, 2, 14, 11, woodDk);
                    Fill(4, 2, 15, 3, stoneDk);
                    Fill(4, 10, 15, 11, accent);
                    Fill(9, 5, 10, 8, dark);
                    RoofTri(10, 12, 7, 6, accent, accentLt, accentDk);
                    Dot(10, 18, gold);
                    break;

                case 3: // Thap no Ballista (be da + cung no tren dinh)
                    StoneBody(5, 2, 14, 9);
                    Fill(4, 9, 15, 11, wood);
                    Fill(4, 10, 15, 10, woodLt);
                    // canh cung no ngang
                    Fill(3, 13, 16, 14, woodDk);
                    Fill(4, 14, 15, 14, accent);
                    // than no + mui ten huong len
                    Fill(9, 11, 10, 16, iron);
                    Dot(9, 17, goldLt);
                    Dot(10, 17, goldLt);
                    Dot(10, 18, Color.white);
                    Dot(3, 12, ironLt);
                    Dot(16, 12, ironLt);
                    break;

                case 4: // Thap da rang cua + co hieu
                    StoneBody(4, 2, 15, 12);
                    Fill(3, 12, 16, 14, stone);
                    Fill(3, 12, 5, 14, stoneLt);
                    Fill(14, 12, 16, 14, stoneDk);
                    for (int x = 3; x <= 16; x += 3) Fill(x, 15, Mathf.Min(16, x + 1), 16, stoneLt);
                    Fill(8, 2, 11, 6, dark);
                    Fill(7, 8, 12, 11, accent);
                    Fill(8, 9, 11, 10, accentLt);
                    // co tren dinh
                    Fill(10, 15, 10, 18, woodDk);
                    Fill(11, 17, 13, 18, accent);
                    break;

                case 5: // Thap phao don (be da + nong phao sat)
                    StoneBody(4, 2, 15, 10);
                    Fill(3, 9, 16, 11, accent);
                    Fill(3, 10, 16, 10, accentLt);
                    // be xoay + nong phao sat huong len
                    Fill(6, 11, 13, 14, iron);
                    Fill(6, 11, 7, 14, ironLt);
                    Fill(12, 11, 13, 14, ironDk);
                    Fill(8, 14, 11, 18, iron);
                    Fill(8, 14, 8, 18, ironLt);
                    Fill(11, 14, 11, 18, ironDk);
                    Fill(9, 17, 10, 18, gold); // nong mieng phao
                    break;

                case 6: // Thap lua (chao lua ruc chay tren dinh)
                    StoneBody(5, 2, 14, 10);
                    Fill(4, 2, 15, 4, stoneDk);
                    Fill(4, 10, 15, 11, iron);
                    Fill(6, 11, 13, 12, ironDk);
                    // ngon lua ruc
                    Fill(6, 12, 13, 14, accentDk);
                    Fill(7, 13, 12, 16, accent);
                    Fill(8, 14, 11, 17, gold);
                    Fill(9, 15, 10, 18, Color.white);
                    Fill(8, 5, 11, 8, accent);
                    Fill(9, 6, 10, 7, glow);
                    break;

                case 7: // Thap phep thuat (mai nhon + qua cau phep bay lo lung)
                    StoneBody(6, 2, 13, 9);
                    Fill(5, 2, 14, 3, stoneDk);
                    Fill(5, 9, 14, 10, gold);
                    RoofTri(10, 10, 6, 5, accent, accentLt, accentDk);
                    // qua cau phep phat sang tren dinh
                    Fill(8, 15, 11, 18, accent);
                    Fill(9, 16, 10, 17, Color.white);
                    Dot(8, 18, accentLt);
                    Dot(11, 15, accentDk);
                    Fill(9, 5, 10, 7, glow);
                    break;

                case 8: // Phao doi (be rong + 2 nong phao)
                    StoneBody(3, 2, 16, 10);
                    Fill(3, 8, 16, 9, gold);
                    Fill(4, 10, 15, 13, iron);
                    Fill(4, 10, 5, 13, ironLt);
                    Fill(14, 10, 15, 13, ironDk);
                    // 2 nong phao song song
                    Fill(5, 13, 8, 18, iron);
                    Fill(5, 13, 5, 18, ironLt);
                    Fill(11, 13, 14, 18, iron);
                    Fill(11, 13, 11, 18, ironLt);
                    Fill(6, 17, 7, 18, accentLt);
                    Fill(12, 17, 13, 18, accentLt);
                    Fill(8, 4, 11, 7, accent);
                    break;

                case 9: // Thap set Tesla (vong nang luong + tia set)
                    StoneBody(4, 2, 15, 7);
                    Fill(6, 7, 13, 8, gold);
                    // tru dong o giua + 3 vong nang luong phat sang
                    Fill(9, 8, 10, 16, ironLt);
                    Fill(5, 9, 14, 10, accent);
                    Fill(6, 12, 13, 13, accentLt);
                    Fill(7, 15, 12, 15, glow);
                    // dinh phat dien
                    Fill(8, 16, 11, 18, glow);
                    Fill(9, 17, 10, 18, Color.white);
                    Dot(5, 14, Color.white);
                    Dot(14, 11, Color.white);
                    break;

                case 10: // Thap pha le (tru vang + khoi tinh the kim cuong lon)
                    Fill(4, 2, 15, 6, stone);
                    Fill(4, 2, 6, 6, stoneLt);
                    Fill(13, 2, 15, 6, stoneDk);
                    Fill(3, 5, 16, 6, gold);
                    // 2 canh vang bao quanh
                    Fill(4, 6, 5, 12, gold);
                    Fill(14, 6, 15, 12, gold);
                    // tinh the kim cuong lon o giua
                    for (int dy = -6; dy <= 6; dy++)
                    {
                        int hw = 5 - Mathf.Abs(dy) * 5 / 6;
                        for (int dx = -hw; dx <= hw; dx++)
                        {
                            Color c = dx < 0 ? accentLt : (dx > 1 ? accentDk : accent);
                            if (Mathf.Abs(dx) <= 1 && Mathf.Abs(dy) <= 2) c = Color.white;
                            Dot(10 + dx, 12 + dy, c);
                        }
                    }
                    break;

                case 11: // Phao dai hoang kim (giap vang + 2 canh + mat troi)
                    Fill(3, 2, 16, 10, gold);
                    Fill(3, 2, 5, 10, goldLt);
                    Fill(14, 2, 16, 10, wood);
                    Fill(5, 3, 14, 9, accent);
                    Fill(6, 4, 13, 8, accentDk);
                    // 2 canh thap
                    Fill(2, 6, 4, 13, goldLt);
                    Fill(15, 6, 17, 13, gold);
                    Fill(6, 10, 13, 13, stoneLt);
                    // lo phat xa mat troi tren dinh
                    Fill(7, 13, 12, 17, accent);
                    Fill(8, 14, 11, 16, goldLt);
                    Fill(9, 15, 10, 16, Color.white);
                    Dot(10, 18, Color.white);
                    Dot(6, 15, glow);
                    Dot(13, 15, glow);
                    break;

                default: // Tier 12: Than thap toi thuong (3 dinh + loi nang luong + sao sang)
                    Fill(3, 2, 16, 9, stone);
                    Fill(3, 2, 5, 9, stoneLt);
                    Fill(14, 2, 16, 9, stoneDk);
                    Fill(2, 2, 17, 4, gold);
                    Fill(2, 8, 17, 9, goldLt);
                    // 2 tru tinh the phu hai ben
                    Fill(3, 9, 5, 14, accent);
                    Dot(4, 15, glow);
                    Fill(14, 9, 16, 14, accent);
                    Dot(15, 15, glow);
                    // loi nang luong giua than
                    Fill(7, 3, 12, 8, dark);
                    Fill(8, 4, 11, 7, glow);
                    Fill(9, 5, 10, 6, Color.white);
                    // thap trung tam + sao toi thuong
                    Fill(7, 9, 12, 14, gold);
                    Fill(8, 10, 11, 13, accentLt);
                    Fill(8, 14, 11, 17, glow);
                    Fill(9, 15, 10, 16, Color.white);
                    Dot(10, 18, Color.white);
                    Dot(7, 16, goldLt);
                    Dot(12, 16, goldLt);
                    break;
            }

            // Vien toi xung quanh thap de sac net
            Color ink = new Color(0.14f, 0.08f, 0.22f, 1f);
            var outPx = (Color32[])px.Clone();
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    if (solid[y * N + x]) continue;
                    bool adj = (x > 0 && solid[y * N + (x - 1)])
                        || (x < N - 1 && solid[y * N + (x + 1)])
                        || (y > 0 && solid[(y - 1) * N + x])
                        || (y < N - 1 && solid[(y + 1) * N + x]);
                    if (adj) outPx[y * N + x] = ink;
                }

            Sprite s = Build(N, N, outPx, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        // =====================================================================
        // Boss / Quai (32x32 pixel-art) - 5 chung loai ro hinh dang x 9 mau
        //   0: Grunt (Yeu tinh chien binh co sung + mu sat)
        //   1: Runner (Quy canh doi toc do)
        //   2: Tank (Golem da giap nang)
        //   3: Elite (Ac long / Quy vuong vuong mien + giap gai)
        //   4: Swarm (Bo / Qua cau gai nhanh nhen)
        // =====================================================================
        public static Sprite Boss(int stage)
        {
            int variant = (Mathf.Max(1, stage) - 1) % 5;
            int colorIndex = (Mathf.Max(1, stage) - 1) % BossPalette.Length;
            string key = "boss" + variant + "_" + colorIndex;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 32;
            var px = new Color32[N * N];
            var solid = new bool[N * N];

            Color body = BossPalette[colorIndex];
            Color bodyLt = Color.Lerp(body, Color.white, 0.48f);
            Color bodyDk = Color.Lerp(body, new Color(0.14f, 0.08f, 0.24f, 1f), 0.36f);
            Color belly = Color.Lerp(body, Color.white, 0.65f);
            Color armor = Hex(0x5A5872);
            Color armorLt = Hex(0x8E8CAA);
            Color armorDk = Hex(0x343247);
            Color horn = Hex(0xFFF3BF);
            Color hornDk = Hex(0xE0B85A);
            Color gold = Hex(0xFFD43B);
            Color eyeDark = Hex(0x1B1128);
            Color eyeGlow = Hex(0xFFE066);

            void Dot(int x, int y, Color c)
            {
                if (x < 1 || y < 1 || x >= N - 1 || y >= N - 1) return;
                px[y * N + x] = c;
                solid[y * N + x] = true;
            }

            void Fill(int x0, int y0, int x1, int y1, Color c)
            {
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                        Dot(x, y, c);
            }

            void Ellipse(float cx, float cy, float rx, float ry, Color mid, Color lt, Color dk)
            {
                for (int y = 1; y < N - 1; y++)
                    for (int x = 1; x < N - 1; x++)
                    {
                        float dx = (x - cx) / rx;
                        float dy = (y - cy) / ry;
                        float d = dx * dx + dy * dy;
                        if (d > 1f) continue;
                        Color c = mid;
                        if (dx + dy * -0.4f > 0.45f || dy < -0.55f) c = dk;
                        else if (dx < -0.25f && dy > 0.15f) c = lt;
                        Dot(x, y, c);
                    }
            }

            void DrawEyes(int yEye, int offsetX, Color sclera, Color pupil, bool angryBrow)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    int ex = 15 + (side > 0 ? offsetX : -offsetX - 2);
                    Fill(ex, yEye, ex + 3, yEye + 3, sclera);
                    int pxPos = side > 0 ? ex : ex + 2;
                    Fill(pxPos, yEye + 1, pxPos + 1, yEye + 2, pupil);
                    if (angryBrow)
                    {
                        for (int k = 0; k < 4; k++)
                        {
                            int bx = side > 0 ? ex + k : ex + 3 - k;
                            int by = yEye + 4 + (k >= 2 ? 1 : 0);
                            Dot(bx, by, eyeDark);
                        }
                    }
                }
            }

            void DrawFangsMouth(int yMouth, int halfW)
            {
                Fill(16 - halfW, yMouth, 15 + halfW, yMouth + 2, eyeDark);
                Dot(16 - halfW + 1, yMouth + 2, Color.white);
                Dot(15 + halfW - 1, yMouth + 2, Color.white);
            }

            switch (variant)
            {
                case 0: // Grunt: Chien binh yeu tinh tron, tai nhon, mu sat + kiem nho
                    // 2 chan ngan
                    Fill(9, 3, 13, 6, bodyDk);
                    Fill(18, 3, 22, 6, bodyDk);
                    // tai nhon hai ben
                    Fill(4, 15, 8, 18, body);
                    Fill(5, 17, 7, 18, bodyLt);
                    Fill(23, 15, 27, 18, body);
                    Fill(24, 17, 26, 18, bodyLt);
                    // than tron
                    Ellipse(15.5f, 14f, 9.5f, 9f, body, bodyLt, bodyDk);
                    Ellipse(15.5f, 10.5f, 5.5f, 4f, belly, Color.white, body);
                    // mu sat tren tran + sung nho
                    Fill(7, 21, 24, 24, armor);
                    Fill(8, 24, 23, 25, armorLt);
                    Fill(7, 20, 24, 21, armorDk);
                    Fill(14, 21, 17, 24, gold); // huy hieu giua mu
                    Fill(8, 25, 10, 28, horn);
                    Fill(21, 25, 23, 28, horn);
                    DrawEyes(14, 4, Color.white, eyeDark, true);
                    DrawFangsMouth(9, 4);
                    break;

                case 1: // Runner: Quy canh doi toc do (canh rong + tai dai + mat sac)
                    // canh doi trai & phai
                    for (int dy = 0; dy < 10; dy++)
                    {
                        int span = 10 - dy / 2;
                        for (int dx = 0; dx < span; dx++)
                        {
                            if (dy < 3 && (dx % 3 == 0)) continue; // mep canh luon song
                            Color wc = dx > span - 3 ? bodyDk : body;
                            Dot(10 - dx, 12 + dy, wc);
                            Dot(21 + dx, 12 + dy, wc);
                        }
                    }
                    // tai nhon vuot nguoc len
                    Fill(9, 22, 12, 28, body);
                    Fill(10, 25, 11, 29, bodyLt);
                    Fill(19, 22, 22, 28, body);
                    Fill(20, 25, 21, 29, bodyLt);
                    // than thon nhanh nhen
                    Ellipse(15.5f, 15.5f, 7.2f, 8.2f, body, bodyLt, bodyDk);
                    // 2 vuot chan
                    Fill(11, 5, 13, 8, horn);
                    Fill(18, 5, 20, 8, horn);
                    DrawEyes(15, 3, eyeGlow, eyeDark, true);
                    DrawFangsMouth(10, 3);
                    break;

                case 2: // Tank: Golem da giap nang (vai rong, than vuong, mat sang)
                    // 2 chan tru lon
                    Fill(7, 2, 13, 7, armorDk);
                    Fill(18, 2, 24, 7, armorDk);
                    // 2 canh tay / vai giap khoi lon
                    Fill(2, 10, 7, 22, armor);
                    Fill(2, 18, 6, 22, armorLt);
                    Fill(3, 10, 6, 13, armorDk);
                    Fill(24, 10, 29, 22, armor);
                    Fill(25, 18, 29, 22, armorLt);
                    Fill(25, 10, 28, 13, armorDk);
                    // than khoi da chinh
                    Fill(7, 7, 24, 26, body);
                    Fill(7, 7, 10, 26, bodyLt);
                    Fill(21, 7, 24, 26, bodyDk);
                    Fill(9, 26, 22, 28, bodyLt);
                    // tam giap nguc + dinh tan
                    Fill(9, 8, 22, 14, armor);
                    Fill(10, 12, 21, 13, armorLt);
                    Fill(14, 9, 17, 12, eyeGlow); // loi nang luong nguc
                    // khe mat sang quac
                    Fill(9, 18, 22, 21, eyeDark);
                    Fill(10, 19, 13, 20, eyeGlow);
                    Fill(18, 19, 21, 20, eyeGlow);
                    // ham vuong
                    Fill(11, 15, 20, 16, armorDk);
                    break;

                case 3: // Elite: Quy vuong / Ac long (sung cong lon + vuong mien + giap gai)
                    // gai vai hai ben
                    Fill(3, 14, 8, 20, armor);
                    Fill(2, 18, 5, 22, horn);
                    Fill(23, 14, 28, 20, armor);
                    Fill(26, 18, 29, 22, horn);
                    // chan tru
                    Fill(8, 2, 13, 6, armorDk);
                    Fill(18, 2, 23, 6, armorDk);
                    // than rong lon
                    Ellipse(15.5f, 14.5f, 10.5f, 10f, body, bodyLt, bodyDk);
                    // giap bung + loi phat sang
                    Fill(11, 7, 20, 12, armor);
                    Fill(14, 8, 17, 11, eyeGlow);
                    // sung cong lon hai ben dau
                    Fill(5, 23, 9, 27, hornDk);
                    Fill(4, 26, 7, 30, horn);
                    Fill(22, 23, 26, 27, hornDk);
                    Fill(24, 26, 27, 30, horn);
                    // vuong mien vang o giua dinh dau
                    Fill(11, 24, 20, 26, gold);
                    Fill(11, 27, 12, 29, gold);
                    Fill(15, 27, 16, 30, Color.white);
                    Fill(19, 27, 20, 29, gold);
                    DrawEyes(16, 4, eyeGlow, eyeDark, true);
                    DrawFangsMouth(11, 5);
                    break;

                default: // Swarm (4): Bo / Sinh vat gai nho linh hoat (rau + mai soc + chan nho)
                    // 6 chan nho hai ben
                    Fill(5, 8, 8, 9, bodyDk);
                    Fill(4, 13, 8, 14, bodyDk);
                    Fill(5, 18, 8, 19, bodyDk);
                    Fill(23, 8, 26, 9, bodyDk);
                    Fill(23, 13, 27, 14, bodyDk);
                    Fill(23, 18, 26, 19, bodyDk);
                    // rau tren dau
                    Fill(10, 23, 11, 28, hornDk);
                    Dot(9, 29, gold);
                    Fill(20, 23, 21, 28, hornDk);
                    Dot(22, 29, gold);
                    // than bo tron nho gon
                    Ellipse(15.5f, 14.5f, 8.5f, 8.5f, body, bodyLt, bodyDk);
                    // soc lung sang noi bat
                    Fill(12, 20, 19, 21, belly);
                    Fill(14, 22, 17, 22, Color.white);
                    // mat to de thuong nhung hung hang
                    DrawEyes(13, 3, Color.white, eyeDark, false);
                    Fill(14, 9, 17, 10, eyeDark);
                    break;
            }

            // Vien pixel toi sac net xung quanh quai/Boss
            Color ink = new Color(0.12f, 0.07f, 0.2f, 1f);
            var outPx = (Color32[])px.Clone();
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    if (solid[y * N + x]) continue;
                    bool adj = (x > 0 && solid[y * N + (x - 1)])
                        || (x < N - 1 && solid[y * N + (x + 1)])
                        || (y > 0 && solid[(y - 1) * N + x])
                        || (y < N - 1 && solid[(y + 1) * N + x]);
                    if (adj) outPx[y * N + x] = ink;
                }

            Sprite s = Build(N, N, outPx, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        // =====================================================================
        // UI / icon
        // =====================================================================
        /// <summary>Khung bo tron MEM (64x64, anti-alias, do bong doc, vien nhat). 9-slice border 24, dung Bilinear.</summary>
        public static Sprite SoftPanel()
        {
            const string key = "softpanel";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 64;
            const float R = 22f;
            float half = N * 0.5f - 1f;
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float cx = x + 0.5f - N * 0.5f;
                    float cy = y + 0.5f - N * 0.5f;
                    float qx = Mathf.Abs(cx) - (half - R);
                    float qy = Mathf.Abs(cy) - (half - R);
                    float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude
                        + Mathf.Min(Mathf.Max(qx, qy), 0f) - R;
                    float cover = Mathf.Clamp01(0.5f - outside);
                    if (cover <= 0f) continue;

                    float depth = Mathf.Clamp01(-outside / 3f);
                    float shade = Mathf.Lerp(0.82f, 1f, y / (N - 1f)); // duoi toi hon -> co chieu sau
                    Color body = new Color(shade, shade, shade, 1f);
                    if (cy > 0f && -outside > 3f && -outside < 6f) body = Color.Lerp(body, Color.white, 0.5f); // vien sang mem o tren
                    Color outline = new Color(0.5f, 0.5f, 0.56f, 1f);
                    Color c = Color.Lerp(outline, body, depth);
                    c.a = cover;
                    px[y * N + x] = c;
                }
            Sprite s = Build(N, N, px, new Vector4(24f, 24f, 24f, 24f));
            Cache[key] = s;
            return s;
        }

        /// <summary>O co 16x16 lap duoc (Image Tiled).</summary>
        public static Sprite Grass()
        {
            const string key = "grass";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 16;
            Color a = new Color(0.46f, 0.76f, 0.36f, 1f);
            Color b = new Color(0.4f, 0.7f, 0.32f, 1f);
            Color c = new Color(0.56f, 0.83f, 0.43f, 1f);
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int h = Hash(x, y);
                    px[y * N + x] = (h % 6 == 0) ? b : ((h % 9 == 0) ? c : a);
                }
            Sprite s = Build(N, N, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        /// <summary>Gach da 16x16 lap duoc (san san thanh).</summary>
        public static Sprite Stone()
        {
            const string key = "stone";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 16;
            Color mortar = new Color(0.52f, 0.47f, 0.43f, 1f);
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int offset = ((y / 4) % 2) * 4;
                    bool line = (y % 4 == 0) || ((x + offset) % 8 == 0);
                    float v = 0.76f + (Hash(x / 8 + (y / 4) * 5, y / 4) % 4) * 0.025f;
                    px[y * N + x] = line ? mortar : new Color(v, v - 0.06f, v - 0.14f, 1f);
                }
            Sprite s = Build(N, N, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        public static Sprite Shadow()
        {
            const string key = "shadow";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int W = 24;
            const int H = 6;
            var px = new Color32[W * H];
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float dx = (x + 0.5f - W * 0.5f) / (W * 0.5f);
                    float dy = (y + 0.5f - H * 0.5f) / (H * 0.5f);
                    if (dx * dx + dy * dy <= 1f) px[y * W + x] = new Color(0.2f, 0.15f, 0.35f, 0.3f);
                }
            Sprite s = Build(W, H, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        public static Sprite Lock()
        {
            var palette = new Dictionary<char, Color>
            {
                { '#', new Color(0.25f, 0.22f, 0.3f, 1f) },
                { 'o', new Color(1f, 0.83f, 0.23f, 1f) },
                { 'K', new Color(0.25f, 0.22f, 0.3f, 1f) },
            };
            return FromMap("lock", new[]
            {
                "...####...",
                "..#....#..",
                "..#....#..",
                "..#....#..",
                ".########.",
                ".#oooooo#.",
                ".#oooooo#.",
                ".#ooKKoo#.",
                ".#ooKKoo#.",
                ".#oooooo#.",
                ".#oooooo#.",
                ".########.",
            }, palette);
        }

        public static Sprite Coin()
        {
            var palette = new Dictionary<char, Color>
            {
                { '#', new Color(0.48f, 0.29f, 0f, 1f) },
                { 'Y', new Color(1f, 0.83f, 0.23f, 1f) },
                { 'y', new Color(0.96f, 0.65f, 0f, 1f) },
                { 'w', Color.white },
            };
            return FromMap("coin", new[]
            {
                "..####..",
                ".#YYYY#.",
                "#YYwYYY#",
                "#YwYYYY#",
                "#YYYYYy#",
                "#YYYYyy#",
                ".#yyyy#.",
                "..####..",
            }, palette);
        }

        /// <summary>Vien dan nang luong 7x7 (loi trang sang + vien mau, tint theo mau thap).</summary>
        public static Sprite Projectile()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'w', Color.white },
                { '#', new Color(0.88f, 0.88f, 0.92f, 1f) },
                { 'o', new Color(0.55f, 0.55f, 0.62f, 0.9f) },
            };
            return FromMap("projectile", new[]
            {
                "..ooo..",
                ".o###o.",
                "o#www#o",
                "o#www#o",
                "o#www#o",
                ".o###o.",
                "..ooo..",
            }, palette);
        }

        /// <summary>Mui ten manh dai (Tier 1-2: ban nhanh, xoay dau theo huong bay).</summary>
        public static Sprite ArrowProjectile()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'w', Color.white },
                { 's', Hex(0xCED4DA) },
                { 'd', Hex(0x2B2F36) },
                { 'b', Hex(0xB87D4B) },
                { 'f', Hex(0xFFD43B) },
            };
            return FromMap("proj_arrow", new[]
            {
                "...w...",
                "..sws..",
                ".dswsd.",
                "..dbd..",
                "..dbd..",
                "..dbd..",
                "..dbd..",
                "..dbd..",
                ".fdbdf.",
                ".ffbff.",
                "f.dbd.f",
            }, palette);
        }

        /// <summary>Tang da / dan dai bac nang (Tier 3-4: day lui quai ro ret).</summary>
        public static Sprite BoulderProjectile()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'd', Hex(0x2B2533) },
                { 'k', Hex(0x6C757D) },
                { 'm', Hex(0xADB5BD) },
                { 'l', Hex(0xE9ECEF) },
                { 'w', Color.white },
            };
            return FromMap("proj_boulder", new[]
            {
                "..ddddd..",
                ".dlllmkd.",
                "dlwllmmkd",
                "dllmmmmkd",
                "dlmmmmkkd",
                "dmmmmmkkd",
                "dmmkkkkkd",
                ".dkkkkkd.",
                "..ddddd..",
            }, palette);
        }

        /// <summary>Qua cau lua ruc chay (Tier 5-6: no lan AOE + thieu dot Burn).</summary>
        public static Sprite FireballProjectile()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'r', Hex(0xE03131) },
                { 'o', Hex(0xFF6B2B) },
                { 'y', Hex(0xFFD43B) },
                { 'w', Color.white },
            };
            return FromMap("proj_fireball", new[]
            {
                "...roo...",
                "..rooyr..",
                ".rooyyor.",
                "rooywyyor",
                "roywwwyor",
                "rooywyyor",
                "roooyyoor",
                ".rooooor.",
                ".r.ror.r.",
                "..r.o.r..",
                "....r....",
            }, palette);
        }

        /// <summary>Tinh the bang nhon xanh sang (Tier 7: nhuom xanh + lam cham 50%).</summary>
        public static Sprite IceBoltProjectile()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'b', Hex(0x1C7ED6) },
                { 'c', Hex(0x4DABF7) },
                { 'l', Hex(0xA5D8FF) },
                { 'w', Color.white },
            };
            return FromMap("proj_icebolt", new[]
            {
                "...w...",
                "..lwl..",
                ".clwlc.",
                "bclwlcb",
                "bclwlcb",
                "bcclccb",
                ".bclcb.",
                ".bclcb.",
                "..bcb..",
                "...b...",
            }, palette);
        }

        /// <summary>Vong song xung kich 24x24 (merge, Boss dap, no trung dich, cong thanh).</summary>
        public static Sprite ShockwaveRing()
        {
            const string key = "fx_ring";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 24;
            var px = new Color32[N * N];
            float c = (N - 1) * 0.5f;
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float r = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c));
                    if (r >= 8.2f && r <= 11.4f)
                    {
                        float a = r >= 9.2f && r <= 10.6f ? 1f : 0.6f;
                        px[y * N + x] = new Color(1f, 1f, 1f, a);
                    }
                }
            Sprite s = Build(N, N, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        /// <summary>Vet chem hinh cung 16x16 khi linh giao tranh can chien.</summary>
        public static Sprite SlashArc()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'w', Color.white },
                { '#', new Color(1f, 0.95f, 0.65f, 0.9f) },
                { 'o', new Color(1f, 0.85f, 0.35f, 0.5f) },
            };
            return FromMap("fx_slash", new[]
            {
                ".........ooo....",
                ".......oo###o...",
                ".....oo##www#o..",
                "....o##wwwww#o..",
                "...o#www###oo...",
                "..o#www#ooo.....",
                "..o#ww#o........",
                ".o#ww#o.........",
                ".o#w#o..........",
                ".o##o...........",
                "..oo............",
                "................",
            }, palette);
        }

        /// <summary>Nhan vat chinh (Commander Aldric) 18x20: giap bac, ao choang do, mu vuong mien & kiem vang.</summary>
        public static Sprite HeroCommander()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'k', Hex(0x1E1B24) }, // vien toi
                { 'g', Hex(0xF5B928) }, // vang hoang gia
                { 'y', Hex(0xFFE97D) }, // anh vang sang
                { 'r', Hex(0xD9383A) }, // ao choang / mao do
                { 'd', Hex(0x8C1D24) }, // bong ao choang
                { 's', Hex(0xDCE4EE) }, // giap bac / luoi kiem
                { 'a', Hex(0x8D9BB0) }, // bong giap
                { 'w', Color.white },   // phan quang
                { 'f', Hex(0xF6C99E) }, // da mat
                { 'b', Hex(0x2B6CB0) }, // khien / hoa tiet xanh
            };
            return FromMap("ui_hero_commander", new[]
            {
                ".......rrrr.......",
                "......rrryrr......",
                "......kggggk....w.",
                ".....kgyggygk..ws.",
                ".....kssssssk..ws.",
                ".....ksfkkfsk..ws.",
                ".....kssffssk..ws.",
                "....dkkggggkk..ws.",
                "...drrksssskrr.ws.",
                "..drrkssbbsskrkws.",
                "..drdkssggsskdkggk",
                "..drdksssssskd.yg.",
                "..dd.kssaassk..kg.",
                ".....kggggggk.....",
                ".....ksskkssk.....",
                ".....kssk.ssk.....",
                ".....kaak.aak.....",
                "....kgggk.gggk....",
                "....kkkk..kkkk....",
                "..................",
            }, palette);
        }

        /// <summary>Lay sprite Pixel-Art cua tung vi Tuong (0=Aldric, 1=Lyra, 2=Garrick, 3=Ignis).</summary>
        public static Sprite HeroByIndex(int index)
        {
            switch (index)
            {
                case 1: return HeroLyra();
                case 2: return HeroGarrick();
                case 3: return HeroIgnis();
                default: return HeroCommander();
            }
        }

        /// <summary>Tuong 2 - Lyra (Frost Archmage) 18x20: ao choang xanh bang, mu phu thuy & quyen truong pha le.</summary>
        public static Sprite HeroLyra()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'k', Hex(0x14213D) },
                { 'b', Hex(0x1C7ED6) },
                { 'c', Hex(0x4DABF7) },
                { 'l', Hex(0xA5D8FF) },
                { 'w', Color.white },
                { 'g', Hex(0xFFD43B) },
                { 'f', Hex(0xFBE0C4) },
                { 's', Hex(0x74C0FC) },
            };
            return FromMap("ui_hero_lyra", new[]
            {
                ".......kk.....ll..",
                "......kbbk...lwwl.",
                ".....kbbbbk..lcll.",
                "....kbcbbcbk..kg..",
                "...kggggggggk.ks..",
                ".....ksssssk..ks..",
                ".....ksfkfsk..ks..",
                ".....kssffsk..ks..",
                "....kkbbbbkk..ks..",
                "...kcbkbbkbck.ks..",
                "..kcbbkllkbbkks...",
                "..kbbkllllkbbks...",
                "..kbbkcllckbbk....",
                "...kkbccccbkk.....",
                "....kbbbbbbk......",
                "....kbccccbk......",
                "....kbbbbbbk......",
                "....kcckkcck......",
                "....kkk..kkk......",
                "..................",
            }, palette);
        }

        /// <summary>Tuong 3 - Garrick (Golden Warlord) 18x20: giap vang rong, riu chien khong lo & ao choang luc bao.</summary>
        public static Sprite HeroGarrick()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'k', Hex(0x211915) },
                { 'g', Hex(0xF5B928) },
                { 'y', Hex(0xFFF3BF) },
                { 'o', Hex(0xC97B12) },
                { 'e', Hex(0x2B8A3E) },
                { 's', Hex(0xCED4DA) },
                { 'w', Color.white },
                { 'f', Hex(0xF0B88A) },
                { 'b', Hex(0x6E3B1A) },
            };
            return FromMap("ui_hero_garrick", new[]
            {
                "....kk....kk..sss.",
                "...kggk..kggkswws.",
                "....kggggggk.ksss.",
                "....kgyggygk..kb..",
                "....kggkkggk..kb..",
                "....kgfkkfgk..kb..",
                "....kggffggk..kb..",
                "...ekkggggkke.kb..",
                "..keekgoygkeekkb..",
                ".keekggggggkekgb..",
                ".kdekggyyggkdkgb..",
                ".kdekgogggokd.kb..",
                "..dd.kgggggk..kk..",
                "....kggggggk......",
                "....kggkkggk......",
                "....kggk.ggk......",
                "....kook.ook......",
                "...kgggk.gggk.....",
                "...kkkk..kkkk.....",
                "..................",
            }, palette);
        }

        /// <summary>Tuong 4 - Ignis (Dragon Sovereign) 18x20: sung rong do ruc, giap hanh tinh & kiem lua.</summary>
        public static Sprite HeroIgnis()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'k', Hex(0x1A1016) },
                { 'r', Hex(0xE03131) },
                { 'd', Hex(0x7F1D1D) },
                { 'o', Hex(0xFF6B2B) },
                { 'y', Hex(0xFFD43B) },
                { 'w', Color.white },
                { 'a', Hex(0x3B2F3A) },
                { 'g', Hex(0xF59F00) },
            };
            return FromMap("ui_hero_ignis", new[]
            {
                "..kk........kk.y..",
                "..krrk....krrkoy..",
                "...krrkggkrrkroy..",
                "....krrrrrrk.roy..",
                "....kaakkaak.roy..",
                "....kaykkyak.roy..",
                "....krrrrrrk.roy..",
                "...dkkggggkk.roy..",
                "..drrkaaaakrrkoy..",
                ".drrkarggrakrkggk.",
                ".drdkaroorakd.yg..",
                ".drdkaaaaaakd.kg..",
                "..dd.karrak...kk..",
                "....kggggggk......",
                "....kaakkaak......",
                "....kaak.aak......",
                "....krrk.rrk......",
                "...kgggk.gggk.....",
                "...kkkk..kkkk.....",
                "..................",
            }, palette);
        }

        /// <summary>Ngon tay tro Pixel-Art 16x18 (dau ngon tay o goc tren-trai de tro thang vao nut muc tieu).</summary>
        public static Sprite TutorialHand()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'k', Hex(0x1E1B24) },
                { 'w', Color.white },
                { 'c', Hex(0xFFF3DB) },
                { 's', Hex(0xE5C399) },
                { 'b', Hex(0x2B6CB0) },
                { 'g', Hex(0xF5B928) },
            };
            return FromMap("ui_tutorial_hand", new[]
            {
                "..kk............",
                ".kwwk...........",
                ".kwwk...........",
                ".kwwk...........",
                ".kwwkkk.........",
                ".kwwkwwkk.......",
                ".kwwkwwkwwkk....",
                ".kwwcwwcwwkck...",
                "kkwwcwwcwwcwwk..",
                "kwwwcwwcwwcwwk..",
                "kwwwwccccccwwk..",
                ".kwwwwccccccwk..",
                "..kwwwsssssswk..",
                "...kwwsssssswk..",
                "....kggggggggk..",
                "....kbbbbbbbbk..",
                "....kbbbbbbbbk..",
                "....kkkkkkkkkk..",
            }, palette);
        }

        /// <summary>Khung vien sang rong ruot 24x24 (9-slice) cho Tutorial Spotlight Highlight.</summary>
        public static Sprite HighlightFrame()
        {
            const string key = "ui_highlight_frame";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 24;
            var px = new Color32[N * N];
            Color outer = new Color(1f, 0.92f, 0.35f, 1f);
            Color inner = new Color(1f, 1f, 0.85f, 1f);
            for (int y = 0; y < N; y++)
            {
                for (int x = 0; x < N; x++)
                {
                    int d = Mathf.Min(Mathf.Min(x, N - 1 - x), Mathf.Min(y, N - 1 - y));
                    if (d == 0 || d == 1) px[y * N + x] = outer;
                    else if (d == 2) px[y * N + x] = inner;
                    else px[y * N + x] = new Color32(0, 0, 0, 0);
                }
            }
            Sprite s = Build(N, N, px, new Vector4(6f, 6f, 6f, 6f));
            Cache[key] = s;
            return s;
        }

        /// <summary>Kim cuong (Gems) 12x12 xanh lam lap lanh.</summary>
        public static Sprite Gem()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'k', Hex(0x133B5C) },
                { 'd', Hex(0x1971C2) },
                { 'c', Hex(0x3BC9DB) },
                { 'l', Hex(0x99E9F2) },
                { 'w', Color.white },
            };
            return FromMap("ui_gem", new[]
            {
                "...kkkkkk...",
                "..kllwwcck..",
                ".klwwclccdk.",
                "kllccccccddk",
                "kcccccccdddk",
                ".kccclccddk.",
                "..kccccddk..",
                "...kccddk...",
                "....kcdk....",
                ".....kk.....",
                "............",
                "............",
            }, palette);
        }

        /// <summary>Da Cuong Hoa (Shards) 12x12 tim phat sang.</summary>
        public static Sprite Shard()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'k', Hex(0x2B1442) },
                { 'd', Hex(0x7048E8) },
                { 'p', Hex(0xB197FC) },
                { 'l', Hex(0xE5DBFF) },
                { 'w', Color.white },
            };
            return FromMap("ui_shard", new[]
            {
                ".....kk.....",
                "....klpk....",
                "...klwppk...",
                "..klwpppdk..",
                "..kpppppdk..",
                ".kpppddppdk.",
                ".kppddddppk.",
                "..kpddddpk..",
                "...kdddpk...",
                "....kddk....",
                ".....kk.....",
                "............",
            }, palette);
        }

        /// <summary>Ruong kho bau Gacha (Chest) 16x14 go nau vien vang khoa hong ngoc.</summary>
        public static Sprite Chest()
        {
            var palette = new Dictionary<char, Color>
            {
                { 'k', Hex(0x231710) },
                { 'g', Hex(0xF5B928) },
                { 'y', Hex(0xFFE97D) },
                { 'b', Hex(0x8B4A1F) },
                { 'd', Hex(0x5C2D12) },
                { 'r', Hex(0xE03131) },
            };
            return FromMap("ui_chest", new[]
            {
                "..kkkkkkkkkkkk..",
                ".kgyyyyyyyyyygk.",
                "kgbbbbbbbbbbbbgk",
                "kgbbggbbbbggbbgk",
                "kggggggggggggggk",
                "kddddggyyggddddk",
                "kdbbbgyrrygbbbdk",
                "kdbbbgyrrygbbbdk",
                "kdbbbggggggbbbdk",
                "kdbbbbbbbbbbbbdk",
                "kddbbbbbbbbbbddk",
                "kggggggggggggggk",
                ".kkkkkkkkkkkkkk.",
                "................",
            }, palette);
        }

        // =====================================================================
        // Phong canh chien truong (pixel-art)
        // =====================================================================
        const int WallH = 18;

        /// <summary>
        /// Co + hoa + da + nhieu loai cay, duong dat THANG o giua, SONG ngang co CAU go thang, va toa thanh cat
        /// (tuong gach, cong vom, 2 thap tron gach co rang cua) o day. Cao h hang pixel; tuong thanh o cac hang thap nhat.
        /// </summary>
        public static Sprite Landscape(int w, int h)
        {
            string key = "landscape" + w + "x" + h;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            int riverBase = (int)(h * 0.5f);
            var px = new Color32[w * h];
            var rng = new System.Random(20261213);

            Color grassA = new Color(0.46f, 0.76f, 0.36f, 1f);
            Color grassB = new Color(0.4f, 0.7f, 0.32f, 1f);
            Color grassC = new Color(0.56f, 0.83f, 0.43f, 1f);
            Color dirt = new Color(0.87f, 0.76f, 0.55f, 1f);
            Color dirtDark = new Color(0.76f, 0.64f, 0.43f, 1f);
            Color dirtLight = new Color(0.94f, 0.85f, 0.66f, 1f);

            // 1) co
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = (Hash(x / 3, y / 3) % 4 == 0) ? grassB : grassA;
                    if (Hash(x, y) % 13 == 0) c = grassC;
                    px[y * w + x] = c;
                }

            // 2) duong di THANG, hoi rong dan ve phia thanh
            for (int y = WallH; y < h; y++)
            {
                float hw = PathHalf(y, h) + (Hash(y, 7) % 3 - 1) * 0.5f;
                for (int x = 0; x < w; x++)
                {
                    float d = Mathf.Abs(x + 0.5f - w * 0.5f);
                    if (d >= hw) continue;
                    int hh = Hash(x, y);
                    Color c = dirt;
                    if (hh % 9 == 0) c = dirtLight;
                    else if (hh % 11 == 0) c = dirtDark;
                    if (d > hw - 1.6f) c = dirtDark;
                    px[y * w + x] = c;
                }
            }

            // 3) song thang ngang qua ca man hinh
            Color sand = new Color(0.9f, 0.84f, 0.6f, 1f);
            Color water = new Color(0.3f, 0.62f, 0.92f, 1f);
            Color waterDark = new Color(0.2f, 0.46f, 0.8f, 1f);
            Color waterLight = new Color(0.64f, 0.86f, 0.98f, 1f);
            for (int x = 0; x < w; x++)
            {
                int half = 5 + Hash(x / 2, 1) % 2; // bo song hoi gon
                for (int dy = -half; dy <= half; dy++)
                {
                    int y = riverBase + dy;
                    int ad = Mathf.Abs(dy);
                    Color c;
                    if (ad == half) c = sand;
                    else if (ad == half - 1) c = waterDark;
                    else c = (Hash(x / 2 + y * 3, y) % 7 == 0) ? waterLight : water;
                    px[y * w + x] = c;
                }
            }

            // 4) hoa + da
            Color[] flower = { Color.white, new Color(1f, 0.85f, 0.25f, 1f), new Color(1f, 0.55f, 0.7f, 1f), new Color(0.75f, 0.6f, 1f, 1f) };
            for (int i = 0; i < 110; i++)
            {
                int fx = rng.Next(1, w - 1);
                int fy = rng.Next(WallH + 2, h - 1);
                if (OnPath(fx, fy, w, h, 3f) || Mathf.Abs(fy - riverBase) < 8) continue;
                PutPx(px, w, h, fx, fy, flower[rng.Next(flower.Length)]);
            }
            for (int i = 0; i < 20; i++)
            {
                int rx = rng.Next(3, w - 4);
                int rkY = rng.Next(WallH + 3, h - 3);
                if (OnPath(rx, rkY, w, h, 3f) || Mathf.Abs(rkY - riverBase) < 9) continue;
                Color rock = new Color(0.62f, 0.62f, 0.66f, 1f);
                Color rockLight = new Color(0.82f, 0.82f, 0.86f, 1f);
                PutPx(px, w, h, rx, rkY, rock);
                PutPx(px, w, h, rx + 1, rkY, rock);
                PutPx(px, w, h, rx + 2, rkY, rock);
                PutPx(px, w, h, rx, rkY + 1, rockLight);
                PutPx(px, w, h, rx + 1, rkY + 1, rockLight);
            }

            // 5) cay da dang (ve tu tren xuong de cay phia duoi che cay phia tren)
            var trees = new List<Vector3Int>(); // z = loai cay
            int tries = 0;
            while (trees.Count < 44 && tries++ < 1500)
            {
                int tx = rng.Next(3, w - 3);
                int ty = rng.Next(WallH + 8, h - 14);
                if (OnPath(tx, ty, w, h, 8f)) continue;
                if (Mathf.Abs(ty - riverBase) < 12) continue;
                bool tooClose = false;
                for (int k = 0; k < trees.Count; k++)
                {
                    if (Mathf.Abs(trees[k].x - tx) < 8 && Mathf.Abs(trees[k].y - ty) < 8) tooClose = true;
                }
                if (tooClose) continue;
                int roll = rng.Next(100);
                int kind = roll < 30 ? 0 : (roll < 55 ? 1 : (roll < 70 ? 2 : (roll < 85 ? 3 : 4)));
                trees.Add(new Vector3Int(tx, ty, kind));
            }
            trees.Sort((a, b) => b.y.CompareTo(a.y));
            for (int i = 0; i < trees.Count; i++)
            {
                int tx = trees[i].x;
                int ty = trees[i].y;
                switch (trees[i].z)
                {
                    case 0: DrawPine(px, w, h, tx, ty); break;
                    case 1:
                        DrawOak(px, w, h, tx, ty, new Color(0.12f, 0.4f, 0.2f, 1f), new Color(0.2f, 0.58f, 0.28f, 1f), new Color(0.36f, 0.72f, 0.36f, 1f));
                        break;
                    case 2: DrawBirch(px, w, h, tx, ty); break;
                    case 3: DrawBush(px, w, h, tx, ty); break;
                    default:
                        DrawOak(px, w, h, tx, ty, new Color(0.7f, 0.3f, 0.1f, 1f), new Color(0.92f, 0.55f, 0.15f, 1f), new Color(1f, 0.78f, 0.3f, 1f));
                        break;
                }
            }

            // 6) cau go THANG bac qua song, noi dung duong di
            DrawBridge(px, w, h, riverBase);

            // 7) toa thanh cat (ve cuoi de che cay)
            DrawCastle(px, w, h);

            Sprite s = Build(w, h, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        /// <summary>Nua chieu rong duong di tai hang y: rong gan thanh, hep o xa.</summary>
        static float PathHalf(int y, int h)
        {
            float t = Mathf.Clamp01((y - WallH) / (float)(h - WallH));
            return Mathf.Lerp(20f, 15f, t);
        }

        static bool OnPath(int x, int y, int w, int h, float margin)
        {
            return Mathf.Abs(x + 0.5f - w * 0.5f) < PathHalf(y, h) + margin;
        }

        static void DrawPine(Color32[] px, int w, int h, int cx, int baseY)
        {
            Color trunk = new Color(0.45f, 0.3f, 0.18f, 1f);
            Color dark = new Color(0.1f, 0.34f, 0.2f, 1f);
            Color mid = new Color(0.16f, 0.5f, 0.27f, 1f);
            Color light = new Color(0.3f, 0.66f, 0.36f, 1f);

            for (int yy = 0; yy < 3; yy++)
            {
                PutPx(px, w, h, cx, baseY + yy, trunk);
                PutPx(px, w, h, cx + 1, baseY + yy, trunk);
            }
            for (int layer = 0; layer < 3; layer++)
            {
                int baseRow = baseY + 3 + layer * 3;
                for (int k = 0; k < 5; k++)
                {
                    int half = k - layer;
                    if (half < 0) continue;
                    int rowY = baseRow + 4 - k;
                    for (int dx = -half; dx <= half; dx++)
                    {
                        Color c = mid;
                        if (Mathf.Abs(dx) == half) c = dark;
                        else if (dx < 0) c = light;
                        PutPx(px, w, h, cx + dx, rowY, c);
                    }
                }
            }
        }

        static void DrawOak(Color32[] px, int w, int h, int cx, int baseY, Color dark, Color mid, Color light)
        {
            Color trunk = new Color(0.45f, 0.3f, 0.18f, 1f);
            for (int yy = 0; yy < 4; yy++)
            {
                PutPx(px, w, h, cx, baseY + yy, trunk);
                PutPx(px, w, h, cx + 1, baseY + yy, trunk);
            }
            int cy = baseY + 9;
            for (int dy = -5; dy <= 5; dy++)
                for (int dx = -6; dx <= 6; dx++)
                {
                    float e = dx * dx / 36f + dy * dy / 25f;
                    if (e > 1f) continue;
                    Color c = mid;
                    if (e > 0.72f) c = dark;
                    else if (dx + dy < -2) c = light;
                    if (Hash(cx + dx, cy + dy) % 8 == 0) c = Color.Lerp(c, light, 0.5f);
                    PutPx(px, w, h, cx + dx, cy + dy, c);
                }
        }

        static void DrawBirch(Color32[] px, int w, int h, int cx, int baseY)
        {
            Color bark = new Color(0.94f, 0.93f, 0.88f, 1f);
            Color mark = new Color(0.3f, 0.28f, 0.28f, 1f);
            for (int yy = 0; yy < 8; yy++) PutPx(px, w, h, cx, baseY + yy, (yy % 3 == 1) ? mark : bark);
            int cy = baseY + 10;
            for (int dy = -4; dy <= 4; dy++)
                for (int dx = -4; dx <= 4; dx++)
                {
                    if (dx * dx + dy * dy > 17) continue;
                    Color c = new Color(0.55f, 0.82f, 0.4f, 1f);
                    if (dx * dx + dy * dy > 11) c = new Color(0.32f, 0.64f, 0.3f, 1f);
                    else if (dx + dy < -1) c = new Color(0.74f, 0.92f, 0.5f, 1f);
                    PutPx(px, w, h, cx + dx, cy + dy, c);
                }
        }

        static void DrawBush(Color32[] px, int w, int h, int cx, int baseY)
        {
            for (int dy = 0; dy <= 4; dy++)
                for (int dx = -5; dx <= 5; dx++)
                {
                    float e = dx * dx / 26f + (dy - 1) * (dy - 1) / 9f;
                    if (e > 1f) continue;
                    Color c = new Color(0.22f, 0.55f, 0.28f, 1f);
                    if (e > 0.7f) c = new Color(0.14f, 0.4f, 0.2f, 1f);
                    else if (dx < 0 && dy > 2) c = new Color(0.4f, 0.72f, 0.36f, 1f);
                    if (Hash(cx + dx, baseY + dy) % 9 == 0) c = new Color(0.9f, 0.25f, 0.3f, 1f); // qua do
                    PutPx(px, w, h, cx + dx, baseY + dy, c);
                }
        }

        /// <summary>Cau go THANG, doi xung qua duong tim; lan can co tru, san van ngang (khong co mo da).</summary>
        static void DrawBridge(Color32[] px, int w, int h, int riverBase)
        {
            Color plank = new Color(0.7f, 0.49f, 0.27f, 1f);
            Color plankLight = new Color(0.8f, 0.6f, 0.36f, 1f);
            Color gap = new Color(0.42f, 0.27f, 0.15f, 1f);
            Color rail = new Color(0.4f, 0.25f, 0.13f, 1f);
            Color post = new Color(0.58f, 0.38f, 0.2f, 1f);
            Color postTop = new Color(0.72f, 0.52f, 0.3f, 1f);
            Color abut = new Color(0.66f, 0.63f, 0.6f, 1f);
            Color abutDark = new Color(0.5f, 0.47f, 0.45f, 1f);
            Color shadow = new Color(0.16f, 0.36f, 0.66f, 1f);

            int center = w / 2;
            int y0 = riverBase - 9;
            int y1 = riverBase + 9;
            for (int y = y0; y <= y1; y++)
            {
                int half = Mathf.RoundToInt(PathHalf(y, h)) + 3;
                int x0 = center - half;
                int x1 = center + half;
                bool abutment = false; // bo phan mo da hai dau cau (nguoi dung thay xau)

                if (!abutment)
                {
                    PutPx(px, w, h, x0 - 1, y, shadow); // bong cau tren mat nuoc
                    PutPx(px, w, h, x1 + 1, y, shadow);
                }

                for (int x = x0 - (abutment ? 2 : 0); x <= x1 + (abutment ? 2 : 0); x++)
                {
                    Color c;
                    if (abutment)
                    {
                        c = ((x + y) % 5 == 0 || y == y0 || y == y1) ? abutDark : abut;
                    }
                    else if (x == x0 || x == x1)
                    {
                        c = ((y - y0) % 4 == 0) ? postTop : post;
                    }
                    else if (x == x0 + 1 || x == x1 - 1)
                    {
                        c = rail;
                    }
                    else if (y % 2 == 0)
                    {
                        c = gap;
                    }
                    else
                    {
                        c = (Hash(x, y) % 6 == 0) ? plankLight : plank;
                    }
                    PutPx(px, w, h, x, y, c);
                }
            }
        }

        // =====================================================================
        // Toa thanh cat: tuong gach, cong vom, 2 thap tron gach co rang cua (khong mai non)
        // =====================================================================
        static void DrawCastle(Color32[] px, int w, int h)
        {
            Color sand = new Color(0.88f, 0.76f, 0.54f, 1f);
            Color sandLight = new Color(0.97f, 0.88f, 0.67f, 1f);
            Color sandDark = new Color(0.7f, 0.57f, 0.38f, 1f);
            Color mortar = new Color(0.62f, 0.49f, 0.33f, 1f);

            // than tuong (gach so le)
            for (int y = 0; y < WallH - 3; y++)
                for (int x = 0; x < w; x++)
                {
                    bool line = (y % 4 == 0) || ((x + ((y / 4) % 2) * 3) % 6 == 0);
                    Color c = line ? mortar : (Hash(x, y) % 7 == 0 ? sandLight : sand);
                    if (y == WallH - 4) c = sandDark;
                    if (y < 2) c = Color.Lerp(c, sandDark, 0.5f);
                    px[y * w + x] = c;
                }
            // rang cua tren tuong
            for (int y = WallH - 3; y < WallH; y++)
                for (int x = 0; x < w; x++)
                {
                    if ((x / 4) % 2 != 0) continue;
                    Color c = (y == WallH - 1) ? sandLight : sand;
                    if (x % 4 == 0) c = mortar;
                    px[y * w + x] = c;
                }

            // 2 thap tron gach o hai dau tuong
            DrawSandTower(px, w, h, 17, 0, 11, 30);
            DrawSandTower(px, w, h, w - 18, 0, 11, 30);

            // cong vom go giua tuong, khung da
            int gx = w / 2;
            Color wood = new Color(0.45f, 0.28f, 0.16f, 1f);
            Color woodDark = new Color(0.32f, 0.2f, 0.11f, 1f);
            Color iron = new Color(0.26f, 0.26f, 0.3f, 1f);
            for (int y = 0; y <= 14; y++)
            {
                int half = y <= 9 ? 10 : 10 - (y - 9) * 2;
                if (half < 0) break;
                for (int dx = -half - 2; dx <= half + 2; dx++)
                {
                    Color c;
                    int ad = Mathf.Abs(dx);
                    if (ad > half + 1) c = sandDark;
                    else if (ad > half) c = sandLight;
                    else if (y == 4 || y == 9) c = iron;
                    else c = (ad % 3 == 0) ? woodDark : wood;
                    PutPx(px, w, h, gx + dx, y, c);
                }
            }
        }

        static void DrawSandTower(Color32[] px, int w, int h, int cx, int baseY, int r, int height)
        {
            Color sand = new Color(0.88f, 0.76f, 0.54f, 1f);
            Color sandLight = new Color(0.97f, 0.88f, 0.67f, 1f);
            Color sandDark = new Color(0.7f, 0.57f, 0.38f, 1f);
            Color mortar = new Color(0.62f, 0.49f, 0.33f, 1f);
            Color window = new Color(0.25f, 0.18f, 0.14f, 1f);

            // than thap tron: sang ben trai, toi ben phai, gach xep so le
            for (int y = 0; y < height; y++)
                for (int dx = -r; dx <= r; dx++)
                {
                    float t = (dx + r) / (2f * r);
                    Color c = t < 0.28f ? sandLight : (t > 0.72f ? sandDark : sand);
                    bool line = (y % 4 == 0) || ((dx + r + ((y / 4) % 2) * 3) % 6 == 0);
                    if (line) c = Color.Lerp(c, mortar, 0.5f);
                    if (Mathf.Abs(dx) == r) c = sandDark;
                    if (y < 2) c = Color.Lerp(c, sandDark, 0.5f);
                    PutPx(px, w, h, cx + dx, baseY + y, c);
                }

            // cua so: 1 lon o giua tren, 2 nho o duoi
            for (int yy = 0; yy < 4; yy++)
                for (int dx = -1; dx <= 1; dx++)
                    PutPx(px, w, h, cx + dx, baseY + height - 10 + yy, window);
            for (int dx = -2; dx <= 2; dx++) PutPx(px, w, h, cx + dx, baseY + height - 11, sandLight);
            for (int side = -1; side <= 1; side += 2)
                for (int yy = 0; yy < 3; yy++)
                    for (int dx = 0; dx < 2; dx++)
                        PutPx(px, w, h, cx + side * 6 + dx - (side > 0 ? 0 : 1), baseY + 8 + yy, window);

            // vanh san nhu ra + rang cua tron o dinh
            int ringR = r + 2;
            for (int dx = -ringR; dx <= ringR; dx++)
            {
                float t = (dx + ringR) / (2f * ringR);
                Color shade = t < 0.28f ? sandLight : (t > 0.72f ? sandDark : sand);
                PutPx(px, w, h, cx + dx, baseY + height, sandDark);
                PutPx(px, w, h, cx + dx, baseY + height + 1, shade);
                if (((dx + ringR) / 3) % 2 != 0) continue;
                for (int k = 2; k <= 4; k++) PutPx(px, w, h, cx + dx, baseY + height + k, k == 4 ? sandLight : shade);
            }
        }

        // =====================================================================
        // MAP 2: DOANH TRAI (12 cap tien hoa, 20x20 pixel-art)
        // =====================================================================
        /// <summary>
        /// 12 cap Doanh Trai (Map 2 - Merge Linh):
        /// 1: Leu trinh sat | 2: Leu chien binh + co | 3: Trai go | 4: Trai cung thu |
        /// 5: Doanh trai da | 6: Phao trai doi | 7: Thanh luy ky binh | 8: Thap huan luyen |
        /// 9: Den chien tranh | 10: Phao dai rong | 11: Dien hoang kim | 12: Dai ban doanh toi thuong.
        /// </summary>
        public static Sprite Barracks(int tier)
        {
            tier = Mathf.Clamp(tier, 1, GameBalance.MaxTier);
            string key = "barracks" + tier;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 20;
            var px = new Color32[N * N];
            var solid = new bool[N * N];

            Color accent = TowerColor(tier);
            Color accentLight = Color.Lerp(accent, Color.white, 0.45f);
            Color accentDark = Color.Lerp(accent, new Color(0.14f, 0.08f, 0.22f, 1f), 0.35f);
            Color wood = new Color(0.72f, 0.49f, 0.27f, 1f);
            Color woodLight = new Color(0.86f, 0.65f, 0.39f, 1f);
            Color woodDark = new Color(0.46f, 0.29f, 0.16f, 1f);
            Color stone = new Color(0.82f, 0.78f, 0.73f, 1f);
            Color stoneLight = new Color(0.94f, 0.91f, 0.86f, 1f);
            Color stoneDark = new Color(0.58f, 0.54f, 0.52f, 1f);
            Color gold = new Color(1f, 0.82f, 0.22f, 1f);
            Color goldLight = new Color(1f, 0.95f, 0.62f, 1f);
            Color gate = new Color(0.18f, 0.13f, 0.22f, 1f);
            Color glow = Color.Lerp(accent, Color.white, 0.65f);

            void Fill(int x0, int y0, int x1, int y1, Color c)
            {
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                    {
                        if (x < 1 || y < 1 || x >= N - 1 || y >= N - 1) continue;
                        px[y * N + x] = c;
                        solid[y * N + x] = true;
                    }
            }

            void Dot(int x, int y, Color c)
            {
                if (x < 1 || y < 1 || x >= N - 1 || y >= N - 1) return;
                px[y * N + x] = c;
                solid[y * N + x] = true;
            }

            void RoofTri(int cx, int baseY, int halfW, int roofH, Color mid, Color lt, Color dk)
            {
                for (int dy = 0; dy < roofH; dy++)
                {
                    int hw = Mathf.RoundToInt(Mathf.Lerp(halfW, 0f, dy / (float)Mathf.Max(1, roofH - 1)));
                    for (int dx = -hw; dx <= hw; dx++)
                    {
                        Color c = dx < 0 ? lt : (dx > 0 ? dk : mid);
                        if (dy == 0) c = dk;
                        Dot(cx + dx, baseY + dy, c);
                    }
                }
            }

            void Flag(int x, int y, int dir, Color cloth)
            {
                Dot(x, y, woodDark);
                Dot(x, y + 1, woodDark);
                Dot(x, y + 2, woodDark);
                Dot(x, y + 3, gold);
                Dot(x + dir, y + 3, cloth);
                Dot(x + dir * 2, y + 3, cloth);
                Dot(x + dir, y + 2, cloth);
            }

            switch (tier)
            {
                case 1: // Leu trinh sat don gian
                    RoofTri(10, 3, 6, 11, accent, accentLight, accentDark);
                    Fill(8, 3, 11, 7, gate);
                    Dot(9, 14, woodLight);
                    Dot(10, 14, woodDark);
                    break;

                case 2: // Leu chien binh + co
                    Fill(4, 3, 15, 7, accentDark);
                    RoofTri(10, 6, 7, 9, accent, accentLight, accentDark);
                    Fill(4, 6, 15, 6, gold);
                    Fill(8, 3, 11, 6, gate);
                    Flag(10, 14, 1, gold);
                    break;

                case 3: // Trai go mai doc
                    Fill(4, 2, 15, 10, wood);
                    Fill(4, 2, 6, 10, woodLight);
                    Fill(13, 2, 15, 10, woodDark);
                    Fill(4, 5, 15, 5, woodDark);
                    RoofTri(10, 10, 7, 7, accent, accentLight, accentDark);
                    Fill(8, 2, 11, 7, gate);
                    Dot(9, 4, gold);
                    break;

                case 4: // Trai cung thu + bia ngam
                    Fill(3, 2, 16, 10, wood);
                    Fill(3, 2, 5, 10, woodLight);
                    Fill(14, 2, 16, 10, woodDark);
                    Fill(2, 10, 17, 13, accent);
                    Fill(2, 12, 17, 13, accentLight);
                    Fill(3, 14, 16, 15, accentDark);
                    Fill(6, 2, 9, 7, gate);
                    // bia ngam tron ben phai
                    Fill(12, 5, 15, 8, Color.white);
                    Fill(13, 6, 14, 7, Hex(0xFF4757));
                    Flag(4, 14, 1, accentLight);
                    break;

                case 5: // Doanh trai da + mai ngoi + cua sat
                    Fill(3, 2, 16, 10, stone);
                    Fill(3, 2, 5, 10, stoneLight);
                    Fill(14, 2, 16, 10, stoneDark);
                    for (int x = 3; x <= 16; x += 3) Dot(x, 6, stoneDark);
                    RoofTri(10, 10, 8, 7, accent, accentLight, accentDark);
                    Fill(8, 2, 11, 7, gate);
                    Fill(8, 7, 11, 7, stoneLight);
                    Dot(5, 8, gate);
                    Dot(14, 8, gate);
                    break;

                case 6: // Phao trai doi (2 mai nhon)
                    Fill(2, 2, 17, 10, stone);
                    Fill(2, 2, 4, 10, stoneLight);
                    Fill(15, 2, 17, 10, stoneDark);
                    RoofTri(6, 10, 4, 7, accent, accentLight, accentDark);
                    RoofTri(13, 10, 4, 7, accent, accentLight, accentDark);
                    Fill(8, 2, 11, 7, gate);
                    Fill(9, 9, 10, 13, accentLight); // co giua
                    Flag(10, 13, 1, gold);
                    break;

                case 7: // Thanh luy ky binh (tuong rang cua + 2 co)
                    Fill(2, 2, 17, 12, stone);
                    Fill(2, 2, 5, 12, stoneLight);
                    Fill(14, 2, 17, 12, stoneDark);
                    Fill(2, 9, 17, 10, accent);
                    // rang cua
                    for (int x = 2; x <= 17; x += 3)
                    {
                        Fill(x, 13, Mathf.Min(17, x + 1), 14, stoneLight);
                    }
                    Fill(7, 2, 12, 8, gate);
                    Fill(7, 8, 12, 8, gold);
                    Flag(4, 14, 1, accent);
                    Flag(15, 14, -1, accent);
                    break;

                case 8: // Thap huan luyen 2 tang + khien giua
                    Fill(4, 2, 15, 13, stone);
                    Fill(4, 2, 6, 13, stoneLight);
                    Fill(13, 2, 15, 13, stoneDark);
                    Fill(2, 2, 4, 9, stoneDark);
                    Fill(15, 2, 17, 9, stoneDark);
                    RoofTri(10, 13, 6, 5, accent, accentLight, accentDark);
                    Fill(8, 2, 11, 6, gate);
                    // bieu tuong khien
                    Fill(8, 8, 11, 11, accent);
                    Fill(9, 9, 10, 10, goldLight);
                    break;

                case 9: // Den chien tranh (cot tru + mai vom + tinh the)
                    Fill(2, 2, 17, 4, stoneDark);
                    Fill(3, 4, 5, 11, stoneLight);
                    Fill(14, 4, 16, 11, stoneDark);
                    Fill(6, 4, 13, 11, stone);
                    Fill(8, 4, 11, 9, gate);
                    Fill(9, 5, 10, 8, glow);
                    // mai vom tron
                    for (int dy = 0; dy <= 5; dy++)
                    {
                        int hw = Mathf.RoundToInt(Mathf.Sqrt(Mathf.Max(0f, 1f - dy * dy / 28f)) * 6.5f);
                        for (int dx = -hw; dx <= hw; dx++)
                            Dot(10 + dx, 11 + dy, dx < 0 ? accentLight : (dx > 1 ? accentDark : accent));
                    }
                    Dot(10, 17, goldLight);
                    Dot(10, 18, glow);
                    break;

                case 10: // Phao dai rong (3 chop + canh mo rong + cong phat sang)
                    Fill(2, 2, 17, 11, stone);
                    Fill(2, 2, 4, 11, stoneLight);
                    Fill(15, 2, 17, 11, stoneDark);
                    Fill(7, 11, 12, 14, stone);
                    RoofTri(4, 11, 3, 5, accent, accentLight, accentDark);
                    RoofTri(15, 11, 3, 5, accent, accentLight, accentDark);
                    RoofTri(10, 14, 4, 5, accentLight, goldLight, accentDark);
                    Fill(7, 2, 12, 8, gate);
                    Fill(8, 3, 11, 7, glow);
                    Fill(2, 8, 17, 8, gold);
                    break;

                case 11: // Dien hoang kim (nhieu tang + vien vang + vuong mien)
                    Fill(2, 2, 17, 10, stone);
                    Fill(2, 2, 4, 10, stoneLight);
                    Fill(15, 2, 17, 10, stoneDark);
                    Fill(4, 10, 15, 14, gold);
                    Fill(5, 11, 14, 13, accent);
                    Fill(2, 9, 17, 10, goldLight);
                    RoofTri(5, 14, 2, 4, gold, goldLight, accentDark);
                    RoofTri(14, 14, 2, 4, gold, goldLight, accentDark);
                    RoofTri(10, 14, 4, 5, accentLight, goldLight, accent);
                    Fill(8, 2, 11, 8, gate);
                    Fill(9, 3, 10, 7, glow);
                    break;

                default: // Tier 12: Dai ban doanh toi thuong (3 thap + cong nang luong + sao dinh)
                    Fill(2, 2, 17, 12, stone);
                    Fill(2, 2, 5, 12, stoneLight);
                    Fill(14, 2, 17, 12, stoneDark);
                    Fill(2, 5, 17, 6, gold);
                    Fill(2, 11, 17, 12, goldLight);
                    Fill(7, 12, 12, 15, accent);
                    RoofTri(4, 12, 3, 5, accent, accentLight, accentDark);
                    RoofTri(15, 12, 3, 5, accent, accentLight, accentDark);
                    RoofTri(10, 15, 4, 4, gold, goldLight, accentDark);
                    Fill(7, 2, 12, 9, gate);
                    Fill(8, 3, 11, 8, glow);
                    Fill(9, 4, 10, 7, Color.white);
                    Dot(10, 18, Color.white);
                    Dot(9, 17, goldLight);
                    Dot(11, 17, goldLight);
                    break;
            }

            // Vien toi xung quanh khoi doanh trai de noi bat kieu pixel-art
            Color ink = new Color(0.14f, 0.08f, 0.22f, 1f);
            var outPx = (Color32[])px.Clone();
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    if (solid[y * N + x]) continue;
                    bool adj = (x > 0 && solid[y * N + (x - 1)])
                        || (x < N - 1 && solid[y * N + (x + 1)])
                        || (y > 0 && solid[(y - 1) * N + x])
                        || (y < N - 1 && solid[(y + 1) * N + x]);
                    if (adj) outPx[y * N + x] = ink;
                }

            Sprite s = Build(N, N, outPx, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        // =====================================================================
        // MAP 2: NEN CHIEN TUYEN PHAN CONG + CAN CU DICH PHIA TREN + TRAI TA PHIA DUOI
        // =====================================================================
        /// <summary>Nen dat bien ai vang am 16x16 lap duoc cho Map 2 (sau cum giao dien duoi).</summary>
        public static Sprite Map2Ground()
        {
            const string key = "map2ground";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 16;
            Color a = Hex(0xE8B86D);
            Color b = Hex(0xDCA458);
            Color c = Hex(0xF3CB82);
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int h = Hash(x + 17, y + 31);
                    px[y * N + x] = (h % 5 == 0) ? b : ((h % 9 == 0) ? c : a);
                }
            Sprite s = Build(N, N, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        /// <summary>San van go & dat nen 16x16 lap duoc cho san Doanh Trai Map 2.</summary>
        public static Sprite Map2CampFloor()
        {
            const string key = "map2campfloor";
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 16;
            Color seam = Hex(0x6E472B);
            Color plankA = Hex(0xB88252);
            Color plankB = Hex(0xA67244);
            Color nail = Hex(0x4E3422);
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int shift = ((y / 4) % 2) * 8;
                    bool seamY = y % 4 == 0;
                    bool seamX = (x + shift) % 16 == 0;
                    if (seamY || seamX) px[y * N + x] = seam;
                    else if (y % 4 == 2 && ((x + shift) % 16 == 2 || (x + shift) % 16 == 13)) px[y * N + x] = nail;
                    else px[y * N + x] = (Hash(x / 4, y / 4) % 3 == 0) ? plankB : plankA;
                }
            Sprite s = Build(N, N, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        /// <summary>
        /// Phong canh Map 2 (Phan cong - 135x168):
        /// - Dat bien ai nang vang am (tuoi sang, tuong phan han dong co Map 1)
        /// - Duong hanh quan lat da chay thang tu Trai Ta (day) len Can Cu Dich (dinh)
        /// - Suoi oc dao + cau chien dich gia co o giua
        /// - Cay co, cay tan cam, xuong rong, da sa thach, coc rao & co hieu hai ben duong
        /// - CAN CU DICH o phia tren (tuong da xam-tim, cong sat, 2 thap chop nhon co do)
        /// - TRAI TIEN TUYEN QUAN TA o day (hang rao go + 2 choi gac co xanh duong)
        /// </summary>
        public static Sprite LandscapeMap2(int w, int h)
        {
            string key = "landscape_map2_" + w + "x" + h;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            int riverBase = (int)(h * 0.49f);
            int enemyWallY = h - 38; // nam ro rang ngay duoi thanh HUD tren cung (top HUD che ~18px dinh)
            var px = new Color32[w * h];
            var rng = new System.Random(20261214);

            Color sandA = Hex(0xE8BA71);
            Color sandB = Hex(0xDBA559);
            Color sandC = Hex(0xF5D28C);
            Color roadA = Hex(0xB89B7C);
            Color roadB = Hex(0x9E8063);
            Color roadLight = Hex(0xCFAF8E);

            // 1) nen dat vang bien ai tuoi sang
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = (Hash(x / 3, y / 3) % 4 == 0) ? sandB : sandA;
                    if (Hash(x, y) % 11 == 0) c = sandC;
                    px[y * w + x] = c;
                }

            // 2) duong hanh quan lat da chay tu san Doanh Trai (day) len thang cong Can Cu Dich (dinh)
            for (int y = 0; y < enemyWallY + 2; y++)
            {
                float hw = PathHalf(Mathf.Max(WallH, y), h);
                for (int x = 0; x < w; x++)
                {
                    float d = Mathf.Abs(x + 0.5f - w * 0.5f);
                    if (d >= hw) continue;
                    bool brickLine = (y % 4 == 0) || ((x + ((y / 4) % 2) * 3) % 6 == 0);
                    Color c = brickLine ? roadB : (Hash(x, y) % 7 == 0 ? roadLight : roadA);
                    if (d > hw - 1.5f) c = Hex(0x876749);
                    px[y * w + x] = c;
                }
            }

            // 3) khe suoi oc dao xanh ngoc chay ngang giua chien tuyen
            Color bank = Hex(0xF3D999);
            Color water = Hex(0x2EC4B6);
            Color waterDark = Hex(0x1D9A90);
            Color waterLight = Hex(0x7FE5DC);
            for (int x = 0; x < w; x++)
            {
                int half = 5 + Hash(x / 2, 5) % 2;
                for (int dy = -half; dy <= half; dy++)
                {
                    int y = riverBase + dy;
                    int ad = Mathf.Abs(dy);
                    Color c = ad == half ? bank
                        : (ad == half - 1 ? waterDark
                        : (Hash(x / 2 + y * 3, y) % 6 == 0 ? waterLight : water));
                    PutPx(px, w, h, x, y, c);
                }
            }

            // 4) bui co kho + hoa sa mac + tang da sa thach do-cam
            Color[] desertFlower = { Hex(0xFF6B6B), Hex(0xFFD43B), Hex(0xFF922B), Hex(0x69DB7C) };
            for (int i = 0; i < 85; i++)
            {
                int fx = rng.Next(2, w - 2);
                int fy = rng.Next(WallH + 2, enemyWallY - 2);
                if (OnPath(fx, fy, w, h, 3f) || Mathf.Abs(fy - riverBase) < 8) continue;
                PutPx(px, w, h, fx, fy, desertFlower[rng.Next(desertFlower.Length)]);
            }
            for (int i = 0; i < 24; i++)
            {
                int rx = rng.Next(3, w - 5);
                int ry = rng.Next(WallH + 3, enemyWallY - 4);
                if (OnPath(rx, ry, w, h, 4f) || Mathf.Abs(ry - riverBase) < 9) continue;
                DrawRedRock(px, w, h, rx, ry);
            }

            // 5) cay vung bien ai (cay co, cay tan vang cam, xuong rong)
            var props = new List<Vector3Int>();
            int tries = 0;
            while (props.Count < 34 && tries++ < 1500)
            {
                int tx = rng.Next(4, w - 4);
                int ty = rng.Next(WallH + 6, enemyWallY - 12);
                if (OnPath(tx, ty, w, h, 9f)) continue;
                if (Mathf.Abs(ty - riverBase) < 11) continue;
                bool close = false;
                for (int k = 0; k < props.Count; k++)
                {
                    if (Mathf.Abs(props[k].x - tx) < 9 && Mathf.Abs(props[k].y - ty) < 9) close = true;
                }
                if (close) continue;
                int roll = rng.Next(100);
                int kind = roll < 45 ? 0 : (roll < 75 ? 1 : 2);
                props.Add(new Vector3Int(tx, ty, kind));
            }
            props.Sort((a, b) => b.y.CompareTo(a.y));
            for (int i = 0; i < props.Count; i++)
            {
                int tx = props[i].x;
                int ty = props[i].y;
                if (props[i].z == 0) DrawPalm(px, w, h, tx, ty);
                else if (props[i].z == 1)
                    DrawOak(px, w, h, tx, ty, Hex(0xA64B1C), Hex(0xE07A2E), Hex(0xF6B042));
                else DrawCactus(px, w, h, tx, ty);
            }

            // 6) co chien tuyen & coc rao doc 2 mep duong hanh quan
            for (int y = WallH + 14; y < enemyWallY - 8; y += 22)
            {
                if (Mathf.Abs(y - riverBase) < 12) continue;
                int hw = Mathf.RoundToInt(PathHalf(y, h)) + 4;
                Color banner = y > riverBase ? Hex(0xE63946) : Hex(0x339AF0); // nua tren co dich (do), nua duoi co ta (xanh)
                DrawRoadBanner(px, w, h, w / 2 - hw, y, banner);
                DrawRoadBanner(px, w, h, w / 2 + hw, y, banner);
            }

            // 7) cau chien dich bac qua suoi oc dao
            DrawBridge(px, w, h, riverBase);

            // 8) CAN CU DICH o dinh chien truong (muc tieu cong pha!)
            DrawEnemyFortress(px, w, h, enemyWallY);

            // 9) Mep xuat quan mo cua Doanh Trai (khong xay tuong/thap thanh o phia ta - chi co co xuat quan & thung tiep te)
            DrawCampDeparture(px, w, h);

            Sprite s = Build(w, h, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        static void DrawRedRock(Color32[] px, int w, int h, int x, int y)
        {
            Color dk = Hex(0x9E5739);
            Color md = Hex(0xC7744E);
            Color lt = Hex(0xE59B6F);
            PutPx(px, w, h, x, y, dk);
            PutPx(px, w, h, x + 1, y, dk);
            PutPx(px, w, h, x + 2, y, dk);
            PutPx(px, w, h, x + 3, y, dk);
            PutPx(px, w, h, x, y + 1, md);
            PutPx(px, w, h, x + 1, y + 1, md);
            PutPx(px, w, h, x + 2, y + 1, md);
            PutPx(px, w, h, x + 1, y + 2, lt);
            PutPx(px, w, h, x + 2, y + 2, lt);
        }

        static void DrawPalm(Color32[] px, int w, int h, int cx, int baseY)
        {
            Color trunk = Hex(0x8D5B34);
            Color trunkLt = Hex(0xB2794A);
            Color leafDk = Hex(0x2B8A3E);
            Color leafMd = Hex(0x40C057);
            Color leafLt = Hex(0x8CE99A);

            for (int yy = 0; yy < 9; yy++)
            {
                int lean = yy > 4 ? 1 : 0;
                PutPx(px, w, h, cx + lean, baseY + yy, yy % 2 == 0 ? trunk : trunkLt);
                PutPx(px, w, h, cx + lean + 1, baseY + yy, trunk);
            }
            int tx = cx + 1;
            int ty = baseY + 9;
            // tan la co xoe 4 huong
            for (int dx = -5; dx <= 5; dx++)
            {
                int drop = Mathf.Abs(dx) > 3 ? -2 : (Mathf.Abs(dx) > 1 ? -1 : 0);
                PutPx(px, w, h, tx + dx, ty + drop, Mathf.Abs(dx) > 3 ? leafDk : leafMd);
                PutPx(px, w, h, tx + dx, ty + drop + 1, dx < 0 ? leafLt : leafMd);
            }
            for (int dx = -3; dx <= 3; dx++) PutPx(px, w, h, tx + dx, ty + 2, leafLt);
            PutPx(px, w, h, tx, ty - 1, Hex(0x5C3B1E)); // trai dua
        }

        static void DrawCactus(Color32[] px, int w, int h, int cx, int baseY)
        {
            Color dk = Hex(0x237A48);
            Color md = Hex(0x37B26C);
            Color lt = Hex(0x69DB7C);
            for (int yy = 0; yy < 7; yy++)
            {
                PutPx(px, w, h, cx, baseY + yy, lt);
                PutPx(px, w, h, cx + 1, baseY + yy, yy == 0 ? dk : md);
            }
            // nhanh trai & phai
            PutPx(px, w, h, cx - 1, baseY + 3, md);
            PutPx(px, w, h, cx - 2, baseY + 3, dk);
            PutPx(px, w, h, cx - 2, baseY + 4, lt);
            PutPx(px, w, h, cx - 2, baseY + 5, md);
            PutPx(px, w, h, cx + 2, baseY + 2, md);
            PutPx(px, w, h, cx + 3, baseY + 2, dk);
            PutPx(px, w, h, cx + 3, baseY + 3, md);
            PutPx(px, w, h, cx + 3, baseY + 4, lt);
            PutPx(px, w, h, cx, baseY + 7, Hex(0xFF6B6B)); // hoa xuong rong
        }

        static void DrawRoadBanner(Color32[] px, int w, int h, int x, int y, Color cloth)
        {
            Color pole = Hex(0x5C3A21);
            for (int yy = 0; yy < 6; yy++) PutPx(px, w, h, x, y + yy, pole);
            PutPx(px, w, h, x + 1, y + 5, cloth);
            PutPx(px, w, h, x + 2, y + 5, cloth);
            PutPx(px, w, h, x + 1, y + 4, Color.Lerp(cloth, Color.black, 0.2f));
        }

        /// <summary>Can cu dich o phia tren chien truong: tuong da xam-tim, cong sat nhon, 2 thap chop do.</summary>
        static void DrawEnemyFortress(Color32[] px, int w, int h, int baseY)
        {
            Color wall = Hex(0x584E68);
            Color wallLt = Hex(0x746888);
            Color wallDk = Hex(0x3B3348);
            Color trim = Hex(0xC92A2A);
            Color trimLt = Hex(0xFF6B6B);
            Color iron = Hex(0x25212E);

            // nen san ben trong can cu dich (tu baseY len sat dinh man hinh)
            for (int y = baseY; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    bool tile = (y % 4 == 0) || ((x + (y / 4) * 3) % 6 == 0);
                    px[y * w + x] = tile ? wallDk : wall;
                }

            // mat tuong chinh cua dich
            for (int y = baseY; y < baseY + 14; y++)
                for (int x = 0; x < w; x++)
                {
                    bool line = (y % 4 == 0) || ((x + ((y / 4) % 2) * 3) % 6 == 0);
                    Color c = line ? wallDk : (Hash(x, y) % 6 == 0 ? wallLt : wall);
                    if (y == baseY) c = wallDk;
                    if (y == baseY + 13) c = trim;
                    px[y * w + x] = c;
                }

            // rang cua tren tuong dich
            for (int y = baseY + 14; y < baseY + 17; y++)
                for (int x = 0; x < w; x++)
                {
                    if ((x / 5) % 2 != 0) continue;
                    px[y * w + x] = (y == baseY + 16) ? wallLt : wall;
                }

            // 2 thap canh dich o 2 ben cong
            DrawEnemyTower(px, w, h, 24, baseY - 2, 10, 22, wall, wallLt, wallDk, trim, trimLt);
            DrawEnemyTower(px, w, h, w - 25, baseY - 2, 10, 22, wall, wallLt, wallDk, trim, trimLt);

            // cong sat nanh thep o giua
            int gx = w / 2;
            for (int y = 0; y <= 13; y++)
            {
                int half = y <= 8 ? 11 : 11 - (y - 8) * 2;
                if (half < 0) break;
                for (int dx = -half - 2; dx <= half + 2; dx++)
                {
                    int ad = Mathf.Abs(dx);
                    Color c;
                    if (ad > half + 1) c = wallDk;
                    else if (ad > half) c = trimLt;
                    else if (y == 3 || y == 7) c = wallLt;
                    else c = (ad % 3 == 0) ? wallDk : iron;
                    PutPx(px, w, h, gx + dx, baseY + y, c);
                }
            }
        }

        static void DrawEnemyTower(Color32[] px, int w, int h, int cx, int baseY, int r, int height,
            Color wall, Color wallLt, Color wallDk, Color roof, Color roofLt)
        {
            for (int y = 0; y < height; y++)
                for (int dx = -r; dx <= r; dx++)
                {
                    float t = (dx + r) / (2f * r);
                    Color c = t < 0.28f ? wallLt : (t > 0.72f ? wallDk : wall);
                    if (Mathf.Abs(dx) == r || y == 0) c = wallDk;
                    PutPx(px, w, h, cx + dx, baseY + y, c);
                }
            // cua so do ruc
            for (int yy = 0; yy < 4; yy++)
                for (int dx = -1; dx <= 1; dx++)
                    PutPx(px, w, h, cx + dx, baseY + 8 + yy, Hex(0xFF6B6B));

            // mai chop nhon do
            for (int dy = 0; dy <= 10; dy++)
            {
                int hw = Mathf.RoundToInt(Mathf.Lerp(r + 2, 0f, dy / 10f));
                for (int dx = -hw; dx <= hw; dx++)
                    PutPx(px, w, h, cx + dx, baseY + height + dy, dx < 0 ? roofLt : roof);
            }
        }

        /// <summary>Mep xuat quan mo cua Doanh Trai o day Map 2 (khong tuong thanh, khong choi gac - chi co co xanh & thung tiep te).</summary>
        static void DrawCampDeparture(Color32[] px, int w, int h)
        {
            Color crate = Hex(0xA66E3E);
            Color crateLt = Hex(0xC98D56);
            Color crateDk = Hex(0x6B4221);
            Color blue = Hex(0x339AF0);
            Color blueLt = Hex(0x74C0FC);
            Color pole = Hex(0x5A361C);

            // 2 co xuat quan nho hai ben mep duong di
            int gx = w / 2;
            int[] flags = { gx - 23, gx + 22 };
            for (int i = 0; i < flags.Length; i++)
            {
                int fx = flags[i];
                for (int y = 2; y < 13; y++) PutPx(px, w, h, fx, y, pole);
                for (int y = 9; y <= 12; y++)
                    for (int dx = 1; dx <= 4; dx++)
                        PutPx(px, w, h, fx + dx, y, y == 12 ? blueLt : blue);
            }

            // vai thung tiep te nho hai goc de goi khong khi doanh trai hanh quan
            int[] crates = { 12, 19, w - 24, w - 17 };
            for (int i = 0; i < crates.Length; i++)
            {
                int cx = crates[i];
                for (int y = 2; y <= 6; y++)
                    for (int dx = 0; dx <= 4; dx++)
                    {
                        Color c = (dx == 0 || dx == 4 || y == 2 || y == 6) ? crateDk : (y == 5 ? crateLt : crate);
                        PutPx(px, w, h, cx + dx, y, c);
                    }
            }
        }

        // =====================================================================
        // MAP 2: 12 CHUNG LOAI LINH QUAN TA (20x20 pixel-art, 1-1 voi 12 cap Doanh Trai)
        // =====================================================================
        /// <summary>
        /// 12 loai linh tuong ung 12 cap Doanh Trai:
        /// 1: Trinh sat (gay) | 2: Chien binh (riu nho) | 3: Kiem khien | 4: Cung thu |
        /// 5: Linh thuong | 6: Chien binh riu chien | 7: Ky si giap bac | 8: Paladin bua ta |
        /// 9: Phap su chien tran | 10: Chien binh rong | 11: Ho ve hoang kim | 12: Chien than anh sang.
        /// </summary>
        public static Sprite Soldier(int tier)
        {
            tier = Mathf.Clamp(tier, 1, GameBalance.MaxTier);
            string key = "soldier" + tier;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 20;
            var px = new Color32[N * N];
            var solid = new bool[N * N];

            Color accent = TowerColor(tier);
            Color accentLt = Color.Lerp(accent, Color.white, 0.45f);
            Color accentDk = Color.Lerp(accent, new Color(0.14f, 0.08f, 0.22f, 1f), 0.35f);
            Color glow = Color.Lerp(accent, Color.white, 0.72f);
            Color skin = Hex(0xFFD6A5);
            Color skinDk = Hex(0xE0A875);
            Color wood = Hex(0x9C6639);
            Color woodLt = Hex(0xC98D56);
            Color steel = Hex(0xCED4DA);
            Color steelLt = Hex(0xF8F9FA);
            Color steelDk = Hex(0x6C757D);
            Color gold = Hex(0xFFD43B);
            Color goldLt = Hex(0xFFF3BF);
            Color boot = Hex(0x4A3222);
            Color eye = Hex(0x1E152A);

            void Dot(int x, int y, Color c)
            {
                if (x < 1 || y < 1 || x >= N - 1 || y >= N - 1) return;
                px[y * N + x] = c;
                solid[y * N + x] = true;
            }

            void Fill(int x0, int y0, int x1, int y1, Color c)
            {
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++)
                        Dot(x, y, c);
            }

            void DrawHumanBase(Color bodyCol, Color bodyLt, Color bodyDk, bool armoredHead)
            {
                // 2 chan
                Fill(7, 2, 8, 4, boot);
                Fill(11, 2, 12, 4, boot);
                // than
                Fill(6, 5, 13, 10, bodyCol);
                Fill(6, 5, 7, 10, bodyLt);
                Fill(12, 5, 13, 10, bodyDk);
                Fill(6, 6, 13, 6, boot); // that lung
                // dau
                Fill(7, 11, 12, 15, armoredHead ? steel : skin);
                if (!armoredHead)
                {
                    Fill(11, 11, 12, 15, skinDk);
                    Dot(8, 13, eye);
                    Dot(11, 13, eye);
                }
                else
                {
                    Fill(7, 14, 12, 15, steelLt);
                    Fill(8, 12, 11, 13, eye); // khe mat mu giap
                    Dot(9, 13, glow);
                    Dot(10, 13, glow);
                }
            }

            switch (tier)
            {
                case 1: // Trinh sat: mu vai + gay go
                    DrawHumanBase(accent, accentLt, accentDk, false);
                    Fill(6, 15, 13, 16, accent);
                    Fill(8, 17, 11, 17, accentLt);
                    // gay go tay phai
                    Fill(14, 5, 15, 14, wood);
                    Dot(14, 15, woodLt);
                    break;

                case 2: // Chien binh: bang dau + riu nho
                    DrawHumanBase(accent, accentLt, accentDk, false);
                    Fill(7, 15, 12, 16, accentDk);
                    Fill(7, 15, 12, 15, gold);
                    // riu tay phai
                    Fill(14, 6, 14, 13, wood);
                    Fill(15, 11, 17, 14, steel);
                    Fill(16, 12, 17, 14, steelLt);
                    break;

                case 3: // Kiem khien: khien trai + kiem sat phai
                    DrawHumanBase(accent, accentLt, accentDk, false);
                    Fill(7, 15, 12, 16, steel);
                    // khien go vien mau ben trai
                    Fill(3, 5, 6, 10, wood);
                    Fill(4, 6, 5, 9, accent);
                    // kiem sat ben phai
                    Fill(14, 7, 15, 8, gold);
                    Fill(15, 9, 16, 16, steel);
                    Dot(15, 16, steelLt);
                    break;

                case 4: // Cung thu: mu trum + cay cung cong
                    DrawHumanBase(accent, accentLt, accentDk, false);
                    Fill(6, 14, 13, 17, accentDk);
                    Fill(7, 16, 12, 17, accent);
                    // cay cung cong ben phai
                    Dot(14, 15, woodLt);
                    Dot(15, 14, wood);
                    Dot(16, 12, wood);
                    Dot(16, 10, wood);
                    Dot(16, 8, wood);
                    Dot(15, 6, wood);
                    Dot(14, 5, woodLt);
                    Fill(14, 6, 14, 14, Color.white); // day cung
                    Fill(14, 10, 17, 10, goldLt);     // mui ten
                    break;

                case 5: // Linh thuong: mu tru sat + ngon giao dai
                    DrawHumanBase(steel, steelLt, steelDk, false);
                    Fill(6, 7, 13, 9, accent); // ao giap mau
                    Fill(6, 14, 13, 16, steel);
                    Fill(7, 16, 12, 17, steelLt);
                    // giao dai chia len troi
                    Fill(15, 3, 15, 14, wood);
                    Fill(14, 15, 16, 17, steelLt);
                    Dot(15, 18, Color.white);
                    break;

                case 6: // Chien binh riu chien: mu sung Viking + dai riu 2 luoi
                    DrawHumanBase(accent, accentLt, accentDk, false);
                    Fill(6, 14, 13, 16, steelDk);
                    // sung 2 ben mu
                    Fill(4, 15, 5, 17, goldLt);
                    Fill(14, 15, 15, 17, goldLt);
                    // dai riu 2 luoi
                    Fill(15, 4, 15, 15, wood);
                    Fill(13, 12, 14, 16, steel);
                    Fill(16, 12, 17, 16, steelLt);
                    break;

                case 7: // Ky si giap bac: mu chum long + khien lon + kiem dai
                    DrawHumanBase(steel, steelLt, steelDk, true);
                    Fill(8, 7, 11, 9, accent);
                    // chum long tren mu
                    Fill(9, 16, 11, 18, accent);
                    Fill(11, 17, 13, 18, accentLt);
                    // khien lon trai
                    Fill(3, 4, 6, 11, accent);
                    Fill(4, 5, 5, 10, gold);
                    // kiem dai phai
                    Fill(14, 7, 16, 8, gold);
                    Fill(15, 9, 16, 17, steelLt);
                    break;

                case 8: // Paladin: ao choang + bua ta vang lon
                    Fill(4, 3, 15, 10, accentDk); // ao choang rong
                    DrawHumanBase(steel, steelLt, steelDk, true);
                    Fill(7, 6, 12, 9, gold);
                    Fill(8, 16, 11, 17, gold);
                    // bua ta vang lon
                    Fill(15, 5, 15, 13, wood);
                    Fill(13, 13, 18, 17, gold);
                    Fill(14, 14, 17, 16, goldLt);
                    break;

                case 9: // Phap su chien tran: mu phu thuy nhon + quyen truong phat sang
                    Fill(5, 3, 14, 10, accent); // ao choang phap su
                    Fill(5, 3, 7, 10, accentLt);
                    Fill(12, 3, 14, 10, accentDk);
                    Fill(7, 11, 12, 14, skin);
                    Dot(8, 12, eye);
                    Dot(11, 12, eye);
                    // mu phu thuy nhon
                    Fill(4, 14, 15, 15, accentDk);
                    Fill(6, 16, 13, 16, accent);
                    Fill(8, 17, 11, 17, accentLt);
                    Dot(9, 18, gold);
                    // quyen truong cau phep
                    Fill(15, 3, 15, 13, woodLt);
                    Fill(14, 14, 17, 17, accentLt);
                    Fill(15, 15, 16, 16, Color.white);
                    break;

                case 10: // Chien binh rong: canh rong + sung rong + kiem lua
                    // canh rong 2 ben
                    Fill(2, 8, 5, 14, accentDk);
                    Fill(3, 10, 5, 13, accent);
                    Fill(14, 8, 17, 14, accentDk);
                    Fill(14, 10, 16, 13, accent);
                    DrawHumanBase(accent, accentLt, accentDk, true);
                    // sung rong tren mu
                    Fill(5, 16, 7, 18, gold);
                    Fill(12, 16, 14, 18, gold);
                    // kiem nang luong ruc sang
                    Fill(15, 6, 16, 16, accentLt);
                    Fill(16, 9, 17, 17, glow);
                    break;

                case 11: // Ho ve hoang kim: giap vang khoi lon + dai dao
                    Fill(6, 2, 8, 5, gold);
                    Fill(11, 2, 13, 5, gold);
                    Fill(4, 5, 15, 12, gold);
                    Fill(4, 5, 6, 12, goldLt);
                    Fill(13, 5, 15, 12, wood);
                    Fill(7, 7, 12, 10, accent);
                    Fill(9, 8, 10, 9, glow);
                    Fill(6, 12, 13, 16, gold);
                    Fill(7, 13, 12, 14, eye);
                    Fill(8, 13, 11, 14, glow);
                    Fill(8, 17, 11, 18, accentLt);
                    // dai dao vang ben phai
                    Fill(16, 4, 16, 16, steelLt);
                    Fill(17, 11, 18, 17, glow);
                    break;

                default: // Tier 12: Chien than anh sang (canh anh sang + hao quang + dai kiem sao)
                    // doi canh anh sang lon 2 ben
                    Fill(1, 9, 5, 15, glow);
                    Fill(2, 11, 5, 14, Color.white);
                    Fill(14, 9, 18, 15, glow);
                    Fill(14, 11, 17, 14, Color.white);
                    // than giap trang-vang uy nghi
                    Fill(7, 2, 8, 5, gold);
                    Fill(11, 2, 12, 5, gold);
                    Fill(5, 5, 14, 11, steelLt);
                    Fill(6, 6, 13, 10, gold);
                    Fill(8, 7, 11, 9, accent);
                    Fill(9, 8, 10, 8, Color.white);
                    Fill(7, 11, 12, 15, steelLt);
                    Fill(8, 12, 11, 13, glow);
                    // vong hao quang / vuong mien
                    Fill(7, 17, 12, 18, goldLt);
                    Fill(9, 18, 10, 18, Color.white);
                    // dai kiem anh sang
                    Fill(15, 5, 16, 17, glow);
                    Fill(16, 7, 16, 18, Color.white);
                    break;
            }

            // Vien pixel toi sac net
            Color ink = new Color(0.12f, 0.07f, 0.2f, 1f);
            var outPx = (Color32[])px.Clone();
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    if (solid[y * N + x]) continue;
                    bool adj = (x > 0 && solid[y * N + (x - 1)])
                        || (x < N - 1 && solid[y * N + (x + 1)])
                        || (y > 0 && solid[(y - 1) * N + x])
                        || (y < N - 1 && solid[(y + 1) * N + x]);
                    if (adj) outPx[y * N + x] = ink;
                }

            Sprite s = Build(N, N, outPx, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        // =====================================================================
        // BIOME ENVIRONMENTS RIENG BIET CHO TUNG CHUONG (Chuong 1..4 x 2 pha = 8 map BG rieng!)
        //   Chuong 1: Thao Nguyen Xanh (Def) / Bien Ai Nang Vang (Siege)
        //   Chuong 2: Cao Nguyen Da Do & Hem Nui (Mesa Cliffs, Baobab, Phao Dai Da Do / Sat)
        //   Chuong 3: Rung Bang Tuyet Phuong Bac (Thong Tuyet, Song Bang, Tinh The Bang, Thanh Bang)
        //   Chuong 4: Vung Nham Thach & Hac Vuong Do (Song Dung Nham, Magma, Thanh Hac Dien / Hoang Thanh 3 Thap)
        // =====================================================================

        public static Sprite DefenseBattlefield(int w, int h, int chapterIndex)
        {
            switch (chapterIndex)
            {
                case 0: return Landscape(w, h);
                case 1: return LandscapeCanyon(w, h, false);
                case 2: return LandscapeSnow(w, h, false);
                default: return LandscapeVolcanic(w, h, false);
            }
        }

        public static Sprite SiegeBattlefield(int w, int h, int chapterIndex)
        {
            switch (chapterIndex)
            {
                case 0: return LandscapeMap2(w, h);
                case 1: return LandscapeCanyon(w, h, true);
                case 2: return LandscapeSnow(w, h, true);
                default: return LandscapeVolcanic(w, h, true);
            }
        }

        public static Sprite ChapterGround(int chapterIndex, bool isSiege)
        {
            if (chapterIndex == 0) return isSiege ? Map2Ground() : Grass();
            string key = "ch_ground_" + chapterIndex + "_" + (isSiege ? "s" : "d");
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 16;
            Color a, b, c;
            if (chapterIndex == 1) // Cao nguyen da do
            {
                a = isSiege ? Hex(0xD98A54) : Hex(0xE09F5A);
                b = isSiege ? Hex(0xC47441) : Hex(0xCC8A48);
                c = Hex(0xF0B873);
            }
            else if (chapterIndex == 2) // Bang tuyet
            {
                a = isSiege ? Hex(0xCFE8F7) : Hex(0xDEF0FA);
                b = isSiege ? Hex(0xB4D7EE) : Hex(0xC4E1F4);
                c = Hex(0xF4FAFF);
            }
            else // Vung nham thach sang
            {
                a = isSiege ? Hex(0x6E5566) : Hex(0x7B6070);
                b = isSiege ? Hex(0x594252) : Hex(0x654D5C);
                c = Hex(0x967584);
            }

            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int hh = Hash(x + chapterIndex * 13, y + (isSiege ? 29 : 7));
                    px[y * N + x] = (hh % 5 == 0) ? b : ((hh % 10 == 0) ? c : a);
                }
            Sprite s = Build(N, N, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        /// <summary>San ban co 16x16 phu hop tung Chuong & Pha.</summary>
        public static Sprite ChapterBoardFloor(int chapterIndex, bool isSiege)
        {
            if (chapterIndex == 0) return isSiege ? Map2CampFloor() : Stone();
            string key = "ch_floor_" + chapterIndex + "_" + (isSiege ? "s" : "d");
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int N = 16;
            var px = new Color32[N * N];
            Color mortar, tileA, tileB;
            if (chapterIndex == 1) // Gach sa thach do cam
            {
                mortar = Hex(0x7C4832);
                tileA = isSiege ? Hex(0xBF7A52) : Hex(0xCF8B60);
                tileB = isSiege ? Hex(0xAD6944) : Hex(0xBA7950);
            }
            else if (chapterIndex == 2) // Da bang xanh bac
            {
                mortar = Hex(0x6C8CA8);
                tileA = isSiege ? Hex(0xB9D6EC) : Hex(0xC9E3F5);
                tileB = isSiege ? Hex(0xA4C5DF) : Hex(0xB3D2E8);
            }
            else // Da bazan am vien dong
            {
                mortar = Hex(0x3D2E3D);
                tileA = isSiege ? Hex(0x6E586B) : Hex(0x7B6478);
                tileB = isSiege ? Hex(0x5E495C) : Hex(0x6B5468);
            }

            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int offset = ((y / 4) % 2) * 4;
                    bool line = (y % 4 == 0) || ((x + offset) % 8 == 0);
                    px[y * N + x] = line ? mortar : (Hash(x / 8 + (y / 4) * 5, y / 4) % 3 == 0 ? tileB : tileA);
                }
            Sprite s = Build(N, N, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        // =====================================================================
        // CHUONG 2: CAO NGUYEN DA DO & HEM NUI (Crimson Canyon & Mesa)
        // =====================================================================
        static Sprite LandscapeCanyon(int w, int h, bool isSiege)
        {
            string key = "landscape_canyon_" + (isSiege ? "s_" : "d_") + w + "x" + h;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            int riverBase = (int)(h * 0.5f);
            int enemyWallY = h - 38;
            var px = new Color32[w * h];
            var rng = new System.Random(isSiege ? 202622 : 202621);

            Color groundA = isSiege ? Hex(0xDC9158) : Hex(0xE6A763);
            Color groundB = isSiege ? Hex(0xC77B45) : Hex(0xD49250);
            Color groundC = Hex(0xF5C27D);
            Color roadA = Hex(0xC98D5A);
            Color roadB = Hex(0xA86E42);
            Color roadLt = Hex(0xDEA673);

            // 1) Dat cao nguyen do cam ruc nang
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = (Hash(x / 3, y / 3) % 4 == 0) ? groundB : groundA;
                    if (Hash(x, y) % 12 == 0) c = groundC;
                    px[y * w + x] = c;
                }

            // 2) Vach da ban (Mesa Cliffs) phan tang doc 2 ben le man hinh
            DrawMesaSides(px, w, h, isSiege ? enemyWallY : h);

            // 3) Duong dat do lat da phien
            int roadStart = isSiege ? 0 : WallH;
            int roadEnd = isSiege ? enemyWallY + 2 : h;
            for (int y = roadStart; y < roadEnd; y++)
            {
                float hw = PathHalf(Mathf.Max(WallH, y), h);
                for (int x = 0; x < w; x++)
                {
                    float d = Mathf.Abs(x + 0.5f - w * 0.5f);
                    if (d >= hw) continue;
                    int hh = Hash(x, y);
                    Color c = hh % 8 == 0 ? roadLt : (hh % 10 == 0 ? roadB : roadA);
                    if (d > hw - 1.6f) c = Hex(0x8C5633);
                    px[y * w + x] = c;
                }
            }

            // 4) Khe vuc nuoc xanh ngoc / cat hoang hon chay ngang
            Color bank = Hex(0xA65738);
            Color canyonWater = Hex(0x2A9D8F);
            Color canyonDark = Hex(0x1D6F66);
            Color canyonLt = Hex(0x6CD4C7);
            for (int x = 0; x < w; x++)
            {
                int half = 6 + Hash(x / 3, 2) % 2;
                for (int dy = -half; dy <= half; dy++)
                {
                    int y = riverBase + dy;
                    int ad = Mathf.Abs(dy);
                    Color c = ad == half ? bank
                        : (ad == half - 1 ? canyonDark
                        : (Hash(x / 2 + y * 3, y) % 6 == 0 ? canyonLt : canyonWater));
                    PutPx(px, w, h, x, y, c);
                }
            }

            // 5) Da do + hoa xuong rong + bui co kho
            Color[] accents = { Hex(0xFF595E), Hex(0xFFCA3A), Hex(0x8AC926) };
            int maxPropY = isSiege ? enemyWallY - 4 : h - 4;
            for (int i = 0; i < 65; i++)
            {
                int fx = rng.Next(12, w - 12);
                int fy = rng.Next(WallH + 2, maxPropY);
                if (OnPath(fx, fy, w, h, 3f) || Mathf.Abs(fy - riverBase) < 9) continue;
                PutPx(px, w, h, fx, fy, accents[rng.Next(accents.Length)]);
            }
            for (int i = 0; i < 20; i++)
            {
                int rx = rng.Next(12, w - 16);
                int ry = rng.Next(WallH + 3, maxPropY - 3);
                if (OnPath(rx, ry, w, h, 4f) || Mathf.Abs(ry - riverBase) < 10) continue;
                DrawRedRock(px, w, h, rx, ry);
            }

            // 6) Cay Baobab tan phang + Xuong rong lon + Duoc lua trai doc duong
            var props = new List<Vector3Int>();
            int tries = 0;
            while (props.Count < 28 && tries++ < 1400)
            {
                int tx = rng.Next(13, w - 13);
                int ty = rng.Next(WallH + 7, maxPropY - 10);
                if (OnPath(tx, ty, w, h, 9f) || Mathf.Abs(ty - riverBase) < 12) continue;
                bool close = false;
                for (int k = 0; k < props.Count; k++)
                    if (Mathf.Abs(props[k].x - tx) < 10 && Mathf.Abs(props[k].y - ty) < 9) close = true;
                if (close) continue;
                props.Add(new Vector3Int(tx, ty, rng.Next(100) < 55 ? 0 : 1));
            }
            props.Sort((a, b) => b.y.CompareTo(a.y));
            for (int i = 0; i < props.Count; i++)
            {
                if (props[i].z == 0) DrawAcaciaTree(px, w, h, props[i].x, props[i].y);
                else DrawCactus(px, w, h, props[i].x, props[i].y);
            }

            // 7) Cau go bac qua khe vuc
            DrawBridge(px, w, h, riverBase);

            // 8) Cong trinh rieng theo pha
            if (isSiege)
            {
                DrawCanyonEnemyCitadel(px, w, h, enemyWallY);
                DrawCampDeparture(px, w, h);
            }
            else
            {
                DrawRedSandstoneCastle(px, w, h);
            }

            Sprite s = Build(w, h, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        static void DrawMesaSides(Color32[] px, int w, int h, int maxY)
        {
            Color mesaTop = Hex(0xC96642);
            Color mesaMid = Hex(0xA64B2E);
            Color mesaDk = Hex(0x7A321F);
            for (int y = WallH; y < maxY; y++)
            {
                int leftW = 7 + (Hash(y / 6, 3) % 5);
                int rightW = 7 + (Hash(y / 6, 9) % 5);
                for (int x = 0; x < leftW; x++)
                {
                    Color c = x == leftW - 1 ? mesaDk : (y % 5 == 0 ? mesaTop : mesaMid);
                    PutPx(px, w, h, x, y, c);
                }
                for (int x = w - rightW; x < w; x++)
                {
                    Color c = x == w - rightW ? mesaDk : (y % 5 == 0 ? mesaTop : mesaMid);
                    PutPx(px, w, h, x, y, c);
                }
            }
        }

        static void DrawAcaciaTree(Color32[] px, int w, int h, int cx, int baseY)
        {
            Color trunk = Hex(0x6E4226);
            Color leafDk = Hex(0x4C7A2B);
            Color leafMd = Hex(0x74A838);
            Color leafLt = Hex(0xA6D455);
            for (int yy = 0; yy < 7; yy++)
            {
                PutPx(px, w, h, cx, baseY + yy, trunk);
                if (yy > 3) PutPx(px, w, h, cx - 2, baseY + yy, trunk);
                if (yy > 3) PutPx(px, w, h, cx + 2, baseY + yy, trunk);
            }
            // tan cay phang rong dac trung cao nguyen
            for (int dy = 0; dy <= 3; dy++)
            {
                int hw = dy == 0 ? 7 : (dy == 1 ? 8 : (dy == 2 ? 6 : 3));
                for (int dx = -hw; dx <= hw; dx++)
                {
                    Color c = dy == 0 ? leafDk : (dy >= 2 ? leafLt : leafMd);
                    PutPx(px, w, h, cx + dx, baseY + 7 + dy, c);
                }
            }
        }

        /// <summary>Thanh Da Do Chuong 2 (Thu): tuong gach dat nung, 2 thap vuong co chau lua chay ruc.</summary>
        static void DrawRedSandstoneCastle(Color32[] px, int w, int h)
        {
            Color brick = Hex(0xC96747);
            Color brickLt = Hex(0xE68A65);
            Color brickDk = Hex(0x8C3D28);
            Color trim = Hex(0xF4C44E);

            for (int y = 0; y < WallH - 3; y++)
                for (int x = 0; x < w; x++)
                {
                    bool line = (y % 4 == 0) || ((x + ((y / 4) % 2) * 3) % 6 == 0);
                    Color c = line ? brickDk : (Hash(x, y) % 7 == 0 ? brickLt : brick);
                    if (y == WallH - 5) c = trim;
                    px[y * w + x] = c;
                }
            for (int y = WallH - 3; y < WallH; y++)
                for (int x = 0; x < w; x++)
                {
                    if ((x / 5) % 2 != 0) continue;
                    px[y * w + x] = y == WallH - 1 ? brickLt : brick;
                }

            // 2 thap vuong + chau lua ruc chay o 2 goc
            int[] xs = { 17, w - 18 };
            for (int t = 0; t < xs.Length; t++)
            {
                int cx = xs[t];
                for (int y = 0; y < 29; y++)
                    for (int dx = -10; dx <= 10; dx++)
                    {
                        Color c = dx < -5 ? brickLt : (dx > 5 ? brickDk : brick);
                        if (Mathf.Abs(dx) == 10 || y % 5 == 0) c = brickDk;
                        if (y == 22) c = trim;
                        PutPx(px, w, h, cx + dx, y, c);
                    }
                // chau lua sat + ngon lua tren dinh thap
                for (int dx = -5; dx <= 5; dx++) PutPx(px, w, h, cx + dx, 29, Hex(0x3D353A));
                for (int dx = -4; dx <= 4; dx++) PutPx(px, w, h, cx + dx, 30, Hex(0xFF595E));
                for (int dx = -3; dx <= 3; dx++) PutPx(px, w, h, cx + dx, 31, Hex(0xFF922B));
                for (int dx = -2; dx <= 2; dx++) PutPx(px, w, h, cx + dx, 32, Hex(0xFFD43B));
                PutPx(px, w, h, cx, 33, Color.white);
            }

            // Cong vom sat + huy hieu mat troi vang
            int gx = w / 2;
            for (int y = 0; y <= 14; y++)
            {
                int half = y <= 9 ? 10 : 10 - (y - 9) * 2;
                if (half < 0) break;
                for (int dx = -half - 2; dx <= half + 2; dx++)
                {
                    int ad = Mathf.Abs(dx);
                    Color c = ad > half + 1 ? brickDk : (ad > half ? trim : (y % 4 == 0 ? Hex(0x495057) : Hex(0x3A2820)));
                    PutPx(px, w, h, gx + dx, y, c);
                }
            }
        }

        static void DrawCanyonEnemyCitadel(Color32[] px, int w, int h, int baseY)
        {
            Color iron = Hex(0x52494E);
            Color ironLt = Hex(0x756A70);
            Color ironDk = Hex(0x332D31);
            Color rust = Hex(0xD94E34);
            Color rustLt = Hex(0xFF8356);

            for (int y = baseY; y < h; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = ((y % 4 == 0) || ((x + (y / 4) * 3) % 6 == 0)) ? ironDk : iron;

            for (int y = baseY; y < baseY + 15; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = (y == baseY || y == baseY + 14) ? ironDk : (y == baseY + 12 ? rust : iron);
                    if (y % 4 == 2 && x % 6 == 0) c = ironLt; // dinh tan thep
                    px[y * w + x] = c;
                }

            DrawEnemyTower(px, w, h, 24, baseY - 2, 10, 22, iron, ironLt, ironDk, rust, rustLt);
            DrawEnemyTower(px, w, h, w - 25, baseY - 2, 10, 22, iron, ironLt, ironDk, rust, rustLt);

            int gx = w / 2;
            for (int y = 0; y <= 13; y++)
            {
                int half = y <= 8 ? 11 : 11 - (y - 8) * 2;
                if (half < 0) break;
                for (int dx = -half - 2; dx <= half + 2; dx++)
                {
                    int ad = Mathf.Abs(dx);
                    Color c = ad > half ? rustLt : (ad % 3 == 0 ? ironLt : Hex(0x221E22));
                    PutPx(px, w, h, gx + dx, baseY + y, c);
                }
            }
        }

        // =====================================================================
        // CHUONG 3: RUNG BANG TUYET PHUONG BAC (Frozen Pinewood & Glacier)
        // =====================================================================
        static Sprite LandscapeSnow(int w, int h, bool isSiege)
        {
            string key = "landscape_snow_" + (isSiege ? "s_" : "d_") + w + "x" + h;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            int riverBase = (int)(h * 0.5f);
            int enemyWallY = h - 38;
            var px = new Color32[w * h];
            var rng = new System.Random(isSiege ? 202632 : 202631);

            Color snowA = Hex(0xDCF0FC);
            Color snowB = Hex(0xC3E2F5);
            Color snowC = Hex(0xF5FBFF);
            Color roadA = Hex(0x9BBBD4);
            Color roadB = Hex(0x7EA1BE);
            Color roadLt = Hex(0xBBD7EC);

            // 1) Nen tuyet trang xanh mat mat
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = (Hash(x / 3, y / 3) % 4 == 0) ? snowB : snowA;
                    if (Hash(x, y) % 10 == 0) c = snowC;
                    px[y * w + x] = c;
                }

            // 2) Duong da xanh phu tuyet o giua
            int roadStart = isSiege ? 0 : WallH;
            int roadEnd = isSiege ? enemyWallY + 2 : h;
            for (int y = roadStart; y < roadEnd; y++)
            {
                float hw = PathHalf(Mathf.Max(WallH, y), h);
                for (int x = 0; x < w; x++)
                {
                    float d = Mathf.Abs(x + 0.5f - w * 0.5f);
                    if (d >= hw) continue;
                    Color c = Hash(x, y) % 7 == 0 ? roadLt : (Hash(x, y) % 9 == 0 ? roadB : roadA);
                    if (d > hw - 1.6f) c = Hex(0x6D8FA8);
                    px[y * w + x] = c;
                }
            }

            // 3) Song bang xanh ngoc co tang bang troi trang
            Color iceBank = Hex(0xF0FAFF);
            Color iceWater = Hex(0x38A3E0);
            Color iceDark = Hex(0x2176AE);
            Color iceFloe = Hex(0xCCF0FF);
            for (int x = 0; x < w; x++)
            {
                int half = 6 + Hash(x / 2, 4) % 2;
                for (int dy = -half; dy <= half; dy++)
                {
                    int y = riverBase + dy;
                    int ad = Mathf.Abs(dy);
                    Color c = ad == half ? iceBank
                        : (ad == half - 1 ? iceDark
                        : ((Hash(x / 4, y / 2) % 6 == 0) ? iceFloe : iceWater));
                    PutPx(px, w, h, x, y, c);
                }
            }

            // 4) Cum tinh the bang lap lanh + da phu tuyet
            int maxPropY = isSiege ? enemyWallY - 5 : h - 5;
            for (int i = 0; i < 18; i++)
            {
                int cx = rng.Next(4, w - 5);
                int cy = rng.Next(WallH + 3, maxPropY - 4);
                if (OnPath(cx, cy, w, h, 4f) || Mathf.Abs(cy - riverBase) < 9) continue;
                DrawIceCrystal(px, w, h, cx, cy);
            }

            // 5) Rung thong phu tuyet trang day dac
            var trees = new List<Vector3Int>();
            int tries = 0;
            while (trees.Count < 38 && tries++ < 1500)
            {
                int tx = rng.Next(4, w - 4);
                int ty = rng.Next(WallH + 7, maxPropY - 11);
                if (OnPath(tx, ty, w, h, 8f) || Mathf.Abs(ty - riverBase) < 12) continue;
                bool close = false;
                for (int k = 0; k < trees.Count; k++)
                    if (Mathf.Abs(trees[k].x - tx) < 8 && Mathf.Abs(trees[k].y - ty) < 8) close = true;
                if (close) continue;
                trees.Add(new Vector3Int(tx, ty, 0));
            }
            trees.Sort((a, b) => b.y.CompareTo(a.y));
            for (int i = 0; i < trees.Count; i++) DrawSnowPine(px, w, h, trees[i].x, trees[i].y);

            // 6) Cau da bang bac qua song bang
            DrawStoneBridge(px, w, h, riverBase, Hex(0xA6CCE6), Hex(0xD8F0FF), Hex(0x5E82A1));

            // 7) Thanh Bang Ta / Phao Dai Bang Dich
            if (isSiege)
            {
                DrawGlacierEnemyFortress(px, w, h, enemyWallY);
                DrawCampDeparture(px, w, h);
            }
            else
            {
                DrawFrostCastle(px, w, h);
            }

            Sprite s = Build(w, h, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        static void DrawSnowPine(Color32[] px, int w, int h, int cx, int baseY)
        {
            Color trunk = Hex(0x5A4032);
            Color pineDk = Hex(0x1E5257);
            Color pineMd = Hex(0x2E7378);
            Color snow = Hex(0xF2FAFF);
            Color snowShade = Hex(0xBEE3FA);

            for (int yy = 0; yy < 3; yy++)
            {
                PutPx(px, w, h, cx, baseY + yy, trunk);
                PutPx(px, w, h, cx + 1, baseY + yy, trunk);
            }
            for (int layer = 0; layer < 3; layer++)
            {
                int baseRow = baseY + 3 + layer * 3;
                for (int k = 0; k < 5; k++)
                {
                    int half = k - layer;
                    if (half < 0) continue;
                    int rowY = baseRow + 4 - k;
                    for (int dx = -half; dx <= half; dx++)
                    {
                        Color c = (k <= 2) ? (dx < 0 ? snow : snowShade) : (Mathf.Abs(dx) == half ? pineDk : pineMd);
                        PutPx(px, w, h, cx + dx, rowY, c);
                    }
                }
            }
        }

        static void DrawIceCrystal(Color32[] px, int w, int h, int cx, int cy)
        {
            Color dk = Hex(0x2B95D6);
            Color md = Hex(0x66D1FF);
            Color lt = Color.white;
            PutPx(px, w, h, cx, cy, dk);
            PutPx(px, w, h, cx + 1, cy, dk);
            PutPx(px, w, h, cx + 2, cy, dk);
            PutPx(px, w, h, cx, cy + 1, md);
            PutPx(px, w, h, cx + 1, cy + 1, lt);
            PutPx(px, w, h, cx + 2, cy + 1, md);
            PutPx(px, w, h, cx + 1, cy + 2, lt);
            PutPx(px, w, h, cx + 1, cy + 3, md);
            PutPx(px, w, h, cx + 2, cy + 2, dk);
        }

        static void DrawStoneBridge(Color32[] px, int w, int h, int riverBase, Color body, Color light, Color dark)
        {
            int center = w / 2;
            int y0 = riverBase - 9;
            int y1 = riverBase + 9;
            for (int y = y0; y <= y1; y++)
            {
                int half = Mathf.RoundToInt(PathHalf(y, h)) + 3;
                int x0 = center - half;
                int x1 = center + half;
                for (int x = x0; x <= x1; x++)
                {
                    Color c;
                    if (x == x0 || x == x1) c = ((y - y0) % 4 == 0) ? light : dark;
                    else if (x == x0 + 1 || x == x1 - 1) c = light;
                    else if (y % 3 == 0) c = dark;
                    else c = (Hash(x, y) % 5 == 0) ? light : body;
                    PutPx(px, w, h, x, y, c);
                }
            }
        }

        /// <summary>Thanh Bang Xanh Ngoc Chuong 3 (Thu): tuong da bang phu tuyet + den long vang am.</summary>
        static void DrawFrostCastle(Color32[] px, int w, int h)
        {
            Color stone = Hex(0x9BC2DF);
            Color stoneLt = Hex(0xC9E6FA);
            Color stoneDk = Hex(0x5B7F9E);
            Color snow = Hex(0xF5FBFF);
            Color lamp = Hex(0xFFD43B);

            for (int y = 0; y < WallH - 3; y++)
                for (int x = 0; x < w; x++)
                {
                    bool line = (y % 4 == 0) || ((x + ((y / 4) % 2) * 3) % 6 == 0);
                    px[y * w + x] = line ? stoneDk : (Hash(x, y) % 6 == 0 ? stoneLt : stone);
                }
            for (int y = WallH - 3; y < WallH; y++)
                for (int x = 0; x < w; x++)
                {
                    if ((x / 4) % 2 != 0) continue;
                    px[y * w + x] = y == WallH - 1 ? snow : stoneLt;
                }

            int[] xs = { 17, w - 18 };
            for (int t = 0; t < xs.Length; t++)
            {
                int cx = xs[t];
                for (int y = 0; y < 26; y++)
                    for (int dx = -10; dx <= 10; dx++)
                    {
                        Color c = dx < -5 ? stoneLt : (dx > 5 ? stoneDk : stone);
                        if (Mathf.Abs(dx) == 10 || y % 4 == 0) c = stoneDk;
                        PutPx(px, w, h, cx + dx, y, c);
                    }
                // cua so den vang am ap trong tuyet
                for (int yy = 12; yy <= 16; yy++)
                    for (int dx = -2; dx <= 2; dx++)
                        PutPx(px, w, h, cx + dx, yy, lamp);
                // mai chop nhon phu tuyet trang
                for (int dy = 0; dy <= 11; dy++)
                {
                    int hw = Mathf.RoundToInt(Mathf.Lerp(12f, 0f, dy / 11f));
                    for (int dx = -hw; dx <= hw; dx++)
                        PutPx(px, w, h, cx + dx, 26 + dy, dy > 5 ? snow : (dx < 0 ? Hex(0x4DABF7) : Hex(0x228BE6)));
                }
            }

            int gx = w / 2;
            for (int y = 0; y <= 14; y++)
            {
                int half = y <= 9 ? 10 : 10 - (y - 9) * 2;
                if (half < 0) break;
                for (int dx = -half - 2; dx <= half + 2; dx++)
                {
                    int ad = Mathf.Abs(dx);
                    Color c = ad > half + 1 ? stoneDk : (ad > half ? snow : (y == 5 || y == 10 ? stoneLt : Hex(0x2A3C52)));
                    PutPx(px, w, h, gx + dx, y, c);
                }
            }
        }

        static void DrawGlacierEnemyFortress(Color32[] px, int w, int h, int baseY)
        {
            Color ice = Hex(0x3B6998);
            Color iceLt = Hex(0x66A3D2);
            Color iceDk = Hex(0x203E5F);
            Color crystal = Hex(0x9775FA);
            Color crystalLt = Hex(0xD0BFFF);

            for (int y = baseY; y < h; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = ((y % 4 == 0) || ((x + (y / 4) * 3) % 6 == 0)) ? iceDk : ice;

            for (int y = baseY; y < baseY + 15; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = y == baseY ? iceDk : (y == baseY + 14 ? crystalLt : (Hash(x, y) % 5 == 0 ? iceLt : ice));

            // gai bang nhon tren dinh tuong
            for (int x = 2; x < w - 2; x += 7)
            {
                PutPx(px, w, h, x, baseY + 15, iceLt);
                PutPx(px, w, h, x + 1, baseY + 15, crystalLt);
                PutPx(px, w, h, x + 2, baseY + 15, iceLt);
                PutPx(px, w, h, x + 1, baseY + 16, Color.white);
                PutPx(px, w, h, x + 1, baseY + 17, crystalLt);
            }

            DrawEnemyTower(px, w, h, 24, baseY - 2, 10, 22, ice, iceLt, iceDk, crystal, crystalLt);
            DrawEnemyTower(px, w, h, w - 25, baseY - 2, 10, 22, ice, iceLt, iceDk, crystal, crystalLt);

            int gx = w / 2;
            for (int y = 0; y <= 13; y++)
            {
                int half = y <= 8 ? 11 : 11 - (y - 8) * 2;
                if (half < 0) break;
                for (int dx = -half - 2; dx <= half + 2; dx++)
                {
                    int ad = Mathf.Abs(dx);
                    Color c = ad > half ? crystalLt : (ad % 3 == 0 ? iceLt : Hex(0x162438));
                    PutPx(px, w, h, gx + dx, baseY + y, c);
                }
            }
        }

        // =====================================================================
        // CHUONG 4 (HOI KET): VUNG NHAM THACH & HAC VUONG DO (Volcanic Capital)
        // =====================================================================
        static Sprite LandscapeVolcanic(int w, int h, bool isSiege)
        {
            string key = "landscape_volcanic_" + (isSiege ? "s_" : "d_") + w + "x" + h;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            int riverBase = (int)(h * 0.5f);
            int enemyWallY = h - 38;
            var px = new Color32[w * h];
            var rng = new System.Random(isSiege ? 202642 : 202641);

            Color ashA = Hex(0x785D6E);
            Color ashB = Hex(0x634B5B);
            Color ashC = Hex(0x947486);
            Color roadA = Hex(0x524254);
            Color roadB = Hex(0x3D2F40);
            Color roadGold = Hex(0xD99B38);

            // 1) Nen da nui lua am sang (khong den thui de nhin ro linh va quai)
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = (Hash(x / 3, y / 3) % 4 == 0) ? ashB : ashA;
                    if (Hash(x, y) % 13 == 0) c = ashC;
                    px[y * w + x] = c;
                }

            // 2) Duong lat da hac dien vien dong/vang
            int roadStart = isSiege ? 0 : WallH;
            int roadEnd = isSiege ? enemyWallY + 2 : h;
            for (int y = roadStart; y < roadEnd; y++)
            {
                float hw = PathHalf(Mathf.Max(WallH, y), h);
                for (int x = 0; x < w; x++)
                {
                    float d = Mathf.Abs(x + 0.5f - w * 0.5f);
                    if (d >= hw) continue;
                    bool seam = (y % 4 == 0) || ((x + ((y / 4) % 2) * 3) % 6 == 0);
                    Color c = seam ? roadB : roadA;
                    if (d > hw - 1.5f) c = roadGold;
                    px[y * w + x] = c;
                }
            }

            // 3) Dong dung nham cam-vang ruc chay ngang chien truong
            Color crust = Hex(0x3B2B38);
            Color lava = Hex(0xFF6B2B);
            Color lavaHot = Hex(0xFFD43B);
            Color lavaDk = Hex(0xC92A2A);
            for (int x = 0; x < w; x++)
            {
                int half = 6 + Hash(x / 2, 7) % 2;
                for (int dy = -half; dy <= half; dy++)
                {
                    int y = riverBase + dy;
                    int ad = Mathf.Abs(dy);
                    Color c = ad == half ? crust
                        : (ad == half - 1 ? lavaDk
                        : (Hash(x / 3 + y * 2, y) % 5 == 0 ? lavaHot : lava));
                    PutPx(px, w, h, x, y, c);
                }
            }

            // 4) Tinh the magma ruc sang + cot da nui lua + tan lua
            int maxPropY = isSiege ? enemyWallY - 5 : h - 5;
            for (int i = 0; i < 60; i++)
            {
                int ex = rng.Next(2, w - 2);
                int ey = rng.Next(WallH + 2, maxPropY);
                if (OnPath(ex, ey, w, h, 3f) || Mathf.Abs(ey - riverBase) < 9) continue;
                PutPx(px, w, h, ex, ey, rng.Next(2) == 0 ? Hex(0xFF922B) : Hex(0xFFD43B));
            }
            for (int i = 0; i < 22; i++)
            {
                int cx = rng.Next(5, w - 6);
                int cy = rng.Next(WallH + 5, maxPropY - 7);
                if (OnPath(cx, cy, w, h, 6f) || Mathf.Abs(cy - riverBase) < 11) continue;
                DrawMagmaSpire(px, w, h, cx, cy);
            }

            // 5) Cau da hac dien vien vang bac qua song dung nham
            DrawStoneBridge(px, w, h, riverBase, Hex(0x4E3F54), Hex(0xE8B243), Hex(0x2B2130));

            // 6) Thanh Hac Dien (Thu) / Hoang Thanh Dich 3 Thap (Cong - Tran Chung Ket!)
            if (isSiege)
            {
                DrawObsidianCapital(px, w, h, enemyWallY);
                DrawCampDeparture(px, w, h);
            }
            else
            {
                DrawObsidianBastion(px, w, h);
            }

            Sprite s = Build(w, h, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        static void DrawMagmaSpire(Color32[] px, int w, int h, int cx, int baseY)
        {
            Color rockDk = Hex(0x362838);
            Color rock = Hex(0x523E54);
            Color lava = Hex(0xFF6B2B);
            Color hot = Hex(0xFFD43B);
            for (int yy = 0; yy < 7; yy++)
            {
                int hw = yy < 2 ? 3 : (yy < 5 ? 2 : 1);
                for (int dx = -hw; dx <= hw; dx++)
                    PutPx(px, w, h, cx + dx, baseY + yy, dx == 0 && yy > 1 ? (yy > 4 ? hot : lava) : (dx < 0 ? rock : rockDk));
            }
            PutPx(px, w, h, cx, baseY + 7, hot);
        }

        /// <summary>Thanh Hac Dien Vien Vang Chuong 4 (Thu).</summary>
        static void DrawObsidianBastion(Color32[] px, int w, int h)
        {
            Color obs = Hex(0x46394F);
            Color obsLt = Hex(0x685675);
            Color obsDk = Hex(0x2A2130);
            Color gold = Hex(0xFFD43B);
            Color fire = Hex(0xFF6B2B);

            for (int y = 0; y < WallH - 3; y++)
                for (int x = 0; x < w; x++)
                {
                    bool line = (y % 4 == 0) || ((x + ((y / 4) % 2) * 3) % 6 == 0);
                    Color c = line ? obsDk : (Hash(x, y) % 7 == 0 ? obsLt : obs);
                    if (y == WallH - 4) c = gold;
                    px[y * w + x] = c;
                }
            for (int y = WallH - 3; y < WallH; y++)
                for (int x = 0; x < w; x++)
                {
                    if ((x / 4) % 2 != 0) continue;
                    px[y * w + x] = y == WallH - 1 ? gold : obs;
                }

            int[] xs = { 17, w - 18 };
            for (int t = 0; t < xs.Length; t++)
            {
                int cx = xs[t];
                for (int y = 0; y < 30; y++)
                    for (int dx = -11; dx <= 11; dx++)
                    {
                        Color c = dx < -5 ? obsLt : (dx > 5 ? obsDk : obs);
                        if (Mathf.Abs(dx) == 11 || y % 5 == 0) c = obsDk;
                        if (y == 24 || y == 29) c = gold;
                        PutPx(px, w, h, cx + dx, y, c);
                    }
                // ngon lua hoang kim tren dinh thap
                for (int dx = -4; dx <= 4; dx++) PutPx(px, w, h, cx + dx, 30, fire);
                for (int dx = -3; dx <= 3; dx++) PutPx(px, w, h, cx + dx, 31, gold);
                for (int dx = -1; dx <= 1; dx++) PutPx(px, w, h, cx + dx, 32, Color.white);
            }

            int gx = w / 2;
            for (int y = 0; y <= 14; y++)
            {
                int half = y <= 9 ? 10 : 10 - (y - 9) * 2;
                if (half < 0) break;
                for (int dx = -half - 2; dx <= half + 2; dx++)
                {
                    int ad = Mathf.Abs(dx);
                    Color c = ad > half + 1 ? obsDk : (ad > half ? gold : (y == 5 || y == 9 ? fire : Hex(0x211826)));
                    PutPx(px, w, h, gx + dx, y, c);
                }
            }
        }

        /// <summary>Hoang Thanh Dich 3 Thap (Tran Chung Ket Pha Dao Chuong 4!).</summary>
        static void DrawObsidianCapital(Color32[] px, int w, int h, int baseY)
        {
            Color obs = Hex(0x3E3147);
            Color obsLt = Hex(0x604E6E);
            Color obsDk = Hex(0x231A29);
            Color crimson = Hex(0xE03131);
            Color gold = Hex(0xFFD43B);

            for (int y = baseY; y < h; y++)
                for (int x = 0; x < w; x++)
                    px[y * w + x] = ((y % 4 == 0) || ((x + (y / 4) * 3) % 6 == 0)) ? obsDk : obs;

            for (int y = baseY; y < baseY + 16; y++)
                for (int x = 0; x < w; x++)
                {
                    Color c = y == baseY ? obsDk : (y == baseY + 14 ? gold : (y == baseY + 15 ? crimson : obs));
                    px[y * w + x] = c;
                }

            // 2 thap chop do 2 ben + Dai Thap Vuong Mien Vang chinh giua!
            DrawEnemyTower(px, w, h, 20, baseY - 2, 10, 22, obs, obsLt, obsDk, crimson, Hex(0xFF8787));
            DrawEnemyTower(px, w, h, w - 21, baseY - 2, 10, 22, obs, obsLt, obsDk, crimson, Hex(0xFF8787));
            DrawEnemyTower(px, w, h, w / 2, baseY + 6, 12, 18, obs, obsLt, obsDk, gold, Hex(0xFFF3BF));

            // Cong nang luong do-vang ruc sang cua Hoang Thanh
            int gx = w / 2;
            for (int y = 0; y <= 14; y++)
            {
                int half = y <= 9 ? 12 : 12 - (y - 9) * 2;
                if (half < 0) break;
                for (int dx = -half - 2; dx <= half + 2; dx++)
                {
                    int ad = Mathf.Abs(dx);
                    Color c;
                    if (ad > half + 1) c = obsDk;
                    else if (ad > half) c = gold;
                    else if (ad < 4 && y > 2 && y < 11) c = gold;
                    else c = crimson;
                    PutPx(px, w, h, gx + dx, baseY + y, c);
                }
            }
        }

        // =====================================================================
        // Helper ve
        // =====================================================================
        static Sprite FromMap(string key, string[] rows, Dictionary<char, Color> palette)
        {
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            int h = rows.Length;
            int w = rows[0].Length;
            var px = new Color32[w * h];
            for (int r = 0; r < h; r++)
                for (int c = 0; c < w; c++)
                {
                    Color col;
                    if (palette.TryGetValue(rows[r][c], out col)) px[(h - 1 - r) * w + c] = col;
                }
            Sprite s = Build(w, h, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        static Sprite Build(int w, int h, Color32[] px, Vector4 border)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), Ppu, 0, SpriteMeshType.FullRect, border);
        }

        /// <summary>To mau mask: vien toi, mep sang tren-trai, mep toi duoi-phai.</summary>
        static Color32[] Shade(int w, int h, bool[] mask, Color fill, int d)
        {
            var px = new Color32[w * h];
            Color ink = new Color(0.1f, 0.05f, 0.2f, 1f);
            Color outline = Color.Lerp(fill, ink, 0.7f);
            Color light = Color.Lerp(fill, Color.white, 0.5f);
            Color dark = Color.Lerp(fill, ink, 0.32f);

            bool M(int x, int y)
            {
                return x >= 0 && y >= 0 && x < w && y < h && mask[y * w + x];
            }

            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    if (!M(x, y)) continue;
                    Color c;
                    if (!M(x - 1, y) || !M(x + 1, y) || !M(x, y - 1) || !M(x, y + 1)) c = outline;
                    else if (!M(x - d, y) || !M(x, y + d)) c = light;
                    else if (!M(x + d, y) || !M(x, y - d)) c = dark;
                    else c = fill;
                    px[y * w + x] = c;
                }
            return px;
        }

        static void PutPx(Color32[] px, int w, int h, int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= w || y >= h) return;
            px[y * w + x] = c;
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

        static bool RoundRect(float x, float y, float hw, float hh, float r)
        {
            float dx = Mathf.Abs(x) - (hw - r);
            float dy = Mathf.Abs(y) - (hh - r);
            if (dx <= 0f || dy <= 0f) return Mathf.Abs(x) <= hw && Mathf.Abs(y) <= hh;
            return dx * dx + dy * dy <= r * r;
        }

        static bool InCircle(float x, float y, float cx, float cy, float r)
        {
            float dx = x - cx;
            float dy = y - cy;
            return dx * dx + dy * dy <= r * r;
        }

        static Vector2[] RegularPolygon(int n, float r, float rotDeg)
        {
            var p = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float ang = (rotDeg + 360f * i / n) * Mathf.Deg2Rad;
                p[i] = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;
            }
            return p;
        }

        static Vector2[] Star(int points, float outer, float inner, float rotDeg)
        {
            int n = points * 2;
            var p = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float r = (i % 2 == 0) ? outer : inner;
                float ang = (rotDeg + 360f * i / n) * Mathf.Deg2Rad;
                p[i] = new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * r;
            }
            return p;
        }

        /// <summary>
        /// Chien truong NGANG HD Pixel-Art (320x180) phong cach Kingdom Rush & Empire Warriors TD:
        /// - Tang vach da/dat cao o mep tren & duoi tao chieu sau dia hinh (Elevated Cliffs)
        /// - Duong dat vang am uon luon hinh chu S co BO CO LOM CHOM (Scalloped Grass Edge) + vien muc dam!
        /// - Tan cay phong tron nhieu lop co bong do tron duoi goc + vong da co + hang rao go + cau go 3/4!
        /// - Thanh Ta do so o mep PHAI & Thanh Dich (Siege) o mep TRAI.
        /// </summary>
        public static Sprite HorizontalBattlefield(int w, int h, int chapterIndex, bool siege)
        {
            int ch = ((chapterIndex % 4) + 4) % 4;
            string key = "kr_hbf_" + w + "x" + h + "_c" + ch + (siege ? "_s" : "_d");
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            var px = new Color32[w * h];
            var rng = new System.Random(20261216 + ch * 113 + (siege ? 41 : 0));

            Color gTop, gMid, gDark, gRim, cliffLt, cliffDk, roadMid, roadLt, roadEdge, water, waterLt, waterDk, ink;
            ink = Hex(0x231B26);
            if (ch == 1) // Desert Highlands
            {
                gTop = Hex(0xE8C87A); gMid = Hex(0xD4AC5A); gDark = Hex(0xB58B3C); gRim = Hex(0xF5DC9B);
                cliffLt = Hex(0xA67438); cliffDk = Hex(0x6E481F);
                roadMid = Hex(0xF2DC9F); roadLt = Hex(0xFAF0C8); roadEdge = Hex(0xBD934D);
                water = Hex(0x2A9D8F); waterLt = Hex(0x76E5D0); waterDk = Hex(0x1B6B63);
            }
            else if (ch == 2) // Frostpeak Valley
            {
                gTop = Hex(0xE4F2FC); gMid = Hex(0xC6DFF0); gDark = Hex(0x9BBBD4); gRim = Color.white;
                cliffLt = Hex(0x7C93A8); cliffDk = Hex(0x4B5F73);
                roadMid = Hex(0xB3C2CF); roadLt = Hex(0xD0DCE6); roadEdge = Hex(0x74889B);
                water = Hex(0x228BE6); waterLt = Hex(0xA5D8FF); waterDk = Hex(0x185A99);
            }
            else if (ch == 3) // Volcanic Caldera
            {
                gTop = Hex(0x5E4C54); gMid = Hex(0x4A3A42); gDark = Hex(0x34272E); gRim = Hex(0x78626A);
                cliffLt = Hex(0x3B2B30); cliffDk = Hex(0x1F151A);
                roadMid = Hex(0x826A62); roadLt = Hex(0x9E847A); roadEdge = Hex(0x4A3834);
                water = Hex(0xFF4D00); waterLt = Hex(0xFFE066); waterDk = Hex(0xA82000);
            }
            else // Greenland Kingdom Rush (xanh la sau, duong dat vang tuoi, vach da nau am!)
            {
                gTop = Hex(0x6BB53F); gMid = Hex(0x4E9632); gDark = Hex(0x367324); gRim = Hex(0x89CC52);
                cliffLt = Hex(0x8F673E); cliffDk = Hex(0x593C21);
                roadMid = Hex(0xE8C868); roadLt = Hex(0xF6DF8F); roadEdge = Hex(0xB89242);
                water = Hex(0x2C8AD6); waterLt = Hex(0x7CC8FA); waterDk = Hex(0x1B5B99);
            }

            float RoadCenterY(int x)
            {
                float u = x / (float)Mathf.Max(1, w);
                return (0.50f + 0.17f * Mathf.Sin((u - 0.08f) * Mathf.PI * 1.95f)) * h;
            }

            void BlendPx(int x, int y, Color c)
            {
                if (x < 0 || y < 0 || x >= w || y >= h) return;
                int idx = y * w + x;
                Color dst = px[idx];
                px[idx] = Color.Lerp(dst, c, c.a);
            }

            void DrawBulbTree(int cx, int baseY, int rad, Color cDk, Color cMid, Color cLt, Color cHi)
            {
                // Bong do tron mem duoi goc cay (dau an KR/EW!)
                for (int dy = -rad / 2; dy <= rad / 2; dy++)
                    for (int dx = -rad; dx <= rad; dx++)
                    {
                        float e = (dx * dx) / (float)(rad * rad) + (dy * dy) / (float)Mathf.Max(1, (rad * rad) / 4);
                        if (e <= 1f) BlendPx(cx + dx + 2, baseY + dy, new Color(0.05f, 0.10f, 0.06f, 0.38f));
                    }
                // Than cay xoan nhe co vien toi
                Color trMid = Hex(0x7D4F2A), trDk = Hex(0x4A2C15);
                for (int dy = 0; dy <= rad / 2 + 2; dy++)
                {
                    PutPx(px, w, h, cx - 2, baseY + dy, ink);
                    PutPx(px, w, h, cx - 1, baseY + dy, trMid);
                    PutPx(px, w, h, cx, baseY + dy, trMid);
                    PutPx(px, w, h, cx + 1, baseY + dy, trDk);
                    PutPx(px, w, h, cx + 2, baseY + dy, ink);
                }
                // Tan cay phinh tron 3 cum (bulbous crown) + vien muc toi!
                int cy = baseY + rad + 2;
                int[] ox = { 0, -rad * 5 / 9, rad * 5 / 9, 0 };
                int[] oy = { 0, -2, -2, rad / 3 };
                float[] rr = { rad * 0.85f, rad * 0.65f, rad * 0.62f, rad * 0.68f };
                // Ve vien muc truoc
                for (int k = 0; k < 4; k++)
                {
                    float r2 = (rr[k] + 1.2f) * (rr[k] + 1.2f);
                    int ir = Mathf.CeilToInt(rr[k] + 2);
                    for (int dy = -ir; dy <= ir; dy++)
                        for (int dx = -ir; dx <= ir; dx++)
                            if (dx * dx + dy * dy <= r2) PutPx(px, w, h, cx + ox[k] + dx, cy + oy[k] + dy, ink);
                }
                // Ve tan la 4 bac sang-toi
                for (int k = 0; k < 4; k++)
                {
                    float r2 = rr[k] * rr[k];
                    int ir = Mathf.CeilToInt(rr[k]);
                    for (int dy = -ir; dy <= ir; dy++)
                        for (int dx = -ir; dx <= ir; dx++)
                        {
                            float d2 = dx * dx + dy * dy;
                            if (d2 > r2) continue;
                            float ny = (dy + oy[k]) / (float)Mathf.Max(1, rad);
                            float nx = (dx + ox[k]) / (float)Mathf.Max(1, rad);
                            float lit = ny * 0.65f - nx * 0.40f;
                            Color c = lit > 0.35f ? cHi : (lit > 0.05f ? cLt : (lit > -0.30f ? cMid : cDk));
                            PutPx(px, w, h, cx + ox[k] + dx, cy + oy[k] + dy, c);
                        }
                }
            }

            // 1) Nen co giau texture (vung co sang/toi huu co nhu KR)
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float patch = Mathf.Sin(x * 0.045f) * Mathf.Cos(y * 0.06f) + Mathf.Sin((x + y) * 0.025f) * 0.5f;
                    Color c = patch > 0.35f ? gTop : (patch < -0.35f ? gDark : gMid);
                    if (Hash(x / 2, y / 2) % 15 == 0) c = Color.Lerp(c, gRim, 0.4f);
                    px[y * w + x] = c;
                }
            }

            // 2) Tang vach da/dat cao (Elevated Cliffs) o mep tren & mep duoi ban do
            for (int x = 0; x < w; x++)
            {
                int topEdge = h - 14 - Mathf.RoundToInt(Mathf.Sin(x * 0.06f) * 4f + Mathf.Cos(x * 0.13f) * 2f);
                for (int y = topEdge; y < h; y++)
                {
                    if (y == topEdge) px[y * w + x] = ink;
                    else if (y < topEdge + 6) px[y * w + x] = ((x + y) % 5 == 0) ? cliffDk : cliffLt;
                    else if (y == topEdge + 6) px[y * w + x] = ink;
                    else px[y * w + x] = (y == topEdge + 7 || y == topEdge + 8) ? gRim : gTop;
                }
            }

            // 3) Song / dong dung nham uon luon cat giua ban do
            int riverXBase = (int)(w * 0.48f);
            for (int y = 0; y < h; y++)
            {
                int rx = riverXBase + Mathf.RoundToInt(Mathf.Sin(y * 0.065f) * 8f);
                int half = 9 + (Hash(y / 4, 3) % 2);
                for (int dx = -half - 2; dx <= half + 2; dx++)
                {
                    int ad = Mathf.Abs(dx);
                    Color wc;
                    if (ad == half + 2) wc = ink;
                    else if (ad >= half) wc = cliffLt;
                    else if (ad == half - 1) wc = waterDk;
                    else wc = (Hash((rx + dx) / 2, y / 3) % 7 == 0) ? waterLt : water;
                    PutPx(px, w, h, rx + dx, y, wc);
                }
            }

            // 4) Duong dat vang am uon luon chu S voi BO CO LOM CHOM (Scalloped Grass Edge + Dark Outline!)
            float roadHalf = h * 0.145f;
            for (int x = 0; x < w; x++)
            {
                float cy = RoadCenterY(x);
                // Rung bo co lom chom theo sin/cos -> y het bo co Kingdom Rush!
                float scallopTop = Mathf.Abs(Mathf.Sin(x * 0.17f)) * 3.8f;
                float scallopBot = Mathf.Abs(Mathf.Cos(x * 0.15f + 1.2f)) * 3.8f;
                for (int y = 0; y < h; y++)
                {
                    float dy = y - cy;
                    float limit = dy >= 0f ? (roadHalf - scallopTop) : (roadHalf - scallopBot);
                    float ad = Mathf.Abs(dy);
                    if (ad > limit + 3.2f) continue;

                    Color c;
                    if (ad > limit + 1.6f) c = gDark; // bong co sat bo duong
                    else if (ad > limit) c = ink;     // vien muc sac net ngan co & duong!
                    else if (ad > limit - 3.2f) c = roadEdge;
                    else
                    {
                        int hh = Hash(x / 2, y / 2);
                        c = roadMid;
                        if (ad < limit * 0.45f && hh % 5 == 0) c = roadLt;
                        else if (hh % 13 == 0) c = Color.Lerp(roadMid, roadEdge, 0.35f);
                    }
                    px[y * w + x] = c;
                }
            }

            // 5) Cau go 3/4 to dep bac qua song dung cho duong chu S di qua!
            int bridgeY = Mathf.RoundToInt(RoadCenterY(riverXBase));
            int brHalfY = Mathf.RoundToInt(roadHalf) + 2;
            Color plank = Hex(0xBA793E), plankLt = Hex(0xE0A460), plankDk = Hex(0x6B3D18);
            for (int x = riverXBase - 14; x <= riverXBase + 14; x++)
            {
                // Bong cau duoi mat nuoc
                for (int sdy = 1; sdy <= 4; sdy++) BlendPx(x, bridgeY - brHalfY - sdy, new Color(0f, 0f, 0f, 0.32f));
                for (int dy = -brHalfY; dy <= brHalfY; dy++)
                {
                    int y = bridgeY + dy;
                    Color bc;
                    if (Mathf.Abs(dy) == brHalfY) bc = ink;
                    else if (Mathf.Abs(dy) == brHalfY - 1 || Mathf.Abs(dy) == brHalfY - 2)
                        bc = ((x % 6 == 0) ? plankLt : plankDk);
                    else
                        bc = (x % 4 == 0) ? plankDk : (((x + dy) % 5 == 0) ? plankLt : plank);
                    PutPx(px, w, h, x, y, bc);
                }
            }

            // 6) Vong da co tich (nhu vong da trong Anh 2!) + da + hoa
            int ringX = (int)(w * 0.72f);
            int ringY = (int)(h * 0.74f);
            for (int a = 0; a < 8; a++)
            {
                if (a == 2 || a == 5) continue;
                float ang = a * Mathf.PI * 2f / 8f;
                int sx = ringX + Mathf.RoundToInt(Mathf.Cos(ang) * 14f);
                int sy = ringY + Mathf.RoundToInt(Mathf.Sin(ang) * 7f);
                for (int dy = -2; dy <= 2; dy++)
                    for (int dx = -3; dx <= 3; dx++)
                        PutPx(px, w, h, sx + dx, sy + dy, (Mathf.Abs(dx) == 3 || Mathf.Abs(dy) == 2) ? ink : (dy > 0 ? Hex(0xE0DCD2) : Hex(0x9E988E)));
            }

            // Hoa & bui nho
            Color[] flowers = { Color.white, Hex(0xFFD43B), Hex(0xFF8FAB), Hex(0x74C0FC) };
            for (int i = 0; i < 110; i++)
            {
                int fx = rng.Next(24, w - 28);
                int fy = rng.Next(8, h - 22);
                if (Mathf.Abs(fy - RoadCenterY(fx)) < roadHalf + 6 || Mathf.Abs(fx - riverXBase) < 18) continue;
                Color fc = ch == 3 ? Hex(0xFF6B2B) : flowers[rng.Next(flowers.Length)];
                PutPx(px, w, h, fx, fy, fc);
                PutPx(px, w, h, fx + 1, fy, fc);
            }

            // 7) Cay tan tron nhieu lop (Chunky Bulbous Canopy Trees - xep tu tren xuong duoi!)
            var trees = new List<Vector3Int>();
            int tries = 0;
            while (trees.Count < 42 && tries++ < 1800)
            {
                int tx = rng.Next(24, w - 28);
                int ty = rng.Next(10, h - 24);
                if (Mathf.Abs(ty - RoadCenterY(tx)) < roadHalf + 13) continue;
                if (Mathf.Abs(tx - riverXBase) < 22) continue;
                if (Mathf.Abs(tx - ringX) < 22 && Mathf.Abs(ty - ringY) < 16) continue;
                bool close = false;
                for (int k = 0; k < trees.Count; k++)
                    if (Mathf.Abs(trees[k].x - tx) < 15 && Mathf.Abs(trees[k].y - ty) < 13) close = true;
                if (close) continue;
                trees.Add(new Vector3Int(tx, ty, rng.Next(7, 11)));
            }
            trees.Sort((a, b) => b.y.CompareTo(a.y));
            for (int i = 0; i < trees.Count; i++)
            {
                int tx = trees[i].x, ty = trees[i].y, rad = trees[i].z;
                if (ch == 1) // Desert palm/olive
                    DrawBulbTree(tx, ty, rad - 1, Hex(0x2B6B2F), Hex(0x479440), Hex(0x74BD57), Hex(0xA7DC74));
                else if (ch == 2) // Snow pine/canopy
                    DrawBulbTree(tx, ty, rad, Hex(0x2D5F7A), Hex(0x4C88A8), Hex(0x99D1ED), Color.white);
                else if (ch == 3) // Volcanic charred tree
                    DrawBulbTree(tx, ty, rad, Hex(0x241920), Hex(0x472E36), Hex(0x9E3A24), Hex(0xFF7B29));
                else // Kingdom Rush rich forest green & autumn gold!
                {
                    if (i % 6 == 0) DrawBulbTree(tx, ty, rad, Hex(0x8C3D12), Hex(0xC96818), Hex(0xF09B24), Hex(0xFFD452));
                    else DrawBulbTree(tx, ty, rad, Hex(0x1E5424), Hex(0x2E7D32), Hex(0x52AB41), Hex(0x85D457));
                }
            }

            // 8) Tuong thanh ta do so o mep PHAI (x >= w - 20) voi 2 thap goc & cong thanh!
            int gateY = Mathf.RoundToInt(RoadCenterY(w - 1));
            Color wall = siege ? Hex(0xB3763F) : Hex(0xE0D9CE);
            Color wallLt = siege ? Hex(0xD99E62) : Hex(0xF5F1EB);
            Color wallDk = siege ? Hex(0x693E1B) : Hex(0x8E877D);
            Color bannerCol = Hex(0x2B6CB0);
            for (int y = 0; y < h; y++)
            {
                bool inGate = Mathf.Abs(y - gateY) < 14;
                for (int x = w - 20; x < w; x++)
                {
                    Color wc;
                    if (inGate)
                        wc = (x == w - 20 || Mathf.Abs(y - gateY) >= 12) ? wallDk : Hex(0x2D201A);
                    else
                    {
                        if (x == w - 20) wc = ink;
                        else if (x == w - 19 || x == w - 18) wc = ((y % 10 < 5) ? wallLt : wall);
                        else wc = ((x + y) % 6 == 0) ? wallDk : wall;
                    }
                    px[y * w + x] = wc;
                }
                if (!inGate) BlendPx(w - 21, y, new Color(0f, 0f, 0f, 0.35f));
                if (!inGate) BlendPx(w - 22, y, new Color(0f, 0f, 0f, 0.20f));
            }
            // 2 la co xanh 2 ben cong thanh
            for (int dy = -3; dy <= 3; dy++)
                for (int dx = 0; dx < 4; dx++)
                {
                    PutPx(px, w, h, w - 17 + dx, gateY + 18 + dy, dx == 0 ? Hex(0xFFD43B) : bannerCol);
                    PutPx(px, w, h, w - 17 + dx, gateY - 18 + dy, dx == 0 ? Hex(0xFFD43B) : bannerCol);
                }

            // 9) Neu pha Cong Thanh (Siege): ve Thanh Dich hac am o mep TRAI (x <= 20)!
            if (siege)
            {
                int eGateY = Mathf.RoundToInt(RoadCenterY(0));
                Color eWall = Hex(0x524554), eWallDk = Hex(0x29202B), eTrim = Hex(0xE03131);
                for (int y = 0; y < h; y++)
                {
                    bool inGate = Mathf.Abs(y - eGateY) < 14;
                    for (int x = 0; x < 20; x++)
                    {
                        Color wc;
                        if (inGate) wc = (x == 19 || Mathf.Abs(y - eGateY) >= 12) ? eTrim : Hex(0x160E18);
                        else wc = (x == 19) ? ink : (((x + y) % 6 == 0) ? eWallDk : eWall);
                        px[y * w + x] = wc;
                    }
                    if (!inGate) BlendPx(20, y, new Color(0f, 0f, 0f, 0.38f));
                    if (!inGate) BlendPx(21, y, new Color(0f, 0f, 0f, 0.22f));
                }
                for (int dy = -3; dy <= 3; dy++)
                    for (int dx = 0; dx < 4; dx++)
                    {
                        PutPx(px, w, h, 13 + dx, eGateY + 18 + dy, dx == 3 ? Hex(0xFF8787) : eTrim);
                        PutPx(px, w, h, 13 + dx, eGateY - 18 + dy, dx == 3 ? Hex(0xFF8787) : eTrim);
                    }
            }

            Sprite s = Build(w, h, px, Vector4.zero);
            Cache[key] = s;
            return s;
        }

        static bool InPoly(Vector2[] poly, float x, float y)
        {
            bool inside = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                Vector2 a = poly[i];
                Vector2 b = poly[j];
                if (((a.y > y) != (b.y > y)) && (x < (b.x - a.x) * (y - a.y) / (b.y - a.y) + a.x)) inside = !inside;
            }
            return inside;
        }
    }
}
