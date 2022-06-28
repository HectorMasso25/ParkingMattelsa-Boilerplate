using Abp.Application.Services.Dto;

namespace ParkingMattelsa.Roles.Dto
{
    public class PagedRoleResultRequestDto : PagedResultRequestDto
    {
        public string Keyword { get; set; }
    }
}

