using MergeBoss.Data;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace MergeBoss.Arena
{
    /// <summary>1 o tren ban merge (prefab): hien thap, keo-tha, bam de mo khoa, canh bao Boss.</summary>
    public sealed class SlotView : MonoBehaviour,
        IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerClickHandler
    {
        [SerializeField] Image background;
        [SerializeField] Image towerImage;
        [SerializeField] Image turretImage; // Lop tren tach rieng (No / Phu thuy / Tien Bang / Xa thu) quay 4 huong doc lap!
        [SerializeField] Image lockImage;
        [SerializeField] Text tierText;
        [SerializeField] Text costText;
        [SerializeField] Image warningImage;
        [SerializeField] Text warningText;
        [SerializeField] Image statusOverlay;
        [SerializeField] Text statusText;

        ArenaView _owner;
        ArtConfig _art;
        int _curMapId = 1;
        int _curTier;
        bool _isSplit;            // true = De (towerImage) CO DINH, chi phan tren (turretImage) quay 4 huong!
        bool _attackAnimPlaying;
        float _attackAnimTime;
        const float AttackAnimDuration = 0.48f; // 8 frames / 0.48s = ~16.7 FPS cuc muot va ro tung nhip!
        int _lastFrame = -1;
        float _pop;
        float _kick;
        float _baseScale = 1f;
        float _facing = 1f;       // +1: quay Trai, -1: lat ngang quay Phai
        bool _showBack;           // true: nhin mat LUNG (quai o phia tren thap), false: mat TRUOC
        float _aimTilt;           // goc nghieng nhe khi ban
        float _targetAimTilt;
        float _aimHoldTimer;
        Vector2 _towerBasePos;
        bool _hasTowerBasePos;
        bool _dragging;
        bool _warned;
        bool _pulsePower;
        bool _pulseOverheat;
        bool _isFrozen;
        bool _isWarm;
        int _lastStatusKey = int.MinValue;

        /// <summary>ArenaView bat khi huong dan dong bang hinh: o dat dung yen hoan toan.</summary>
        public static bool Frozen;
        bool _mergeHint;
        Vector2 _turretBase;
        bool _hasTurretBase;
        const float TurretLiftArtPx = 3.5f;   // so pixel anh 48x48 nang phan tren (No, May ban da) len so voi tru

        /// <summary>Bat/tat nhap nhay goi y ghep (thap sang len + phong nhe theo nhip).</summary>
        public void SetMergeHint(bool on)
        {
            if (_mergeHint == on) return;
            _mergeHint = on;
            if (!on)
            {
                transform.localScale = Vector3.one;
                if (background != null) background.color = new Color(1f, 1f, 1f, 0f);
                if (towerImage != null) towerImage.color = Color.white;
                if (turretImage != null) turretImage.color = Color.white;
            }
        }

        bool _spawnPreview;
        /// <summary>Bao truoc: o nay sap nhan thap moi (vien xanh la nhap nhay nhe).</summary>
        public void SetSpawnPreview(bool on)
        {
            if (_spawnPreview == on) return;
            _spawnPreview = on;
            if (!on && !_mergeHint) { transform.localScale = Vector3.one; if (background != null) background.color = new Color(1f, 1f, 1f, 0f); }
        }

        public int Index { get; private set; }

        public RectTransform Rect
        {
            get { return (RectTransform)transform; }
        }

        public void Init(ArenaView owner, int index, ArtConfig art)
        {
            _owner = owner;
            Index = index;
            _art = art;
        }

        public void Pop()
        {
            _pop = 1f;
        }

        /// <summary>Kich hoat chuoi 8-frame animation tan cong cua thap 3/4 + nhip giat nhe!</summary>
        public void Kick()
        {
            if (_curTier > 0)
            {
                _attackAnimPlaying = true;
                _attackAnimTime = 0f;
                _lastFrame = -1;
                ApplyTowerFrame(1); // nhay ngay vao pha nap/ban cho cam giac phan hoi tuc thi
            }
            if (_pop <= 0f) _kick = 1f;
        }

        void ApplyTowerFrame(int frame)
        {
            if (_art == null || towerImage == null || _curTier <= 0) return;
            int frameKey = frame + (_showBack ? 100 : 0);
            if (frameKey == _lastFrame) return;
            _lastFrame = frameKey;
            if (_isSplit && turretImage != null)
            {
                turretImage.sprite = _art.TowerFrame(_curTier, frame, _showBack);
            }
            else
            {
                towerImage.sprite = _art.TowerFrame(_curTier, frame, _showBack);
            }
        }

        /// <summary>Khi vao anim danh, mac dinh dung art MAT TRUOC va chi lat dung huong Trai/Phai ve phia muc tieu!</summary>
        public void AimAt(Vector2 dir, int tier)
        {
            if (dir.sqrMagnitude < 4f) return;
            if (Mathf.Abs(dir.x) > 6f)
                _facing = dir.x > 0f ? -1f : 1f;

            if (_showBack)
            {
                _showBack = false;
                _lastFrame = -1;
                ApplyTowerFrame(_attackAnimPlaying ? 1 : 0);
            }

            if (tier <= 3)
            {
                // No (tier 1-2) va May ban da (tier 3): xoay phan tren CHINH XAC ve huong muc tieu (art huong sang TRAI; da lat khi muc tieu ben phai)
                float ang = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                float tilt = Mathf.DeltaAngle(0f, _facing > 0f ? ang - 180f : ang);
                _targetAimTilt = Mathf.Clamp(tilt, -80f, 80f);
            }
            else
            {
                float dyNorm = Mathf.Clamp(dir.y / Mathf.Max(60f, dir.magnitude), -1f, 1f);
                _targetAimTilt = -dyNorm * 5f * _facing;
            }
            _aimHoldTimer = 0.85f;
            if (_pop <= 0f && towerImage != null) ApplyScale(_baseScale);
        }

        /// <summary>Dat goc xoay no NGAY (khong lerp) de mui ten xuat phat dung dau no vua xoay.</summary>
        public void SnapAim()
        {
            _aimTilt = _targetAimTilt;
            if (towerImage == null) return;
            if (_isSplit && turretImage != null)
            {
                towerImage.rectTransform.localRotation = Quaternion.identity;
                turretImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, _aimTilt);
            }
            else
            {
                towerImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, _aimTilt);
            }
        }

        /// <summary>Toa do pixel (anh 48x48, goc duoi-trai) cua DAU NO - noi mui ten bat dau bay. Chi tier 1-2 (No).</summary>
        static bool BowHeadArt(int tier, out float x, out float y)
        {
            x = 0f; y = 0f;
            if (tier == 1) { x = 12.5f; y = 30f; return true; }
            if (tier == 2) { x = 11.5f; y = 30f; return true; }
            if (tier == 3) { x = 17.5f; y = 39.5f; return true; }   // dau can nem da luc tha da
            return false;
        }

        /// <summary>Vi tri THE GIOI cua dau no (da tinh lat Trai/Phai + goc xoay + co gian). false neu tier khong phai no.</summary>
        public bool TryGetBowHeadWorld(int tier, out Vector3 world)
        {
            world = Vector3.zero;
            float hx, hy;
            if (!BowHeadArt(tier, out hx, out hy)) return false;
            Image img = (_isSplit && turretImage != null) ? turretImage : towerImage;
            if (img == null || !img.enabled) return false;
            RectTransform rt = img.rectTransform;
            Rect r = rt.rect;
            Vector3 local = new Vector3(
                (hx - 24f) / 48f * r.width + (0.5f - rt.pivot.x) * r.width,
                (hy - 24f) / 48f * r.height + (0.5f - rt.pivot.y) * r.height, 0f);
            world = rt.TransformPoint(local);
            return true;
        }

        public void SetState(bool unlocked, int tier, string cost, bool canAfford, bool highlight, bool dragging, int mapId = 1)
        {
            if (_art != null)
            {
                Sprite pad = _art.SlotPad(mapId, unlocked);
                if (pad != null)
                {
                    background.type = Image.Type.Simple;
                    background.preserveAspect = false;
                    background.sprite = pad;
                }
            }

            Color bg;
            if (!unlocked) bg = new Color(0.86f, 0.84f, 0.82f, 0.94f);
            else if (highlight) bg = new Color(1f, 0.96f, 0.42f, 1f);
            else if (tier > 0) bg = new Color(0.95f, 0.95f, 0.92f, 0.78f);
            else bg = Color.white;
            // Bai dat + bang chi dan da duoc VE SAN trong anh nen map: o dang mo thi an bai cua SlotView, tranh 2 bai chong len nhau (nhin nhu 2 o)
            if (unlocked && !highlight) bg.a = 0f;
            else if (unlocked) bg.a = 0.45f;
            background.color = bg;

            lockImage.enabled = !unlocked;
            bool showCost = !unlocked && !string.IsNullOrEmpty(cost);
            costText.gameObject.SetActive(showCost);
            if (showCost)
            {
                costText.text = cost;
                costText.color = canAfford ? new Color(0.75f, 1f, 0.75f, 1f) : Color.white;
            }

            bool has = unlocked && tier > 0;
            towerImage.enabled = has;
            if (turretImage != null) turretImage.enabled = false;
            tierText.enabled = has;
            EnsureTierBadge();
            if (_tierBadge != null) _tierBadge.gameObject.SetActive(has);
            if (!has)
            {
                _curTier = 0;
                _isSplit = false;
                _attackAnimPlaying = false;
                _lastFrame = -1;
                _facing = 1f;
                _showBack = false;
                _aimTilt = 0f;
                _targetAimTilt = 0f;
                towerImage.rectTransform.localRotation = Quaternion.identity;
                if (turretImage != null) turretImage.rectTransform.localRotation = Quaternion.identity;
                return;
            }

            bool unitChanged = (_curMapId != mapId || _curTier != tier);
            _curMapId = mapId;
            _curTier = tier;
            _isSplit = _art != null && _art.HasSeparateTurret(tier) && turretImage != null;
            if (unitChanged) { _facing = 1f; _showBack = false; }

            float a = dragging ? 0.3f : 1f;
            if (_isSplit)
            {
                towerImage.sprite = _art.TowerBase(tier);
                towerImage.rectTransform.localRotation = Quaternion.identity;
                turretImage.enabled = true;
                turretImage.color = new Color(1f, 1f, 1f, a);
            }
            if (unitChanged || !_attackAnimPlaying)
            {
                _lastFrame = -1;
                ApplyTowerFrame(0);
            }
            towerImage.color = new Color(1f, 1f, 1f, a);
            tierText.text = "Lv." + tier;   // ghi ro "Lv." de nguoi choi biet day la cap thap
            tierText.color = new Color(1f, 0.95f, 0.45f, a);
            if (_tierBadge != null) _tierBadge.color = new Color(0.05f, 0.05f, 0.08f, 0.72f * a);

            _baseScale = 0.78f + 0.025f * tier;
            if (_pop <= 0f) ApplyScale(_baseScale);

            // Nang phan No / May ban da len cao hon 1 chut tren tru (diem dat tren tru hoi thap)
            if (_isSplit && turretImage != null)
            {
                if (!_hasTurretBase) { _turretBase = turretImage.rectTransform.anchoredPosition; _hasTurretBase = true; }
                float liftArt = tier <= 3 ? TurretLiftArtPx : 0f;
                turretImage.rectTransform.anchoredPosition = _turretBase + new Vector2(0f, liftArt * turretImage.rectTransform.rect.height / 48f * _baseScale);
            }
        }

        /// <summary>Hien thi co che theo Chuong: Power Tile (Ch.2), Dong bang (Ch.3), Qua nhiet (Ch.4).</summary>
        public void SetChapterState(bool unlocked, bool isPowerTile, float powerMul, int freezeHits, float heat, bool overheated)
        {
            if (statusOverlay == null || statusText == null) return;
            if (!unlocked)
            {
                if (_lastStatusKey != -1)
                {
                    _lastStatusKey = -1;
                    _pulsePower = false;
                    _pulseOverheat = false;
                    statusOverlay.enabled = false;
                    statusText.enabled = false;
                }
                return;
            }

            int heatPct = Mathf.RoundToInt(Mathf.Clamp01(heat) * 100f);
            int powerTenths = Mathf.RoundToInt(powerMul * 10f);
            int key = (isPowerTile ? 1 : 0) | (freezeHits << 2) | ((overheated ? 1 : 0) << 5) | ((heatPct / 5) << 6) | (powerTenths << 12);
            if (key == _lastStatusKey) return;
            _lastStatusKey = key;

            _pulsePower = false;
            _pulseOverheat = false;
            _isFrozen = freezeHits > 0;
            _isWarm = !overheated && heatPct >= 70;

            if (freezeHits > 0)
            {
                statusOverlay.enabled = true;
                statusOverlay.color = new Color(0.42f, 0.88f, 1f, 0.48f);
                statusText.enabled = true;
                statusText.text = "BĂNG " + freezeHits;
                statusText.color = new Color(0.88f, 0.98f, 1f, 1f);
            }
            else if (overheated)
            {
                _pulseOverheat = true;
                statusOverlay.enabled = true;
                statusOverlay.color = new Color(1f, 0.25f, 0.1f, 0.45f);
                statusText.enabled = true;
                statusText.text = "NÓNG! CHẠM";
                statusText.color = new Color(1f, 0.92f, 0.45f, 1f);
            }
            else if (isPowerTile)
            {
                _pulsePower = true;
                statusOverlay.enabled = true;
                statusOverlay.color = new Color(1f, 0.85f, 0.2f, 0.28f);
                statusText.enabled = true;
                string pTag = "x" + powerMul.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
                statusText.text = heatPct >= 35 ? pTag + " " + heatPct + "%" : pTag + " TỐC";
                statusText.color = new Color(1f, 0.96f, 0.55f, 1f);
            }
            else if (heatPct >= 35)
            {
                statusOverlay.enabled = true;
                float alpha = Mathf.Lerp(0.10f, 0.34f, (heatPct - 35f) / 65f);
                statusOverlay.color = new Color(1f, 0.42f, 0.12f, alpha);
                statusText.enabled = true;
                statusText.text = heatPct + "%";
                statusText.color = new Color(1f, 0.78f, 0.4f, 1f);
            }
            else
            {
                statusOverlay.enabled = false;
                statusText.enabled = false;
            }
        }

        /// <summary>Boss bao hieu sap danh o nay: nhap nhay do + dem nguoc.</summary>
        public void SetWarning(bool on, float secondsLeft = 0f)
        {
            _warned = on;
            warningImage.enabled = on;
            if (warningText == null) return;
            warningText.enabled = on;
            if (on) warningText.text = "! " + secondsLeft.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture);
        }

        void ApplyScale(float s)
        {
            if (_isSplit && turretImage != null)
            {
                // De thap CO DINH 100% khong bao gio lat nguoc! Chi phan tren (turretImage) lat Trai/Phai!
                towerImage.rectTransform.localScale = new Vector3(s, s, 1f);
                turretImage.rectTransform.localScale = new Vector3(s * _facing, s, 1f);
            }
            else
            {
                towerImage.rectTransform.localScale = new Vector3(s * _facing, s, 1f);
            }
            float ts = Mathf.Max(0.8f, s);
            tierText.rectTransform.localScale = new Vector3(ts, ts, 1f);
        }

        // ---------------- Huy hieu CAP THAP (de nhin): nen toi + chu to co vien, nam giua phia duoi o ----------------
        Image _tierBadge;
        bool _tierStyled;

        void EnsureTierBadge()
        {
            if (_tierStyled || tierText == null) return;
            _tierStyled = true;
            var tr = tierText.rectTransform;
            tr.anchorMin = new Vector2(0.20f, 0.02f);
            tr.anchorMax = new Vector2(0.80f, 0.27f);
            tr.offsetMin = Vector2.zero;
            tr.offsetMax = Vector2.zero;
            tierText.alignment = TextAnchor.MiddleCenter;
            tierText.fontStyle = FontStyle.Bold;
            tierText.resizeTextForBestFit = true;
            tierText.resizeTextMinSize = 20;
            tierText.resizeTextMaxSize = 46;
            var ol = tierText.GetComponent<Outline>();
            if (ol == null) ol = tierText.gameObject.AddComponent<Outline>();
            ol.effectColor = new Color(0f, 0f, 0f, 0.95f);
            ol.effectDistance = new Vector2(2f, -2f);
            var go = new GameObject("TierBadge", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            go.transform.SetParent(tr.parent, false);
            go.transform.SetSiblingIndex(tr.GetSiblingIndex());   // nam NGAY DUOI chu
            var brt = (RectTransform)go.transform;
            brt.anchorMin = new Vector2(0.17f, 0.01f);
            brt.anchorMax = new Vector2(0.83f, 0.29f);
            brt.offsetMin = Vector2.zero;
            brt.offsetMax = Vector2.zero;
            _tierBadge = go.GetComponent<Image>();
            _tierBadge.raycastTarget = false;
            _tierBadge.color = new Color(0.05f, 0.05f, 0.08f, 0.72f);
        }

        void Update()
        {
            if (_mergeHint && !Frozen)
            {
                float p = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 8f);
                transform.localScale = Vector3.one * (1f + 0.12f * p);   // phong nhe thoi: phong to qua se de len o ke ben, nhin nhu loi hien thi
                Color glow = Color.Lerp(Color.white, new Color(1f, 0.86f, 0.10f, 1f), p);
                if (background != null) background.color = new Color(1f, 0.92f, 0.25f, 0.45f + 0.55f * p);   // bai dat sang len theo nhip
                if (towerImage != null) towerImage.color = glow;
                if (turretImage != null) turretImage.color = glow;
            }
            else if (_spawnPreview && !Frozen && background != null)
            {
                float q = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 7f);
                background.color = new Color(0.35f, 1f, 0.45f, 0.45f + 0.55f * q);
                transform.localScale = Vector3.one * (1f + 0.07f * q);
            }


            if (!_hasTowerBasePos && towerImage != null)
            {
                _towerBasePos = towerImage.rectTransform.anchoredPosition;
                _hasTowerBasePos = true;
            }

            if (Frozen) return;   // huong dan dang dong bang: khong nhap nhay / rung / nhip nao nua

            if (_warned)
            {
                Color c = warningImage.color;
                c.a = 0.35f + 0.3f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 8f));
                warningImage.color = c;
            }
            else if (_pulseOverheat && statusOverlay != null)
            {
                Color c = statusOverlay.color;
                c.a = 0.30f + 0.26f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 7f));
                statusOverlay.color = c;
            }
            else if (_pulsePower && statusOverlay != null)
            {
                Color c = statusOverlay.color;
                c.a = 0.18f + 0.16f * Mathf.Abs(Mathf.Sin(Time.unscaledTime * 3.5f));
                statusOverlay.color = c;
            }

            // Rung nhe khi nong sap qua nhiet / qua nhiet hoac run ray khi bi dong bang
            if (_hasTowerBasePos && towerImage != null && towerImage.enabled)
            {
                Vector2 offset = Vector2.zero;
                if (_pulseOverheat || _isWarm)
                {
                    float mag = _pulseOverheat ? 4.5f : 2.0f;
                    offset = new Vector2(Mathf.Sin(Time.unscaledTime * 48f + Index) * mag, 0f);
                }
                else if (_isFrozen)
                {
                    offset = new Vector2(Mathf.Sin(Time.unscaledTime * 32f + Index) * 1.8f, 0f);
                }
                towerImage.rectTransform.anchoredPosition = _towerBasePos + offset;
                if (turretImage != null && turretImage.enabled)
                    turretImage.rectTransform.anchoredPosition = _towerBasePos + offset;
            }

            // Chay animation 8-frame (0..7) khi thap 3/4 tan cong tren ca 5 Ban Do!
            if (_curTier > 0 && towerImage != null && towerImage.enabled)
            {
                if (_attackAnimPlaying)
                {
                    _attackAnimTime += Time.unscaledDeltaTime;
                    int frame = Mathf.FloorToInt((_attackAnimTime / AttackAnimDuration) * 8f);
                    if (frame >= 8)
                    {
                        _attackAnimPlaying = false;
                        ApplyTowerFrame(0);
                    }
                    else
                    {
                        ApplyTowerFrame(Mathf.Clamp(frame, 0, 7));
                    }
                }
                else
                {
                    // Nhip song nhe khi nghi: thap phep/dung nham (Tier 6,7,9,10) chuyen nhe giua frame 0 va 7
                    int idleF = (_curTier == 6 || _curTier == 7 || _curTier >= 9)
                        && (Mathf.FloorToInt(Time.unscaledTime * 2.2f + Index) % 2 == 1) ? 7 : 0;
                    ApplyTowerFrame(idleF);
                }
            }

            // Xoay muot phan tren (neu thap tach 2 phan) hoac nguyen khoi (neu Golem/Nguoi Lua/Tesla)
            if (towerImage != null && towerImage.enabled)
            {
                if (_aimHoldTimer > 0f) _aimHoldTimer = Mathf.Max(0f, _aimHoldTimer - Time.unscaledDeltaTime);
                float goalTilt = _aimHoldTimer > 0f ? _targetAimTilt : 0f;
                _aimTilt = Mathf.Lerp(_aimTilt, goalTilt, Mathf.Clamp01(Time.unscaledDeltaTime * 14f));
                if (_isSplit && turretImage != null)
                {
                    towerImage.rectTransform.localRotation = Quaternion.identity;
                    turretImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, _aimTilt);
                }
                else
                {
                    towerImage.rectTransform.localRotation = Quaternion.Euler(0f, 0f, _aimTilt);
                }
            }

            if (_pop > 0f)
            {
                _pop = Mathf.Max(0f, _pop - Time.unscaledDeltaTime * 4f);
                ApplyScale(_baseScale * (1f + 0.35f * Mathf.Sin(_pop * Mathf.PI)));
                return;
            }

            if (_kick > 0f)
            {
                _kick = Mathf.Max(0f, _kick - Time.unscaledDeltaTime * 6.5f);
                float t = 1f - _kick;
                float sx, sy;
                if (t < 0.35f)
                {
                    float k = t / 0.35f;
                    sx = Mathf.Lerp(1f, 1.22f, k);
                    sy = Mathf.Lerp(1f, 0.78f, k);
                }
                else
                {
                    float k = (t - 0.35f) / 0.65f;
                    float spring = Mathf.Sin(k * Mathf.PI);
                    sx = Mathf.Lerp(1.22f, 1f, k) - 0.10f * spring;
                    sy = Mathf.Lerp(0.78f, 1f, k) + 0.16f * spring;
                }
                if (_isSplit && turretImage != null)
                {
                    // De thap dung vung, chi phan No/Phu Thuy/Tien Bang giat dan hoi khi ban!
                    towerImage.rectTransform.localScale = new Vector3(_baseScale, _baseScale, 1f);
                    turretImage.rectTransform.localScale = new Vector3(_baseScale * sx * _facing, _baseScale * sy, 1f);
                }
                else
                {
                    towerImage.rectTransform.localScale = new Vector3(_baseScale * sx * _facing, _baseScale * sy, 1f);
                }
                return;
            }

            // Anim tho nhe (Idle breathing)
            if (towerImage != null && towerImage.enabled)
            {
                float breath = Mathf.Sin(Time.unscaledTime * 2.8f + Index * 1.3f) * 0.032f;
                if (_isSplit && turretImage != null)
                {
                    towerImage.rectTransform.localScale = new Vector3(_baseScale, _baseScale, 1f);
                    turretImage.rectTransform.localScale = new Vector3(_baseScale * (1f + breath) * _facing, _baseScale * (1f - breath), 1f);
                }
                else
                {
                    towerImage.rectTransform.localScale = new Vector3(_baseScale * (1f + breath) * _facing, _baseScale * (1f - breath), 1f);
                }
            }
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_owner == null || !_owner.CanDrag(Index))
            {
                _dragging = false;
                return;
            }
            _dragging = true;
            _owner.BeginDrag(Index, eventData.position);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_dragging) _owner.DragMove(eventData.position);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!_dragging) return;
            _dragging = false;
            _owner.EndDrag();
        }

        public void OnDrop(PointerEventData eventData)
        {
            if (_owner == null || eventData.pointerDrag == null) return;
            var src = eventData.pointerDrag.GetComponent<SlotView>();
            if (src != null) _owner.Drop(src.Index, Index);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData != null && eventData.dragging) return;
            if (_owner != null) _owner.SlotClicked(Index);
        }
    }
}
