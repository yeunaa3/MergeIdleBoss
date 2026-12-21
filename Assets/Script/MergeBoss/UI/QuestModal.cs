using System.Collections.Generic;
using Core.PubSub;
using Core.UI;
using MergeBoss.Core;
using UnityEngine;
using UnityEngine.UI;
using ZBase.Foundation.PubSub;

namespace MergeBoss.UI
{
    /// <summary>Popup NHIEM VU (Resources/UI/QuestModal): danh sach nhiem vu day nguoi choi cac co che, nhan thuong khi xong.</summary>
    public sealed class QuestModal : BaseModal
    {
        public const string ResourceKey = "UI/QuestModal";

        [SerializeField] private Button closeButton;
        [SerializeField] private Text summaryText;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private RectTransform content;
        [SerializeField] private QuestRowView rowTemplate;

        private MergeGame _game;
        private float _timer;
        private readonly List<QuestRowView> _rows = new List<QuestRowView>();
        private readonly List<int> _order = new List<int>();

        public static void Show(MergeGame game)
        {
            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowModalMessage(ResourceKey, game),
                logger: WorldMessenger.QuietLogger);
        }

        public override void OnInitialize(object data)
        {
            _game = data as MergeGame;
            _timer = 0f;
            closeButton.SetClickListener(OnCloseClicked);
            rowTemplate.gameObject.SetActive(false);
            if (_game == null) return;
            Refresh();
            content.anchoredPosition = Vector2.zero;
            if (scroll != null) scroll.StopMovement();
        }

        private void Update()
        {
            if (!IsShowing || _game == null) return;
            _timer += Time.unscaledDeltaTime;
            if (_timer < 0.5f) return;
            _timer = 0f;
            Refresh();
        }

        private void OnCloseClicked()
        {
            CloseSelf();
        }

        private void OnClaim(QuestDef q)
        {
            if (_game == null) return;
            if (QuestSystem.Claim(_game, q))
            {
                SoundManager.Play("upgrade", 0.8f, 0.05f);
                ToastActivity.Show("Nhận " + q.RewardText);
            }
            Refresh();
        }

        private QuestRowView GetRow(int i)
        {
            while (_rows.Count <= i)
            {
                QuestRowView r = Instantiate(rowTemplate, content, false);
                r.gameObject.SetActive(true);
                r.Init(OnClaim);
                _rows.Add(r);
            }
            return _rows[i];
        }

        private void Refresh()
        {
            QuestDef[] all = QuestSystem.All;
            summaryText.text = "Đã nhận " + QuestSystem.ClaimedCount + "/" + all.Length;

            // Thu tu: nhan duoc truoc, dang lam theo thu tu khai bao, da nhan o cuoi
            _order.Clear();
            for (int i = 0; i < all.Length; i++) if (QuestSystem.CanClaim(_game, all[i])) _order.Add(i);
            for (int i = 0; i < all.Length; i++) if (!QuestSystem.IsClaimed(all[i]) && !QuestSystem.CanClaim(_game, all[i])) _order.Add(i);
            for (int i = 0; i < all.Length; i++) if (QuestSystem.IsClaimed(all[i])) _order.Add(i);

            for (int k = 0; k < _order.Count; k++)
            {
                QuestDef q = all[_order[k]];
                QuestRowView.RowState st = QuestSystem.IsClaimed(q) ? QuestRowView.RowState.Claimed
                    : QuestSystem.CanClaim(_game, q) ? QuestRowView.RowState.Claimable
                    : QuestRowView.RowState.Doing;
                QuestRowView row = GetRow(k);
                row.gameObject.SetActive(true);
                row.Bind(_order[k] + 1, q, QuestSystem.ProgressOf(_game, q), st);
            }
            for (int k = _order.Count; k < _rows.Count; k++) _rows[k].gameObject.SetActive(false);
        }
    }
}
