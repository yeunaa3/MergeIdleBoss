using System;
using System.Collections.Generic;
using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;

namespace MergeBoss.UI
{
    public sealed class ArenaBattleArgs
    {
        public MergeGame Game;
        public ArenaFighter Me;
        public ArenaFighter Foe;
        public int Index;
        public bool Dungeon;        // tran Ham Nguc (doi thu la quai)
        public int MonsterIndex;
    }

    /// <summary>
    /// Tran DAU TRUONG toan man hinh (Resources/UI/ArenaBattleModal): san dau la ma rong nhu ban do thuong, hai Tuong chay toi nhau,
    /// tha chieu (co thanh hoi chieu + hieu ung ky nang nhu luc choi thuong). Het tran hien THANG / THUA + thuong.
    /// </summary>
    public sealed class ArenaBattleModal : BaseModal
    {
        public const string ResourceKey = "UI/ArenaBattleModal";
        const float ArenaFeetY = 0.295f;   // do cao chan Tuong tren san Dau Truong (khop vong ky hieu cua ArenaBg)
        const float DungeonFeetY = 0.185f; // san Ham Nguc thap hon: dung giua vong do duoi chan
        private float FeetY { get { return _args != null && _args.Dungeon ? DungeonFeetY : ArenaFeetY; } }

        /// <summary>Phat ra khi dong man ket qua (de danh sach Dau Truong lam moi).</summary>
        public static event Action Closed;

        [SerializeField] private ArtConfig art;
        [SerializeField] private RectTransform stage;
        [SerializeField] private RectTransform[] heroRect;
        [SerializeField] private Image[] heroImage;
        [SerializeField] private RectTransform[] hpFill;
        [SerializeField] private Text[] hpText;
        [SerializeField] private RectTransform[] skillFill;
        [SerializeField] private Text[] skillText;
        [SerializeField] private Text[] nameText;
        [SerializeField] private Image[] avatarImage;
        [SerializeField] private Text[] floaters;
        [SerializeField] private Image[] fxImages;
        [SerializeField] private Text bannerText;
        [SerializeField] private Button speedButton;
        [SerializeField] private Text speedLabel;

        [SerializeField] private GameObject resultRoot;
        [SerializeField] private Text resultTitle;
        [SerializeField] private RewardRow resultRewards;
        [SerializeField] private ResultFx resultFx;
        [SerializeField] private Text resultLine3;
        [SerializeField] private Text resultRank;
        [SerializeField] private Text resultAttempts;
        [SerializeField] private Button claimButton;

        private struct PendingHit
        {
            public float Delay;
            public int Side;
            public float Amount;
            public bool Crit;
            public bool FromSkill;
        }

        private ArenaBattleArgs _args;
        private ArenaDuel _duel;
        private bool _active;
        private float _intro;
        private float _endTimer;
        private float _clock;
        private float _speed = 1f;
        private bool _resultShown;
        private readonly float[] _flash = new float[2];
        private readonly float[] _lastX = new float[2];
        private readonly float[] _moveTimer = new float[2];
        private readonly float[] _skillAnim = new float[2];
        private readonly float[] _deadAnim = new float[2];
        private readonly List<PendingHit> _pending = new List<PendingHit>();
        private float _nextDelay;
        private float _shake;
        private float _bannerTimer;
        private float[] _fT;
        private Vector2[] _fPos;
        private int _fNext;
        private System.Random _visRng;
        private Image _bgImage;
        private Sprite _arenaBgSprite;
        private static readonly Vector2 HeroSize = new Vector2(230f, 253f);

        // Quai con tren khan dai co vu
        private readonly List<RectTransform> _cheerRt = new List<RectTransform>();
        private readonly List<Image> _cheerImg = new List<Image>();
        private readonly List<int> _cheerSpecies = new List<int>();
        private readonly List<float> _cheerPhase = new List<float>();
        private float _cheerBoost;

