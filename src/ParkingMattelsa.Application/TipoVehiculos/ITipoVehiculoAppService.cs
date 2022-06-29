using Abp.Application.Services;
using ParkingMattelsa.TipoVehiculos.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingMattelsa.TipoVehiculos
{
    public interface ITipoVehiculoAppService : IApplicationService
    {
        IEnumerable<GetTipoVehiculoOutput> ListAll();
        Task Create(CreateTipoVehiculoInput input);
        void Update(UpdateTipoVehiculoInput input);
        void Delete(DeleteTipoVehiculoInput input);
        GetTipoVehiculoOutput GetTipoVehiculoById(GetTipoVehiculoInput input);
    }
}
