using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using Jotunn.Entities;
using Jotunn.Managers;
using UnityEngine;

namespace Weblands
{
    internal static class DuskwoodTrees
    {
        private const int BronzeTier = 1;

        // Half the distance between the two split points on the long log.
        // Unchanged from the previous version; the log output also prints
        // a value derived from the authored capsule for comparison.
        private const float SplitHalfSpacing = 2.2f;

        // Donor (Birch) effect prefabs whose name contains one of these (case-insensitive) are removed
        // from the Duskwood clones. Generic chop, hit and tree-fall effects do not match and are kept.
        // After reading the "Duskwood effects" log lines, add any donor-specific name still listed as kept.
        private static readonly string[] DonorEffectMarkers = { "birch", "leaf", "leaves" };

        // Call after DuskwoodItems.Register, from the same
        // PrefabManager.OnVanillaPrefabsAvailable handler.
        // Identity first, looks second: the four prefabs are cloned, wired together and registered
        // before any model swap. A server permanently deletes saved objects whose prefab is not
        // registered, so a missing model or a visual error must leave a Birch-looking Duskwood
        // prefab, never a missing one. Each visual step has its own try/catch.
        internal static void Register(AssetBundle bundle, ManualLogSource logger)
        {
            GameObject source, longSource, shortSource, stumpSource, shortLog, longLog, stump, tree;
            try
            {
                var pm = PrefabManager.Instance;
                source = pm.GetPrefab("Birch1");
                GameObject wood = pm.GetPrefab("Wood");

                // Use the prefab handed over by DuskwoodItems rather than
                // relying on PrefabManager.GetPrefab finding it.
                GameObject duskwood = DuskwoodItems.Prefab != null
                    ? DuskwoodItems.Prefab
                    : pm.GetPrefab("Duskwood_Weblands");

                if (!source || !wood || !duskwood)
                    throw new InvalidOperationException(
                        "Birch1, Wood or Duskwood_Weblands is missing. " +
                        "DuskwoodItems.Register must run first.");

                TreeBase original = Require<TreeBase>(source);
                longSource = original.m_logPrefab;
                stumpSource = original.m_stubPrefab;
                if (!longSource || !stumpSource)
                    throw new InvalidOperationException("Birch log or stump reference missing.");
                shortSource = Require<TreeLog>(longSource).m_subLogPrefab;
                if (!shortSource) throw new InvalidOperationException("Birch short log reference missing.");
                logger.LogInfo("Duskwood templates: " + source.name + ", " + longSource.name + ", " + shortSource.name + ", " + stumpSource.name);
                logger.LogInfo("Vanilla Birch1 m_minToolTier=" + original.m_minToolTier + ", Duskwood BronzeTier=" + BronzeTier);

                // Diagnostics: dump the real vanilla layout before any changes.
                Dump("template tree", source, logger);
                Dump("template long log", longSource, logger);
                Dump("template short log", shortSource, logger);
                Dump("template stump", stumpSource, logger);

                // Identity: clone and register each prefab at once, so a later failure cannot drop it.
                shortLog = CloneAndRegister(pm, shortSource, "LogDuskwoodShort_Weblands", logger);
                longLog = CloneAndRegister(pm, longSource, "LogDuskwood_Weblands", logger);
                stump = CloneAndRegister(pm, stumpSource, "StumpDuskwood_Weblands", logger);
                tree = CloneAndRegister(pm, source, "TreeDuskwood_Weblands", logger);

                // Gameplay data and the links between the prefabs (tree -> long log -> short log, stump, drops).
                TreeLog shortData = Require<TreeLog>(shortLog);
                shortData.m_health = 30f;
                shortData.m_minToolTier = BronzeTier;
                shortData.m_subLogPrefab = null;
                shortData.m_dropWhenDestroyed = Drops(wood, duskwood, 5, 4);

                TreeLog longData = Require<TreeLog>(longLog);
                longData.m_health = 60f;
                longData.m_minToolTier = BronzeTier;
                longData.m_subLogPrefab = shortLog;
                longData.m_dropWhenDestroyed = new DropTable();

                Destructible stumpData = Require<Destructible>(stump);
                stumpData.m_health = 80f;
                stumpData.m_minToolTier = BronzeTier;
                stumpData.m_destructibleType = DestructibleType.Tree;
                stumpData.m_spawnWhenDestroyed = null;
                DropOnDestroyed stumpDrops = Require<DropOnDestroyed>(stump);
                stumpDrops.m_dropWhenDestroyed = Drops(wood, duskwood, 2, 2);

                TreeBase treeData = Require<TreeBase>(tree);
                treeData.m_health = 80f;
                treeData.m_minToolTier = BronzeTier;
                treeData.m_logPrefab = longLog;
                treeData.m_stubPrefab = stump;
                treeData.m_dropWhenDestroyed = new DropTable();
                treeData.m_spawnOnDamage = null;
            }
            catch (Exception ex)
            {
                logger.LogError("Duskwood tree registration failed: " + ex);
                return;
            }

            // Looks: each step in its own try/catch. A failure logs an error and keeps the donor look.
            float ignoredLength;
            Step("short log", logger, () => ReplaceVisual(shortLog, Load(bundle, "duskwoodshortlog"), true, logger, out ignoredLength));
            Step("long log", logger, () =>
            {
                float longLength;
                Vector3 axis = ReplaceVisual(longLog, Load(bundle, "duskwoodlog"), true, logger, out longLength);
                TreeLog longData = Require<TreeLog>(longLog);
                // Keep the native split point rotations; resize their separation for our model.
                if (longData.m_subLogPoints == null || longData.m_subLogPoints.Length != 2)
                    throw new InvalidOperationException("Expected two native Birch split points.");
                Transform a = longData.m_subLogPoints[0];
                Transform b = longData.m_subLogPoints[1];
                Vector3 pa = longLog.transform.InverseTransformPoint(a.position);
                Vector3 pb = longLog.transform.InverseTransformPoint(b.position);
                Vector3 middle = (pa + pb) * 0.5f;
                Vector3 direction = Vector3.Dot(pb - pa, axis) < 0 ? -axis : axis;
                logger.LogInfo("Long log split points: native half-spacing=" + ((pb - pa).magnitude * 0.5f)
                    + ", used=" + SplitHalfSpacing
                    + ", suggested from authored capsule (height/4)=" + (longLength * 0.25f));
                a.position = longLog.transform.TransformPoint(middle - direction * SplitHalfSpacing);
                b.position = longLog.transform.TransformPoint(middle + direction * SplitHalfSpacing);
            });
            Step("stump", logger, () => ReplaceVisual(stump, Load(bundle, "duskwoodstump"), false, logger, out ignoredLength));
            Step("tree", logger, () => ReplaceVisual(tree, Load(bundle, "duskwoodtree"), false, logger, out ignoredLength));

            // Strip the donor's Birch effects from the clones only (never from the vanilla prefabs),
            // and confirm the vanilla effect lists were not touched.
            Step("effects", logger, () =>
            {
                int donorEffectsBefore = CountEffects(source) + CountEffects(longSource) + CountEffects(shortSource) + CountEffects(stumpSource);
                StripDonorEffects(shortLog, "short log", logger);
                StripDonorEffects(longLog, "long log", logger);
                StripDonorEffects(stump, "stump", logger);
                StripDonorEffects(tree, "tree", logger);
                int donorEffectsAfter = CountEffects(source) + CountEffects(longSource) + CountEffects(shortSource) + CountEffects(stumpSource);
                if (donorEffectsBefore != donorEffectsAfter)
                    logger.LogError("Donor effect lists changed (" + donorEffectsBefore + " -> " + donorEffectsAfter + "); the clones share data with the vanilla prefabs.");
                else
                    logger.LogInfo("Donor effect entries unchanged: " + donorEffectsBefore);
            });

            // Set custom Duskwood display names.
            Step("display names", logger, () =>
            {
                Require<HoverText>(tree).m_text = "Duskwood";
                Require<HoverText>(longLog).m_text = "Duskwood Log";
                Require<HoverText>(shortLog).m_text = "Duskwood Log";
                Require<HoverText>(stump).m_text = "Duskwood Stump";
            });

            // Diagnostics: dump the finished clones so the final state is visible.
            Dump("result tree", tree, logger);
            Dump("result long log", longLog, logger);
            Dump("result short log", shortLog, logger);
            Dump("result stump", stump, logger);
        }

