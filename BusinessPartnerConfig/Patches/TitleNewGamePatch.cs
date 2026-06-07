using HarmonyLib;
using MBMScripts;
using System;

namespace BusinessPartnerConfig.Patches;

[HarmonyPatch(typeof(PlayerController), nameof(PlayerController.TitleNewGame))]
public class TitleNewGamePatch
{
    public static event Action? AfterTitleNewGameInitialized;

    public static void Postfix()
    {
        AfterTitleNewGameInitialized?.Invoke();
    }
}
