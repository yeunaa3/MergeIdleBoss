using System;
using System.IO;
using System.IO.Compression;
using MergeBoss.EditorTools;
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

    static void Main(string[] args)
    {
        int sc = args.Length > 0 ? int.Parse(args[0]) : 3;
        Sprite sp = ArenaArt.Backdrop();
        Color32[] p0 = sp.texture.Pixels;
        int w = sp.texture.width, h = sp.texture.height;
        var o = new byte[w * sc * h * sc * 4];
        for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                Color32 p = p0[(h - 1 - y) * w + x];
                for (int sy = 0; sy < sc; sy++) for (int sx = 0; sx < sc; sx++) { int q = ((y * sc + sy) * w * sc + x * sc + sx) * 4; o[q] = p.r; o[q + 1] = p.g; o[q + 2] = p.b; o[q + 3] = 255; }
            }
        string outPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "arena.png"));
        WritePng(outPath, w * sc, h * sc, o);
        Console.WriteLine("wrote " + outPath + " " + w + "x" + h);
    }
}
