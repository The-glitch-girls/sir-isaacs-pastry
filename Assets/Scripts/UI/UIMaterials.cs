using UnityEngine;

namespace SirIsaac.UI
{
    /// <summary>Materiales de los shaders propios (ShaderMaterial de Godot).</summary>
    public static class UIMaterials
    {
        static Material grayscale;

        public static Material HueShift(float shift)
        {
            var shader = Resources.Load<Shader>("Shaders/HueShift");
            if (shader == null) return null;
            var mat = new Material(shader);
            mat.SetFloat("_Shift", shift);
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
