using System.Collections.Generic;
using Core.Assets;
using Core.PubSub;
using Core.UI;
using MergeBoss.Arena;
using MergeBoss.UI;
using UnityEngine;
using ZBase.Foundation.PubSub;
using BigInteger = System.Numerics.BigInteger;

namespace MergeBoss.Core
{
    /// <summary>
    /// Dieu phoi game trong scene duy nhat (Assets/Scenes/Main.unity), giong StageController cua AOG: tao MergeGame,
    /// dung/tao prefab dau truong Resources/Gameplay/Arena, mo HudScreen / popup qua UIManager (tin nhan UIScope) va
    /// tick logic moi frame. UIManager (ZBase.UnityScreenNavigator) tu tao trong DontDestroyOnLoad khi duoc goi toi.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class StageController : MonoBehaviour
    {
        public const string ArenaKey = "Gameplay/Arena";

        private readonly List<ISubscription> _subscriptions = new();
        private MergeGame _game;
        private ArenaView _arena;
        private int _pendingStoryStage;

        private void Start()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;   // game man DOC

            if (UIManager.Instance == null) // goi Instance de UIManager tu tao neu chua co
            {
                Debug.LogError("[StageController] Khong tao duoc UIManager.");
                enabled = false;
                return;
            }

            // Am thanh: tao SoundManager + nhac nen man Start (doi sang nhac tran khi bam BAT DAU)
            SoundManager.Ensure();
            SoundManager.PlayMusic("menu");

            _game = new MergeGame();
            CloudSaveService.Init(_game);
            _arena = SpawnArena();
            if (_arena == null)
            {
                enabled = false;
                return;
            }
            _arena.Bind(_game);
            QuestSystem.Bind(_game);   // dem tien do nhiem vu (tháp sinh, quái hạ, kỹ năng, ghép...)

            var gameplay = WorldMessenger.Subscriber.Scope<GameplayScope>();
            _subscriptions.Add(gameplay.Subscribe<StartScreenDismissedMessage>(OnStartDismissed));
            _subscriptions.Add(gameplay.Subscribe<OfflineRewardReadyMessage>(OnOfflineReady));
            _subscriptions.Add(gameplay.Subscribe<BossFinishedMessage>(OnBossFinished));
            _subscriptions.Add(gameplay.Subscribe<PhaseGoalCompletedMessage>(OnPhaseGoalCompleted));
            _subscriptions.Add(gameplay.Subscribe<FortressMilestoneMessage>(OnFortressMilestone));
            _subscriptions.Add(gameplay.Subscribe<BossButtonPressedMessage>(OnBossButton));
            _subscriptions.Add(gameplay.Subscribe<PrestigeButtonPressedMessage>(OnPrestigeButton));
            _subscriptions.Add(gameplay.Subscribe<AdBoostButtonPressedMessage>(OnAdBoostButton));
            _subscriptions.Add(gameplay.Subscribe<NextPhaseButtonPressedMessage>(OnNextPhaseButton));
            _subscriptions.Add(gameplay.Subscribe<HeroButtonPressedMessage>(OnHeroButton));
            _subscriptions.Add(gameplay.Subscribe<ShopButtonPressedMessage>(OnShopButton));
            _subscriptions.Add(gameplay.Subscribe<ProfileButtonPressedMessage>(OnProfileButton));
            _subscriptions.Add(gameplay.Subscribe<HeroSkillButtonPressedMessage>(OnHeroSkillButton));
            _subscriptions.Add(gameplay.Subscribe<AutoSkillToggledMessage>(OnAutoSkillToggled));
            _subscriptions.Add(gameplay.Subscribe<StoryBeatReadyMessage>(OnStoryBeatReady));
            _subscriptions.Add(gameplay.Subscribe<MapChangedMessage>(OnMapChanged));
            _subscriptions.Add(gameplay.Subscribe<GameResetMessage>(OnGameReset));
            _subscriptions.Add(gameplay.Subscribe<WaveAutoRestartMessage>(OnWaveAutoRestart));
            _subscriptions.Add(gameplay.Subscribe<MapWavesClearedMessage>(OnMapWavesCleared));

            WorldMessenger.Publisher.Scope<UIScope>().Publish(
                new ShowScreenMessage(HudScreen.ResourceKey, _game, playAnimation: false, loadAsync: false),
                logger: WorldMessenger.QuietLogger);

            if (_game.PendingOffline != null) ShowOffline(_game.PendingOffline);
            _game.CheckAndTriggerStory();
        }

