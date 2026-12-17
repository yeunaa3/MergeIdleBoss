using UnityEngine;
using UnityEngine.UI;

namespace MergeBoss.Arena
{
    /// <summary>1 con quai tren duong di ve thanh (prefab, lay qua PoolManager).</summary>
    public sealed class MonsterView : MonoBehaviour
    {
        static readonly Color MonsterBarColor = new Color(0.92f, 0.16f, 0.14f, 1f);
        static readonly Color SlowTint = new Color(0.45f, 0.88f, 1f, 1f);
        static readonly Color FrozenTint = new Color(0.28f, 0.78f, 1f, 1f);
        static readonly Color StunTint = new Color(1f, 0.92f, 0.42f, 1f);
        static readonly Color BurnTint = new Color(1f, 0.46f, 0.24f, 1f);

        [SerializeField] Image body;
        [SerializeField] RectTransform hpFill;

        Image _hpFillImage;
        Sprite[] _walkFrames;
        Sprite[] _frontFrames;
        Sprite[] _backFrames;
        Sprite _frontSprite;
        Sprite _backSprite;
        // 2 trang thai that cho quai thuong: DI (2 khung) va DANH (gong don -> vung don)
        Sprite _frontWalkB;
        Sprite _backWalkB;
        Sprite _windupSprite;
        Sprite _punchSprite;
        bool _hasStates;
        bool _strikeRanged;
        float _facing = 1f;
        bool _isBack;
        float _animTime;
        float _animFps = 7f;
        float _skillAnimTimer;
        float _skillAnimDur = 0.72f;
        float _baseScale = 1f;
        float _spawnT = 1f;
        float _flash;
        float _punch;
        float _punchDir;
        float _attackStrike;
        Vector2 _attackStrikeDir;
        bool _inCombatStance;
        float _lastRatio = -1f;
        Color _baseTint = Color.white;
        Color _statusColor = Color.white;
        bool _tinted;

        public RectTransform Rect
        {
            get { return (RectTransform)transform; }
        }

        public void Setup(Sprite sprite, float scale)
        {
            Setup(sprite, scale, MonsterBarColor);
        }

        public void Setup(Sprite sprite, float scale, Color barColor)
        {
            _frontSprite = sprite;
            _backSprite = sprite;
            _facing = 1f;
            _isBack = false;
            Setup(null, sprite, scale, barColor, Color.white);
        }

        /// <summary>Khoi tao quai 4 huong (2 mat Truoc/Lung x 2 chieu Trai/Phai).</summary>
        public void SetupDirectional(Sprite front, Sprite back, float scale, Color? barColor = null)
        {
            _frontFrames = null;
            _backFrames = null;
            _frontSprite = front;
            _backSprite = back != null ? back : front;
            _facing = 1f;
            _isBack = false;
            _skillAnimTimer = 0f;
            Setup(null, front, scale, barColor ?? MonsterBarColor, Color.white);
        }

        /// <summary>
        /// Gan them 2 trang thai cho quai thuong (goi SAU SetupDirectional): buoc chan thu 2 (truoc/lung), gong don, vung don.
        /// Thieu art thi quai van chay bang hieu ung cu.
        /// </summary>
        public void SetupStates(Sprite frontWalkB, Sprite backWalkB, Sprite windup, Sprite punch)
        {
            _frontWalkB = frontWalkB;
            _backWalkB = backWalkB != null ? backWalkB : frontWalkB;
            _windupSprite = windup;
            _punchSprite = punch;
            _hasStates = frontWalkB != null && windup != null && punch != null;
        }

        /// <summary>Khoi tao BOSS 4 huong da frame (8 frame Truoc + 8 frame Lung: 0..3 Walk, 4..7 Special Skill!).</summary>
        public void SetupDirectionalAnimated(Sprite[] frontFrames, Sprite[] backFrames, float scale, Color? barColor = null, float fps = 6.5f)
        {
            _frontFrames = frontFrames;
            _backFrames = (backFrames != null && backFrames.Length > 0) ? backFrames : frontFrames;
            _frontSprite = (frontFrames != null && frontFrames.Length > 0) ? frontFrames[0] : null;
            _backSprite = (_backFrames != null && _backFrames.Length > 0) ? _backFrames[0] : _frontSprite;
            _facing = 1f;
            _isBack = false;
            _skillAnimTimer = 0f;
            Setup(null, _frontSprite, scale, barColor ?? MonsterBarColor, Color.white, fps);
        }

