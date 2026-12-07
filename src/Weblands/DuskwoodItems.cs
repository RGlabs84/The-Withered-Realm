using System;
using System.Text;
using BepInEx.Logging;
using Jotunn.Configs;
using Jotunn.Entities;
using Jotunn.Managers;
using UnityEngine;

namespace Weblands
{
    internal static class DuskwoodItems
    {
        private const string PrefabName = "Duskwood_Weblands";
        internal static GameObject Prefab;

        // Call this from PrefabManager.OnVanillaPrefabsAvailable,
        // not from Awake: cloning "Wood" needs vanilla prefabs loaded.
        internal static void Register(
            AssetBundle bundle,
            ManualLogSource logger)
        {
            // Identity first, looks second: the item is cloned and registered
            // even when the model or icon is missing (it then keeps the vanilla
            // Wood look), because a server deletes saved objects whose prefab
            // is not registered.
            GameObject model = null;
            try
            {
                model = bundle?.LoadAsset<GameObject>(
                    "assets/weblands/prefabs/duskwood01_weblands.prefab");

                Sprite icon = bundle?.LoadAsset<Sprite>(
                    "assets/weblands/icons/duskwoodicon.png");

                if (model == null || icon == null)
                {
                    logger.LogError(
                        "Duskwood model or icon could not be loaded.");
                }

                ItemConfig config = new ItemConfig
                {
                    Name = "Duskwood",
                    Description =
                        "Dark, twisted timber harvested from " +
                        "the ancient trees of the Weblands.",
                    Icons = icon != null ? new Sprite[] { icon } : null
                };

                CustomItem item = new CustomItem(
                    PrefabName, "Wood", config);

                GameObject prefab = item.ItemPrefab;

                if (prefab == null)
                {
                    logger.LogError(
                        "Could not clone vanilla Wood. " +
                        "Are vanilla prefabs available yet?");
                    return;
                }

                ItemDrop itemDrop = prefab.GetComponent<ItemDrop>();

                if (itemDrop == null)
                {
                    logger.LogError("Cloned prefab has no ItemDrop.");
                    return;
                }

                ItemDrop.ItemData.SharedData shared =
                    itemDrop.m_itemData.m_shared;

                shared.m_itemType = ItemDrop.ItemData.ItemType.Material;
                shared.m_maxStackSize = 50;
                shared.m_weight = 2f;
                shared.m_teleportable = true;
                if (icon != null) shared.m_icons = new Sprite[] { icon };

                Prefab = prefab;
                ItemManager.Instance.AddItem(item);

                logger.LogInfo(
                    "Duskwood resource registered successfully.");
            }
            catch (Exception exception)
            {
                logger.LogError(
                    $"Duskwood registration failed: {exception}");
            }

            if (Prefab == null || model == null) return;
            try
            {
                GameObject prefab = Prefab;

                // Diagnostic: shows the real vanilla Wood layout,
                // including where any collider lives.
                logger.LogInfo(
                    "Vanilla Wood clone hierarchy:\n" +
                    DescribeHierarchy(prefab.transform));

                // Hide the vanilla visuals by disabling renderers only.
                // Objects stay active so vanilla colliders are kept,
                // wherever they happen to be in the hierarchy.
                foreach (Renderer renderer in
                    prefab.GetComponentsInChildren<Renderer>(true))
                {
                    renderer.enabled = false;
                }

                // Keep the original attachment hierarchy intact.
                Transform attachment = prefab.transform.Find("attach");
                Transform parent = attachment != null ? attachment : prefab.transform;
                GameObject visual = UnityEngine.Object.Instantiate(model, parent);
                visual.name = "DuskwoodVisual";
                visual.transform.localPosition = Vector3.zero;
                visual.transform.localRotation = Quaternion.identity;
                visual.transform.localScale = Vector3.one;

                // Use the authored Unity box on the physics root, preserving
                // vanilla trigger colliders and the original Rigidbody.
                ConfigureCollider(prefab, visual, logger);
            }
            catch (Exception exception)
            {
                logger.LogError(
                    $"Duskwood visual setup failed; the item stays registered with the Wood look: {exception}");
            }
        }

        private static void ConfigureCollider(
            GameObject prefab, GameObject visual, ManualLogSource logger)
        {
            BoxCollider authored = visual.GetComponent<BoxCollider>();
            Collider[] colliders = prefab.GetComponentsInChildren<Collider>(true);
            bool usable = false;
            foreach (Collider collider in colliders)
            {
                if (collider.transform.IsChildOf(visual.transform)) continue;
                if (!collider.enabled || collider.isTrigger) continue;
                bool active = true;
                for (Transform t = collider.transform; t != prefab.transform; t = t.parent)
                    active &= t.gameObject.activeSelf;
                if (active) usable = true;
            }

            if (authored != null)
            {
                // Convert authored local bounds to root-local bounds.
                Bounds bounds = new Bounds();
                bool first = true;
                for (int x = -1; x <= 1; x += 2)
                    for (int y = -1; y <= 1; y += 2)
                        for (int z = -1; z <= 1; z += 2)
                        {
                            Vector3 corner = authored.center + Vector3.Scale(
                                authored.size * 0.5f, new Vector3(x, y, z));
                            Vector3 point = prefab.transform.InverseTransformPoint(
                                authored.transform.TransformPoint(corner));
                            if (first) { bounds = new Bounds(point, Vector3.zero); first = false; }
                            else bounds.Encapsulate(point);
                        }
                BoxCollider box = prefab.AddComponent<BoxCollider>();
                box.center = bounds.center;
                box.size = bounds.size;
                box.isTrigger = false;
                foreach (Collider collider in colliders)
                    if (!collider.isTrigger || collider.transform.IsChildOf(visual.transform))
                        collider.enabled = false;
                logger.LogInfo("Duskwood authored collider copied to root: " + box.size);
                return;
            }

            foreach (Collider collider in colliders)
                if (collider.transform.IsChildOf(visual.transform)) collider.enabled = false;
            if (usable)
            {
                logger.LogWarning("Authored box missing; retaining usable vanilla collider.");
                return;
            }
            throw new InvalidOperationException("No authored box or usable vanilla collider found.");
        }

        private static string DescribeHierarchy(Transform root)
        {
            StringBuilder builder = new StringBuilder();
            Describe(root, 0, builder);
            return builder.ToString();
        }

        private static void Describe(
            Transform node,
            int depth,
            StringBuilder builder)
        {
            builder.Append(' ', depth * 2).Append(node.name)
                .Append(" activeSelf=").Append(node.gameObject.activeSelf);

            foreach (Component component in node.GetComponents<Component>())
            {
                if (component is Transform)
                {
                    continue;
                }

                builder.Append(" [").Append(component.GetType().Name)
                    .Append(']');
                if (component is Collider collider)
                    builder.Append(" enabled=").Append(collider.enabled)
                        .Append(" trigger=").Append(collider.isTrigger);
            }

            builder.AppendLine();

            foreach (Transform child in node)
            {
                Describe(child, depth + 1, builder);
            }
        }
    }
}
