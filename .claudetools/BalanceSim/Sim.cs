using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

// Mo phong kinh te 25 map x 3 wave. Dung dung cong thuc cua GameBalance (gia nang cap, DPS thap, toc do spawn).
static class Sim
{
    // ---- hang so game (sao chep tu GameBalance.cs) ----
    static readonly double[] TowerDps = { 14, 21, 30, 42, 57, 74, 93, 115, 138, 165 };
    static readonly double[] UpBase = { 50, 40, 80, 250 };          // Spawn, Damage, Offline, AutoMerge
    static readonly double[] UpGrow = { 1.28, 1.24, 1.28, 1.32 };
    static readonly int[] UpMax = { 20, 30, 15, 15 };
    static readonly int[] SlotCost = { 120, 300, 700, 1500, 3200, 6800, 14000 }; // mo o 4..10

    static double SpawnInterval(int lv) { return Math.Max(2.60, 5.0 - 0.12 * Math.Min(20, lv)); }
    static double AutoEff(int lv) { return lv <= 0 ? 0.70 : 0.70 + 0.30 * Math.Min(15, lv) / 15.0; } // 0.7 = ghep tay

    static int LevelFromGold(int id, double gold)
    {
        double r = UpGrow[id], first = UpBase[id];
        double ratio = gold * (r - 1.0) / first + 1.0;
        if (ratio <= 1.0) return 0;
        int n = (int)Math.Floor(Math.Log(ratio) / Math.Log(r) + 1e-9);
        return Math.Max(0, Math.Min(UpMax[id], n));
    }
    static double CostOfLevels(int id, int n) { return UpBase[id] * (Math.Pow(UpGrow[id], n) - 1.0) / (UpGrow[id] - 1.0); }

    static double BoardDps(double v, int n)
    {
        if (v <= n) return v * TowerDps[0];
        double t = Math.Log(v / n, 2.0) + 1.0;
        t = Math.Max(1.0, Math.Min(10.0, t));
        int lo = (int)Math.Floor(t); double f = t - lo;
        double a = TowerDps[lo - 1], b = TowerDps[Math.Min(9, lo)];
        return n * (a * (1 - f) + b * f);
    }

    // ---- tham so thiet ke (chinh bang tay roi chay lai) ----
    public static double HpBase = 100, HpGrow = 1.14;               // mau quai thuong map k = HpBase * HpGrow^(k-1)
    public static double[] CntBase = { 7, 9, 10 };                 // so quai wave 1..3 (wave 2 co mini boss, wave 3 co boss man)
    public static double CntGrow = 0.045;                          // moi map tang 4.5% so quai
    public static double GoldRatio = 0.10;                         // vang / mau quai
    public static double WaveHpStep = 0.15;                        // wave w: x(1+step*(w-1))
    public static double Margin = 1.0;                             // can D_eff >= Margin * D_req de qua map
    public static double Coverage = 0.5;                           // ty le DPS thuc su danh trung quai (thap khong phu het duong)

    static int SlotsFor(int k) { return k <= 10 ? 8 : (k <= 20 ? 9 : 10); }
    static double BonusDmg(int k) { return 1.0 + 0.9 * (k - 1) / 24.0; }     // tuong + co vat (toi da ~x1.9)
    static double BonusGold(int k) { return 1.0 + 0.6 * (k - 1) / 24.0; }

