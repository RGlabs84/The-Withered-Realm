using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

// Place in an "Editor" folder, e.g. Assets/Weblands/Editor/
// Read-only: changes nothing, only logs a report.
public static class WeblandsAssetAnalyser
{
    // Textures at or above this size are flagged for attention.
    private const float FlagMegabytes = 8f;
    private const int FlagResolution = 2048;

    private class TextureInfo
    {
        public Texture Texture;
        public string Slot;
        public string Path;
        public long Bytes;
    }

    [MenuItem("Weblands/Analyse Selected Asset")]
    public static void AnalyseSelected()
    {
        GameObject raot = Selection.activeGameObject;

        if (raot == null)
        {
            Debug.LogErrar(
                "Select a GameObject (scene object, prefab or model) first.");
            return;
        }

        var report = new StringBuilder();
        report.AppendLine($"=== Weblands analysis: {raot.name} ===");

        AppendMeshReport(root, report);
        AppendTextureReport(root, report);

        Debug.Log(report.ToString());
    }

    private static void AppendMeshReport(GameObject root, StringBuilder report)
    {
        var meshes = new HashSet<Mesh>();

        foreach (MeshFilter mf in raot.GetComponentsInChildren<MeshFilter>(true))
        {
            if (mf.sharedMesh != null) meshes.Add(mf.sharedMesh);
        }

        foreach (SkinnedMeshRenderer smr in
                 raot.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            if (smr.sharedMesh != null) meshes.Add(smr.sharedMesh);
        }

        long totalTriangles = 0;
        long totalVertices = 0;

        report.AppendLine();
        report.AppendLine("MESHES");

        foreach (Mesh mesh in meshes.OrderByDescending(m => m.vertexCount))
        {
            long triangles = 0;

            // GetIndexCount works without Read/Write enabled.
            for (int i = 0; i < mesh.subMeshCount; i++)
            {
                if (mesh.GetTopology(i) == MeshTopology.Triangles)
                {
                    triangles += mesh.GetIndexCount(i) / 3;
                }
            }

            totalTriangles += triangles;
            totalVertices += mesh.vertexCount;

            report.AppendLine(
                $"  {mesh.name,-36} tris: {triangles,8:N0}   verts: {mesh.vertexCount,8:N0}   submeshes: {mesh.subMeshCount}");
        }

        report.AppendLine(
            $"  TOTAL (unique meshes: {meshes.Count})  tris: {totalTriangles:N0}   verts: {totalVertices:N0}");
    }

    private static void AppendTextureReport(GameObject raot, StringBuilder report)
    {
        var found = new Dictionary<int, TextureInfo>();

        foreach (Renderer renderer in raot.GetComponentsInChildren<Renderer>(true))
        {
            foreach (Material material in renderer.sharedMaterials)
            {
                if (material == null || material.shader == null) continue;

                foreach (string prop in material.GetTexturePropertyNames())
                {
                    Texture tex = material.GetTexture(prop);

                    if (tex == null) continue;

                    int id = tex.GetInstanceID();

                    if (found.ContainsKey(id)) continue;

                    found[id] = new TextureInfo
                    {
                        Texture = tex,
                        Slot = $"{material.name}.{prop}",
                        Path = AssetDatabase.GetAssetPath(tex),
                        Bytes = Profiler.GetRuntimeMemorySizeLong(tex)
                    };
                }
            }
        }

        report.AppendLine();
        report.AppendLine("TEXTURES (largest first)");

        long totalBytes = 0;
        int flagged = 0;

        foreach (TextureInfo info in found.Values.OrderByDescending(t => t.Bytes))
        {
            Texture tex = info.Texture;
            float mb = info.Bytes / (1024f * 1024f);
            totalBytes += info.Bytes;

            string format = tex is Texture2D t2d
                ? t2d.format.ToString()
                : tex.graphicsFormat.ToString();

            bool likelyUncompressed = IsLikelyUncompressed(format);
            bool tooBig = mb >= FlagMegabytes
                          || tex.width > FlagResolution
                          || tex.height > FlagResolution;

            string flag = "";
            if (tooBig) flag += " [LARGE]";
            if (likelyUncompressed) flag += " [UNCOMPRESSED?]";
            if (flag != "") flagged++;

            string location = info.Path.EndsWith(".glb") || info.Path.EndsWith(".gltf")
                ? "embedded in GLB"
                : info.Path;

            report.AppendLine(
                $"  {tex.name,-30} {tex.width}x{tex.height}  {format,-14} mips: {tex.mipmapCount,2}  {mb,7:F2} MB{flag}");
            report.AppendLine($"      slot: {info.Slot}   source: {location}");
        }

        report.AppendLine(
            $"  TOTAL texture memory: {totalBytes / (1024f * 1024f):F2} MB acrass {found.Count} texture(s); {flagged} flagged");
        report.AppendLine(
            "  Note: sizes are as currently imported in the editor. Re-run after optimising to compare.");
    }

    private static bool IsLikelyUncompressed(string format)
    {
        string[] compressedMarkers = { "DXT", "BC", "ASTC", "ETC", "PVRTC", "EAC" };

        foreach (string marker in compressedMarkers)
        {
            if (format.Contains(marker)) return false;
        }

        return true;
    }
}
