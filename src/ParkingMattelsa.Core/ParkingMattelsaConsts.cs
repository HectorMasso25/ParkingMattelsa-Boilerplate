using ParkingMattelsa.Debugging;

namespace ParkingMattelsa
{
    public class ParkingMattelsaConsts
    {
        public const string LocalizationSourceName = "ParkingMattelsa";

        public const string ConnectionStringName = "Default";

        public const bool MultiTenancyEnabled = true;


        /// <summary>
        /// Default pass phrase for SimpleStringCipher decrypt/encrypt operations
        /// </summary>
        public static readonly string DefaultPassPhrase =
            DebugHelper.IsDebug ? "gsKxGZ012HLL3MI5" : "2319a352659d48498714cd9e7ebccfde";
    }
}
