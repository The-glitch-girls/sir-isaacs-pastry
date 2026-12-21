using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Main menu (MainMenu.tscn + main_scene.gd): three hand-drawn paper
    /// buttons hit-tested with polygons, a quit button and the version label.
    /// </summary>
    public class MainMenu : GameScreen
    {
        public const string Version = "v0.5.0";
        OptionsModal activeOptions;
        Credits activeCredits;

        /// <summary>One Area2D button: its position and collision polygon.</summary>
        class PolygonButton
        {
            public Vector2 position;
            public Vector2[] polygon;
            public Text label;

            /// <summary>
            /// Godot's _get_btn_at adds the points to the global position without
            /// the node's rotation, so the hit area is the unrotated polygon.
            /// </summary>
            public bool Contains(Vector2 p)
            {
                var global = new Vector2[polygon.Length];
                for (int i = 0; i < polygon.Length; i++) global[i] = position + polygon[i];
                return PolygonHitArea.Contains(global, p);
            }
        }

        PolygonButton btnJugar, btnOpciones, btnCreditos;
        Texture2D cursorHand;

        protected override void Build()
        {
            UIFactory.Image(Root, "Fondo", Assets.Background("main_menu"), 0f, 0f, 1152f, 648f);

            btnJugar = CreateButton("Jugar", new Vector2(86f, 122f), 0.139626f, "btn1", 0f,
                new[] { new Vector2(3f, 79f), new Vector2(23f, 164f), new Vector2(340f, 93f), new Vector2(320f, 5f) },
                new Rect(6f, 81f, 322f, 83f), -0.221657f);
            btnOpciones = CreateButton("Opciones", new Vector2(210f, 286f), 0f, "btn2", -0.139626f,
                new[] { new Vector2(12f, 2f), new Vector2(17f, 89f), new Vector2(341f, 71f), new Vector2(335f, -17f) },
                new Rect(12f, 5f, 322f, 83f), -0.0645772f);
            btnCreditos = CreateButton("Creditos", new Vector2(91f, 360f), 0.139626f, "btn3", 0f,
                new[] { new Vector2(3.34016f, 23.7664f), new Vector2(7.80443f, 113.014f), new Vector2(333.538f, 95.5099f),
                        new Vector2(326.676f, 3.57022f), new Vector2(6.1718f, 22.3586f) },
                new Rect(5.73821f, 26.4589f, 319f, 86f), -0.0645772f);

            var salir = UIFactory.TextureButton(Root, "Salir", Assets.Ui("close-btn"), null, 1030f, 29f, 83f, 76f);
            UIFactory.OnClick(salir, OnSalirPressed);

            UIFactory.Label(Root, "VersionLabel", Version, Assets.Macondo, 28, new Color(0.713726f, 0.631373f, 0.521569f),
                1030f, 591f, 69f, 34f, TextAnchor.UpperLeft).horizontalOverflow = HorizontalWrapMode.Overflow;

            SetButtonLabels();

            var hand = Assets.Ui("hand_point");
            cursorHand = hand != null ? hand.texture : null;
            if (cursorHand != null) Cursor.SetCursor(cursorHand, new Vector2(16f, 16f), CursorMode.Auto);

            GlobalManager.I.LanguageChanged += OnLanguageChanged;
        }

        PolygonButton CreateButton(string name, Vector2 position, float rotation, string texture, float textureRotation,
            Vector2[] polygon, Rect labelRect, float labelRotation)
        {
            // Area2D → CollisionPolygon2D → TextureRect + Label
            var area = UIFactory.Node(Root, name, position);
            area.SetRotation(rotation);
            var art = UIFactory.ImageNative(area, "TextureRect", Assets.Ui(texture), 0f, 0f);
            art.rectTransform.SetRotation(textureRotation);
            var label = UIFactory.Label(area, "Label", name, null, 42, Color.white,
                labelRect.x, labelRect.y, labelRect.width, labelRect.height, TextAnchor.MiddleCenter);
            UITheme.MainMenuButton.Apply(label);
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.rectTransform.SetRotation(labelRotation);
            return new PolygonButton { position = position, polygon = polygon, label = label };
        }

        void Update()
        {
            if (!Input.GetMouseButtonDown(0)) return;
            // A modal on top (options, credits) takes the clicks
            if (activeOptions != null || activeCredits != null) return;
            var mouse = Stage.ScreenToStage(Input.mousePosition);
            var hovered = GetBtnAt(mouse);
            if (hovered == null) return;

            AudioManager.I.PlayClick();
            if (hovered == btnJugar)
            {
                GameController.FreeChildren(transform.parent);
                // With days already played, go straight to choosing the day
                var dm = DayManager.I;
                if (dm.unlockedDays > 1 || dm.bestScores.Count > 0) GameController.I.LoadDaySelect();
                else GameController.I.LoadLevel<Intro>();
            }
            else if (hovered == btnCreditos)
            {
                activeCredits = Credits.Create(Root);
            }
            else if (hovered == btnOpciones)
            {
                activeOptions = OptionsModal.Create(Root);
            }
        }

        PolygonButton GetBtnAt(Vector2 mouse)
        {
            foreach (var btn in new[] { btnJugar, btnOpciones, btnCreditos })
                if (btn.Contains(mouse)) return btn;
            return null;
        }

        void SetButtonLabels()
        {
            var data = DataLoader.ReadDict("menu_labels");
            string lang = GlobalManager.I.gameLanguage;
            if (!data.ContainsKey(lang))
            {
                Debug.LogError("Idioma no encontrado en JSON: " + lang);
                return;
            }
            var labels = data.Dict(lang);
            btnJugar.label.text = labels.Str("jugar");
            btnOpciones.label.text = labels.Str("opciones");
            btnCreditos.label.text = labels.Str("creditos");
        }

        void OnLanguageChanged(string lang) => SetButtonLabels();

        static void OnSalirPressed() => Application.Quit();

        void OnDestroy()
        {
            if (GlobalManager.I != null) GlobalManager.I.LanguageChanged -= OnLanguageChanged;
        }
    }
}
