using Abp.Authorization;
using ParkingMattelsa.Authorization.Roles;
using ParkingMattelsa.Authorization.Users;

namespace ParkingMattelsa.Authorization
{
    public class PermissionChecker : PermissionChecker<Role, User>
    {
        public PermissionChecker(UserManager userManager)
            : base(userManager)
        {
        }
    }
}
