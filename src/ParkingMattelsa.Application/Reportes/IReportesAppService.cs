using Abp.Application.Services;
using ParkingMattelsa.Reportes.DTO;
using System.Collections.Generic;

namespace ParkingMattelsa.Reportes
{
    public interface IReportesAppService : IApplicationService
    {
        IEnumerable<GetReporteOutput> ListAll();



        GetReporteOutput GetReporteById(GetReporteInput input);
    }
}