        // Hieu ung (tia, vong ky nang, nhat chem...)
        private float[] _xDelay, _xT, _xDur, _xS0, _xS1, _xFromX, _xToX, _xFromY, _xToY;
        private bool[] _xFade, _xAim;
        private Color[] _xColor;
        private int _xNext;

        public static void Show(ArenaBattleArgs args)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, args),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _args = data as ArenaBattleArgs;
            _active = false;
            _resultShown = false;
            if (_args == null) return;

            _duel = new ArenaDuel(_args.Me, _args.Foe, Environment.TickCount);
            _visRng = new System.Random(Environment.TickCount ^ 0x5bd1);
            _intro = 2.4f;
            _endTimer = 0f;
            _clock = 0f;
            _speed = 1f;
            _shake = 0f;
            _bannerTimer = 0f;
            _nextDelay = 0f;
            _pending.Clear();
            for (int i = 0; i < 2; i++)
            {
                _flash[i] = 0f; _skillAnim[i] = 0f; _deadAnim[i] = 0f; _moveTimer[i] = 0f;
                _lastX[i] = _duel.X[i];
                ArenaFighter f = i == 0 ? _args.Me : _args.Foe;
                nameText[i].text = f.IsMonster ? f.Name + "  ĐỘ KHÓ " + f.Level : f.Name + "  LV." + f.Level;
                avatarImage[i].sprite = art != null ? (f.IsMonster ? MonsterSpriteFor(f, 0, 0) : art.HeroAvatar(f.Hero)) : null;
                heroImage[i].color = Color.white;
                heroRect[i].localRotation = Quaternion.identity;
                heroRect[i].sizeDelta = f.IsMonster ? new Vector2(210f, 210f) : HeroSize;
            }
            _fT = new float[floaters.Length];
            _fPos = new Vector2[floaters.Length];
            for (int i = 0; i < floaters.Length; i++) floaters[i].gameObject.SetActive(false);
            _fNext = 0;
            int n = fxImages.Length;
            _xDelay = new float[n]; _xT = new float[n]; _xDur = new float[n]; _xS0 = new float[n]; _xS1 = new float[n];
            _xFromX = new float[n]; _xToX = new float[n]; _xFromY = new float[n]; _xToY = new float[n];
            _xFade = new bool[n]; _xAim = new bool[n]; _xColor = new Color[n];
            for (int i = 0; i < n; i++) { fxImages[i].gameObject.SetActive(false); _xDur[i] = 0f; }
            _xNext = 0;
            stage.anchoredPosition = Vector2.zero;
            _cheerBoost = 0f;
            BuildCheerCrowd();
            SetupBackdrop(_args.Dungeon);
            resultRoot.SetActive(false);
            bannerText.gameObject.SetActive(true);
            bannerText.text = "SẴN SÀNG!";
            bannerText.color = new Color(1f, 0.9f, 0.3f, 1f);
            speedLabel.text = "TỐC ĐỘ x1";

