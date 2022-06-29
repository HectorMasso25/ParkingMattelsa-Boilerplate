using Abp.Domain.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Models
{
    public interface IRegistroManager : IDomainService
    {
        IEnumerable<Registro> GetAllList();
        Registro GetRegistroByID (int id);
        Task<Registro> Create(Registro entity);
        void Update(Registro entity);
        void Delete(int id);

    }
}
