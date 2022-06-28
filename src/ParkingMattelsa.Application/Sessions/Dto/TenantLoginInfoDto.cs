using Abp.Application.Services.Dto;
using Abp.AutoMapper;
using ParkingMattelsa.MultiTenancy;

namespace ParkingMattelsa.Sessions.Dto
{
    [AutoMapFrom(typeof(Tenant))]
    public class TenantLoginInfoDto : EntityDto
    {
        public string TenancyName { get; set; }

        public string Name { get; set; }
    }
}