    public static void Run(string outPath, bool verbose)
    {
        var sb = new StringBuilder();
        double gold = 0, total = 0, timeSec = 0, V = 0;
        int slotsBought = 3;
        double spentSlots = 0;
        double[] bucket = new double[4];
        int[] lv = new int[4];
        sb.AppendLine("map | thoiGian(s) | vang/map | cumVang | N | Lv(sp,dm,off,auto) | boardDPS | Deff | Dreq | margin | tong quai | HP thuong | HP boss");
        double[] dpsLast = new double[1];
        for (int k = 1; k <= 25; k++)
        {
            double hp = HpBase * Math.Pow(HpGrow, k - 1);
            double cntMul = 1.0 + CntGrow * (k - 1);
            double cycleTime = 0, cycleGold = 0, dreq = 0; int totalMon = 0;
            double gold_mult = BonusGold(k);
            for (int w = 1; w <= 3; w++)
            {
                int c = (int)Math.Round(CntBase[w - 1] * cntMul);
                double gap = Math.Max(0.55, 1.45 - 0.07 * (k - 1) * 0.5 - 0.10 * (w - 1));
                double hw = hp * (1.0 + WaveHpStep * (w - 1));
                bool mini = w == 2, fin = w == 3;
                double bossHp = fin ? hw * 4.5 : (mini ? hw * 3.2 : 0);
                double waveHp = hw * c + bossHp;
                double dur = (c + (bossHp > 0 ? 1 : 0)) * gap;
                double reqFlow = waveHp / (dur + 13.8);
                double reqBoss = bossHp > 0 ? bossHp / 23.8 : 0;
                dreq = Math.Max(dreq, Math.Max(reqFlow, reqBoss));
                cycleTime += dur + 12.0 + 1.8;
                cycleGold += (hw * c * GoldRatio + (bossHp > 0 ? bossHp * GoldRatio * 1.6 : 0)) * gold_mult;
                totalMon += c + (bossHp > 0 ? 1 : 0);
            }
            double incomePerSec = cycleGold / cycleTime;
            double t0 = timeSec, g0 = total;
            // choi map k: farm den khi du suc
            double elapsedOnMap = 0; double deff = 0, board = 0; int N = 3;
            while (true)
            {
                // dau tu vang: uu tien mo o (toi da SlotsFor), phan con lai chia deu 4 chi so
                int maxSlots = SlotsFor(k);
                double avail = total;
                int sb2 = 3; double sp = 0;
                while (sb2 < maxSlots && sp + SlotCost[sb2 - 3] <= avail * 0.40) { sp += SlotCost[sb2 - 3]; sb2++; }
                N = sb2;
                double rest = Math.Max(0, avail - sp);
                for (int u = 0; u < 4; u++) lv[u] = LevelFromGold(u, rest / 4.0);
                double sInt = SpawnInterval(lv[0]);
                double dmgMul = (1.0 + 0.03 * lv[1]) * BonusDmg(k);
                board = BoardDps(V, N) * dmgMul;
                deff = board * Coverage;
                if (elapsedOnMap >= cycleTime && deff >= Margin * dreq) break;
                if (elapsedOnMap > 3600 * 3) break; // ket (ket qua se hien o cot thoi gian)
                double dt = 2.0;
                total += incomePerSec * dt;
                timeSec += dt; elapsedOnMap += dt;
                V += dt / sInt * AutoEff(lv[3]);
            }
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture,
                "{0,2} | {1,6:0} | {2,9:0} | {3,10:0} | {4} | {5},{6},{7},{8} | {9,7:0} | {10,7:0} | {11,7:0} | {12,5:0.00} | {13,3} | {14,6:0} | {15,7:0}",
                k, elapsedOnMap, total - g0, total, N, lv[0], lv[1], lv[2], lv[3], board, deff, dreq, deff / dreq, totalMon, hp, hp * 4.5 * (1 + 2 * WaveHpStep)));
        }
        sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "Tong thoi gian: {0:0} phut", timeSec / 60.0));
        File.WriteAllText(outPath, sb.ToString());
        if (verbose) Console.WriteLine(sb.ToString());
    }

    // ===== che do tu dieu chinh: voi moi map tim mau quai de nguoi choi mat dung 'targetCycles' chu ky de du suc =====
    class State { public double Total, V, Time; }

    static double WaveDreq(int k, double hp, out double cycleTime, out double cycleGold, out int totalMon, out double bossHpMax)
    {
        double cntMul = 1.0 + CntGrow * (k - 1);
        double dreq = 0; cycleTime = 0; cycleGold = 0; totalMon = 0; bossHpMax = 0;
        for (int w = 1; w <= 3; w++)
        {
            int c = (int)Math.Round(CntBase[w - 1] * cntMul);
            double gap = Math.Max(0.55, 1.45 - 0.035 * (k - 1) - 0.10 * (w - 1));
            double hw = hp * (1.0 + WaveHpStep * (w - 1));
            double bossHp = w == 3 ? hw * 4.5 : (w == 2 ? hw * 3.2 : 0);
            bossHpMax = Math.Max(bossHpMax, bossHp);
            double waveHp = hw * c + bossHp;
            double dur = (c + (bossHp > 0 ? 1 : 0)) * gap;
            dreq = Math.Max(dreq, Math.Max(waveHp / (dur + 13.8), bossHp > 0 ? bossHp / 23.8 : 0));
            cycleTime += dur + 12.0 + 1.8;
            cycleGold += (hw * c * GoldRatio + (bossHp > 0 ? bossHp * GoldRatio * 1.6 : 0)) * BonusGold(k);
            totalMon += c + (bossHp > 0 ? 1 : 0);
        }
        return dreq;
    }

    // mo phong 1 map (CO THUA): moi luot choi, wave nao DPS du thi ha (nhan vang), wave nao khong du thi THUA -> quay lai wave 1 (thap, nang cap giu nguyen)
    static double PlayMap(State st, int k, double hp, out State after, out double deffEnd, out double dreqOut, out int[] lvOut, out int nOut, out double boardOut, out double cycleGoldOut, out int monOut, out double bossOut, out double cycleOut)
    {
        double cntMul = 1.0 + CntGrow * (k - 1);
        double[] dreqW = new double[3], goldW = new double[3], durW = new double[3], gapW = new double[3], cntW = new double[3];
        int mon = 0; double boss = 0, cycleTime = 0, cycleGold = 0, dreqMax = 0;
        for (int w = 1; w <= 3; w++)
        {
            int c = (int)Math.Round(CntBase[w - 1] * cntMul);
            double gap = Math.Max(0.55, 1.45 - 0.035 * (k - 1) - 0.10 * (w - 1));
            double hw = hp * (1.0 + WaveHpStep * (w - 1));
            double bossHp = w == 3 ? hw * 4.5 : (w == 2 ? hw * 3.2 : 0);
            boss = Math.Max(boss, bossHp);
            double waveHp = hw * c + bossHp;
            double dur = (c + (bossHp > 0 ? 1 : 0)) * gap;
            dreqW[w - 1] = Math.Max(waveHp / (dur + 13.8), bossHp > 0 ? bossHp / 23.8 : 0);
            dreqMax = Math.Max(dreqMax, dreqW[w - 1]);
            durW[w - 1] = dur + 12.0 + 1.8;
            gapW[w - 1] = gap; cntW[w - 1] = c + (bossHp > 0 ? 1 : 0);
            goldW[w - 1] = (hw * c * GoldRatio + (bossHp > 0 ? bossHp * GoldRatio * 1.6 : 0)) * BonusGold(k);
            cycleTime += durW[w - 1]; cycleGold += goldW[w - 1];
            mon += c + (bossHp > 0 ? 1 : 0);
        }
        var s = new State { Total = st.Total, V = st.V, Time = st.Time };
        double elapsed = 0, deff = 0, board = 0; int N = 3; int[] lv = new int[4];
        while (true)
        {
            int maxSlots = SlotsFor(k);
            int s2 = 3; double sp = 0;
            while (s2 < maxSlots && sp + SlotCost[s2 - 3] <= s.Total * 0.40) { sp += SlotCost[s2 - 3]; s2++; }
            N = s2;
            double rest = Math.Max(0, s.Total - sp);
            for (int u = 0; u < 4; u++) lv[u] = LevelFromGold(u, rest / 4.0);
            board = BoardDps(s.V, N) * (1.0 + 0.03 * lv[1]) * BonusDmg(k);
            deff = board * Coverage;
            // luot choi: wave du suc -> ha het (nhan du vang). Wave khong du suc: ty le quai bi ha f = deff/dreq; thanh mat het 3 mang khi ~3 quai lot
            // => chi tinh vang cua nhung con quai DA BI GIET truoc khi thua (vang theo tung quai), roi quay lai wave 1.
            double attGold = 0, attTime = 0; bool win = true;
            for (int w = 0; w < 3; w++)
            {
                if (deff >= Margin * dreqW[w]) { attGold += goldW[w]; attTime += durW[w]; }
                else
                {
                    double f = Math.Max(0.0, Math.Min(0.999, deff / dreqW[w]));
                    double m3 = Math.Min(cntW[w], 3.0 / (1.0 - f));          // so quai da xuat hien khi thanh het mang
                    attGold += goldW[w] / cntW[w] * f * m3;                    // vang cua cac quai bi giet
                    attTime += Math.Min(durW[w], m3 * gapW[w] + 14.0) + 8.0;
                    win = false; break;
                }
            }
            if (win && elapsed >= cycleTime) break;     // da qua map (it nhat 1 luot day du)
            if (elapsed > 3600 * 6) break;
            double inc = attGold / attTime;
            double dt = 2.0;
            s.Total += inc * dt; s.Time += dt; elapsed += dt;
            s.V += dt / SpawnInterval(lv[0]) * AutoEff(lv[3]);
        }
        after = s; deffEnd = deff; dreqOut = dreqMax; lvOut = lv; nOut = N; boardOut = board; cycleGoldOut = cycleGold; monOut = mon; bossOut = boss; cycleOut = cycleTime;
        return elapsed;
    }

    public static double TargetStart = 1.3, TargetEnd = 5.0, TargetPow = 1.2;

    public static void Tune(string outPath)
    {
        var sb = new StringBuilder();
        sb.AppendLine("map | HP thuong | HP boss man | quai/map | gold/kill TB | thoiGian(s) | vang/map | cumVang | N | Lv(sp,dm,off,auto) | boardDPS | Dreq | chu ky(s)");
        var st = new State();
        var hps = new List<double>();
        for (int k = 1; k <= 25; k++)
        {
            st.V = 0;   // sang map moi: XOA HET THAP tren ban (giu nang cap, vang, o) -> phai ghep lai tu dau
            double lo = 30, hi = 60000;
            double cycleTime, cg; int mon; double boss;
            WaveDreq(k, 100, out cycleTime, out cg, out mon, out boss);
            double target = cycleTime * (TargetStart + (TargetEnd - TargetStart) * Math.Pow((k - 1) / 24.0, TargetPow));
            for (int it = 0; it < 40; it++)
            {
                double mid = Math.Sqrt(lo * hi);
                State a; double d1, d2; int[] l; int n; double b; double cgo; int mo; double bo; double cy;
                double el = PlayMap(st, k, mid, out a, out d1, out d2, out l, out n, out b, out cgo, out mo, out bo, out cy);
                if (el > target) hi = mid; else lo = mid;
            }
            double hp = Math.Sqrt(lo * hi);
            State after; double deffEnd, dreq; int[] lvv; int nn; double board, cgold; int mons; double bossHp; double cyc;
            double elapsed = PlayMap(st, k, hp, out after, out deffEnd, out dreq, out lvv, out nn, out board, out cgold, out mons, out bossHp, out cyc);
            double earned = after.Total - st.Total;
            st = after; hps.Add(hp);
            sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "{0,2} | {1,7:0} | {2,8:0} | {3,3} | {4,7:0.0} | {5,6:0} | {6,9:0} | {7,10:0} | {8} | {9},{10},{11},{12} | {13,7:0} | {14,6:0} | {15,4:0}",
                k, hp, bossHp, mons, cgold * 0 + (hp * 0.1 * BonusGold(k)), elapsed, earned, st.Total, nn, lvv[0], lvv[1], lvv[2], lvv[3], board, dreq, cyc));
        }
        sb.AppendLine(string.Format(CultureInfo.InvariantCulture, "Tong thoi gian: {0:0} phut", st.Time / 60.0));
        sb.Append("HP table: ");
        foreach (double h in hps) sb.Append(Math.Round(h).ToString(CultureInfo.InvariantCulture)).Append(", ");
        sb.AppendLine();
        File.WriteAllText(outPath, sb.ToString());
    }

    static void Main(string[] args)
    {
        string outDir = args.Length > 0 ? args[0] : ".";
        if (args.Length > 1 && args[1] == "tune")
        {
            for (int i = 2; i + 1 < args.Length; i += 2)
            {
                double v2 = double.Parse(args[i + 1], CultureInfo.InvariantCulture);
                switch (args[i])
                {
                    case "cg": CntGrow = v2; break;
                    case "c1": CntBase[0] = v2; break;
                    case "c2": CntBase[1] = v2; break;
                    case "c3": CntBase[2] = v2; break;
                    case "ts": TargetStart = v2; break;
                    case "te": TargetEnd = v2; break;
                    case "tp": TargetPow = v2; break;
                    case "cov": Coverage = v2; break;
                    case "gr": GoldRatio = v2; break;
                }
            }
            Tune(Path.Combine(outDir, "balance_tuned.txt"));
            return;
        }
        for (int i = 1; i + 1 < args.Length; i += 2)
        {
            double v = double.Parse(args[i + 1], CultureInfo.InvariantCulture);
            switch (args[i])
            {
                case "hp": HpGrow = v; break;
                case "cg": CntGrow = v; break;
                case "c1": CntBase[0] = v; break;
                case "c2": CntBase[1] = v; break;
                case "c3": CntBase[2] = v; break;
                case "gr": GoldRatio = v; break;
                case "cov": Coverage = v; break;
            }
        }
        Run(Path.Combine(outDir, "balance_out.txt"), false);
    }
}