        /// <summary>Dung dau truong dat san trong scene (de nhin o Scene view); khong co thi nap tu Resources.</summary>
        private static ArenaView SpawnArena()
        {
            ArenaView existing = FindFirstObjectByType<ArenaView>(FindObjectsInactive.Include);
            if (existing != null) return existing;

            GameObject prefab = AssetLoader.LoadPrefab(ArenaKey);
            if (prefab == null)
            {
                Debug.LogError("[StageController] Khong tim thay Resources/" + ArenaKey + ".prefab");
                return null;
            }
            GameObject go = Instantiate(prefab);
            go.name = "Arena";
            return go.GetComponent<ArenaView>();
        }

        private void Update()
        {
            if (_game == null) return;
            // Tam dung logic khi dang mo Modal (tranh Boss van dem nguoc & dap thap sau popup Settings/Offline)
            bool modalOpen = UIManager.HasInstance && UIManager.Instance.IsAnyFullscreenModalOpen;
            _pendingStoryStage = 0; // Da xoa StoryModal cu!
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.1f);
            if (!modalOpen) _game.Tick(dt);
            CloudSaveService.Tick(_game, dt);
            _arena.Tick(modalOpen ? 0f : dt);
        }

        private void OnBossButton(BossButtonPressedMessage msg)
        {
            // Da bo Boss phu (Boss nay ra chung Wave 10 moi Map!)
        }

        private void OnAdBoostButton(AdBoostButtonPressedMessage msg)
        {
            if (_game.AdBoostTimeLeft > 0f)
            {
                ToastActivity.Show("x2 đang bật (còn " + Mathf.CeilToInt(_game.AdBoostTimeLeft) + "s)!");
                return;
            }
            _game.ActivateAdBoost();
            ToastActivity.Show("THƯỞNG QUẢNG CÁO! x2 tốc độ & Vàng trong 60s!");
        }

        private void OnNextPhaseButton(NextPhaseButtonPressedMessage msg)
        {
            TriggerAdvancePhase();
        }

        private void TriggerAdvancePhase()
        {
            if (!_game.AdvanceToNextPhase()) return;
            MapDef def = _game.CurrentMapDef;
            ToastActivity.Show("MÀN " + _game.CurrentMap + "/" + GameBalance.TotalMaps + ": " + def.Name + "!");
        }

        private void OnBossFinished(BossFinishedMessage msg)
        {
            if (msg.Fled) return;
            int stage = msg.Stage;
            BossResultModal.Show(new BossResultData
            {
                Win = msg.Win,
                Stage = stage,
                MaxBossStage = _game.MaxBossStage,
                Reward = msg.Reward,
                UnlockedNextPhase = false,
                NextMapId = msg.NextMapId,
                NextChapter = msg.NextChapter,
                OnRetry = () => _game.StartBoss(stage),
                OnAdvancePhase = TriggerAdvancePhase,
            });
        }

        private void OnPrestigeButton(PrestigeButtonPressedMessage msg)
        {
            // Da bo Prestige / META reset!
        }

        private void OnHeroButton(HeroButtonPressedMessage msg)
        {
            _game.NotifyHeroOpened();
            HeroModal.Show(_game);
        }

        private void OnShopButton(ShopButtonPressedMessage msg)
        {
            _game.NotifyShopOpened();
            ShopModal.Show(_game);
        }

        private void OnProfileButton(ProfileButtonPressedMessage msg)
        {
            ProfileModal.Show(_game);
        }

        private void OnHeroSkillButton(HeroSkillButtonPressedMessage msg)
        {
            if (_game.HeroIsDead)
            {
                ToastActivity.Show(_game.ActiveHeroDef.Name + " đang hồi phục! (" + Mathf.CeilToInt(_game.HeroRespawnLeft) + "s)");
                return;
            }
            if (!_game.HeroSkillReady)
            {
                int pct = Mathf.RoundToInt(_game.HeroSkillCharge * 100f);
                ToastActivity.Show(_game.ActiveHeroDef.ActiveName + " đang hồi chiêu: " + pct + "%");
            }
            // Khi du 100%, ArenaView se tu dong bat che do CHON VI TRI TUNG SKILL tren ban do!
        }

        private void OnAutoSkillToggled(AutoSkillToggledMessage msg)
        {
            _game.ToggleAutoSkill();
            ToastActivity.Show(_game.AutoSkillEnabled
                ? "TỰ ĐỘNG: BẬT (tự tìm quái gần nhất, đủ năng lượng thì thả chiêu)"
                : "TỰ ĐỘNG: TẮT (bấm KỸ NĂNG để tự thả)");
        }

        private void OnStoryBeatReady(StoryBeatReadyMessage msg)
        {
            // Da bo StoryModal cu!
        }

        private void OnMapChanged(MapChangedMessage msg)
        {
            _game.CheckAndTriggerStory();
        }

        private void OnGameReset(GameResetMessage msg)
        {
            _game.CheckAndTriggerStory();
        }

        private void OnWaveAutoRestart(WaveAutoRestartMessage msg)
        {
            ToastActivity.Show("ĐỢT " + msg.FailedWave + " THẤT BẠI! Tự quay lại Đợt 1/" + GameBalance.WavesPerMap + " để cày Vàng!");
        }

        private void OnMapWavesCleared(MapWavesClearedMessage msg)
        {
            int nextMap = msg.MapId < GameBalance.TotalMaps ? msg.MapId + 1 : 1;
            int nextCh = msg.MapId < GameBalance.TotalMaps ? _game.Chapter : _game.Chapter + 1;
            BossResultModal.Show(new BossResultData
            {
                Win = true,
                Stage = GameBalance.WavesPerMap,
                MaxBossStage = GameBalance.WavesPerMap,
                Reward = BigInteger.Zero,
                UnlockedNextPhase = true,
                ClearedMapId = msg.MapId,
                NextMapId = nextMap,
                NextChapter = nextCh,
                DiamondsReward = msg.Diamonds,
                PurpleGemsReward = msg.PurpleGems,
                OnAdvancePhase = TriggerAdvancePhase,
            });
        }

        private void OnFortressMilestone(FortressMilestoneMessage msg)
        {
            string prefix = _game.IsSiegeMode ? "PHÁ TƯỜNG" : "MỐC ĐỢT";
            ToastActivity.Show(prefix + " (" + msg.PercentLeft + "% còn lại)!  +" + NumberFormat.Format(msg.BonusGold) + " Vàng!");
        }

        private void OnPhaseGoalCompleted(PhaseGoalCompletedMessage msg)
        {
            BossResultModal.Show(new BossResultData
            {
                Win = true,
                Stage = GameBalance.Map1MaxBoss,
                MaxBossStage = GameBalance.Map1MaxBoss,
                Reward = BigInteger.Zero,
                UnlockedNextPhase = true,
                NextMapId = msg.NextMapId,
                NextChapter = msg.NextChapter,
                OnAdvancePhase = TriggerAdvancePhase,
            });
        }

        private void OnOfflineReady(OfflineRewardReadyMessage msg)
        {
            ShowOffline(msg.Result);
        }

        private bool _startDismissed;
        private OfflineResult _deferredOffline;

        private void OnStartDismissed(StartScreenDismissedMessage msg)
        {
            _startDismissed = true;
            if (_deferredOffline != null)
            {
                OfflineResult r = _deferredOffline;
                _deferredOffline = null;
                ShowOffline(r);
            }
        }

        private void ShowOffline(OfflineResult result)
        {
            // Dang o man Start: chua hien popup nhan vang, doi nguoi choi bam BAT DAU
            if (!_startDismissed)
            {
                _deferredOffline = result;
                return;
            }
            OfflineRewardModal.Show(new OfflineRewardData
            {
                RawSeconds = result.RawSeconds,
                EffectiveSeconds = result.EffectiveSeconds,
                Gold = result.Gold,
                OnClaim = _game.ClaimOffline,
            });
        }

        private void OnApplicationPause(bool paused)
        {
            if (_game == null) return;
            if (paused) { _game.Save(); CloudSaveService.UploadNow(_game, true, null); }
            else _game.CheckOffline();
        }

        private void OnApplicationQuit()
        {
            if (_game != null) _game.Save();
            if (_game != null) CloudSaveService.UploadNow(_game, true, null);
        }

        private void OnDestroy()
        {
            for (int i = 0; i < _subscriptions.Count; i++) _subscriptions[i]?.Dispose();
            _subscriptions.Clear();
        }
    }
}
