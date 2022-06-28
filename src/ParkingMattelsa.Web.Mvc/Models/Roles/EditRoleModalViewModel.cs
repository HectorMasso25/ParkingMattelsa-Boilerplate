using Abp.AutoMapper;
using ParkingMattelsa.Roles.Dto;
using ParkingMattelsa.Web.Models.Common;

namespace ParkingMattelsa.Web.Models.Roles
{
    [AutoMapFrom(typeof(GetRoleForEditOutput))]
    public class EditRoleModalViewModel : GetRoleForEditOutput, IPermissionsEditViewModel
    {
        public bool HasPermission(FlatPermissionDto permission)
        {
            return GrantedPermissionNames.Contains(permission.Name);
        }
    }
}
