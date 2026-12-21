using System.Collections.Generic;
using System.Globalization;
using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using MergeBoss.Data;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;

namespace MergeBoss.UI
{
    /// <summary>
    /// Popup DAU TRUONG (Resources/UI/ArenaModal): danh sach 6 doi thu offline moi ngay, nut THONG TIN xem cap + trang bi,
    /// nut KHIEU CHIEN mo tran 1v1 tu dong. Co 5 luot moi ngay. Lan dau mo co 3 trang huong dan (chi hien 1 lan).
    /// </summary>
    public sealed class ArenaModal : BaseModal
    {
        public const string ResourceKey = "UI/ArenaModal";
        public const string GuideKey = "arena_intro";

        [SerializeField] private ArtConfig art;
        [SerializeField] private Button closeButton;
        [SerializeField] private Text rankText;
        [SerializeField] private Text attemptsText;
        [SerializeField] private Text hintText;

        [SerializeField] private GameObject[] rowRoots;
        [SerializeField] private Image[] rowAvatar;
        [SerializeField] private Text[] rowName;
        [SerializeField] private Text[] rowSub;
        [SerializeField] private Text[] rowReward;
        [SerializeField] private Button[] rowInfo;
        [SerializeField] private Button[] rowFight;
        [SerializeField] private Text[] rowFightLabel;

        [SerializeField] private GameObject infoRoot;
        [SerializeField] private Image infoPortrait;
        [SerializeField] private Text infoName;
        [SerializeField] private Text infoRole;
        [SerializeField] private Text infoCompare;
        [SerializeField] private Text infoPower;
        [SerializeField] private Image[] infoSlotFrame;
        [SerializeField] private Text[] infoSlotLabel;
        [SerializeField] private Text[] infoStatValue;
        [SerializeField] private Button infoCloseButton;
        [SerializeField] private Button infoFightButton;
        [SerializeField] private Text infoFightLabel;

        [SerializeField] private Button rankButton;
        [SerializeField] private GameObject rankRoot;
        [SerializeField] private Button rankCloseButton;
        [SerializeField] private ScrollRect rankScroll;
        [SerializeField] private RectTransform rankContent;
        [SerializeField] private ArenaRankRow rankRowTemplate;
        [SerializeField] private ArenaRankRow rankMine;

        [SerializeField] private GameObject guideRoot;
        [SerializeField] private Text guideStepText;
        [SerializeField] private Text guideTitleText;
        [SerializeField] private Text guideBodyText;
        [SerializeField] private Button guideNextButton;
        [SerializeField] private Text guideNextLabel;

        private MergeGame _game;
        private ArenaFighter _me;
        private List<ArenaFighter> _foes;
        private int _infoIndex = -1;
        private int _guidePage;
        private readonly List<ArenaRankRow> _rankRows = new List<ArenaRankRow>();

        private const float RankRowH = 100f, RankRowGap = 10f, RankPad = 12f;

        private static readonly string[] GuideTitles =
        {
            "CHÀO MỪNG ĐẾN ĐẤU TRƯỜNG!",
            "DÒM KỸ TRƯỚC KHI ĐÓNG TIỀN",
            "TƯỚNG TỰ ĐÁNH, ĐỒ XỊN THÌ ĂN",
        };

        private static readonly string[] GuideBodies =
        {
            "Đây là nơi các chỉ huy khắp Eldoria cho Tướng đấm nhau để khoe đồ. Mỗi ngày bạn có 5 LƯỢT KHIÊU CHIẾN, ngủ dậy là có lại (ta không hề gài đồ đâu nhé).",
            "Bấm nút THÔNG TIN để dòm cấp độ, trang bị và kỹ năng của đối thủ. Thấy hắn mạnh hơn hẳn thì đừng liều như Vexia, về nâng đồ đã. Thấy được thì bấm KHIÊU CHIẾN!",
            "Hai Tướng tự đánh nhau và dùng cả chiêu. Ai trang bị xịn hơn thì thắng. Thắng nhận ĐIỂM XẾP HẠNG + KIM CƯƠNG (đôi khi có GEM TÍM). Thua thì mất ít điểm, đừng khóc!",
        };

