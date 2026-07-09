using BusinessPartnerConfig.Properties;
using MBM.ModLoader.Settings;
using System;

namespace BusinessPartnerConfig.ModConfig;

public sealed class ModSettingsDataCheckboxGroup : ModSettingsData
{
    public string[] Options
    {
        get
        {
            string[] options = new string[keyOptions.Length];

            keyOptions.CopyTo(options, 0);
            for (int i = 0; i < options.Length; i++)
            {
                options[i] = StringsHelper.Get(options[i]);
            }
            return options;
        }
        set
        {
            keyOptions = value;
        }
    }

    public bool[] OptionValues { get; set; }

    public string? Group { get; set; }

    public string? VisibleKey { get; set; }

    public event Action<ModSettingsDataCheckboxGroup>? OnModSettingsChange;

    public override void Register()
    {
        ModSettings.RegisterCheckboxGroup(ModEntry.ModName, Name, Options, OptionValues, Description);
    }

    public override void Register(string group)
    {
        ModSettings.RegisterCheckboxGroup(ModEntry.ModName, Name, Options, OptionValues, Description, group);
        Group = group;
    }
    public override void Register(string group, string visibleKey)
    {
        ModSettings.RegisterCheckboxGroup(ModEntry.ModName, Name, Options, OptionValues, Description, group, visibleKey);
        Group = group;
        VisibleKey = visibleKey;
    }
    public override void Initialize()
    {
        OptionValues = ModSettings.GetCheckboxGroup(ModEntry.ModName, Name);
    }

    public override void ModSettingsOnChanged()
    {
        ModSettings.OnChanged(ModEntry.ModName, Name, v =>
        {
            bool[]  newOptionValues = ModSettings.GetCheckboxGroup(ModEntry.ModName, Name);
            for (int i = 0; i < Options.Length; i++)
            {
                bool newOptionValue = newOptionValues[i];
                if (newOptionValue == OptionValues[i]) continue;
                OptionValues[i] = newOptionValue;
                ModEntry.Log($"{Name}: {Options[i]} = {OptionValues[i]}");
            }
            OnModSettingsChange?.Invoke(this);
            //ModEntry.Log(OptionValues);
        });
    }
    public override void OnLanguageChanged()
    {
        ModSettings.SetDescription(ModEntry.ModName, Name, Description);
        ModSettings.RegisterCheckboxGroup(ModEntry.ModName, Name, Options, OptionValues, Description, Group!, VisibleKey!);
    }

    public ModSettingsDataCheckboxGroup(string name, string[] options, string description) : base(name, description)
    {
        Options = options;
        OptionValues = new bool[options.Length];
    }

    public string[] keyOptions = null!;
}