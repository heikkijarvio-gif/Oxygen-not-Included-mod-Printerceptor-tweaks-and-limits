using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace PrinterceptorTweaks
{
    internal static class DiscoveryDisplay
    {
        internal static void Refresh(Tag id, Dictionary<Tag, MultiToggle> buttons, Material desaturated)
        {
            MultiToggle button;
            if (buttons == null || !buttons.TryGetValue(id, out button) || button == null)
                return;
            var refs = button.GetComponent<HierarchyReferences>();
            if (refs == null)
                return;
            var icon = refs.GetReference<Image>("FGIcon");
            if (DiscoveryRules.CanPrint(id))
            {
                if (icon != null && icon.color == Color.gray)
                    icon.color = Color.white;
                if (icon != null && desaturated != null && icon.material == desaturated)
                    icon.material = null;
                return;
            }
            if (icon != null)
                icon.color = Color.gray;
            if (icon != null && desaturated != null)
                icon.material = desaturated;
            var label = refs.GetReference<LocText>("CostLabel");
            if (label != null)
                label.text = "not yet discovered";
        }
    }

    [HarmonyPatch(typeof(PrinterceptorScreen), "SpawnOptionButton")]
    internal static class SpawnDiscoveryDisplay
    {
        private static void Postfix(Tag __0, Dictionary<Tag, MultiToggle> ___optionButtons,
            Material ___desatUIMaterial)
        {
            DiscoveryDisplay.Refresh(__0, ___optionButtons, ___desatUIMaterial);
        }
    }

    [HarmonyPatch(typeof(PrinterceptorScreen), "RefreshOptionButton")]
    internal static class RefreshDiscoveryDisplay
    {
        private static void Postfix(Tag __0, Dictionary<Tag, MultiToggle> ___optionButtons,
            Material ___desatUIMaterial)
        {
            DiscoveryDisplay.Refresh(__0, ___optionButtons, ___desatUIMaterial);
        }
    }

    [HarmonyPatch(typeof(PrinterceptorScreen), "SelectEntity")]
    internal static class SelectedDiscoveryDisplay
    {
        private static void Postfix(PrinterceptorScreen __instance, KButton ___printButton,
            LocText ___selectedCostLabel)
        {
            if (!DiscoveryRules.CanPrint(__instance.selectedEntityTag))
            {
                ___printButton.isInteractable = false;
                ___selectedCostLabel.text = "not yet discovered";
                ___printButton.GetComponent<ToolTip>().SetSimpleTooltip("not yet discovered");
            }
        }
    }

    [HarmonyPatch(typeof(HijackedHeadquarters.Instance), "CanAffordSelectedEntity")]
    internal static class PreventUndiscoveredPrinting
    {
        private static void Postfix(ref bool __result)
        {
            if (__result && PrinterceptorScreen.Instance != null)
                __result = DiscoveryRules.CanPrint(PrinterceptorScreen.Instance.selectedEntityTag);
        }
    }
}
