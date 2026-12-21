using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace MergeBoss.EditorTools
{
    /// <summary>
    /// SINH AM THANH BANG CODE (chua co file am thanh that): tong hop am 8-bit / chiptune roi ghi WAV 22050Hz mono 16-bit vao
    /// Assets/Resources/Audio/Sfx/*.wav va Assets/Resources/Audio/Music/*.wav. SoundManager nap theo ten "Sfx/coin", "Music/battle"...
    /// Khi co file am thanh that: chi can THAY file .wav cung ten (hoac doi ten trong SoundManager), khong phai sua code khac.
    /// </summary>
    public static class SoundGenerator
    {
        public const int Rate = 22050;
        const string Root = "Assets/Resources/Audio";

        [MenuItem("Merge Idle Boss/Generate Sounds (SFX + Music)")]
        public static void GenerateAll()
        {
            Directory.CreateDirectory(Path.GetFullPath(Root + "/Sfx"));
            Directory.CreateDirectory(Path.GetFullPath(Root + "/Music"));

            var sfx = new Dictionary<string, float[]>
            {
                { "click", Click() },
                { "coin", Coin() },
                { "merge", Merge() },
                { "spawn", Spawn() },
                { "shoot_arrow", ShootArrow() },
                { "shoot_magic", ShootMagic() },
                { "shoot_cannon", ShootCannon() },
                { "monster_die", MonsterDie() },
                { "castle_hit", CastleHit() },
                { "boss_roar", BossRoar() },
                { "boss_warn", BossWarn() },
                { "hero_swing", HeroSwing() },
                { "skill", Skill() },
                { "gem", Gem() },
                { "unlock", Unlock() },
                { "upgrade", Upgrade() },
                { "victory", Victory() },
                { "defeat", Defeat() },
                { "chest", Chest() },
                { "error", Error() },
                { "ice", Ice() },
                { "splash", Splash() },
                { "open", Open() },
                { "close", CloseSnd() },
                { "tab", Tab() },
                { "pick", Pick() },
                { "toggle", Toggle() },
                { "buy", Buy() },
                { "claim", Claim() },
                { "portal", Portal() },
                { "map_start", MapStart() },
                { "hero_move", HeroMove() },
                { "hero_hurt", HeroHurt() },
                { "hero_down", HeroDown() },
                { "revive", Revive() },
                { "boss_slam", BossSlam() },
                { "ally", Ally() },
                { "tick", TickSnd() },
            };
            foreach (var kv in sfx) WriteWav(Root + "/Sfx/" + kv.Key + ".wav", kv.Value, 0.85f);

            WriteWav(Root + "/Music/menu.wav", Song(SongStyle.Menu), 0.80f);
            WriteWav(Root + "/Music/battle.wav", Song(SongStyle.Battle), 0.80f);
            WriteWav(Root + "/Music/boss.wav", Song(SongStyle.Boss), 0.82f);

            AssetDatabase.Refresh();
            Debug.Log("[MergeBoss] Da sinh " + sfx.Count + " hieu ung am thanh + 3 nhac nen vao " + Root);
        }

        // =====================================================================
        // Bo tong hop co ban
        // =====================================================================
        static readonly System.Random Noise = new System.Random(1234);

        static float[] Buf(float seconds) { return new float[Mathf.CeilToInt(seconds * Rate)]; }

        static float NoteHz(int midi) { return 440f * Mathf.Pow(2f, (midi - 69) / 12f); }

        static float Square(float phase, float duty) { return (phase - Mathf.Floor(phase)) < duty ? 1f : -1f; }
        static float Tri(float phase) { float p = phase - Mathf.Floor(phase); return p < 0.5f ? (p * 4f - 1f) : (3f - p * 4f); }
        static float Saw(float phase) { float p = phase - Mathf.Floor(phase); return p * 2f - 1f; }
        static float Rnd() { return (float)(Noise.NextDouble() * 2.0 - 1.0); }

        static float Env(float t, float dur, float attack, float release)
        {
            if (t < 0f || t > dur) return 0f;
            float a = attack > 0f ? Mathf.Clamp01(t / attack) : 1f;
            float r = release > 0f ? Mathf.Clamp01((dur - t) / release) : 1f;
            return a * r;
        }

        enum Wave { Square, Square25, Square12, Tri, Saw, Sine }

        /// <summary>Them 1 not co truot cao do (hz0 -> hz1) vao buffer.</summary>
        static void Tone(float[] b, float start, float dur, float hz0, float hz1, Wave w, float vol, float attack = 0.004f, float release = 0.04f, float vibrato = 0f)
        {
            int s0 = Mathf.Max(0, Mathf.RoundToInt(start * Rate));
            int n = Mathf.RoundToInt(dur * Rate);
            float phase = 0f;
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float k = n > 1 ? i / (float)(n - 1) : 0f;
                float hz = Mathf.Lerp(hz0, hz1, k) * (1f + vibrato * Mathf.Sin(t * 6.283f * 6f));
                phase += hz / Rate;
                float v;
                switch (w)
                {
                    case Wave.Square: v = Square(phase, 0.5f); break;
                    case Wave.Square25: v = Square(phase, 0.25f); break;
                    case Wave.Square12: v = Square(phase, 0.125f); break;
                    case Wave.Tri: v = Tri(phase); break;
                    case Wave.Saw: v = Saw(phase); break;
                    default: v = Mathf.Sin(phase * 6.2831853f); break;
                }
                b[s0 + i] += v * vol * Env(t, dur, attack, release);
            }
        }

        /// <summary>Tieng on (noise). tone: 0 = trau/tram (lowpass), 1 = xi/cao (highpass).</summary>
        static void Hiss(float[] b, float start, float dur, float vol, float tone, float attack = 0.002f, float release = 0.05f)
        {
            int s0 = Mathf.Max(0, Mathf.RoundToInt(start * Rate));
            int n = Mathf.RoundToInt(dur * Rate);
            float lp = 0f, prev = 0f;
            float cut = Mathf.Lerp(0.06f, 0.9f, tone);
            for (int i = 0; i < n && s0 + i < b.Length; i++)
            {
                float t = i / (float)Rate;
                float r = Rnd();
                lp += (r - lp) * cut;
                float v = tone > 0.6f ? (lp - prev) * 2.5f : lp;
                prev = lp;
                b[s0 + i] += v * vol * Env(t, dur, attack, release);
            }
        }

        static void Kick(float[] b, float start, float vol) { Tone(b, start, 0.16f, 150f, 42f, Wave.Sine, vol, 0.001f, 0.09f); }
        static void Snare(float[] b, float start, float vol) { Hiss(b, start, 0.12f, vol, 0.55f, 0.001f, 0.1f); Tone(b, start, 0.06f, 220f, 160f, Wave.Tri, vol * 0.5f, 0.001f, 0.05f); }
        static void Hat(float[] b, float start, float vol) { Hiss(b, start, 0.035f, vol, 1f, 0.001f, 0.03f); }

        // =====================================================================
        // Hieu ung am thanh
        // =====================================================================
        static float[] Click() { var b = Buf(0.06f); Tone(b, 0f, 0.05f, 1300f, 900f, Wave.Square25, 0.35f, 0.001f, 0.035f); return b; }
        static float[] Coin()
        {
            var b = Buf(0.28f);
            Tone(b, 0f, 0.06f, NoteHz(83), NoteHz(83), Wave.Square25, 0.32f, 0.001f, 0.01f);
            Tone(b, 0.06f, 0.2f, NoteHz(88), NoteHz(88), Wave.Square25, 0.32f, 0.001f, 0.16f);
            return b;
        }
        static float[] Merge()
        {
            var b = Buf(0.45f);
            int[] notes = { 72, 76, 79, 84 };
            for (int i = 0; i < notes.Length; i++)
            {
                Tone(b, i * 0.055f, 0.14f, NoteHz(notes[i]), NoteHz(notes[i]), Wave.Square25, 0.22f, 0.002f, 0.08f);
                Tone(b, i * 0.055f, 0.14f, NoteHz(notes[i] + 12), NoteHz(notes[i] + 12), Wave.Tri, 0.14f, 0.002f, 0.08f);
            }
            Hiss(b, 0.2f, 0.22f, 0.08f, 1f, 0.01f, 0.18f);
            return b;
        }
        static float[] Spawn() { var b = Buf(0.16f); Tone(b, 0f, 0.12f, 620f, 240f, Wave.Sine, 0.5f, 0.001f, 0.06f); Hiss(b, 0f, 0.03f, 0.15f, 1f); return b; }
        static float[] ShootArrow() { var b = Buf(0.12f); Hiss(b, 0f, 0.09f, 0.25f, 1f, 0.004f, 0.07f); Tone(b, 0f, 0.07f, 1600f, 700f, Wave.Sine, 0.12f, 0.001f, 0.05f); return b; }
        static float[] ShootMagic() { var b = Buf(0.2f); Tone(b, 0f, 0.16f, 520f, 1300f, Wave.Square12, 0.18f, 0.005f, 0.1f, 0.03f); Tone(b, 0.02f, 0.14f, 1040f, 2200f, Wave.Sine, 0.1f, 0.005f, 0.1f); return b; }
        static float[] ShootCannon() { var b = Buf(0.3f); Tone(b, 0f, 0.22f, 140f, 45f, Wave.Sine, 0.6f, 0.001f, 0.15f); Hiss(b, 0f, 0.18f, 0.3f, 0.1f, 0.001f, 0.14f); return b; }
        static float[] MonsterDie() { var b = Buf(0.2f); Tone(b, 0f, 0.15f, 520f, 110f, Wave.Square, 0.2f, 0.001f, 0.08f); Hiss(b, 0f, 0.1f, 0.18f, 0.5f, 0.001f, 0.08f); return b; }
        static float[] CastleHit() { var b = Buf(0.4f); Tone(b, 0f, 0.3f, 95f, 38f, Wave.Sine, 0.7f, 0.001f, 0.2f); Hiss(b, 0f, 0.25f, 0.3f, 0.15f, 0.001f, 0.2f); Tone(b, 0.02f, 0.18f, 200f, 120f, Wave.Square, 0.12f, 0.001f, 0.12f); return b; }
        static float[] BossRoar()
        {
            var b = Buf(1.3f);
            Tone(b, 0f, 1.2f, 120f, 70f, Wave.Saw, 0.32f, 0.08f, 0.5f, 0.06f);
            Tone(b, 0f, 1.2f, 181f, 105f, Wave.Saw, 0.18f, 0.08f, 0.5f, 0.08f);
            Hiss(b, 0f, 1.1f, 0.25f, 0.2f, 0.06f, 0.5f);
            return b;
        }
        static float[] BossWarn()
        {
            var b = Buf(1.0f);
            Tone(b, 0f, 0.4f, NoteHz(57), NoteHz(57), Wave.Square, 0.22f, 0.02f, 0.06f);
            Tone(b, 0.42f, 0.55f, NoteHz(52), NoteHz(52), Wave.Square, 0.24f, 0.02f, 0.25f, 0.01f);
            Tone(b, 0f, 0.97f, NoteHz(45), NoteHz(40), Wave.Tri, 0.25f, 0.02f, 0.3f);
            return b;
        }
        static float[] HeroSwing() { var b = Buf(0.12f); Hiss(b, 0f, 0.1f, 0.22f, 0.8f, 0.02f, 0.06f); Tone(b, 0f, 0.08f, 900f, 300f, Wave.Sine, 0.08f, 0.01f, 0.05f); return b; }
        static float[] Skill()
        {
            var b = Buf(0.75f);
            Hiss(b, 0f, 0.35f, 0.18f, 0.9f, 0.25f, 0.05f);
            Tone(b, 0f, 0.35f, 300f, 1200f, Wave.Saw, 0.12f, 0.2f, 0.05f);
            Tone(b, 0.35f, 0.38f, 160f, 40f, Wave.Sine, 0.7f, 0.001f, 0.3f);
            Hiss(b, 0.35f, 0.35f, 0.35f, 0.2f, 0.001f, 0.3f);
            return b;
        }
        static float[] Gem() { var b = Buf(0.3f); int[] n = { 88, 91, 95 }; for (int i = 0; i < 3; i++) Tone(b, i * 0.05f, 0.14f, NoteHz(n[i]), NoteHz(n[i]), Wave.Tri, 0.28f, 0.002f, 0.1f); return b; }
        static float[] Unlock() { var b = Buf(0.55f); int[] n = { 72, 79, 84 }; for (int i = 0; i < 3; i++) Tone(b, i * 0.09f, 0.3f, NoteHz(n[i]), NoteHz(n[i]), Wave.Square25, 0.2f, 0.002f, 0.2f); Hiss(b, 0f, 0.06f, 0.1f, 0.3f); return b; }
        // ---- am thanh thao tac them (ngan = bam / keo, dai = mo bang / nhan qua / vao man) ----
        static float[] Open() { var b = Buf(0.22f); Tone(b, 0f, 0.14f, 420f, 880f, Wave.Sine, 0.3f, 0.004f, 0.1f); Tone(b, 0.04f, 0.12f, 840f, 1320f, Wave.Tri, 0.14f, 0.004f, 0.09f); Hiss(b, 0f, 0.06f, 0.08f, 0.9f, 0.002f, 0.05f); return b; }
        static float[] CloseSnd() { var b = Buf(0.18f); Tone(b, 0f, 0.12f, 880f, 380f, Wave.Sine, 0.28f, 0.003f, 0.09f); Tone(b, 0.02f, 0.08f, 1180f, 620f, Wave.Tri, 0.1f, 0.003f, 0.06f); return b; }
        static float[] Tab() { var b = Buf(0.1f); Tone(b, 0f, 0.05f, 900f, 900f, Wave.Square25, 0.2f, 0.001f, 0.03f); Tone(b, 0.045f, 0.05f, 1200f, 1200f, Wave.Square25, 0.2f, 0.001f, 0.04f); return b; }
        static float[] Pick() { var b = Buf(0.1f); Tone(b, 0f, 0.08f, 500f, 760f, Wave.Sine, 0.32f, 0.002f, 0.05f); Hiss(b, 0f, 0.02f, 0.1f, 1f); return b; }
        static float[] Toggle() { var b = Buf(0.16f); Tone(b, 0f, 0.06f, 700f, 700f, Wave.Square, 0.18f, 0.001f, 0.03f); Tone(b, 0.07f, 0.08f, 1050f, 1050f, Wave.Square, 0.18f, 0.001f, 0.05f); return b; }
        static float[] Buy()
        {
            var b = Buf(0.5f);
            Tone(b, 0f, 0.06f, NoteHz(86), NoteHz(86), Wave.Square25, 0.2f, 0.001f, 0.02f);
            Tone(b, 0.07f, 0.4f, NoteHz(93), NoteHz(93), Wave.Tri, 0.28f, 0.001f, 0.3f);
            Hiss(b, 0.07f, 0.2f, 0.12f, 1f, 0.001f, 0.15f);
            return b;
        }
        static float[] Claim()
        {
            var b = Buf(1.1f);
            int[] n = { 72, 76, 79, 84, 88, 91 };
            for (int i = 0; i < n.Length; i++) Tone(b, i * 0.08f, 0.45f, NoteHz(n[i]), NoteHz(n[i]), Wave.Square25, 0.16f, 0.002f, 0.3f);
            Tone(b, 0.5f, 0.6f, NoteHz(96), NoteHz(96), Wave.Tri, 0.22f, 0.002f, 0.5f, 0.01f);
            Hiss(b, 0.45f, 0.5f, 0.08f, 1f, 0.01f, 0.4f);
            return b;
        }
        static float[] Portal() { var b = Buf(0.45f); Tone(b, 0f, 0.4f, 200f, 1400f, Wave.Sine, 0.3f, 0.01f, 0.2f, 0.05f); Tone(b, 0.05f, 0.35f, 300f, 2000f, Wave.Tri, 0.1f, 0.01f, 0.2f); Hiss(b, 0f, 0.35f, 0.1f, 0.8f, 0.05f, 0.2f); return b; }
        static float[] MapStart()
        {
            var b = Buf(1.3f);
            int[] n = { 67, 72, 76, 79, 84 };
            float[] st = { 0f, 0.14f, 0.28f, 0.42f, 0.6f };
            for (int i = 0; i < n.Length; i++)
            {
                float d = i == n.Length - 1 ? 0.7f : 0.16f;
                Tone(b, st[i], d, NoteHz(n[i]), NoteHz(n[i]), Wave.Square25, 0.2f, 0.003f, 0.08f);
                Tone(b, st[i], d, NoteHz(n[i] - 12), NoteHz(n[i] - 12), Wave.Tri, 0.2f, 0.003f, 0.08f);
            }
            Kick(b, 0f, 0.35f); Kick(b, 0.6f, 0.4f); Snare(b, 0.6f, 0.2f);
            return b;
        }
        static float[] HeroMove() { var b = Buf(0.12f); Tone(b, 0f, 0.09f, 330f, 520f, Wave.Tri, 0.22f, 0.003f, 0.06f); Hiss(b, 0f, 0.03f, 0.08f, 0.6f); return b; }
        static float[] HeroHurt() { var b = Buf(0.22f); Tone(b, 0f, 0.16f, 300f, 110f, Wave.Square, 0.24f, 0.001f, 0.1f); Hiss(b, 0f, 0.08f, 0.18f, 0.5f, 0.001f, 0.06f); return b; }
        static float[] HeroDown() { var b = Buf(0.8f); int[] n = { 64, 60, 57, 52 }; for (int i = 0; i < n.Length; i++) Tone(b, i * 0.16f, 0.3f, NoteHz(n[i]), NoteHz(n[i]) * 0.97f, Wave.Tri, 0.25f, 0.003f, 0.2f); Hiss(b, 0f, 0.1f, 0.15f, 0.4f); return b; }
        static float[] Revive() { var b = Buf(0.8f); int[] n = { 60, 64, 67, 72, 76 }; for (int i = 0; i < n.Length; i++) Tone(b, i * 0.09f, 0.4f, NoteHz(n[i]), NoteHz(n[i]), Wave.Sine, 0.25f, 0.003f, 0.3f); Hiss(b, 0f, 0.5f, 0.06f, 1f, 0.1f, 0.3f); return b; }
        static float[] BossSlam() { var b = Buf(0.6f); Tone(b, 0f, 0.5f, 80f, 30f, Wave.Sine, 0.8f, 0.001f, 0.35f); Hiss(b, 0f, 0.35f, 0.4f, 0.12f, 0.001f, 0.3f); Tone(b, 0f, 0.2f, 180f, 60f, Wave.Square, 0.15f, 0.001f, 0.15f); return b; }
        static float[] Ally() { var b = Buf(0.18f); Tone(b, 0f, 0.1f, 400f, 640f, Wave.Square25, 0.18f, 0.002f, 0.06f); Tone(b, 0.06f, 0.1f, 640f, 800f, Wave.Square25, 0.14f, 0.002f, 0.06f); return b; }
        static float[] TickSnd() { var b = Buf(0.05f); Tone(b, 0f, 0.03f, 1500f, 1500f, Wave.Square12, 0.18f, 0.001f, 0.02f); return b; }

        static float[] Upgrade()
        {
            var b = Buf(0.45f);
            Tone(b, 0f, 0.05f, NoteHz(79), NoteHz(79), Wave.Square25, 0.25f, 0.001f, 0.01f);
            Tone(b, 0.05f, 0.05f, NoteHz(84), NoteHz(84), Wave.Square25, 0.25f, 0.001f, 0.01f);
            Tone(b, 0.10f, 0.3f, NoteHz(91), NoteHz(91), Wave.Square25, 0.25f, 0.001f, 0.25f);
            Tone(b, 0.10f, 0.3f, NoteHz(79), NoteHz(79), Wave.Tri, 0.2f, 0.001f, 0.25f);
            return b;
        }
        static float[] Victory()
        {
            var b = Buf(1.9f);
            int[] mel = { 72, 76, 79, 84, 79, 84 };
            float[] st = { 0f, 0.13f, 0.26f, 0.39f, 0.65f, 0.78f };
            float[] du = { 0.12f, 0.12f, 0.12f, 0.25f, 0.12f, 1.0f };
            for (int i = 0; i < mel.Length; i++)
            {
                Tone(b, st[i], du[i], NoteHz(mel[i]), NoteHz(mel[i]), Wave.Square25, 0.22f, 0.003f, 0.06f, i == mel.Length - 1 ? 0.012f : 0f);
                Tone(b, st[i], du[i], NoteHz(mel[i] - 12), NoteHz(mel[i] - 12), Wave.Tri, 0.2f, 0.003f, 0.06f);
            }
            Snare(b, 0.78f, 0.25f); Kick(b, 0.78f, 0.4f);
            return b;
        }
        static float[] Defeat()
        {
            var b = Buf(1.9f);
            int[] mel = { 67, 66, 65, 64 };
            for (int i = 0; i < mel.Length; i++)
            {
                float dur = i == 3 ? 0.9f : 0.32f;
                Tone(b, i * 0.34f, dur, NoteHz(mel[i]), NoteHz(mel[i]) * (i == 3 ? 0.97f : 1f), Wave.Square25, 0.2f, 0.005f, 0.1f, i == 3 ? 0.015f : 0f);
                Tone(b, i * 0.34f, dur, NoteHz(mel[i] - 12), NoteHz(mel[i] - 12), Wave.Tri, 0.2f, 0.005f, 0.1f);
            }
            return b;
        }
        static float[] Chest()
        {
            var b = Buf(1.0f);
            Tone(b, 0f, 0.12f, 90f, 60f, Wave.Sine, 0.4f, 0.001f, 0.08f);
            int[] n = { 79, 83, 86, 91, 95, 98 };
            for (int i = 0; i < n.Length; i++) Tone(b, 0.12f + i * 0.06f, 0.3f, NoteHz(n[i]), NoteHz(n[i]), Wave.Tri, 0.2f, 0.002f, 0.22f);
            Hiss(b, 0.1f, 0.6f, 0.08f, 1f, 0.05f, 0.4f);
            return b;
        }
        static float[] Error() { var b = Buf(0.3f); Tone(b, 0f, 0.1f, 160f, 150f, Wave.Square, 0.22f, 0.002f, 0.02f); Tone(b, 0.14f, 0.12f, 140f, 130f, Wave.Square, 0.22f, 0.002f, 0.04f); return b; }
        static float[] Ice() { var b = Buf(0.35f); Hiss(b, 0f, 0.06f, 0.35f, 1f, 0.001f, 0.04f); Tone(b, 0.02f, 0.28f, 2400f, 1500f, Wave.Sine, 0.12f, 0.002f, 0.2f); Tone(b, 0.05f, 0.2f, 3200f, 2600f, Wave.Sine, 0.08f, 0.002f, 0.15f); return b; }
        static float[] Splash() { var b = Buf(0.4f); Hiss(b, 0f, 0.35f, 0.3f, 0.35f, 0.005f, 0.3f); Tone(b, 0f, 0.12f, 700f, 300f, Wave.Sine, 0.12f, 0.002f, 0.08f); return b; }

        // =====================================================================
        // Nhac nen chiptune (vong lap lien mach)
        // =====================================================================
        enum SongStyle { Menu, Battle, Boss }

        static float[] Song(SongStyle style)
        {
            float bpm; int root; int[] prog; bool minor; int seed;
            switch (style)
            {
                case SongStyle.Battle: bpm = 132f; root = 57; minor = true; prog = new[] { 0, -4, 3, -2 }; seed = 7; break;   // Am: i - VI - III - VII
                case SongStyle.Boss: bpm = 150f; root = 50; minor = true; prog = new[] { 0, 0, -4, -2 }; seed = 13; break;    // Dm: i - i - VI - VII
                default: bpm = 100f; root = 60; minor = false; prog = new[] { 0, 7, 9, 5 }; seed = 3; break;                  // C: I - V - vi - IV
            }
            int bars = 16;
            float beat = 60f / bpm;
            float step = beat / 4f;                 // not moc doi (16th)
            float total = bars * 4 * beat;
            var b = Buf(total);
            var rng = new System.Random(seed);
            int[] scale = minor ? new[] { 0, 2, 3, 5, 7, 8, 10 } : new[] { 0, 2, 4, 5, 7, 9, 11 };

            // Giai dieu 2 bar lap lai co bien the -> de nho
            int[] motif = new int[32];
            for (int i = 0; i < motif.Length; i++) motif[i] = (i % 4 == 0 || rng.Next(3) > 0) ? rng.Next(0, 7) : -1;

            for (int bar = 0; bar < bars; bar++)
            {
                int chordRoot = root + prog[bar % prog.Length];
                int off = prog[bar % prog.Length];
                bool minorChord = minor ? off == 0 : off == 9;   // i (giong thu) / vi (giong truong) la hop am thu, con lai la truong
                int[] chord = { chordRoot, chordRoot + (minorChord ? 3 : 4), chordRoot + 7 };
                float barT = bar * 4 * beat;

                // Trong: kick phach 1 & 3, snare 2 & 4, hat moc doi
                for (int s = 0; s < 16; s++)
                {
                    float t = barT + s * step;
                    if (style == SongStyle.Boss) { if (s % 4 == 0 || s == 10) Kick(b, t, 0.42f); }
                    else if (s == 0 || s == 8 || (style == SongStyle.Battle && s == 10)) Kick(b, t, 0.38f);
                    if (s == 4 || s == 12) Snare(b, t, style == SongStyle.Menu ? 0.14f : 0.2f);
                    if (s % 2 == 0) Hat(b, t, style == SongStyle.Menu ? 0.05f : 0.07f);
                }

                // Bass (tam giac): Menu not den, Battle/Boss not moc doi chay
                int bassNote = chordRoot - 24;
                if (style == SongStyle.Menu)
                {
                    for (int q = 0; q < 4; q++) Tone(b, barT + q * beat, beat * 0.9f, NoteHz(q % 2 == 0 ? bassNote : bassNote + 7), NoteHz(q % 2 == 0 ? bassNote : bassNote + 7), Wave.Tri, 0.32f, 0.005f, 0.05f);
                }
                else
                {
                    for (int e = 0; e < 8; e++)
                    {
                        int nn = bassNote + ((e % 4 == 3) ? 12 : 0);
                        Tone(b, barT + e * beat * 0.5f, beat * 0.45f, NoteHz(nn), NoteHz(nn), Wave.Tri, 0.34f, 0.003f, 0.03f);
                    }
                }

                // Hop am arpeggio nhe (square 12.5%)
                for (int s = 0; s < 16; s += 2)
                {
                    int an = chord[(s / 2) % 3] + 12;
                    Tone(b, barT + s * step, step * 1.6f, NoteHz(an), NoteHz(an), Wave.Square12, style == SongStyle.Menu ? 0.045f : 0.055f, 0.002f, 0.03f);
                }

                // Giai dieu chinh (square 25%): 2 bar dau nghi cho nhac "vao", sau do lap motif + bien the
                if (bar >= 2)
                {
                    int half = (bar % 2) * 16;
                    for (int s = 0; s < 16; s += 2)
                    {
                        int deg = motif[(half + s) % motif.Length];
                        if (deg < 0) continue;
                        if (bar >= 10 && s % 4 == 2) deg = (deg + 2) % 7;   // bien the nua sau
                        int mel = root + 12 + scale[deg] + (deg < 2 && bar % 4 == 3 ? 12 : 0);
                        float len = step * ((s % 8 == 6) ? 3.6f : 1.8f);
                        Tone(b, barT + s * step, len, NoteHz(mel), NoteHz(mel), Wave.Square25, style == SongStyle.Menu ? 0.12f : 0.13f, 0.004f, 0.04f, 0.004f);
                    }
                }
            }
            return b;
        }

        // =====================================================================
        // Ghi WAV (chuan hoa am luong + gioi han mem)
        // =====================================================================
        static void WriteWav(string assetPath, float[] data, float peak)
        {
            float max = 0.0001f;
            for (int i = 0; i < data.Length; i++) max = Mathf.Max(max, Mathf.Abs(data[i]));
            float gain = peak / max;

            using (var fs = new FileStream(Path.GetFullPath(assetPath), FileMode.Create))
            using (var w = new BinaryWriter(fs))
            {
                int bytes = data.Length * 2;
                w.Write(new[] { (byte)'R', (byte)'I', (byte)'F', (byte)'F' });
                w.Write(36 + bytes);
                w.Write(new[] { (byte)'W', (byte)'A', (byte)'V', (byte)'E' });
                w.Write(new[] { (byte)'f', (byte)'m', (byte)'t', (byte)' ' });
                w.Write(16);
                w.Write((short)1);       // PCM
                w.Write((short)1);       // mono
                w.Write(Rate);
                w.Write(Rate * 2);
                w.Write((short)2);
                w.Write((short)16);
                w.Write(new[] { (byte)'d', (byte)'a', (byte)'t', (byte)'a' });
                w.Write(bytes);
                for (int i = 0; i < data.Length; i++)
                {
                    float v = data[i] * gain;
                    v = v / (1f + Mathf.Abs(v) * 0.15f) * 1.15f;   // gioi han mem, tranh ro
                    w.Write((short)Mathf.Clamp(Mathf.RoundToInt(v * 32767f), -32768, 32767));
                }
            }
        }
    }
}
