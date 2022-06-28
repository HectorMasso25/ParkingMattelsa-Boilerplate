using System.Threading.Tasks;
using Abp.Application.Services;
using ParkingMattelsa.Authorization.Accounts.Dto;

namespace ParkingMattelsa.Authorization.Accounts
{
    public interface IAccountAppService : IApplicationService
    {
        Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

        Task<RegisterOutput> Register(RegisterInput input);
    }
}
