using BusinessPartnerConfig.ModConfig;
using HarmonyLib;
using MBMScripts;
using System;
using System.Linq;

namespace BusinessPartnerConfig.Patches;

[HarmonyPatch(typeof(PlayData))]
public class PlayDataPatch
{
    //Allow proper achievement points acquisition when initializing a new save.
    [HarmonyPatch(nameof(PlayData.AchievementPoint), MethodType.Setter)]
    [HarmonyPrefix]
    public static bool AchievementPointPrefix(int value)
    {
        if (value == 0 && !GameManager.Instance.PlayerData.GetGameEventFlag(EGameEvent.SavePoint_10000000))
            return false;
        return true;
    }


    [HarmonyPatch(nameof(PlayData.UpdateTime))]
    [HarmonyPrefix]
    public static void UpdateTimePrefix(PlayData __instance, float deltaTime, out bool __state)
    {
        __instance.PlayTime += (double)deltaTime;

        if (__instance.DayState == EDayState.NightToDay &&
            ModSettingsDataRegister.NPCSelectDays.Contains(__instance.Days) &&
            __instance.DayGauge >= GameManager.ConfigData.TimeRequiredForMarketToCome / GameManager.ConfigData.SecondsOfDay)
        {
            __state = true;
        }
        else __state = false;
        __instance.PlayTime -= (double)deltaTime;
    }

    [HarmonyPatch(nameof(PlayData.UpdateTime))]
    [HarmonyPostfix]
    public static void UpdateTimePostfix(PlayData __instance, bool __state)
    {
        if (!__state) return;
        int selectNpcNumModSettingsData = ModSettingsDataRegister.NPCSelectDays.Count(n => n == __instance.Days);
        int unselectedNpcNum = 4;
        if (__instance.GetUpgradeFlag(EUpgradeType.UpgradeFlora)) unselectedNpcNum--;
        if (__instance.GetUpgradeFlag(EUpgradeType.UpgradeNiel)) unselectedNpcNum--;
        if (__instance.GetUpgradeFlag(EUpgradeType.UpgradeSenaLena)) unselectedNpcNum--;
        if (__instance.GetUpgradeFlag(EUpgradeType.UpgradeBarbara)) unselectedNpcNum--;
        InteractionSelectNpcPatch.SelectNpcNum = Math.Min(selectNpcNumModSettingsData, unselectedNpcNum);
        __instance.SetGameEventFlag(EGameEvent.Tutorial_SelectNPC, true);
    }

    [HarmonyPatch(nameof(PlayData.SetGameEventFlag))]
    [HarmonyPrefix]
    public static bool SetGameEventFlagPrefix(PlayData __instance, ref EGameEvent gameEvent, ref bool flag)
    {
        if (gameEvent == EGameEvent.Tutorial_SelectNPC && flag == true &&
            !ModSettingsDataRegister.NPCSelectDays.Contains(__instance.Days)) return false;
        return true;
    }
}