        private static void Step(string label, ManualLogSource logger, Action step)
        {
            try { step(); }
            catch (Exception ex)
            {
                logger.LogError("Duskwood " + label + " setup failed; the prefab stays registered with the Birch look: " + ex);
            }
        }

        private static GameObject CloneAndRegister(PrefabManager pm, GameObject source, string name, ManualLogSource logger)
        {
            GameObject prefab = Clone(pm, source, name);
            pm.AddPrefab(new CustomPrefab(prefab, false));
            logger.LogInfo("Registered Duskwood harvesting prefab: " + prefab.name);
            return prefab;
        }

        private static T Require<T>(GameObject obj) where T : Component
        {
            T component = obj.GetComponent<T>();
            if (!component) throw new InvalidOperationException(obj.name + " missing " + typeof(T).Name);
            return component;
        }

        private static GameObject Clone(PrefabManager pm, GameObject source, string name)
        {
            GameObject clone = pm.CreateClonedPrefab(name, source.name);
            if (!clone) throw new InvalidOperationException("Could not clone " + source.name);
            Require<ZNetView>(clone);
            return clone;
        }

        private static GameObject Load(AssetBundle bundle, string name)
        {
            GameObject model = bundle.LoadAsset<GameObject>("assets/weblands/prefabs/" + name + "_weblands.prefab");
            if (!model) throw new InvalidOperationException("Missing model: " + name);
            return model;
        }

