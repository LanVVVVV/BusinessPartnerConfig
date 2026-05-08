using HarmonyLib;
using MBMScripts;

namespace BusinessPartnerConfig.Patches;

[HarmonyPatch(typeof(InteractionSelectNpc))]
public class InteractionSelectNpcPatch
{
    public static int SelectNpcNum { get; set; }

    [HarmonyPatch(nameof(InteractionSelectNpc.Flora))]
    [HarmonyPrefix]
    public static bool FloraPrefix()
    {
        if ( SelectNpcNum == 1 ) return true;
        GameManager.Instance.PlayerData.SetUpgradeFlag(EUpgradeType.UpgradeFlora, true);
        GameManager.Instance.PlayerData.SetAchievement(EAchievement.A000066, 1, true, true);
        SelectNpcNum--;
        return false;
    }

    [HarmonyPatch(nameof(InteractionSelectNpc.Niel))]
    [HarmonyPrefix]
    public static bool NielPrefix()
    {
        if (SelectNpcNum == 1) return true;

        GameManager.Instance.PlayerData.SetUpgradeFlag(EUpgradeType.UpgradeNiel, true);
        GameManager.Instance.PlayerData.SetAchievement(EAchievement.A000067, 1, true, true);
        SelectNpcNum--;

        return false;
    }

    [HarmonyPatch(nameof(InteractionSelectNpc.SenaLena))]
    [HarmonyPrefix]
    public static bool SenaLenaPrefix()
    {
        if (SelectNpcNum == 1) return true;

        GameManager.Instance.PlayerData.SetUpgradeFlag(EUpgradeType.UpgradeSenaLena, true);
        GameManager.Instance.PlayerData.SetBuildList();
        GameManager.Instance.PlayerData.SetAchievement(EAchievement.A000068, 1, true, true);
        SelectNpcNum--;

        return false;
    }

    [HarmonyPatch(nameof(InteractionSelectNpc.Barbara))]
    [HarmonyPrefix]
    public static bool BarbaraPrefix()
    {
        if (SelectNpcNum == 1) return true;

        GameManager.Instance.PlayerData.SetUpgradeFlag(EUpgradeType.UpgradeBarbara, true);
        GameManager.Instance.PlayerData.SetAchievement(EAchievement.A000073, 1, true, true);
        SelectNpcNum--;

        return false;
    }
}
