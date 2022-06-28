using System.Threading.Tasks;
using Abp.Application.Services;
using ParkingMattelsa.Sessions.Dto;

namespace ParkingMattelsa.Sessions
{
    public interface ISessionAppService : IApplicationService
    {
        Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
    }
}
