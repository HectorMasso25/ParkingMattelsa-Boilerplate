using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace ParkingMattelsa.Controllers
{
    public abstract class ParkingMattelsaControllerBase: AbpController
    {
        protected ParkingMattelsaControllerBase()
        {
            LocalizationSourceName = ParkingMattelsaConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
