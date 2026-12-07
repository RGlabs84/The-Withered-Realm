using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using Weblands.Core;

namespace Weblands.Features
{
    /// <summary>
    /// Bundle asset paths for Gloam Ore, kept in one place so they can be aligned with the Unity project.
    /// Paths are lower-case, as AssetBundle.GetAllAssetNames() reports them.
    /// </summary>
    internal static class GloamOreAssets
    {
        // TODO: align with the prefab and icon paths the bundle build produces.
        internal const string OrePrefab = "assets/weblands/prefabs/gloamore_weblands.prefab";
        internal const string IngotPrefab = "assets/weblands/prefabs/gloamsteelingot_weblands.prefab";
        internal const string VeinPrefab = "assets/weblands/prefabs/gloamorevein_weblands.prefab";
        internal const string OreIcon = "assets/weblands/icons/gloamore.png";
        internal const string IngotIcon = "assets/weblands/icons/gloamsteelingot.png";

        // Optional donor shader per model. null = keep the bundle's own material.
        // When set, Visuals.CloneDonorMaterial(donor, shader) is used and the bundle's _MainTex/_BumpMap are copied onto it.
        // Verify at runtime: the donors' shader names are logged at startup ("donor shaders" lines); set these from that log if wanted.
        internal const string VeinDonorShader = null;
        internal const string ItemDonorShader = null;
    }

    /*
     * BUNDLE PREFAB LAYOUT for GloamOreVein_Weblands (what the model and the bundle prefab must provide)
     * ---------------------------------------------------------------------------------------------
     * MineRock (single-piece rock, donor MineRock_Iron) shows m_baseModel while the rock is whole. When the FIRST area breaks
     * it hides m_baseModel and enables the MeshRenderers that sit ON each remaining area collider's GameObject. Each area has
     * its own health ("Health<i>" on the ZDO, i = order of Collider in GetComponentsInChildren under m_areaRoot), and drops the
     * full drop table when it breaks. The rock is removed when all areas are gone.
     *
     *   gloamorevein_weblands            (root; pivot at ground level, +Y up, metres; no components needed besides Transform)
     *   ├── base                         MeshFilter + MeshRenderer: the whole, unbroken vein (about 1.5-3k tris). NO collider.
     *   └── areas                        empty Transform
     *       ├── area_0                   MeshFilter + MeshRenderer + MeshCollider (or Box/Sphere collider), one chunk of the vein
     *       ├── area_1                   same
     *       └── area_<n>                 same (3 to 6 chunks suggested; the chunks together should cover the base model's shape)
     *
     * Rules:
     *  - Each area's Collider and MeshRenderer must be on the SAME GameObject (MineRock reads GetComponents<MeshRenderer>() from
     *    the collider's object). One collider per area object; no colliders deeper down.
     *  - Area colliders must NOT be triggers. A non-convex MeshCollider is fine (no Rigidbody). Keep collider meshes simple.
     *  - Area renderers may be left enabled in Unity; the code turns them off at load (MineRock turns them on after the first break).
     *  - Layers and tags do not matter: the code copies the donor's area/base layers.
     *  - Materials: whatever the bundle ships is kept unless GloamOreAssets.VeinDonorShader is set.
     *  - Once released, KEEP THE NUMBER AND ORDER OF AREAS STABLE: a partly mined vein in a save stores health by area index.
     *
     * Items (gloamore_weblands, gloamsteelingot_weblands): a plain model (MeshFilter + MeshRenderer, pivot at the centre, sized
     * like vanilla iron scrap / an iron bar). It is attached under the donor's "attach" child; the donor's colliders and Rigidbody
     * are kept, so any collider inside the bundle model is disabled. Icons: Sprite import, 128 or 256 px.
     */

    internal sealed class GloamOreFeature : IWeblandsFeature
    {
        private const string OreDonor = "IronScrap";
        private const string IngotDonor = "Iron";
        private const string VeinDonor = "MineRock_Iron";

