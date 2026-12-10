using Mods.BattletechUCU.Coop;

namespace Mods.BattletechUCU.CampaignCoop
{
    /// <summary>
    /// ModTek entry point (mod.json DLLEntryPoint). Switches on Campaign co-op. The co-op itself is BattletechUCU Shared's
    /// core (src\Coop in Shared, compiled into this DLL): with CareerCoop installed too, whichever loads first runs the
    /// core for both modes and the other only adds its mode, so nothing is patched twice.
    /// </summary>
    public static class Main
    {
        public static void Init(string modDirectory, string settingsJson) =>
            CoopCore.Start("Mods.BattletechUCU.CampaignCoop", modDirectory, settingsJson, CoopMode.Campaign);
    }
}
