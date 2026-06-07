using BusinessPartnerConfig.Features;
using BusinessPartnerConfig.ModConfig;
using BusinessPartnerConfig.Properties;
using MBM.ModLoader.Core;
using UnityEngine;

namespace BusinessPartnerConfig;

public sealed class ModEntry
{
    internal const string ModName = "BusinessPartnerConfig";

    public static void Load()
    {
        ModSettingsRegister();
        ModSettingsInitialize();
        ModSettingsVisible();

        CustomNPCSelectDays.Register();
        CustomAppearanceDay.Register();

        Localization.OnLanguageChanged += OnLanguageChanged;
        Log("BusinessPartnerConfig Mod loaded!");
    }

    internal static void Log(string msg) => Debug.Log($"[BPC] {msg}");

    internal static void Log(string[] msg) => Debug.Log($"[BPC] [{string.Join(", ", msg)}]");

    internal static void Log(bool[] msg) => Debug.Log($"[BPC] [{string.Join(", ", msg)}]");

    internal static void Log(int[] msg) => Debug.Log($"[BPC] [{string.Join(", ", msg)}]");

    private static void ModSettingsRegister()
    {
        ModSettingsDataRegister.BusinessPartnerSelectModeData.Register("BPSelect");

        ModSettingsDataRegister.BusinessPartnerUnlockedStartData.Register("BPSelect", "UnlockedStart");

        ModSettingsDataRegister.BusinessPartnerSelectDay1Data.Register("BPSelect", "SelectDay1");
        ModSettingsDataRegister.BusinessPartnerSelectDay2Data.Register("BPSelect", "SelectDay2");
        ModSettingsDataRegister.BusinessPartnerSelectDay3Data.Register("BPSelect", "SelectDay3");
        ModSettingsDataRegister.BusinessPartnerSelectDay4Data.Register("BPSelect", "SelectDay4");

        ModSettingsDataRegister.RuneAppearanceDayData.Register();
    }

    private static void ModSettingsInitialize()
    {
        foreach(ModSettingsData modSetting in ModSettingsDataRegister.All)
        {
            modSetting.Initialize();
            modSetting.ModSettingsOnChanged();
        }

        ModSettingsDataRegister.RegisterEvents();
    }

    private static void ModSettingsVisible()
    {
        ModSettingsDataRegister.SetVisible();
    }

    private static void OnLanguageChanged(string langCode)
    {
        Strings.Culture = Localization.CurrentCulture;

        foreach(ModSettingsData modSetting in ModSettingsDataRegister.All)
        {
            modSetting.OnLanguageChanged();
        }

        Log($"language changed: {langCode}");
    }
}