using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>
    /// Story intro (intro.tscn + intro.gd): Newton tells his story with a
    /// typing effect; the play button advances, and skipping fades to day select.
    /// </summary>
    public class Intro : GameScreen
    {
        static readonly Dictionary<string, string[]> Texts = new Dictionary<string, string[]>
        {
            { "es", new[] {
                "¡Bienvenido a mi cafeteria! Te preguntarás qué hace Isaac Newton con un mandil y preparando pasteles.",
                "Pues, descubrí mi pasión por la pastelería cuando me cayó una manzana en la cabeza mientras descansaba bajo un manzanero.",
                "Durante los siguientes minutos, llegaran mis mejores clientes para degustar de mis deliciosas preparaciones a base de mi fruta favorita, la manzana.",
                "¡Es hora de abrir!, aquí viene nuestro primer comensal ",
            } },
            { "en", new[] {
                "Welcome to my pastry! You might be wondering what Isaac Newton is doing wearing an apron and baking pastries.",
                "Well, I discovered my passion for baking when an apple fell on my head while I was resting under an apple tree.",
                "Over the next few minutes, my best customers will arrive to enjoy my delicious creations made with my favorite fruit: the apple.",
                "It's time to open! Here comes our first guest.",
            } },
            { "fr", new[] {
                "Bienvenue dans mon café!. Tu te demandes peut-être ce que fait Isaac Newton avec un tablier, en train de préparer des pâtisseries.",
                "Eh bien, j'ai découvert ma passion pour la pâtisserie quand une pomme m'est tombée sur la tête pendant que je me reposais sous un pommier.",
                "Dans les prochaines minutes, mes meilleurs clients arriveront pour savourer mes délicieuses créations à base de mon fruit préféré : la pomme.",
                "Il est temps d’ouvrir ! Voici notre premier invité.",
            } },
        };

        static readonly Dictionary<string, string> SkipLabels = new Dictionary<string, string>
        {
            { "es", "Omitir intro >" },
            { "en", "Skip intro >" },
            { "fr", "Passer l'intro >" },
        };

        const float TypingSpeed = 0.05f;

        string[] texts;
        Text textIntro;
        Button btnStart, btnOmitIntro;
        TimerHandle typingTimer;
        string fullText = "";
        int charIndex;
        int currentIndex;
        bool isTyping;
        Stage fadeLayer;

        protected override void Build()
        {
            var bg = UIFactory.ImageNative(Root, "IntroGame2", Assets.Background("level1"), 0f, 0f);
            bg.color = new Color(0.228044f, 0.161269f, 0.0978538f, 0.635294f);

            var newton = UIFactory.Sprite2D(Root, "IntroGame", Assets.Newton("newton_ready"), new Vector2(906f, 480f), 1f);
            newton.rectTransform.localScale = new Vector3(0.374196f, 0.370895f, 1f);

            var panel = UIFactory.Image(Root, "TextureRect", Assets.Ui("intro_text"), 29f, 351f, 1266f, 428f).rectTransform;
            panel.SetScale(new Vector2(0.575f, 0.575f));
            // Text area inside the paper, with padding on every side. The play
            // arrow sits at the bottom right, so the right padding is wider.
            // Local units: the panel is drawn at 0.575 of its 1266x428 size.
            textIntro = UIFactory.Label(panel, "text_intro", "", null, 80, Color.white, 90f, 52f, 990f, 320f, TextAnchor.UpperLeft);
            var style = UITheme.Tutorial;
            style.size = 80;
            style.Apply(textIntro);
            textIntro.horizontalOverflow = HorizontalWrapMode.Wrap;
            textIntro.verticalOverflow = VerticalWrapMode.Truncate;
            // Shrink the font until the longest page fits, so no page spills out
            // while it is typed (a best fit would resize on every letter).
            int fitted = 80;
            foreach (var pages in Texts.Values)
            foreach (var page in pages)
            {
                textIntro.text = page;
                for (int size = fitted; size >= 44; size -= 2)
                {
                    textIntro.fontSize = size;
                    if (textIntro.preferredHeight <= 320f) break;
                    fitted = size - 2;
                }
                fitted = Mathf.Min(fitted, textIntro.fontSize);
            }
            textIntro.fontSize = fitted;
            TextScaler.Refresh(textIntro);
            textIntro.text = "";

            btnStart = UIFactory.TextureButton(Root, "Comenzar_Game", Assets.Ui("playbtn"), null, 680f, 521f, 39f, 39f);
            ((RectTransform)btnStart.transform).SetScale(new Vector2(1.2f, 1.2f));
            UIFactory.OnClick(btnStart, OnBtnStartPressed);

            string lang = GlobalManager.I.gameLanguage;
            btnOmitIntro = UIFactory.FlatButton(Root, "OmitIntro", SkipLabels.TryGetValue(lang, out var skip) ? skip : SkipLabels[GlobalManager.DefaultLanguage],
                1000f, 20f, 140f, 35f, null, null, null, null, UITheme.DefaultFont, 16, new Color(0.875f, 0.875f, 0.875f));
            btnOmitIntro.GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
            UIFactory.OnClick(btnOmitIntro, OnOmitIntroPressed);

            texts = Texts.TryGetValue(lang, out var t) ? t : Texts[GlobalManager.DefaultLanguage];
            ShowText(texts[currentIndex]);
        }

        void ShowText(string newText)
        {
            fullText = newText;
            charIndex = 0;
            textIntro.text = "";
            isTyping = true;
            typingTimer?.Stop();
            typingTimer = Runner.Every(TypingSpeed, OnTypingTimeout, this);
        }

        void OnTypingTimeout()
        {
            if (charIndex < fullText.Length)
            {
                textIntro.text += fullText[charIndex];
                charIndex++;
            }
            else
            {
                typingTimer?.Stop();
                isTyping = false;
            }
        }

        void OnBtnStartPressed()
        {
            AudioManager.I.PlayClick();
            if (isTyping)
            {
                textIntro.text = fullText;
                typingTimer?.Stop();
                isTyping = false;
                return;
            }
            currentIndex++;
            if (currentIndex < texts.Length) ShowText(texts[currentIndex]);
            else FadeAndStart();
        }

        void OnOmitIntroPressed()
        {
            AudioManager.I.PlayClick();
            FadeAndStart();
        }

        void FadeAndStart()
        {
            btnStart.interactable = false;
            btnOmitIntro.interactable = false;
            // CanvasLayer 100 with a black ColorRect fading in
            fadeLayer = Stage.Create("IntroFade", 100);
            var fade = UIFactory.SolidFull(fadeLayer.Root, "Fade", Color.black, false);
            Fx.SetAlpha(fade, 0f);
            var tween = Runner.Tween(this);
            tween.Alpha(fade, 1f, 0.4f).SetTrans(Trans.Sine);
            tween.Finished += () => GameController.I.LoadDaySelect();
        }

        void OnDestroy()
        {
            if (fadeLayer != null) Destroy(fadeLayer.gameObject);
        }
    }
}
