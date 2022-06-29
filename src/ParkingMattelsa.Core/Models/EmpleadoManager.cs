using Abp.Domain.Repositories;
using Abp.Domain.Services;
using Abp.UI;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Models
{
    public class EmpleadoManager : DomainService, IEmpleadoManager
    { 
        private readonly IRepository<Empleado> _repositoryEmpleado;
        public EmpleadoManager(IRepository<Empleado> repositoryEmpleado)
        {
            _repositoryEmpleado = repositoryEmpleado;
        }

        public async Task<Empleado> Create(Empleado entity)
        {
            var empleado = _repositoryEmpleado.FirstOrDefault(e => e.Cc == entity.Cc);
            if (empleado != null)
            {
                throw new UserFriendlyException("Empleado ya Existe");
            }
            else
            {
                return await _repositoryEmpleado.InsertAsync(entity);
            }
        }

        public void Delete(int id)
        {
            var empleado = _repositoryEmpleado.FirstOrDefault(e => e.Cc == id);
            if (empleado == null)
            {
                throw new UserFriendlyException("Empleado No Encontrado");
            }
            else
            {
                _repositoryEmpleado.Delete(empleado);
            }
        }

        public IEnumerable<Empleado> GetAllList()
        {
            return _repositoryEmpleado.GetAllList();
        }

        public Empleado GetEmpleadoByID(int cc)
        {
            var empleado = _repositoryEmpleado.FirstOrDefault(e =>e.Cc == cc);
            return empleado;
        }

        public void Update(Empleado entity)
        {
            _repositoryEmpleado.Update(entity);
        }
    }
}

