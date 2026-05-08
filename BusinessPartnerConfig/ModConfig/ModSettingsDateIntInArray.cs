using BusinessPartnerConfig.Properties;
using MBM.ModLoader.Settings;
using System.Collections.Generic;

namespace BusinessPartnerConfig.ModConfig;

public sealed class ModSettingsDateIntInArray : ModSettingsDate
{
    public override string Description
    {
        get => Strings.Get(description, Index+1);
        set => description = value;
    }
    public int[] IntArray { get; set; }

    public int Index { get; set; }

    public int IntValue
    {
        get => IntArray[Index];
        set { IntArray[Index] = value; }
    }

    public int GetValue { get => IntValue; }

    public override void Register()
    {
        ModSettings.RegisterInt(ModEntry.ModName, Name, IntValue, Description);
    }

    public override void Register(string group)
    {
        ModSettings.RegisterInt(ModEntry.ModName, Name, IntValue, Description, group);
    }
    public override void Register(string group, string visibleKey)
    {
        ModSettings.RegisterInt(ModEntry.ModName, Name, IntValue, Description, group, visibleKey);
    }
    public override void Initialize()
    {
        IntValue = ModSettings.GetInt(ModEntry.ModName, Name);
    }

    public override void ModSettingsOnChanged()
    {
        ModSettings.OnChanged(ModEntry.ModName, Name, v =>
        {
            if (IntValue == (int)v) return;
            IntValue = (int)v;

            ModEntry.Log($"{Name} = {IntValue}");
        });
    }

    public ModSettingsDateIntInArray(string name, int[] defaultIntArray, int index, string description) : base(name, description)
    {
        IntArray = defaultIntArray;
        Index = index;
    }
}