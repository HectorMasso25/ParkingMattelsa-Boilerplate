using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using ParkingMattelsa.Configuration;

namespace ParkingMattelsa.Web.Startup
{
    [DependsOn(typeof(ParkingMattelsaWebCoreModule))]
    public class ParkingMattelsaWebMvcModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public ParkingMattelsaWebMvcModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void PreInitialize()
        {
            Configuration.Navigation.Providers.Add<ParkingMattelsaNavigationProvider>();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(ParkingMattelsaWebMvcModule).GetAssembly());
        }
    }
}
