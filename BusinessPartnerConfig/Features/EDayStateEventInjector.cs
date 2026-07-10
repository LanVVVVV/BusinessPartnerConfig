using MBMScripts;
using System;
using System.Collections.Generic;

namespace BusinessPartnerConfig.Features;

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

public enum StateEnterTrigger
{
    EnterDay,
    EnterDayToNight,
    EnterNight,
    EnterNightToDay
}
