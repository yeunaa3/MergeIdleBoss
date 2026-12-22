using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBoss.UI
{
    /// <summary>
    /// Hieu ung nhe cho bang Cuong hoa / Ghep Rune: hat vuong pixel, chop sang, 2 vien Rune bay vao nhau, chu bay len, icon nay + rung.
    /// Chay hoan toan bang code (khong can prefab), do HeroModal.Update goi Tick.
    /// </summary>
    public sealed class RuneFx
    {
        sealed class Item
        {
            public RectTransform rt;
            public Image img;
            public Text txt;
            public Vector2 pos, vel;
            public float delay, age, life, grav, s0, s1, rot;
            public Color color;
            public bool fadeIn;
        }

        readonly List<Item> _items = new List<Item>();
        readonly List<Item> _pool = new List<Item>();
        RectTransform _root;
        Font _font;

        // icon nay / rung
        RectTransform _target;
        float _punch, _shake;
        float _punchAmp = 0.35f;

        public void Bind(RectTransform root, RectTransform target, Font font)
        {
            if (_root != root) { Clear(); _root = root; }
            _target = target;
            _font = font;
        }

        public void Clear()
        {
            for (int i = 0; i < _items.Count; i++) if (_items[i].rt != null) Object.Destroy(_items[i].rt.gameObject);
            _items.Clear();
            for (int i = 0; i < _pool.Count; i++) if (_pool[i].rt != null) Object.Destroy(_pool[i].rt.gameObject);
            _pool.Clear();
            _punch = _shake = 0f;
            if (_target != null) { _target.localScale = Vector3.one; _target.localRotation = Quaternion.identity; }
        }

        /// <summary>Vi tri tam cua target trong he toa do root.</summary>
        Vector2 Center()
        {
            if (_root == null || _target == null) return Vector2.zero;
            Vector3 l = _root.InverseTransformPoint(_target.position);
            return new Vector2(l.x - _root.rect.center.x, l.y - _root.rect.center.y);
        }

        Item Spawn(bool text)
        {
            Item it = null;
            for (int i = 0; i < _pool.Count; i++)
                if ((_pool[i].txt != null) == text) { it = _pool[i]; _pool.RemoveAt(i); break; }
            if (it == null)
            {
                GameObject go = new GameObject(text ? "FxText" : "FxPx", typeof(RectTransform));
                it = new Item { rt = go.GetComponent<RectTransform>() };
                if (text)
                {
                    Text t = go.AddComponent<Text>();
                    t.font = _font; t.alignment = TextAnchor.MiddleCenter; t.fontStyle = FontStyle.Bold;
                    t.horizontalOverflow = HorizontalWrapMode.Overflow; t.verticalOverflow = VerticalWrapMode.Overflow;
                    t.raycastTarget = false;
                    Outline o = go.AddComponent<Outline>(); o.effectColor = new Color(0f, 0f, 0f, 0.85f); o.effectDistance = new Vector2(2f, -2f);
                    it.txt = t;
                }
                else
                {
                    it.img = go.AddComponent<Image>();
                    it.img.raycastTarget = false;
                }
            }
            it.rt.SetParent(_root, false);
            it.rt.SetAsLastSibling();
            it.rt.gameObject.SetActive(true);
            it.age = 0f; it.delay = 0f; it.grav = 0f; it.rot = 0f; it.fadeIn = false;
            _items.Add(it);
            return it;
        }

        void Particle(Vector2 pos, Vector2 vel, float size, float life, Color c, float grav, float delay = 0f)
        {
            if (_root == null) return;
            Item it = Spawn(false);
            it.img.sprite = null; it.img.preserveAspect = false;
            it.pos = pos; it.vel = vel; it.life = life; it.color = c; it.grav = grav; it.delay = delay;
            it.s0 = size; it.s1 = size * 0.2f;
            it.rt.sizeDelta = new Vector2(size, size);
            it.rt.localRotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 90f));
            it.img.color = new Color(c.r, c.g, c.b, 0f);
        }

        void Floater(Vector2 pos, string text, int size, Color c, float rise, float life, float delay = 0f)
        {
            if (_root == null || _font == null) return;
            Item it = Spawn(true);
            it.pos = pos; it.vel = new Vector2(0f, rise); it.life = life; it.color = c; it.delay = delay;
            it.s0 = 0.6f; it.s1 = 1.0f; it.fadeIn = true;
            it.txt.text = text; it.txt.fontSize = size;
            it.rt.sizeDelta = new Vector2(400f, size * 1.6f);
            it.txt.color = new Color(c.r, c.g, c.b, 0f);
        }

        void Ghost(Sprite sp, Color tint, Vector2 from, Vector2 to, float size, float life)
        {
            if (_root == null || sp == null) return;
            Item it = Spawn(false);
            it.img.sprite = sp; it.img.preserveAspect = true;
            it.pos = from; it.vel = (to - from) / life; it.life = life; it.color = tint;
            it.s0 = 1f; it.s1 = 0.55f; it.fadeIn = true;
            it.rt.sizeDelta = new Vector2(size, size);
            it.rt.localRotation = Quaternion.identity;
            it.img.color = new Color(tint.r, tint.g, tint.b, 0f);
        }

        void Burst(Vector2 c, int n, float speed, Color a, Color b, float size, float life, float grav, float delay = 0f)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = (i / (float)n) * Mathf.PI * 2f + Random.Range(-0.25f, 0.25f);
                float sp = speed * Random.Range(0.55f, 1.15f);
                Particle(c, new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * sp, size * Random.Range(0.7f, 1.4f), life * Random.Range(0.7f, 1.1f),
                    Color.Lerp(a, b, Random.value), grav, delay);
            }
        }

        // ------------------------------------------------------------------ cac hieu ung cong khai
        /// <summary>Chop sang lon (hinh vuong mem) phong to dan roi tan.</summary>
        void Flash(Vector2 c, float size, float life, Color col, float grow, float delay = 0f)
        {
            if (_root == null) return;
            Item it = Spawn(false);
            it.pos = c; it.vel = Vector2.zero; it.life = life; it.color = col; it.delay = delay;
            it.s0 = size; it.s1 = size * grow;
            it.rt.sizeDelta = new Vector2(size, size);
            it.rt.localRotation = Quaternion.Euler(0f, 0f, 45f);
            it.img.sprite = null;
            it.img.color = new Color(col.r, col.g, col.b, 0f);
        }

        /// <summary>Vanh hat toa deu ra xung quanh (nhu song xung kich).</summary>
        void Ring(Vector2 c, int n, float speed, Color col, float size, float life, float delay = 0f)
        {
            for (int i = 0; i < n; i++)
            {
                float ang = (i / (float)n) * Mathf.PI * 2f;
                Particle(c, new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * speed, size, life, col, 0f, delay);
            }
        }

        public void EnhanceSuccess(int newLevel, Sprite icon)
        {
            Vector2 c = Center();
            Color gold = new Color(1f, 0.86f, 0.30f, 1f), white = new Color(1f, 1f, 0.85f, 1f);
            Flash(c, 150f, 0.45f, new Color(1f, 0.95f, 0.55f, 0.9f), 3.2f);
            Ring(c, 28, 620f, gold, 22f, 0.5f);
            Burst(c, 36, 460f, gold, white, 30f, 0.95f, 420f);
            Burst(c, 14, 200f, white, white, 40f, 0.5f, 0f);
            Floater(c + new Vector2(0f, 110f), "+" + newLevel + "!", 96, gold, 150f, 1.2f);
            Floater(c + new Vector2(0f, -120f), "CƯỜNG HÓA THÀNH CÔNG", 34, white, 40f, 1.3f);
            _punch = 0.55f; _punchAmp = 0.5f;
        }

        public void EnhanceFail()
        {
            Vector2 c = Center();
            Color grey = new Color(0.75f, 0.75f, 0.80f, 1f), red = new Color(1f, 0.35f, 0.30f, 1f);
            Flash(c, 150f, 0.4f, new Color(1f, 0.25f, 0.2f, 0.75f), 2.4f);
            Burst(c, 22, 260f, grey, red, 24f, 0.8f, 700f);
            Floater(c + new Vector2(0f, 100f), "THẤT BẠI", 72, red, 90f, 1.1f);
            Floater(c + new Vector2(0f, -120f), "Rune vẫn giữ nguyên cấp", 30, grey, 30f, 1.3f);
            _shake = 0.55f;
        }

        public void MergeSuccess(int newStars, Sprite icon)
        {
            Vector2 c = Center();
            Color gold = new Color(1f, 0.86f, 0.30f, 1f), violet = new Color(0.80f, 0.50f, 1f, 1f), white = new Color(1f, 1f, 0.9f, 1f);
            const float fly = 0.35f;
            Ghost(icon, Color.white, c + new Vector2(-260f, 0f), c, 150f, fly);
            Ghost(icon, Color.white, c + new Vector2(260f, 0f), c, 150f, fly);
            Flash(c, 180f, 0.55f, new Color(1f, 0.95f, 0.6f, 0.95f), 3.6f, fly);
            Ring(c, 32, 700f, violet, 24f, 0.55f, fly);
            Ring(c, 24, 430f, gold, 26f, 0.6f, fly + 0.06f);
            Burst(c, 44, 520f, gold, violet, 32f, 1.0f, 360f, fly);
            Burst(c, 16, 220f, white, white, 44f, 0.55f, 0f, fly);
            Floater(c + new Vector2(0f, 120f), newStars + " SAO!", 100, gold, 150f, 1.3f, fly);
            Floater(c + new Vector2(0f, -125f), "GHÉP RUNE THÀNH CÔNG", 34, white, 40f, 1.4f, fly);
            _punch = 0.55f + fly; _punchAmp = 0.7f;
        }

        // ------------------------------------------------------------------ tick
        public void Tick(float dt)
        {
            for (int i = _items.Count - 1; i >= 0; i--)
            {
                Item it = _items[i];
                if (it.delay > 0f) { it.delay -= dt; it.rt.gameObject.SetActive(false); continue; }
                it.rt.gameObject.SetActive(true);
                it.age += dt;
                float t = it.age / it.life;
                if (t >= 1f)
                {
                    it.rt.gameObject.SetActive(false);
                    _items.RemoveAt(i);
                    _pool.Add(it);
                    continue;
                }
                it.pos += it.vel * dt;
                it.vel.y -= it.grav * dt;
                it.rt.anchoredPosition = it.pos;
                float a = it.fadeIn ? Mathf.Clamp01(t * 6f) * (1f - t * t) : (1f - t * t);
                float s = Mathf.Lerp(it.s0, it.s1, t);
                if (it.txt != null)
                {
                    it.rt.localScale = Vector3.one * (it.s0 + (it.s1 - it.s0) * Mathf.Min(1f, t * 4f));
                    it.txt.color = new Color(it.color.r, it.color.g, it.color.b, a);
                }
                else
                {
                    if (it.img.sprite != null) it.rt.localScale = Vector3.one * s;   // ghost: thu nho dan
                    else it.rt.localScale = Vector3.one * (s / Mathf.Max(0.01f, it.s0));
                    it.img.color = new Color(it.color.r, it.color.g, it.color.b, Mathf.Clamp01(a * 1.4f));
                }
            }

            if (_target != null)
            {
                float scale = 1f;
                if (_punch > 0f)
                {
                    _punch = Mathf.Max(0f, _punch - dt);
                    scale += _punchAmp * Mathf.Sin(Mathf.Clamp01(_punch / 0.55f) * Mathf.PI) ;
                }
                _target.localScale = Vector3.one * scale;
                float rz = 0f;
                if (_shake > 0f)
                {
                    _shake = Mathf.Max(0f, _shake - dt);
                    rz = Mathf.Sin(_shake * 70f) * 9f * (_shake / 0.45f);
                }
                _target.localRotation = Quaternion.Euler(0f, 0f, rz);
            }
        }
    }
}
