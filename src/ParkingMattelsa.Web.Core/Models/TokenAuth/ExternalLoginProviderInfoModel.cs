using Abp.AutoMapper;
using ParkingMattelsa.Authentication.External;

namespace ParkingMattelsa.Models.TokenAuth
{
    [AutoMapFrom(typeof(ExternalLoginProviderInfo))]
    public class ExternalLoginProviderInfoModel
    {
        public string Name { get; set; }

        public string ClientId { get; set; }
    }
}
