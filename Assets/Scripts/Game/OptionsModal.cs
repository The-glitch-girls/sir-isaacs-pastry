using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Options modal (OpcionesModal.tscn + opciones_modal.gd): music and SFX
    /// volume, window resolution and language.
    /// </summary>
    public class OptionsModal : MonoBehaviour
    {
        static readonly Vector2Int[] Resolutions =
        {
            new Vector2Int(1920, 1080),
            new Vector2Int(1600, 900),
            new Vector2Int(1366, 768),
            new Vector2Int(1280, 720),
        };

        static readonly string[] LanguageNames = { "Español", "English", "Français" };
        static readonly string[] LanguageCodes = { "es", "en", "fr" };

        static readonly Dictionary<string, string[]> LabelsByLanguage = new Dictionary<string, string[]>
        {
            // title, music, sfx, language, resolution
            { "es", new[] { "Opciones", "Música", "SFX", "Idioma", "Resolución de Pantalla" } },
            { "en", new[] { "Settings", "Music", "SFX", "Language", "Screen Resolution" } },
            { "fr", new[] { "Paramètres", "Musique", "SFX", "Langue", "Résolution d’écran" } },
        };

        Text title, labelMusic, labelSfx, labelLanguage, labelResolution;
        Slider musicSlider, sfxSlider;
        OptionButton screenButton, languageButton;
        Button accessibilityButton;

        public static OptionsModal Create(Transform parent)
        {
            var rt = UIFactory.Rect(parent, "OptionsModal", 0f, 0f, Stage.Width, Stage.Height);
            var modal = rt.gameObject.AddComponent<OptionsModal>();
            modal.Build(rt);
            return modal;
        }

        void Build(RectTransform root)
        {
            // Blocks clicks to the menu underneath (Control mouse_filter STOP)
            var bg = UIFactory.Image(root, "Background", Assets.Background("level1"), 0f, 0f, 1152f, 648f);
            bg.raycastTarget = true;
            var paper = UIFactory.Image(root, "Paper", Assets.Ui("text_message"), -64f, -113f, 1292f, 932f);
            paper.color = new Color(1f, 1f, 1f, 0.894118f);

            var font = Assets.Macondo;
            title = UIFactory.Label(root, "Titulo", "OPCIONES", font, 47, Color.black, 40f, 121f, 1069f, 63f, TextAnchor.UpperCenter);

            var exit = UIFactory.TextureButton(root, "salir", Assets.Ui("close-btn"), null, 877f, 119f, 82f, 76f);
            UIFactory.OnClick(exit, OnExitPressed);

            labelSfx = UIFactory.Label(root, "LabelSFX", "SFX", font, 32, Color.black, 221f, 178f, 600f, 39f, TextAnchor.UpperLeft);
            UIFactory.Image(root, "SFXMute", Assets.Ui("ic_volume_off_fill"), 242f, 223f, 40f, 40f, true);
            sfxSlider = Widgets.HSlider(root, "SFXSlider", 327f, 232f, 457f, 22f);
            UIFactory.Image(root, "SFXVolumeUp", Assets.Ui("ic_volume_on_fill"), 852f, 223f, 40f, 40f, true);

            UIFactory.Image(root, "MusicaMute", Assets.Ui("ic_volume_off_fill"), 242f, 327f, 40f, 40f, true);
            musicSlider = Widgets.HSlider(root, "MusicaSlider", 330f, 337f, 461f, 22f);
            UIFactory.Image(root, "MusicaVolumeUp", Assets.Ui("ic_volume_on_fill"), 853f, 328f, 40f, 40f, true);
            labelMusic = UIFactory.Label(root, "LabelMusica", "Música", font, 32, Color.black, 222f, 280f, 300f, 39f, TextAnchor.UpperLeft);

            labelResolution = UIFactory.Label(root, "LabelResolucion", "Resolución de Pantalla", font, 32, Color.black, 286f, 472f, 340f, 39f, TextAnchor.UpperLeft);
            labelResolution.horizontalOverflow = HorizontalWrapMode.Overflow;
            labelLanguage = UIFactory.Label(root, "LabelIdioma", "Idioma", font, 32, Color.black, 395f, 404f, 160f, 39f, TextAnchor.UpperLeft);
            labelLanguage.horizontalOverflow = HorizontalWrapMode.Overflow;

            accessibilityButton = UIFactory.InteractButton(root, "Accessibility", "", 452f, 530f, 247f, 76f);
            UIFactory.OnClick(accessibilityButton, () =>
            {
                AudioManager.I.PlayClick();
                SettingsModal.Create(root);
            });

            // Created last so an open list draws above the labels
            languageButton = Widgets.OptionButton(root, "Idioma", 558f, 406f, 199f, 38f, font, 24);
            screenButton = Widgets.OptionButton(root, "Pantalla", 640f, 472f, 199f, 38f, font, 24);

            foreach (var res in Resolutions) screenButton.AddItem(res.x + "x" + res.y);
            screenButton.AddItem("Pantalla Completa");
            foreach (var language in LanguageNames) languageButton.AddItem(language);

            screenButton.ItemSelected += OnResolutionSelected;
            languageButton.ItemSelected += OnLanguageSelected;

            int current = System.Array.IndexOf(LanguageCodes, GlobalManager.I.gameLanguage);
            if (current >= 0) languageButton.Select(current);

            // Sliders start at the saved volumes
            musicSlider.SetValueWithoutNotify(AudioManager.I.MusicVolume * 100f);
            sfxSlider.SetValueWithoutNotify(AudioManager.I.SfxVolume * 100f);
            musicSlider.onValueChanged.AddListener(v => AudioManager.I.SetMusicVolume(v / 100f));
            sfxSlider.onValueChanged.AddListener(v => AudioManager.I.SetSfxVolume(v / 100f));

            UpdateLabels();
        }

        void OnResolutionSelected(int index)
        {
            if (index < Resolutions.Length) WindowMode.Windowed(Resolutions[index].x, Resolutions[index].y);
            else WindowMode.Fullscreen();
        }

        void OnLanguageSelected(int index)
        {
            GlobalManager.I.SetLanguage(LanguageCodes[index]);
            UpdateLabels();
        }

        void UpdateLabels()
        {
            if (!LabelsByLanguage.TryGetValue(GlobalManager.I.gameLanguage, out var labels)) labels = LabelsByLanguage["es"];
            title.text = labels[0];
            labelMusic.text = labels[1];
            labelSfx.text = labels[2];
            labelLanguage.text = labels[3];
            labelResolution.text = labels[4];
            var menu = DataLoader.ReadDict("menu_labels");
            string lang = GlobalManager.I.gameLanguage;
            UIFactory.ButtonLabel(accessibilityButton).text =
                (menu.ContainsKey(lang) ? menu.Dict(lang) : menu.Dict("es")).Dict("settings").Str("button", "Accesibilidad");
        }

        void OnExitPressed() => GameController.I.LoadMainMenu();
    }
}
