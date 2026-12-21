using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MergeBoss.Core;

static class Program
{
    static void Main(string[] args)
    {
        var sb = new StringBuilder();
        double W = 1080, H = 1190;
        for (int m = 1; m <= 5; m++)
        {
            MapDef def = GameBalance.GetMapDef(m);
            for (int p = 0; p < def.Paths.Length; p++)
            {
                var path = def.Paths[p];
                int steps = 1000; double dt = 1.0 / steps;
                var sp = new double[steps];
                float px0, py0; GameBalance.EvaluateMapPath(path, 0, out px0, out py0);
                double total = 0;
                for (int i = 0; i < steps; i++)
                {
                    float x1, y1, x2, y2;
                    GameBalance.EvaluateMapPath(path, (float)(i * dt), out x1, out y1);
                    GameBalance.EvaluateMapPath(path, (float)((i + 1) * dt), out x2, out y2);
                    sp[i] = Math.Sqrt(((x2 - x1) * W) * ((x2 - x1) * W) + ((y2 - y1) * H) * ((y2 - y1) * H)); // px moi buoc tien do
                    total += sp[i];
                }
                var sorted = (double[])sp.Clone(); Array.Sort(sorted);
                double med = sorted[steps / 2];
                float scale = GameBalance.PathSpeedScale(def, p);
                sb.AppendLine("map " + m + " path " + p + ": scale " + scale.ToString("0.00") + " => toc do thuc " + (total / 23.0 * scale).ToString("0") + " px/s, di het " + (23.0 / scale).ToString("0.0") + "s; do dai ~" + (int)total + "px, toc do trung vi " + med.ToString("0.00") + " px/buoc; min " + sorted[0].ToString("0.00") + " max " + sorted[steps - 1].ToString("0.00"));
                // liet ke cac doan toc do lech > 30% so voi trung vi
                int start = -1;
                for (int i = 0; i <= steps; i++)
                {
                    bool bad = i < steps && (sp[i] > med * 1.3 || sp[i] < med * 0.7);
                    if (bad && start < 0) start = i;
                    if (!bad && start >= 0)
                    {
                        double mx = 0, mn = 1e9; for (int k = start; k < i; k++) { mx = Math.Max(mx, sp[k]); mn = Math.Min(mn, sp[k]); }
                        float xa, ya; GameBalance.EvaluateMapPath(path, (float)(start * dt), out xa, out ya);
                        sb.AppendLine("   t=" + (start * dt).ToString("0.000") + ".." + (i * dt).ToString("0.000") + " tai (" + (xa * 360).ToString("0") + "," + ((1 - ya) * 396).ToString("0") + ") toc do " + mn.ToString("0.00") + "-" + mx.ToString("0.00") + " (x" + (mn / med).ToString("0.00") + "..x" + (mx / med).ToString("0.00") + ")");
                        start = -1;
                    }
                }
            }
        }
        File.WriteAllText(Path.Combine(args.Length > 0 ? args[0] : ".", "pathspeed.txt"), sb.ToString());
    }
}
