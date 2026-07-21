using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using Game.UI;
using Game.UI.Widgets;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.Entities;

namespace OutsideConnectionVehicleRemover
{
	[FileLocation(nameof(OutsideConnectionVehicleRemover))]
    [SettingsUIGroupOrder(removeVehiclegroup, taxiInfoGroup)]
    [SettingsUIShowGroupName(removeVehiclegroup, taxiInfoGroup)]
    public class Setting : ModSetting
    {
        public const string kSection = "Main";
        public const string removeVehiclegroup = "Remove Vehicle";
        public const string taxiInfoGroup = "Taxi Information";

        public Setting(IMod mod) : base(mod)
        {
            SetDefaults();
        }

        [SettingsUISection(kSection, removeVehiclegroup)]
        public bool EnableRemoveTaxi { get; set; }

        [SettingsUIButton]
        [SettingsUIConfirmation]
        [SettingsUISection(kSection, removeVehiclegroup)]
        public bool DeleteAll
        {
            set
            {
                RemoveComponentSystem system = World.DefaultGameObjectInjectionWorld?.GetOrCreateSystemManaged<RemoveComponentSystem>();
                system.DeleteAllTaxisFromOutside();
            }
        }

        [SettingsUISection(kSection, taxiInfoGroup)]
        public string TaxiCountDisplay
        {
            get
            {
                return $"Taxis from outside: {TaxiCount}";
            }
        }

        [SettingsUIHidden]
        public int TaxiCount { get; set; }

        [SettingsUIButton]
        [SettingsUISection(kSection, taxiInfoGroup)]
        public bool RefreshTaxiCount
        {
            set
            {
                RemoveComponentSystem system = World.DefaultGameObjectInjectionWorld?.GetOrCreateSystemManaged<RemoveComponentSystem>();
                TaxiCount = system.GetTaxisFromOutsideCount();
                ApplyAndSave();
            }
        }


        public bool AlwaysDisabled() => true;

        public override void SetDefaults()
        {
            EnableRemoveTaxi = true;
            TaxiCount = 0;
        }
    }


	public class LocaleEN : IDictionarySource
{
    private readonly Setting m_Setting;

    public LocaleEN(Setting setting)
    {
        m_Setting = setting;
    }

    public IEnumerable<KeyValuePair<string, string>> ReadEntries(IList<IDictionaryEntryError> errors,
    Dictionary<string, int> indexCounts)
{
    return new Dictionary<string, string>
    {
        { m_Setting.GetSettingsLocaleID(), "Outside Connection Vehicle Remover" },
        { m_Setting.GetOptionTabLocaleID(Setting.kSection), "Main" },

        { m_Setting.GetOptionGroupLocaleID(Setting.removeVehiclegroup), "Remove Vehicle" },
        { m_Setting.GetOptionGroupLocaleID(Setting.taxiInfoGroup), "Taxi Information" },

        { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableRemoveTaxi)), "Outside Connection taxis" },
        {
            m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableRemoveTaxi)),
            "When enabled, prevents taxis from spawning at outside connections without affecting other transport types."
        },
        { m_Setting.GetOptionLabelLocaleID(nameof(Setting.DeleteAll)), "Delete all" },
        { m_Setting.GetOptionDescLocaleID(nameof(Setting.DeleteAll)), "Delete all taxis coming from outside the city." },
        {
            m_Setting.GetOptionWarningLocaleID(nameof(Setting.DeleteAll)),
            "Are you sure you want to delete all taxis from outside connections?"
        },
        { m_Setting.GetOptionLabelLocaleID(nameof(Setting.TaxiCountDisplay)), "Current Count" },
        { m_Setting.GetOptionDescLocaleID(nameof(Setting.TaxiCountDisplay)), "Number of taxis currently coming from outside connections." },
        { m_Setting.GetOptionLabelLocaleID(nameof(Setting.RefreshTaxiCount)), "Refresh count" },
        { m_Setting.GetOptionDescLocaleID(nameof(Setting.RefreshTaxiCount)), "Update the taxi count." }
    };
}


    public void Unload()
    {
    }
}

}
