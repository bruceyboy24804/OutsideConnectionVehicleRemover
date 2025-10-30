using Colossal;
using Colossal.IO.AssetDatabase;
using Game.Modding;
using Game.Settings;
using Game.UI;
using Game.UI.Widgets;
using System.Collections.Generic;

namespace OutsideConnectionVehicleRemover
{
    [FileLocation(nameof(OutsideConnectionVehicleRemover))]
    [SettingsUIGroupOrder(removeVehiclegGroup)]
    [SettingsUIShowGroupName(removeVehiclegGroup)]
    public class Setting : ModSetting
    {
        public const string kSection = "Main";

        public const string removeVehiclegGroup = "Remove Vehicle";
        

        public Setting(IMod mod) : base(mod)
        {
        }
        
        [SettingsUISection(kSection, removeVehiclegGroup)]
        public bool EnableRemoveTaxi { get; set; }

        

        public override void SetDefaults()
        {
           EnableRemoveTaxi = true;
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
                { m_Setting.GetSettingsLocaleID(), "OutsideConnectionVehicleRemover" },
                { m_Setting.GetOptionTabLocaleID(Setting.kSection), "Main" },

                { m_Setting.GetOptionGroupLocaleID(Setting.removeVehiclegGroup), "Buttons" },
                
                
                { m_Setting.GetOptionLabelLocaleID(nameof(Setting.EnableRemoveTaxi)), "Outside Connection taxis" },
                {
                    m_Setting.GetOptionDescLocaleID(nameof(Setting.EnableRemoveTaxi)),
                    "When enabled, removes taxis which are coming from outside the city."
                },
            };
        }

        public void Unload()
        {
        }
    }
}