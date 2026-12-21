using UnityEngine;
using UnityEngine.UI;

namespace MergeBoss.UI
{
    /// <summary>Mot dong cua bang XEP HANG Dau Truong (mau nam trong prefab ArenaModal, nhan ban luc chay).</summary>
    public sealed class ArenaRankRow : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private Image medal;
        [SerializeField] private Text rankText;
        [SerializeField] private Image avatar;
        [SerializeField] private Text nameText;
        [SerializeField] private Text pointsText;

        private static readonly Color Normal = new Color(0.24f, 0.26f, 0.30f, 1f);
        private static readonly Color Mine = new Color(1f, 0.66f, 0.12f, 1f);
        private static readonly Color Gold = new Color(1f, 0.82f, 0.24f, 1f);
        private static readonly Color Silver = new Color(0.82f, 0.86f, 0.92f, 1f);
        private static readonly Color Bronze = new Color(0.84f, 0.52f, 0.28f, 1f);
        private static readonly Color Plain = new Color(0.20f, 0.22f, 0.26f, 1f);

        public void Bind(int rank, string playerName, Sprite avatarSprite, int points, bool isPlayer)
        {
            background.color = isPlayer ? Mine : Normal;
            Color m = rank == 1 ? Gold : rank == 2 ? Silver : rank == 3 ? Bronze : Plain;
            medal.color = m;
            rankText.text = rank.ToString();
            rankText.color = rank <= 3 ? new Color(0.25f, 0.14f, 0.02f, 1f) : Color.white;
            avatar.sprite = avatarSprite;
            nameText.text = isPlayer ? playerName + " (BẠN)" : playerName;
            pointsText.text = points.ToString();
        }
    }
}
