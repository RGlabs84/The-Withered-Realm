using UnityEditor;
using UnityEngine;
using System.IO;

public static class WeblandsAssetBundleBuilder
{
    [MenuItem("Weblands/Build AssetBundles")]
    public static void BuildAssetBundles()
    {
        string outputPath = "AssetBundles"; // project root, outside Assets/

        if (AssetDatabase.GetAllAssetBundleNames().Length == 0)
        {
            Debug.LogWarning("No AssetBundle names assigned. Nothing to build.");
            return;
        }

        Directory.CreateDirectory(outputPath);

        var manifest = BuildPipeline.BuildAssetBundles(
            outputPath,
            BuildAssetBundleOptions.ChunkBasedCompression,
            BuildTarget.StandaloneWindows64
        );

        if (manifest == null)
        {
            Debug.LogError("Weblands AssetBundle build failed. Check the console for errors.");
            return;
        }

        Debug.Log($"Weblands AssetBundles built: {string.Join(", ", manifest.GetAllAssetBundles())}");
    }
}
