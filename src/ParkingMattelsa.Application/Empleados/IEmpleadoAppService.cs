using Abp.Application.Services;
using ParkingMattelsa.Empleados.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Empleados
{
    public interface IEmpleadoAppService : IApplicationService
    {
        IEnumerable<GetEmpleadoOutput> ListAll();
        Task Create(CreateEmpleadoInput input);
        void Update(UpdateEmpleadoInput input);
        void Delete(DeleteEmpleadoInput input);
        GetEmpleadoOutput GetEmpleadoById(GetEmpleadoInput input);
    }
}
