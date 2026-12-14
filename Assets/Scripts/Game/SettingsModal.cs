using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Accessibility settings (new in the Unity port): text size, reduced
    /// motion and colorblind-safe locked days. Opened from the options modal.
    /// </summary>
    public class SettingsModal : MonoBehaviour
    {
        System.Collections.Generic.Dictionary<string, object> labels;

        public static SettingsModal Create(Transform parent)
        {
            var rt = UIFactory.Rect(parent, "SettingsModal", 0f, 0f, Stage.Width, Stage.Height);
            var modal = rt.gameObject.AddComponent<SettingsModal>();
            modal.Build(rt);
            return modal;
        }

        string L(string key) => labels.Str(key, key);

        void Build(RectTransform root)
        {
            var menu = DataLoader.ReadDict("menu_labels");
            string lang = GlobalManager.I.gameLanguage;
            labels = (menu.ContainsKey(lang) ? menu.Dict(lang) : menu.Dict("es")).Dict("settings");

            var bg = UIFactory.Image(root, "Background", Assets.Background("level1"), 0f, 0f, 1152f, 648f);
            bg.raycastTarget = true;
            var paper = UIFactory.Image(root, "Paper", Assets.Ui("text_message"), -64f, -113f, 1292f, 932f);
            paper.color = new Color(1f, 1f, 1f, 0.894118f);

            var font = Assets.Macondo;
            UIFactory.Label(root, "Title", L("title"), font, 47, Color.black, 40f, 121f, 1069f, 63f, TextAnchor.UpperCenter);

            var close = UIFactory.TextureButton(root, "Close", Assets.Ui("close-btn"), null, 877f, 119f, 82f, 76f);
            UIFactory.OnClick(close, Close);

            // Text size
            UIFactory.Label(root, "TextSizeLabel", L("text_size"), font, 32, Color.black, 222f, 214f, 380f, 39f, TextAnchor.UpperLeft);
            var sizes = labels.StrList("sizes");
            var sizeButton = Widgets.OptionButton(root, "TextSize", 620f, 214f, 240f, 38f, font, 24);
            for (int i = 0; i < AccessibilitySettings.TextScales.Length; i++)
                sizeButton.AddItem(i < sizes.Count ? sizes[i] : (AccessibilitySettings.TextScales[i] * 100f) + "%");
            sizeButton.Select(ClosestScale(AccessibilitySettings.TextScale));
            sizeButton.ItemSelected += idx => AccessibilitySettings.TextScale = AccessibilitySettings.TextScales[idx];

            // Reduced motion
            UIFactory.Label(root, "ReducedMotionLabel", L("reduced_motion"), font, 32, Color.black, 222f, 300f, 380f, 39f, TextAnchor.UpperLeft);
            Widgets.Switch(root, "ReducedMotion", 620f, 300f, 240f, 38f, font, 24, AccessibilitySettings.ReducedMotion,
                L("on"), L("off"), v => AccessibilitySettings.ReducedMotion = v);

            // Colorblind-safe locked days
            UIFactory.Label(root, "ColorblindLabel", L("colorblind_locks"), font, 32, Color.black, 222f, 386f, 380f, 80f, TextAnchor.UpperLeft);
            Widgets.Switch(root, "ColorblindLocks", 620f, 386f, 240f, 38f, font, 24, AccessibilitySettings.ColorblindLocks,
                L("on"), L("off"), v => AccessibilitySettings.ColorblindLocks = v);

            var back = UIFactory.InteractButton(root, "Back", L("back"), 452f, 490f, 247f, 76f);
            UIFactory.OnClick(back, Close);

            // The option list goes last so it draws above the rows below it
            sizeButton.transform.SetAsLastSibling();
        }

        static int ClosestScale(float scale)
        {
            int best = 0;
            for (int i = 1; i < AccessibilitySettings.TextScales.Length; i++)
                if (Mathf.Abs(AccessibilitySettings.TextScales[i] - scale) < Mathf.Abs(AccessibilitySettings.TextScales[best] - scale)) best = i;
            return best;
        }

        void Close()
        {
            AudioManager.I.PlayClick();
            Destroy(gameObject);
        }
    }
}
