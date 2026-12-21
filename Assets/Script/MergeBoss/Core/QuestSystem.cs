using System;
using System.Collections.Generic;
using Core.PubSub;
using UnityEngine;
using ZBase.Foundation.PubSub;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.Core
{
    public enum QuestRewardType { Gold = 0, Gems = 1, Shards = 2 }

    /// <summary>1 nhiem vu: viet ngan gon, co goi y cach lam de nguoi choi hieu game.</summary>
    public sealed class QuestDef
    {
        public readonly string Id;
        public readonly string Title;     // vd "Ghep 2 thap cung cap"
        public readonly string Hint;      // goi y cach lam (1 cau ngan)
        public readonly int Target;
        public readonly QuestRewardType RewardType;
        public readonly int RewardAmount;
        public readonly Func<MergeGame, int> Progress;

        public QuestDef(string id, string title, string hint, int target, QuestRewardType rewardType, int rewardAmount, Func<MergeGame, int> progress)
        {
            Id = id; Title = title; Hint = hint; Target = target;
            RewardType = rewardType; RewardAmount = rewardAmount; Progress = progress;
        }

        public string RewardText
        {
            get
            {
                switch (RewardType)
                {
                    case QuestRewardType.Gems: return "+" + RewardAmount + " KC";
                    case QuestRewardType.Shards: return "+" + RewardAmount + " Gem Tím";
                    default: return "+" + RewardAmount + " Vàng";
                }
            }
        }
    }

    /// <summary>
    /// He thong nhiem vu (offline): ~16 nhiem vu xep theo thu tu huong dan, day nguoi choi lan luot cac co che chinh (goi thap, ghep,
    /// nang cap, Tuong, ky nang, Cua hang, Dau truong). Tien do lay tu du lieu game san co + vai bo dem luu PlayerPrefs MIB_QUEST_*.
    /// </summary>
    public static class QuestSystem
    {
        const string KeySpawn = "MIB_QUEST_SPAWN";
        const string KeyKill = "MIB_QUEST_KILL";
        const string KeyMerge = "MIB_QUEST_MERGE";
        const string KeySkill = "MIB_QUEST_SKILL";
        const string KeyClaimed = "MIB_QUEST_CLAIMED";   // chuoi id da nhan, ngan cach dau ','

        static readonly List<ISubscription> Subs = new List<ISubscription>();
        static HashSet<string> _claimed;

        public static int SpawnCount { get { return PlayerPrefs.GetInt(KeySpawn, 0); } }
        public static int KillCount { get { return PlayerPrefs.GetInt(KeyKill, 0); } }
        public static int MergeCount { get { return PlayerPrefs.GetInt(KeyMerge, 0); } }
        public static int SkillCount { get { return PlayerPrefs.GetInt(KeySkill, 0); } }

        public static readonly QuestDef[] All =
        {
            new QuestDef("spawn3", "Gọi 3 tháp", "Tháp tự sinh vào ô trống khi thanh TỰ SINH THÁP đầy.", 3, QuestRewardType.Gold, 40, g => SpawnCount),
            new QuestDef("merge1", "Ghép 2 tháp cùng cấp", "Kéo 1 tháp thả lên tháp cùng cấp để lên cấp.", 1, QuestRewardType.Gold, 60, g => MergeCount),
            new QuestDef("tier3", "Có tháp cấp 3", "Ghép tiếp: cấp cao bắn mạnh và xa hơn.", 3, QuestRewardType.Gold, 100, g => g.Data.HighestTierReached),
            new QuestDef("kill20", "Hạ 20 quái", "Quái rơi vàng khi chết. Tháp tự bắn quái trong tầm.", 20, QuestRewardType.Gems, 5, g => KillCount),
            new QuestDef("upSpawn", "Nâng Sinh tháp lên Lv.2", "Tab NÂNG CẤP → Sinh tháp: ra tháp nhanh hơn.", 2, QuestRewardType.Gold, 80, g => g.GetLevel(UpgradeId.SpawnInterval)),
            new QuestDef("upDmg", "Nâng Sát thương lên Lv.3", "Tab NÂNG CẤP → Sát thương: mọi tháp đánh đau hơn.", 3, QuestRewardType.Gold, 120, g => g.GetLevel(UpgradeId.TowerDamage)),
            new QuestDef("auto1", "Bật Tự ghép (Lv.1)", "Tự ghép tự ghép cặp tháp thấp nhất khi bạn bận.", 1, QuestRewardType.Gems, 5, g => g.GetLevel(UpgradeId.AutoMerge)),
            new QuestDef("skill1", "Dùng kỹ năng Tướng 1 lần", "Bấm nút Skill tròn ở góc phải dưới (hoặc bật TỰ ĐỘNG).", 1, QuestRewardType.Gems, 5, g => SkillCount),
            new QuestDef("map1", "Qua Màn 1", "Hạ Trùm Đợt 3. Quái lọt 3 lần là thua và quay lại Đợt 1.", 2, QuestRewardType.Gems, 10, g => g.Data.HighestMapUnlocked),
            new QuestDef("kill150", "Hạ 150 quái", "Thua thì cứ cày lại: vàng kiếm được dùng để nâng cấp.", 150, QuestRewardType.Gems, 10, g => KillCount),
            new QuestDef("tier6", "Có tháp cấp 6", "Ghép liên tục, đừng để ô đầy tháp thấp.", 6, QuestRewardType.Gems, 10, g => g.Data.HighestTierReached),
            new QuestDef("hero3", "Nâng Tướng lên Lv.3", "Tab TƯỚNG → LÊN CẤP (tốn Kim cương).", 3, QuestRewardType.Gems, 10, g => g.HeroLevelOf(g.SelectedHero)),
            new QuestDef("rune1", "Nhận 1 Rune", "Tab CỬA HÀNG → mở Rương: có thể ra Rune để trang bị cho Tướng.", 1, QuestRewardType.Gems, 10, g => Math.Min(1, g.Data.RuneBag.Count)),
            new QuestDef("arena1", "Thắng 1 trận Đấu Trường", "Tab ĐẤU TRƯỜNG (mở sau Màn 1): chọn đối thủ và KHIÊU CHIẾN.", 1, QuestRewardType.Shards, 5, g => Math.Min(1, ArenaSystem.Wins)),
            new QuestDef("map3", "Qua Màn 3", "Màn sau quái khỏe hơn: nhớ nâng cấp và ghép tháp cao.", 4, QuestRewardType.Gems, 20, g => g.Data.HighestMapUnlocked),
            new QuestDef("kill600", "Hạ 600 quái", "Cày vàng, nâng cấp, rồi quay lại qua màn khó.", 600, QuestRewardType.Gems, 20, g => KillCount),
            // ---- Mo rong: ghep / goi thap ----
            new QuestDef("spawn30", "Gọi 30 tháp", "Cứ để thanh TỰ SINH THÁP đầy là có tháp mới.", 30, QuestRewardType.Gold, 150, g => SpawnCount),
            new QuestDef("merge10", "Ghép 10 lần", "Ghép tháp cùng cấp liên tục để lên cấp.", 10, QuestRewardType.Gold, 200, g => MergeCount),
            new QuestDef("tier4", "Có tháp cấp 4", "Ghép tiếp để tháp bắn xa và mạnh hơn.", 4, QuestRewardType.Gold, 160, g => g.Data.HighestTierReached),
            new QuestDef("merge50", "Ghép 50 lần", "Bật Tự ghép để đỡ tốn tay.", 50, QuestRewardType.Gems, 10, g => MergeCount),
            new QuestDef("spawn150", "Gọi 150 tháp", "Nâng Sinh tháp để tháp ra nhanh hơn.", 150, QuestRewardType.Gems, 10, g => SpawnCount),
            new QuestDef("tier8", "Có tháp cấp 8", "Tháp cao là chìa khóa qua màn khó.", 8, QuestRewardType.Gems, 20, g => g.Data.HighestTierReached),
            new QuestDef("merge200", "Ghép 200 lần", "Ghép đều tay, đừng để ô đầy tháp thấp.", 200, QuestRewardType.Gems, 20, g => MergeCount),
            new QuestDef("tier10", "Có tháp cấp 10 (tối đa)", "Tháp cấp cao nhất, bắn xa và đau nhất.", 10, QuestRewardType.Shards, 10, g => g.Data.HighestTierReached),
            // ---- Mo rong: nang cap ----
            new QuestDef("upSpawn5", "Nâng Sinh tháp lên Lv.5", "Tab NÂNG CẤP → Sinh tháp.", 5, QuestRewardType.Gems, 10, g => g.GetLevel(UpgradeId.SpawnInterval)),
            new QuestDef("upDmg10", "Nâng Sát thương lên Lv.10", "Mọi tháp đánh đau hơn.", 10, QuestRewardType.Gems, 15, g => g.GetLevel(UpgradeId.TowerDamage)),
            new QuestDef("auto5", "Nâng Tự ghép lên Lv.5", "Tự ghép nhanh hơn, bàn đầy cũng không kẹt.", 5, QuestRewardType.Gems, 15, g => g.GetLevel(UpgradeId.AutoMerge)),
            new QuestDef("upOff", "Nâng Treo máy lên Lv.3", "Tab NÂNG CẤP → Treo máy: nhận thêm vàng khi tắt game.", 3, QuestRewardType.Gems, 10, g => g.GetLevel(UpgradeId.MaxOfflineDuration)),
            new QuestDef("upDmg20", "Nâng Sát thương lên Lv.20", "Sức mạnh là tất cả.", 20, QuestRewardType.Gems, 25, g => g.GetLevel(UpgradeId.TowerDamage)),
            new QuestDef("upSpawn10", "Nâng Sinh tháp lên Lv.10", "Tháp mọc nhanh như nấm.", 10, QuestRewardType.Gems, 25, g => g.GetLevel(UpgradeId.SpawnInterval)),
            new QuestDef("upDmg30", "Nâng Sát thương tối đa (Lv.30)", "Đạt mức cao nhất.", 30, QuestRewardType.Shards, 10, g => g.GetLevel(UpgradeId.TowerDamage)),
            // ---- Mo rong: Tuong / ky nang / Rune ----
            new QuestDef("skill10", "Dùng kỹ năng Tướng 10 lần", "Bật TỰ ĐỘNG để Tướng tự tung chiêu.", 10, QuestRewardType.Gems, 10, g => SkillCount),
            new QuestDef("hero5", "Nâng Tướng lên Lv.5", "Tab TƯỚNG → LÊN CẤP.", 5, QuestRewardType.Gems, 15, g => g.HeroLevelOf(g.SelectedHero)),
            new QuestDef("rune3", "Có 3 Rune", "Mở Rương trong CỬA HÀNG để nhận Rune.", 3, QuestRewardType.Gems, 15, g => Math.Min(3, g.Data.RuneBag.Count)),
            new QuestDef("skill50", "Dùng kỹ năng Tướng 50 lần", "Kỹ năng là vũ khí đánh trùm.", 50, QuestRewardType.Gems, 20, g => SkillCount),
            new QuestDef("hero10", "Nâng Tướng lên Lv.10", "Tướng mạnh, thành vững.", 10, QuestRewardType.Gems, 25, g => g.HeroLevelOf(g.SelectedHero)),
            new QuestDef("rune8", "Có 8 Rune", "Gắn Rune hợp hệ để tăng chỉ số.", 8, QuestRewardType.Gems, 25, g => Math.Min(8, g.Data.RuneBag.Count)),
            new QuestDef("hero20", "Nâng Tướng lên Lv.20", "Tướng đã thành huyền thoại.", 20, QuestRewardType.Shards, 15, g => g.HeroLevelOf(g.SelectedHero)),
            // ---- Mo rong: Dau Truong ----
            new QuestDef("arena3", "Thắng 3 trận Đấu Trường", "Mỗi ngày có 5 lượt khiêu chiến.", 3, QuestRewardType.Shards, 5, g => Math.Min(3, ArenaSystem.Wins)),
            new QuestDef("arena10", "Thắng 10 trận Đấu Trường", "Leo hạng để nhận nhiều Kim cương hơn.", 10, QuestRewardType.Shards, 10, g => Math.Min(10, ArenaSystem.Wins)),
            new QuestDef("arena30", "Thắng 30 trận Đấu Trường", "Vua đấu trường là đây.", 30, QuestRewardType.Shards, 20, g => Math.Min(30, ArenaSystem.Wins)),
            // ---- Mo rong: qua man (Man 2 = qua Man 1) ----
            new QuestDef("map2", "Qua Màn 2", "Thảo Nguyên Vàng: dùng ô năng lượng.", 3, QuestRewardType.Gems, 15, g => g.Data.HighestMapUnlocked),
            new QuestDef("map4", "Qua Màn 4", "Rừng Bóng Tối.", 5, QuestRewardType.Gems, 20, g => g.Data.HighestMapUnlocked),
            new QuestDef("map5", "Qua Màn 5", "Núi Lửa: coi chừng quá nhiệt.", 6, QuestRewardType.Gems, 25, g => g.Data.HighestMapUnlocked),
            new QuestDef("map7", "Qua Màn 7", "Vùng băng: tháp bị đóng băng, bắn chậm lại.", 8, QuestRewardType.Gems, 30, g => g.Data.HighestMapUnlocked),
            new QuestDef("map10", "Qua Màn 10", "Hết vùng băng.", 11, QuestRewardType.Shards, 15, g => g.Data.HighestMapUnlocked),
            new QuestDef("map12", "Qua Màn 12", "Sa mạc: ô năng lượng x1.5 tốc bắn.", 13, QuestRewardType.Gems, 35, g => g.Data.HighestMapUnlocked),
            new QuestDef("map15", "Qua Màn 15", "Hết sa mạc.", 16, QuestRewardType.Shards, 20, g => g.Data.HighestMapUnlocked),
            new QuestDef("map18", "Qua Màn 18", "Núi lửa: tháp quá nhiệt phải nghỉ.", 19, QuestRewardType.Gems, 50, g => g.Data.HighestMapUnlocked),
            new QuestDef("map20", "Tới Màn cuối (Màn 20)", "Đánh bại Chúa Quỷ và cứu Eldoria!", 20, QuestRewardType.Shards, 50, g => g.Data.HighestMapUnlocked),
            // ---- Mo rong: ha quai ----
            new QuestDef("kill1500", "Hạ 1.500 quái", "Cày không ngừng nghỉ.", 1500, QuestRewardType.Gems, 25, g => KillCount),
            new QuestDef("kill4000", "Hạ 4.000 quái", "Thợ săn quái chính hiệu.", 4000, QuestRewardType.Gems, 40, g => KillCount),
            new QuestDef("kill10000", "Hạ 10.000 quái", "Huyền thoại của Eldoria.", 10000, QuestRewardType.Shards, 30, g => KillCount),
        };

        public static void Bind(MergeGame g)
        {
            for (int i = 0; i < Subs.Count; i++) Subs[i].Dispose();
            Subs.Clear();
            var gp = WorldMessenger.Subscriber.Scope<GameplayScope>();
            Subs.Add(gp.Subscribe<TowerSpawnedMessage>(OnSpawned));
            Subs.Add(gp.Subscribe<TowerMergedMessage>(OnMerged));
            Subs.Add(gp.Subscribe<MonsterKilledMessage>(OnKilled));
            Subs.Add(gp.Subscribe<HeroSkillCastMessage>(OnSkillCast));
        }

        static void OnSpawned(TowerSpawnedMessage m) { Inc(KeySpawn); }
        static void OnMerged(TowerMergedMessage m) { Inc(KeyMerge); }
        static void OnKilled(MonsterKilledMessage m) { Inc(KeyKill); }
        static void OnSkillCast(HeroSkillCastMessage m) { if (m.Stage == 0) Inc(KeySkill); }

        static void Inc(string key)
        {
            PlayerPrefs.SetInt(key, PlayerPrefs.GetInt(key, 0) + 1);
        }

        static HashSet<string> Claimed
        {
            get
            {
                if (_claimed == null)
                {
                    _claimed = new HashSet<string>();
                    string raw = PlayerPrefs.GetString(KeyClaimed, "");
                    if (raw.Length > 0) foreach (string s in raw.Split(',')) if (s.Length > 0) _claimed.Add(s);
                }
                return _claimed;
            }
        }

        public static int ProgressOf(MergeGame g, QuestDef q)
        {
            if (g == null) return 0;
            return Math.Max(0, Math.Min(q.Target, q.Progress(g)));
        }

        public static bool IsClaimed(QuestDef q) { return Claimed.Contains(q.Id); }
        public static bool IsDone(MergeGame g, QuestDef q) { return ProgressOf(g, q) >= q.Target; }
        public static bool CanClaim(MergeGame g, QuestDef q) { return !IsClaimed(q) && IsDone(g, q); }

        /// <summary>So nhiem vu da xong nhung chua nhan (hien cham do tren nut Nhiem vu).</summary>
        public static int ClaimableCount(MergeGame g)
        {
            int n = 0;
            for (int i = 0; i < All.Length; i++) if (CanClaim(g, All[i])) n++;
            return n;
        }

        public static int ClaimedCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < All.Length; i++) if (IsClaimed(All[i])) n++;
                return n;
            }
        }

        public static bool Claim(MergeGame g, QuestDef q)
        {
            if (g == null || !CanClaim(g, q)) return false;
            switch (q.RewardType)
            {
                case QuestRewardType.Gems: g.Data.Gems += q.RewardAmount; break;
                case QuestRewardType.Shards: g.Data.Shards += q.RewardAmount; break;
                default: g.Data.Gold += new BigInteger(q.RewardAmount); break;
            }
            Claimed.Add(q.Id);
            PlayerPrefs.SetString(KeyClaimed, string.Join(",", Claimed));
            PlayerPrefs.Save();
            g.Save();
            return true;
        }

        /// <summary>Xoa tien do khi nguoi choi RESET game.</summary>
        public static void ResetAll()
        {
            PlayerPrefs.DeleteKey(KeySpawn);
            PlayerPrefs.DeleteKey(KeyKill);
            PlayerPrefs.DeleteKey(KeyMerge);
            PlayerPrefs.DeleteKey(KeySkill);
            PlayerPrefs.DeleteKey(KeyClaimed);
            _claimed = null;
        }
    }
}