        private static DropTable Drops(GameObject wood, GameObject duskwood, int woodCount, int duskCount)
        {
            return new DropTable
            {
                m_dropChance = 1f,
                m_dropMin = 2,
                m_dropMax = 2,
                m_oneOfEach = true,
                m_drops = new List<DropTable.DropData>
                {
                    new DropTable.DropData { m_item = wood, m_stackMin = woodCount, m_stackMax = woodCount, m_weight = 1f, m_dontScale = true },
                    new DropTable.DropData { m_item = duskwood, m_stackMin = duskCount, m_stackMax = duskCount, m_weight = 1f, m_dontScale = true }
                }
            };
        }

        private static Vector3 DirectionVector(int direction)
        {
            return direction == 0 ? Vector3.right : direction == 1 ? Vector3.up : Vector3.forward;
        }

        private static Vector3 ReplaceVisual(GameObject prefab, GameObject model, bool log, ManualLogSource logger, out float authoredLength)
        {
            authoredLength = 0f;
            Collider[] oldColliders = prefab.GetComponentsInChildren<Collider>(true);
            Vector3 axis = Vector3.right;
            Vector3 center = Vector3.zero;
            if (log)
            {
                Require<Rigidbody>(prefab);
                CapsuleCollider native = null;
                foreach (Collider c in oldColliders)
                    if (c is CapsuleCollider && c.enabled && !c.isTrigger) { native = (CapsuleCollider)c; break; }
                if (!native)
                {
                    // Log everything we can see before failing, so the geometry can be inspected.
                    Dump("no native capsule on " + prefab.name, prefab, logger);
                    throw new InvalidOperationException(prefab.name + " has no native capsule; inspect log geometry before proceeding.");
                }
                Vector3 localAxis = DirectionVector(native.direction);
                axis = prefab.transform.InverseTransformDirection(native.transform.TransformDirection(localAxis)).normalized;
                center = prefab.transform.InverseTransformPoint(native.transform.TransformPoint(native.center));
            }
            // Check the model before changing the clone, so a rejected model leaves the full donor look and collision.
            if (log && !model.GetComponent<CapsuleCollider>()) throw new InvalidOperationException(model.name + " missing authored capsule.");
            bool usable = false;
            foreach (Collider c in model.GetComponentsInChildren<Collider>(true)) if (c.enabled && !c.isTrigger) { usable = true; break; }
            if (!usable) throw new InvalidOperationException(model.name + " missing usable collider.");
            foreach (LODGroup lod in prefab.GetComponentsInChildren<LODGroup>(true)) lod.enabled = false;
            foreach (Renderer r in prefab.GetComponentsInChildren<Renderer>(true)) r.enabled = false;
            foreach (Collider c in oldColliders) if (!c.isTrigger) c.enabled = false;
            GameObject visual = UnityEngine.Object.Instantiate(model, prefab.transform);
            visual.name = "weblands_visual";
            visual.transform.localScale = Vector3.one;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localPosition = Vector3.zero;
            string authoredInfo = "";
            if (log)
            {
                CapsuleCollider authored = visual.GetComponent<CapsuleCollider>();
                if (!authored) throw new InvalidOperationException(model.name + " missing authored capsule.");
                // Rotate from the authored capsule's own axis, not an assumed X axis.
                Vector3 authoredAxis = DirectionVector(authored.direction);
                visual.transform.localRotation = Quaternion.FromToRotation(authoredAxis, axis);
                visual.transform.localPosition = center - visual.transform.localRotation * authored.center;
                authoredLength = authored.height;
                authoredInfo = ", authored dir=" + authored.direction + ", authored height=" + authored.height;
            }
            int count = 0;
            foreach (Collider c in visual.GetComponentsInChildren<Collider>(true))
            {
                if (!c.enabled || c.isTrigger) continue;
                c.gameObject.layer = prefab.layer;
                count++;
            }
            if (count == 0) throw new InvalidOperationException(model.name + " missing usable collider.");
            logger.LogInfo(prefab.name + ": custom colliders=" + count + ", log axis=" + axis + ", native center=" + center + authoredInfo);
            return axis;
        }

