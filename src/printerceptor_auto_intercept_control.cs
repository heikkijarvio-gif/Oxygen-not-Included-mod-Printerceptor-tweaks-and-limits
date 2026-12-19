using HarmonyLib;
using KSerialization;

namespace PrinterceptorTweaks
{
    [SerializationConfig(MemberSerialization.OptIn)]
    public sealed class PrinterceptorAutoIntercept : KMonoBehaviour
    {
        [Serialize]
        private bool autoIntercept = true;

        private int refreshHandle;

        internal bool Enabled { get { return autoIntercept; } }

        protected override void OnSpawn()
        {
            base.OnSpawn();
            ChargeControl.Register(this);
            refreshHandle = Subscribe((int)GameHashes.RefreshUserMenu, RefreshMenu);
        }

        protected override void OnCleanUp()
        {
            ChargeControl.Unregister(this);
            Unsubscribe(ref refreshHandle);
            base.OnCleanUp();
        }

        private void RefreshMenu(object data)
        {
            if (Game.Instance == null || Game.Instance.userMenu == null)
                return;
            Game.Instance.userMenu.AddButton(gameObject, new KIconButtonMenu.ButtonInfo(
                "action_power", "Auto intercept: " + (autoIntercept ? "ON" : "OFF"),
                Toggle, tooltipText: "Toggle automatic interception for this Printerceptor."));
        }

        private void Toggle()
        {
            autoIntercept = !autoIntercept;
            if (Game.Instance != null && Game.Instance.userMenu != null)
                Game.Instance.userMenu.Refresh(gameObject);
        }
    }

    [HarmonyPatch(typeof(HijackedHeadquartersConfig), "DoPostConfigureComplete")]
    internal static class AddAutoInterceptControl
    {
        private static void Postfix(UnityEngine.GameObject go)
        {
            go.AddOrGet<PrinterceptorAutoIntercept>();
        }
    }
}
