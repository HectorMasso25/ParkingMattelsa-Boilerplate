using Abp.AspNetCore.Mvc.ViewComponents;

namespace ParkingMattelsa.Web.Views
{
    public abstract class ParkingMattelsaViewComponent : AbpViewComponent
    {
        protected ParkingMattelsaViewComponent()
        {
            LocalizationSourceName = ParkingMattelsaConsts.LocalizationSourceName;
        }
    }
}
