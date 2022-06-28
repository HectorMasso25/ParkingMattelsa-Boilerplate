using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using ParkingMattelsa.Authorization;

namespace ParkingMattelsa
{
    [DependsOn(
        typeof(ParkingMattelsaCoreModule), 
        typeof(AbpAutoMapperModule))]
    public class ParkingMattelsaApplicationModule : AbpModule
    {
        public override void PreInitialize()
        {
            Configuration.Authorization.Providers.Add<ParkingMattelsaAuthorizationProvider>();
        }

        public override void Initialize()
        {
            var thisAssembly = typeof(ParkingMattelsaApplicationModule).GetAssembly();

            IocManager.RegisterAssemblyByConvention(thisAssembly);

            Configuration.Modules.AbpAutoMapper().Configurators.Add(
                // Scan the assembly for classes which inherit from AutoMapper.Profile
                cfg => cfg.AddMaps(thisAssembly)
            );
        }
    }
}
