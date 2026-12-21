using System.Collections.Generic;
using Core.Assets;
using Core.PubSub;
using Core.UI;
using UnityEngine;
using ZBase.Foundation.PubSub;

namespace MergeBoss.Core
{
    /// <summary>
    /// Am thanh toan game: tu tao "[Core] SoundManager" (DontDestroyOnLoad), nghe tin nhan GameplayScope de phat hieu ung,
    /// va doi nhac nen (menu / tran / trum). File nap tu Resources/Audio/Sfx/{ten}.wav va Resources/Audio/Music/{ten}.wav
    /// (sinh bang Editor/SoundGenerator; muon thay am thanh that thi chi can thay file cung ten).
    /// Am thanh (SFX) va Nhac theo cai dat GameSettings.SoundOn / GameSettings.MusicOn.
    /// </summary>
    public sealed class SoundManager : MonoBehaviour
    {
        const int SfxVoices = 10;
        const float MusicVolume = 0.42f;

        static SoundManager _inst;

        AudioSource _music;
        AudioSource[] _sfx;
        int _nextVoice;
        string _musicKey;
        readonly Dictionary<string, AudioClip> _clips = new Dictionary<string, AudioClip>();
        readonly Dictionary<string, float> _lastPlay = new Dictionary<string, float>();
        readonly List<ISubscription> _subs = new List<ISubscription>();
        bool _bossAlive;

        public static SoundManager Ensure()
        {
            if (_inst != null) return _inst;
            var go = new GameObject("[Core] SoundManager");
            DontDestroyOnLoad(go);
            _inst = go.AddComponent<SoundManager>();
            return _inst;
        }

        void Awake()
        {
            if (_inst != null && _inst != this) { Destroy(gameObject); return; }
            _inst = this;

            // Scene chi co Camera khong co AudioListener -> tu them de nghe duoc tieng
            if (FindFirstObjectByType<AudioListener>() == null) gameObject.AddComponent<AudioListener>();

            _music = gameObject.AddComponent<AudioSource>();
            _music.loop = true;
            _music.playOnAwake = false;
            _music.volume = MusicVolume;
            _sfx = new AudioSource[SfxVoices];
            for (int i = 0; i < SfxVoices; i++)
            {
                _sfx[i] = gameObject.AddComponent<AudioSource>();
                _sfx[i].playOnAwake = false;
            }

            UIExtensions.OnAnyClick += OnUiClick;

            var g = WorldMessenger.Subscriber.Scope<GameplayScope>();
            _subs.Add(g.Subscribe<TowerSpawnedMessage>(OnTowerSpawned));
            _subs.Add(g.Subscribe<TowerMergedMessage>(OnTowerMerged));
            _subs.Add(g.Subscribe<ProjectileFiredMessage>(OnProjectile));
            _subs.Add(g.Subscribe<BeamFiredMessage>(OnBeam));
            _subs.Add(g.Subscribe<MonsterKilledMessage>(OnMonsterKilled));
            _subs.Add(g.Subscribe<MonsterLeakedMessage>(OnLeaked));
            _subs.Add(g.Subscribe<MonsterSpawnedMessage>(OnMonsterSpawned));
            _subs.Add(g.Subscribe<HeroAttackedMessage>(OnHeroAttacked));
            _subs.Add(g.Subscribe<HeroSkillCastMessage>(OnHeroSkill));
            _subs.Add(g.Subscribe<MapGemCollectedMessage>(OnGem));
            _subs.Add(g.Subscribe<SlotUnlockedMessage>(OnUnlock));
            _subs.Add(g.Subscribe<SlotIceHitMessage>(OnIce));
            _subs.Add(g.Subscribe<SlotWaterSplashMessage>(OnSplash));
            _subs.Add(g.Subscribe<WaveAutoRestartMessage>(OnDefeat));
            _subs.Add(g.Subscribe<MapWavesClearedMessage>(OnVictory));
            _subs.Add(g.Subscribe<MapChangedMessage>(OnMapChanged));
            _subs.Add(g.Subscribe<StartScreenDismissedMessage>(OnStartDismissed));
            _subs.Add(g.Subscribe<GameResetMessage>(OnGameReset));
            _subs.Add(g.Subscribe<MonsterTeleportedMessage>((MonsterTeleportedMessage m) => PlaySfx("portal", 0.5f, 0.12f)));
            _subs.Add(g.Subscribe<HeroMoveCommandMessage>((HeroMoveCommandMessage m) => PlaySfx("hero_move", 0.45f, 0.15f)));
            _subs.Add(g.Subscribe<MonsterAttackedHeroMessage>((MonsterAttackedHeroMessage m) => PlaySfx("hero_hurt", 0.4f, 0.25f)));
            _subs.Add(g.Subscribe<HeroDownedMessage>((HeroDownedMessage m) => PlaySfx("hero_down", 0.8f, 0.5f)));
            _subs.Add(g.Subscribe<HeroRevivedMessage>((HeroRevivedMessage m) => PlaySfx("revive", 0.8f, 0.5f)));
            _subs.Add(g.Subscribe<BossStruckMessage>((BossStruckMessage m) => PlaySfx("boss_slam", 0.85f, 0.3f)));
            _subs.Add(g.Subscribe<BossWarningMessage>((BossWarningMessage m) => PlaySfx("boss_warn", 0.7f, 0.5f)));
            _subs.Add(g.Subscribe<AllySpawnedMessage>((AllySpawnedMessage m) => PlaySfx("ally", 0.35f, 0.08f)));
            _subs.Add(g.Subscribe<TowerSelectedMessage>((TowerSelectedMessage m) => PlaySfx("pick", 0.5f, 0.06f)));
            _subs.Add(g.Subscribe<AutoSkillToggledMessage>((AutoSkillToggledMessage m) => PlaySfx("toggle", 0.6f, 0.1f)));
            _subs.Add(g.Subscribe<OfflineRewardReadyMessage>((OfflineRewardReadyMessage m) => PlaySfx("claim", 0.8f, 0.5f)));
            _subs.Add(g.Subscribe<StoryBeatReadyMessage>((StoryBeatReadyMessage m) => PlaySfx("open", 0.6f, 0.3f)));
            var ui = WorldMessenger.Subscriber.Scope<UIScope>();
            _subs.Add(ui.Subscribe<ShowModalMessage>((ShowModalMessage m) => PlaySfx("open", 0.55f, 0.12f)));
            _subs.Add(ui.Subscribe<HideModalMessage>((HideModalMessage m) => PlaySfx("close", 0.5f, 0.12f)));
        }

