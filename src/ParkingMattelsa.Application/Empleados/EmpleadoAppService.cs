using Abp.Application.Services;
using AutoMapper;
using ParkingMattelsa.Empleados.DTO;
using ParkingMattelsa.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ParkingMattelsa.Empleados
{
    public class EmpleadoAppService : ApplicationService, IEmpleadoAppService
    {
        private readonly IEmpleadoManager _empleadoManager;
        public EmpleadoAppService(IEmpleadoManager empleadoManager)
        {
            _empleadoManager = empleadoManager;
        }

        public async Task Create(CreateEmpleadoInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<CreateEmpleadoInput, Empleado>());
            var mapper = new Mapper(config);
            Empleado output = mapper.Map<Empleado>(input);

            await _empleadoManager.Create(output);
        }

        public void Delete(DeleteEmpleadoInput input)
        {
            _empleadoManager.Delete(input.Cc);
        }

        public GetEmpleadoOutput GetEmpleadoById(GetEmpleadoInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Empleado, GetEmpleadoOutput>());
            var mapper = new Mapper(config);
            var getEmpleado = _empleadoManager.GetEmpleadoByID(input.Cc);
            GetEmpleadoOutput output = mapper.Map<Empleado, GetEmpleadoOutput>(getEmpleado);
            return output;
        }

        public IEnumerable<GetEmpleadoOutput> ListAll()
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<Empleado, GetEmpleadoOutput>());
            var mapper = new Mapper(config);
            var getAll = _empleadoManager.GetAllList().ToList();
            List<GetEmpleadoOutput> output = mapper.Map<List<Empleado>, List<GetEmpleadoOutput>>(getAll);
            return output;
        }

        public void Update(UpdateEmpleadoInput input)
        {
            var config = new MapperConfiguration(cfg => cfg.CreateMap<UpdateEmpleadoInput, Empleado>());
            var mapper = new Mapper(config);

            Empleado output = mapper.Map<UpdateEmpleadoInput, Empleado>(input);
            _empleadoManager.Update(output);
        }
    }
}
