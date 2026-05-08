using BusinessPartnerConfig.ModConfig;
using BusinessPartnerConfig.Properties;
using MBM.ModLoader.Core;
using MBM.ModLoader.Settings;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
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
        Localization.OnLanguageChanged += OnLanguageChanged;

        Log("BusinessPartnerConfig Mod loaded!");
    }

    internal static void Log(string msg) => Debug.Log($"[BPC] {msg}");

    internal static void Log(string[] msg) => Debug.Log($"[BPC] [{string.Join(", ", msg)}]");

    internal static void Log(bool[] msg) => Debug.Log($"[BPC] [{string.Join(", ", msg)}]");

    internal static void Log(int[] msg) => Debug.Log($"[BPC] [{string.Join(", ", msg)}]");

    private static void ModSettingsRegister()
    {
        ModSettingsDateRegister.BusinessPartnerSelectModeDate.Register("BPSelect");

        ModSettingsDateRegister.BusinessPartnerUnlockedStart.Register("BPSelect", "UnlockedStart");

        ModSettingsDateRegister.BusinessPartnerSelectDay1Date.Register("BPSelect", "SelectDay1");
        ModSettingsDateRegister.BusinessPartnerSelectDay2Date.Register("BPSelect", "SelectDay2");
        ModSettingsDateRegister.BusinessPartnerSelectDay3Date.Register("BPSelect", "SelectDay3");
        ModSettingsDateRegister.BusinessPartnerSelectDay4Date.Register("BPSelect", "SelectDay4");
    }

    private static void ModSettingsInitialize()
    {
        foreach(ModSettingsDate modSetting in ModSettingsDateRegister.All)
        {
            modSetting.Initialize();
            modSetting.ModSettingsOnChanged();
        }

        ModSettingsDateRegister.SetVisibleOnModSettingsChanged();
    }

    private static void ModSettingsVisible()
    {
        ModSettingsDateRegister.SetVisible();
    }

    private static void OnLanguageChanged(string langCode)
    {
        Strings.Culture = Localization.CurrentCulture;

        foreach(ModSettingsDate modSetting in ModSettingsDateRegister.All)
        {
            modSetting.OnLanguageChanged();
        }

        Log($"language changed: {langCode}");
    }
}