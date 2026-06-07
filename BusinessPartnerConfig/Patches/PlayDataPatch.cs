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
        return !(gameEvent == EGameEvent.Tutorial_SelectNPC &&
            !ModSettingsDataRegister.NPCSelectDays.Contains(__instance.Days));
    }

    [HarmonyPatch(nameof(PlayData.SetUpgradeFlag))]
    [HarmonyPrefix]
    public static bool SetUpgradeFlagPrefix(PlayData __instance, EUpgradeType upgradeTypeFlag)
    {
        return !(upgradeTypeFlag == EUpgradeType.UpgradeRune &&
            __instance.Days != ModSettingsDataRegister.RuneAppearanceDayData.GetValue);
    }
    #endregion
}