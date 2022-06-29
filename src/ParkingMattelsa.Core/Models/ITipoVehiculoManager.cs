using Abp.Domain.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Models
{
    public interface ITipoVehiculoManager : IDomainService
    {
        IEnumerable<TipoVehiculo> GetAllList();
        TipoVehiculo GetTipoVehiculoByID(int id);
        Task<TipoVehiculo> Create(TipoVehiculo entity);
        void Update(TipoVehiculo entity);
        void Delete(int id);
    }
}
