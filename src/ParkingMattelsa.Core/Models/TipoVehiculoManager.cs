using Abp.Domain.Repositories;
using Abp.Domain.Services;
using Abp.UI;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Models
{
    public class TipoVehiculoManager: DomainService, ITipoVehiculoManager
    {
        private readonly IRepository<TipoVehiculo> _repositoryTipoVehiculo;
        public TipoVehiculoManager(IRepository<TipoVehiculo> repositoryTipoVehiculo)
        {
            _repositoryTipoVehiculo = repositoryTipoVehiculo;
        }

        public async Task<TipoVehiculo> Create(TipoVehiculo entity)
        {
            var tipovehiculo = _repositoryTipoVehiculo.FirstOrDefault(t => t.Id == entity.Id || t.Nombre == entity.Nombre);
            if (tipovehiculo != null)
            {
                throw new UserFriendlyException("Tipo ya Existe");
            }
            else
            {
                return await _repositoryTipoVehiculo.InsertAsync(entity);
            }
        }

        public void Delete(int id)
        {
            var tipovehiculo = _repositoryTipoVehiculo.FirstOrDefault(e => e.Id == id);
            if (tipovehiculo == null)
            {
                throw new UserFriendlyException("Tipo No Encontrado");
            }
            else
            {
                _repositoryTipoVehiculo.Delete(tipovehiculo);
            }
        }

        public IEnumerable<TipoVehiculo> GetAllList()
        {
            return _repositoryTipoVehiculo.GetAllList();
        }

        public TipoVehiculo GetTipoVehiculoByID(int id)
        {
            var tipo = _repositoryTipoVehiculo.FirstOrDefault(t => t.Id == id);
            return tipo;
        }

        public void Update(TipoVehiculo entity)
        {
            _repositoryTipoVehiculo.Update(entity);
        }
    }
}
