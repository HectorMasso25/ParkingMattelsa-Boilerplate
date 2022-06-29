using Abp.Application.Services;
using ParkingMattelsa.Celdas.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Celdas
{
    public interface ICeldaAppService : IApplicationService
    {
        IEnumerable<GetCeldaOutput> ListAll();
        Task Create(CreateCeldaInput input);
        void Update(UpdateCeldaInput input);
        void Delete(DeleteCeldaInput input);
        GetCeldaOutput GetCeldaById(GetCeldaInput input);
    }
}
