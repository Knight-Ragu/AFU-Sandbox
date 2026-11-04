using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace AfuSandbox;

internal static class Shaders
{
    internal static Dictionary<Names, Shader> shaders = [];

    internal static string[] shaderNames = [
        ("Unlit/EmitOnAlpha"),
        ("Unlit/CustomCutout"),
        ("Unlit/BurnedSurface"),
    ];

    public enum Names {
        Unlit_EmitOnAlpha = 0,
        Unlit_CustomCutout = 1,
        Unlit_BurnedSurface = 2,
    }

    internal static void CacheShaders()
    {
        // Sandbox .Log.Msg($"{string.Join("\n\t", [.. Resources.FindObjectsOfTypeAll<Shader>().Select(s => s.name)])}");

        foreach(var shader in Resources.FindObjectsOfTypeAll<Shader>())
            for (int i = 0; i < shaderNames.Length; i++)
            {
                var name = shaderNames[i];
                Names enumName = (Names)i;

                if (name == shader.name && !shaders.ContainsKey(enumName))
                    shaders.Add(enumName, shader);
            }
    }

    public static Shader Get(Names textureName)
        => shaders[textureName];
}
