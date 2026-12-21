using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;

namespace MergeBoss.UI
{
    /// <summary>
    /// Hieu ung THANG / THUA kieu MO RUONG dung chung (Boss, Dau Truong): ruong nay len -> rung du doi -> NAP BUNG MO
    /// (nhay sang, tia sang xoay, sao bay) -> phan thuong nay ra lan luot. Thua: ruong xam, rung yeu, khoi bui roi xuong.
    /// Prefab do MergeBossBuilder.MakeResultFx dung san (nam sau bang ket qua, ruong nho len tren mep bang).
    /// </summary>
    public sealed class ResultFx : MonoBehaviour
    {
        [SerializeField] private Image raysA;
        [SerializeField] private Image raysB;
        [SerializeField] private Image glow;
        [SerializeField] private Image chest;
        [SerializeField] private Image flash;              // phu toan man hinh, nam tren cung
        [SerializeField] private Image[] sparkles;
        [SerializeField] private RectTransform[] popTargets; // hien ra lan luot sau khi ruong mo

        const float ShakeEnd = 1.15f;

        private bool _playing, _win, _opened;
        private float _t, _flashLeft, _emitAcc;
        private Sprite _open;
        private Color _accent;
        private Vector2 _base;
        private bool _hasBase;
        private Vector2[] _pos, _vel;
        private float[] _life, _max, _size;
        private Color[] _col;

        public void Play(bool win, int tier, ArtConfig art, Color accent)
        {
            _win = win;
            _accent = accent;
            _t = 0f;
            _opened = false;
            _flashLeft = 0f;
            _emitAcc = 0f;
            int tr = win ? Mathf.Clamp(tier, 0, 3) : 0;
            _open = art != null ? art.ChestOpened(tr) : null;

            if (chest != null)
            {
                if (art != null && art.ChestClosed(tr) != null) chest.sprite = art.ChestClosed(tr);
                chest.color = Color.white;
                var rt = chest.rectTransform;
                if (!_hasBase) { _base = rt.anchoredPosition; _hasBase = true; }
                rt.anchoredPosition = _base;
                rt.localScale = Vector3.zero;
                rt.localRotation = Quaternion.identity;
            }
            int n = sparkles != null ? sparkles.Length : 0;
            _pos = new Vector2[n]; _vel = new Vector2[n]; _life = new float[n]; _max = new float[n]; _size = new float[n]; _col = new Color[n];
            for (int i = 0; i < n; i++) if (sparkles[i] != null) sparkles[i].gameObject.SetActive(false);
            SetAlpha(raysA, 0f); SetAlpha(raysB, 0f); SetAlpha(glow, 0f); SetAlpha(flash, 0f);
            if (popTargets != null)
                foreach (var p in popTargets) if (p != null) p.localScale = Vector3.zero;
            _playing = true;
            gameObject.SetActive(true);
        }

        public void Stop()
        {
            _playing = false;
        }

        private static void SetAlpha(Image img, float a)
        {
            if (img == null) return;
            Color c = img.color; c.a = a; img.color = c;
        }

        private static float EaseOutBack(float k)
        {
            k = Mathf.Clamp01(k) - 1f;
            return 1f + 2.70158f * k * k * k + 1.70158f * k * k;
        }

        private void Emit(Vector2 origin, float angDeg, float speed, float life, float size, Color col)
        {
            if (_life == null) return;
            for (int i = 0; i < _life.Length; i++)
            {
                if (_life[i] > 0f) continue;
                float r = angDeg * Mathf.Deg2Rad;
                _pos[i] = origin;
                _vel[i] = new Vector2(Mathf.Cos(r), Mathf.Sin(r)) * speed;
                _life[i] = _max[i] = life;
                _size[i] = size;
                _col[i] = col;
                if (sparkles[i] != null) sparkles[i].gameObject.SetActive(true);
                return;
            }
        }

