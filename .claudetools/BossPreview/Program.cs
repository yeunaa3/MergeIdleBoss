using System;
using System.IO;
using System.IO.Compression;
using MergeBoss.EditorTools;
using UnityEngine;

static class Program
{
    static uint[] _crcTable;
    static uint Crc(byte[] data, int off, int len, uint crc = 0xffffffff)
    {
        if (_crcTable == null)
        {
            _crcTable = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++) c = (c & 1) != 0 ? 0xedb88320u ^ (c >> 1) : c >> 1;
                _crcTable[n] = c;
            }
        }
        for (int i = 0; i < len; i++) crc = _crcTable[(crc ^ data[off + i]) & 0xff] ^ (crc >> 8);
        return crc;
    }

    static void Chunk(Stream s, string type, byte[] data)
    {
        byte[] len = BitConverter.GetBytes(data.Length); Array.Reverse(len); s.Write(len, 0, 4);
        byte[] td = new byte[4 + data.Length];
        for (int i = 0; i < 4; i++) td[i] = (byte)type[i];
        Array.Copy(data, 0, td, 4, data.Length);
        s.Write(td, 0, td.Length);
        byte[] crc = BitConverter.GetBytes(Crc(td, 0, td.Length) ^ 0xffffffff); Array.Reverse(crc); s.Write(crc, 0, 4);
    }

    static void WritePng(string path, int w, int h, byte[] rgba)
    {
        using (var fs = new FileStream(path, FileMode.Create))
        {
            fs.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, 0, 8);
            var ihdr = new MemoryStream();
            byte[] bw = BitConverter.GetBytes(w); Array.Reverse(bw); ihdr.Write(bw, 0, 4);
            byte[] bh = BitConverter.GetBytes(h); Array.Reverse(bh); ihdr.Write(bh, 0, 4);
            ihdr.Write(new byte[] { 8, 6, 0, 0, 0 }, 0, 5);
            Chunk(fs, "IHDR", ihdr.ToArray());
            var raw = new MemoryStream();
            for (int y = 0; y < h; y++)
            {
                raw.WriteByte(0);
                raw.Write(rgba, y * w * 4, w * 4);
            }
            var comp = new MemoryStream();
            using (var z = new ZLibStream(comp, CompressionLevel.Fastest, true)) { var r = raw.ToArray(); z.Write(r, 0, r.Length); }
            Chunk(fs, "IDAT", comp.ToArray());
            Chunk(fs, "IEND", new byte[0]);
        }
    }

    static void Main(string[] args)
    {
        int scale = 3;
        // cot: [frame, back]
        int[] frames = { 0, 1, 5, 6 };
        bool[] backs = { false, false, false, false };
        int cols = frames.Length + 1;
        int cell = 96 * scale;
        int W = cols * cell, H = 5 * cell;
        var img = new byte[W * H * 4];
        // nen xanh la dam
        for (int i = 0; i < W * H; i++) { img[i * 4] = 70; img[i * 4 + 1] = 96; img[i * 4 + 2] = 70; img[i * 4 + 3] = 255; }
        int only = args.Length > 0 ? int.Parse(args[0]) : -1;
        for (int b = 0; b < 5; b++)
        {
            if (only >= 0 && b != only) continue;
            for (int c = 0; c < cols; c++)
            {
                bool back = c == frames.Length;
                int fr = back ? 0 : frames[c];
                Sprite sp = BossIsoArt.GenerateBossFrame(b, fr, back);
                Color32[] px = sp.texture.Pixels;
                for (int y = 0; y < 96; y++)
                    for (int x = 0; x < 96; x++)
                    {
                        Color32 p = px[y * 96 + x];
                        if (p.a == 0) continue;
                        for (int sy = 0; sy < scale; sy++)
                            for (int sx = 0; sx < scale; sx++)
                            {
                                int X = c * cell + x * scale + sx;
                                int Y = b * cell + (95 - y) * scale + sy;
                                int o = (Y * W + X) * 4;
                                float a = p.a / 255f;
                                img[o] = (byte)(img[o] * (1 - a) + p.r * a);
                                img[o + 1] = (byte)(img[o + 1] * (1 - a) + p.g * a);
                                img[o + 2] = (byte)(img[o + 2] * (1 - a) + p.b * a);
                            }
                    }
            }
        }
        string outPath = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "boss_sheet.png");
        outPath = Path.GetFullPath(outPath);
        WritePng(outPath, W, H, img);
        Console.WriteLine("wrote " + outPath);
    }
}
