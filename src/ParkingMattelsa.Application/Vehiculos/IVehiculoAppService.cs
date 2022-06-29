using Abp.Application.Services;
using ParkingMattelsa.Vehiculos.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingMattelsa.Vehiculos
{
    public interface IVehiculoAppService : IApplicationService
    {
        IEnumerable<GetVehiculoOutput> ListAll();
        Task Create(CreateVehiculoInput input);
        void Update(UpdateVehiculoInput input);
        void Delete(DeleteVehiculoInput input);
        GetVehiculoOutput GetVehiculoById(GetVehiculoInput input);
    }
}