        private void Update()
        {
            if (!_playing) return;
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
            _t += dt;
            RectTransform crt = chest != null ? chest.rectTransform : null;

            // --- Ruong nay len, rung du doi truoc khi mo ---
            if (crt != null)
            {
                float pop = EaseOutBack(_t / 0.42f);
                float scale = pop;
                Vector2 off = Vector2.zero;
                float rot = 0f;
                if (!_opened && _t > 0.42f)
                {
                    float k = Mathf.Clamp01((_t - 0.42f) / (ShakeEnd - 0.42f));
                    float amp = _win ? Mathf.Lerp(2f, 13f, k * k) : Mathf.Lerp(1.5f, 5f, k);
                    off = new Vector2(Mathf.Sin(_t * 62f) * amp, Mathf.Abs(Mathf.Sin(_t * 47f)) * amp * 0.45f);
                    rot = Mathf.Sin(_t * 55f) * amp * 0.55f;
                    scale = 1f + (_win ? 0.10f * k : 0f);
                }
                else if (_opened)
                {
                    float since = _t - ShakeEnd;
                    float bump = _win ? 1f + 0.30f * Mathf.Exp(-since * 7f) * Mathf.Cos(since * 14f) : 1f - 0.06f * Mathf.Exp(-since * 6f);
                    scale = bump + (_win ? Mathf.Sin(since * 3f) * 0.025f : 0f);
                    if (!_win) off = new Vector2(0f, -4f * Mathf.Exp(-since * 5f));
                }
                crt.anchoredPosition = _base + off;
                crt.localRotation = Quaternion.Euler(0f, 0f, rot);
                crt.localScale = Vector3.one * scale;
            }

            // --- Mo nap ---
            if (!_opened && _t >= ShakeEnd)
            {
                _opened = true;
                if (_win)
                {
                    if (chest != null && _open != null) chest.sprite = _open;
                    _flashLeft = 0.5f;
                    for (int i = 0; i < 28; i++)
                    {
                        Color col = i % 3 == 0 ? Color.white : (i % 3 == 1 ? Color.Lerp(_accent, Color.white, 0.4f) : new Color(1f, 0.88f, 0.4f, 1f));
                        Emit(_base + new Vector2(0f, 24f), Random.Range(0f, 360f), Random.Range(260f, 620f), Random.Range(0.8f, 1.4f), Random.Range(26f, 52f), col);
                    }
                    SoundManager.Play("chest", 0.9f, 0.3f);
                }
                else
                {
                    if (chest != null) chest.color = new Color(0.50f, 0.50f, 0.56f, 1f);
                    for (int i = 0; i < 14; i++)
                        Emit(_base + new Vector2(Random.Range(-60f, 60f), 10f), Random.Range(70f, 110f), Random.Range(20f, 60f), Random.Range(0.9f, 1.5f), Random.Range(24f, 44f), new Color(0.55f, 0.55f, 0.6f, 1f));
                }
            }

            // --- Tia sang / hao quang ---
            float rayK = _win ? (_opened ? 0.62f + Mathf.Sin(_t * 3f) * 0.06f : Mathf.Clamp01((_t - 0.42f) / (ShakeEnd - 0.42f)) * 0.32f) : 0f;
            if (raysA != null)
            {
                raysA.rectTransform.localRotation = Quaternion.Euler(0f, 0f, _t * 22f);
                Color rc = Color.Lerp(new Color(1f, 0.92f, 0.55f, 1f), _accent, 0.35f); rc.a = rayK;
                raysA.color = rc;
            }
            if (raysB != null)
            {
                raysB.rectTransform.localRotation = Quaternion.Euler(0f, 0f, -_t * 15f);
                raysB.color = new Color(1f, 1f, 1f, rayK * 0.55f);
            }
            if (glow != null)
            {
                Color gc = _win ? new Color(1f, 0.88f, 0.35f, 1f) : new Color(0.35f, 0.38f, 0.46f, 1f);
                gc.a = (_win ? 0.40f : 0.25f) * Mathf.Clamp01(_t / 0.6f);
                glow.color = gc;
            }

            // --- Nhay sang trang ---
            if (flash != null)
            {
                if (_flashLeft > 0f)
                {
                    _flashLeft = Mathf.Max(0f, _flashLeft - dt);
                    flash.color = new Color(1f, 0.97f, 0.88f, Mathf.Pow(_flashLeft / 0.5f, 1.6f) * 0.9f);
                }
                else if (flash.color.a > 0f) SetAlpha(flash, 0f);
            }

            // --- Sao lap lanh bay quanh ruong (thang) ---
            if (_win && _opened)
            {
                _emitAcc += 9f * dt;
                while (_emitAcc >= 1f)
                {
                    _emitAcc -= 1f;
                    float a = Random.Range(0f, 360f) * Mathf.Deg2Rad;
                    Vector2 o = _base + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Random.Range(100f, 300f);
                    Emit(o, Random.Range(60f, 120f), Random.Range(25f, 70f), Random.Range(0.7f, 1.2f), Random.Range(16f, 34f), Random.value < 0.5f ? Color.white : Color.Lerp(_accent, Color.white, 0.5f));
                }
            }
            if (_life != null)
            {
                for (int i = 0; i < _life.Length; i++)
                {
                    if (_life[i] <= 0f) continue;
                    _life[i] -= dt;
                    Image img = sparkles[i];
                    if (img == null) continue;
                    if (_life[i] <= 0f) { img.gameObject.SetActive(false); continue; }
                    _pos[i] += _vel[i] * dt;
                    _vel[i] *= 1f - Mathf.Min(1f, 1.6f * dt);
                    float k = _life[i] / _max[i];
                    float sz = _size[i] * (0.4f + 0.9f * k);
                    RectTransform r = img.rectTransform;
                    r.anchoredPosition = _pos[i];
                    r.sizeDelta = new Vector2(sz, sz);
                    r.localRotation = Quaternion.Euler(0f, 0f, _t * 140f + i * 37f);
                    Color c = _col[i];
                    c.a = Mathf.Clamp01(k * 1.6f) * (0.65f + 0.35f * Mathf.Sin((_t + i) * 18f));
                    img.color = c;
                }
            }

            // --- Phan thuong / nut bam nay ra lan luot ---
            if (popTargets != null)
            {
                float start = _win ? ShakeEnd + 0.12f : ShakeEnd + 0.05f;
                for (int i = 0; i < popTargets.Length; i++)
                {
                    RectTransform p = popTargets[i];
                    if (p == null) continue;
                    float k = Mathf.Clamp01((_t - start - 0.13f * i) / 0.32f);
                    float s = k <= 0f ? 0f : (_win ? EaseOutBack(k) : Mathf.SmoothStep(0f, 1f, k));
                    p.localScale = new Vector3(s, s, 1f);
                }
            }
        }

        private void OnDisable()
        {
            _playing = false;
            if (popTargets != null)
                foreach (var p in popTargets) if (p != null) p.localScale = Vector3.one;
        }
    }
}