        // ---------------------------------------------------------------
        // Donor effects
        // ---------------------------------------------------------------

        private static bool IsDonorEffect(string prefabName)
        {
            foreach (string marker in DonorEffectMarkers)
                if (prefabName.IndexOf(marker, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }

        // Number of effect entries across every EffectList field on the prefab and its children.
        private static int CountEffects(GameObject prefab)
        {
            int total = 0;
            foreach (Component c in prefab.GetComponentsInChildren<Component>(true))
            {
                if (!c) continue;
                foreach (FieldInfo f in c.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (f.FieldType != typeof(EffectList)) continue;
                    EffectList list = f.GetValue(c) as EffectList;
                    if (list != null && list.m_effectPrefabs != null) total += list.m_effectPrefabs.Length;
                }
            }
            return total;
        }

        // Logs every effect list on the clone and removes the entries that came from the Birch donor.
        // The kept entries are logged too, so anything donor-specific that slipped through is visible.
        private static void StripDonorEffects(GameObject clone, string label, ManualLogSource logger)
        {
            int removedTotal = 0;
            foreach (Component c in clone.GetComponentsInChildren<Component>(true))
            {
                if (!c) continue;
                foreach (FieldInfo f in c.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
                {
                    if (f.FieldType != typeof(EffectList)) continue;
                    EffectList list = f.GetValue(c) as EffectList;
                    if (list == null || list.m_effectPrefabs == null || list.m_effectPrefabs.Length == 0) continue;

                    List<EffectList.EffectData> keep = new List<EffectList.EffectData>();
                    List<string> removed = new List<string>();
                    List<string> kept = new List<string>();
                    foreach (EffectList.EffectData effect in list.m_effectPrefabs)
                    {
                        string name = effect != null && effect.m_prefab ? effect.m_prefab.name : "<none>";
                        if (effect != null && effect.m_prefab && IsDonorEffect(name)) removed.Add(name);
                        else { keep.Add(effect); kept.Add(name); }
                    }

                    // Assign a new array rather than editing the existing one in place.
                    if (removed.Count > 0) list.m_effectPrefabs = keep.ToArray();
                    removedTotal += removed.Count;
                    logger.LogInfo("Duskwood effects [" + label + "] " + PathOf(clone.transform, c.transform) + "."
                        + c.GetType().Name + "." + f.Name
                        + ": removed [" + string.Join(", ", removed) + "], kept [" + string.Join(", ", kept) + "]");
                }
            }
            logger.LogInfo("Duskwood effects [" + label + "] total removed=" + removedTotal);
        }

        // ---------------------------------------------------------------
        // Diagnostics
        // ---------------------------------------------------------------

        private static void Dump(string label, GameObject prefab, ManualLogSource logger)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("=== DUMP " + label + " (" + prefab.name + ") ===");
                foreach (Transform t in prefab.GetComponentsInChildren<Transform>(true))
                {
                    sb.Append(PathOf(prefab.transform, t))
                      .Append(" active=").Append(t.gameObject.activeSelf)
                      .Append(" layer=").Append(t.gameObject.layer)
                      .Append(" lpos=").Append(t.localPosition)
                      .Append(" lrot=").Append(t.localEulerAngles)
                      .Append(" lscale=").Append(t.localScale);
                    foreach (Component c in t.GetComponents<Component>())
                    {
                        if (c is Transform) continue;
                        sb.Append(" [").Append(c.GetType().Name);
                        DescribeComponent(c, sb);
                        sb.Append(']');
                    }
                    sb.AppendLine();
                }
                logger.LogInfo(sb.ToString());
            }
            catch (Exception ex)
            {
                logger.LogWarning("Dump failed for " + label + ": " + ex.Message);
            }
        }

        private static void DescribeComponent(Component c, StringBuilder sb)
        {
            Rigidbody rb = c as Rigidbody;
            CapsuleCollider capsule = c as CapsuleCollider;
            BoxCollider box = c as BoxCollider;
            Collider collider = c as Collider;

            if (rb != null)
            {
                sb.Append(" mass=").Append(rb.mass)
                  .Append(" linearDamping=").Append(rb.linearDamping)
                  .Append(" angularDamping=").Append(rb.angularDamping)
                  .Append(" kinematic=").Append(rb.isKinematic)
                  .Append(" gravity=").Append(rb.useGravity)
                  .Append(" constraints=").Append(rb.constraints);
            }
            else if (capsule != null)
            {
                sb.Append(" enabled=").Append(capsule.enabled)
                  .Append(" trigger=").Append(capsule.isTrigger)
                  .Append(" dir=").Append(capsule.direction)
                  .Append(" radius=").Append(capsule.radius)
                  .Append(" height=").Append(capsule.height)
                  .Append(" center=").Append(capsule.center);
            }
            else if (box != null)
            {
                sb.Append(" enabled=").Append(box.enabled)
                  .Append(" trigger=").Append(box.isTrigger)
                  .Append(" size=").Append(box.size)
                  .Append(" center=").Append(box.center);
            }
            else if (collider != null)
            {
                sb.Append(" enabled=").Append(collider.enabled)
                  .Append(" trigger=").Append(collider.isTrigger)
                  .Append(" bounds=").Append(collider.bounds.size);
            }
            else if (c is TreeBase || c is TreeLog || c is Destructible || c is DropOnDestroyed)
            {
                foreach (FieldInfo f in c.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
                {
                    object value;
                    try { value = f.GetValue(c); }
                    catch { value = "<unreadable>"; }
                    sb.Append(' ').Append(f.Name).Append('=').Append(FormatValue(value));
                }
            }
        }

        private static string FormatValue(object value)
        {
            if (value == null) return "null";
            Transform transform = value as Transform;
            if (transform != null)
                return transform.name + "@" + transform.localPosition + "/" + transform.localEulerAngles;
            UnityEngine.Object unityObject = value as UnityEngine.Object;
            if (unityObject != null) return unityObject.name;
            DropTable table = value as DropTable;
            if (table != null)
                return "DropTable(drops=" + (table.m_drops == null ? 0 : table.m_drops.Count)
                    + ",min=" + table.m_dropMin + ",max=" + table.m_dropMax + ")";
            EffectList effects = value as EffectList;
            if (effects != null)
            {
                if (effects.m_effectPrefabs == null || effects.m_effectPrefabs.Length == 0) return "EffectList(0)";
                StringBuilder names = new StringBuilder("EffectList(").Append(effects.m_effectPrefabs.Length).Append(": ");
                for (int i = 0; i < effects.m_effectPrefabs.Length; i++)
                {
                    EffectList.EffectData entry = effects.m_effectPrefabs[i];
                    if (i > 0) names.Append(", ");
                    names.Append(entry != null && entry.m_prefab ? entry.m_prefab.name : "<none>");
                }
                return names.Append(')').ToString();
            }
            if (value is string) return (string)value;
            IEnumerable list = value as IEnumerable;
            if (list != null)
            {
                StringBuilder sb = new StringBuilder("[");
                int n = 0;
                foreach (object item in list)
                {
                    if (n++ >= 8) { sb.Append(", ..."); break; }
                    if (n > 1) sb.Append(", ");
                    sb.Append(FormatValue(item));
                }
                return sb.Append(']').ToString();
            }
            return value.ToString();
        }

        private static string PathOf(Transform root, Transform node)
        {
            if (node == root) return root.name;
            string path = node.name;
            for (Transform t = node.parent; t != null && t != root; t = t.parent)
                path = t.name + "/" + path;
            return root.name + "/" + path;
        }
    }
}