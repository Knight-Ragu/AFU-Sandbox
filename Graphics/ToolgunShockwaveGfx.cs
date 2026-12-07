using System.Linq;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace AfuSandbox;

public class ToolgunShockwaveGfx : MonoBehaviour
{
    MeshFilter mF;
    Camera camera;


    const int VERTICES_PER_SEGMENT = 2;
    const int INDICES_PER_SEGMENT = 6;

    const int SEGMENTS = 18;

    const float THICKNESS = 0.10f;


    public Vector3 Position;
    public Vector3 Normal;
    public float Scale;

    private float sizeAccumulator = 0f;

    public static ToolgunShockwaveGfx Create(Vector3 position, Vector3 normal, float scale)
    {
        GameObject toolgunShockwave = new($"{position} Toolgun Shockwave");

        toolgunShockwave.AddComponent<MeshFilter>();
        toolgunShockwave.AddComponent<MeshRenderer>();
        var tWG = toolgunShockwave.AddComponent<ToolgunShockwaveGfx>();

        tWG.Position = position;
        tWG.Normal = normal;
        tWG.Scale = scale;
        tWG.QueueCreateMesh();

        return tWG;
    }

    int createLater;
    public void QueueCreateMesh()
        => createLater = 1;

    private void CreateMesh()
    {
        mF = this.GetComponent<MeshFilter>();

        mF.sharedMesh = new Mesh
        {
            vertices = new Il2CppStructArray<Vector3>(SEGMENTS * VERTICES_PER_SEGMENT),
            colors = new Il2CppStructArray<Color>(SEGMENTS * VERTICES_PER_SEGMENT)
        };

        Vector2[] uvs = new Vector2[SEGMENTS * VERTICES_PER_SEGMENT];

        for (int i = 0; i < SEGMENTS; i++)
        {
            int offset = i * VERTICES_PER_SEGMENT;

            uvs[offset + 0] = new Vector2(i % 2 * 1.0f, 1.0f);
            uvs[offset + 1] = new Vector2(i % 2 * 1.0f, 0.0f);
        }

        mF.sharedMesh.SetUVs(0, uvs);


        Il2CppSystem.Collections.Generic.List<int> triangles = new();

        for (int i = 0; i < SEGMENTS; i++)
        {
            int offset = i * VERTICES_PER_SEGMENT;

            triangles.Add(offset + 1);
            triangles.Add((offset + 2) % (SEGMENTS * VERTICES_PER_SEGMENT));
            triangles.Add(offset + 0);

            triangles.Add((offset + 2) % (SEGMENTS * VERTICES_PER_SEGMENT));
            triangles.Add(offset + 1);
            triangles.Add((offset + 3) % (SEGMENTS * VERTICES_PER_SEGMENT));
        }

        mF.sharedMesh.SetTriangles(triangles, 0, true);


        Color[] vertColors = new Color[mF.sharedMesh.vertices.Length];

        for (int i = 0; i < vertColors.Length; i++)
        {
            vertColors[i] = Color.white;
        }

        mF.sharedMesh.SetColors(vertColors);


        this.Draw();
    }

    public void Start()
    {
        var mR = this.GetComponent<MeshRenderer>();

        mR.castShadows = false;
        mR.receiveShadows = false;
        mR.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;

        var tex = Textures.Get(Textures.Names.SpawnGunWave);
        
        mR.sharedMaterial = new Material(Shaders.Get(Shaders.Names.Unlit_EmitOnAlpha));
        mR.sharedMaterial.mainTexture = tex;

        this.mF = this.GetComponent<MeshFilter>();
        this.camera = GameObject.FindFirstObjectByType<Camera>();   

        CreateMesh(); 
    }

    public void LateUpdate()
    {
        if (createLater != 256)
        {
            //CreateMesh();
            createLater = 256;
        }
        
        this.transform.position = camera.transform.position + camera.transform.forward * 4.0f;

        this.Draw();

        this.sizeAccumulator += Time.deltaTime * 3.33f;

        if (this.sizeAccumulator > 1.2f)
            GameObject.Destroy(this.gameObject);
    }

    void Draw()
    {
        if (mF.sharedMesh.vertices.Length == 0) return;

        Vector3[] verts = new Vector3[SEGMENTS * VERTICES_PER_SEGMENT + 2];

        Vector3 cameraPos = camera.transform.position;
        Vector3 viewOffset = this.Position - this.transform.position;
        
        Vector3 right = Vector3.Cross(this.Normal, Vector3.up).normalized;
        if (right.magnitude < 0.9f) right = Vector3.Cross(this.Normal, Vector3.right).normalized;
        Vector3 up = Vector3.Cross(this.Normal, right).normalized;

        float increaseSizeWithDistance = Vector3.Distance(this.Position, cameraPos) * 0.006f + 1.0f;
        float fadeThicknessOverTime = (1.0f - this.sizeAccumulator) * increaseSizeWithDistance * increaseSizeWithDistance;

        for (int i = 0; i < SEGMENTS; i++)
        {
            int offset = i * VERTICES_PER_SEGMENT;
            float f = (float)i / SEGMENTS * (Mathf.PI * 2.0f);

            Vector3 point = (Mathf.Sin(f) * right + Mathf.Cos(f) * up) * this.sizeAccumulator;
            Vector3 pointNorm = point.normalized;

            verts[offset + 0] = viewOffset + point * this.Scale * increaseSizeWithDistance + pointNorm * THICKNESS * fadeThicknessOverTime;
            verts[offset + 1] = viewOffset + point * this.Scale * increaseSizeWithDistance + pointNorm * -THICKNESS * fadeThicknessOverTime;
        }

        mF.sharedMesh.SetVertices(verts);
    }
}