        void OnTowerSpawned(TowerSpawnedMessage m) { PlaySfx("spawn", 0.45f, 0.06f); }
        void OnTowerMerged(TowerMergedMessage m) { PlaySfx("merge", 0.8f, 0.05f); }
        void OnBeam(BeamFiredMessage m) { PlaySfx("shoot_magic", 0.3f, 0.12f); }
        void OnLeaked(MonsterLeakedMessage m) { PlaySfx("castle_hit", 0.8f, 0.15f); }
        void OnHeroAttacked(HeroAttackedMessage m) { PlaySfx("hero_swing", 0.4f, 0.12f); }
        void OnHeroSkill(HeroSkillCastMessage m) { PlaySfx("skill", 0.8f, 0.4f); }
        void OnGem(MapGemCollectedMessage m) { PlaySfx("gem", 0.7f, 0.05f); }
        void OnUnlock(SlotUnlockedMessage m) { PlaySfx("unlock", 0.8f, 0.1f); }
        void OnIce(SlotIceHitMessage m) { PlaySfx("ice", 0.6f, 0.06f); }
        void OnSplash(SlotWaterSplashMessage m) { PlaySfx("splash", 0.6f, 0.06f); }
        void OnDefeat(WaveAutoRestartMessage m) { PlaySfx("defeat", 0.9f, 1f); _bossAlive = false; PlayMusicKey("battle"); }
        void OnVictory(MapWavesClearedMessage m) { PlaySfx("victory", 0.9f, 1f); _bossAlive = false; PlayMusicKey("battle"); }
        void OnMapChanged(MapChangedMessage m) { _bossAlive = false; PlaySfx("map_start", 0.8f, 0.5f); PlayMusicKey("battle"); }
        void OnStartDismissed(StartScreenDismissedMessage m) { PlayMusicKey("battle"); }
        void OnGameReset(GameResetMessage m) { _bossAlive = false; PlayMusicKey("battle"); }

