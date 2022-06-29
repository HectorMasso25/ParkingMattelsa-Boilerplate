using Abp.Domain.Repositories;
using Abp.Domain.Services;
using Abp.UI;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Models
{
    public class VehiculoManager : DomainService, IVehiculoManager
    {
        private readonly IRepository<Vehiculo> _repositoryVehiculo;
        public VehiculoManager(IRepository<Vehiculo> repositoryVehiculo)
        {
            _repositoryVehiculo = repositoryVehiculo;
        }

        public async Task<Vehiculo> Create(Vehiculo entity)
        {
            var vehiculo = _repositoryVehiculo.FirstOrDefault(v => v.Placa == entity.Placa);
            if (vehiculo != null)
            {
                throw new UserFriendlyException("Vehiculo ya Existe");
            }
            else
            {
                return await _repositoryVehiculo.InsertAsync(entity);
            }
        }

        public void Delete(string id)
        {
            var vehiculo = _repositoryVehiculo.FirstOrDefault(v => v.Placa == id);
            if (vehiculo == null)
            {
                throw new UserFriendlyException("Vehiculo No Encontrado");
            }
            else
            {
                _repositoryVehiculo.Delete(vehiculo);
            }
        }

        public IEnumerable<Vehiculo> GetAllList()
        {
            return _repositoryVehiculo.GetAllList();
        }

        public Vehiculo GetVehiculoByID(string id)
        {
            var vehiculo = _repositoryVehiculo.FirstOrDefault(v => v.Placa == id);
            return _repositoryVehiculo.Get(vehiculo.Id);
        }

        public void Update(Vehiculo entity)
        {
            _repositoryVehiculo.Update(entity);
        }
    }
}
