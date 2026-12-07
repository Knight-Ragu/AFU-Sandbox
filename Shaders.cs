using System;
using UnityEngine;

namespace AfuSandbox;

internal static class Shaders
{
    internal static Shader[] shaders = new Shader[Enum.GetValues<Names>().Length];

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
        Sandbox .Log.Msg($"Caching shaders...");

        foreach(var shader in Resources.FindObjectsOfTypeAll<Shader>())
        {
            Sandbox .Log.Msg($"{shader.name}");

            for (int i = 0; i < shaderNames.Length; i++)
            {
                var name = shaderNames[i];

                if (name == shader.name && shaders[i] == null)
                {
                    shaders[i] = shader;
                    
                    UnityEngine.Object.DontDestroyOnLoad(shaders[i]);
                    shaders[i].hideFlags = HideFlags.HideAndDontSave;
                    shaders[i].hideFlags = HideFlags.DontUnloadUnusedAsset;
                }
            }
        }
    }

    public static Shader Get(Names shaderName)
        => shaders[(int)shaderName];
}
