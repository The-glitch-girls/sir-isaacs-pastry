using UnityEngine;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Boots the game the way Godot's autoloads did: the managers are created
    /// once, before the first scene, and live for the whole session. Then the
    /// splash screen (the Godot main scene) starts.
    /// </summary>
    public class GameRoot : MonoBehaviour
    {
        /// <summary>Godot's default clear color behind the stage.</summary>
        public static readonly Color ClearColor = new Color(0.3f, 0.3f, 0.3f);

        public static GameRoot I { get; private set; }

        /// <summary>Set by tests to build the managers without starting the splash.</summary>
        public static bool SkipSplash;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (I != null) return;
            var go = new GameObject("GameRoot");
            DontDestroyOnLoad(go);
            I = go.AddComponent<GameRoot>();
            I.Build();
        }

        void Build()
        {
            Application.targetFrameRate = 60;
            CreateCamera();
            Stage.EnsureEventSystem();
            _ = Runner.Instance;

            // Autoload order of project.godot
            GlobalManager.Create(transform);
            AudioManager.Create(transform);
            // UILayer parents itself next to GameController and subscribes to it,
            // so GameController has to exist first.
            GameController.Create(transform);
            UILayer.Ensure();
            DayManager.Create(transform);

            if (!SkipSplash) SplashScreen.Create();
        }

        void CreateCamera()
        {
            var mainCam = Camera.main;
            if (mainCam != null)
            {
                mainCam.backgroundColor = ClearColor;
                mainCam.clearFlags = CameraClearFlags.SolidColor;
                return;
            }
            var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)).GetComponent<Camera>();
            cam.tag = "MainCamera";
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = ClearColor;
            cam.cullingMask = 0;
            DontDestroyOnLoad(cam.gameObject);
        }
    }
}
