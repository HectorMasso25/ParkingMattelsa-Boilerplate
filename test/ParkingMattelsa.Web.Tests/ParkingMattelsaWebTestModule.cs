using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using ParkingMattelsa.EntityFrameworkCore;
using ParkingMattelsa.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace ParkingMattelsa.Web.Tests
{
    [DependsOn(
        typeof(ParkingMattelsaWebMvcModule),
        typeof(AbpAspNetCoreTestBaseModule)
    )]
    public class ParkingMattelsaWebTestModule : AbpModule
    {
        public ParkingMattelsaWebTestModule(ParkingMattelsaEntityFrameworkModule abpProjectNameEntityFrameworkModule)
        {
            abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
        } 
        
        public override void PreInitialize()
        {
            Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(ParkingMattelsaWebTestModule).GetAssembly());
        }
        
        public override void PostInitialize()
        {
            IocManager.Resolve<ApplicationPartManager>()
                .AddApplicationPartsIfNotAddedBefore(typeof(ParkingMattelsaWebMvcModule).Assembly);
        }
    }
}