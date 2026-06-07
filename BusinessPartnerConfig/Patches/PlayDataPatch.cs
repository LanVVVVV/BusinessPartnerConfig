using BusinessPartnerConfig.ModConfig;
using HarmonyLib;
using MBMScripts;
using System;
using System.Linq;

namespace BusinessPartnerConfig.Patches;

[HarmonyPatch(typeof(PlayData))]
public class PlayDataPatch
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

    #region Intercept SetGameEventFlag
    [HarmonyPatch(nameof(PlayData.SetGameEventFlag))]
    [HarmonyPrefix]
    public static bool SetGameEventFlagPrefix(PlayData __instance, EGameEvent gameEvent)
    {
        return !(gameEvent == EGameEvent.Tutorial_SelectNPC &&
            !ModSettingsDataRegister.NPCSelectDays.Contains(__instance.Days));
    }
    #endregion

    #region NightToDay to Day
    [HarmonyPatch(nameof(PlayData.UpdateTime))]
    [HarmonyPrefix]
    public static void UpdateTimePrefix(PlayData __instance, out EDayState __state)
    {
        __state = __instance.DayState;
    }

    public static readonly EUpgradeType[] NpcUpgradeCache =
    [
        EUpgradeType.UpgradeFlora,
        EUpgradeType.UpgradeNiel,
        EUpgradeType.UpgradeSenaLena,
        EUpgradeType.UpgradeBarbara
    ];

    public static int GetUnselectedNpcCount(PlayData instance)
    {
        int count = 0;
        foreach (var upgrade in NpcUpgradeCache)
        {
            if (!instance.GetUpgradeFlag(upgrade))
                count++;
        }
        return count;
    }

    [HarmonyPatch(nameof(PlayData.UpdateTime))]
    [HarmonyPostfix]
    public static void UpdateTimePostfix(PlayData __instance, EDayState __state)
    {
        if (__state == EDayState.NightToDay && __instance.DayState == EDayState.Day)
        {
            int selectNpcNumModSettingsData = ModSettingsDataRegister.NPCSelectDays.Count(n => n == __instance.Days);
            if (selectNpcNumModSettingsData == 0) return;

            int unselectedNpcNum = GetUnselectedNpcCount(__instance);

            InteractionSelectNpcPatch.SelectNpcNum = Math.Min(selectNpcNumModSettingsData, unselectedNpcNum);

            __instance.SetGameEventFlag(EGameEvent.Tutorial_SelectNPC, true);
        }
    }
    #endregion
}
