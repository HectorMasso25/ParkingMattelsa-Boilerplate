using Abp.AutoMapper;
using ParkingMattelsa.Sessions.Dto;

namespace ParkingMattelsa.Web.Views.Shared.Components.TenantChange
{
    [AutoMapFrom(typeof(GetCurrentLoginInformationsOutput))]
    public class TenantChangeViewModel
    {
        public TenantLoginInfoDto Tenant { get; set; }
    }
}
