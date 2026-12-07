using System.Collections.Generic;
using System.IO;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using System.Linq;
using Harmony;
using Hjg.Pngcs;
using Hjg.Pngcs.Chunks;
using HarmonyLib;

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

    public static Texture2D Get(Names textureName)
        => textures[textureName];

    internal static void LoadTextures()
    {
        Sandbox .Log.Msg($"Loading Textures...");

        for (int i = 0; i < files.Length; i++)
        {
            string fileName = files[i];

            (int width, int height, var colors) = LoadImageAsColors(fileName);

            Texture2D loadedTex = new Texture2D(width, height, TextureFormat.RGBA32, mipChain: false, linear: false);
            
            loadedTex.name = fileName;
            loadedTex.wrapMode = TextureWrapMode.Mirror;
            loadedTex.filterMode = FilterMode.Point;
            loadedTex.SetPixels(colors);
            loadedTex.Apply();

            Object.DontDestroyOnLoad(loadedTex);
            loadedTex.hideFlags = HideFlags.HideAndDontSave;
            loadedTex.hideFlags = HideFlags.DontUnloadUnusedAsset;

            Names enumName = (Names)i;

            Sandbox .Log.Msg($"{fileName}, {enumName}, {loadedTex.width}x{loadedTex.height}");
            textures.Add(enumName, loadedTex);
        }
    }

    internal static (int, int, Il2CppStructArray<Color>) LoadImageAsColors(string fileName)
    {
        PngReader reader = FileHelper.CreatePngReader($"{TexturesDir}\\{fileName}.png");

        int[][] rows = reader.ReadRowsInt().Scanlines;

        List<Color> colors = [];

        if (reader.ImgInfo.Channels != 4) {
            return (1, 1, new Il2CppStructArray<Color>([.. colors]));
        }

        for (int y = 0; y < reader.ImgInfo.Rows; y++)
        {
            int[] row = rows[y];

            for (int i = 0; i < reader.ImgInfo.BytesPerRow / 4; i++)
            {
                int x = i * 4;
                colors.Add(
                    new Color(
                        row[x] / 255f,
                        row[x + 1] / 255f,
                        row[x + 2] / 255f,
                        row[x + 3] / 255f
                    )
                );
            }        
        }

        return (reader.ImgInfo.BytesPerRow / 4, reader.ImgInfo.Rows, new Il2CppStructArray<Color>([.. colors]));
    }
}
