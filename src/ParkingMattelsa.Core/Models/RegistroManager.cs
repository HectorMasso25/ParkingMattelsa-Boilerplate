using Abp.Domain.Repositories;
using Abp.Domain.Services;
using Abp.UI;
using System.Collections.Generic;
using System.Threading.Tasks;


namespace ParkingMattelsa.Models
{
    public class RegistroManager : DomainService, IRegistroManager
    {
        private readonly IRepository<Registro> _repositoryRegistro;
        private readonly IRepository<Vehiculo> _repositoryVehiculo;
        private readonly IRepository<Empleado> _repositoryEmpleado;
        private readonly IRepository<Celda> _repositoryCelda;
        public RegistroManager(IRepository<Registro> registrroRepository, IRepository<Vehiculo> repositoryVehiculo, IRepository<Empleado> repositoryEmpleado, IRepository<Celda> repositoryCelda)
        {
            _repositoryRegistro = registrroRepository;
            _repositoryVehiculo = repositoryVehiculo;
            _repositoryEmpleado = repositoryEmpleado;
            _repositoryCelda = repositoryCelda;
        }
        private Registro Validation(Registro reg)
        {
            var vh = _repositoryVehiculo.FirstOrDefault(v => v.Placa == reg.VehiculoIngreso);
            var emp = _repositoryEmpleado.FirstOrDefault(e => e.Cc == reg.CcIngreso);
            var cel = _repositoryCelda.FirstOrDefault(c => c.Id == reg.Celda && c.Estado == "Disponible");
            if (vh != null)
            {
                reg.Vehiculo = vh;


            }
            else
            {
                throw new UserFriendlyException("Vehiculo no Existe");

            }
            if (emp != null)
            {
                reg.Empleado = emp;


            }
            else
            {
                throw new UserFriendlyException("Empleado no Existe");

            }
            if (cel != null)
            {
                reg.CeldaInfo = cel;


            }
            else
            {
                throw new UserFriendlyException("Celda no Existe o No Disponible");

            }
            return reg;

        }

        public async Task<Registro>  Create(Registro entity)
        {
            var registro = _repositoryRegistro.FirstOrDefault(r => r.Id == entity.Id);
            if (registro != null)
            {
                throw new UserFriendlyException("Registro ya Existe");
            }
            else
            {
                
                return await _repositoryRegistro.InsertAsync(Validation(entity));
            }
        }

        public void Delete(int id)
        {
            var registro = _repositoryRegistro.FirstOrDefault(r => r.Id == id);
            if (registro == null)
            {
                throw new UserFriendlyException("Registro No Encontrado");
            }
            else
            {
                 _repositoryRegistro.Delete(registro);
            }
        }

        public IEnumerable<Registro> GetAllList()
        {
            return _repositoryRegistro.GetAllList();
        }

        public Registro GetRegistroByID(int id)
        {
            var registro = _repositoryRegistro.FirstOrDefault(r => r.Id == id);
            if (registro == null)
            {
                throw new UserFriendlyException("Registro No Encontrado");
            }
            else 
            {
                return registro;

            }
            
        }

        public void Update(Registro entity)
        {
            _repositoryRegistro.Update(Validation(entity));
        }
    }
}
