using HarmonyLib;
using MBMScripts;
using System;
using System.Collections.Generic;

namespace BusinessPartnerConfig.Patches;

public enum StateEnterTrigger
{
    EnterDay,
    EnterDayToNight,
    EnterNight,
    EnterNightToDay
}

[HarmonyPatch(typeof(PlayData), nameof(PlayData.UpdateTime))]
public class PlayDataUpdateTimePatch
{
    [HarmonyPrefix]
    public static void UpdateTimePrefix(PlayData __instance, out EDayState __state)
    {
        __state = __instance.DayState;
    }

    [HarmonyPatch(nameof(PlayData.UpdateTime))]
    [HarmonyPostfix]
    public static void UpdateTimePostfix(PlayData __instance, EDayState __state)
    {
        if (__state == __instance.DayState) return;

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

public static class EDayStateEventInjector
{
    private static readonly Dictionary<StateEnterTrigger, List<Action<PlayData>>> events = new();

    public static void Register(StateEnterTrigger trigger, Action<PlayData> action)
    {
        if (!events.TryGetValue(trigger, out var list))
        {
            list = new List<Action<PlayData>>();
            events[trigger] = list;
        }
        list.Add(action);
    }

    public static void Execute(StateEnterTrigger trigger, PlayData instance)
    {
        if (events.TryGetValue(trigger, out var list))
        {
            foreach (var action in list)
                action(instance);
        }
    }
}
