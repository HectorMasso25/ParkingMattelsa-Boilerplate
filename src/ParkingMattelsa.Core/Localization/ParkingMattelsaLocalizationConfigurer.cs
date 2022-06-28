using Abp.Configuration.Startup;
using Abp.Localization.Dictionaries;
using Abp.Localization.Dictionaries.Xml;
using Abp.Reflection.Extensions;

namespace ParkingMattelsa.Localization
{
    public static class ParkingMattelsaLocalizationConfigurer
    {
        public static void Configure(ILocalizationConfiguration localizationConfiguration)
        {
            localizationConfiguration.Sources.Add(
                new DictionaryBasedLocalizationSource(ParkingMattelsaConsts.LocalizationSourceName,
                    new XmlEmbeddedFileLocalizationDictionaryProvider(
                        typeof(ParkingMattelsaLocalizationConfigurer).GetAssembly(),
                        "ParkingMattelsa.Localization.SourceFiles"
                    )
                )
            );
        }
    }
}
