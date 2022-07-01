using Abp.Application.Services;
using AutoMapper;
using ParkingMattelsa.Models;
using ParkingMattelsa.Reportes.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingMattelsa.Reportes
{
    public class ReportesAppService: ApplicationService, IReportesAppService
    {
        private readonly IRegistroManager _registroManager;
        public ReportesAppService(IRegistroManager registroManager)
        {
            _registroManager = registroManager;
        }

        public GetReporteOutput GetReporteById(GetReporteInput input)
        {
            throw new NotImplementedException();
        }

        /*   public GetReporteOutput GetReporteById(GetReporteInput input)
           {
               var config = new MapperConfiguration(cfg => cfg.CreateMap<Registro, GetReporteOutput>());
               var mapper = new Mapper(config);
               var getRegistros = _registroManager.GetAllList();
              // GetTipoVehiculoOutput output = mapper.Map<TipoVehiculo, GetTipoVehiculoOutput>(getTipoVehiculo);
               return output;
           }*/

        public IEnumerable<GetReporteOutput> ListAll()
        {
            throw new NotImplementedException();
        }
    }
}
