using System;
using System.IO;
using System.IO.Compression;
using MergeBoss.EditorTools;
using MergeBoss.Core;
using UnityEngine;

static class Program
{
    static uint[] _crc;
    static uint Crc(byte[] d, int o, int l, uint c = 0xffffffff)
    {
        if (_crc == null) { _crc = new uint[256]; for (uint n = 0; n < 256; n++) { uint k = n; for (int i = 0; i < 8; i++) k = (k & 1) != 0 ? 0xedb88320u ^ (k >> 1) : k >> 1; _crc[n] = k; } }
        for (int i = 0; i < l; i++) c = _crc[(c ^ d[o + i]) & 0xff] ^ (c >> 8);
        return c;
    }
    static void Chunk(Stream s, string t, byte[] data)
    {
        byte[] len = BitConverter.GetBytes(data.Length); Array.Reverse(len); s.Write(len, 0, 4);
        byte[] td = new byte[4 + data.Length]; for (int i = 0; i < 4; i++) td[i] = (byte)t[i]; Array.Copy(data, 0, td, 4, data.Length); s.Write(td, 0, td.Length);
        byte[] crc = BitConverter.GetBytes(Crc(td, 0, td.Length) ^ 0xffffffff); Array.Reverse(crc); s.Write(crc, 0, 4);
    }
    static void WritePng(string path, int w, int h, byte[] rgba)
    {
        using (var fs = new FileStream(path, FileMode.Create))
        {
            fs.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8);
            var ih = new MemoryStream();
            byte[] bw = BitConverter.GetBytes(w); Array.Reverse(bw); ih.Write(bw, 0, 4);
            byte[] bh = BitConverter.GetBytes(h); Array.Reverse(bh); ih.Write(bh, 0, 4);
            ih.Write(new byte[] { 8, 6, 0, 0, 0 }, 0, 5);
            Chunk(fs, "IHDR", ih.ToArray());
            var raw = new MemoryStream();
            for (int y = 0; y < h; y++) { raw.WriteByte(0); raw.Write(rgba, y * w * 4, w * 4); }
            var comp = new MemoryStream();
            using (var z = new ZLibStream(comp, CompressionLevel.Fastest, true)) { var r = raw.ToArray(); z.Write(r, 0, r.Length); }
            Chunk(fs, "IDAT", comp.ToArray());
            Chunk(fs, "IEND", new byte[0]);
        }
    }

    // args: scale (default 2). Ra .claudetools/maps_meadow.png (5 map canh nhau) + cac o dat (hinh vuong do) de kiem tra
    static void Main(string[] args)
    {
        if (args.Length > 1 && args[1] == "lens")
        {
            for (int mid = 1; mid <= 10; mid++)
            {
                var d = MergeBoss.Core.GameBalance.GetMapDef(mid);
                string s = "map " + mid + ":";
                for (int p = 0; p < d.Paths.Length; p++) s += " " + MergeBoss.Core.GameBalance.PathLengthPx(d.Paths[p]).ToString("0.00");
                Console.WriteLine(s);
            }
            return;
        }
        if (args.Length > 1 && args[1] == "start")
        {
            Sprite sb = StartArtV2.Backdrop(); Color32[] sp2 = sb.texture.Pixels; int sw = sb.texture.width, sh = sb.texture.height;
            var so = new byte[sw * sh * 4];
            for (int y = 0; y < sh; y++) for (int x = 0; x < sw; x++) { Color32 p = sp2[y * sw + x]; int q = ((sh - 1 - y) * sw + x) * 4; so[q] = p.r; so[q + 1] = p.g; so[q + 2] = p.b; so[q + 3] = 255; }
            WritePng(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "start_bg.png")), sw, sh, so);
            return;
        }
        if (args.Length > 1 && args[1] == "trans")
        {
            int th = int.Parse(args[0]);
            Func<int, Sprite>[] fs = { TransitionArt.Sky, TransitionArt.Hills, TransitionArt.Trees, TransitionArt.Road, TransitionArt.Clouds, TransitionArt.Props, TransitionArt.Far };
            string[] nm = { "sky", "hills", "trees", "road", "clouds", "props", "far" };
            int tw = 0, thh = 0; var lay = new Color32[7][]; var lw = new int[7]; var lh = new int[7];
            for (int i = 0; i < 7; i++) { Sprite s = fs[i](th); lay[i] = s.texture.Pixels; lw[i] = s.texture.width; lh[i] = s.texture.height; tw += lw[i] + 6; if (lh[i] > thh) thh = lh[i]; }
            var oo = new byte[tw * thh * 4]; for (int i = 0; i < oo.Length; i += 4) { oo[i] = 90; oo[i + 1] = 200; oo[i + 2] = 90; oo[i + 3] = 255; }
            int ox0 = 0;
            for (int i = 0; i < 7; i++)
            {
                for (int y = 0; y < lh[i]; y++) for (int x = 0; x < lw[i]; x++)
                {
                    Color32 p = lay[i][y * lw[i] + x]; int q = (((lh[i] - 1 - y)) * tw + ox0 + x) * 4;
                    float a = p.a / 255f; oo[q] = (byte)(p.r * a + oo[q] * (1 - a)); oo[q + 1] = (byte)(p.g * a + oo[q + 1] * (1 - a)); oo[q + 2] = (byte)(p.b * a + oo[q + 2] * (1 - a));
                }
                ox0 += lw[i] + 6;
            }
            WritePng(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "trans_" + th + ".png")), tw, thh, oo);
            Console.WriteLine(string.Join(",", lw) + " / " + string.Join(",", lh));
            return;
        }
        if (args.Length > 1 && args[1] == "river")
        {
            int sc = int.Parse(args[0]);
            Sprite sp0 = MapPixelArt.GenerateMap(2);
            Color32[] p0 = sp0.texture.Pixels;
            int cw = MapPixelArt.MapW, ch = 64;
            var o = new byte[cw * sc * ch * sc * 4];
            for (int y = 0; y < ch; y++)
                for (int x = 0; x < cw; x++)
                {
                    Color32 p = p0[(MapPixelArt.MapH - 1 - y) * cw + x];
                    for (int sy = 0; sy < sc; sy++) for (int sx = 0; sx < sc; sx++) { int q = ((y * sc + sy) * cw * sc + x * sc + sx) * 4; o[q] = p.r; o[q + 1] = p.g; o[q + 2] = p.b; o[q + 3] = 255; }
                }
            WritePng(Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "river.png")), cw * sc, ch * sc, o);
            return;
        }
        int scale = args.Length > 0 ? int.Parse(args[0]) : 2;
        int W = MapPixelArt.MapW, H = MapPixelArt.MapH;
        int cols = 5, gap = 8;
        int OW = cols * (W * scale + gap), OH = H * scale;
        var img = new byte[OW * OH * 4];
        for (int i = 0; i < OW * OH; i++) { img[i * 4] = 30; img[i * 4 + 1] = 30; img[i * 4 + 2] = 36; img[i * 4 + 3] = 255; }
        int mapBase = args.Length > 1 && args[1] == "ice" ? 5 : (args.Length > 1 && args[1] == "sand" ? 10 : (args.Length > 1 && args[1] == "lava" ? 15 : 0));
        for (int m = 1; m <= 5; m++)
        {
            Sprite sp = MapPixelArt.GenerateMap(m + mapBase);
            Color32[] px = sp.texture.Pixels;
            if (args.Length > 2 && args[2] == "paths")
            {
                var mdef = MergeBoss.Core.GameBalance.GetMapDef(m + mapBase);
                for (int pth = 0; pth < mdef.Paths.Length; pth++)
                {
                    float[] sx, sy;
                    MergeBoss.Core.GameBalance.SampleSmoothPath(mdef.Paths[pth], 16, out sx, out sy);
                    for (int k = 0; k < sx.Length; k++)
                    {
                        int qx = (int)(sx[k] * W), qy = (int)(sy[k] * H);
                        for (int ddx = -1; ddx <= 1; ddx++) for (int ddy = -1; ddy <= 1; ddy++)
                        { int xx = qx + ddx, yy = qy + ddy; if (xx >= 0 && yy >= 0 && xx < W && yy < H) px[yy * W + xx] = pth == 0 ? new Color32(255, 0, 255, 255) : new Color32(255, 140, 0, 255); }
                    }
                }
            }
            int ox = (m - 1) * (W * scale + gap);
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    Color32 p = px[y * W + x];
                    for (int sy = 0; sy < scale; sy++)
                        for (int sx = 0; sx < scale; sx++)
                        {
                            int o = (((H - 1 - y) * scale + sy) * OW + ox + x * scale + sx) * 4;
                            img[o] = p.r; img[o + 1] = p.g; img[o + 2] = p.b; img[o + 3] = 255;
                        }
                }
            // khung o dat (ban kinh the hien o 120x110 man hinh => ~40x37 px anh)
            MapDef def = GameBalance.GetMapDef(m);
            foreach (var a in def.SlotAnchors)
            {
                int cx = (int)(a[0] * W * scale) + ox, cy = (int)((1f - a[1]) * H * scale);
                int hw = 20 * scale, hh = 18 * scale;
                for (int dx = -hw; dx <= hw; dx++) foreach (int dy in new[] { -hh, hh }) Put(img, OW, OH, cx + dx, cy + dy);
                for (int dy = -hh; dy <= hh; dy++) foreach (int dx in new[] { -hw, hw }) Put(img, OW, OH, cx + dx, cy + dy);
            }
        }
        string outPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "..", "maps_meadow.png"));
        WritePng(outPath, OW, OH, img);
        Console.WriteLine("wrote " + outPath);
    }
    static void Put(byte[] img, int W, int H, int x, int y)
    {
        if (x < 0 || y < 0 || x >= W || y >= H) return;
        int o = (y * W + x) * 4; img[o] = 255; img[o + 1] = 40; img[o + 2] = 40; img[o + 3] = 255;
    }
}
