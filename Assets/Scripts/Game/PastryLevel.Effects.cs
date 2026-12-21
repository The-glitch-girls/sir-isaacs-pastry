using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SirIsaac.Core;
using SirIsaac.UI;

namespace SirIsaac.Game
{
    /// <summary>Collect, wrong ingredient, lost life and celebration effects.</summary>
    public partial class PastryLevel
    {
        static readonly Color[] CelebrationColors =
        {
            new Color(1f, 0.85f, 0.2f), new Color(1f, 0.5f, 0.2f), new Color(0.2f, 0.8f, 0.4f), new Color(0.4f, 0.7f, 1f),
        };

        ComponentPool<Image> particlePool;

        Image Particle(Color color, Vector2 pos, Vector2 size)
        {
            if (particlePool == null)
            {
                var storage = UIFactory.Rect(Root, "ParticlePool");
                storage.gameObject.SetActive(false);
                particlePool = new ComponentPool<Image>(storage, parent => UIFactory.Solid(parent, "Particle", Color.white, 0f, 0f, 8f, 8f, false), 24);
            }
            var p = particlePool.Get(Root);
            p.color = color;
            p.rectTransform.SetRect(pos.x, pos.y, size.x, size.y);
            p.rectTransform.SetAsLastSibling();
            return p;
        }

        void ReleaseParticle(Image p)
        {
            if (p != null && particlePool != null) particlePool.Release(p);
        }

        static Vector2 RandomDir(float angle) => new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

        void CreateCollectEffect(Vector2 pos)
        {
            var flash = Particle(new Color(1f, 1f, 1f, 0.6f), pos - new Vector2(40f, 40f), new Vector2(80f, 80f));
            var ft = Runner.Tween(flash);
            ft.GraphicAlpha(flash, 0f, 0.15f);
            ft.TweenCallback(() => ReleaseParticle(flash));

            for (int i = 0; i < 5; i++)
            {
                var particle = Particle(new Color(1f, 0.9f, 0.3f), pos - new Vector2(4f, 4f), new Vector2(8f, 8f));
                var target = pos + RandomDir(Random.value * Mathf.PI * 2f) * Random.Range(30f, 60f);
                var t = Runner.Tween(particle).SetParallel(true);
                t.Pos(particle.rectTransform, target, 0.3f).SetTrans(Trans.Quad).SetEase(Ease.Out);
                t.GraphicAlpha(particle, 0f, 0.3f);
                t.SetParallel(false);
                t.TweenCallback(() => ReleaseParticle(particle));
            }
        }

        void CreateWrongIngredientEffect(Vector2 pos)
        {
            var flash = Particle(new Color(1f, 0.2f, 0.2f, 0.7f), pos - new Vector2(50f, 50f), new Vector2(100f, 100f));
            var ft = Runner.Tween(flash);
            ft.GraphicAlpha(flash, 0f, 0.2f);
            ft.TweenCallback(() => ReleaseParticle(flash));

            for (int i = 0; i < 6; i++)
            {
                var particle = Particle(new Color(1f, 0.3f, 0.2f), pos - new Vector2(5f, 5f), new Vector2(10f, 10f));
                var target = pos + RandomDir(Random.value * Mathf.PI * 2f) * Random.Range(40f, 70f);
                var t = Runner.Tween(particle).SetParallel(true);
                t.Pos(particle.rectTransform, target, 0.4f).SetTrans(Trans.Quad).SetEase(Ease.Out);
                t.GraphicAlpha(particle, 0f, 0.4f);
                t.SetParallel(false);
                t.TweenCallback(() => ReleaseParticle(particle));
            }

            // Big X
            var x = UIFactory.Label(Root, "X", "✗", UITheme.DefaultFont, 48, new Color(1f, 0.2f, 0.2f), pos.x - 24f, pos.y - 30f, 60f, 60f, TextAnchor.UpperLeft, false);
            var xt = Runner.Tween(x);
            xt.PosY(x.rectTransform, pos.y - 70f, 0.5f).SetTrans(Trans.Back).SetEase(Ease.Out);
            xt.Parallel().GraphicAlpha(x, 0f, 0.5f).SetDelay(0.2f);
            xt.Free(x);
        }

        /// <summary>Floating "-1" while the angry customer leaves.</summary>
        void ShowLifeLostAnimation(Vector2 pos)
        {
            var text = UIFactory.Label(Root, "LifeLost", "-1", UITheme.DefaultFont, 48, new Color(1f, 0.2f, 0.2f),
                pos.x - 24f, pos.y - 60f, 70f, 60f, TextAnchor.UpperLeft, false);
            UIFactory.AddShadow(text, new Color(0f, 0f, 0f, 0.8f), new Vector2(3f, 3f));
            var t = Runner.Tween(text).SetParallel(true);
            t.PosY(text.rectTransform, pos.y - 160f, 1.2f).SetTrans(Trans.Quad).SetEase(Ease.Out);
            t.GraphicAlpha(text, 0f, 1.2f).SetDelay(0.5f);
            t.Scale(text.rectTransform, new Vector2(1.3f, 1.3f), 0.2f).SetTrans(Trans.Back).SetEase(Ease.Out);
            t.SetParallel(false);
            t.Free(text);
        }

        /// <summary>Stars and confetti (Club Penguin style).</summary>
        void CreateCelebrationEffect(Vector2 pos)
        {
            if (AccessibilitySettings.ReducedMotion) return;
            for (int i = 0; i < 8; i++)
            {
                var star = UIFactory.Label(Root, "Star", "*", UITheme.DefaultFont, Random.Range(24, 41), CelebrationColors[i % CelebrationColors.Length],
                    pos.x, pos.y, 40f, 50f, TextAnchor.UpperLeft, false);
                float angle = Mathf.PI * 2f / 8f * i + Random.Range(-0.2f, 0.2f);
                var target = pos + RandomDir(angle) * Random.Range(80f, 150f);
                var t = Runner.Tween(star).SetParallel(true);
                t.Pos(star.rectTransform, target, 0.6f).SetTrans(Trans.Quad).SetEase(Ease.Out);
                t.Rotation(star.rectTransform, Random.Range(-Mathf.PI, Mathf.PI), 0.6f);
                t.GraphicAlpha(star, 0f, 0.6f).SetDelay(0.3f);
                t.SetParallel(false);
                t.Free(star);
            }

            for (int i = 0; i < 12; i++)
            {
                var circle = Particle(CelebrationColors[i % CelebrationColors.Length], pos, new Vector2(Random.Range(6f, 14f), Random.Range(6f, 14f)));
                var target = pos + RandomDir(Random.value * Mathf.PI * 2f) * Random.Range(60f, 120f) + new Vector2(0f, Random.Range(-100f, -50f));
                var t = Runner.Tween(circle).SetParallel(true);
                t.Pos(circle.rectTransform, target, 0.8f).SetTrans(Trans.Quad).SetEase(Ease.Out);
                t.GraphicAlpha(circle, 0f, 0.8f).SetDelay(0.2f);
                t.SetParallel(false);
                t.TweenCallback(() => ReleaseParticle(circle));
            }
        }
    }
}
