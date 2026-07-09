using MBM.ModLoader.Settings;
using BusinessPartnerConfig.Properties;

namespace BusinessPartnerConfig.ModConfig;

public abstract class ModSettingsData
{
    public string Name { get; set; }

    public virtual string Description
    {
        get => StringsHelper.Get(description);
        set => description = value;
    }
    public abstract void Register();

    public abstract void Register(string group);

    public abstract void Register(string group, string visibleKey);

    public abstract void Initialize();

    public abstract void ModSettingsOnChanged();

    public virtual void OnLanguageChanged()
    {
        ModSettings.SetDescription(ModEntry.ModName, Name, Description);
    }

    public ModSettingsData(string name, string description)
    {
        Name = name;
        Description = description;
        ModSettingsDataRegister.All.Add(this);
    }

    protected string description = null!;
}