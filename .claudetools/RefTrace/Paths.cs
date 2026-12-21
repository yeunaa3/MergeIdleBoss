using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

static class Paths
{
    static int Nb(bool[] m, int W, int x, int y)
    {
        int n = 0;
        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) if ((dx != 0 || dy != 0) && m[(y + dy) * W + x + dx]) n++;
        return n;
    }

    static void Prune(bool[] sk, int W, int H, int minLen)
    {
        for (int pass = 0; pass < 4; pass++)
        {
            var ends = new List<int>();
            for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) if (sk[y * W + x] && Nb(sk, W, x, y) == 1) ends.Add(y * W + x);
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
                    if (cnt >= 2 || Nb(sk, W, next % W, next / W) >= 3) { junction = cnt >= 1 && (cnt >= 2 || Nb(sk, W, next % W, next / W) >= 3); break; }
                    prev = cur; cur = next;
                }
                if (junction && trail.Count < minLen) foreach (int t in trail) sk[t] = false;
            }
        }
    }

    static List<double[]> Simplify(List<int[]> pts, double tol)
    {
        var keep = new bool[pts.Count]; keep[0] = keep[pts.Count - 1] = true;
        var st = new Stack<int[]>(); st.Push(new[] { 0, pts.Count - 1 });
        while (st.Count > 0)
        {
            var r = st.Pop(); int a = r[0], b = r[1]; double md = 0; int mi = -1;
            for (int i = a + 1; i < b; i++)
            {
                double dx = pts[b][0] - pts[a][0], dy = pts[b][1] - pts[a][1], l = Math.Sqrt(dx * dx + dy * dy);
                double d = l < 1e-6 ? 0 : Math.Abs(dy * (pts[i][0] - pts[a][0]) - dx * (pts[i][1] - pts[a][1])) / l;
                if (d > md) { md = d; mi = i; }
            }
            if (md > tol && mi > 0) { keep[mi] = true; st.Push(new[] { a, mi }); st.Push(new[] { mi, b }); }
        }
        var res = new List<double[]>();
        for (int i = 0; i < pts.Count; i++) if (keep[i]) res.Add(new double[] { pts[i][0], pts[i][1] });
        return res;
    }

    public static void Run(string dir)
    {
        var cfg = new Dictionary<int, List<int[]>>(); // map -> [sx,sy,ex,ey]
        foreach (var line in File.ReadAllLines(Path.Combine(dir, "paths.txt")))
        {
            var t = line.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
            if (t.Length < 5) continue; int m = int.Parse(t[0]);
            if (!cfg.ContainsKey(m)) cfg[m] = new List<int[]>();
            cfg[m].Add(new[] { int.Parse(t[1]), int.Parse(t[2]), int.Parse(t[3]), int.Parse(t[4]) });
        }
        var sbAll = new StringBuilder();
        for (int i = 1; i <= 5; i++)
        {
            var px = Program.Load(Path.Combine(dir, i + ".png"));
            int W = Program.W, H = Program.H;
            var road = new bool[W * H];
            for (int p = 0; p < W * H; p++)
            {
                int b = px[p * 4], g = px[p * 4 + 1], r = px[p * 4 + 2];
                road[p] = r > 215 && g > 185 && b < 170 && r - b > 60 && (r - g) < 45;
            }
            int[] lab; var comps = Analyze.Components(road, W, H, out lab);
            var big = new bool[W * H];
            for (int p = 0; p < W * H; p++) { int l = lab[p]; if (l > 0 && comps[l - 1].Area > 6000) big[p] = true; }
            var sk = (bool[])big.Clone(); Analyze.Thin(sk, W, H); Prune(sk, W, H, 22);

            var ends = new List<string>();
            for (int y = 1; y < H - 1; y++) for (int x = 1; x < W - 1; x++) if (sk[y * W + x] && Nb(sk, W, x, y) == 1) ends.Add("(" + x + "," + y + ")");
            sbAll.AppendLine("map " + i + " pruned endpoints: " + string.Join(" ", ends));

            var o = new byte[W * H * 4];
            for (int p = 0; p < W * H; p++) { byte v = (byte)(big[p] ? 90 : 0); o[p * 4] = v; o[p * 4 + 1] = v; o[p * 4 + 2] = v; o[p * 4 + 3] = 255; if (sk[p]) { o[p * 4] = 0; o[p * 4 + 1] = 0; o[p * 4 + 2] = 255; } }

            if (cfg.ContainsKey(i))
            {
                int pi = 0;
                foreach (var c in cfg[i])
                {
                    int s = Snap(sk, W, H, c[0], c[1]), e = Snap(sk, W, H, c[2], c[3]);
                    var prev = new int[W * H]; for (int k = 0; k < prev.Length; k++) prev[k] = -2;
                    var q = new Queue<int>(); q.Enqueue(s); prev[s] = -1;
                    while (q.Count > 0 && prev[e] == -2)
                    {
                        int cur = q.Dequeue(); int cx = cur % W, cy = cur / W;
                        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++)
                        {
                            int nx = cx + dx, ny = cy + dy; if (nx < 0 || ny < 0 || nx >= W || ny >= H) continue;
                            int nq = ny * W + nx; if (sk[nq] && prev[nq] == -2) { prev[nq] = cur; q.Enqueue(nq); }
                        }
                    }
                    if (prev[e] == -2) { sbAll.AppendLine("map " + i + " path " + pi + ": NOT CONNECTED"); continue; }
                    var list = new List<int[]>();
                    for (int cur = e; cur != -1; cur = prev[cur]) list.Add(new[] { cur % W, cur / W });
                    list.Reverse();
                    foreach (var pt in list) { int pp = pt[1] * W + pt[0]; o[pp * 4] = 0; o[pp * 4 + 1] = (byte)(pi == 0 ? 255 : 160); o[pp * 4 + 2] = 0; }
                    var simp = Simplify(list, 3.5);
                    var sb = new StringBuilder();
                    foreach (var d in simp) sb.Append("R(" + d[0] + ", " + d[1] + "), ");
                    sbAll.AppendLine("map " + i + " path " + pi + ": " + sb);
                    pi++;
                }
            }
            Program.Save(Path.Combine(dir, "paths" + i + ".png"), W, H, o);
        }
        File.WriteAllText(Path.Combine(dir, "paths_out.txt"), sbAll.ToString());
    }

    static int Snap(bool[] sk, int W, int H, int x, int y)
    {
        int best = -1; double bd = 1e9;
        for (int yy = 0; yy < H; yy++) for (int xx = 0; xx < W; xx++) if (sk[yy * W + xx]) { double d = (xx - x) * (xx - x) + (yy - y) * (yy - y); if (d < bd) { bd = d; best = yy * W + xx; } }
        return best;
    }
}
