using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

// Replace the previous optimiser; do not install alongside it.
// Place in an "Editor" folder, e.g. Assets/Weblands/Editor/
public static class WeblandsTextureOptimiser
{
    private const string TextureFolder = "Assets/Weblands/Textures/Optimised";
    private const string MaterialFolder = "Assets/Weblands/Materials/";

    private class Spec
    {
        public readonly string RootName;
        public readonly string Prefix;
        public readonly int MaxSize;

        public Spec(string rootName, string prefix, int maxSize)
        {
            RootName = rootName;
            Prefix = prefix;
            MaxSize = maxSize;
        }
    }

    private class Inspection
    {
        public GameObject Root;
        public Material Mat;
        public string MatPath;
        public Texture2D Albedo;
        public Texture2D Normal;
    }

    private static readonly Spec[] Specs =
    {
        new Spec("DuskwoodStump_Weblands", "DuskwoodStump", 1024),
        new Spec("DuskwoodLog_Weblands", "DuskwoodLog", 1024),
        new Spec("DuskwoodShortLog_Weblands", "DuskwoodShortLog", 1024),
        new Spec("Duskwood_Weblands", "Duskwood", 512),
    };

    [MenuItem("Weblands/Optimise Remaining Duskwood Assets")]
    public static void OptimiseRemaining()
    {
        Execute(false);
    }

    [MenuItem("Weblands/Optimise Remaining Duskwood Assets (Force Re-extract)")]
    public static void OptimiseRemainingForce()
    {
        Execute(true);
    }