        private const string OreName = "$item_gloamore_weblands";
        private const string OreDesc = "$item_gloamore_weblands_desc";
        private const string IngotName = "$item_gloamsteel_weblands";
        private const string IngotDesc = "$item_gloamsteel_weblands_desc";
        // "$piece_" like the vanilla ore deposits' $piece_deposit_* tokens (MineRock hover names), so it stays consistent.
        private const string VeinName = "$piece_gloamorevein_weblands";

        // Donor drop entries that become Gloam Ore. Everything else (Stone) is kept as the donor has it.
        // Verify at runtime: the resulting drop table is logged at startup.
        private static readonly string[] DonorOreDrops = { "IronOre", "IronScrap" };

        // Used only if the donor table has no iron entry to replace. PROVISIONAL (see docs/DESIGN_BIBLE.md, iron-equivalent).
        private const int FallbackOreMin = 1; // PROVISIONAL
        private const int FallbackOreMax = 2; // PROVISIONAL

        public string Name => "GloamOre";

        public void RegisterIdentity(RegistryContext ctx)
        {
            // Order matters: the vein is the risky step (donor lookup, MineRock), so it comes LAST. If it fails, the
            // items are still complete: named, translated and smeltable.

            // 1. Items. Donors are iron-tier, so stack size, weight and "not teleportable" start iron-equivalent.
            //    Verify at runtime: the values are logged at startup.
            GameObject ore = ctx.CloneItem(WeblandsIds.GloamOre, OreDonor, OreName, OreDesc);
            GameObject ingot = ctx.CloneItem(WeblandsIds.GloamsteelIngot, IngotDonor, IngotName, IngotDesc);
            LogItem(ctx, ore);
            LogItem(ctx, ingot);

            // 2. Smelter.
            ctx.AddSmelterConversion("smelter", WeblandsIds.GloamOre, WeblandsIds.GloamsteelIngot);

            // 3. English strings.
            ctx.AddTranslations("English", new Dictionary<string, string>
            {
                { "item_gloamore_weblands", "Gloam Ore" },
                // PROVISIONAL lore text
                { "item_gloamore_weblands_desc", "Charcoal-black ore shot through with veins of dusk purple. It is cold in the hand, as if it still remembers the dark it was cut from." },
                { "item_gloamsteel_weblands", "Gloamsteel Ingot" },
                // PROVISIONAL lore text
                { "item_gloamsteel_weblands_desc", "Gloam ore smelted down to a dark, dense metal, as strong as good iron. However long it is worked, a faint purple sheen stays in the steel." },
                { "piece_gloamorevein_weblands", "Gloam Ore Vein" },
            });

            // 4. Vein (last).
            GameObject vein = ctx.ClonePrefab(WeblandsIds.GloamOreVein, VeinDonor);
            MineRock rock = vein.GetComponent<MineRock>();
            if (rock == null)
                throw new InvalidOperationException(VeinDonor + " clone has no MineRock component");

            rock.m_name = VeinName;
            // PROVISIONAL: keep the donor's m_minToolTier (1 = Bronze pickaxe; Antler 0 / Bronze 1 / Iron 2). Question for the author on #2.
            // Health and damage modifiers are the donor's too. Verify at runtime: tier, health and drops are logged below.
            rock.m_dropItems = BuildDropTable(ctx, rock.m_dropItems, ore);
            ctx.Log.LogInfo($"[{Name}] {WeblandsIds.GloamOreVein}: minToolTier {rock.m_minToolTier}, health {rock.m_health}, drops {Describe(rock.m_dropItems)}");
        }

        // For GloamOreAssets.*DonorShader: which shaders the donor's renderers use.
        private void LogDonorShaders(RegistryContext ctx, string donorName)
        {
            GameObject donor = ctx.Get(donorName);
            if (donor == null) return;
            var names = new List<string>();
            foreach (Renderer r in donor.GetComponentsInChildren<Renderer>(true))
                foreach (Material m in r.sharedMaterials)
                    if (m != null && m.shader != null && !names.Contains(m.shader.name)) names.Add(m.shader.name);
            ctx.Log.LogInfo($"[{Name}] donor shaders of {donorName}: {(names.Count == 0 ? "(none)" : string.Join(", ", names.ToArray()))}");
        }

