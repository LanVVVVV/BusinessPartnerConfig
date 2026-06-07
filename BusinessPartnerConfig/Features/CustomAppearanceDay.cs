using BusinessPartnerConfig.ModConfig;
using BusinessPartnerConfig.Patches;
using MBMScripts;

namespace BusinessPartnerConfig.Features;

public static class CustomAppearanceDay
{
    public static void Register()
    {
        EDayStateEventInjector.Register(StateEnterTrigger.EnterNight, TriggerAppearance);
    }

    public static void TriggerAppearance(PlayData __instance)
    {
        if (GameManager.Instance.Dlc &&
            __instance.Days == ModSettingsDataRegister.RuneAppearanceDayData.GetValue &&
            !__instance.GetUpgradeFlag(EUpgradeType.UpgradeRune))
        {
            __instance.SetUpgradeFlag(EUpgradeType.UpgradeRune, flag: true);
        }
    }
}