using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace AfuSandbox;

internal static class Textures
{
    internal static string TexturesDir => Sandbox.Assets + "\\textures";

    internal static Dictionary<Names, Texture2D> textures = [];

    internal static string[] files = [
        ("spawngun_arc"),
        ("spawngun_ray"),
        ("arc1"),
        ("arc2"),
        ("spawngun_wave"),
    ];

    public enum Names {
        SpawnGunArc = 0,
        SpawnGunRay = 1,
        Arc1 = 2,
        Arc2 = 3,
        SpawnGunWave = 4,
    }

    internal static void LoadTextures()
    {
        Sandbox .Log.Msg($"Loading Textures...");

        for (int i = 0; i < files.Length; i++)
        {
            string fileName = files[i];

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

            Names enumName = (Names)i;

            Sandbox .Log.Msg($"{fileName}, {enumName}, {realTex.width}x{realTex.height}");
            textures.Add(enumName, realTex);
        }
    }

    public static Texture2D Get(Names textureName)
        => textures[textureName];
}
