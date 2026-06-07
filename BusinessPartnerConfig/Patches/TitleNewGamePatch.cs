using BusinessPartnerConfig.ModConfig;
using HarmonyLib;
using MBMScripts;

namespace BusinessPartnerConfig.Patches;

[HarmonyPatch(typeof(PlayerController), nameof(PlayerController.TitleNewGame))]
public class TitleNewGamePatch
{
    public static void Postfix()
    {
        if (ModSettingsDataRegister.BusinessPartnerSelectModeData.Index == (int)BusinessPartnerModeOptions.OnlySelectDay) return;

        var playerData = GameManager.Instance.PlayerData;
        var optionValues = ModSettingsDataRegister.BusinessPartnerUnlockedStartData.OptionValues;

        bool all = ModSettingsDataRegister.BusinessPartnerSelectModeData.Index == (int)BusinessPartnerModeOptions.UnlockAll;

        if (all || optionValues[(int)BusinessPartnerUnlockedOptions.Flora])
        {
            playerData.SetUpgradeFlag(EUpgradeType.UpgradeFlora, true);
            playerData.SetAchievement(EAchievement.A000066, 1, false, true);
        }

        if(all || optionValues[(int)BusinessPartnerUnlockedOptions.Niel])
        {
            playerData.SetUpgradeFlag(EUpgradeType.UpgradeNiel, true);
            playerData.SetAchievement(EAchievement.A000067, 1, false, true);
        }

        if(all || optionValues[(int)BusinessPartnerUnlockedOptions.SenaLena])
        {
            playerData.SetUpgradeFlag(EUpgradeType.UpgradeSenaLena, true);
            playerData.SetBuildList();
            playerData.SetAchievement(EAchievement.A000068, 1, false, true);
        }

        if(all || optionValues[(int)BusinessPartnerUnlockedOptions.Barbara])
        {
            playerData.SetUpgradeFlag(EUpgradeType.UpgradeBarbara, true);
            playerData.SetAchievement(EAchievement.A000073, 1, false, true);
        }
    }
}