        /// <summary>Kich hoat chu ky 4 frame tung chieu dac biet (frame 4 -> 5 -> 6 -> 7) cua Boss!</summary>
        public void TriggerSkillAnim(float duration = 0.76f)
        {
            _skillAnimDur = Mathf.Max(0.25f, duration);
            _skillAnimTimer = _skillAnimDur;
        }

        /// <summary>Cap nhat 4 huong di chuyen cua quai theo vector tiep tuyen duong cong:
        /// - Di Len + Phai -> mat Lung + lat Phai (-1)
        /// - Di Len + Trai -> mat Lung + huong Trai (+1)
        /// - Di Xuong + Phai -> mat Truoc + lat Phai (-1)
        /// - Di Xuong + Trai -> mat Truoc + huong Trai (+1)</summary>
        public void SetDirection(Vector2 moveDir)
        {
            if (Mathf.Abs(moveDir.x) > 0.0004f)
                _facing = moveDir.x > 0f ? -1f : 1f;
            // Khi dang vao anim danh / tung chieu -> LUON giu art MAT TRUOC, chi xoay trai/phai!
            bool inAttackAnim = _inCombatStance || _attackStrike > 0f || _skillAnimTimer > 0f;
            bool wantBack = !inAttackAnim && (moveDir.y > 0.0006f);
            if (wantBack != _isBack)
            {
                _isBack = wantBack;
                if (_frontFrames == null)
                {
                    Sprite target = _isBack ? _backSprite : _frontSprite;
                    if (target != null && body != null) body.sprite = target;
                }
            }
        }

        /// <summary>Khoi tao quai/linh co bo frame di bo (2-4 frame Chibi) + mau nen tuy chon theo chung loai.</summary>
        public void SetupAnimated(Sprite[] walkFrames, float scale, Color barColor, Color baseTint, float fps = 7f)
        {
            Sprite first = (walkFrames != null && walkFrames.Length > 0) ? walkFrames[0] : null;
            Setup(walkFrames, first, scale, barColor, baseTint, fps);
        }

        void Setup(Sprite[] walkFrames, Sprite sprite, float scale, Color barColor, Color baseTint, float fps = 7f)
        {
            _walkFrames = (walkFrames != null && walkFrames.Length > 1) ? walkFrames : null;
            _hasStates = false;
            _strikeRanged = false;
            _animTime = Random.Range(0f, 3f);
            _animFps = fps;
            _baseTint = baseTint;
            _statusColor = baseTint;

            body.sprite = sprite;
            body.preserveAspect = true;
            body.color = _baseTint;
            body.rectTransform.localRotation = Quaternion.identity;
            body.rectTransform.localScale = Vector3.one;
            body.rectTransform.anchoredPosition = Vector2.zero;
            _baseScale = scale;
            _spawnT = 0f;
            _flash = 0f;
            _punch = 0f;
            _attackStrike = 0f;
            _inCombatStance = false;
            _tinted = false;
            Rect.localScale = Vector3.one * (scale * 0.25f);
            _lastRatio = -1f;
            if (_hpFillImage == null && hpFill != null) _hpFillImage = hpFill.GetComponent<Image>();
            if (_hpFillImage != null) _hpFillImage.color = barColor;
            SetHp(1f);
        }

        public void SetHp(float ratio)
        {
            if (Mathf.Approximately(ratio, _lastRatio)) return;
            _lastRatio = ratio;
            hpFill.anchorMax = new Vector2(Mathf.Clamp01(ratio), 1f);
        }

        public void Flash()
        {
            _flash = 0.12f;
        }

        /// <summary>Nhuom mau trang thai len than quai: Dong bang (Sylva), Choang (Aldric), Slow (Bang/Beam), Burn (Lua).</summary>
        public void SetStatusTint(bool slowed, bool burning, bool stunned = false, bool frozen = false)
        {
            Color target = frozen ? FrozenTint : (stunned ? StunTint : (slowed ? SlowTint : (burning ? BurnTint : _baseTint)));
            if (_statusColor == target) return;
            _statusColor = target;
            if (_flash <= 0f) body.color = _statusColor;
        }

