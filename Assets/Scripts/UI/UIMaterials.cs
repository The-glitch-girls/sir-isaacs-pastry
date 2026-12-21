using System.Collections.Generic;
using UnityEngine;

namespace SirIsaac.UI
{
    /// <summary>Materiales de los shaders propios (ShaderMaterial de Godot).</summary>
    public static class UIMaterials
    {
        static Material grayscale;
        static Shader hueShiftShader;
        static readonly Dictionary<int, Material> hueShiftCache = new Dictionary<int, Material>(8);

        public static Material HueShift(float shift)
        {
            int key = Mathf.RoundToInt(shift * 1000f);
            if (hueShiftCache.TryGetValue(key, out var cached) && cached != null) return cached;
            if (hueShiftShader == null) hueShiftShader = Resources.Load<Shader>("Shaders/HueShift");
            if (hueShiftShader == null) return null;
            var mat = new Material(hueShiftShader);
            mat.SetFloat("_Shift", shift);
            hueShiftCache[key] = mat;
            return mat;
        }

        public static Material Grayscale
        {
            get
            {
                if (grayscale == null)
                {
                    var shader = Resources.Load<Shader>("Shaders/Grayscale");
                    if (shader != null) grayscale = new Material(shader);
                }
                return grayscale;
            }
        }
    }
}
