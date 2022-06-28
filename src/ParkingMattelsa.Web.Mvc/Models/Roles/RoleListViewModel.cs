using System.Collections.Generic;
using ParkingMattelsa.Roles.Dto;

namespace ParkingMattelsa.Web.Models.Roles
{
    public class RoleListViewModel
    {
        public IReadOnlyList<PermissionDto> Permissions { get; set; }
    }
}
