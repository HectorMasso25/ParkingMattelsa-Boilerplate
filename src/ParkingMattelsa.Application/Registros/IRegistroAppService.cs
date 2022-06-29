using Abp.Application.Services;
using ParkingMattelsa.Registros.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParkingMattelsa.Registros
{
    public interface IRegistroAppService : IApplicationService
    {
        IEnumerable<GetRegistroOutput> ListAll();
        Task Create(CreateRegistroInput input);
        void Update(UpdateRegistroInput input);
        void Delete(DeleteRegistroInput input);
        GetRegistroOutput GetRegistroById(GetRegistroInput input);
    }
}