        void OnDestroy()
        {
            UIExtensions.OnAnyClick -= OnUiClick;
            for (int i = 0; i < _subs.Count; i++) _subs[i]?.Dispose();
            _subs.Clear();
            if (_inst == this) _inst = null;
        }

        // ---------------- API cho noi khac goi thang ----------------
        /// <summary>Phat hieu ung theo ten file trong Resources/Audio/Sfx (vd "coin", "chest", "error").</summary>
        public static void Play(string key, float volume = 1f, float minInterval = 0.05f)
        {
            if (_inst != null) _inst.PlaySfx(key, volume, minInterval);
        }

        /// <summary>Doi nhac nen: "menu", "battle", "boss".</summary>
        public static void PlayMusic(string key)
        {
            Ensure().PlayMusicKey(key);
        }

        /// <summary>Goi sau khi doi cai dat Am thanh / Nhac.</summary>
        public static void ApplySettings()
        {
            if (_inst == null) return;
            _inst._music.mute = !GameSettings.MusicOn;
            if (GameSettings.MusicOn && !_inst._music.isPlaying && _inst._music.clip != null) _inst._music.Play();
        }

        // ---------------- Noi bo ----------------
        AudioClip Clip(string path)
        {
            AudioClip c;
            if (_clips.TryGetValue(path, out c)) return c;
            c = AssetLoader.Load<AudioClip>("Audio/" + path);
            _clips[path] = c;   // luu ca null de khong tim lai moi lan
            return c;
        }

        void PlaySfx(string key, float volume, float minInterval)
        {
            if (!GameSettings.SoundOn) return;
            float now = Time.unscaledTime;
            float last;
            if (_lastPlay.TryGetValue(key, out last) && now - last < minInterval) return;   // chong spam (thap ban lien tuc)
            AudioClip clip = Clip("Sfx/" + key);
            if (clip == null) return;
            _lastPlay[key] = now;

            AudioSource src = _sfx[_nextVoice];
            _nextVoice = (_nextVoice + 1) % _sfx.Length;
            src.pitch = Random.Range(0.94f, 1.06f);   // lech cao do nhe cho do nham
            src.PlayOneShot(clip, volume);
        }

        void PlayMusicKey(string key)
        {
            if (_musicKey == key && _music.isPlaying) return;
            AudioClip clip = Clip("Music/" + key);
            if (clip == null) return;
            _musicKey = key;
            _music.clip = clip;
            _music.mute = !GameSettings.MusicOn;
            _music.Play();
        }

        void OnUiClick()
        {
            PlaySfx("click", 0.6f, 0.04f);
        }

        void OnProjectile(ProjectileFiredMessage m)
        {
            // Am ban theo nhom thap: 1-2 cung no, 3-4 da/phao, con lai phep thuat
            if (m.Tier <= 2) PlaySfx("shoot_arrow", 0.32f, 0.08f);
            else if (m.Tier <= 4) PlaySfx("shoot_cannon", 0.38f, 0.12f);
            else PlaySfx("shoot_magic", 0.3f, 0.1f);
        }

        void OnMonsterKilled(MonsterKilledMessage m)
        {
            PlaySfx("monster_die", 0.5f, 0.05f);
            PlaySfx("coin", 0.35f, 0.12f);
            if (m.Monster != null && m.Monster.IsFinalBoss && _bossAlive)
            {
                _bossAlive = false;
                PlayMusicKey("battle");
            }
        }

        void OnMonsterSpawned(MonsterSpawnedMessage m)
        {
            if (m.Monster == null) return;
            if (m.Monster.IsFinalBoss)
            {
                _bossAlive = true;
                PlaySfx("boss_roar", 1f, 1f);
                PlayMusicKey("boss");
            }
            else if (m.Monster.IsMiniBoss)
            {
                PlaySfx("boss_warn", 0.8f, 1f);
            }
        }
    }
}
