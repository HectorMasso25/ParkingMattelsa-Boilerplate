using Abp.Application.Services;
using AutoMapper;
using ParkingMattelsa.Celdas.DTO;
using ParkingMattelsa.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingMattelsa.Celdas
{
    public class CeldaAppService : ApplicationService, ICeldaAppService
    {
        private readonly ICeldaManager _celdaManager;

        public CeldaAppService(ICeldaManager celdaManager)
        {
            _celdaManager = celdaManager;

        }

        public async Task Create(CreateCeldaInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<CreateCeldaInput, Celda>());
            var mapper = new Mapper(config);
            Celda output = mapper.Map<Celda>(input);

            await _celdaManager.Create(output);
        }

        public void Delete(DeleteCeldaInput input)
        {
            _celdaManager.Delete(input.Id);
        }

        public GetCeldaOutput GetCeldaById(GetCeldaInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Celda, GetCeldaOutput>());
            var mapper = new Mapper(config);
            var getCelda = _celdaManager.GetCeldaByID(input.Id);
            GetCeldaOutput output = mapper.Map<Celda, GetCeldaOutput>(getCelda);
            return output;
        }

        public IEnumerable<GetCeldaOutput> ListAll()
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Celda, GetCeldaOutput>());
            var mapper = new Mapper(config);
            var getAll = _celdaManager.GetAllList().ToList();
            List<GetCeldaOutput> output = mapper.Map<List<Celda>, List<GetCeldaOutput>>(getAll);
            return output;
        }

        public void Update(UpdateCeldaInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<UpdateCeldaInput, Celda>());
            var mapper = new Mapper(config);

            Celda output = mapper.Map<UpdateCeldaInput, Celda>(input);
            _celdaManager.Update(output);
        }
    }
}
