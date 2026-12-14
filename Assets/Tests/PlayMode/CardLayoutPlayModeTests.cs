using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using SirIsaac.Game;

namespace SirIsaac.Tests
{
    /// <summary>Labels on the day select and shop cards keep their full height (no squeezed, overlapping text).</summary>
    public class CardLayoutPlayModeTests
    {
        static IEnumerator Boot()
        {
            float waited = 0f;
            while (GameController.I == null && waited < 5f) { waited += Time.unscaledDeltaTime; yield return null; }
            Assert.IsNotNull(GameController.I);
        }

        static void AssertLabelsNotSqueezed(Transform root, string cardPrefix)
        {
            int cards = 0;
            foreach (var card in root.GetComponentsInChildren<RectTransform>(true))
            {
                if (!card.name.StartsWith(cardPrefix)) continue;
                var vbox = card.Find("VBox") ?? (card.Find("Paper") != null ? card.Find("Paper/VBox") : null);
                if (vbox == null) continue;
                cards++;
                foreach (var label in vbox.GetComponentsInChildren<Text>(true))
                {
                    if (label.transform.parent != vbox || label.text == "") continue;
                    Assert.GreaterOrEqual(label.rectTransform.rect.height, label.preferredHeight - 0.5f,
                        card.name + " label '" + label.text + "' is squeezed to " + label.rectTransform.rect.height +
                        " of " + label.preferredHeight);
                }
            }
            Assert.Greater(cards, 0, "no cards found for " + cardPrefix);
        }

        [UnityTest]
        public IEnumerator DaySelectCardLabelsKeepTheirHeight()
        {
            yield return Boot();
            GameController.I.LoadDaySelect();
            for (int i = 0; i < 10; i++) yield return null;
            Canvas.ForceUpdateCanvases();
            AssertLabelsNotSqueezed(Object.FindAnyObjectByType<DaySelect>().transform, "Card");
        }

        [UnityTest]
        public IEnumerator ShopCardLabelsKeepTheirHeight()
        {
            yield return Boot();
            GameController.I.LoadShop(0);
            for (int i = 0; i < 10; i++) yield return null;
            Canvas.ForceUpdateCanvases();
            AssertLabelsNotSqueezed(Object.FindAnyObjectByType<Shop>().transform, "Card_");
        }
    }
}
