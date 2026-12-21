using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

static class Program
{
    public static int W, H;
    public static byte[] Load(string path)
    {
        var dec = BitmapDecoder.Create(new Uri(Path.GetFullPath(path)), BitmapCreateOptions.None, BitmapCacheOption.OnLoad);
        var fr = new FormatConvertedBitmap(dec.Frames[0], PixelFormats.Bgra32, null, 0);
        W = fr.PixelWidth; H = fr.PixelHeight;
        var buf = new byte[W * H * 4];
        fr.CopyPixels(buf, W * 4, 0);
        return buf;
    }
    public static void Save(string path, int w, int h, byte[] bgra)
    {
        var bmp = BitmapSource.Create(w, h, 96, 96, PixelFormats.Bgra32, null, bgra, w * 4);
        var enc = new PngBitmapEncoder(); enc.Frames.Add(BitmapFrame.Create(bmp));
        using (var fs = new FileStream(path, FileMode.Create)) enc.Save(fs);
    }
    static void Main(string[] args)
    {
        string dir = args[0];
        if (args.Length > 1 && args[1] == "zoom")
        {
            for (int i = 1; i <= 5; i++)
            {
                var src = Load(Path.Combine(dir, i + ".png")); int w = W, h = H, k = 2;
                var o = new byte[w * k * h * k * 4];
                for (int y = 0; y < h * k; y++) for (int x = 0; x < w * k; x++) Array.Copy(src, ((y / k) * w + (x / k)) * 4, o, (y * w * k + x) * 4, 4);
                Save(Path.Combine(dir, "zoom" + i + ".png"), w * k, h * k, o);
            }
            return;
        }
        if (args.Length > 1 && args[1] == "paths") { Paths.Run(dir); return; }
        if (args.Length > 1 && args[1] == "analyze") { Console.SetOut(new StreamWriter(Path.Combine(dir, "analysis.txt")) { AutoFlush = true }); Analyze.Run(dir); return; }
        for (int i = 1; i <= 5; i++)
        {
            var px = Load(Path.Combine(dir, i + ".png"));
            Console.WriteLine(i + ": " + W + "x" + H);
            // mat na duong: vang cat
            var mask = new byte[W * H * 4];
            for (int p = 0; p < W * H; p++)
            {
                int b = px[p * 4], g = px[p * 4 + 1], r = px[p * 4 + 2];
                bool road = r > 215 && g > 185 && b < 170 && r - b > 60 && (r - g) < 45;
                byte v = (byte)(road ? 255 : 0);
                mask[p * 4] = v; mask[p * 4 + 1] = v; mask[p * 4 + 2] = v; mask[p * 4 + 3] = 255;
            }
            Save(Path.Combine(dir, "mask" + i + ".png"), W, H, mask);
        }
    }
}