        /// <summary>Giat lui / lao nhe khi dinh don hoac chem (dirY > 0 lao len, dirY < 0 giat xuong).</summary>
        public void Punch(float dirY)
        {
            _punch = 1f;
            _punchDir = dirY;
        }

        /// <summary>Chuyen quai sang tu the giao tranh (dung chan, mac dinh dung art MAT TRUOC va chi xoay trai/phai!).</summary>
        public void SetCombatStance(bool engaged, Vector2 dirToHero)
        {
            _inCombatStance = engaged;
            if (engaged)
            {
                if (Mathf.Abs(dirToHero.x) > 0.0004f)
                    _facing = dirToHero.x > 0f ? -1f : 1f;
                // Khi vao anim danh: mac dinh dung art MAT TRUOC, chi xoay trai/phai!
                if (_isBack)
                {
                    _isBack = false;
                    if (_frontFrames == null && _frontSprite != null && body != null) body.sprite = _frontSprite;
                }
                if (_attackStrike <= 0f)
                {
                    body.rectTransform.localRotation = Quaternion.identity;
                    body.rectTransform.localScale = new Vector3(_facing, 1f, 1f);
                }
            }
        }

        /// <summary>Hoat anh vung don tan cong co dinh huong ve phia Hero (dung art MAT TRUOC, chi xoay trai/phai!).</summary>
        public void TriggerAttackStrike(Vector2 dirToHero, bool ranged = false)
        {
            _strikeRanged = ranged;
            _attackStrike = 1f;
            _attackStrikeDir = dirToHero.sqrMagnitude > 0.0001f ? dirToHero.normalized : new Vector2(_facing < 0 ? 1f : -1f, 0f);
            if (Mathf.Abs(_attackStrikeDir.x) > 0.0004f)
                _facing = _attackStrikeDir.x > 0f ? -1f : 1f;
            _isBack = false;
            if (_frontFrames == null && _frontSprite != null && body != null) body.sprite = _frontSprite;
            if (_frontFrames != null && _frontFrames.Length >= 8)
                TriggerSkillAnim(0.50f);
        }

        /// <summary>Nghieng lac + nhun dan hoi buoc di cho linh va quai (chi chay khi dang di bo, khong de len don danh!).</summary>
        public void SetWaddle(float phase, float maxAngle = 6.5f)
        {
            if (_inCombatStance || _attackStrike > 0f) return;
            // Da co khung hinh buoc chan that -> giam nhun/lac gia de khong thanh "nhun nhun"
            float soft = _hasStates ? 0.4f : 1f;
            float ang = Mathf.Sin(phase) * maxAngle * soft;
            body.rectTransform.localRotation = Quaternion.Euler(0f, 0f, ang);
            float sq = Mathf.Sin(phase * 2f) * 0.055f * soft;
            body.rectTransform.localScale = new Vector3((1f + sq) * _facing, 1f - sq, 1f);
        }

