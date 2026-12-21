using System;

namespace MergeBoss.EditorTools
{
    public static class ArtGenerator
    {
        public const float PixelScale = 8f;
    }
}

namespace UnityEngine
{
    public struct Vector2 { public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; } }
    public struct Vector4 { public float x, y, z, w; public Vector4(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; } }
    public struct Vector2Int { public int x, y; public Vector2Int(int x, int y) { this.x = x; this.y = y; } }
    public struct Vector3Int { public int x, y, z; public Vector3Int(int x, int y, int z) { this.x = x; this.y = y; this.z = z; } }
    public struct Rect { public float x, y, width, height; public Rect(float x, float y, float w, float h) { this.x = x; this.y = y; width = w; height = h; } }

    public enum FilterMode { Point, Bilinear }
    public enum TextureFormat { RGBA32 }
    public enum TextureWrapMode { Clamp, Repeat }
    public enum SpriteMeshType { FullRect, Tight }

    public struct Color32
    {
        public byte r, g, b, a;
        public Color32(byte r, byte g, byte b, byte a) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static implicit operator Color(Color32 c) { return new Color(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f); }
        public static implicit operator Color32(Color c) { return new Color32(B(c.r), B(c.g), B(c.b), B(c.a)); }
        public static Color32 Lerp(Color32 a, Color32 b, float t) { t = Math.Max(0f, Math.Min(1f, t)); return new Color32((byte)(a.r + (b.r - a.r) * t), (byte)(a.g + (b.g - a.g) * t), (byte)(a.b + (b.b - a.b) * t), (byte)(a.a + (b.a - a.a) * t)); }
        static byte B(float v) { return (byte)Math.Max(0, Math.Min(255, (int)Math.Round(v * 255f))); }
    }

    public struct Color
    {
        public float r, g, b, a;
        public Color(float r, float g, float b, float a = 1f) { this.r = r; this.g = g; this.b = b; this.a = a; }
        public static Color white { get { return new Color(1, 1, 1, 1); } }
        public static Color black { get { return new Color(0, 0, 0, 1); } }
        public static Color clear { get { return new Color(0, 0, 0, 0); } }
        public static Color operator *(Color c, float f) { return new Color(c.r * f, c.g * f, c.b * f, c.a * f); }
        public static Color operator /(Color c, float f) { return new Color(c.r / f, c.g / f, c.b / f, c.a / f); }
        public static Color operator +(Color a, Color b) { return new Color(a.r + b.r, a.g + b.g, a.b + b.b, a.a + b.a); }
        public static Color Lerp(Color a, Color b, float t)
        {
            t = Math.Max(0f, Math.Min(1f, t));
            return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);
        }
    }

    public static class Mathf
    {
        public static float Abs(float v) { return Math.Abs(v); }
        public static int Abs(int v) { return Math.Abs(v); }
        public static int CeilToInt(float v) { return (int)Math.Ceiling(v); }
        public static int FloorToInt(float v) { return (int)Math.Floor(v); }
        public static int RoundToInt(float v) { return (int)Math.Round(v, MidpointRounding.ToEven); }
        public static float Max(float a, float b) { return Math.Max(a, b); }
        public static int Max(int a, int b) { return Math.Max(a, b); }
        public static float Min(float a, float b) { return Math.Min(a, b); }
        public static int Min(int a, int b) { return Math.Min(a, b); }
        public static float Sqrt(float v) { return (float)Math.Sqrt(v); }
        public static float Sin(float v) { return (float)Math.Sin(v); }
        public static float Cos(float v) { return (float)Math.Cos(v); }
        public static float Clamp01(float v) { return Math.Max(0f, Math.Min(1f, v)); }
        public static float Clamp(float v, float a, float b) { return Math.Max(a, Math.Min(b, v)); }
        public static int Clamp(int v, int a, int b) { return Math.Max(a, Math.Min(b, v)); }
        public static float Lerp(float a, float b, float t) { t = Clamp01(t); return a + (b - a) * t; }
        public static float Atan2(float y, float x) { return (float)Math.Atan2(y, x); }
        public const float PI = 3.14159265f;
        public const float Deg2Rad = 0.0174532925f;
        public static float Pow(float a, float b) { return (float)Math.Pow(a, b); }
        public static float Floor(float v) { return (float)Math.Floor(v); }
        public static float Ceil(float v) { return (float)Math.Ceiling(v); }
        public static float Round(float v) { return (float)Math.Round(v); }
    }

    public class Texture2D
    {
        public int width, height;
        public Color32[] Pixels;
        public FilterMode filterMode;
        public TextureWrapMode wrapMode;
        public Texture2D(int w, int h, TextureFormat f, bool mip) { width = w; height = h; Pixels = new Color32[w * h]; }
        public void SetPixels32(Color32[] px) { Pixels = (Color32[])px.Clone(); }
        public void Apply(bool a, bool b) { }
    }

    public class Sprite
    {
        public Texture2D texture;
        public static Sprite Create(Texture2D t, Rect r, Vector2 pivot, float ppu, uint extrude, SpriteMeshType mt) { return new Sprite { texture = t }; }
        public static Sprite Create(Texture2D t, Rect r, Vector2 pivot, float ppu, int extrude, SpriteMeshType mt) { return new Sprite { texture = t }; }
    }
}
