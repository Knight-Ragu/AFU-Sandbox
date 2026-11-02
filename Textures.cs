using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AfuSandbox;

internal static class Textures
{
    internal static string TexturesDir => Sandbox.Assets + "\\textures";

    internal static Dictionary<string, Texture2D> textures = [];

    internal static string[] files = [
        ("toolgun_arc"),
        ("tool_ray"),
        ("tool_ray_emission"),
        ("arc1"),
        ("arc2"),
        ("arc3"),
        ("arc4"),
    ];

    internal static void LoadTextures()
    {
        Sandbox .Log.Msg($"Loading Textures...");

        foreach (var fileName in files)
        {
            byte[] data = File.ReadAllBytes($"{TexturesDir}\\{fileName}.png");
            Texture2D loadedTex = new Texture2D(1, 1, TextureFormat.RGBA32, mipChain: false, linear: false);

            ImageConversion.LoadImage(loadedTex, data);

            Texture2D realTex = new Texture2D(loadedTex.width, loadedTex.height, TextureFormat.RGBA32, mipChain: false, linear: false);
            
            realTex.name = fileName;
            realTex.wrapMode = TextureWrapMode.Mirror;
            realTex.filterMode = FilterMode.Point;
            realTex.SetPixels(loadedTex.GetPixels());
            realTex.Apply();

            Object.Destroy(loadedTex);

            Object.DontDestroyOnLoad(realTex);
            realTex.hideFlags = HideFlags.HideAndDontSave;
            realTex.hideFlags = HideFlags.DontUnloadUnusedAsset;

            Sandbox .Log.Msg($"{fileName}, {realTex.width}x{realTex.height}");
            textures.Add(fileName, realTex);
        }
    }

    public static Texture2D Get(string textureName)
        => textures[textureName];
}
