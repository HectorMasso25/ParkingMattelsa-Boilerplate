using Microsoft.EntityFrameworkCore;
using Abp.Zero.EntityFrameworkCore;
using ParkingMattelsa.Authorization.Roles;
using ParkingMattelsa.Authorization.Users;
using ParkingMattelsa.MultiTenancy;

namespace ParkingMattelsa.EntityFrameworkCore
{
    public class ParkingMattelsaDbContext : AbpZeroDbContext<Tenant, Role, User, ParkingMattelsaDbContext>
    {
        /* Define a DbSet for each entity of the application */
        
        public ParkingMattelsaDbContext(DbContextOptions<ParkingMattelsaDbContext> options)
            : base(options)
        {
        }
    }
}
