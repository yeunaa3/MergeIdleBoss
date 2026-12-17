using System;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.Core
{
    /// <summary>Helper so lon (BigInteger): dinh dang 1.2K / 3.4M..., nhan he so, ti le, thoi luong.</summary>
    public static class NumberFormat
    {
        static readonly string[] Suffixes = { "", "K", "M", "B", "T", "Qa", "Qi", "Sx", "Sp", "Oc", "No", "Dc" };

        public static string Format(BigInteger value)
        {
            if (value.Sign < 0) return "-" + Format(-value);
            string s = value.ToString();
            if (s.Length <= 3) return s;
            int group = (s.Length - 1) / 3;
            if (group >= Suffixes.Length) return s.Substring(0, 1) + "." + s.Substring(1, 2) + "e" + (s.Length - 1);
            int head = s.Length - group * 3;
            string dec = s.Substring(head, 2).TrimEnd('0');
            string result = s.Substring(0, head);
            if (dec.Length > 0) result += "." + dec;
            return result + Suffixes[group];
        }

        /// <summary>Nhan BigInteger voi he so double (do chinh xac 1e-4).</summary>
        public static BigInteger Mul(BigInteger value, double factor)
        {
            return value * new BigInteger(Math.Round(factor * 10000.0)) / 10000;
        }

        public static BigInteger FromDouble(double d)
        {
            if (double.IsNaN(d) || d < 0) return BigInteger.Zero;
            if (double.IsInfinity(d)) d = double.MaxValue;
            return new BigInteger(Math.Floor(d));
        }

        public static float Ratio(BigInteger a, BigInteger b)
        {
            if (b.Sign <= 0 || a.Sign <= 0) return 0f;
            BigInteger r = a * 10000 / b;
            if (r > 10000) r = 10000;
            return (int)r / 10000f;
        }

        public static BigInteger Parse(string s, BigInteger fallback)
        {
            BigInteger v;
            return BigInteger.TryParse(s, out v) ? v : fallback;
        }

        public static string FormatDuration(long seconds)
        {
            if (seconds >= 3600) return (seconds / 3600) + "h " + ((seconds % 3600) / 60) + "m";
            if (seconds >= 60) return (seconds / 60) + "m " + (seconds % 60) + "s";
            return seconds + "s";
        }
    }
}
