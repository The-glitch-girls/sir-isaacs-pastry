using UnityEngine;

namespace SirIsaac.Core
{
    /// <summary>Transiciones de Tween de Godot que usa el juego.</summary>
    public enum Trans { Linear, Sine, Quad, Back }

    /// <summary>Tipos de ease de Godot (EASE_IN, EASE_OUT, EASE_IN_OUT).</summary>
    public enum Ease { In, Out, InOut }

    public static class Easing
    {
        const float BackC1 = 1.70158f;
        const float BackC2 = BackC1 * 1.525f;

        /// <summary>Aplica la curva a t en [0, 1]. Godot usa EASE_IN_OUT por defecto.</summary>
        public static float Apply(Trans trans, Ease ease, float t)
        {
            t = Mathf.Clamp01(t);
            if (trans == Trans.Linear) return t;
            switch (ease)
            {
                case Ease.In: return In(trans, t);
                case Ease.Out: return 1f - In(trans, 1f - t);
                default:
                    return t < 0.5f
                        ? In(trans, t * 2f) * 0.5f
                        : 1f - In(trans, (1f - t) * 2f) * 0.5f;
            }
        }

        static float In(Trans trans, float t)
        {
            switch (trans)
            {
                case Trans.Sine: return 1f - Mathf.Cos(t * Mathf.PI * 0.5f);
                case Trans.Quad: return t * t;
                case Trans.Back: return (BackC1 + 1f) * t * t * t - BackC1 * t * t;
                default: return t;
            }
        }

        // Godot usa una constante distinta para Back en InOut; la variante
        // estándar se deja disponible por si se quiere ajustar la curva.
        public static float BackInOut(float t)
        {
            if (t < 0.5f)
            {
                float u = 2f * t;
                return (u * u * ((BackC2 + 1f) * u - BackC2)) * 0.5f;
            }
            float v = 2f * t - 2f;
            return (v * v * ((BackC2 + 1f) * v + BackC2) + 2f) * 0.5f;
        }
    }
}
