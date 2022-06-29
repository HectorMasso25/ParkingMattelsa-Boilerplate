using Abp.Application.Services;
using AutoMapper;
using ParkingMattelsa.Models;
using ParkingMattelsa.Vehiculos.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingMattelsa.Vehiculos
{
    public class VehiculoAppService: ApplicationService, IVehiculoAppService
    {
        private readonly IVehiculoManager _vehiculoManager;
        public VehiculoAppService(IVehiculoManager vehiculoManager)
        {
            _vehiculoManager = vehiculoManager;
        }

        public async Task Create(CreateVehiculoInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<CreateVehiculoInput, Vehiculo>());
            var mapper = new Mapper(config);
            Vehiculo output = mapper.Map<Vehiculo>(input);

            await _vehiculoManager.Create(output);
        }

        public void Delete(DeleteVehiculoInput input)
        {
            _vehiculoManager.Delete(input.Placa);
        }

        public GetVehiculoOutput GetVehiculoById(GetVehiculoInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Vehiculo, GetVehiculoOutput>());
            var mapper = new Mapper(config);
            var getVehiculo = _vehiculoManager.GetVehiculoByID(input.Placa);
            GetVehiculoOutput output = mapper.Map<Vehiculo, GetVehiculoOutput>(getVehiculo);
            return output;
        }

        public IEnumerable<GetVehiculoOutput> ListAll()
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Vehiculo, GetVehiculoOutput>());
            var mapper = new Mapper(config);
            var getAll = _vehiculoManager.GetAllList().OrderBy(c => c.Id).ToList();
            List<GetVehiculoOutput> output = mapper.Map<List<Vehiculo>, List<GetVehiculoOutput>>(getAll);
            return output;
        }

        public void Update(UpdateVehiculoInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<UpdateVehiculoInput, Vehiculo>());
            var mapper = new Mapper(config);

            Vehiculo output = mapper.Map<UpdateVehiculoInput, Vehiculo>(input);
            _vehiculoManager.Update(output);
        }
    }
}
