using System.Collections.Generic;
using ParkingMattelsa.Roles.Dto;

namespace ParkingMattelsa.Web.Models.Common
{
    public interface IPermissionsEditViewModel
    {
        List<FlatPermissionDto> Permissions { get; set; }
    }
}