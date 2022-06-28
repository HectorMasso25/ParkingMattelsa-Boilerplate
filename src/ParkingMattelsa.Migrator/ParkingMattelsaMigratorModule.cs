using Microsoft.Extensions.Configuration;
using Castle.MicroKernel.Registration;
using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using ParkingMattelsa.Configuration;
using ParkingMattelsa.EntityFrameworkCore;
using ParkingMattelsa.Migrator.DependencyInjection;

namespace ParkingMattelsa.Migrator
{
    [DependsOn(typeof(ParkingMattelsaEntityFrameworkModule))]
    public class ParkingMattelsaMigratorModule : AbpModule
    {
        private readonly IConfigurationRoot _appConfiguration;

        public ParkingMattelsaMigratorModule(ParkingMattelsaEntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

            _appConfiguration = AppConfigurations.Get(
                typeof(ParkingMattelsaMigratorModule).GetAssembly().GetDirectoryPathOrNull()
            );
        }

        public override void PreInitialize()
        {
            Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
                ParkingMattelsaConsts.ConnectionStringName
            );

            Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
            Configuration.ReplaceService(
                typeof(IEventBus), 
                () => IocManager.IocContainer.Register(
                    Component.For<IEventBus>().Instance(NullEventBus.Instance)
                )
            );
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(ParkingMattelsaMigratorModule).GetAssembly());
            ServiceCollectionRegistrar.Register(IocManager);
        }
    }
}
