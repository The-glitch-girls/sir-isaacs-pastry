using System.Collections.Generic;
using UnityEngine;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Port of the AudioManager autoload. Every AudioStreamPlayer of
    /// AudioManager.tscn becomes an AudioSource with the same clip and dB level.
    /// The Godot "Music" and "SFX" buses are two volume multipliers.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager I { get; private set; }

        public enum Bus { Music, Sfx }

        class Player
        {
            public AudioSource source;
            public float baseDb;
            public Bus bus;
        }

        readonly List<Player> players = new List<Player>();
        Player click, collect, correctRecipe, wrongRecipe, recipeReady, whisking, timeUp, gameOver, win;
        Player gameMusic, finalMusic, customerComplaint, crowdTalking, newtonHumming;

        public float MusicVolume { get; private set; } = 1f;
        public float SfxVolume { get; private set; } = 1f;

        // Club Penguin style combo
        public const float ComboWindow = 1.5f;
        public const float MaxComboPitch = 1.5f;
        int comboCount;
        float lastCollectTime;

        // Music acceleration
        const float MusicBasePitch = 1f;
        Tween musicSpeedTween;

        public static AudioManager Create(Transform parent)
        {
            var go = new GameObject("AudioManager");
            go.transform.SetParent(parent, false);
            I = go.AddComponent<AudioManager>();
            I.Build();
            return I;
        }

        void Build()
        {
            click = Add("sfx/global/sfx_click_pop", -20f, Bus.Sfx);
            collect = Add("sfx/minigame/sfx_collect_item", -6f, Bus.Sfx);
            whisking = Add("sfx/minigame/sfx_whisking", -4f, Bus.Sfx);
            correctRecipe = Add("sfx/minigame/sfx_recipe_good", -16f, Bus.Sfx);
            wrongRecipe = Add("sfx/minigame/sfx_recipe_bad", -16f, Bus.Sfx);
            recipeReady = Add("sfx/minigame/sfx_recipe_ready", -16f, Bus.Sfx);
            crowdTalking = Add("sfx/global/sfx_crowd_talking", -12f, Bus.Sfx);
            newtonHumming = Add("sfx/characters/sfx_newton_humming", 0f, Bus.Sfx);
            gameMusic = Add("music/isaacs_pastry_game", -12f, Bus.Music);
            finalMusic = Add("music/isaacs_pastry_end", -9f, Bus.Music);
            timeUp = Add("sfx/global/sfx_time_up", -24f, Bus.Sfx);
            gameOver = Add("sfx/global/sfx_game_over", -24f, Bus.Sfx);
            win = Add("sfx/global/sfx_win", -24f, Bus.Sfx);
            customerComplaint = Add(null, -10f, Bus.Sfx);
            // The click must still sound while the pause menu holds the listener paused.
            click.source.ignoreListenerPause = true;
            LoadSettings();
        }

        // ---- Persistence (user://audio_settings.cfg in Godot) ----
        readonly SaveStore settings = new SaveStore("audio_settings.json");

        void LoadSettings()
        {
            settings.Load();
            MusicVolume = Mathf.Clamp01(JsonExt.ToFloat(settings.GetValue("audio", "music_volume", 1f)));
            SfxVolume = Mathf.Clamp01(JsonExt.ToFloat(settings.GetValue("audio", "sfx_volume", 1f)));
            ApplyAll();
        }

        void SaveSetting(string key, float value)
        {
            settings.SetValue("audio", key, value);
            settings.Save();
        }

        Player Add(string clip, float db, Bus bus)
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            if (clip != null) src.clip = Assets.Clip("Audio/" + clip);
            var p = new Player { source = src, baseDb = db, bus = bus };
            players.Add(p);
            Apply(p);
            return p;
        }

        static float DbToLinear(float db) => Mathf.Pow(10f, db / 20f);

        void Apply(Player p)
        {
            p.source.volume = DbToLinear(p.baseDb) * (p.bus == Bus.Music ? MusicVolume : SfxVolume);
        }

        void ApplyAll()
        {
            foreach (var p in players) Apply(p);
        }

        void Update()
        {
            // Reset the combo when too much time passed
            if (comboCount > 0 && Time.realtimeSinceStartup - lastCollectTime > ComboWindow) comboCount = 0;
        }

        static void Play(Player p)
        {
            if (p != null && p.source.clip != null) p.source.Play();
        }

        static void Stop(Player p)
        {
            if (p != null && p.source.isPlaying) p.source.Stop();
        }

        public void PlayClick() => Play(click);

        public void PlayCollectIngredient()
        {
            float now = Time.realtimeSinceStartup;
            comboCount = now - lastCollectTime < ComboWindow ? comboCount + 1 : 1;
            lastCollectTime = now;
            collect.source.pitch = Mathf.Min(1f + (comboCount - 1) * 0.08f, MaxComboPitch);
            Play(collect);
        }

        public int CurrentCombo => comboCount;

        public void ResetCombo()
        {
            comboCount = 0;
            collect.source.pitch = 1f;
        }

        public void PlayCorrectRecipe() => Play(correctRecipe);
        public void PlayWrongRecipe() => Play(wrongRecipe);
        public void PlayRecipeReady() => Play(recipeReady);
        public void PlayWhisking() => Play(whisking);
        public void PlayTimeUp() => Play(timeUp);
        public void PlayGameOver() => Play(gameOver);
        public void PlayWin() => Play(win);
        public void PlayEndMusic() => Play(finalMusic);
        public void PlayCrowdTalking() => Play(crowdTalking);
        public void PlayNewtonHumming() => Play(newtonHumming);

        public void PlayGameMusic()
        {
            if (!gameMusic.source.isPlaying) Play(gameMusic);
        }

        /// <summary>Customer voice: "genre_mood", looping while the customer waits.</summary>
        public void PlayCustomer(string genre, string moodId, bool isResult = false)
        {
            var clip = Assets.Clip("Audio/sfx/characters/sfx_" + genre + "_" + moodId);
            if (clip == null) return;
            customerComplaint.source.clip = clip;
            customerComplaint.source.loop = !isResult;
            customerComplaint.source.Play();
        }

        public void StopWhisking() => Stop(whisking);
        public void StopEndMusic() => Stop(finalMusic);
        public void StopCustomer() => Stop(customerComplaint);
        public void StopCrowdTalking() => Stop(crowdTalking);
        public void StopNewtonHumming() => Stop(newtonHumming);

        public void StopGameMusic()
        {
            StopCrowdTalking();
            Stop(gameMusic);
        }

        // ---- Music speed ----
        public void SetMusicSpeed(float targetPitch, float duration = 0.5f)
        {
            if (musicSpeedTween != null && musicSpeedTween.IsRunning) musicSpeedTween.Kill();
            musicSpeedTween = Runner.Tween(this, true);
            musicSpeedTween.Pitch(gameMusic.source, targetPitch, duration).SetTrans(Trans.Sine);
        }

        public void SpeedUpMusicGradually(float factor = 0.05f)
        {
            SetMusicSpeed(Mathf.Min(gameMusic.source.pitch + factor, 1.4f), 0.3f);
        }

        public void ResetMusicSpeed()
        {
            SetMusicSpeed(MusicBasePitch, 0.5f);
            ResetCombo();
        }

        // ---- Volumes ----
        public void SetMusicVolume(float volume)
        {
            MusicVolume = Mathf.Clamp01(volume);
            ApplyAll();
            SaveSetting("music_volume", MusicVolume);
        }

        public void SetSfxVolume(float volume)
        {
            SfxVolume = Mathf.Clamp01(volume);
            ApplyAll();
            SaveSetting("sfx_volume", SfxVolume);
        }

        /// <summary>Freezes every sound but the UI click while the game is paused.</summary>
        public static void SetPaused(bool paused) => AudioListener.pause = paused;
    }
}