    private static void Execute(bool force)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode) return;

        string message = force
            ? "Re-extract textures for the four Duskwood materials? Where a material still uses the GLB texture, the existing optimised PNG is replaced. Where it already uses the PNG, only import settings are re-applied. Original GLBs and prefabs are not edited. Back up the project first."
            : "Update the four existing standalone materials? Original GLBs and prefabs are not edited. Back up the project first.";

        if (!EditorUtility.DisplayDialog("Optimise Duskwood", message, "Optimise", "Cancel"))
            return;

        Directory.CreateDirectory(TextureFolder);
        AssetDatabase.Refresh();

        // Preflight: check all four before changing anything.
        var errors = new List<string>();

        foreach (Spec spec in Specs)
        {
            try
            {
                Inspect(spec);
            }
            catch (Exception e)
            {
                errors.Add($"{spec.RootName}: {e.Message}");
            }
        }

        if (errors.Count > 0)
        {
            foreach (string error in errors) Debug.LogError(error);

            Debug.LogError(
                $"Weblands: preflight failed for {errors.Count}/{Specs.Length} assets. Nothing was changed.");
            return;
        }

        int passed = 0;
        int created = 0;
        int reused = 0;

        foreach (Spec spec in Specs)
        {
            if (Run(spec, force, out bool newlyCreated))
            {
                passed++;
                if (newlyCreated) created++;
                else reused++;
            }
        }

        Debug.Log(
            $"Weblands: {passed}/{Specs.Length} assets verified ({created} extracted, {reused} reused existing PNGs). " +
            "Inspect appearance and analyse before rebuilding.");
    }

    // Finds the scene object and checks it is safe to process.
    private static Inspection Inspect(Spec spec)
    {
        GameObject root = GameObject.Find(spec.RootName);
        if (root == null) throw new Exception("Active scene object not found.");

        Material[] materials = root.GetComponentsInChildren<Renderer>(true)
            .SelectMany(r => r.sharedMaterials)
            .Where(m => m != null)
            .Distinct()
            .ToArray();

        if (materials.Length != 1)
            throw new Exception("Expected exactly one material; skipped for safety.");

        Material mat = materials[0];
        string matPath = AssetDatabase.GetAssetPath(mat);

        if (!matPath.StartsWith(MaterialFolder) || !matPath.EndsWith(".mat") ||
            mat.shader.name != "Standard")
            throw new Exception("Expected standalone Weblands Standard material.");

        Texture2D albedo = mat.GetTexture("_MainTex") as Texture2D;
        Texture2D normal = mat.GetTexture("_BumpMap") as Texture2D;

        if (albedo == null || normal == null)
            throw new Exception("Missing albedo or normal.");

        return new Inspection
        {
            Root = root,
            Mat = mat,
            MatPath = matPath,
            Albedo = albedo,
            Normal = normal
        };
    }

    private static bool Run(Spec spec, bool force, out bool created)
    {
        created = false;

        try
        {
            // Fresh lookup: earlier imports can invalidate references.
            Inspection info = Inspect(spec);

            string albedoName = spec.Prefix + "_Albedo";
            string normalName = spec.Prefix + "_Normal";

            Texture2D a = ExtractTexture(
                info.Albedo, albedoName, false, spec.MaxSize, force, out bool albedoCreated);

            Texture2D n = ExtractTexture(
                info.Normal, normalName, true, spec.MaxSize, force, out bool normalCreated);

            if (a == null || n == null) throw new Exception("Extraction failed.");

            created = albedoCreated || normalCreated;

            // Reacquire all assets after import.
            string albedoPath = $"{TextureFolder}/{albedoName}.png";
            string normalPath = $"{TextureFolder}/{normalName}.png";

            Material mat = AssetDatabase.LoadAssetAtPath<Material>(info.MatPath);
            a = AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath);
            n = AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);

            if (mat == null || a == null || n == null)
                throw new Exception("Could not reload assets.");

            Undo.RecordObject(mat, "Optimise " + spec.Prefix);
            mat.SetTexture("_MainTex", a);
            mat.SetTexture("_BumpMap", n);
            mat.EnableKeyword("_NORMALMAP");
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssets();

            Material[] actual = GameObject.Find(spec.RootName)
                .GetComponentsInChildren<Renderer>(true)
                .SelectMany(r => r.sharedMaterials)
                .Where(m => m != null)
                .Distinct()
                .ToArray();

            if (actual.Length != 1 ||
                actual[0].GetTexture("_MainTex") != a ||
                actual[0].GetTexture("_BumpMap") != n)
                throw new Exception(
                    "Material verification failed. Assign generated textures manually.");

            Debug.Log(
                $"{spec.RootName}: verified {a.width}x{a.height} {a.format}, " +
                $"{n.width}x{n.height} {n.format} ({(created ? "extracted" : "reused existing PNGs")}).");

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"{spec.RootName}: {e.Message}");
            return false;
        }
    }

    private static Texture2D ExtractTexture(
        Texture2D source,
        string textureName,
        bool isNormalMap,
        int maxSize,
        bool force,
        out bool created)
    {
        created = false;

        string path = $"{TextureFolder}/{textureName}.png";

        // The material already uses our PNG, so the original GLB texture is no
        // longer referenced and cannot be re-extracted from here. Deleting the
        // PNG would destroy the only copy, so force only re-applies settings.
        if (AssetDatabase.GetAssetPath(source) == path)
        {
            if (force)
            {
                if (!ApplyImportSettings(path, isNormalMap, maxSize, source.wrapMode))
                    return null;

                Debug.Log(
                    $"{textureName}: material already uses the optimised PNG; re-applied import settings only. " +
                    "To re-extract from the original, reassign the GLB texture to the material first.");
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        if (force)
        {
            if (AssetDatabase.LoadAssetAtPath<Object>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
            }
        }
        else
        {
            Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);

            if (existing != null)
                return existing;
        }

        // Downscale during extraction so the PNG on disk respects the cap.
        int largest = Mathf.Max(source.width, source.height);
        float scale = largest > maxSize
            ? (float)maxSize / largest
            : 1f;

        int width = Mathf.Max(1, Mathf.RoundToInt(source.width * scale));
        int height = Mathf.Max(1, Mathf.RoundToInt(source.height * scale));

        RenderTexture temporary = RenderTexture.GetTemporary(
            width,
            height,
            0,
            RenderTextureFormat.ARGB32,
            isNormalMap
                ? RenderTextureReadWrite.Linear
                : RenderTextureReadWrite.sRGB);

        RenderTexture previous = RenderTexture.active;

        Texture2D extracted = null;
        TextureWrapMode wrapMode = source.wrapMode;

        try
        {
            Graphics.Blit(source, temporary);
            RenderTexture.active = temporary;

            extracted = new Texture2D(
                width,
                height,
                TextureFormat.RGBA32,
                false,
                isNormalMap);

            extracted.ReadPixels(new Rect(0, 0, width, height), 0, 0);
            extracted.Apply();

            if (isNormalMap)
            {
                FixNormalLayoutIfNeeded(extracted, textureName);
            }

            File.WriteAllBytes(path, extracted.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(temporary);

            if (extracted != null)
            {
                Object.DestroyImmediate(extracted);
            }
        }

        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);

        if (!ApplyImportSettings(path, isNormalMap, maxSize, wrapMode))
            return null;

        created = true;

        Debug.Log($"Optimised texture created: {path} ({width}x{height})");

        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    private static bool ApplyImportSettings(
        string path,
        bool isNormalMap,
        int maxSize,
        TextureWrapMode wrapMode)
    {
        TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;

        if (importer == null)
        {
            Debug.LogError($"Could not import texture: {path}");
            return false;
        }

        importer.textureType = isNormalMap
            ? TextureImporterType.NormalMap
            : TextureImporterType.Default;

        if (!isNormalMap)
        {
            importer.sRGBTexture = true;
        }

        importer.maxTextureSize = maxSize;
        importer.mipmapEnabled = true;
        importer.isReadable = false;
        importer.filterMode = FilterMode.Bilinear;
        importer.wrapMode = wrapMode;
        importer.anisoLevel = 1;
        importer.textureCompression = TextureImporterCompression.Compressed;
        importer.crunchedCompression = false;

        importer.SaveAndReimport();

        return true;
    }

    // A plain Blit does not run UnpackNormal. If the source was stored in the
    // DXT5nm layout (X in alpha, red ~1), the readback has the wrong channels.
    // Detect that and repack to standard RGB so the PNG imports correctly.
    private static void FixNormalLayoutIfNeeded(Texture2D tex, string textureName)
    {
        Color32[] px = tex.GetPixels32();

        long sumR = 0;
        long sumA = 0;

        for (int i = 0; i < px.Length; i++)
        {
            sumR += px[i].r;
            sumA += px[i].a;
        }

        float avgR = sumR / (float)px.Length;
        float avgA = sumA / (float)px.Length;

        bool looksLikeDxt5nm = avgR > 245f && avgA < 225f;

        if (!looksLikeDxt5nm)
        {
            Debug.Log(
                $"{textureName}: normal map readback looks like standard RGB layout (avg R {avgR:F0}, avg A {avgA:F0}).");
            return;
        }

        for (int i = 0; i < px.Length; i++)
        {
            float x = px[i].a / 255f * 2f - 1f;
            float y = px[i].g / 255f * 2f - 1f;
            float z = Mathf.Sqrt(Mathf.Max(0f, 1f - x * x - y * y));

            px[i] = new Color32(
                (byte)Mathf.RoundToInt((x * 0.5f + 0.5f) * 255f),
                px[i].g,
                (byte)Mathf.RoundToInt((z * 0.5f + 0.5f) * 255f),
                255);
        }

        tex.SetPixels32(px);
        tex.Apply();

        Debug.Log(
            $"{textureName}: normal map readback was DXT5nm layout (avg R {avgR:F0}, avg A {avgA:F0}); repacked to RGB.");
    }
}