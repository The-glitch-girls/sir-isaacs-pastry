using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SirIsaac.UI
{
    /// <summary>
    /// Capa de dibujo (CanvasLayer de Godot): un Canvas con su orden y un
    /// escenario fijo de 1152x648 escalado para caber en la pantalla, con
    /// bandas negras si cambia la proporción (stretch "canvas_items" + keep).
    /// </summary>
    public class Stage : MonoBehaviour
    {
        public const float Width = 1152f;
        public const float Height = 648f;
        public static Vector2 Size => new Vector2(Width, Height);

        static Stage reference;

        public Canvas Canvas { get; private set; }
        public RectTransform Root { get; private set; }
        int lastScreenW = -1;
        int lastScreenH = -1;

        public int Layer
        {
            get => Canvas.sortingOrder;
            set => Canvas.sortingOrder = value;
        }

        public static Stage Create(string name, int sortingOrder, Transform parent = null)
        {
            var go = new GameObject(name, typeof(RectTransform));
            if (parent != null) go.transform.SetParent(parent, false);
            var canvas = go.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortingOrder;
            canvas.pixelPerfect = false;
            go.AddComponent<GraphicRaycaster>();

            var rootGo = new GameObject("Stage", typeof(RectTransform));
            rootGo.transform.SetParent(go.transform, false);
            var root = (RectTransform)rootGo.transform;
            root.anchorMin = root.anchorMax = new Vector2(0.5f, 0.5f);
            root.pivot = new Vector2(0.5f, 0.5f);
            root.sizeDelta = Size;
            root.anchoredPosition = Vector2.zero;

            var stage = go.AddComponent<Stage>();
            stage.Canvas = canvas;
            stage.Root = root;
            stage.Fit();
            if (reference == null) reference = stage;
            return stage;
        }

        public static float ScaleFactor => Mathf.Min(Screen.width / Width, Screen.height / Height);

        void LateUpdate() => Fit();

        void Fit()
        {
            if (Root == null) return;
            int w = Screen.width;
            int h = Screen.height;
            if (w == lastScreenW && h == lastScreenH) return;
            lastScreenW = w;
            lastScreenH = h;
            float s = Mathf.Min(w / Width, h / Height);
            if (!Mathf.Approximately(Root.localScale.x, s)) Root.localScale = new Vector3(s, s, 1f);
        }

        /// <summary>Convierte un punto de pantalla a coordenadas Godot del escenario.</summary>
        public static Vector2 ScreenToStage(Vector2 screen)
        {
            float s = ScaleFactor;
            var offset = new Vector2((Screen.width - Width * s) * 0.5f, (Screen.height - Height * s) * 0.5f);
            var p = (screen - offset) / s;
            return new Vector2(p.x, Height - p.y);
        }

        public static Vector2 StageToScreen(Vector2 stage)
        {
            float s = ScaleFactor;
            var offset = new Vector2((Screen.width - Width * s) * 0.5f, (Screen.height - Height * s) * 0.5f);
            return new Vector2(stage.x * s, (Height - stage.y) * s) + offset;
        }

        /// <summary>Punto en espacio mundo de un Canvas overlay (= píxeles de pantalla).</summary>
        public static Vector2 WorldToStage(Vector3 world) => ScreenToStage(world);

        public static Vector2 MousePosition => ScreenToStage(Input.mousePosition);

        public static void EnsureEventSystem()
        {
            if (EventSystem.current != null) return;
            var go = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
            DontDestroyOnLoad(go);
        }
    }
}