        void Update()
        {
            float dt = Time.unscaledDeltaTime;

            if (_frontFrames != null && _frontFrames.Length >= 8)
            {
                bool attacking = _inCombatStance || _attackStrike > 0f || _skillAnimTimer > 0f;
                Sprite[] sheet = (!attacking && _isBack && _backFrames != null && _backFrames.Length >= 8) ? _backFrames : _frontFrames;
                int frameIdx;
                if (_skillAnimTimer > 0f)
                {
                    _skillAnimTimer = Mathf.Max(0f, _skillAnimTimer - dt);
                    float prog = 1f - (_skillAnimTimer / Mathf.Max(0.05f, _skillAnimDur));
                    frameIdx = 4 + Mathf.Clamp(Mathf.FloorToInt(prog * 4f), 0, 3);
                }
                else
                {
                    _animTime += dt * _animFps;
                    frameIdx = Mathf.FloorToInt(_animTime) % 4;
                }
                if (body.sprite != sheet[frameIdx]) body.sprite = sheet[frameIdx];
            }
            else if (_hasStates)
            {
                Sprite want;
                if (_attackStrike > 0f)
                {
                    // Danh: 0..38% gong don, 38..80% vung don, con lai ve the dung
                    float sp = 1f - _attackStrike;
                    want = sp < 0.38f ? _windupSprite : (sp < 0.80f ? _punchSprite : _frontSprite);
                }
                else if (_inCombatStance)
                {
                    want = _frontSprite;   // Dung giao tranh cho dot danh ke tiep
                }
                else
                {
                    _animTime += dt * _animFps;
                    bool stepB = (Mathf.FloorToInt(_animTime) & 1) == 1;
                    want = _isBack ? (stepB ? _backWalkB : _backSprite) : (stepB ? _frontWalkB : _frontSprite);
                }
                if (want != null && body.sprite != want) body.sprite = want;
            }
            else if (_walkFrames != null && _walkFrames.Length > 0)
            {
                _animTime += dt * _animFps;
                int len = _walkFrames.Length;
                int idx;
                if (len == 3)
                {
                    // Chu ky ping-pong 0 -> 1 -> 2 -> 1 (Trai -> Giua -> Phai -> Giua) muot hon han!
                    int step = Mathf.FloorToInt(_animTime) % 4;
                    idx = step == 3 ? 1 : step;
                }
                else
                {
                    idx = Mathf.FloorToInt(_animTime) % len;
                }
                if (body.sprite != _walkFrames[idx]) body.sprite = _walkFrames[idx];
            }

            if (_spawnT < 1f)
            {
                _spawnT = Mathf.Min(1f, _spawnT + dt * 5.5f);
                float bump = 1f + 0.22f * Mathf.Sin(_spawnT * Mathf.PI);
                Rect.localScale = Vector3.one * (_baseScale * Mathf.Lerp(0.35f, 1f, _spawnT) * bump);
            }

            if (_attackStrike > 0f)
            {
                _attackStrike = Mathf.Max(0f, _attackStrike - dt * (_hasStates ? 2.6f : 3.8f));
                float p = 1f - _attackStrike; // 0 -> 1
                // Wind-up lui nhe (0..0.28), lao manh ve phia Hero (0.28..0.60), thu ve (0.60..1.0)
                float thrust = p < 0.28f
                    ? Mathf.Lerp(0f, -7f, p / 0.28f)
                    : (p < 0.60f ? Mathf.Lerp(-7f, 22f, (p - 0.28f) / 0.32f) : Mathf.Lerp(22f, 0f, (p - 0.60f) / 0.40f));
                // Quai danh xa dung yen niem chu / phong phep, khong lao vao Hero
                float move = _strikeRanged ? 0.15f : (_hasStates ? 0.7f : 1f);
                body.rectTransform.anchoredPosition = _attackStrikeDir * (thrust * move);
                float tilt = p < 0.28f ? 10f : (p < 0.65f ? -14f : 0f);
                if (_hasStates || _strikeRanged) tilt *= 0.35f;
                body.rectTransform.localRotation = Quaternion.Euler(0f, 0f, tilt * _facing);
                float stretch = (p >= 0.28f && p <= 0.60f && !_strikeRanged && !_hasStates) ? 1.14f : 1f;
                body.rectTransform.localScale = new Vector3(stretch * _facing, 2f - stretch, 1f);
            }
            else if (_punch > 0f)
            {
                _punch = Mathf.Max(0f, _punch - dt * 7f);
                float off = Mathf.Sin(_punch * Mathf.PI) * 16f * _punchDir;
                body.rectTransform.anchoredPosition = new Vector2(0f, off);
            }
            else if (_inCombatStance)
            {
                body.rectTransform.anchoredPosition = Vector2.zero;
            }

            if (_flash > 0f)
            {
                _flash -= dt;
                body.color = Color.Lerp(_statusColor, new Color(1f, 0.45f, 0.45f, 1f), Mathf.Clamp01(_flash / 0.12f));
                _tinted = true;
            }
            else if (_tinted)
            {
                body.color = _statusColor;
                _tinted = false;
            }
        }
    }
}
