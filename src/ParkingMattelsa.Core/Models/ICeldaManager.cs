using Abp.Domain.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Models
{
    public interface ICeldaManager : IDomainService
    {
        IEnumerable<Celda> GetAllList();
        Celda GetCeldaByID(int id);
        Task<Celda> Create(Celda entity);
        void Update(Celda entity);
        void Delete(int id);
    }
}