            speedButton.SetClickListener(OnSpeedClicked);
            claimButton.SetClickListener(OnClaimClicked);
            Layout();
            _active = true;
        }

        public override void OnHide()
        {
            _active = false;
            base.OnHide();
        }

        private void OnSpeedClicked()
        {
            _speed = _speed < 1.5f ? 2.2f : 1f;
            speedLabel.text = _speed < 1.5f ? "TỐC ĐỘ x1" : "TỐC ĐỘ x2";
        }

        private void OnClaimClicked()
        {
            _active = false;
            CloseSelf(false);
            if (Closed != null) Closed();
        }

        private void Update()
        {
            if (!_active || _duel == null) return;
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            _clock += dt;
            UpdateFloaters(dt);
            UpdateFx(dt);
            UpdateCheer(dt);

            if (_intro > 0f)
            {
                _intro -= dt;
                if (_intro < 1.0f) bannerText.text = "CHIẾN!";
                if (_intro <= 0f) bannerText.gameObject.SetActive(false);
                Layout();
                return;
            }

            if (_bannerTimer > 0f)
            {
                _bannerTimer -= dt;
                if (_bannerTimer <= 0f) bannerText.gameObject.SetActive(false);
            }

            float step = dt * _speed;
            if (!_duel.Finished)
            {
                int n = Mathf.Max(1, Mathf.CeilToInt(step / (1f / 30f)));
                float h = step / n;
                for (int k = 0; k < n && !_duel.Finished; k++)
                {
                    _duel.Tick(h);
                    for (int e = 0; e < _duel.Events.Count; e++) HandleEvent(_duel.Events[e]);
                }
            }
            else
            {
                _endTimer += dt;
                if (!_resultShown && _endTimer > 1.4f) ShowResult();
            }
            ApplyPendingHits(step);

            for (int i = 0; i < 2; i++)
            {
                if (_flash[i] > 0f) _flash[i] -= dt;
                if (_skillAnim[i] > 0f) _skillAnim[i] -= dt;
            }
            if (_shake > 0f)
            {
                _shake -= dt;
                stage.anchoredPosition = new Vector2((float)(_visRng.NextDouble() - 0.5) * 18f, (float)(_visRng.NextDouble() - 0.5) * 18f) * Mathf.Clamp01(_shake * 4f);
                if (_shake <= 0f) stage.anchoredPosition = Vector2.zero;
            }
            Layout();
        }

        // ---------------- Su kien tran dau ----------------
        private static bool IsRanged(int hero) { return hero == 1 || hero == 2; }

        private void HandleEvent(DuelEvent e)
        {
            switch (e.Kind)
            {
                case DuelEventKind.Attack:
                    OnAttack(e.Side);
                    break;
                case DuelEventKind.Skill:
                    OnSkill(e.Side);
                    break;
                case DuelEventKind.Hit:
                    _pending.Add(new PendingHit { Delay = e.FromSkill ? 0.32f : _nextDelay, Side = e.Side, Amount = e.Amount, Crit = e.Crit, FromSkill = e.FromSkill });
                    break;
                case DuelEventKind.Special:
                    OnSpecial(e.Side);
                    break;
                case DuelEventKind.Dead:
                    _deadAnim[e.Side] = 0.0001f;
                    SoundManager.Play("boss_roar", 0.6f, 0.5f);
                    break;
            }
        }

        private void ApplyPendingHits(float step)
        {
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                PendingHit p = _pending[i];
                p.Delay -= step;
                if (p.Delay > 0f) { _pending[i] = p; continue; }
                _pending.RemoveAt(i);
                _flash[p.Side] = 0.16f;
                if (p.Crit) _cheerBoost = Mathf.Max(_cheerBoost, 0.7f);
                Float(p.Side, Mathf.RoundToInt(p.Amount).ToString(), p.Crit ? new Color(1f, 0.86f, 0.2f, 1f) : Color.white, p.Crit ? 52 : 38);
                if (p.FromSkill) _shake = Mathf.Max(_shake, 0.25f);
            }
        }

        private void OnAttack(int side)
        {
            ArenaFighter f = side == 0 ? _args.Me : _args.Foe;
            int o = 1 - side;
            SoundManager.Play("hero_swing", 0.3f, 0.1f);
            if (art == null) { _nextDelay = 0.1f; return; }
            if (IsRanged(f.Hero))
            {
                Sprite sp = f.Hero == 1 ? (art.ArrowSprite ?? art.IceBoltSprite) : (art.ProjectileSprite ?? art.IceBoltSprite);
                SpawnFx(sp, _duel.X[side], _duel.X[o], 70f, 70f, 0.26f, 64f, 64f, false, true, Color.white, 0f);
                _nextDelay = 0.26f;
            }
            else
            {
                SpawnFx(art.SlashSprite, _duel.X[o], _duel.X[o], 80f, 80f, 0.2f, 110f, 170f, true, false, Color.white, 0f);
                _nextDelay = 0.08f;
            }
        }

        // ---------------- Quai con co vu tren khan dai ----------------
        private void BuildCheerCrowd()
        {
            if (art == null || art.MonstersFront == null || stage == null) return;
            if (_cheerRt.Count == 0)
            {
                const int Count = 20;
                var rng = new System.Random(7);
                for (int k = 0; k < Count; k++)
                {
                    var go = new GameObject("Cheer" + k, typeof(RectTransform), typeof(Image));
                    go.layer = stage.gameObject.layer;
                    var rt = (RectTransform)go.transform;
                    rt.SetParent(stage, false);
                    rt.SetSiblingIndex(1 + k);   // ngay sau nen san, nam sau Tuong va hieu ung
                    var img = go.GetComponent<Image>();
                    img.raycastTarget = false;
                    img.preserveAspect = true;

                    int row = k % 2;
                    float xn = 0.04f + (k / 2) * (0.92f / 9f) + row * 0.045f + (float)rng.NextDouble() * 0.02f;
                    // Toa do theo anh nen 360x314: khan dai nam tren mep rao da (elip tam (180,104), Rx 160, Ry 104)
                    float rel = (xn * 360f - 180f) / 160f;
                    float baseY = 104f + 104f * 1.12f * Mathf.Sqrt(Mathf.Max(0.09f, 1f - rel * rel));
                    float yn = Mathf.Min(0.80f, (baseY + 2f + row * 22f) / 314f);
                    rt.anchorMin = rt.anchorMax = new Vector2(Mathf.Clamp01(xn), yn);
                    rt.pivot = new Vector2(0.5f, 0f);
                    float size = 70f + row * 10f + (float)rng.NextDouble() * 8f;
                    rt.sizeDelta = new Vector2(size, size);
                    float tint = 0.78f + (float)rng.NextDouble() * 0.12f;
                    img.color = new Color(tint, tint * 0.95f, tint * 0.9f, 1f);
                    if (rng.NextDouble() < 0.5) rt.localScale = new Vector3(-1f, 1f, 1f);

                    _cheerRt.Add(rt);
                    _cheerImg.Add(img);
                    _cheerSpecies.Add(rng.Next(32));
                    _cheerPhase.Add((float)rng.NextDouble() * 6.28f);
                }
            }
            for (int k = 0; k < _cheerImg.Count; k++)
            {
                int sp = _cheerSpecies[k];
                _cheerImg[k].sprite = art.MonstersFront[sp];
            }
        }

        private void UpdateCheer(float dt)
        {
            if (_cheerRt.Count == 0 || art == null) return;
            _cheerBoost = Mathf.Max(0f, _cheerBoost - dt * 0.8f);
            bool over = _duel != null && _duel.Finished;
            float boost = over ? (_duel.Winner == 0 ? 1.4f : 0.25f) : _cheerBoost;
            for (int k = 0; k < _cheerRt.Count; k++)
            {
                float t = _clock * (2.6f + boost * 1.6f) + _cheerPhase[k];
                float h = Mathf.Abs(Mathf.Sin(t));
                float jump = h * (12f + boost * 22f);
                _cheerRt[k].anchoredPosition = new Vector2(0f, jump);
                _cheerRt[k].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 2f) * (4f + boost * 8f));
                int sp = _cheerSpecies[k];
                Sprite up = art.MonstersPunch != null && sp < art.MonstersPunch.Length ? art.MonstersPunch[sp] : null;
                _cheerImg[k].sprite = (h > 0.55f && up != null) ? up : art.MonstersFront[sp];
            }
        }

        // ---------------- Ham Nguc ----------------
        private void SetupBackdrop(bool dungeon)
        {
            if (_bgImage == null && stage != null)
            {
                Transform t = stage.Find("Background");
                if (t != null) { _bgImage = t.GetComponent<Image>(); _arenaBgSprite = _bgImage != null ? _bgImage.sprite : null; }
            }
            if (_bgImage != null) _bgImage.sprite = dungeon ? DungeonArt.Backdrop() : (_arenaBgSprite != null ? _arenaBgSprite : _bgImage.sprite);
            for (int k = 0; k < _cheerRt.Count; k++) _cheerRt[k].gameObject.SetActive(!dungeon);
        }

        private Sprite MonsterSpriteFor(ArenaFighter f, int clip, int step)
        {
            if (art == null) return null;
            if (f.Species < 0)
            {
                if (art.MapBossesFront == null || art.MapBossesFront.Length == 0) return null;
                return art.MapBossesFront[Mathf.Clamp(f.BossIndex, 0, art.MapBossesFront.Length - 1)];
            }
            int sp = f.Species;
            Sprite r;
            if (clip >= 2) r = (step / 2) % 2 == 0 ? art.MonsterWindup(sp) : art.MonsterPunch(sp);
            else if (clip == 1) r = (step / 2) % 2 == 0 ? null : art.MonsterFrontWalkB(sp);
            else r = null;
            if (r == null && art.MonstersFront != null && art.MonstersFront.Length > 0)
                r = art.MonstersFront[((sp % art.MonstersFront.Length) + art.MonstersFront.Length) % art.MonstersFront.Length];
            return r;
        }

        private void OnSpecial(int side)
        {
            ArenaFighter f = side == 0 ? _args.Me : _args.Foe;
            _shake = Mathf.Max(_shake, 0.3f);
            SoundManager.Play("boss_roar", 0.7f, 0.2f);
            string trait = f.IsMonster && _args.MonsterIndex >= 0 && _args.MonsterIndex < DungeonSystem.Count ? DungeonSystem.Monsters[_args.MonsterIndex].TraitName : "";
            bannerText.gameObject.SetActive(true);
            bannerText.text = trait + "!";
            bannerText.color = new Color(1f, 0.5f, 0.45f, 1f);
            _bannerTimer = 1.1f;
            if (f.Trait == MonsterTrait.Slam) Float(1 - side, "CHOÁNG!", new Color(1f, 0.95f, 0.4f, 1f), 40);
            else if (f.Trait == MonsterTrait.Enrage) Float(side, "NỔI ĐIÊN!", new Color(1f, 0.4f, 0.55f, 1f), 40);
        }

        private void ShowDungeonResult(bool win)
        {
            DungeonSystem.Reward r = DungeonSystem.PreviewReward(_args.MonsterIndex, win);
            DungeonSystem.ApplyResult(_args.Game, _args.MonsterIndex, r);
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new GameChangedMessage(), logger: WorldMessenger.QuietLogger);
            SoundManager.Play(win ? "victory" : "defeat", 0.9f, 0.5f);
            resultRoot.SetActive(true);
            resultTitle.text = win ? "CHIẾN THẮNG!" : "THẤT BẠI";
            resultTitle.color = win ? new Color(1f, 0.88f, 0.25f, 1f) : new Color(1f, 0.45f, 0.42f, 1f);
            if (resultRewards != null) resultRewards.SetArena(0, r.Diamonds, 0);
            if (resultFx != null) resultFx.Play(win, win ? 3 : 0, art, win ? new Color(1f, 0.85f, 0.35f, 1f) : new Color(0.6f, 0.6f, 0.7f, 1f));
            if (resultLine3 != null)
            {
                resultLine3.gameObject.SetActive(true);
                resultLine3.text = win ? "+1 RƯƠNG HẦM NGỤC  •  độ khó tăng lên " + r.NewTier : "Mạnh thêm rồi quay lại nhé!";
            }
            resultRank.text = "TỔNG CHIẾN THẮNG  " + DungeonSystem.TotalWins;
            if (resultAttempts != null) resultAttempts.text = "còn " + DungeonSystem.AttemptsLeft + " lượt";
        }

        private void OnSkill(int side)
        {
            _cheerBoost = 1f;
            ArenaFighter f = side == 0 ? _args.Me : _args.Foe;
            int o = 1 - side;
            _skillAnim[side] = 0.55f;
            SoundManager.Play("skill", 0.8f, 0.3f);
            HeroSkillDef def = GameBalance.HeroSkills[f.Hero][0];
            bannerText.gameObject.SetActive(true);
            bannerText.text = (side == 0 ? "" : "ĐỐI THỦ: ") + def.Name + "!";
            bannerText.color = side == 0 ? new Color(1f, 0.9f, 0.3f, 1f) : new Color(1f, 0.5f, 0.45f, 1f);
            _bannerTimer = 1.2f;

            if (art != null)
            {
                float tx = _duel.X[o], cx = _duel.X[side];
                switch (f.Hero)
                {
                    case 0: // Aldric: lao toi va dap
                        SpawnFx(art.SkillZoneKnightSprite, tx, tx, 0f, 0f, 1.0f, 330f, 420f, true, false, Color.white, 0.35f);
                        break;
                    case 1: // Sylva: mua ten bang
                        for (int k = 0; k < 4; k++)
                            SpawnFx(art.IceBoltSprite ?? art.ArrowSprite, cx, tx, 90f + k * 14f, 60f, 0.3f, 60f, 60f, false, true, new Color(0.7f, 0.95f, 1f, 1f), k * 0.06f);
                        SpawnFx(art.SkillZoneFrostSprite, tx, tx, 0f, 0f, 1.1f, 320f, 400f, true, false, Color.white, 0.3f);
                        break;
                    case 2: // Aelin: tru sang
                        SpawnFx(art.SkillZoneBeamGroundSprite, tx, tx, 0f, 0f, 1.1f, 300f, 360f, true, false, Color.white, 0.2f);
                        SpawnFx(art.SkillBeamColumnSprite, tx, tx, 230f, 230f, 1.0f, 150f, 150f, true, false, Color.white, 0.25f);
                        break;
                    default: // Vexia: cuong no
                        SpawnFx(art.SkillZoneShadowRageSprite, cx, cx, 0f, 0f, 1.4f, 260f, 330f, true, false, Color.white, 0f);
                        break;
                }
            }
            string tag = f.Hero == 0 ? "CHOÁNG!" : (f.Hero == 3 ? "CUỒNG NỘ!" : "CHậM!");
            Float(f.Hero == 3 ? side : o, tag, new Color(0.6f, 0.9f, 1f, 1f), 34);
        }

        // ---------------- Hieu ung ----------------
        // fromY/toY: do cao (pixel) so voi chan Tuong. fade: mo dan o cuoi; aim: xoay theo huong bay.
        private void SpawnFx(Sprite sprite, float fromX, float toX, float fromY, float toY, float dur,
            float size0, float size1, bool fade, bool aim, Color color, float delay)
        {
            if (sprite == null || fxImages == null || fxImages.Length == 0) return;
            int i = _xNext;
            _xNext = (_xNext + 1) % fxImages.Length;
            Image img = fxImages[i];
            img.sprite = sprite;
            img.gameObject.SetActive(false);
            _xDelay[i] = delay; _xT[i] = 0f; _xDur[i] = Mathf.Max(0.05f, dur);
            _xS0[i] = size0; _xS1[i] = size1;
            _xFromX[i] = fromX; _xToX[i] = toX; _xFromY[i] = fromY; _xToY[i] = toY;
            _xFade[i] = fade; _xAim[i] = aim; _xColor[i] = color;
        }

        private void UpdateFx(float dt)
        {
            if (fxImages == null || _xDur == null) return;
            for (int i = 0; i < fxImages.Length; i++)
            {
                if (_xDur[i] <= 0f) continue;
                Image img = fxImages[i];
                if (_xDelay[i] > 0f)
                {
                    _xDelay[i] -= dt;
                    if (_xDelay[i] > 0f) continue;
                }
                if (!img.gameObject.activeSelf) img.gameObject.SetActive(true);
                _xT[i] += dt;
                float k = _xT[i] / _xDur[i];
                if (k >= 1f) { img.gameObject.SetActive(false); _xDur[i] = 0f; continue; }
                float x = Mathf.Lerp(_xFromX[i], _xToX[i], k);
                float y = Mathf.Lerp(_xFromY[i], _xToY[i], k);
                RectTransform rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(x, FeetY);
                rt.anchoredPosition = new Vector2(0f, y + 40f);
                float s = Mathf.Lerp(_xS0[i], _xS1[i], k);
                rt.sizeDelta = new Vector2(s, s);
                float dx = _xToX[i] - _xFromX[i];
                if (_xAim[i] && Mathf.Abs(dx) > 0.0001f) rt.localRotation = Quaternion.Euler(0f, 0f, dx >= 0f ? -90f : 90f);
                else rt.localRotation = Quaternion.identity;
                Color c = _xColor[i];
                if (_xFade[i]) c.a = k < 0.4f ? 1f : 1f - (k - 0.4f) / 0.6f;
                img.color = c;
            }
        }

        // ---------------- Hien thi ----------------
        private void Layout()
        {
            for (int i = 0; i < 2; i++)
            {
                ArenaFighter f = i == 0 ? _args.Me : _args.Foe;
                float x = _duel.X[i];
                RectTransform rt = heroRect[i];
                float shakeX = _flash[i] > 0f ? (float)(_visRng.NextDouble() - 0.5) * 10f : 0f;
                rt.anchorMin = rt.anchorMax = new Vector2(x, FeetY);
                bool leaping = _duel.IsLeaping(i);
                float jump = leaping ? 40f + 20f * Mathf.Sin(_clock * 18f) : (_skillAnim[i] > 0f ? Mathf.Sin((1f - _skillAnim[i] / 0.55f) * Mathf.PI) * 26f : 0f);
                rt.anchoredPosition = new Vector2(shakeX, jump);
                bool facingRight = _duel.X[1 - i] >= x;
                if (f.IsMonster) facingRight = !facingRight;   // sprite quai mac dinh nhin sang trai
                float skillPop = _skillAnim[i] > 0f ? 1f + 0.12f * Mathf.Sin((1f - _skillAnim[i] / 0.55f) * Mathf.PI) : 1f;
                rt.localScale = new Vector3((facingRight ? 1f : -1f) * skillPop, skillPop, 1f);

                bool dead = _duel.Finished && _duel.Winner != i && _duel.Winner >= 0;
                if (dead)
                {
                    _deadAnim[i] = Mathf.Min(1f, _deadAnim[i] + Time.deltaTime * 2.2f);
                    rt.localRotation = Quaternion.Euler(0f, 0f, (_duel.X[1 - i] >= x ? 1f : -1f) * 85f * _deadAnim[i]);
                }

                // clip: 0 Idle, 1 Walk, 2 Attack, 3 Skill
                bool moving = Mathf.Abs(x - _lastX[i]) > 0.0003f;
                _lastX[i] = x;
                if (moving) _moveTimer[i] = 0.12f; else _moveTimer[i] -= Time.deltaTime;
                int clip = 0;
                if (_skillAnim[i] > 0f) clip = 3;
                else if (_duel.IsSwinging(i)) clip = 2;
                else if (_moveTimer[i] > 0f) clip = 1;
                int step = Mathf.FloorToInt(_clock * (clip == 2 || clip == 3 ? 24f : 16f)) % 8;
                if (art != null)
                {
                    Sprite sp = f.IsMonster ? MonsterSpriteFor(f, clip, step) : art.HeroClipFrame(f.Hero, clip, step);
                    if (sp != null) heroImage[i].sprite = sp;
                }

                Color tint = Color.white;
                if (_flash[i] > 0f) tint = new Color(1f, 0.45f, 0.45f, 1f);
                else if (_duel.IsEnraged(i)) tint = new Color(1f, 0.6f, 0.9f, 1f);
                else if (_duel.IsStunned(i)) tint = new Color(1f, 1f, 0.5f, 1f);
                if (dead) tint.a = 0.75f;
                heroImage[i].color = tint;

                float r = _duel.HpRatio(i);
                SetBar(hpFill[i], i == 0, r);
                hpText[i].text = Mathf.CeilToInt(_duel.Hp[i]) + "/" + Mathf.RoundToInt(f.MaxHp);

                float sr = _duel.SkillRatio(i);
                SetBar(skillFill[i], i == 0, sr);
                if (f.IsMonster) skillText[i].text = "KỸ NĂNG: " + DungeonSystem.Monsters[_args.MonsterIndex].TraitName;
                else if (!f.HasActiveSkill) skillText[i].text = "CHƯA MỞ CHIÊU";
                else skillText[i].text = sr >= 0.999f ? "CHIÊU SẴN SÀNG" : "HỒI CHIÊU " + Mathf.RoundToInt(sr * 100f) + "%";
            }
        }

        private static void SetBar(RectTransform fill, bool left, float ratio)
        {
            float r = Mathf.Max(0.001f, ratio);
            if (left) { fill.anchorMin = new Vector2(0f, 0f); fill.anchorMax = new Vector2(r, 1f); }
            else { fill.anchorMin = new Vector2(1f - r, 0f); fill.anchorMax = new Vector2(1f, 1f); }
        }

        private void Float(int side, string text, Color color, int size)
        {
            if (floaters == null || floaters.Length == 0) return;
            int i = _fNext;
            _fNext = (_fNext + 1) % floaters.Length;
            Text t = floaters[i];
            t.gameObject.SetActive(true);
            t.text = text;
            t.color = color;
            t.fontSize = size;
            _fT[i] = 0f;
            _fPos[i] = new Vector2(_duel.X[side], FeetY + 0.13f + (float)_visRng.NextDouble() * 0.03f);
            RectTransform rt = t.rectTransform;
            rt.anchorMin = rt.anchorMax = _fPos[i];
            rt.anchoredPosition = new Vector2((float)(_visRng.NextDouble() - 0.5) * 60f, 0f);
        }

        private void UpdateFloaters(float dt)
        {
            if (floaters == null || _fT == null) return;
            for (int i = 0; i < floaters.Length; i++)
            {
                Text t = floaters[i];
                if (!t.gameObject.activeSelf) continue;
                _fT[i] += dt;
                float k = _fT[i] / 0.95f;
                if (k >= 1f) { t.gameObject.SetActive(false); continue; }
                RectTransform rt = t.rectTransform;
                Vector2 p = rt.anchoredPosition;
                p.y += 110f * dt;
                rt.anchoredPosition = p;
                Color c = t.color; c.a = 1f - k * k;
                t.color = c;
            }
        }

        // ---------------- Ket qua ----------------
        private void ShowResult()
        {
            _resultShown = true;
            bool win = _duel.Winner == 0;
            if (_args.Dungeon) { ShowDungeonResult(win); return; }
            ArenaReward r = ArenaSystem.PreviewReward(_args.Me, _args.Foe, win);
            ArenaSystem.ApplyResult(_args.Game, _args.Index, r);
            WorldMessenger.Publisher.Scope<GameplayScope>()
                .Publish(new GameChangedMessage(), logger: WorldMessenger.QuietLogger);

            SoundManager.Play(win ? "victory" : "defeat", 0.9f, 0.5f);
            resultRoot.SetActive(true);
            resultTitle.text = win ? "CHIẾN THẮNG!" : "THẤT BẠI";
            resultTitle.color = win ? new Color(1f, 0.88f, 0.25f, 1f) : new Color(1f, 0.45f, 0.42f, 1f);
            if (resultRewards != null) resultRewards.SetArena(r.Points, r.Diamonds, r.Shards);
            if (resultFx != null) resultFx.Play(win, win ? (r.Shards > 0 ? 3 : 2) : 0, art, win ? new Color(1f, 0.85f, 0.35f, 1f) : new Color(0.6f, 0.6f, 0.7f, 1f));
            if (resultLine3 != null) resultLine3.gameObject.SetActive(false);
            int pts = ArenaSystem.Points;
            resultRank.text = ArenaSystem.RankName(pts) + "  " + pts;
            if (resultAttempts != null) resultAttempts.text = "còn " + ArenaSystem.AttemptsLeft + " lượt";
        }
    }
}
