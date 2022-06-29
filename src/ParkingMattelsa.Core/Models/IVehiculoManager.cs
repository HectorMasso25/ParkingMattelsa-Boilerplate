using Abp.Domain.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Models
{
    public interface IVehiculoManager : IDomainService
    {
        IEnumerable<Vehiculo> GetAllList();
        Vehiculo GetVehiculoByID(string id);
        Task<Vehiculo> Create(Vehiculo entity);
        void Update(Vehiculo entity);
        void Delete(string id);
    }
}
