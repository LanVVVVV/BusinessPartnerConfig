using BusinessPartnerConfig.Features;
using HarmonyLib;
using MBMScripts;

namespace BusinessPartnerConfig.Patches;

[HarmonyPatch(typeof(PlayData))]
public class PlayDataUpdateTimePatch
{
    public static EDayState OldDayState { get; set; }

    [HarmonyPatch(nameof(PlayData.UpdateTime))]
    [HarmonyPrefix]
    public static void UpdateTimePrefix(PlayData __instance)
    {
        OldDayState = __instance.DayState;
    }

    [HarmonyPatch(nameof(PlayData.UpdateTime))]
    [HarmonyPostfix]
    public static void UpdateTimePostfix(PlayData __instance)
    {
        if (OldDayState == __instance.DayState) 
            return;

        switch (__instance.DayState)
        {
            case EDayState.Day:
                EDayStateEventInjector.Execute(StateEnterTrigger.EnterDay, __instance);
                break;
            case EDayState.DayToNight:
                EDayStateEventInjector.Execute(StateEnterTrigger.EnterDayToNight, __instance);
                break;
            case EDayState.Night:
                EDayStateEventInjector.Execute(StateEnterTrigger.EnterNight, __instance);
                break;
            case EDayState.NightToDay:
                EDayStateEventInjector.Execute(StateEnterTrigger.EnterNightToDay, __instance);
                break;
        }
    }
}
