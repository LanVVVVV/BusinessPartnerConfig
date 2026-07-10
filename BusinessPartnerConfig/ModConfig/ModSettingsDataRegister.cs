using MBM.ModLoader.Settings;
using System.Collections.Generic;
using System.Linq;

namespace BusinessPartnerConfig.ModConfig;

public enum BusinessPartnerModeOptions
{
    OnlySelectDay,
    UnlockAll,
    UnlockStart,
}

public enum BusinessPartnerUnlockedOptions
{
    Flora,
    Niel,
    SenaLena,
    Barbara
}

public static class ModSettingsDataRegister
{
    #region NPCSelect
    private static readonly int[] npcSelectDays = [11, 16, 21, 26];

    private static readonly string[] businessPartnerModeOptionsKey = ["Option_OnlySelectDay", "Option_UnlockAll", "Option_UnlockStart"];

    private static readonly string[] businessPartnerUnlockedOptionsKey = ["#Flora", "#Niel", "#SenaLena", "#Barbara"];

    private static readonly string[] businessPartnerSelectDayNames = [
        "Business Partner Select Day1",
        "Business Partner Select Day2",
        "Business Partner Select Day3",
        "Business Partner Select Day4"];

    public static int[] NPCSelectDays
    {
        get
        {
            if (BusinessPartnerSelectModeData.Index == (int)BusinessPartnerModeOptions.OnlySelectDay)
            {
                return npcSelectDays;
            }
            int length = BusinessPartnerUnlockedStartData.OptionValues.Count(n => !n);
            return npcSelectDays.Take(length).ToArray();
        }
    }
    #endregion

    #region ModSettingsDataList
    public static List<ModSettingsData> All { get; set; } = [];

    public static readonly ModSettingsDataDropdown BusinessPartnerSelectModeData = new(
        "Business Partner Select Mode",
        businessPartnerModeOptionsKey,
        "Config_BusinessPartnerSelectMode");


    public static readonly ModSettingsDataCheckboxGroup BusinessPartnerUnlockedStartData = new(
        "Business Partner Unlocked Start",
        businessPartnerUnlockedOptionsKey,
        "Config_BusinessPartnerUnlockedStart");


    public static readonly ModSettingsDataIntInArray BusinessPartnerSelectDay1Data = new(
        businessPartnerSelectDayNames[0],
        npcSelectDays,
        0,
        "Config_BusinessPartnerSelectDay");


    public static readonly ModSettingsDataIntInArray BusinessPartnerSelectDay2Data = new(
        businessPartnerSelectDayNames[1],
        npcSelectDays,
        1,
        "Config_BusinessPartnerSelectDay");


    public static readonly ModSettingsDataIntInArray BusinessPartnerSelectDay3Data = new(
        businessPartnerSelectDayNames[2],
        npcSelectDays,
        2,
        "Config_BusinessPartnerSelectDay");


    public static readonly ModSettingsDataIntInArray BusinessPartnerSelectDay4Data = new(
        businessPartnerSelectDayNames[3],
        npcSelectDays,
        3,
        "Config_BusinessPartnerSelectDay");

    public static readonly ModSettingsDataInt RuneAppearanceDayData = new(
        "Rune Appearance Day",
        6,
        "Config_RuneAppearanceDay"
    );
    #endregion

    #region Visible
    public static Dictionary<string, string[]> DicVisible { get; } = new Dictionary<string, string[]>
    {
                { ((int)BusinessPartnerModeOptions.OnlySelectDay).ToString(), new[] { "SelectDay1", "SelectDay2", "SelectDay3", "SelectDay4" } },
                { ((int)BusinessPartnerModeOptions.UnlockStart).ToString(), new[] { "UnlockedStart" } }
    };

    public static void SetVisible()
    {
        ModSettings.SetVisibleWhen(
            ModEntry.ModName,
            BusinessPartnerSelectModeData.Name,
            DicVisible);
    }

    public static void SetVisibleBusinessPartnerUnlockedStartData(ModSettingsDataCheckboxGroup businessPartnerUnlockedStartData)
    {
        string[] selectDays = new string[businessPartnerUnlockedStartData.OptionValues.Count(n => n == false) + 1];

        selectDays[0] = "UnlockedStart";
        for (int i = 1; i < selectDays.Length; i++)
        {
            selectDays[i] = "SelectDay" + i.ToString();
        }

        DicVisible[((int)BusinessPartnerModeOptions.UnlockStart).ToString()] = selectDays;

        SetVisible();

        // Refresh UI Panel
        ModSettings.Set(ModEntry.ModName, BusinessPartnerSelectModeData.Name, BusinessPartnerSelectModeData.Index);

    }
    #endregion

    public static void RegisterEvents()
    {
        BusinessPartnerUnlockedStartData.OnModSettingsChange += SetVisibleBusinessPartnerUnlockedStartData;
    }
}
