using Abp.Application.Services;
using AutoMapper;
using ParkingMattelsa.TipoVehiculos.DTO;
using ParkingMattelsa.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace ParkingMattelsa.TipoVehiculos
{
    public class TipoVehiculoAppService: ApplicationService, ITipoVehiculoAppService
    {
        private readonly ITipoVehiculoManager _tipoVehiculoManager;
        public TipoVehiculoAppService(ITipoVehiculoManager tipoVehiculoManager)
        {
            _tipoVehiculoManager = tipoVehiculoManager;
        }

        public async Task Create(CreateTipoVehiculoInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<CreateTipoVehiculoInput, TipoVehiculo>());
            var mapper = new Mapper(config);
            TipoVehiculo output = mapper.Map<TipoVehiculo>(input);

            await _tipoVehiculoManager.Create(output);
        }

        public void Delete(DeleteTipoVehiculoInput input)
        {
            _tipoVehiculoManager.Delete(input.Id);
        }

        public GetTipoVehiculoOutput GetTipoVehiculoById(GetTipoVehiculoInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<TipoVehiculo, GetTipoVehiculoOutput>());
            var mapper = new Mapper(config);
            var getTipoVehiculo = _tipoVehiculoManager.GetTipoVehiculoByID(input.Id);
            GetTipoVehiculoOutput output = mapper.Map<TipoVehiculo, GetTipoVehiculoOutput>(getTipoVehiculo);
            return output;
        }

        public IEnumerable<GetTipoVehiculoOutput> ListAll()
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<TipoVehiculo, GetTipoVehiculoOutput>());
            var mapper = new Mapper(config);
            var getAll = _tipoVehiculoManager.GetAllList().OrderBy(c => c.Id).ToList();
            List<GetTipoVehiculoOutput> output = mapper.Map<List<TipoVehiculo>, List<GetTipoVehiculoOutput>>(getAll);
            return output;
        }

        public void Update(UpdateTipoVehiculoInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<UpdateTipoVehiculoInput, TipoVehiculo>());
            var mapper = new Mapper(config);

            TipoVehiculo output = mapper.Map<UpdateTipoVehiculoInput, TipoVehiculo>(input);
            _tipoVehiculoManager.Update(output);
        }
    }
}
