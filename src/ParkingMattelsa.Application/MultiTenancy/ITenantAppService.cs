using Abp.Application.Services;
using ParkingMattelsa.MultiTenancy.Dto;

namespace ParkingMattelsa.MultiTenancy
{
    public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
    {
    }
}

