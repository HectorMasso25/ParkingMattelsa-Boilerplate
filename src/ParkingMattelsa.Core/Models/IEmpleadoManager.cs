using Abp.Domain.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Models
{
    public interface IEmpleadoManager : IDomainService
    {
        IEnumerable<Empleado> GetAllList();
        Empleado GetEmpleadoByID(int id);
        Task<Empleado> Create(Empleado entity);
        void Update(Empleado entity);
        void Delete(int id);
    }
}
