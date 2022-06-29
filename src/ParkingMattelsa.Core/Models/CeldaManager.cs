using Abp.Domain.Repositories;
using Abp.Domain.Services;
using Abp.UI;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ParkingMattelsa.Models
{
    public class CeldaManager : DomainService, ICeldaManager
    {
        private readonly IRepository<Celda> _repositoryCelda;
        public CeldaManager(IRepository<Celda> repositoryCelda)
        {
            _repositoryCelda = repositoryCelda;
        }

        public async Task<Celda> Create(Celda entity)
        {
            var celda = _repositoryCelda.FirstOrDefault(x => x.Id == entity.Id);
            if (celda != null)
            {
                throw new UserFriendlyException("Celda ya Existe");
            }
            else
            {
                return await _repositoryCelda.InsertAsync(entity);
            }
        }

        public void Delete(int id)
        {
            var celda = _repositoryCelda.FirstOrDefault(x => x.Id == id);
            if (celda == null)
            {
                throw new UserFriendlyException("Celda No encontrada");
            }
            else
            {
                _repositoryCelda.Delete(celda);
            }
        }

        public IEnumerable<Celda> GetAllList()
        {
            return _repositoryCelda.GetAllList();
        }

        public Celda GetCeldaByID(int id)
        {
            var celda = _repositoryCelda.FirstOrDefault(c =>c.Id == id);
            return celda;
        }

        public void Update(Celda entity)
        {
            _repositoryCelda.Update(entity);
        }
    }
}
