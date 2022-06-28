using System.Collections.Generic;
using ParkingMattelsa.Roles.Dto;

namespace ParkingMattelsa.Web.Models.Users
{
    public class UserListViewModel
    {
        public IReadOnlyList<RoleDto> Roles { get; set; }
    }
}
