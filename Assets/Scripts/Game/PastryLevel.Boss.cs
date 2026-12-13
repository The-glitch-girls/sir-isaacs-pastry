using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>The day's boss: same art, bigger, recolored and more patient, announced by a banner.</summary>
    public partial class PastryLevel
    {
        void DressBoss(Dictionary<string, object> data)
        {
            float s = data.Float("boss_scale", 1f);
            currentCustomer.Root.SetScale(new Vector2(s, s));
            var sprite = currentCustomer.sprite;
            // self_modulate: a tint that the patience faces (modulate) multiply
            currentCustomer.SelfModulate = UIFactory.Hex(data.Str("boss_tint", "#ffffff"));
            // Recolor: rotates the hue of the original art (purple cape → crimson)
            float hue = data.Float("boss_hue_shift", 0f);
            if (hue != 0f) sprite.material = UIMaterials.HueShift(hue);
            currentCustomer.patienceLimit *= data.Float("boss_patience_mult", 1f);
            ShowBossBanner(data.Dict("boss_name"));
        }

        void ShowBossBanner(Dictionary<string, object> names)
        {
            string text = names.Tr(Texts.Lang);
            if (text == "") return;
            var banner = UIFactory.Label(uiLayer, "BossBanner", text, Assets.Macondo, 56, UIFactory.Hex("#ffd75e"),
                0f, Stage.Height * 0.30f, Stage.Width, 90f, TextAnchor.UpperCenter);
            UIFactory.AddOutline(banner, UIFactory.Hex("#3b2414"), 14f);
            var rt = banner.rectTransform;
            rt.SetPivotKeepPos(new Vector2(Stage.Width / 2f, 45f));
            rt.SetScale(new Vector2(0.6f, 0.6f));
            Fx.SetAlpha(banner, 0f);
            AudioManager.I.PlayWin();
            var t = Runner.Tween(banner);
            t.Alpha(banner, 1f, 0.25f);
            t.Parallel().Scale(rt, Vector2.one, 0.45f).SetTrans(Trans.Back).SetEase(Ease.Out);
            t.Interval(1.8f);
            t.Alpha(banner, 0f, 0.4f);
            t.Free(banner);
        }
    }
}
