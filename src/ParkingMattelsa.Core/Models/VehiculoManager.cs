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
        private readonly IRepository<TipoVehiculo> _repositoryTipoVehiculo;
        private readonly IRepository<Empleado> _repositoryEmpleado;

        public VehiculoManager(IRepository<Vehiculo> repositoryVehiculo, IRepository<TipoVehiculo> repositoryTipoVehiculo, IRepository<Empleado> repositoryEmpleado)
        {
            _repositoryVehiculo = repositoryVehiculo;
            _repositoryTipoVehiculo = repositoryTipoVehiculo;
            _repositoryEmpleado = repositoryEmpleado;
        }
        private Vehiculo Validation(Vehiculo veh) { 
          var tp =  _repositoryTipoVehiculo.FirstOrDefault(v => v.Id == veh.TipoId);
          var emp = _repositoryEmpleado.FirstOrDefault(e => e.Cc == veh.PropietarioId);
            if (tp != null)
            {
                veh.TipoVehiculo = tp;
                

            }
            else
            {
                throw new UserFriendlyException("Tipo de Vehiculo no Existe");
                
            }
            if (emp != null)
            {
                veh.Empleado = emp;


            }
            else
            {
                throw new UserFriendlyException("Propietario no Existe");

            }
            return veh;
        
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
               
                return await _repositoryVehiculo.InsertAsync(Validation(entity));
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
            _repositoryVehiculo.Update(Validation(entity));
        }
    }
}
