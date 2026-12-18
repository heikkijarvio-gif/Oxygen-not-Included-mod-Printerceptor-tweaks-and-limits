using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UI;

namespace PrinterceptorTweaks
{
    internal static class ChargeControl
    {
        internal const int Capacity = 9;
        internal const int PrintCost = 3;
        private static readonly HashSet<HijackedHeadquarters.Instance> Active =
            new HashSet<HijackedHeadquarters.Instance>();
        internal static bool AutoIntercepting;

        internal static int Count(HijackedHeadquarters.Instance instance)
        {
            return instance.sm.interceptCharges.Get(instance);
        }

        internal static bool CanIntercept(HijackedHeadquarters.Instance instance)
        {
            return instance != null && instance.gameObject != null &&
                ImmigrantScreen.instance != null && Immigration.Instance != null && Immigration.Instance.ImmigrantsAvailable &&
                instance.sm.passcodeUnlocked.Get(instance) &&
                HijackedHeadquarters.IsOperational(instance) && Count(instance) < Capacity;
        }

        internal static void Register(HijackedHeadquarters.Instance instance) { Active.Add(instance); }
        internal static void Unregister(HijackedHeadquarters.Instance instance) { Active.Remove(instance); }

        internal static void Tick()
        {
            if (AutoIntercepting || Immigration.Instance == null ||
                !Immigration.Instance.ImmigrantsAvailable)
                return;

            foreach (var instance in Active.ToArray())
            {
                if (!CanIntercept(instance))
                    continue;
                var control = instance.GetComponent<PrinterceptorAutoIntercept>();
                if (control == null || !control.Enabled)
                    continue;
                try
                {
                    AutoIntercepting = true;
                    int before = Count(instance);
                    instance.Intercept();
                    int after = Count(instance);
                    if (after > before)
                    {
                        var notification = new Notification(
                            "Printerceptor intercepted a printer charge. (" + after + "/9)",
                            NotificationType.Neutral, click_focus: instance.gameObject.transform);
                        notification.playSound = false;
                        instance.gameObject.AddOrGet<Notifier>().Add(notification, "");
                    }
                }
                finally
                {
                    AutoIntercepting = false;
                }
                break;
            }
        }

        internal static void SelectAfterIntercept(SelectTool tool, KSelectable selectable, bool force)
        {
            if (!AutoIntercepting)
                tool.Select(selectable, force);
        }

        internal static int RemainingAfterPrint(HijackedHeadquarters.Instance instance)
        {
            return Math.Max(0, Count(instance) - PrintCost);
        }
    }

    [HarmonyPatch(typeof(HijackedHeadquarters.Instance), "StartSM")]
    internal static class RegisterPrinterceptor
    {
        private static void Postfix(HijackedHeadquarters.Instance __instance)
        {
            ChargeControl.Register(__instance);
        }
    }

    [HarmonyPatch(typeof(HijackedHeadquarters.Instance), "StopSM")]
    internal static class UnregisterPrinterceptor
    {
        private static void Prefix(HijackedHeadquarters.Instance __instance)
        {
            ChargeControl.Unregister(__instance);
        }
    }

    [HarmonyPatch(typeof(Immigration), "Sim200ms")]
    internal static class AutomaticInterception
    {
        private static void Postfix() { ChargeControl.Tick(); }
    }

    [HarmonyPatch(typeof(HijackedHeadquarters.Instance), "Intercept")]
    internal static class InterceptionPatch
    {
        private static bool Prefix(HijackedHeadquarters.Instance __instance)
        {
            return ChargeControl.CanIntercept(__instance);
        }

        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            var select = AccessTools.Method(typeof(SelectTool), "Select",
                new[] { typeof(KSelectable), typeof(bool) });
            var replacement = AccessTools.Method(typeof(ChargeControl), "SelectAfterIntercept");
            foreach (var instruction in code)
                if (instruction.Calls(select))
                {
                    instruction.opcode = OpCodes.Call;
                    instruction.operand = replacement;
                }
            return code;
        }
    }

    [HarmonyPatch(typeof(HijackedHeadquarters.Instance), "PrintSelectedEntity")]
    internal static class PreserveUnusedCharges
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            var code = instructions.ToList();
            // The first Set clears the interception counter in the unmodified game.
            for (int i = 4; i < code.Count; i++)
            {
                if ((code[i].opcode != OpCodes.Call && code[i].opcode != OpCodes.Callvirt) || code[i].operand == null ||
                    !(code[i].operand is MethodInfo) || ((MethodInfo)code[i].operand).Name != "Set" ||
                    code[i - 4].opcode != OpCodes.Ldc_I4_0 ||
                    code[i - 3].opcode != OpCodes.Ldarg_0)
                    continue;
                code[i - 4].opcode = OpCodes.Ldarg_0;
                code.Insert(i - 3, new CodeInstruction(OpCodes.Call,
                    AccessTools.Method(typeof(ChargeControl), "RemainingAfterPrint")));
                break;
            }
            return code;
        }
    }

    [HarmonyPatch(typeof(PrinterceptorSideScreen), "RefreshDisplay")]
    internal static class ChargeDisplay
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (var instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldc_I4_3)
                    instruction.opcode = OpCodes.Ldc_I4_S;
                else
                {
                    yield return instruction;
                    continue;
                }
                instruction.operand = (sbyte)ChargeControl.Capacity;
                yield return instruction;
            }
        }

        private static void Postfix(HijackedHeadquarters.Instance ___target,
            GameObject[] ___progressIndicators)
        {
            if (___target == null || ___progressIndicators == null)
                return;
            int count = ChargeControl.Count(___target);
            for (int i = 0; i < ___progressIndicators.Length; i++)
            {
                var image = ___progressIndicators[i].GetComponentInChildren<Image>();
                if (image != null)
                    image.color = Color.Lerp(Color.gray, Color.white,
                        Mathf.Clamp01((count - i * 3) / 3f));
            }
        }
    }

    [HarmonyPatch(typeof(HijackedHeadquarters.Instance), "UpdateMeter")]
    internal static class WorldChargeMeter
    {
        private static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
        {
            foreach (var instruction in instructions)
            {
                if (instruction.opcode == OpCodes.Ldc_R4 && (float)instruction.operand == 3f)
                    instruction.operand = (float)ChargeControl.Capacity;
                yield return instruction;
            }
        }
    }
}
