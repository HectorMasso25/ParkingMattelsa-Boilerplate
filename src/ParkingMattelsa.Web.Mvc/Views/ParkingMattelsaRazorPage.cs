using Abp.AspNetCore.Mvc.Views;
using Abp.Runtime.Session;
using Microsoft.AspNetCore.Mvc.Razor.Internal;

namespace ParkingMattelsa.Web.Views
{
    public abstract class ParkingMattelsaRazorPage<TModel> : AbpRazorPage<TModel>
    {
        [RazorInject]
        public IAbpSession AbpSession { get; set; }

        protected ParkingMattelsaRazorPage()
        {
            LocalizationSourceName = ParkingMattelsaConsts.LocalizationSourceName;
        }
    }
}
