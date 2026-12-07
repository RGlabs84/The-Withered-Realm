
using System;
using System.IO;
using System.Reflection;
using BepInEx;
using Jotunn.Managers;
using UnityEngine;

namespace Weblands
{
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency("com.jotunn.jotunn")]
    public class WeblandsPlugin : BaseUnityPlugin
    {
        public const string PluginGUID = "weblands.core";
        public const string PluginName = "Weblands";
        public const string PluginVersion = "0.2.8";

        internal static AssetBundle WeblandsAssets;

        private void Awake()
        {
            Logger.LogInfo("Weblands is loading...");

            // Without the bundle the prefabs still register, with their
            // vanilla looks, so saved Duskwood objects are never deleted.
            if (!LoadAssetBundle())
            {
                Logger.LogError("Weblands asset loading failed.");
            }

            PrefabManager.OnVanillaPrefabsAvailable += RegisterItems;

            if (WeblandsAssets != null)
                Logger.LogInfo("Weblands loaded successfully.");
            else
                Logger.LogWarning("Weblands loaded without its asset bundle; Duskwood keeps the vanilla looks.");
        }

        private void RegisterItems()
        {
            PrefabManager.OnVanillaPrefabsAvailable -= RegisterItems;

            Logger.LogInfo("Registering Weblands items...");

            DuskwoodItems.Register(WeblandsAssets, Logger);
            DuskwoodTrees.Register(WeblandsAssets, Logger);
        }

        private bool LoadAssetBundle()
        {
            try
            {
                Assembly assembly = Assembly.GetExecutingAssembly();

                string resourceName = Array.Find(
                    assembly.GetManifestResourceNames(),
                    name => name.EndsWith(
                        ".weblands_assets",
                        StringComparison.OrdinalIgnoreCase));

                if (resourceName == null)
                {
                    Logger.LogError(
                        "Embedded Weblands AssetBundle not found.");
                    return false;
                }

                using (Stream stream =
                    assembly.GetManifestResourceStream(resourceName))
                {
                    using (MemoryStream memory = new MemoryStream())
                    {
                        stream.CopyTo(memory);

                        WeblandsAssets =
                            AssetBundle.LoadFromMemory(memory.ToArray());
                    }
                }

                if (WeblandsAssets == null)
                {
                    Logger.LogError(
                        "Unity could not load the Weblands AssetBundle.");
                    return false;
                }

                Logger.LogInfo(
                    "Weblands AssetBundle loaded successfully.");

                string[] assets = WeblandsAssets.GetAllAssetNames();

                Logger.LogInfo(
                    $"Weblands AssetBundle contains {assets.Length} assets.");

                foreach (string asset in assets)
                {
                    Logger.LogInfo($"Weblands asset: {asset}");
                }

                return true;
            }
            catch (Exception exception)
            {
                Logger.LogError(
                    $"AssetBundle loading exception: {exception}");

                return false;
            }
        }
    }
}
