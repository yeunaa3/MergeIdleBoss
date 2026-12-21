using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Windows;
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

    static bool IsRoad(int r, int g, int b)
    {
        // duong cat KEM (255,236,162); vien/nen cam sam hon nen khong lot vao
        return r >= 238 && g >= 220 && b >= 120 && b <= 208 && r - b >= 40;
    }

    static bool[] Dilate(bool[] m, int r)
    {
        var o = new bool[W * H];
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            bool v = false;
            for (int dy = -r; dy <= r && !v; dy++) for (int dx = -r; dx <= r; dx++)
            { int nx = x + dx, ny = y + dy; if (nx >= 0 && ny >= 0 && nx < W && ny < H && m[ny * W + nx]) { v = true; break; } }
            o[y * W + x] = v;
        }
        return o;
    }
    static bool[] Erode(bool[] m, int r)
    {
        var inv = new bool[W * H]; for (int i = 0; i < inv.Length; i++) inv[i] = !m[i];
        var d = Dilate(inv, r); for (int i = 0; i < d.Length; i++) d[i] = !d[i]; return d;
    }

    static int[] Label(bool[] m, out List<int> areas)
    {
        var lab = new int[W * H]; areas = new List<int>(); int n = 0;
        for (int s = 0; s < W * H; s++)
        {
            if (!m[s] || lab[s] != 0) continue;
            n++; int cnt = 0; var q = new Queue<int>(); q.Enqueue(s); lab[s] = n;
            while (q.Count > 0)
            {
                int c = q.Dequeue(); cnt++; int cx = c % W, cy = c / W;
                for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                {
                    int nx = cx + dx, ny = cy + dy; if (nx < 0 || ny < 0 || nx >= W || ny >= H) continue;
                    int nq = ny * W + nx; if (m[nq] && lab[nq] == 0) { lab[nq] = n; q.Enqueue(nq); }
                }
            }
            areas.Add(cnt);
        }
        return lab;
    }

    static void Thin(bool[] m)
    {
        bool changed = true;
        var del = new List<int>();
        while (changed)
        {
            changed = false;
            for (int pass = 0; pass < 2; pass++)
            {
                del.Clear();
                for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++)
                {
                    if (!m[y * W + x]) continue;
                    bool p2 = m[(y - 1) * W + x], p3 = m[(y - 1) * W + x + 1], p4 = m[y * W + x + 1], p5 = m[(y + 1) * W + x + 1];
                    bool p6 = m[(y + 1) * W + x], p7 = m[(y + 1) * W + x - 1], p8 = m[y * W + x - 1], p9 = m[(y - 1) * W + x - 1];
                    int B = (p2 ? 1 : 0) + (p3 ? 1 : 0) + (p4 ? 1 : 0) + (p5 ? 1 : 0) + (p6 ? 1 : 0) + (p7 ? 1 : 0) + (p8 ? 1 : 0) + (p9 ? 1 : 0);
                    if (B < 2 || B > 6) continue;
                    bool[] s = { p2, p3, p4, p5, p6, p7, p8, p9, p2 };
                    int A = 0; for (int k = 0; k < 8; k++) if (!s[k] && s[k + 1]) A++;
                    if (A != 1) continue;
                    if (pass == 0) { if ((p2 && p4 && p6) || (p4 && p6 && p8)) continue; }
                    else { if ((p2 && p4 && p8) || (p2 && p6 && p8)) continue; }
                    del.Add(y * W + x);
                }
                foreach (int d in del) m[d] = false;
                if (del.Count > 0) changed = true;
            }
        }
    }

    static int Nb(bool[] m, int x, int y)
    {
        int n = 0;
        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if ((dx != 0 || dy != 0) && m[(y + dy) * W + x + dx]) n++;
        return n;
    }

    static void Prune(bool[] sk, int minLen)
    {
        for (int pass = 0; pass < 5; pass++)
        {
            var ends = new List<int>();
            for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) if (sk[y * W + x] && Nb(sk, x, y) == 1) ends.Add(y * W + x);
            foreach (int e in ends)
            {
                var trail = new List<int>(); int cur = e, prev = -1; bool junction = false;
                while (trail.Count < minLen)
                {
                    trail.Add(cur);
                    int cx = cur % W, cy = cur / W, next = -1, cnt = 0;
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue; int q = (cy + dy) * W + cx + dx;
                        if (sk[q] && q != prev && !trail.Contains(q)) { cnt++; next = q; }
                    }
                    if (cnt == 0) break;
                    if (cnt >= 2 || Nb(sk, next % W, next / W) >= 3) { junction = true; break; }
                    prev = cur; cur = next;
                }
                if (junction && trail.Count < minLen) foreach (int t in trail) sk[t] = false;
            }
        }
    }

    static int Snap(bool[] sk, int x, int y)
    {
        int best = -1; double bd = 1e18;
        for (int p = 0; p < W * H; p++) if (sk[p]) { double d = Math.Pow(p % W - x, 2) + Math.Pow(p / W - y, 2); if (d < bd) { bd = d; best = p; } }
        return best;
    }

    static void EmitGrid(int map, byte[] px, bool[] big, StringBuilder sb)
    {
        const int C = 2;
        int gw = W / C, gh = H / C;   // 230 x 180
        var st = new int[gw * gh];
        for (int gy = 0; gy < gh; gy++) for (int gx = 0; gx < gw; gx++)
        {
            int cx = gx * C + 1, cy = gy * C + 1;
            if (!big[cy * W + cx]) { st[gy * gw + gx] = 0; continue; }
            st[gy * gw + gx] = 1;
        }
        var run = new StringBuilder();
        int cur = st[0], cnt = 0;
        for (int k = 0; k < st.Length; k++)
        {
            if (st[k] == cur) cnt++;
            else { run.Append(cur).Append('x').Append(cnt).Append(';'); cur = st[k]; cnt = 1; }
        }
        run.Append(cur).Append('x').Append(cnt);
        sb.AppendLine("            \"" + run + "\",   // map " + (map + 10));
    }

    // Bien duong 4-lien-thong thanh da giac TRUC (ngang/doc) nhu duong cua map co, roi bo tron goc bang 2 diem canh goc
    static List<int[]> Ortho(List<int[]> L, int tol, int minRun, double cornerR)
    {
        var runs = new List<int[]>();   // { horiz(1/0), startIdx, endIdx }
        int i = 0;
        while (i < L.Count - 1)
        {
            int jh = i, minY = L[i][1], maxY = L[i][1];
            for (int k = i; k < L.Count; k++) { minY = Math.Min(minY, L[k][1]); maxY = Math.Max(maxY, L[k][1]); if (maxY - minY > tol) break; jh = k; }
            int jv = i, minX = L[i][0], maxX = L[i][0];
            for (int k = i; k < L.Count; k++) { minX = Math.Min(minX, L[k][0]); maxX = Math.Max(maxX, L[k][0]); if (maxX - minX > tol) break; jv = k; }
            int extH = Math.Abs(L[jh][0] - L[i][0]), extV = Math.Abs(L[jv][1] - L[i][1]);
            bool horiz = extH >= extV;
            int j = horiz ? jh : jv;
            if (j <= i) j = i + 1;
            runs.Add(new[] { horiz ? 1 : 0, i, j });
            i = j;
        }
        // gop doan qua ngan
        bool changed = true;
        while (changed && runs.Count > 2)
        {
            changed = false;
            for (int r = 1; r < runs.Count - 1; r++)
            {
                int len = runs[r][0] == 1 ? Math.Abs(L[runs[r][2]][0] - L[runs[r][1]][0]) : Math.Abs(L[runs[r][2]][1] - L[runs[r][1]][1]);
                if (len < minRun && runs[r - 1][0] == runs[r + 1][0])
                {
                    runs[r - 1][2] = runs[r + 1][2];
                    runs.RemoveRange(r, 2);
                    changed = true; break;
                }
            }
            for (int r = 0; r + 1 < runs.Count; r++)
                if (runs[r][0] == runs[r + 1][0]) { runs[r][2] = runs[r + 1][2]; runs.RemoveAt(r + 1); changed = true; break; }
        }
        // toa do co dinh moi doan = trung vi
        var coord = new int[runs.Count];
        for (int r = 0; r < runs.Count; r++)
        {
            var vals = new List<int>();
            for (int k = runs[r][1]; k <= runs[r][2]; k++) vals.Add(runs[r][0] == 1 ? L[k][1] : L[k][0]);
            vals.Sort(); coord[r] = vals[vals.Count / 2];
        }
        var V = new List<int[]>();
        var a = L[0]; var z = L[L.Count - 1];
        V.Add(runs[0][0] == 1 ? new[] { a[0], coord[0] } : new[] { coord[0], a[1] });
        for (int r = 0; r + 1 < runs.Count; r++)
            V.Add(runs[r][0] == 1 ? new[] { coord[r + 1], coord[r] } : new[] { coord[r], coord[r + 1] });
        V.Add(runs[runs.Count - 1][0] == 1 ? new[] { z[0], coord[runs.Count - 1] } : new[] { coord[runs.Count - 1], z[1] });
        // bo tron goc: thay moi goc bang 2 diem lui ve 2 phia
        var outL = new List<int[]> { V[0] };
        for (int k = 1; k < V.Count - 1; k++)
        {
            var p0 = V[k - 1]; var p1 = V[k]; var p2 = V[k + 1];
            double l1 = Math.Sqrt(Math.Pow(p1[0] - p0[0], 2) + Math.Pow(p1[1] - p0[1], 2));
            double l2 = Math.Sqrt(Math.Pow(p2[0] - p1[0], 2) + Math.Pow(p2[1] - p1[1], 2));
            double r1 = Math.Min(cornerR, l1 * 0.4), r2 = Math.Min(cornerR, l2 * 0.4);
            if (l1 < 1 || l2 < 1) { outL.Add(p1); continue; }
            outL.Add(new[] { (int)Math.Round(p1[0] - (p1[0] - p0[0]) / l1 * r1), (int)Math.Round(p1[1] - (p1[1] - p0[1]) / l1 * r1) });
            outL.Add(new[] { (int)Math.Round(p1[0] + (p2[0] - p1[0]) / l2 * r2), (int)Math.Round(p1[1] + (p2[1] - p1[1]) / l2 * r2) });
        }
        outL.Add(V[V.Count - 1]);
        return outL;
    }

    static void DrawSplineK(byte[] o, int ow, int K, List<int[]> pts, byte[] bgr)
    {
        int n = pts.Count;
        for (int i = 0; i < n - 1; i++)
        {
            var p0 = pts[Math.Max(0, i - 1)]; var p1 = pts[i]; var p2 = pts[i + 1]; var p3 = pts[Math.Min(n - 1, i + 2)];
            int steps = Math.Max(24, (int)(Math.Sqrt(Math.Pow(p2[0] - p1[0], 2) + Math.Pow(p2[1] - p1[1], 2)) * 2.5));
            for (int s = 0; s <= steps; s++)
            {
                double t = s / (double)steps, t2 = t * t, t3 = t2 * t;
                double x = 0.5 * ((2 * p1[0]) + (-p0[0] + p2[0]) * t + (2 * p0[0] - 5 * p1[0] + 4 * p2[0] - p3[0]) * t2 + (-p0[0] + 3 * p1[0] - 3 * p2[0] + p3[0]) * t3);
                double y = 0.5 * ((2 * p1[1]) + (-p0[1] + p2[1]) * t + (2 * p0[1] - 5 * p1[1] + 4 * p2[1] - p3[1]) * t2 + (-p0[1] + 3 * p1[1] - 3 * p2[1] + p3[1]) * t3);
                int xi = (int)Math.Round(x * K), yi = (int)Math.Round(y * K);
                for (int dy = 0; dy <= 2; dy++) for (int dx = 0; dx <= 2; dx++)
                {
                    int xx = xi + dx - 1, yy = yi + dy - 1; if (xx < 0 || yy < 0 || xx >= ow || yy >= H * K) continue;
                    int pp = (yy * ow + xx) * 4; o[pp] = bgr[2]; o[pp + 1] = bgr[1]; o[pp + 2] = bgr[0];
                }
            }
        }
    }

    static void DrawSpline(byte[] o, List<int[]> pts, byte g)
    {
        int n = pts.Count;
        for (int i = 0; i < n - 1; i++)
        {
            var p0 = pts[Math.Max(0, i - 1)]; var p1 = pts[i]; var p2 = pts[i + 1]; var p3 = pts[Math.Min(n - 1, i + 2)];
            int steps = Math.Max(24, (int)(Math.Sqrt(Math.Pow(p2[0] - p1[0], 2) + Math.Pow(p2[1] - p1[1], 2)) * 1.5));
            for (int s = 0; s <= steps; s++)
            {
                double t = s / (double)steps, t2 = t * t, t3 = t2 * t;
                double x = 0.5 * ((2 * p1[0]) + (-p0[0] + p2[0]) * t + (2 * p0[0] - 5 * p1[0] + 4 * p2[0] - p3[0]) * t2 + (-p0[0] + 3 * p1[0] - 3 * p2[0] + p3[0]) * t3);
                double y = 0.5 * ((2 * p1[1]) + (-p0[1] + p2[1]) * t + (2 * p0[1] - 5 * p1[1] + 4 * p2[1] - p3[1]) * t2 + (-p0[1] + 3 * p1[1] - 3 * p2[1] + p3[1]) * t3);
                int xi = (int)Math.Round(x), yi = (int)Math.Round(y);
                for (int dy = 0; dy <= 1; dy++) for (int dx = 0; dx <= 1; dx++)
                {
                    int xx = xi + dx, yy = yi + dy; if (xx < 0 || yy < 0 || xx >= W || yy >= H) continue;
                    int pp = yy * W + xx; o[pp * 4] = 0; o[pp * 4 + 1] = g; o[pp * 4 + 2] = 0;
                }
            }
        }
    }

    static int SnapMask(bool[] m, int x, int y)
    {
        int best = -1; double bd = 1e18;
        for (int p = 0; p < W * H; p++) if (m[p]) { double d = Math.Pow(p % W - x, 2) + Math.Pow(p / W - y, 2); if (d < bd) { bd = d; best = p; } }
        return best;
    }

    static List<int[]> Simplify(List<int[]> pts, double eps)
    {
        if (pts.Count < 3) return pts;
        int idx = 0; double md = 0; var a = pts[0]; var b = pts[pts.Count - 1];
        for (int i = 1; i < pts.Count - 1; i++)
        {
            double d = DistSeg(pts[i], a, b); if (d > md) { md = d; idx = i; }
        }
        if (md > eps)
        {
            var l = Simplify(pts.GetRange(0, idx + 1), eps); var r = Simplify(pts.GetRange(idx, pts.Count - idx), eps);
            l.RemoveAt(l.Count - 1); l.AddRange(r); return l;
        }
        return new List<int[]> { a, b };
    }
    static double DistSeg(int[] p, int[] a, int[] b)
    {
        double dx = b[0] - a[0], dy = b[1] - a[1]; double l2 = dx * dx + dy * dy;
        if (l2 < 1e-9) return Math.Sqrt(Math.Pow(p[0] - a[0], 2) + Math.Pow(p[1] - a[1], 2));
        double t = Math.Max(0, Math.Min(1, ((p[0] - a[0]) * dx + (p[1] - a[1]) * dy) / l2));
        return Math.Sqrt(Math.Pow(p[0] - (a[0] + t * dx), 2) + Math.Pow(p[1] - (a[1] + t * dy), 2));
    }

    static Dictionary<int, List<int[]>> Cfg()
    {
        var c = new Dictionary<int, List<int[]>>();
        c[1] = new List<int[]> { new[] { 80, 55, 440, 198 }, new[] { 150, 65, 440, 198 } };
        // map 12: duong 2 = di tat qua cong (da tren -> hang dong phai)
        c[2] = new List<int[]> { new[] { 68, 113, 228, 66 }, new[] { 385, 240, 300, 248 } };
        // map 13: duong 2 qua 3 cap cong theo chieu kim dong ho
        c[3] = new List<int[]> { new[] { 385, 150, 355, 286 }, new[] { 138, 288, 96, 240, 90, 188 }, new[] { 160, 68, 405, 68 } };
        c[4] = new List<int[]> { new[] { 405, 70, 440, 238 }, new[] { 205, 160, 395, 158, 440, 238 } };
        // map 15: duong 2 = di tat qua cong (da tren -> hang dong)
        c[5] = new List<int[]> { new[] { 63, 69, 140, 70 }, new[] { 298, 262, 345, 288, 365, 270, 365, 165, 351, 113, 408, 113 } };
        return c;
    }

    static void Main(string[] args)
    {
        string dir = args[0];
        if (args.Length > 1 && args[1] == "comps")
        {
            for (int ci = 1; ci <= 5; ci++)
            {
                var cpx = Load(Path.Combine(dir, ci + ".png"));
                var cm = new bool[W * H];
                for (int p = 0; p < W * H; p++) cm[p] = IsRoad(cpx[p * 4 + 2], cpx[p * 4 + 1], cpx[p * 4]);
                int cr = args.Length > 2 ? int.Parse(args[2]) : 3;
                cm = Dilate(cm, cr); cm = Erode(cm, cr); cm = Erode(cm, 2); cm = Dilate(cm, 2);
                List<int> ar; var lb = Label(cm, out ar);
                Console.WriteLine("map " + ci + ":");
                for (int li = 1; li <= ar.Count; li++)
                {
                    if (ar[li - 1] < 1200) continue;
                    int x0 = 9999, y0 = 9999, x1 = -1, y1 = -1;
                    for (int p = 0; p < W * H; p++) if (lb[p] == li) { int px2 = p % W, py2 = p / W; x0 = Math.Min(x0, px2); x1 = Math.Max(x1, px2); y0 = Math.Min(y0, py2); y1 = Math.Max(y1, py2); }
                    Console.WriteLine("  comp " + li + ": area " + ar[li - 1] + " bbox x " + x0 + "-" + x1 + " y " + y0 + "-" + y1);
                }
            }
            return;
        }
        if (args.Length > 1 && args[1] == "samples")
        {
            var spx = Load(Path.Combine(dir, args.Length > 2 ? args[2] + ".png" : "1.png"));
            Console.WriteLine(W + "x" + H);
            if (args.Length > 3)
            {
                for (int a = 3; a < args.Length; a++) { var xy = args[a].Split(','); int qx = int.Parse(xy[0]), qy = int.Parse(xy[1]); int ii = (qy * W + qx) * 4; Console.WriteLine(args[a] + " R=" + spx[ii + 2] + " G=" + spx[ii + 1] + " B=" + spx[ii]); }
                return;
            }
            int[][] pts = { new[] { 70, 150 }, new[] { 120, 100 }, new[] { 250, 70 }, new[] { 200, 200 }, new[] { 330, 260 }, new[] { 60, 60 }, new[] { 20, 150 }, new[] { 400, 100 }, new[] { 270, 130 }, new[] { 125, 215 }, new[] { 300, 40 } };
            foreach (var q in pts) { int ii = (q[1] * W + q[0]) * 4; Console.WriteLine("(" + q[0] + "," + q[1] + ") R=" + spx[ii + 2] + " G=" + spx[ii + 1] + " B=" + spx[ii]); }
            return;
        }
        if (args.Length > 3 && args[1] == "probe")
        {
            // probe <map> x,y x,y ... : khoang cach (px anh mau) toi duong gan nhat
            var px0 = Load(Path.Combine(dir, args[2] + ".png"));
            var m0 = new bool[W * H];
            for (int p = 0; p < W * H; p++) m0[p] = IsRoad(px0[p * 4 + 2], px0[p * 4 + 1], px0[p * 4]);
            m0 = Dilate(m0, 3); m0 = Erode(m0, 3); m0 = Erode(m0, 2); m0 = Dilate(m0, 2);
            for (int a = 3; a < args.Length; a++)
            {
                var xy = args[a].Split(',');
                int qx = int.Parse(xy[0]), qy = int.Parse(xy[1]);
                double best = 1e9;
                for (int p = 0; p < W * H; p++) if (m0[p]) { double d = Math.Sqrt(Math.Pow(p % W - qx, 2) + Math.Pow(p / W - qy, 2)); if (d < best) best = d; }
                Console.WriteLine(args[a] + " -> " + best.ToString("0.0"));
            }
            return;
        }
        if (args.Length > 1 && args[1] == "grid")
        {
            // anh mau phong to 2x + luoi toa do moi 25px (dam moi 100px) de doc toa do duong
            for (int gi = 1; gi <= 5; gi++)
            {
                var src = Load(Path.Combine(dir, gi + ".png"));
                const int K = 2; int ow = W * K, oh = H * K;
                var o2 = new byte[ow * oh * 4];
                for (int y = 0; y < oh; y++) for (int x = 0; x < ow; x++) Array.Copy(src, ((y / K) * W + (x / K)) * 4, o2, (y * ow + x) * 4, 4);
                for (int gx = 0; gx < W; gx += 25)
                    for (int y = 0; y < oh; y++) { int x = gx * K; int pp = (y * ow + x) * 4; bool big2 = gx % 100 == 0; o2[pp] = 0; o2[pp + 1] = 0; o2[pp + 2] = (byte)(big2 ? 255 : 200); if (big2 && x + 1 < ow) { o2[pp + 4] = 0; o2[pp + 5] = 0; o2[pp + 6] = 255; } }
                for (int gy = 0; gy < H; gy += 25)
                    for (int x = 0; x < ow; x++) { int y = gy * K; int pp = (y * ow + x) * 4; bool big2 = gy % 100 == 0; o2[pp] = 0; o2[pp + 1] = 0; o2[pp + 2] = (byte)(big2 ? 255 : 200); if (big2 && y + 1 < oh) { int p2 = ((y + 1) * ow + x) * 4; o2[p2] = 0; o2[p2 + 1] = 0; o2[p2 + 2] = 255; } }
                Save(Path.Combine(dir, "grid" + gi + ".png"), ow, oh, o2);
            }
            return;
        }
        var sbAll = new StringBuilder();
        var gridSb = new StringBuilder();
        gridSb.AppendLine("// DU LIEU SINH TU DONG boi .claudetools/SandTrace (khong sua tay). Luoi 2px tren anh mau 460x360: 0 = cat/nen, 1 = duong cat kem.");
        gridSb.AppendLine("namespace MergeBoss.EditorTools\n{\n    public static partial class MapPixelArt\n    {\n        public const int SandCell = 2;\n        public const int SandGridW = " + 230 + ", SandGridH = " + 180 + ";\n        // moi chuoi: danh sach 'trang thai x so-lan' noi bang dau ';', doc theo hang tu tren xuong\n        static readonly string[] SandGrid =\n        {");
        var cfg = Cfg();
        for (int i = 1; i <= 5; i++)
        {
            var px = Load(Path.Combine(dir, i + ".png"));
            var m = new bool[W * H];
            for (int p = 0; p < W * H; p++) m[p] = IsRoad(px[p * 4 + 2], px[p * 4 + 1], px[p * 4]);
            m = Dilate(m, 3); m = Erode(m, 3);
            m = Erode(m, 2); m = Dilate(m, 2);
            List<int> areas; var lab = Label(m, out areas);
            var big = new bool[W * H];
            for (int p = 0; p < W * H; p++) { int l = lab[p]; if (l > 0 && areas[l - 1] > 2500) big[p] = true; }
            // lam mat na SACH cho viec ve: dong lo + cat rang cua (mep duong thang, goc bo tron nhu anh mau)
            var smooth = Erode(Dilate(big, 5), 5);
            smooth = Dilate(Erode(smooth, 5), 5);   // dong/mo nhe: mep tron deu, goc bo tron, KHONG cat mat chi tiet nho
            EmitGrid(i, px, smooth, gridSb);

            // Khoang cach toi bien (chamfer 2 luot)
            var dist = new float[W * H];
            for (int p = 0; p < W * H; p++) dist[p] = big[p] ? 1e6f : 0f;
            for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
            {
                int p = y * W + x; if (!big[p]) continue; float d = dist[p];
                if (x > 0) d = Math.Min(d, dist[p - 1] + 1f); if (y > 0) d = Math.Min(d, dist[p - W] + 1f);
                if (x > 0 && y > 0) d = Math.Min(d, dist[p - W - 1] + 1.414f); if (x < W - 1 && y > 0) d = Math.Min(d, dist[p - W + 1] + 1.414f);
                dist[p] = d;
            }
            for (int y = H - 1; y >= 0; y--) for (int x = W - 1; x >= 0; x--)
            {
                int p = y * W + x; if (!big[p]) continue; float d = dist[p];
                if (x < W - 1) d = Math.Min(d, dist[p + 1] + 1f); if (y < H - 1) d = Math.Min(d, dist[p + W] + 1f);
                if (x < W - 1 && y < H - 1) d = Math.Min(d, dist[p + W + 1] + 1.414f); if (x > 0 && y < H - 1) d = Math.Min(d, dist[p + W - 1] + 1.414f);
                dist[p] = d;
            }

            var o = new byte[W * H * 4];
            for (int p = 0; p < W * H; p++)
            {
                byte v = (byte)(smooth[p] ? 90 : 0);   // mat na duong SACH (giong anh paths1.png cua map co)
                o[p * 4] = v; o[p * 4 + 1] = v; o[p * 4 + 2] = v; o[p * 4 + 3] = 255;
            }

            byte[] refOv = null;
            int pi = 0;
            foreach (var c in cfg[i])
            {
                var list = new List<int[]>();
                bool failed = false;
                for (int seg = 0; seg + 3 < c.Length && !failed; seg += 2)
                {
                int s = SnapMask(big, c[seg], c[seg + 1]), e = SnapMask(big, c[seg + 2], c[seg + 3]);   // dung mat na THO (giu cac dai tuyet mong giua duong); c co the chua DIEM TRUNG GIAN
                // Dijkstra: re di giua duong (chi phi cao khi sat bien)
                var cost = new float[W * H]; for (int k = 0; k < cost.Length; k++) cost[k] = float.MaxValue;
                var prev = new int[W * H]; for (int k = 0; k < prev.Length; k++) prev[k] = -2;
                var pq = new SortedSet<(float, int)>(); cost[s] = 0; prev[s] = -1; pq.Add((0f, s));
                while (pq.Count > 0)
                {
                    var top = pq.Min; pq.Remove(top); int cur = top.Item2; if (cur == e) break;
                    int cx = cur % W, cy = cur / W;
                    for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                    {
                        if (dx == 0 && dy == 0) continue;
                        int nx = cx + dx, ny = cy + dy; if (nx < 0 || ny < 0 || nx >= W || ny >= H) continue;
                        int nq = ny * W + nx;
                        float step = (dx != 0 && dy != 0) ? 1.414f : 1f;
                        float dd = Math.Max(1f, dist[nq]);
                        float nc = cost[cur] + step * (big[nq] ? (1f + 4000f / (dd * dd)) : 400f);   // vung KHONG phai duong: rat dat (chi di khi bat buoc, vd khe ho nho giua 2 doan duong)   // ep di GIUA ngach manh hon (khong cat goc)
                        if (nc < cost[nq]) { pq.Remove((cost[nq], nq)); cost[nq] = nc; prev[nq] = cur; pq.Add((nc, nq)); }
                    }
                }
                if (prev[e] == -2) { failed = true; break; }
                var part = new List<int[]>();
                for (int cur = e; cur != -1; cur = prev[cur]) part.Add(new[] { cur % W, cur / W });
                part.Reverse();
                if (list.Count > 0) part.RemoveAt(0);
                list.AddRange(part);
                }
                if (failed) { sbAll.AppendLine("map " + i + " path " + pi + ": NOT CONNECTED"); pi++; continue; }
                list = Ortho(list, 3, 8, 10);
                DrawSpline(o, list, pi == 0 ? (byte)255 : (byte)170);   // duong cong Catmull-Rom noi lien nhu trong game
                if (refOv == null) { refOv = new byte[W * 2 * H * 2 * 4]; for (int y = 0; y < H * 2; y++) for (int x = 0; x < W * 2; x++) Array.Copy(px, ((y / 2) * W + (x / 2)) * 4, refOv, (y * W * 2 + x) * 4, 4); }
                DrawSplineK(refOv, W * 2, 2, list, pi == 0 ? new byte[] { 255, 0, 255 } : new byte[] { 0, 140, 255 });
                var simp = list;   // Ortho da la da giac gon (goc bo tron bang 2 diem)
                var sb = new StringBuilder();
                foreach (var d in simp) sb.Append("R(" + d[0] + ", " + d[1] + "), ");
                sbAll.AppendLine("map " + i + " path " + pi + ": " + sb);
                pi++;
            }
            Save(Path.Combine(dir, "sand_paths" + i + ".png"), W, H, o);
            if (refOv != null) Save(Path.Combine(dir, "pathref" + i + ".png"), W * 2, H * 2, refOv);
        }
        gridSb.AppendLine("        };\n    }\n}");
        File.WriteAllText(Path.Combine(dir, "MapPixelArt.SandData.cs"), gridSb.ToString());
        File.WriteAllText(Path.Combine(dir, "sand_paths.txt"), sbAll.ToString());
        Console.WriteLine(sbAll.ToString());
    }
}
