using System;
using System.Collections.Generic;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// Bo Sprite 9-Slice phong cach Bang Go & Giay Da Co Dien (Empire Warriors / Kingdom Rush):
    ///   - WoodFramePanel:   Khung go soi nau dam dinh tan dong 4 goc + nen giay da kem am
    ///   - ParchmentCard:    The giay da co vien nau dam (cho dong Upgrade, Hero Gear, Shop Item)
    ///   - DarkWoodInset:    Khung go tram khac chim (cho khung HeroCard, danh sach cuon, CurrencyBar)
    ///   - RibbonBanner:     Dai ruy-bang do tham vien vang co duoi en noi bat tren dinh Popup
    ///   - BevelButton:      Nut bam 3D noi vien muc dam (nhuom xanh la / vang / xanh duong / do / tim)
    ///   - CloseSealButton:  Nut dong hinh con dau sap do vien vang dong co dien
    /// </summary>
    public static class UIStyleArt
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

        static Sprite MakeSprite(string key, int w, int h, Color32[] px)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            Sprite s = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            Cache[key] = s;
            return s;
        }

        static float RoundRectSdf(float x, float y, float w, float h, float r)
        {
            float cx = w * 0.5f, cy = h * 0.5f;
            float dx = Mathf.Abs(x - cx) - (cx - r);
            float dy = Mathf.Abs(y - cy) - (cy - r);
            float ox = Mathf.Max(dx, 0f), oy = Mathf.Max(dy, 0f);
            return Mathf.Sqrt(ox * ox + oy * oy) + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
        }

        static void Put(Color32[] px, int w, int h, int x, int y, Color c)
        {
            if (x < 0 || y < 0 || x >= w || y >= h) return;
            px[y * w + x] = c;
        }

        static void DrawRivet(Color32[] px, int w, int h, int cx, int cy)
        {
            Color ink = Hex(0x2B1608), dk = Hex(0x8C5810), mid = Hex(0xE0A224), hi = Hex(0xFFF3B0);
            for (int dy = -2; dy <= 2; dy++)
                for (int dx = -2; dx <= 2; dx++)
                {
                    int d2 = dx * dx + dy * dy;
                    if (d2 > 5) continue;
                    Color c = d2 >= 4 ? ink : (dx <= 0 && dy >= 0 ? hi : (dy < 0 ? dk : mid));
                    Put(px, w, h, cx + dx, cy + dy, c);
                }
        }

        static Sprite MakeSmoothSprite(string key, int w, int h, Color32[] px)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.SetPixels32(px);
            tex.Apply(false, false);
            Sprite s = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
            Cache[key] = s;
            return s;
        }

        // 1. KHUNG POPUP NAU CA CAO PHANG BO TRON MEM (96x96, border 28,28,28,28 — chuan anh mau hien dai!)
        public static Sprite WoodFramePanel()
        {
            Sprite cached;
            if (Cache.TryGetValue("wood_frame", out cached)) return cached;

            const int W = 96, H = 96;
            var px = new Color32[W * H];
            // Khung/bang nen mau BE (kem) theo phong cach game mau, vien nau nhat
            Color topCol = Hex(0xF8EFD2);   // nen kem sang
            Color botCol = Hex(0xEDE0BA);
            Color edgeCol = Hex(0xA8935A);

            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    float d = RoundRectSdf(x + 0.5f, y + 0.5f, W - 2f, H - 2f, 20f);
                    float a = Mathf.Clamp01(0.5f - d);
                    if (a <= 0.001f) continue;
                    Color col = d > -3.2f ? edgeCol : Color.Lerp(botCol, topCol, y / (float)H);
                    col.a = a;
                    px[y * W + x] = col;
                }
            }

            return MakeSmoothSprite("wood_frame", W, H, px);
        }

        // 2. THE NOI DUNG NAU SOCOLA CHIM BO TRON MEM (64x64, border 16,16,16,16 — chuan cac o slot trong anh!)
        public static Sprite ParchmentCard()
        {
            Sprite cached;
            if (Cache.TryGetValue("parchment_card", out cached)) return cached;

            const int W = 64, H = 64;
            var px = new Color32[W * H];
            // The xanh duong kieu o do trong anh mau: vien ngoai xanh navy, vien trong xanh nhat, nen xanh dam dan
            Color fill = Hex(0x31353C);     // the xam den (khong dung xanh)
            Color rim = Hex(0x5C626C);
            Color outline = Hex(0x14161A);

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float d = RoundRectSdf(x + 0.5f, y + 0.5f, W - 2f, H - 2f, 14f);
                    float a = Mathf.Clamp01(0.5f - d);
                    if (a <= 0.001f) continue;
                    Color col = d > -2.2f ? outline : (d > -4.4f ? rim : Color.Lerp(Hex(0x24282E), fill, y / (float)H));
                    col.a = a;
                    px[y * W + x] = col;
                }

            return MakeSmoothSprite("parchment_card", W, H, px);
        }

        // 2b. THE KEM SANG (64x64, border 16): nen kem #FFF8E4 (nua duoi #F3E7C6), vien nau vang #B89B5A, ria sang #FFFDF3 — chu nau dam tren nen nay
        public static Sprite CreamCard()
        {
            Sprite cached;
            if (Cache.TryGetValue("cream_card", out cached)) return cached;

            const int W = 64, H = 64;
            var px = new Color32[W * H];
            Color top = Hex(0xFFF8E4);
            Color bot = Hex(0xF3E7C6);
            Color rim = Hex(0xFFFDF3);
            Color outline = Hex(0xB89B5A);

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float d = RoundRectSdf(x + 0.5f, y + 0.5f, W - 2f, H - 2f, 14f);
                    float a = Mathf.Clamp01(0.5f - d);
                    if (a <= 0.001f) continue;
                    // y = 0 la day anh: nua duoi (y < H/2) dam hon
                    Color col = d > -2f ? outline : (d > -4f ? rim : (y < H / 2 ? bot : top));
                    col.a = a;
                    px[y * W + x] = col;
                }

            return MakeSmoothSprite("cream_card", W, H, px);
        }

        // 3. KHUNG CHUA NAU DAM CHIM BO TRON (64x64, border 16,16,16,16)
        public static Sprite DarkWoodInset()
        {
            Sprite cached;
            if (Cache.TryGetValue("dark_wood_inset", out cached)) return cached;

            const int W = 64, H = 64;
            var px = new Color32[W * H];
            Color fill = Hex(0xE4D5A6);     // o trong / khung chua: kem dam hon bang nen

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float d = RoundRectSdf(x + 0.5f, y + 0.5f, W - 2f, H - 2f, 14f);
                    float a = Mathf.Clamp01(0.5f - d);
                    if (a <= 0.001f) continue;
                    Color col = fill;
                    col.a = a;
                    px[y * W + x] = col;
                }

            return MakeSmoothSprite("dark_wood_inset", W, H, px);
        }

        // 4. DAI RUY-BANG XANH LA TUOI HIEN DAI BO MEM (192x56, border 48,14,48,14 — chuan y ruy-bang INVENTORY!)
        public static Sprite RibbonBanner()
        {
            Sprite cached;
            if (Cache.TryGetValue("ribbon_banner", out cached)) return cached;

            const int W = 192, H = 56;
            var px = new Color32[W * H];
            Color mainGreen = Hex(0x28C454);
            Color wingGreen = Hex(0x1FA144);
            Color foldGreen = Hex(0x168035);

            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    // Phan than ruy-bang chinh o giua bo tron mem (x: 26..166, y: 4..46)
                    float dMain = RoundRectSdf(x + 0.5f - 26f, y + 0.5f - 4f, W - 52f, H - 14f, 14f);
                    float aMain = Mathf.Clamp01(0.5f - dMain);

                    // 2 canh duoi en bo mem nhich len tren 2 ben trai & phai
                    float aWing = 0f;
                    bool isLeft = x < 42;
                    bool isRight = x >= W - 42;
                    if (isLeft || isRight)
                    {
                        float lx = isLeft ? x : (W - 1 - x);
                        float wy = y - 12f; // nhich len tren nhe nhu anh mau
                        float dWingRect = RoundRectSdf(lx + 0.5f, wy + 0.5f, 44f, 38f, 9f);
                        // Cat chu V mem phia mep ngoai
                        float notch = Mathf.Abs(wy - 19f) * 0.72f;
                        float dNotch = (13f - notch) - lx;
                        float dWing = Mathf.Max(dWingRect, dNotch);
                        aWing = Mathf.Clamp01(0.5f - dWing);
                    }

                    if (aMain > 0.001f)
                    {
                        Color col = mainGreen;
                        col.a = aMain;
                        px[y * W + x] = col;
                    }
                    else if (aWing > 0.001f)
                    {
                        bool nearFold = (x >= 22 && x <= 32) || (x >= W - 33 && x <= W - 23);
                        Color col = nearFold ? foldGreen : wingGreen;
                        col.a = aWing;
                        px[y * W + x] = col;
                    }
                }
            }

            return MakeSmoothSprite("ribbon_banner", W, H, px);
        }

        // 5. NUT BAM PHANG HIEN DAI BO TRON MEM CO DAY NHE (64x48, border 16,16,16,16 — nhuom moi mau cuc dep!)
        public static Sprite BevelButton()
        {
            Sprite cached;
            if (Cache.TryGetValue("bevel_button", out cached)) return cached;

            const int W = 64, H = 48;
            var px = new Color32[W * H];

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float d = RoundRectSdf(x + 0.5f, y + 0.5f, W - 2f, H - 2f, 13f);
                    float a = Mathf.Clamp01(0.5f - d);
                    if (a <= 0.001f) continue;

                    // Phan mat tren sang phang sach, day duoi dam hon nhe 14% tao do noi hien dai (khong vien den!)
                    float shade = y < 7 ? 0.84f : 1.0f;
                    px[y * W + x] = new Color(shade, shade, shade, a);
                }

            return MakeSmoothSprite("bevel_button", W, H, px);
        }

        // 6. NUT DONG [X] TRON NAU CA CAO HIEN DAI (48x48 — chuan goc tren phai anh mau!)
        public static Sprite CloseSealButton()
        {
            Sprite cached;
            if (Cache.TryGetValue("close_seal", out cached)) return cached;

            const int S = 48;
            var px = new Color32[S * S];
            float c = S * 0.5f;
            Color rim = Hex(0xA81F28);
            Color fill = Hex(0xF04A50);

            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - c, dy = y + 0.5f - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(22.5f - r);
                    if (a <= 0.001f) continue;
                    Color col = r > 18.8f ? rim : fill;
                    col.a = a;
                    px[y * S + x] = col;
                }

            return MakeSmoothSprite("close_seal", S, S, px);
        }

        // 7. THANH DEN KHOI MONG CHO 2 O KIM CUONG / GEM (64x28, 9-slice border 8,6,8,6 — chuan anh mau 1!)
        public static Sprite CurrencyBar()
        {
            Sprite cached;
            if (Cache.TryGetValue("currency_bar2", out cached)) return cached;

            // Vien nang vang dong + long xanh den co do bong, bong sang mat tren (kieu game fantasy, doc duoc tren moi nen)
            const int W = 64, H = 28;
            var px = new Color32[W * H];
            Color outline = new Color(0.09f, 0.06f, 0.03f, 0.95f);
            Color rimTop = new Color(1f, 0.88f, 0.48f, 1f), rimBot = new Color(0.62f, 0.38f, 0.10f, 1f);
            Color inEdge = new Color(0.03f, 0.04f, 0.07f, 1f);
            Color fillTop = new Color(0.17f, 0.22f, 0.34f, 0.96f), fillBot = new Color(0.04f, 0.06f, 0.11f, 0.96f);

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float d = RoundRectSdf(x + 0.5f, y + 0.5f, W, H, 14f);
                    if (d > 0.5f) continue;
                    float t = y / (float)(H - 1);   // 0 = day, 1 = dinh
                    Color c;
                    if (d > -1.4f) c = outline;
                    else if (d > -3.2f) c = Color.Lerp(rimBot, rimTop, t);
                    else if (d > -4.2f) c = inEdge;
                    else
                    {
                        c = Color.Lerp(fillBot, fillTop, t);
                        if (t > 0.55f && t < 0.92f) c = Color.Lerp(c, Color.white, 0.10f);   // bong sang nua tren
                        if (d > -5.6f) c = Color.Lerp(c, Color.black, 0.25f);                 // do bong sat vien
                    }
                    px[y * W + x] = c;
                }

            return MakeSprite("currency_bar2", W, H, px);
        }

        // 8. NUT [+] VUONG XANH LA TUOI CO DAU CONG KEM VANG DAY (36x36 — chuan y anh mau 1!)
        public static Sprite GreenPlusSquare()
        {
            Sprite cached;
            if (Cache.TryGetValue("green_plus_sq", out cached)) return cached;

            const int S = 36;
            var px = new Color32[S * S];
            Color outline = Hex(0x114D17);
            Color hiRim = Hex(0x95F058);
            Color topFill = Hex(0x5BD435);
            Color botFill = Hex(0x32A622);
            Color plusHi = Hex(0xFFFCC2);
            Color plusMid = Hex(0xF5EC8E);
            Color plusSh = Hex(0x287A18);

            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float d = RoundRectSdf(x + 0.5f, y + 0.5f, S, S, 7f);
                    if (d > 0.5f) continue;
                    Color col;
                    if (d > -2.3f) col = outline;
                    else if (d > -4.0f && y > S * 0.55f) col = hiRim;
                    else col = Color.Lerp(botFill, topFill, Mathf.Clamp01((y - 3f) / (S - 6f)));

                    // Dau cong (+) day kem-vang o giua + bong do nhe ben duoi
                    bool inPlusH = (x >= 9 && x <= S - 10 && y >= 14 && y <= 21);
                    bool inPlusV = (x >= 14 && x <= 21 && y >= 9 && y <= S - 10);
                    bool inShH = (x >= 9 && x <= S - 10 && y >= 12 && y <= 14);
                    bool inShV = (x >= 14 && x <= 21 && y >= 7 && y <= 9);
                    if (inPlusH || inPlusV) col = y > 18 ? plusHi : plusMid;
                    else if (inShH || inShV) col = plusSh;

                    px[y * S + x] = col;
                }

            return MakeSprite("green_plus_sq", S, S, px);
        }

        // 9. CUC GEM TIM LUC GIAC CAO SAC NET (32x32 — chuan 1:1 anh mau Empire Warriors!)
        public static Sprite PurpleCrystalGem()
        {
            Sprite cached;
            if (Cache.TryGetValue("purple_crystal_32", out cached)) return cached;

            const int S = 32;
            var px = new Color32[S * S];
            Color ink = Hex(0x28053B);
            Color hiWhite = Hex(0xFFD6FF);
            Color ltLav = Hex(0xF58AFF);
            Color midMag = Hex(0xC926F0);
            Color deepPurp = Hex(0x8814B8);
            Color darkPlum = Hex(0x4E0975);

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    // Hinh luc giac doc thon cao: dinh nhon tren (y=29), than doc (y=9..22), day nhon duoi (y=2)
                    float dy = y - 15.5f;
                    float ady = Mathf.Abs(dy);
                    if (ady > 14.0f) continue;

                    float halfW = ady <= 6.5f
                        ? 9.2f
                        : Mathf.Lerp(9.2f, 0.4f, (ady - 6.5f) / 7.5f);
                    float dx = x - 15.5f;
                    float adx = Mathf.Abs(dx);
                    if (adx > halfW) continue;

                    bool outerEdge = (adx > halfW - 1.9f) || (ady > 12.2f);
                    if (outerEdge)
                    {
                        px[y * S + x] = ink;
                        continue;
                    }

                    // Chia mat cat pha le 3D: ben trai sang bong, giua tim ruc, ben phai & day tim dam!
                    bool inCenterCore = adx < halfW * 0.44f && ady < 8.8f;
                    Color col;
                    if (inCenterCore)
                    {
                        col = (dx < 0f && y > 16) ? ltLav : (y < 11 ? deepPurp : midMag);
                        // Vet loe sang doc ben trai loi pha le
                        if (dx >= -3.6f && dx <= -1.6f && y >= 11 && y <= 22) col = hiWhite;
                    }
                    else if (y > 22)
                    {
                        col = dx < 0f ? hiWhite : ltLav;
                    }
                    else if (y < 9)
                    {
                        col = dx < -1f ? midMag : darkPlum;
                    }
                    else
                    {
                        col = dx < 0f ? ltLav : deepPurp;
                        if (dx < -5.8f && y >= 12 && y <= 21) col = hiWhite;
                    }

                    // Duong canh mat cat mong o giua than
                    if (Mathf.Abs(adx - halfW * 0.44f) < 0.75f && ady < 9.0f)
                        col = dx < 0f ? Color.Lerp(col, hiWhite, 0.45f) : Color.Lerp(col, darkPlum, 0.45f);

                    px[y * S + x] = col;
                }
            }

            return MakeSprite("purple_crystal_32", S, S, px);
        }

        // 10. DONG TIEN VANG HOANG GIA CHI TIET 3D (32x32 — khac han hinh tron don dieu cu!)
        public static Sprite RoyalGoldCoin()
        {
            Sprite cached;
            if (Cache.TryGetValue("royal_gold_coin_32", out cached)) return cached;

            const int S = 32;
            var px = new Color32[S * S];
            Color ink = Hex(0x3B1D05);
            Color hi = Hex(0xFFF9B8);
            Color lt = Hex(0xFFD93B);
            Color mid = Hex(0xF0A514);
            Color dk = Hex(0xB8680B);
            Color deep = Hex(0x7D4006);

            float cx = 15.2f, cy = 16.0f;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    // Vien day 3D hoi lech phai-duoi tao do day cho dong xu vang
                    float dxBack = (x - (cx + 1.4f)) / 13.0f;
                    float dyBack = (y - (cy - 1.0f)) / 13.4f;
                    float rBack = Mathf.Sqrt(dxBack * dxBack + dyBack * dyBack);

                    float dx = (x - cx) / 12.6f;
                    float dy = (y - cy) / 13.2f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);

                    if (r > 1.0f)
                    {
                        if (rBack <= 1.0f)
                            px[y * S + x] = rBack > 0.88f ? ink : (y < cy ? deep : dk);
                        continue;
                    }

                    Color col;
                    if (r > 0.89f)
                    {
                        col = ink;
                    }
                    else if (r > 0.72f)
                    {
                        // Vanh ngoai dong xu vang vat 3D sang tren-trai, dam duoi-phai
                        float l = -dx * 0.6f + dy * 0.65f;
                        col = l > 0.35f ? hi : (l > -0.05f ? lt : (l < -0.35f ? dk : mid));
                    }
                    else if (r > 0.65f)
                    {
                        // Ranh chim tron ben trong vanh dong xu
                        col = (-dx + dy > 0f) ? deep : hi;
                    }
                    else
                    {
                        // Mat trung tam dong xu + tia phan quang cheo
                        float l = -dx * 0.5f + dy * 0.55f;
                        col = l > 0.25f ? lt : (l < -0.25f ? dk : mid);
                        if (Mathf.Abs((x - cx) + (y - cy) - 5.5f) < 1.6f && y > cy - 2f)
                            col = hi;

                        // Hoa tiet Ngoi Sao 4 Canh Hoang Gia noi 3D o giua dong xu!
                        float sx = Mathf.Abs(x - cx), sy = Mathf.Abs(y - cy);
                        float starDist = (sx + sy) * 0.55f + Mathf.Min(sx, sy) * 1.15f;
                        float shDist = (Mathf.Abs(x - (cx + 1f)) + Mathf.Abs(y - (cy - 1f))) * 0.55f + Mathf.Min(Mathf.Abs(x - (cx + 1f)), Mathf.Abs(y - (cy - 1f))) * 1.15f;
                        if (starDist < 4.5f) col = (y >= cy || x <= cx) ? hi : lt;
                        else if (shDist < 4.7f) col = deep;
                    }

                    px[y * S + x] = col;
                }
            }

            return MakeSprite("royal_gold_coin_32", S, S, px);
        }

        // 11. KHUNG TRON AVATAR HERO (72x72 — vien vang dong co dien + nen den khoi mo ben trong!)
        public static Sprite CircleMedallion()
        {
            Sprite cached;
            if (Cache.TryGetValue("circle_medallion_72", out cached)) return cached;

            const int S = 72;
            var px = new Color32[S * S];
            float c = S * 0.5f;
            Color ink = Hex(0x1E120A);
            Color gdHi = Hex(0xFFE57A), gdMid = Hex(0xD49222), gdDk = Hex(0x7D4D0E);
            Color bgTop = new Color(0.14f, 0.15f, 0.20f, 0.68f);
            Color bgBot = new Color(0.07f, 0.08f, 0.12f, 0.74f);

            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - c, dy = y + 0.5f - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > 35.0f) continue;

                    if (r > 32.8f) px[y * S + x] = ink;
                    else if (r > 28.4f)
                    {
                        float l = (-dx * 0.5f + dy * 0.6f) / 32f;
                        px[y * S + x] = l > 0.25f ? gdHi : (l < -0.22f ? gdDk : gdMid);
                    }
                    else if (r > 26.8f) px[y * S + x] = ink;
                    else px[y * S + x] = Color.Lerp(bgBot, bgTop, y / (float)S);
                }

            return MakeSprite("circle_medallion_72", S, S, px);
        }

        // 12. NUT TRON 3D NOI CHO SKILL & AUTO (72x72 — nhuom mau thoai mai!)
        public static Sprite CircleButton()
        {
            Sprite cached;
            if (Cache.TryGetValue("circle_button_72", out cached)) return cached;

            const int S = 72;
            var px = new Color32[S * S];
            float c = S * 0.5f;
            Color ink = Hex(0x1C120A);

            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - c, dy = y + 0.5f - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > 35.0f) continue;

                    if (r > 32.5f)
                    {
                        px[y * S + x] = ink;
                    }
                    else if (r > 29.0f)
                    {
                        // Vanh vien sang ben ngoai nut tron
                        float l = (-dx * 0.45f + dy * 0.65f) / 31f;
                        float v = l > 0.1f ? 1.0f : 0.72f;
                        px[y * S + x] = new Color(v, v, v * 0.96f, 1f);
                    }
                    else
                    {
                        float grad = Mathf.Lerp(0.68f, 0.98f, (y - 5f) / (S - 10f));
                        // Vong loe bong cong nhe o phan tren nut tron
                        if (dy > 10f && dy < 23f && Mathf.Abs(dx) < 19f) grad = Mathf.Min(1f, grad + 0.14f);
                        px[y * S + x] = new Color(grad, grad, grad, 1f);
                    }
                }

            return MakeSprite("circle_button_72", S, S, px);
        }

        // 13. THANH CON NHONG BO TRON HOAN HAO (64x36, border 18,10,18,10 — cho SpawnBar & AutoMergeBar!)
        public static Sprite PillTrack()
        {
            Sprite cached;
            if (Cache.TryGetValue("pill_track_64", out cached)) return cached;

            const int W = 64, H = 36;
            var px = new Color32[W * H];
            Color edge = new Color(0.06f, 0.07f, 0.09f, 0.85f);
            Color topBg = new Color(0.14f, 0.15f, 0.18f, 0.62f);
            Color botBg = new Color(0.07f, 0.08f, 0.10f, 0.68f);

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    float d = RoundRectSdf(x + 0.5f, y + 0.5f, W - 2f, H - 2f, (H - 2f) * 0.49f);
                    float a = Mathf.Clamp01(0.5f - d);
                    if (a <= 0.001f) continue;
                    Color col = d > -2.0f ? edge : Color.Lerp(botBg, topBg, y / (float)H);
                    col.a *= a;
                    px[y * W + x] = col;
                }

            return MakeSmoothSprite("pill_track_64", W, H, px);
        }

        // 14. 4 AVATAR TAI KHOAN PLAYER HINH TRON (56x56 — 0: Sao Do Vang, 1: Khien Xanh, 2: Vuong Mien Xanh La, 3: Ngon Lua Tim!)
        public static Sprite PlayerAvatar(int index)
        {
            int idx = ((index % 4) + 4) % 4;
            string key = "player_avatar_" + idx;
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;

            const int S = 56;
            var px = new Color32[S * S];
            float c = S * 0.5f;
            Color ink = Hex(0x241410);
            Color gdHi = Hex(0xFFE57A), gdMid = Hex(0xE0A222), gdDk = Hex(0x8C5610);

            Color bgTop = idx == 0 ? Hex(0xE02438) : (idx == 1 ? Hex(0xE0A02A) : (idx == 2 ? Hex(0x24A84B) : Hex(0x4E2880)));
            Color bgBot = idx == 0 ? Hex(0x9E1122) : (idx == 1 ? Hex(0x9C6A10) : (idx == 2 ? Hex(0x14692D) : Hex(0x261045)));
            Color symHi = idx == 1 ? Hex(0xE9F5FF) : (idx == 3 ? Hex(0xFFE066) : Hex(0xFFF07A));
            Color symMid = idx == 1 ? Hex(0xFFF0B8) : (idx == 3 ? Hex(0xFF6B2B) : Hex(0xFFD026));

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - c, dy = y + 0.5f - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(26.8f - r);
                    if (a <= 0.001f) continue;

                    Color col;
                    if (r > 24.4f) col = ink;
                    else if (r > 21.0f) col = (dy - dx * 0.5f > 0f) ? gdHi : (dy < -8f ? gdDk : gdMid);
                    else if (r > 19.6f) col = ink;
                    else
                    {
                        col = Color.Lerp(bgBot, bgTop, (y - 6f) / 44f);
                        // Ve bieu tuong o giua
                        if (idx == 0)
                        {
                            // Ngoi sao 5 canh vang ruc (chuan y avatar anh mau!)
                            float ang = Mathf.Atan2(dy, dx) - Mathf.PI * 0.5f;
                            float sector = Mathf.Repeat(ang + Mathf.PI * 2f, Mathf.PI * 2f / 5f) / (Mathf.PI * 2f / 5f);
                            float starR = Mathf.Lerp(13.2f, 5.4f, Mathf.Abs(sector - 0.5f) * 2f);
                            if (r <= starR) col = dy > 1f ? symHi : symMid;
                        }
                        else if (idx == 1)
                        {
                            // Khien hiep si bac-xanh
                            float shW = dy > -2f ? 10.5f : Mathf.Lerp(10.5f, 0f, (-2f - dy) / 11f);
                            if (Mathf.Abs(dx) <= shW && dy >= -13f && dy <= 11f)
                                col = dx < 0f ? symHi : symMid;
                        }
                        else if (idx == 2)
                        {
                            // Vuong mien vang 3 dinh
                            if (dy >= -8f && dy <= 8f && Mathf.Abs(dx) <= 11.5f)
                            {
                                float topH = Mathf.Abs(dx) < 3.5f ? 8f : (Mathf.Abs(dx) > 7.5f ? 6f : 1.5f);
                                if (dy <= topH) col = dy > 0f ? symHi : symMid;
                            }
                        }
                        else
                        {
                            // Ngon lua rong cam-vang
                            float flameW = Mathf.Clamp01(1f - (dy + 10f) / 22f) * 11f;
                            if (dy >= -10f && dy <= 12f && Mathf.Abs(dx) <= flameW)
                                col = r < 6f ? symHi : symMid;
                        }
                    }

                    col.a = a;
                    px[y * S + x] = col;
                }
            }

            return MakeSmoothSprite(key, S, S, px);
        }

        // 15. VONG TAM DANH THAP NET MANH SAC NET (256x256, Bilinear — khop 100% tam ban!)
        public static Sprite RangeCircleRing()
        {
            Sprite cached;
            if (Cache.TryGetValue("range_circle_256", out cached)) return cached;

            const int S = 256;
            var px = new Color32[S * S];
            float c = S * 0.5f;
            float outerR = S * 0.5f - 2f;

            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float dx = x + 0.5f - c, dy = y + 0.5f - c;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    if (r > outerR + 0.8f) continue;

                    if (r >= outerR - 1.5f)
                    {
                        float a = Mathf.Clamp01(outerR + 0.6f - r) * 0.88f;
                        px[y * S + x] = new Color(0.76f, 0.97f, 1f, a);
                    }
                    else if (r >= outerR - 3.4f)
                    {
                        float a = ((r - (outerR - 3.4f)) / 1.9f) * 0.16f;
                        px[y * S + x] = new Color(0.42f, 0.90f, 1f, a);
                    }
                    else
                    {
                        px[y * S + x] = new Color(0.40f, 0.90f, 1f, 0.045f);
                    }
                }

            return MakeSmoothSprite("range_circle_256", S, S, px);
        }

        // 16. BO 4 ICON CHI SO PIXEL-ART (24x24 — Kiem DMG, Dao Toc Ban, Bia Tam Danh, Khien Giap/Passive!)
        static Sprite BuildPixelStatIcon(string key, string[] rows, Dictionary<char, Color> pal)
        {
            Sprite cached;
            if (Cache.TryGetValue(key, out cached)) return cached;
            int h = rows.Length, w = rows[0].Length;
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                string row = rows[h - 1 - y];
                for (int x = 0; x < w; x++)
                {
                    Color col;
                    if (pal.TryGetValue(row[x], out col)) px[y * w + x] = col;
                }
            }
            return MakeSprite(key, w, h, px);
        }

        public static Sprite StatIconSword()
        {
            return BuildPixelStatIcon("stat_ico_sword", new[]
            {
                "................",
                "...........kkk..",
                "..........kwwgk.",
                ".........kwwggk.",
                "........kwwggk..",
                ".......kwwggk...",
                "......kwwggk....",
                "..kk.kwwggk.....",
                "..kggkgggkk.....",
                "...kggggk.......",
                "...kbbggk.......",
                "..kbbk.kk.......",
                ".kbbk...........",
                ".kkk............",
                "................",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x2B1608) }, { 'w', Hex(0xFFF6C2) }, { 'g', Hex(0xF5B82E) }, { 'b', Hex(0x8C5222) }
            });
        }

        public static Sprite StatIconSpeed()
        {
            return BuildPixelStatIcon("stat_ico_speed", new[]
            {
                "................",
                ".....kkkkk......",
                "....kwwwwwk.....",
                "..kkkk..kkk.....",
                ".kwwwk.kwwgk....",
                "..kkk.kwwggk....",
                ".....kwwggk.....",
                ".kkkkwwggk......",
                "kwwwkgggk.......",
                ".kkkkbggk.......",
                "....kbbk........",
                "...kbbk.........",
                "...kkk..........",
                "................",
                "................",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x241408) }, { 'w', Hex(0xFFF9D6) }, { 'g', Hex(0xFFD43B) }, { 'b', Hex(0x9E5A22) }
            });
        }

        public static Sprite StatIconTarget()
        {
            return BuildPixelStatIcon("stat_ico_target", new[]
            {
                "................",
                ".....kkkkkk.....",
                "...kkrrrrrrkk...",
                "..krrwwwwwwrrk..",
                ".krwwrrrrrrwwrk.",
                ".krwrwwwwwwrwrk.",
                ".krwrwrrrrwrwrk.",
                ".krwrwrwwrwrwrk.",
                ".krwrwrwwrwrwrk.",
                ".krwrwrrrrwrwrk.",
                ".krwrwwwwwwrwrk.",
                ".krwwrrrrrrwwrk.",
                "..krrwwwwwwrrk..",
                "...kkrrrrrrkk...",
                ".....kkkkkk.....",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x2B100E) }, { 'r', Hex(0xE03131) }, { 'w', Color.white }
            });
        }

        public static Sprite StatIconShield()
        {
            return BuildPixelStatIcon("stat_ico_shield", new[]
            {
                "................",
                "....kkkkkkkk....",
                "..kkggggggggkk..",
                ".kgwwggggggggdk.",
                ".kgwggggggggddk.",
                ".kggggggggggddk.",
                ".kggggggggggddk.",
                ".kggggggggggddk.",
                "..kggggggggddk..",
                "..kggggggggddk..",
                "...kggggggddk...",
                "....kggggddk....",
                ".....kggddk.....",
                "......kddk......",
                ".......kk.......",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x2B1608) }, { 'w', Hex(0xFFF6C2) }, { 'g', Hex(0xF5B82E) }, { 'd', Hex(0xB87314) }
            });
        }

        // 17. BO ICON SHOP PIXEL-ART 16x16 (3 RUONG + 6 CO VAT THAP + THUOC + QUA + KHOA!)
        public static Sprite ChestWoodIcon()
        {
            return BuildPixelStatIcon("px_chest_wood", new[]
            {
                "................",
                "................",
                "..kkkkkkkkkkkk..",
                ".kggggggggggggk.",
                "kgbbbbbbbbbbbbgk",
                "kgbllbbbbbbllbgk",
                "kgggggkkkkgggggk",
                "kkkkkkkyykkkkkkk",
                "kgbbbbkyykbbbbgk",
                "kgbbbbkkkkbbbbgk",
                "kgbbbbbbbbbbbbgk",
                "kgddddddddddddgk",
                ".kggggggggggggk.",
                "..kkkkkkkkkkkk..",
                "................",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x2B1608) }, { 'g', Hex(0x8C96A6) }, { 'b', Hex(0x9E5B2B) },
                { 'l', Hex(0xC97C42) }, { 'd', Hex(0x6E3B19) }, { 'y', Hex(0xFFE066) }
            });
        }

        public static Sprite ChestSilverIcon()
        {
            return BuildPixelStatIcon("px_chest_silver", new[]
            {
                "................",
                "................",
                "..kkkkkkkkkkkk..",
                ".kssssssssssssk.",
                "ksbbbbbbbbbbbbsk",
                "ksbllbbbbbbllbsk",
                "kssssskkkksssssk",
                "kkkkkkccckkkkkkk",
                "ksbbbbkcckbbbbsk",
                "ksbbbbkkkkbbbbsk",
                "ksbbbbbbbbbbbbsk",
                "ksddddddddddddsk",
                ".kssssssssssssk.",
                "..kkkkkkkkkkkk..",
                "................",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x19202B) }, { 's', Hex(0xA6B8CC) }, { 'b', Hex(0x2B64A6) },
                { 'l', Hex(0x5C9CE6) }, { 'd', Hex(0x1B3E6E) }, { 'c', Hex(0x74E8FF) }
            });
        }

        public static Sprite ChestRoyalIcon()
        {
            return BuildPixelStatIcon("px_chest_royal", new[]
            {
                "................",
                "....k..kk..k....",
                "...kykkyykkyk...",
                "..kkkkkkkkkkkk..",
                ".kyyyyyyyyyyyyk.",
                "kyrrrrrrrrrrrryk",
                "kyrllrrrrrrllryk",
                "kyyyyykkkkyyyyyk",
                "kkkkkkwyywkkkkkk",
                "kyrrrrkwwkrrrryk",
                "kyrrrrkkkkrrrryk",
                "kyddddddddddddyk",
                ".kyyyyyyyyyyyyk.",
                "..kkkkkkkkkkkk..",
                "................",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x2B1206) }, { 'y', Hex(0xFFD43B) }, { 'w', Hex(0xFFF8C4) },
                { 'r', Hex(0xC92A2A) }, { 'l', Hex(0xF0544F) }, { 'd', Hex(0x7A1414) }
            });
        }

        public static Sprite RelicIcon(int index)
        {
            switch (index)
            {
                case 0: // Co Vat Xa Thu (Cung xanh-dong)
                    return BuildPixelStatIcon("px_relic_0", new[]
                    {
                        "................",
                        "..........kkkk..",
                        "......kkkkwggk..",
                        "....kkbbbkwwgk..",
                        "...kbbkkwkkggk..",
                        "..kbbk.wk.kkk...",
                        ".kbbk..wk.......",
                        ".kbbk.wkk.......",
                        ".kbbkwk.........",
                        "..kbbk..........",
                        "..kbbk..........",
                        "...kbbk.........",
                        "....kkk.........",
                        "................",
                        "................",
                        "................",
                    }, new Dictionary<char, Color>
                    {
                        { 'k', Hex(0x261408) }, { 'b', Hex(0xB87333) }, { 'w', Hex(0xE9ECEF) }, { 'g', Hex(0x4ADE80) }
                    });
                case 1: // Co Vat Nham Thach (Tang da vang)
                    return BuildPixelStatIcon("px_relic_1", new[]
                    {
                        "................",
                        "................",
                        "....kkkkkkkk....",
                        "...kllggggggk...",
                        "..klggwwwwggdk..",
                        ".klggwggggggddk.",
                        ".kggwggddgggddk.",
                        ".kggggddddggddk.",
                        ".kggggddddggddk.",
                        ".kgggddddddgddk.",
                        "..kggdddddddkk..",
                        "...kkddddddkk...",
                        ".....kkkkkk.....",
                        "................",
                        "................",
                        "................",
                    }, new Dictionary<char, Color>
                    {
                        { 'k', Hex(0x241B14) }, { 'w', Hex(0xFFF3BF) }, { 'l', Hex(0xD9C8B2) }, { 'g', Hex(0x9E8B76) }, { 'd', Hex(0x5C4D3E) }
                    });
                case 2: // Co Vat Hoa Nguc (Ngon lua do-vang)
                    return BuildPixelStatIcon("px_relic_2", new[]
                    {
                        "................",
                        ".......kk.......",
                        "......krrk......",
                        ".....krrok......",
                        "....krrook......",
                        "...krrooyok.....",
                        "..krrooyyyok....",
                        "..krooywwyok....",
                        "..krooywwyok....",
                        "...kroyyyyok....",
                        "....krooook.....",
                        ".....krrrk......",
                        "......kkk.......",
                        "................",
                        "................",
                        "................",
                    }, new Dictionary<char, Color>
                    {
                        { 'k', Hex(0x2B0C08) }, { 'r', Hex(0xD92B1E) }, { 'o', Hex(0xFF7B1A) }, { 'y', Hex(0xFFD43B) }, { 'w', Hex(0xFFF9D6) }
                    });
                case 3: // Co Vat Bang Tam (Bong tuyet xanh)
                    return BuildPixelStatIcon("px_relic_3", new[]
                    {
                        "................",
                        ".......kk.......",
                        "......kwwk......",
                        ".....kwccwk.....",
                        "..kk.kcccck.kk..",
                        ".kwwkkcccckkwwk.",
                        "..kccwccccwcck..",
                        "...kccwwwwcck...",
                        "..kccwccccwcck..",
                        ".kbbkkcccckkbbk.",
                        "..kk.kbbbbk.kk..",
                        ".....kbbbbk.....",
                        "......kkkk......",
                        "................",
                        "................",
                        "................",
                    }, new Dictionary<char, Color>
                    {
                        { 'k', Hex(0x0E2D4A) }, { 'w', Hex(0xE6FCFF) }, { 'c', Hex(0x66D9FA) }, { 'b', Hex(0x228BE6) }
                    });
                case 4: // Co Vat Loi Quang (Tia set vang)
                    return BuildPixelStatIcon("px_relic_4", new[]
                    {
                        "................",
                        ".......kkkkk....",
                        "......kyyyyk....",
                        ".....kywwwk.....",
                        "....kywwyk......",
                        "...kywwyyyykk...",
                        "..kywwwwyyyyk...",
                        "..kkkkkkywyk....",
                        ".......kyyk.....",
                        "......kyyk......",
                        ".....kyyk.......",
                        "....kyyk........",
                        "....kkk.........",
                        "................",
                        "................",
                        "................",
                    }, new Dictionary<char, Color>
                    {
                        { 'k', Hex(0x241436) }, { 'w', Hex(0xFFFDF0) }, { 'y', Hex(0xFFD43B) }
                    });
                default: // Vuong Mien Tai Loc
                    return BuildPixelStatIcon("px_relic_5", new[]
                    {
                        "................",
                        "................",
                        "................",
                        ".kk...kkkk...kk.",
                        "kyyk.kywwyk.kyyk",
                        "kyykkkywwykkkyyk",
                        "kyyyyyywwyyyyyyk",
                        "kyyrryyyyyyrryyk",
                        "kyyrryyccyyrryyk",
                        "kyyyyyyccyyyyyyk",
                        "kddddddddddddddk",
                        ".kkkkkkkkkkkkkk.",
                        "................",
                        "................",
                        "................",
                        "................",
                    }, new Dictionary<char, Color>
                    {
                        { 'k', Hex(0x2B1606) }, { 'w', Hex(0xFFF8B8) }, { 'y', Hex(0xFFD43B) },
                        { 'd', Hex(0xB87A14) }, { 'r', Hex(0xE03131) }, { 'c', Hex(0x3BC9DB) }
                    });
            }
        }

        public static Sprite PotionGreenIcon()
        {
            return BuildPixelStatIcon("px_potion_green", new[]
            {
                "................",
                ".....kkkkkk.....",
                ".....kbbbbk.....",
                "......kggk......",
                ".....kggggk.....",
                "....kgwggggk....",
                "...kgwwgggggk...",
                "..kgwggggggggk..",
                "..kggddddggggk..",
                "..kggddddddggk..",
                "...kddddddddk...",
                "....kkkkkkkk....",
                "................",
                "................",
                "................",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x142B18) }, { 'b', Hex(0xA66B38) }, { 'w', Hex(0xD3F9D8) },
                { 'g', Hex(0x40C057) }, { 'd', Hex(0x2B8A3E) }
            });
        }

        public static Sprite GiftBoxIcon()
        {
            return BuildPixelStatIcon("px_gift_box", new[]
            {
                "................",
                "................",
                "...kkk....kkk...",
                "..kyyyk..kyyyk..",
                "..kkkkkkkkkkkk..",
                ".krrrryyyrrrrrk.",
                ".krrrryyyrrrrrk.",
                ".kkkkkkkkkkkkkk.",
                "..krrryyyrrrrk..",
                "..krrryyyrrrrk..",
                "..krrryyyrrrrk..",
                "..kdddyyyddddk..",
                "..kkkkkkkkkkkk..",
                "................",
                "................",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x2B120C) }, { 'y', Hex(0xFFE066) }, { 'r', Hex(0xE03131) }, { 'd', Hex(0x9E1B1B) }
            });
        }

        public static Sprite LockPadIcon()
        {
            return BuildPixelStatIcon("px_lock_pad", new[]
            {
                "................",
                "................",
                "....kkkkkkkk....",
                "...kss....ssk...",
                "...ks......sk...",
                "..kkkkkkkkkkkk..",
                "..kssssssssssk..",
                "..ksssskkssssk..",
                "..ksssskkssssk..",
                "..kssddddddssk..",
                "..kddddddddddk..",
                "..kkkkkkkkkkkk..",
                "................",
                "................",
                "................",
                "................",
            }, new Dictionary<char, Color>
            {
                { 'k', Hex(0x2B2218) }, { 's', Hex(0xF3D88A) }, { 'd', Hex(0xC9972E) }
            });
        }

        // 18. 6 AN THACH (RUNE) NGU GIAC PIXEL-ART PHAN MAU THEO CHI SO (16x16)!
        // 0: HP (Xanh la - Tim), 1: ATK (Do - Kiem), 2: DEF (Vang - Khien),
        // 3: SPD (Xanh ngoc - Tia set), 4: CRIT (Cam - Bia ngam), 5: CDR (Tim - Dong ho cat)
        public static Sprite RunePentagonIcon(int type)
        {
            int idx = ((type % 6) + 6) % 6;
            string[][] glyphs =
            {
                new[] { "000000", "0gg0gg", "gggggg", "gggggg", "0gggg0", "00gg00", "000000" }, // HP Heart
                new[] { "0000gg", "000gg0", "00gg00", "0ygg00", "00yy00", "0g0000", "000000" }, // ATK Sword
                new[] { "0gggg0", "gggggg", "ggyygg", "gggggg", "0gggg0", "00gg00", "000000" }, // DEF Shield
                new[] { "000gg0", "00gg00", "0gggg0", "000gg0", "00gg00", "0gg000", "000000" }, // SPD Bolt
                new[] { "0gggg0", "g0000g", "g0yy0g", "g0yy0g", "g0000g", "0gggg0", "000000" }, // CRIT Target
                new[] { "0gggg0", "00gg00", "00yy00", "00gg00", "0gggg0", "000000", "000000" }, // CDR Hourglass
            };

            int[][] pals =
            {
                new[] { 0x0A3619, 0xDCFCE7, 0x86EFAC, 0x22C55E, 0x15803D }, // HP Green
                new[] { 0x420A0A, 0xFEE2E2, 0xFCA5A5, 0xEF4444, 0xB91C1C }, // ATK Red
                new[] { 0x422006, 0xFEF3C7, 0xFCD34D, 0xF59E0B, 0xB45309 }, // DEF Gold
                new[] { 0x083344, 0xCFFAFE, 0x67E8F9, 0x06B6D4, 0x0E7490 }, // SPD Cyan
                new[] { 0x431407, 0xFFEDD5, 0xFDBA74, 0xF97316, 0xC2410C }, // CRIT Orange
                new[] { 0x2E1065, 0xF3E8FF, 0xD8B4FE, 0xA855F7, 0x7E22CE }, // CDR Purple
            };

            string[] baseRows =
            {
                "......kkkk......",
                "....kkllllkk....",
                "..kkllwwwwllkk..",
                ".kllwbbbbbbwllk.",
                ".klbb000000bblk.",
                "kllbb000000bbddk",
                "klbbb000000bbddk",
                "klbbb000000bbddk",
                "klbbb000000bbddk",
                "kbbbb000000bbddk",
                ".kbbb000000bddk.",
                ".kbbbbbbbbbbddk.",
                "..kbbbbbbbbddk..",
                "..kkddddddddkk..",
                "...kkkkkkkkkk...",
                "................",
            };

            string[] merged = new string[16];
            for (int y = 0; y < 16; y++)
            {
                if (y >= 4 && y <= 10)
                    merged[y] = baseRows[y].Substring(0, 5) + glyphs[idx][y - 4] + baseRows[y].Substring(11);
                else
                    merged[y] = baseRows[y];
            }

            int[] p = pals[idx];
            return BuildPixelStatIcon("px_rune_" + idx, merged, new Dictionary<char, Color>
            {
                { 'k', Hex(p[0]) }, { 'w', Hex(p[1]) }, { 'l', Hex(p[2]) },
                { 'b', Hex(p[3]) }, { '0', Hex(p[3]) }, { 'd', Hex(p[4]) },
                { 'g', Color.white }, { 'y', Hex(0xFFF5A8) }
            });
        }

        // 19. 4 ICON TAB PIXEL-ART CHO HERO MODAL (KY NANG, AN THACH, TRANG PHUC, CHI SO)
        public static Sprite HeroTabIcon(int index)
        {
            switch (index)
            {
                case 0: // Ky Nang (Tia set vang)
                    return RelicIcon(4);
                case 1: // An Thach (Rune Tim)
                    return RunePentagonIcon(5);
                case 2: // Trang Phuc (Ao Giap xanh)
                    return BuildPixelStatIcon("px_tab_skin", new[]
                    {
                        "................",
                        "................",
                        "..kkk......kkk..",
                        ".kbbbkkkkkkbbbk.",
                        "kbbbbbbbbbbbbbbk",
                        "kbbbbbbyybbbbbbk",
                        ".kbbbbyyyybbbbk.",
                        "..kbbbbbbbbbbk..",
                        "..kbbbbbbbbbbk..",
                        "..kbbddddddbbk..",
                        "..kddddddddddk..",
                        "...kkkkkkkkkk...",
                        "................",
                        "................",
                        "................",
                        "................",
                    }, new Dictionary<char, Color>
                    {
                        { 'k', Hex(0x2B2010) }, { 'b', Hex(0xE0A02A) }, { 'y', Hex(0xFFE066) }, { 'd', Hex(0x9C6A10) }
                    });
                default: // Chi So (Cuon giay thong ke)
                    return BuildPixelStatIcon("px_tab_stat", new[]
                    {
                        "................",
                        "...kkkkkkkkkk...",
                        "..kwwwwwwwwwwk..",
                        "..kwbbbbbbbbwk..",
                        "..kwwwwwwwwwwk..",
                        "..kwbbbbbbbbwk..",
                        "..kwwwwwwwwwwk..",
                        "..kwbbbbbbbbwk..",
                        "..kwwwwwwwwwwk..",
                        "..kwbbbbbbbbwk..",
                        "..kddddddddddk..",
                        "...kkkkkkkkkk...",
                        "................",
                        "................",
                        "................",
                        "................",
                    }, new Dictionary<char, Color>
                    {
                        { 'k', Hex(0x2B1B12) }, { 'w', Hex(0xF6ECD2) }, { 'b', Hex(0x8C5630) }, { 'd', Hex(0xD4BE92) }
                    });
            }
        }

        // =====================================================================
        // 20. ICON 48x48 VE BANG CODE: Banh rang CAI DAT, 4 ICON KY NANG TUONG, ICON QUANG CAO (AD)
        // =====================================================================
        sealed class Ico
        {
            public const int S = 48;
            public readonly Color32[] Px = new Color32[S * S];
            public readonly bool[] Solid = new bool[S * S];

            public void Set(int x, int y, Color c)
            {
                if (x < 0 || y < 0 || x >= S || y >= S) return;
                Px[y * S + x] = c;
                Solid[y * S + x] = true;
            }

            // Phu mem (khong vien muc): chong len nen
            public void Soft(int x, int y, Color c)
            {
                if (x < 0 || y < 0 || x >= S || y >= S) return;
                int i = y * S + x;
                if (Solid[i]) return;
                Color o = Px[i];
                float a = c.a;
                float ra = a + o.a * (1f - a);
                if (ra <= 0.001f) return;
                Color r = (new Color(c.r, c.g, c.b) * a + new Color(o.r, o.g, o.b) * (o.a * (1f - a))) / ra;
                r.a = ra;
                Px[i] = r;
            }

            public void Glow(float cx, float cy, float rad, Color col, float strength)
            {
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy)) / rad;
                        if (d >= 1f) continue;
                        float a = Mathf.Pow(1f - d, 1.6f) * strength;
                        Soft(x, y, new Color(col.r, col.g, col.b, a));
                    }
            }

            public void Disc(float cx, float cy, float r, Color c)
            {
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                        if (dx * dx + dy * dy <= r * r) Set(x, y, c);
                    }
            }

            public void Lit(float cx, float cy, float r, Color lt, Color mid, Color dk)
            {
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        float dx = x + 0.5f - cx, dy = y + 0.5f - cy;
                        float d2 = dx * dx + dy * dy;
                        if (d2 > r * r) continue;
                        float l = (-dx + dy) / Mathf.Max(0.01f, r);
                        Set(x, y, l > 0.38f ? lt : (l < -0.34f ? dk : mid));
                    }
            }

            public void Ell(float cx, float cy, float rx, float ry, Color c)
            {
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        float dx = (x + 0.5f - cx) / rx, dy = (y + 0.5f - cy) / ry;
                        if (dx * dx + dy * dy <= 1f) Set(x, y, c);
                    }
            }

            public void Rect(int x0, int y0, int x1, int y1, Color c)
            {
                for (int y = y0; y <= y1; y++)
                    for (int x = x0; x <= x1; x++) Set(x, y, c);
            }

            public void Seg(float x0, float y0, float x1, float y1, float w, Color c)
            {
                float vx = x1 - x0, vy = y1 - y0;
                float len2 = Mathf.Max(0.0001f, vx * vx + vy * vy);
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        float px = x + 0.5f - x0, py = y + 0.5f - y0;
                        float t = Mathf.Clamp01((px * vx + py * vy) / len2);
                        float dx = px - vx * t, dy = py - vy * t;
                        if (dx * dx + dy * dy <= w * w * 0.25f) Set(x, y, c);
                    }
            }

            public void Tri(float x0, float y0, float x1, float y1, float x2, float y2, Color c)
            {
                float area = (y1 - y2) * (x0 - x2) + (x2 - x1) * (y0 - y2);
                if (Mathf.Abs(area) < 0.001f) return;
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        float px = x + 0.5f, py = y + 0.5f;
                        float a = ((y1 - y2) * (px - x2) + (x2 - x1) * (py - y2)) / area;
                        float b = ((y2 - y0) * (px - x2) + (x0 - x2) * (py - y2)) / area;
                        float g = 1f - a - b;
                        if (a >= 0f && b >= 0f && g >= 0f) Set(x, y, c);
                    }
            }

            public void Diamond(float cx, float cy, float rx, float ry, Color lt, Color dk)
            {
                Tri(cx, cy + ry, cx - rx, cy, cx, cy - ry, lt);
                Tri(cx, cy + ry, cx + rx, cy, cx, cy - ry, dk);
            }

            /// <summary>Luoi liem cong: dia A tru dia B.</summary>
            public void Crescent(float ax, float ay, float ar, float bx, float by, float br, Color lt, Color mid, Color dk)
            {
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        float px = x + 0.5f, py = y + 0.5f;
                        float da = Mathf.Sqrt((px - ax) * (px - ax) + (py - ay) * (py - ay));
                        if (da > ar) continue;
                        float db = Mathf.Sqrt((px - bx) * (px - bx) + (py - by) * (py - by));
                        if (db <= br) continue;
                        float edge = Mathf.Clamp01((db - br) / 2.2f);
                        float outerEdge = Mathf.Clamp01((ar - da) / 2.0f);
                        Color col = edge < 0.4f ? lt : (outerEdge < 0.5f ? dk : mid);
                        Set(x, y, col);
                    }
            }

            public void Glyph(int x0, int y0, string[] rows, int scale, Color c)
            {
                for (int r = 0; r < rows.Length; r++)
                    for (int k = 0; k < rows[r].Length; k++)
                    {
                        if (rows[r][k] != '#') continue;
                        int by = y0 + (rows.Length - 1 - r) * scale;
                        for (int sy = 0; sy < scale; sy++)
                            for (int sx = 0; sx < scale; sx++)
                                Set(x0 + k * scale + sx, by + sy, c);
                    }
            }

            public void Outline(Color ink)
            {
                var add = new List<int>();
                for (int y = 0; y < S; y++)
                    for (int x = 0; x < S; x++)
                    {
                        int i = y * S + x;
                        if (Solid[i]) continue;
                        bool adj = (x > 0 && Solid[i - 1]) || (x < S - 1 && Solid[i + 1])
                            || (y > 0 && Solid[i - S]) || (y < S - 1 && Solid[i + S]);
                        if (adj) add.Add(i);
                    }
                for (int k = 0; k < add.Count; k++)
                {
                    Px[add[k]] = ink;
                    Solid[add[k]] = true;
                }
            }

            public Sprite Build(string key)
            {
                Outline(Hex(0x1B1424));
                return MakeSprite(key, S, S, Px);
            }
        }

        // ---- Banh rang CAI DAT: thep sang, 8 rang, loi vang, lo giua ----
        public static Sprite IconGear()
        {
            Sprite cached;
            if (Cache.TryGetValue("ico_gear_48", out cached)) return cached;
            var c = new Ico();
            Color lt = Hex(0xE9EEF6), mid = Hex(0xAAB6C9), dk = Hex(0x66748E);
            Color goldLt = Hex(0xFFE08A), goldMid = Hex(0xE0A124), goldDk = Hex(0x9A6410);
            for (int y = 0; y < Ico.S; y++)
                for (int x = 0; x < Ico.S; x++)
                {
                    float dx = x + 0.5f - 24f, dy = y + 0.5f - 24f;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float outer = Mathf.Cos(ang * 8f) > 0.2f ? 21.5f : 16.5f;
                    if (r > outer || r < 6.2f) continue;
                    float l = (-dx + dy) / Mathf.Max(0.01f, r);
                    if (r < 11f)
                        c.Set(x, y, l > 0.3f ? goldLt : (l < -0.3f ? goldDk : goldMid));
                    else
                        c.Set(x, y, l > 0.35f ? lt : (l < -0.3f ? dk : mid));
                }
            return c.Build("ico_gear_48");
        }

        // ---- 4 ICON KY NANG (theo thu tu HeroId: Aldric, Sylva, Aelin, Vexia) ----
        public static Sprite SkillIcon(int hero)
        {
            switch (Mathf.Clamp(hero, 0, 3))
            {
                case 0: return SkillIconAldric();
                case 1: return SkillIconSylva();
                case 2: return SkillIconAelin();
                default: return SkillIconVexia();
            }
        }

        // Aldric - Nhay Giang Thanh: ngon giao vang dam xuong, song xung kich + anh sang thanh
        static Sprite SkillIconAldric()
        {
            Sprite cached;
            if (Cache.TryGetValue("ico_skill_0", out cached)) return cached;
            var c = new Ico();
            c.Glow(24f, 26f, 23f, Hex(0xFFD54A), 0.62f);
            // Thap tu thanh toa sang phia sau
            for (int i = 4; i < 44; i++) { c.Soft(24, i, new Color(1f, 0.95f, 0.65f, 0.55f)); c.Soft(23, i, new Color(1f, 0.95f, 0.65f, 0.3f)); c.Soft(25, i, new Color(1f, 0.95f, 0.65f, 0.3f)); }
            for (int i = 8; i < 40; i++) { c.Soft(i, 24, new Color(1f, 0.95f, 0.65f, 0.4f)); }
            // Song xung kich (2 vong elip) o day
            c.Ell(24f, 10f, 21f, 7f, Hex(0xFFF1B8));
            c.Ell(24f, 10f, 18.5f, 5.2f, Hex(0xC57A1E));
            c.Ell(24f, 10f, 14f, 3.4f, Hex(0x7A4A10));
            // Vet nut
            c.Seg(9f, 7f, 4f, 3f, 1.5f, Hex(0x4A2A08));
            c.Seg(39f, 7f, 44f, 3f, 1.5f, Hex(0x4A2A08));
            // Than giao
            c.Seg(24f, 44f, 24f, 18f, 3.4f, Hex(0x8B5A2B));
            c.Seg(23f, 43f, 23f, 19f, 1.1f, Hex(0xD59A58));
            c.Disc(24f, 44.5f, 2.6f, Hex(0xFFC83A));
            // Mui giao huong xuong
            c.Rect(19, 17, 29, 19, Hex(0xFFC83A));
            c.Tri(24f, 6.5f, 19f, 17f, 29f, 17f, Hex(0xB9C4D8));
            c.Tri(24f, 6.5f, 19f, 17f, 24f, 17f, Hex(0xF4F8FF));
            // Cham sang tren dinh
            c.Set(24, 47, Hex(0xFFFFFF));
            return c.Build("ico_skill_0");
        }

        // Sylva - Ten Bang Gia: mui ten bang cheo + tinh the bang
        static Sprite SkillIconSylva()
        {
            Sprite cached;
            if (Cache.TryGetValue("ico_skill_1", out cached)) return cached;
            var c = new Ico();
            c.Glow(24f, 24f, 23f, Hex(0x6FD6FF), 0.6f);
            // Tinh the bang xung quanh
            c.Diamond(38f, 13f, 4f, 8f, Hex(0xE6FAFF), Hex(0x6CC8F0));
            c.Diamond(11f, 38f, 4f, 8f, Hex(0xE6FAFF), Hex(0x6CC8F0));
            c.Diamond(40f, 33f, 3f, 6f, Hex(0xBFEFFF), Hex(0x4FA8E0));
            c.Diamond(9f, 14f, 3f, 6f, Hex(0xBFEFFF), Hex(0x4FA8E0));
            // Than ten
            c.Seg(9f, 9f, 34f, 34f, 3.2f, Hex(0x5FB8EC));
            c.Seg(9f, 10f, 34f, 35f, 1.3f, Hex(0xE8FBFF));
            // Long vu duoi ten
            c.Tri(12f, 12f, 2f, 15f, 7f, 20f, Hex(0xBFEFFF));
            c.Tri(12f, 12f, 15f, 2f, 20f, 7f, Hex(0x8ED8F8));
            c.Tri(15f, 15f, 5f, 18f, 10f, 23f, Hex(0xE6FAFF));
            c.Tri(15f, 15f, 18f, 5f, 23f, 8f, Hex(0xE6FAFF));
            // Mui ten bang
            c.Tri(45f, 45f, 27f, 37f, 37f, 27f, Hex(0x7FCBF5));
            c.Tri(45f, 45f, 27f, 37f, 33f, 33f, Hex(0xF2FDFF));
            c.Seg(29f, 37f, 37f, 29f, 1.3f, Hex(0xFFFFFF));
            return c.Build("ico_skill_1");
        }

        // Aelin - Tru Sang Thien Gioi: cot sang xanh ngoc tu troi xuong + vong ma phap
        static Sprite SkillIconAelin()
        {
            Sprite cached;
            if (Cache.TryGetValue("ico_skill_2", out cached)) return cached;
            var c = new Ico();
            c.Glow(24f, 26f, 23f, Hex(0x3FE8D0), 0.55f);
            // May o tren
            c.Ell(24f, 45f, 15f, 4f, Hex(0xDFFFF8));
            c.Ell(24f, 44f, 11f, 2.5f, Hex(0xFFFFFF));
            // Cot sang
            c.Rect(18, 14, 30, 44, Hex(0x2FC7B4));
            c.Rect(20, 14, 28, 44, Hex(0x6FF0DC));
            c.Rect(22, 14, 26, 44, Hex(0xCFFFF6));
            c.Rect(23, 14, 25, 44, Hex(0xFFFFFF));
            // Vong ma phap o day (vien ngoai - ruot toi - vien trong)
            c.Ell(24f, 11f, 21f, 7.5f, Hex(0x2FD0BA));
            c.Ell(24f, 11f, 18.2f, 5.6f, Hex(0x0E3F4A));
            c.Ell(24f, 11f, 13f, 3.8f, Hex(0x2FD0BA));
            c.Ell(24f, 11f, 11f, 2.8f, Hex(0x0A2F3A));
            c.Ell(24f, 13f, 9f, 3f, Hex(0xBFFFF4));
            // Ky tu ma phap tren vong
            for (int k = 0; k < 8; k++)
            {
                float a = k * Mathf.PI * 2f / 8f + 0.2f;
                c.Set(Mathf.RoundToInt(24f + Mathf.Cos(a) * 15.5f), Mathf.RoundToInt(11f + Mathf.Sin(a) * 4.7f), Hex(0xE8FFFB));
            }
            // Lap lanh
            int[][] sp = { new[] { 8, 33 }, new[] { 40, 28 }, new[] { 11, 22 }, new[] { 38, 40 } };
            for (int i = 0; i < sp.Length; i++)
            {
                int sx = sp[i][0], sy = sp[i][1];
                c.Set(sx, sy, Hex(0xFFFFFF));
                c.Set(sx - 1, sy, Hex(0xBFFFF4)); c.Set(sx + 1, sy, Hex(0xBFFFF4));
                c.Set(sx, sy - 1, Hex(0xBFFFF4)); c.Set(sx, sy + 1, Hex(0xBFFFF4));
            }
            return c.Build("ico_skill_2");
        }

        // Vexia - Cuong No Bong Dem: 2 luoi dao cong tim + khoi bong dem + mat do
        static Sprite SkillIconVexia()
        {
            Sprite cached;
            if (Cache.TryGetValue("ico_skill_3", out cached)) return cached;
            var c = new Ico();
            c.Glow(24f, 24f, 23f, Hex(0xA04AFF), 0.6f);
            // Khoi bong dem o chan
            c.Disc(8f, 9f, 6f, Hex(0x34205A));
            c.Disc(18f, 6f, 6f, Hex(0x42277A));
            c.Disc(30f, 6f, 6f, Hex(0x42277A));
            c.Disc(40f, 9f, 6f, Hex(0x34205A));
            // Cau bong toi giua
            c.Lit(24f, 25f, 12f, Hex(0x9A66E8), Hex(0x4B2A7A), Hex(0x22123D));
            // Hai luoi liem cong (mui huong len)
            c.Crescent(12f, 28f, 13f, 19f, 28f, 11.5f, Hex(0xF2F0FF), Hex(0xB7A8E8), Hex(0x6A4FB0));
            c.Crescent(36f, 28f, 13f, 29f, 28f, 11.5f, Hex(0xF2F0FF), Hex(0xB7A8E8), Hex(0x6A4FB0));
            // Mat do
            c.Ell(24f, 26f, 7f, 3.6f, Hex(0xFFFFFF));
            c.Disc(24f, 26f, 2.6f, Hex(0xFF2A3A));
            c.Set(24, 26, Hex(0x3A0508));
            c.Seg(16f, 31f, 21f, 29f, 1.3f, Hex(0x22123D));
            c.Seg(32f, 31f, 27f, 29f, 1.3f, Hex(0x22123D));
            return c.Build("ico_skill_3");
        }

        // ---- Icon QUANG CAO: tivi co tam giac play + nhan AD cam ----
        public static Sprite IconAd()
        {
            Sprite cached;
            if (Cache.TryGetValue("ico_ad_48", out cached)) return cached;
            var c = new Ico();
            // Rau tivi
            c.Seg(18f, 42f, 12f, 47f, 1.6f, Hex(0xC9CED8));
            c.Seg(30f, 42f, 36f, 47f, 1.6f, Hex(0xC9CED8));
            // Vien tivi (bo goc)
            for (int y = 14; y <= 42; y++)
                for (int x = 3; x <= 44; x++)
                {
                    bool corner = (x <= 4 || x >= 43) && (y <= 15 || y >= 41);
                    if (corner) continue;
                    c.Set(x, y, (x <= 4 || x >= 43 || y <= 15 || y >= 41) ? Hex(0x4A5170) : Hex(0x2E3350));
                }
            // Man hinh gradient
            for (int y = 18; y <= 39; y++)
            {
                float t = (y - 18) / 21f;
                Color col = Color.Lerp(Hex(0x7A4AE0), Hex(0xF5A623), t);
                for (int x = 6; x <= 41; x++) c.Set(x, y, col);
            }
            // Vet phan chieu
            for (int k = 0; k < 10; k++) c.Set(9 + k, 22 + k, Color.Lerp(Hex(0x9ED2FF), Hex(0xE6F4FF), 0.6f));
            for (int k = 0; k < 6; k++) c.Set(12 + k, 22 + k, Hex(0xE6F4FF));
            // Tam giac PLAY trang
            c.Tri(19f, 22f, 19f, 36f, 33f, 29f, Hex(0xFFFFFF));
            c.Tri(19f, 22f, 19f, 36f, 26f, 29f, Hex(0xE6ECFF));
            // Nhan AD cam goc duoi phai
            c.Rect(27, 2, 46, 15, Hex(0xFF9A24));
            c.Rect(27, 2, 46, 4, Hex(0xC8600E));
            c.Rect(27, 14, 46, 15, Hex(0xFFC060));
            string[] gA = { ".#.", "#.#", "###", "#.#", "#.#" };
            string[] gD = { "##.", "#.#", "#.#", "#.#", "##." };
            c.Glyph(30, 5, gA, 2, Hex(0x2B1608));
            c.Glyph(38, 5, gD, 2, Hex(0x2B1608));
            return c.Build("ico_ad_48");
        }
    }
}
