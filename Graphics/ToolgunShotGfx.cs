using System;
using System.IO;
using System.Linq;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace AfuSandbox;

public class ToolgunShotGfx : MonoBehaviour
{
    MeshFilter mF;
    Camera camera;


    const int VERTICES_PER_POINT = 2;
    const int INDICES_PER_SEGMENT = 6;

    const int SEGMENTS_PER_LINE = 32;
    const int LINES = 1;

    const float LINE_THICKNESS = 0.017f;


    static Color PrimaryColor = new(72f / 255f, 189f / 255f, 162f / 255f);
    static Color SecondaryColor = new(80f / 255f, 69f / 255f, 108f / 255f);
    static Color TertiaryColor = new(1f, 219f / 255f, 112f / 255f);


    public Vector3 Position;
    public Vector3 Forward;

    private float timeCreated = 0f;
    private float startAccumulator = 0f;
    private float wavyAccumulator = -0.2f;

    private Vector3 endOffset;
    private Vector3 endOffsetNorm;
    private float endOffsetMag;
    public void SetEnd(Vector3 end)
    {
        this.endOffset = end - this.transform.position;
        this.endOffsetNorm = endOffset.normalized;
        this.endOffsetMag = endOffset.magnitude;
        // Sandbox .Log.Msg($"endOffset: {endOffset}, endOffsetNorm: {endOffsetNorm}, endOffsetMag: {endOffsetMag}");
    }

    public static ToolgunShotGfx Create(Vector3 start, Vector3 end)
    {
        GameObject radialMenu = new GameObject($"{start} RadialMenu");

        radialMenu.AddComponent<MeshFilter>();
        radialMenu.AddComponent<MeshRenderer>();
        var tSG = radialMenu.AddComponent<ToolgunShotGfx>();

        radialMenu.transform.position = start;
        tSG.SetEnd(end);

        return tSG;
    }

    int createLater;
    public void QueueCreate()
        => createLater = 1;

    private void Create()
    {
        camera = GameObject.FindFirstObjectByType<Camera>();

        var mR = this.GetComponent<MeshRenderer>();
        mR.castShadows = false;
        mR.receiveShadows = false;
        mR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        var tex = Textures.Get("toolgun_arc");
        
        mR.sharedMaterial = new Material(Resources.FindObjectsOfTypeAll<Shader>().First(s => s.name == "Unlit/EmitOnAlpha"));
        mR.sharedMaterial.mainTexture = tex;

        mF = this.GetComponent<MeshFilter>();

        mF.sharedMesh = new Mesh();

        mF.sharedMesh.vertices = new Il2CppStructArray<Vector3>((SEGMENTS_PER_LINE + 1) * 2 * LINES);
        mF.sharedMesh.colors = new Il2CppStructArray<Color>((SEGMENTS_PER_LINE + 1) * 2 * LINES);


        Vector2[] uvs = new Vector2[(SEGMENTS_PER_LINE + 1) * 2 * LINES];

        for (int i = 0; i < SEGMENTS_PER_LINE + 1; i++)
        {
            int offset = i * 2;

            uvs[offset + 0] = new Vector2(i % 2 * 1.0f, 1.0f);
            uvs[offset + 1] = new Vector2(i % 2 * 1.0f, 0.0f);
        }

        mF.sharedMesh.SetUVs(0, uvs);


        mF.sharedMesh.triangles = new Il2CppStructArray<int>(SEGMENTS_PER_LINE * INDICES_PER_SEGMENT * LINES);

        Il2CppSystem.Collections.Generic.List<int> triangles = new();

        for (int i = 0; i < SEGMENTS_PER_LINE * LINES; i++)
        {
            int offset = i * 2;

            triangles.Add(offset + 1);
            triangles.Add(offset + 0);
            triangles.Add(offset + 2);

            triangles.Add(offset + 2);
            triangles.Add(offset + 3);
            triangles.Add(offset + 1);
        }

        mF.sharedMesh.SetTriangles(triangles, 0, true);

        
        this.timeCreated = Time.time;

        this.Draw();
    }

    public void Start()
    {
        var mR = this.GetComponent<MeshRenderer>();
        mR.sharedMaterial = Material.GetDefaultParticleMaterial(); // Shader.Find("Unlit")
        mR.sharedMaterial.mainTexture = Texture2D.whiteTexture;

        mF = this.GetComponent<MeshFilter>();

        mF.sharedMesh = new Mesh();

        this.Draw();
        mF.sharedMesh.RecalculateBounds();
    }

    public void LateUpdate()
    {
        if (createLater != 256)
        {
            Create();
            createLater = 256;
        }
        
        this.transform.position = camera.transform.position + camera.transform.forward * 4.0f;

        this.Draw();

        float accumAmnt = Time.deltaTime * (45f + -(endOffsetMag - 100f) * 0.35f) * 0.7f;
        this.startAccumulator += Mathf.Lerp(accumAmnt, accumAmnt / endOffsetMag, 0.7f);

        this.wavyAccumulator += Time.deltaTime * 5.0f;
    }

    void Draw()
    {
        if (mF.sharedMesh.vertices.Length == 0) return;

        Vector3[] verts = new Vector3[(SEGMENTS_PER_LINE + 1) * 4 * LINES];

        Vector3 cameraPos = camera.transform.position;
        Vector3 viewOffset = this.Position - this.transform.position;

        Vector3 forward = endOffsetNorm;
        // Vector3 up = cameraPos - this.Position;
        Vector3 right = Vector3.Cross(forward, Vector3.up).normalized;
        Vector3 up = Vector3.Cross(forward, right).normalized;

        float length = Mathf.Max(1.0f, 10f / endOffsetMag);

        float start = this.startAccumulator * 0.3f - (length * 0.4f);

        if (start > 1.0f)
            GameObject.Destroy(this.gameObject);

        for (int i = 0; i < SEGMENTS_PER_LINE + 1; i++)
        {
            int offset = i * 2;
            float f = (float)i / SEGMENTS_PER_LINE * length + start;
            float thickness = LINE_THICKNESS;

            f = Mathf.Clamp01(f);

            Vector3 point;

            if (i == SEGMENTS_PER_LINE) point = endOffset * f;
            else {
                float wavyness = Mathf.Clamp01(wavyAccumulator * wavyAccumulator * wavyAccumulator);

                float wave1 = Wave(f * 6f, wavyAccumulator + this.timeCreated * 100f) * 0.003f * wavyness * endOffsetMag;
                float wave2 = Wave(f * 6f, wavyAccumulator + this.timeCreated * -100f) * 0.003f * wavyness * endOffsetMag;

                point = endOffset * f + right * wave1 + up * wave2;
            }

            Vector3 r = Vector3.Cross(forward, cameraPos - (this.Position + point)).normalized;

            verts[offset + 0] = viewOffset + point + r * thickness;
            verts[offset + 1] = viewOffset + point + r * -thickness;
        }

        mF.sharedMesh.SetVertices(verts);


        Color[] vertColors = new Color[mF.sharedMesh.vertices.Length];

        for (int i = 0; i < vertColors.Length; i++)
        {
            vertColors[i] = Color.white;
        }

        mF.sharedMesh.SetColors(vertColors);
    }

    static float Wave(float f, float t)
        => Mathf.Sin(f + -t) + Mathf.Sin((f - 77f) * 3f + t) * 0.33f + Mathf.Sin((f + 31f) * 5.7f + -t) * 0.33f;
    
    static float PhysWave(float f)
        => Mathf.Sin(f) + Mathf.Sin(f * 3f) * 0.33f;
}