using Abp.Application.Services;
using AutoMapper;
using ParkingMattelsa.Models;
using ParkingMattelsa.Registros.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingMattelsa.Registros
{
    public class RegistroAppService: ApplicationService, IRegistroAppService
    {
        private readonly IRegistroManager  _registroManager;
        public RegistroAppService(IRegistroManager registroManager)
        {
            _registroManager = registroManager;
        }
        public async Task Create(CreateRegistroInput input)
        {
            if (input.FechaSalida.ToString() =="") {
                input.FechaSalida = DateTime.MaxValue;
                input.HoraSalida = DateTime.MaxValue;
            }
            var config = new MapperConfiguration(cfg => cfg.CreateMap<CreateRegistroInput, Registro>());
            var mapper = new Mapper(config);
            Registro output = mapper.Map<Registro>(input);

            await _registroManager.Create(output);
        }

        public void Delete(DeleteRegistroInput input)
        {
            _registroManager.Delete(input.Id);
        }

        public GetRegistroOutput GetRegistroById(GetRegistroInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Registro, GetRegistroOutput>());
            var mapper = new Mapper(config);
            var getRegistro = _registroManager.GetRegistroByID(input.Id);
            GetRegistroOutput output = mapper.Map<Registro, GetRegistroOutput>(getRegistro);
            return output;
        }

        public IEnumerable<GetRegistroOutput> ListAll()
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Registro, GetRegistroOutput>());
            var mapper = new Mapper(config);
            var getAll = _registroManager.GetAllList().OrderBy(c => c.Id).ToList();
            List<GetRegistroOutput> output = mapper.Map<List<Registro>, List<GetRegistroOutput>>(getAll);
            return output;
        }

        public void Update(UpdateRegistroInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<UpdateRegistroInput, Registro>());
            var mapper = new Mapper(config);

            Registro output = mapper.Map<UpdateRegistroInput, Registro>(input);
            _registroManager.Update(output);
        }
    }
}
