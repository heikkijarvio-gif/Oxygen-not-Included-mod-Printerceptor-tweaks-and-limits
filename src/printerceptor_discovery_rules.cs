using System.Collections.Generic;
using UnityEngine;

namespace PrinterceptorTweaks
{
    internal static class DiscoveryRules
    {
        private static readonly Tag Beeta = "BeeBaby";
        private static Dictionary<Tag, List<Tag>> families;

        internal static bool CanPrint(Tag item)
        {
            if (!Mod.Options.RequireDiscovery || item == Beeta)
                return true;

            var discoveries = DiscoveredResources.Instance;
            if (discoveries == null)
                return false;

            EnsureFamilies();
            List<Tag> family;
            if (families != null && families.TryGetValue(item, out family))
            {
                foreach (var tag in family)
                    if (discoveries.IsDiscovered(tag))
                        return true;
                return false;
            }

            return discoveries.IsDiscovered(item);
        }

        private static void EnsureFamilies()
        {
            if (families != null)
                return;
            var result = new Dictionary<Tag, List<Tag>>();
            var groups = EggCrackerConfig.EggsBySpecies;
            if (groups == null || groups.Count == 0)
            {
                families = result;
                return;
            }
            foreach (var group in groups.Values)
            {
                var members = new List<Tag>();
                foreach (var egg in group)
                {
                    members.Add(egg.id);
                    var prefab = Assets.TryGetPrefab(egg.id);
                    if (prefab != null)
                    {
                        var def = prefab.GetDef<IncubationMonitor.Def>();
                        if (def != null)
                            members.Add(def.spawnedCreature);
                    }
                }
                foreach (var egg in group)
                    if (egg.isBaseMorph)
                        result[egg.id] = members;
            }
            families = result;
        }
    }
}