        private void LogItem(RegistryContext ctx, GameObject item)
        {
            ItemDrop.ItemData.SharedData shared = item.GetComponent<ItemDrop>().m_itemData.m_shared;
            ctx.Log.LogInfo($"[{Name}] {item.name}: stack {shared.m_maxStackSize}, weight {shared.m_weight}, teleportable {shared.m_teleportable}");
        }

        public void ApplyVisuals(RegistryContext ctx)
        {
            // Each part is independent: a missing asset leaves that prefab with the donor look.
            LogDonorShaders(ctx, VeinDonor);
            LogDonorShaders(ctx, OreDonor);
            LogDonorShaders(ctx, IngotDonor);
            ApplyItemVisual(ctx, WeblandsIds.GloamOre, OreDonor, GloamOreAssets.OrePrefab, GloamOreAssets.OreIcon);
            ApplyItemVisual(ctx, WeblandsIds.GloamsteelIngot, IngotDonor, GloamOreAssets.IngotPrefab, GloamOreAssets.IngotIcon);
            ApplyVeinVisual(ctx);
        }

        // ---------------------------------------------------------------- identity helpers

        private static DropTable BuildDropTable(RegistryContext ctx, DropTable donor, GameObject ore)
        {
            // New table and list: never share the donor's list (DropTable.Clone is a memberwise copy).
            DropTable table = donor != null ? donor.Clone() : new DropTable();
            table.m_drops = new List<DropTable.DropData>();

            bool replaced = false;
            if (donor != null && donor.m_drops != null)
            {
                foreach (DropTable.DropData entry in donor.m_drops)
                {
                    DropTable.DropData copy = entry;
                    string itemName = entry.m_item != null ? entry.m_item.name : null;
                    if (itemName != null && (Array.IndexOf(DonorOreDrops, itemName) >= 0 || itemName == WeblandsIds.GloamOre))
                    {
                        // Same stack sizes and weight as the donor's iron entry. PROVISIONAL.
                        copy.m_item = ore;
                        replaced = true;
                    }
                    table.m_drops.Add(copy);
                }
            }

            if (!replaced)
            {
                ctx.Log.LogWarning($"[GloamOre] {VeinDonor} drop table had no iron entry; adding Gloam Ore {FallbackOreMin}-{FallbackOreMax}.");
                table.m_drops.Add(new DropTable.DropData
                {
                    m_item = ore,
                    m_stackMin = FallbackOreMin, // PROVISIONAL
                    m_stackMax = FallbackOreMax, // PROVISIONAL
                    m_weight = 1f,
                });
            }

            return table;
        }

        private static string Describe(DropTable table)
        {
            if (table == null) return "(none)";
            StringBuilder sb = new StringBuilder();
            sb.Append($"rolls {table.m_dropMin}-{table.m_dropMax}, chance {table.m_dropChance}, oneOfEach {table.m_oneOfEach}:");
            foreach (DropTable.DropData d in table.m_drops)
                sb.Append($" {(d.m_item != null ? d.m_item.name : "null")} {d.m_stackMin}-{d.m_stackMax} w{d.m_weight};");
            return sb.ToString();
        }

        // ---------------------------------------------------------------- item visuals

        private void ApplyItemVisual(RegistryContext ctx, string prefabName, string donorName, string modelPath, string iconPath)
        {
            GameObject item = ctx.Get(prefabName);
            if (item == null)
            {
                ctx.Log.LogError($"[{Name}] {prefabName} is not registered; visuals skipped.");
                return;
            }

            Sprite icon = ctx.LoadAsset<Sprite>(iconPath);
            if (icon != null)
                ctx.SetIcon(item, icon);
            else
                ctx.Log.LogWarning($"[{Name}] {prefabName}: icon '{iconPath}' missing; donor icon kept.");

            GameObject model = ctx.LoadAsset<GameObject>(modelPath);
            if (model == null)
            {
                ctx.Log.LogWarning($"[{Name}] {prefabName}: model '{modelPath}' missing; donor look kept.");
                return;
            }

            // Hide the donor first, then attach: HideRenderers must not hit our own model.
            Visuals.HideRenderers(item);
            string attachPath = item.transform.Find("attach") != null ? "attach" : null;
            GameObject visual = Visuals.AttachModel(item, model, attachPath);

            // The donor's colliders and Rigidbody stay in charge of physics.
            foreach (Collider collider in visual.GetComponentsInChildren<Collider>(true))
                collider.enabled = false;

            ApplyDonorShader(ctx, ctx.GetVanilla(donorName), visual, GloamOreAssets.ItemDonorShader);
            ctx.Log.LogInfo($"[{Name}] {prefabName}: bundle model attached under '{attachPath ?? "(root)"}'.");
        }

