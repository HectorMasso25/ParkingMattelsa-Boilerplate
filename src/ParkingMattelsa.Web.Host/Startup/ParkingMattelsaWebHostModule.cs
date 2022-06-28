using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Abp.Modules;
using Abp.Reflection.Extensions;
using ParkingMattelsa.Configuration;

namespace ParkingMattelsa.Web.Host.Startup
{
    [DependsOn(
       typeof(ParkingMattelsaWebCoreModule))]
    public class ParkingMattelsaWebHostModule: AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public ParkingMattelsaWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(ParkingMattelsaWebHostModule).GetAssembly());
        }
    }
}
