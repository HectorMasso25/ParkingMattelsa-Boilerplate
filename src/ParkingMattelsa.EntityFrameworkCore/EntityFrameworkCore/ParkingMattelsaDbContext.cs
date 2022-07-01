using Microsoft.EntityFrameworkCore;
using Abp.Zero.EntityFrameworkCore;
using ParkingMattelsa.Authorization.Roles;
using ParkingMattelsa.Authorization.Users;
using ParkingMattelsa.MultiTenancy;
using Abp.Localization;
using System;
using ParkingMattelsa.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace ParkingMattelsa.EntityFrameworkCore
{
    public class ParkingMattelsaDbContext : AbpZeroDbContext<Tenant, Role, User, ParkingMattelsaDbContext>
    {
        /* Define a DbSet for each entity of the application */

        public DbSet<Empleado> Empleados { get; set; }

        public DbSet<TipoVehiculo> TipoVehiculo { get; set; }

        public DbSet<Celda> Celda { get; set; }

        public DbSet<Vehiculo> Vehiculos { get; set; }


        public DbSet<Registro> Registro { get; set; }
        public ParkingMattelsaDbContext(DbContextOptions<ParkingMattelsaDbContext> options)
            : base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
            AppContext.SetSwitch("Npgsql.DisableDateTimeInfinityConversions", true);
           
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            

            modelBuilder.Entity<ApplicationLanguageText>()
                .Property(p => p.Value)
                .HasMaxLength(100); // any integer that is smaller than 10485760

           
            base.OnModelCreating(modelBuilder);
        }
    }
}
