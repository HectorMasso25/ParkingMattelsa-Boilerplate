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
        public RegistroManager(IRepository<Registro> registrroRepository)
        {
            _repositoryRegistro = registrroRepository;
        }

        public async Task<Registro> Create(Registro entity)
        {
            var registro = _repositoryRegistro.FirstOrDefault(r => r.Id == entity.Id);
            if (registro != null)
            {
                throw new UserFriendlyException("Registro ya Existe");
            }
            else
            {
                return await _repositoryRegistro.InsertAsync(entity);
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
            return _repositoryRegistro.Get(id);
        }

        public void Update(Registro entity)
        {
            _repositoryRegistro.Update(entity);
        }
    }
}
