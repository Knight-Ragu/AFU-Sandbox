// using Il2CppInterop.Runtime.InteropTypes.Arrays;
// using UnityEngine;

// namespace AfuSandbox;

// public class ToolgunShotGfx : MonoBehaviour
// {
//     MeshFilter mF;
//     Camera camera;

//     const int VERTICES_PER_SECTION = 14;
//     const int INDICES_PER_SECTION = 16 * 3;

//     const int SEGMENT_VERTICES = 4 + 3;
//     const int SEGMENT_INDICES = 3 * 3;

//     const float VISUAL_PADDING = 0.016f;



//     const int VERTICES_PER_POINT = 2;
//     const int INDICES_PER_SEGMENT = 2 * 3;

//     const int SEGMENTS_PER_LINE = 8;
//     const int POINTS_PER_LINE = SEGMENTS_PER_LINE + 1;
//     const int LINES = 1;



//     static Color PrimaryColor = new(72f / 255f, 189f / 255f, 162f / 255f);
//     static Color SecondaryColor = new(80f / 255f, 69f / 255f, 108f / 255f);
//     static Color TertiaryColor = new(1f, 219f / 255f, 112f / 255f);


//     public Vector3 Position;
//     public Vector3 Forward;

//     private Section[] Sections;
//     private float timeCreated = 0f;

//     public int SelectedSection;
//     public int lastSelectedSection;
//     private Section _cursorAnimation;
//     public Vector2 CursorPosition;

//     private Vector3 endOffset;
//     private Vector3 endOffsetNorm;
//     private float endOffsetMag;
//     public void SetEnd(Vector3 end)
//     {
//         this.endOffset = end - this.transform.position;
//         this.endOffsetNorm = endOffset.normalized;
//         this.endOffsetMag = endOffset.magnitude;
//         Sandbox .Log.Msg($"endOffset: {endOffset}, endOffsetNorm: {endOffsetNorm}, endOffsetMag: {endOffsetMag}");
//     }

//     public static ToolgunShotGfx Create(Vector3 start, Vector3 end)
//     {
//         GameObject radialMenu = new GameObject($"{start} RadialMenu");

//         radialMenu.AddComponent<MeshFilter>();
//         radialMenu.AddComponent<MeshRenderer>();
//         var tSG = radialMenu.AddComponent<ToolgunShotGfx>();

//         radialMenu.transform.position = start;
//         tSG.SetEnd(end);

//         return tSG;
//     }

//     int createLater;
//     public void QueueCreateSections(int sections)
//         => createLater = sections;

//     private void CreateSections(int sections)
//     {
//         camera = GameObject.FindFirstObjectByType<Camera>();

//         var mR = this.GetComponent<MeshRenderer>();

//         mR.sharedMaterial = Material.GetDefaultParticleMaterial();
//         mR.sharedMaterial.mainTexture = Texture2D.whiteTexture;

//         mF = this.GetComponent<MeshFilter>();

//         mF.sharedMesh = new Mesh();

//         mF.sharedMesh.vertices = new Il2CppStructArray<Vector3>(LINES * POINTS_PER_LINE * VERTICES_PER_POINT);
//         mF.sharedMesh.colors = new Il2CppStructArray<Color>(LINES * POINTS_PER_LINE * VERTICES_PER_POINT);

//         mF.sharedMesh.triangles = new Il2CppStructArray<int>(LINES * SEGMENTS_PER_LINE * INDICES_PER_SEGMENT);

//         Il2CppSystem.Collections.Generic.List<int> triangles = new();
//         for (int l = 0; l < LINES; l++)
//         {
//             for (int i = 0; i < SEGMENTS_PER_LINE; i++)
//             {
//                 int segment = l * SEGMENTS_PER_LINE + i * INDICES_PER_SEGMENT;
                
//                 triangles.Add(segment + 0);
//                 triangles.Add(segment + 2);
//                 triangles.Add(segment + 1);

//                 triangles.Add(segment + 1);
//                 triangles.Add(segment + 2);
//                 triangles.Add(segment + 3);

//                 triangles.Add(segment + 0);
//                 triangles.Add(segment + 1);
//                 triangles.Add(segment + 2);

//                 triangles.Add(segment + 1);
//                 triangles.Add(segment + 3);
//                 triangles.Add(segment + 2);
//             }   
//         }

//         mF.sharedMesh.SetTriangles(triangles, 0, true);
        
//         this.timeCreated = Time.time;

//         this.Sections = new Section[sections];

//         mF.sharedMesh.vertices = new Il2CppStructArray<Vector3>(Sections.Length * VERTICES_PER_SECTION);
//         mF.sharedMesh.colors = new Il2CppStructArray<Color>(Sections.Length * VERTICES_PER_SECTION);

//         // Sandbox .Log.Msg($"len {mF.sharedMesh.vertices.Length}, {Sections.Length}");

//         mF.sharedMesh.triangles = new Il2CppStructArray<int>(Sections.Length * INDICES_PER_SECTION);

//         // triangles = new();
//         // for (int i = 0; i < Sections.Length; i++)
//         // {
//         //     Sections[i] = new Section().Init(120f, 0f, SecondaryColor, SecondaryColor);

//         //     int index = i * VERTICES_PER_SECTION;

//         //     // Front faces

//         //     triangles.Add(index + 6);
//         //     triangles.Add(index + 3);
//         //     triangles.Add(index + 5);

//         //     triangles.Add(index + 3);
//         //     triangles.Add(index + 2);
//         //     triangles.Add(index + 5);

//         //     triangles.Add(index + 1);
//         //     triangles.Add(index + 5);
//         //     triangles.Add(index + 2);

//         //     triangles.Add(index + 5);
//         //     triangles.Add(index + 1);
//         //     triangles.Add(index + 0);

