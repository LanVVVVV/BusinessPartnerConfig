using BusinessPartnerConfig.ModConfig;
using HarmonyLib;
using MBMScripts;
using System.Linq;

namespace BusinessPartnerConfig.Patches;

[HarmonyPatch(typeof(PlayData))]
public static class PlayDataPatch
{
    #region new save achievement points
    //Allow proper achievement points acquisition when initializing a new save.
    [HarmonyPatch(nameof(PlayData.AchievementPoint), MethodType.Setter)]
    [HarmonyPrefix]
    public static bool AchievementPointPrefix(int value)
    {
        if (value == 0 && !GameManager.Instance.PlayerData.GetGameEventFlag(EGameEvent.SavePoint_10000000))
            return false;
        return true;
    }
    #endregion

    #region Intercept Flag
    [HarmonyPatch(nameof(PlayData.SetGameEventFlag))]
    [HarmonyPrefix]
    public static bool SetGameEventFlagPrefix(PlayData __instance, EGameEvent gameEvent)
    {
        if (gameEvent != EGameEvent.Tutorial_SelectNPC)
            return true;

        if (ModSettingsDataRegister.NPCSelectDays.Contains(__instance.Days))
            return true;

        if (PlayDataUpdateTimePatch.OldDayState == EDayState.NightToDay &&
            __instance.DayState == EDayState.Day)
            return false;

        return true;
    }

    [HarmonyPatch(nameof(PlayData.SetUpgradeFlag))]
    [HarmonyPrefix]
    public static bool SetUpgradeFlagPrefix(PlayData __instance, EUpgradeType upgradeTypeFlag)
    {
        if (upgradeTypeFlag != EUpgradeType.UpgradeRune)
            return true;

        if (__instance.Days == ModSettingsDataRegister.RuneAppearanceDayData.GetValue)
            return true;

        if (PlayDataUpdateTimePatch.OldDayState == EDayState.DayToNight &&
            __instance.DayState == EDayState.Night)
            return false;

        return true;
    }
    #endregion
}