        // ---------------------------------------------------------------- vein visual

        private void ApplyVeinVisual(RegistryContext ctx)
        {
            GameObject vein = ctx.Get(WeblandsIds.GloamOreVein);
            MineRock rock = vein != null ? vein.GetComponent<MineRock>() : null;
            if (rock == null)
            {
                ctx.Log.LogError($"[{Name}] {WeblandsIds.GloamOreVein} is not registered or has no MineRock; visuals skipped.");
                return;
            }

            GameObject model = ctx.LoadAsset<GameObject>(GloamOreAssets.VeinPrefab);
            if (model == null)
            {
                ctx.Log.LogWarning($"[{Name}] vein model '{GloamOreAssets.VeinPrefab}' missing; donor look kept.");
                return;
            }

            // 1. Validate the bundle layout BEFORE touching the prefab, so a bad bundle leaves the donor intact.
            Transform srcBase = model.transform.Find("base");
            Transform srcAreas = model.transform.Find("areas");
            string problem = ValidateVeinLayout(srcBase, srcAreas);
            if (problem != null)
            {
                ctx.Log.LogError($"[{Name}] vein model layout invalid ({problem}); donor look kept. See the layout spec in GloamOreFeature.cs.");
                return;
            }

            // Layers the game expects on hit areas and the base model (taken from the donor before it is removed).
            int areaLayer = DonorAreaLayer(rock, vein);
            int baseLayer = rock.m_baseModel != null ? rock.m_baseModel.layer : areaLayer;
            Collider[] donorColliders = vein.GetComponentsInChildren<Collider>(true);
            Renderer[] donorRenderers = vein.GetComponentsInChildren<Renderer>(true);
            LODGroup[] donorLods = vein.GetComponentsInChildren<LODGroup>(true);
            GameObject donorAreaRoot = rock.m_areaRoot;
            GameObject donorBase = rock.m_baseModel;
            ctx.Log.LogInfo($"[{Name}] {WeblandsIds.GloamOreVein}: replacing donor base '{PathOf(donorBase, vein)}', area root '{PathOf(donorAreaRoot, vein)}', "
                + $"{donorColliders.Length} donor colliders [{string.Join(", ", Array.ConvertAll(donorColliders, c => PathOf(c.gameObject, vein)))}], "
                + $"{donorLods.Length} LODGroups disabled.");

            // 2. Attach our model and point MineRock at it.
            GameObject visual = Visuals.AttachModel(vein, model, null);   // named "weblands_visual"
            GameObject newBase = visual.transform.Find("base").gameObject;
            GameObject newAreas = visual.transform.Find("areas").gameObject;

            SetLayerRecursive(newBase, baseLayer);
            SetLayerRecursive(newAreas, areaLayer);
            foreach (Collider area in newAreas.GetComponentsInChildren<Collider>(true))
            {
                area.isTrigger = false;
                area.enabled = true;
                // MineRock enables these after the first area breaks; while whole, only the base model shows.
                foreach (MeshRenderer r in area.GetComponents<MeshRenderer>())
                    r.enabled = false;
            }

            rock.m_areaRoot = newAreas;
            rock.m_baseModel = newBase;

            // 3. Retire the donor visuals. Renderers are disabled (never SetActive(false)); donor colliders are removed,
            //    otherwise they would block hits outside m_areaRoot ("Invalid hit area") or, with a null areaRoot, count as areas.
            foreach (Renderer r in donorRenderers)
                if (r != null) r.enabled = false;
            // Donor LODGroups would keep pointing at destroyed renderers.
            foreach (LODGroup lod in donorLods)
                if (lod != null) lod.enabled = false;
            foreach (Collider c in donorColliders)
                if (c != null) UnityEngine.Object.DestroyImmediate(c);
            if (donorAreaRoot != null && donorAreaRoot != vein)
                UnityEngine.Object.DestroyImmediate(donorAreaRoot);
            if (donorBase != null && donorBase != vein && donorBase != donorAreaRoot)
                UnityEngine.Object.DestroyImmediate(donorBase);

            ApplyDonorShader(ctx, ctx.GetVanilla(VeinDonor), visual, GloamOreAssets.VeinDonorShader);

            int areaCount = newAreas.GetComponentsInChildren<Collider>(true).Length;
            ctx.Log.LogInfo($"[{Name}] {WeblandsIds.GloamOreVein}: bundle vein attached, {areaCount} hit areas, area layer {LayerMask.LayerToName(areaLayer)}.");
            Visuals.Dump(WeblandsIds.GloamOreVein, vein, ctx.Log);
        }

