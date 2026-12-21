using System;
using System.Collections.Generic;
using System.IO;

static class Analyze
{
    public struct Blob { public int Area, MinX, MinY, MaxX, MaxY; public double Cx, Cy; }

    public static List<Blob> Components(bool[] m, int W, int H, out int[] label)
    {
        label = new int[W * H];
        var res = new List<Blob>();
        var stack = new Stack<int>();
        int id = 0;
        for (int s = 0; s < W * H; s++)
        {
            if (!m[s] || label[s] != 0) continue;
            id++;
            var b = new Blob { MinX = W, MinY = H, MaxX = 0, MaxY = 0 };
            double sx = 0, sy = 0;
            stack.Push(s); label[s] = id;
            while (stack.Count > 0)
            {
                int p = stack.Pop(); int x = p % W, y = p / W;
                b.Area++; sx += x; sy += y;
                if (x < b.MinX) b.MinX = x; if (x > b.MaxX) b.MaxX = x; if (y < b.MinY) b.MinY = y; if (y > b.MaxY) b.MaxY = y;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = x + dx, ny = y + dy; if (nx < 0 || ny < 0 || nx >= W || ny >= H) continue;
                    int q = ny * W + nx; if (m[q] && label[q] == 0) { label[q] = id; stack.Push(q); }
                }
            }
            b.Cx = sx / b.Area; b.Cy = sy / b.Area; res.Add(b);
        }
        return res;
    }

    // Zhang-Suen
    public static void Thin(bool[] m, int W, int H)
    {
        bool changed = true;
        var del = new List<int>();
        while (changed)
        {
            changed = false;
            for (int step = 0; step < 2; step++)
            {
                del.Clear();
                for (int y = 1; y < H - 1; y++)
                    for (int x = 1; x < W - 1; x++)
                    {
                        if (!m[y * W + x]) continue;
                        bool p2 = m[(y - 1) * W + x], p3 = m[(y - 1) * W + x + 1], p4 = m[y * W + x + 1], p5 = m[(y + 1) * W + x + 1];
                        bool p6 = m[(y + 1) * W + x], p7 = m[(y + 1) * W + x - 1], p8 = m[y * W + x - 1], p9 = m[(y - 1) * W + x - 1];
                        int B = (p2 ? 1 : 0) + (p3 ? 1 : 0) + (p4 ? 1 : 0) + (p5 ? 1 : 0) + (p6 ? 1 : 0) + (p7 ? 1 : 0) + (p8 ? 1 : 0) + (p9 ? 1 : 0);
                        if (B < 2 || B > 6) continue;
                        int A = 0; bool[] seq = { p2, p3, p4, p5, p6, p7, p8, p9, p2 };
                        for (int k = 0; k < 8; k++) if (!seq[k] && seq[k + 1]) A++;
                        if (A != 1) continue;
                        if (step == 0) { if ((p2 && p4 && p6) || (p4 && p6 && p8)) continue; }
                        else { if ((p2 && p4 && p8) || (p2 && p6 && p8)) continue; }
                        del.Add(y * W + x);
                    }
                foreach (int d in del) m[d] = false;
                if (del.Count > 0) changed = true;
            }
        }
    }

    public static void Run(string dir)
    {
        for (int i = 1; i <= 5; i++)
        {
            var px = Program.Load(Path.Combine(dir, i + ".png"));
            int W = Program.W, H = Program.H;
            var road = new bool[W * H]; var blue = new bool[W * H];
            for (int p = 0; p < W * H; p++)
            {
                int b = px[p * 4], g = px[p * 4 + 1], r = px[p * 4 + 2];
                road[p] = r > 215 && g > 185 && b < 170 && r - b > 60 && (r - g) < 45;
                blue[p] = b > 170 && r < 110 && b - r > 80;
            }
            int[] lab;
            var comps = Components(road, W, H, out lab);
            Console.WriteLine("=== map " + i + " ===");
            var big = new bool[W * H];
            for (int p = 0; p < W * H; p++) { int l = lab[p]; if (l > 0 && comps[l - 1].Area > 6000) big[p] = true; }
            Console.WriteLine("pads/blobs (area 120..2500):");
            foreach (var c in comps)
                if (c.Area >= 120 && c.Area <= 2500 && c.MinY > 40)
                    Console.WriteLine("  c=(" + (int)c.Cx + "," + (int)c.Cy + ") area=" + c.Area + " bbox " + (c.MaxX - c.MinX + 1) + "x" + (c.MaxY - c.MinY + 1));
            int[] bl; var bc = Components(blue, W, H, out bl);
            Console.WriteLine("flags (blue blobs area>25):");
            foreach (var c in bc) if (c.Area > 25 && c.Cy > 50) Console.WriteLine("  c=(" + (int)c.Cx + "," + (int)c.Cy + ") area=" + c.Area);

            // xuong duong: lap day lo nho roi lam manh
            var sk = (bool[])big.Clone();
            Thin(sk, W, H);
            // diem dau/cuoi
            Console.WriteLine("skeleton endpoints:");
            for (int y = 1; y < H - 1; y++)
                for (int x = 1; x < W - 1; x++)
                {
                    if (!sk[y * W + x]) continue;
                    int n = 0;
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if ((dx != 0 || dy != 0) && sk[(y + dy) * W + x + dx]) n++;
                    if (n == 1) Console.WriteLine("  (" + x + "," + y + ")");
                }
            // luu anh xuong (do) tren mat na
            var o = new byte[W * H * 4];
            for (int p = 0; p < W * H; p++)
            {
                byte v = (byte)(big[p] ? 120 : 0);
                o[p * 4] = v; o[p * 4 + 1] = v; o[p * 4 + 2] = v; o[p * 4 + 3] = 255;
                if (sk[p]) { o[p * 4] = 0; o[p * 4 + 1] = 0; o[p * 4 + 2] = 255; }
            }
            Program.Save(Path.Combine(dir, "skel" + i + ".png"), W, H, o);
            // luu skeleton thanh text de buoc sau
            var sb = new System.Text.StringBuilder();
            for (int p = 0; p < W * H; p++) if (sk[p]) sb.Append(p % W).Append(',').Append(p / W).Append('\n');
            File.WriteAllText(Path.Combine(dir, "skel" + i + ".txt"), sb.ToString());
        }
    }
}