        public static void Show(MergeGame game)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, game),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _game = data as MergeGame;
            _infoIndex = -1;
            _guidePage = 0;
            if (_game == null) return;

            closeButton.SetClickListener(OnCloseClicked);
            infoCloseButton.SetClickListener(OnInfoCloseClicked);
            infoFightButton.SetClickListener(OnInfoFightClicked);
            guideNextButton.SetClickListener(OnGuideNextClicked);
            rankButton.SetClickListener(OpenLeaderboard);
            rankCloseButton.SetClickListener(OnRankCloseClicked);
            rankRoot.SetActive(false);
            for (int i = 0; i < rowRoots.Length; i++)
            {
                int idx = i;
                rowInfo[i].SetClickListener(() => OpenInfo(idx));
                rowFight[i].SetClickListener(() => StartFight(idx));
            }

            ArenaBattleModal.Closed -= OnBattleClosed;
            ArenaBattleModal.Closed += OnBattleClosed;

            infoRoot.SetActive(false);
            BuildList();

            bool showGuide = !GuideMemory.Seen(GuideKey);
            guideRoot.SetActive(showGuide);
            if (showGuide) ShowGuidePage();
        }

        public override void OnHide()
        {
            ArenaBattleModal.Closed -= OnBattleClosed;
            base.OnHide();
        }

        private void OnBattleClosed()
        {
            if (_game == null) return;
            BuildList();
        }

        private void BuildList()
        {
            _me = ArenaSystem.BuildPlayer(_game);
            _foes = ArenaSystem.BuildOpponents(_game);
            Refresh();
        }

        private void Refresh()
        {
            int pts = ArenaSystem.Points;
            int toNext = ArenaSystem.PointsToNextRank(pts);
            rankText.text = "HẠNG " + ArenaSystem.RankName(pts) + "  •  " + pts;
            hintText.text = toNext > 0
                ? "Còn " + toNext + " điểm nữa lên hạng " + ArenaSystem.RankNames[ArenaSystem.RankIndex(pts) + 1]
                : "Bạn đang ở hạng cao nhất. Quá đỉnh!";
            int left = ArenaSystem.AttemptsLeft;
            attemptsText.text = left + "/" + ArenaSystem.DailyAttempts;
            attemptsText.color = left > 0 ? new Color(0.62f, 1f, 0.62f, 1f) : new Color(1f, 0.5f, 0.5f, 1f);

            for (int i = 0; i < rowRoots.Length; i++)
            {
                bool has = i < _foes.Count;
                rowRoots[i].SetActive(has);
                if (!has) continue;
                ArenaFighter f = _foes[i];
                rowAvatar[i].sprite = art != null ? art.HeroAvatar(f.Hero) : null;
                rowName[i].text = f.Name;
                rowSub[i].text = f.HeroName + "  LV." + f.Level + "  •  LỰC CHIẾN " + f.Power.ToString("N0", CultureInfo.InvariantCulture);
                ArenaReward w = ArenaSystem.PreviewReward(_me, f, true);
                rowReward[i].text = "THẮNG: +" + w.Points + " điểm  +" + w.Diamonds + " KC" + (w.Shards > 0 ? "  +" + w.Shards + " Gem Tím" : "");
                bool done = ArenaSystem.IsDefeated(i);
                rowFight[i].interactable = !done;
                rowFightLabel[i].text = done ? "ĐÃ THẮNG" : "KHIÊU CHIẾN";
            }
        }

        // ---------------- Bang xep hang ----------------
        private void OpenLeaderboard()
        {
            if (_game == null) return;
            List<ArenaSystem.RankEntry> list = ArenaSystem.BuildLeaderboard(_game);
            rankRoot.SetActive(true);

            while (_rankRows.Count < list.Count)
            {
                ArenaRankRow r = Instantiate(rankRowTemplate, rankContent, false);
                _rankRows.Add(r);
            }
            for (int i = 0; i < _rankRows.Count; i++)
            {
                bool has = i < list.Count;
                _rankRows[i].gameObject.SetActive(has);
                if (!has) continue;
                ArenaSystem.RankEntry e = list[i];
                RectTransform rt = (RectTransform)_rankRows[i].transform;
                rt.anchoredPosition = new Vector2(0f, -(RankPad + i * (RankRowH + RankRowGap)));
                _rankRows[i].Bind(e.Rank, e.Name, AvatarOf(e.Avatar), e.Points, e.IsPlayer);
            }
            rankContent.sizeDelta = new Vector2(0f, RankPad * 2f + list.Count * RankRowH + Mathf.Max(0, list.Count - 1) * RankRowGap);

            int mine = list.FindIndex(x => x.IsPlayer);
            if (mine >= 0)
            {
                ArenaSystem.RankEntry me = list[mine];
                rankMine.Bind(me.Rank, me.Name, AvatarOf(me.Avatar), me.Points, true);
                Canvas.ForceUpdateCanvases();
                // Cuon de dong cua minh nam giua vung nhin
                float viewH = ((RectTransform)rankScroll.viewport).rect.height;
                float contentH = rankContent.sizeDelta.y;
                float rowCenter = RankPad + mine * (RankRowH + RankRowGap) + RankRowH * 0.5f;
                float scrollable = Mathf.Max(1f, contentH - viewH);
                rankScroll.verticalNormalizedPosition = 1f - Mathf.Clamp01((rowCenter - viewH * 0.5f) / scrollable);
            }
        }

        private Sprite AvatarOf(int idx)
        {
            return art != null ? art.HeroAvatar(idx) : null;
        }

        private void OnRankCloseClicked()
        {
            rankRoot.SetActive(false);
        }

        // ---------------- Thong tin doi thu ----------------
        private void OpenInfo(int idx)
        {
            if (_foes == null || idx < 0 || idx >= _foes.Count) return;
            _infoIndex = idx;
            ArenaFighter f = _foes[idx];
            infoRoot.SetActive(true);
            infoPortrait.sprite = art != null ? art.Hero(f.Hero) : null;
            infoName.text = f.HeroName + " LV." + f.Level;
            infoRole.text = f.Name + "  •  " + GameBalance.GetHero(f.HeroId).Role;
            infoPower.text = "LỰC CHIẾN " + f.Power.ToString("N0", CultureInfo.InvariantCulture);

            string verdict;
            float ratio = _me.Power > 0 ? (float)f.Power / _me.Power : 1f;
            if (ratio >= 1.25f) verdict = "RẤT KHÓ";
            else if (ratio >= 1.05f) verdict = "HƠI KHÓ";
            else if (ratio >= 0.9f) verdict = "NGANG NGAI";
            else if (ratio >= 0.7f) verdict = "HƠI DỄ";
            else verdict = "RẤT DỄ";
            infoCompare.text = "BẠN: " + _me.Power.ToString("N0", CultureInfo.InvariantCulture)
                + "   ĐỐI THỦ: " + f.Power.ToString("N0", CultureInfo.InvariantCulture) + "\nDỰ ĐOÁN: " + verdict;

            infoStatValue[0].text = Mathf.RoundToInt(f.MaxHp).ToString(CultureInfo.InvariantCulture);
            infoStatValue[1].text = Mathf.RoundToInt(f.Atk).ToString(CultureInfo.InvariantCulture);
            infoStatValue[2].text = Mathf.RoundToInt(f.Def).ToString(CultureInfo.InvariantCulture);
            infoStatValue[3].text = Mathf.RoundToInt(f.Crit * 100f) + "%";
            infoStatValue[4].text = (1f / Mathf.Max(0.2f, f.AtkInterval)).ToString("0.0", CultureInfo.InvariantCulture) + "/s";
            infoStatValue[5].text = "x" + f.CritDmg.ToString("0.0", CultureInfo.InvariantCulture);

            Color[] rarityColors =
            {
                new Color(0.35f, 0.3f, 0.3f, 1f), new Color(0.78f, 0.78f, 0.8f, 1f), new Color(0.3f, 0.7f, 1f, 1f),
                new Color(0.75f, 0.4f, 1f, 1f), new Color(1f, 0.82f, 0.24f, 1f),
            };
            for (int s = 0; s < GameBalance.GearSlotCount; s++)
            {
                int r = Mathf.Clamp(f.GearRarity[s], 0, 4);
                infoSlotFrame[s].color = rarityColors[r];
                infoSlotLabel[s].text = r <= 0 ? "TRỐNG" : GameBalance.GearRarityName(r) + " +" + f.GearLevel[s];
            }

            bool done = ArenaSystem.IsDefeated(idx);
            infoFightButton.interactable = !done;
            infoFightLabel.text = done ? "ĐÃ THẮNG" : "KHIÊU CHIẾN";
        }

        private void Update()
        {
            // Tuong cua doi thu chay anim (dung thong thuong) trong popup thong tin
            if (_infoIndex < 0 || _foes == null || _infoIndex >= _foes.Count || infoRoot == null || !infoRoot.activeSelf || art == null) return;
            Sprite fr = art.HeroClipFrame(_foes[_infoIndex].Hero, 0, Mathf.FloorToInt(Time.unscaledTime * 8f));
            if (fr != null) infoPortrait.sprite = fr;
        }

        private void OnInfoCloseClicked()
        {
            infoRoot.SetActive(false);
            _infoIndex = -1;
        }

        private void OnInfoFightClicked()
        {
            int idx = _infoIndex;
            infoRoot.SetActive(false);
            _infoIndex = -1;
            StartFight(idx);
        }

        // ---------------- Khieu chien ----------------
        private void StartFight(int idx)
        {
            if (_game == null || _foes == null || idx < 0 || idx >= _foes.Count) return;
            if (ArenaSystem.IsDefeated(idx))
            {
                ToastActivity.Show("Bạn đã thắng đối thủ này hôm nay rồi!");
                return;
            }
            if (ArenaSystem.AttemptsLeft <= 0)
            {
                ToastActivity.Show("Hết lượt hôm nay. Mai quay lại nhé!");
                return;
            }
            if (!ArenaSystem.TryConsumeAttempt(idx)) return;
            Refresh();
            ArenaBattleModal.Show(new ArenaBattleArgs { Game = _game, Me = ArenaSystem.BuildPlayer(_game), Foe = _foes[idx], Index = idx });
        }

        // ---------------- Huong dan 3 trang (chi 1 lan) ----------------
        private void ShowGuidePage()
        {
            int n = GuideTitles.Length;
            _guidePage = Mathf.Clamp(_guidePage, 0, n - 1);
            guideStepText.text = "HƯỚNG DẪN " + (_guidePage + 1) + "/" + n;
            guideTitleText.text = GuideTitles[_guidePage];
            guideBodyText.text = GuideBodies[_guidePage];
            guideNextLabel.text = _guidePage >= n - 1 ? "HIỂU RỒI!" : "TIẾP";
        }

        private void OnGuideNextClicked()
        {
            if (_guidePage >= GuideTitles.Length - 1)
            {
                GuideMemory.Mark(GuideKey);
                guideRoot.SetActive(false);
                return;
            }
            _guidePage++;
            ShowGuidePage();
        }

        private void OnCloseClicked()
        {
            CloseSelf();
        }
    }
}
