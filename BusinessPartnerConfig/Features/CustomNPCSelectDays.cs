using BusinessPartnerConfig.ModConfig;
using BusinessPartnerConfig.Patches;
using MBMScripts;
using System;
using System.Linq;

namespace BusinessPartnerConfig.Features;

public static class CustomNPCSelectDays
{
    private static readonly EUpgradeType[] NpcUpgradeCache =
        [ 
        EUpgradeType.UpgradeFlora, 
        EUpgradeType.UpgradeNiel, 
        EUpgradeType.UpgradeSenaLena, 
        EUpgradeType.UpgradeBarbara 
        ];

    public static void Register()
    {
        EDayStateEventInjector.Register(StateEnterTrigger.EnterDay, TriggerNPCSelection);
        TitleNewGamePatch.AfterTitleNewGameInitialized += NewGameInitialize;
    }

    public static void NewGameInitialize()
    {
        if (ModSettingsDataRegister.BusinessPartnerSelectModeData.Index == (int)BusinessPartnerModeOptions.OnlySelectDay) 
            return;

        var playerData = GameManager.Instance.PlayerData;
        var optionValues = ModSettingsDataRegister.BusinessPartnerUnlockedStartData.OptionValues;

        bool all = ModSettingsDataRegister.BusinessPartnerSelectModeData.Index == (int)BusinessPartnerModeOptions.UnlockAll;

        if (all || optionValues[(int)BusinessPartnerUnlockedOptions.Flora])
        {
            playerData.SetUpgradeFlag(EUpgradeType.UpgradeFlora, true);
            playerData.SetAchievement(EAchievement.A000066, 1, false, true);
        }

        if (all || optionValues[(int)BusinessPartnerUnlockedOptions.Niel])
        {
            playerData.SetUpgradeFlag(EUpgradeType.UpgradeNiel, true);
            playerData.SetAchievement(EAchievement.A000067, 1, false, true);
        }

        if (all || optionValues[(int)BusinessPartnerUnlockedOptions.SenaLena])
        {
            playerData.SetUpgradeFlag(EUpgradeType.UpgradeSenaLena, true);
            playerData.SetBuildList();
            playerData.SetAchievement(EAchievement.A000068, 1, false, true);
        }

        if (all || optionValues[(int)BusinessPartnerUnlockedOptions.Barbara])
        {
            playerData.SetUpgradeFlag(EUpgradeType.UpgradeBarbara, true);
            playerData.SetAchievement(EAchievement.A000073, 1, false, true);
        }
    }

    public static void TriggerNPCSelection(PlayData __instance)
    {
        int selectNpcNumModSettingsData = ModSettingsDataRegister.NPCSelectDays.Count(n => n == __instance.Days);
        if (selectNpcNumModSettingsData == 0) return;

        int unselectedNpcNum = GetUnselectedNpcCount(__instance);

        InteractionSelectNpcPatch.SelectNpcNum = Math.Min(selectNpcNumModSettingsData, unselectedNpcNum);

        __instance.SetGameEventFlag(EGameEvent.Tutorial_SelectNPC, true);
    }

    private static int GetUnselectedNpcCount(PlayData instance)
    {
        int count = 0;
        foreach (var upgrade in NpcUpgradeCache)
        {
            if (!instance.GetUpgradeFlag(upgrade))
                count++;
        }
        return count;
    }
}