using HarmonyLib;
using KMod;
using PeterHan.PLib.Core;
using PeterHan.PLib.Options;

namespace PrinterceptorTweaks
{
    [ConfigFile("config.json", true)]
    [RestartRequired]
    public sealed class ModOptions
    {
        [Option("Require discovery", "Only print discovered seeds and critter families. Beetas are always available.")]
        public bool RequireDiscovery { get; set; }

        [Option("Automatically intercept charges", "Intercept available Printing Pod charges until the Printerceptor holds nine.")]
        public bool AutoIntercept { get; set; }

        public ModOptions() { RequireDiscovery = true; AutoIntercept = true; }
    }

    public sealed class Mod : UserMod2
    {
        internal static ModOptions Options = new ModOptions();

        public override void OnLoad(Harmony harmony)
        {
            PUtil.InitLibrary(false);
            new POptions().RegisterOptions(this, typeof(ModOptions));
            Options = POptions.ReadSettings<ModOptions>() ?? new ModOptions();
            base.OnLoad(harmony);
        }
    }
}