//         //     triangles.Add(index + 4);
//         //     triangles.Add(index + 5);
//         //     triangles.Add(index + 0);

//         //     // Back faces
            
//         //     triangles.Add(index + 7 + 6);
//         //     triangles.Add(index + 7 + 5);
//         //     triangles.Add(index + 7 + 3);
//         // }

//         // mF.sharedMesh.SetTriangles(triangles, 0, true);

//         this.Draw();
//     }

//     public void Start()
//     {
//         var mR = this.GetComponent<MeshRenderer>();
//         mR.sharedMaterial = Material.GetDefaultParticleMaterial(); // Shader.Find("Unlit")
//         mR.sharedMaterial.mainTexture = Texture2D.whiteTexture;

//         mF = this.GetComponent<MeshFilter>();

//         mF.sharedMesh = new Mesh();

//         _cursorAnimation = _cursorAnimation.Init(0.0f, 0f, PrimaryColor, SecondaryColor);

//         this.Draw();
//         mF.sharedMesh.RecalculateBounds();
//     }

//     public void LateUpdate()
//     {
//         transform.position =
//             ToolgunShotGfx.Section.ExpDecay(transform.position, this.Position, 12f, Time.deltaTime);

//         if (createLater != 256)
//         {
//             CreateSections(createLater);
//             createLater = 256;
//         }

//         // for (int i = 0; i < this.Sections.Length; i++)
//         // {
//         //     if (Time.time - this.timeCreated < i * 0.036f) continue;

//         //     var section = Sections[i];

//         //     section.Position = 1f;
//         //     section.SizeMult = 1f;
//         //     section.FrontColor = PrimaryColor;
//         //     section.BackColor = SecondaryColor;

//         //     if (SelectedSection == i)
//         //     {
//         //         section.SizeMult = 1.25f;
//         //         section.FrontColor = SecondaryColor;
//         //         section.BackColor = TertiaryColor;
//         //     }

//         //     section.Decay(Time.deltaTime);

//         //     Sections[i] = section;
//         // }

//         // _cursorAnimation.Position = SelectedSection == RadialMenuSelector.NO_SELECTION ? 0.095f : 0.12f;
//         // _cursorAnimation.BackColor = SecondaryColor;
//         // _cursorAnimation.FrontColor = PrimaryColor;

//         // _cursorAnimation.Decay(Time.deltaTime);

//         this.Draw();

//         lastSelectedSection = SelectedSection;
//     }

//     void Draw()
//     {
//         if (mF.sharedMesh.vertices.Length == 0) return;

//         Vector3[] verts = new Vector3[mF.sharedMesh.vertices.Length];

//         Vector3 cameraPos = this.transform.position + Vector3.up * 1f;

//         Vector3 forward = endOffsetNorm;
//         Vector3 up = (cameraPos - Vector3.Project(cameraPos, forward)).normalized;
//         Vector3 right = Vector3.Cross(forward, up).normalized;

//         // Vector3 forward = Vector3.up;
//         // Vector3 up = Vector3.forward;
//         // Vector3 right = Vector3.right;

//         for (int l = 0; l < LINES; l++)
//         {
//             int lineOffset = l * POINTS_PER_LINE * VERTICES_PER_POINT;

//             for (int i = 0; i < POINTS_PER_LINE; i++)
//             {
//                 int pointOffset = i * VERTICES_PER_POINT;
                
//                 float x = ((float)i / (float)SEGMENTS_PER_LINE) * this.endOffsetMag;
//                 float y = Wave(x * 400.0f * this.endOffsetMag + Time.time) * 0.25f;

//                 verts[(lineOffset + pointOffset)] = x * forward + (y + 0.08f) * right;
//                 verts[(lineOffset + pointOffset + 1)] = x * forward + (y + -0.08f) * right;
//             }
//         }

//         mF.sharedMesh.SetVertices(verts);


//         Color[] vertColors = new Color[mF.sharedMesh.vertices.Length];

//         for (int i = 0; i < vertColors.Length; i++)
//         {
//             vertColors[i] = PrimaryColor;
//         }

//         mF.sharedMesh.SetColors(vertColors);
//     }

//     static float Wave(float f)
//         => Mathf.Sin(f);

//     struct Section() {
//         public float Index = 0;

//         const float POSITION_SCALE = 0.12f;
//         private float _position = 10f;
//         public float Position = 1f;

//         const float SECTION_SIZE = 0.18f;
//         private float _sizeMult = 0f;
//         public float SizeMult = 1f;

//         public Color _frontColor;
//         public Color FrontColor = PrimaryColor;

//         public Color _backColor;
//         public Color BackColor = PrimaryColor;
        
//         public readonly (float bottom, float top, Color frontColor, Color backColor) Info(float scale = 1.0f)
//             => (_position * POSITION_SCALE, (_position * POSITION_SCALE) + (SECTION_SIZE * _sizeMult * scale), _frontColor, _backColor);
        
//         public Section Init(float position, float size, Color frontColor, Color backColor)
//         {
//             _position = position;
//             _sizeMult = size;
//             _frontColor = frontColor;
//             _backColor = backColor;

//             return this;
//         }

//         public void Decay(float dt)
//         {
//             _sizeMult = ExpDecay(_sizeMult, SizeMult, 17f, dt);
//             _position = ExpDecay(_position, Position, 14f, dt);
//             _frontColor = ExpDecay(_frontColor, FrontColor, 8f, dt);
//             _backColor = ExpDecay(_backColor, BackColor, 10f, dt);

//             _backColor.a = 0.5f;
//         }
        
//         public static dynamic ExpDecay(dynamic a, dynamic b, float decay, float dt)
//             => b+(a-b)*Mathf.Exp(-decay*dt);
//     }
// }