        private static string PathOf(GameObject go, GameObject root)
        {
            if (go == null) return "(none)";
            if (go == root) return "(root)";
            string path = go.name;
            for (Transform t = go.transform.parent; t != null && t != root.transform; t = t.parent)
                path = t.name + "/" + path;
            return path;
        }

        private static string ValidateVeinLayout(Transform srcBase, Transform srcAreas)
        {
            if (srcBase == null) return "no 'base' child";
            if (srcAreas == null) return "no 'areas' child";
            if (srcBase.GetComponentInChildren<Renderer>(true) == null) return "'base' has no renderer";
            if (srcBase.GetComponentInChildren<Collider>(true) != null) return "'base' must not carry colliders";

            Collider[] colliders = srcAreas.GetComponentsInChildren<Collider>(true);
            if (colliders.Length == 0) return "'areas' has no colliders";
            foreach (Collider c in colliders)
            {
                if (c.GetComponent<MeshRenderer>() == null)
                    return $"area '{c.name}' has a collider but no MeshRenderer on the same object";
                if (c.GetComponents<Collider>().Length > 1)
                    return $"area '{c.name}' has more than one collider";
            }
            return null;
        }

        private static int DonorAreaLayer(MineRock rock, GameObject vein)
        {
            GameObject root = rock.m_areaRoot != null ? rock.m_areaRoot : vein;
            Collider first = root.GetComponentInChildren<Collider>(true);
            return first != null ? first.gameObject.layer : vein.layer;
        }

        private static void SetLayerRecursive(GameObject go, int layer)
        {
            go.layer = layer;
            foreach (Transform child in go.transform)
                SetLayerRecursive(child.gameObject, layer);
        }

        private static readonly string[] CopiedTextures = { "_MainTex", "_BumpMap" };

        private static void ApplyDonorShader(RegistryContext ctx, GameObject donor, GameObject visual, string shaderName)
        {
            if (string.IsNullOrEmpty(shaderName) || donor == null) return; // keep the bundle material

            foreach (Renderer renderer in visual.GetComponentsInChildren<Renderer>(true))
            {
                Material[] mats = renderer.sharedMaterials;
                for (int i = 0; i < mats.Length; i++)
                {
                    Material source = mats[i];
                    Material clone;
                    try
                    {
                        clone = Visuals.CloneDonorMaterial(donor, shaderName); // throws if the donor has no such shader
                    }
                    catch (InvalidOperationException e)
                    {
                        ctx.Log.LogWarning($"[GloamOre] {e.Message} Bundle material kept.");
                        return;
                    }
                    if (source != null)
                        foreach (string tex in CopiedTextures)
                            if (source.HasProperty(tex) && clone.HasProperty(tex))
                                clone.SetTexture(tex, source.GetTexture(tex));
                    mats[i] = clone;
                }
                renderer.sharedMaterials = mats;
            }
        }
    }
}
