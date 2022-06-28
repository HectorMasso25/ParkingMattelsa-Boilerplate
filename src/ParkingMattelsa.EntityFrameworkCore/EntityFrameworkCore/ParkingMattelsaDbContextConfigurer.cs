using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace ParkingMattelsa.EntityFrameworkCore
{
    public static class ParkingMattelsaDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<ParkingMattelsaDbContext> builder, string connectionString)
        {
            builder.UseNpgsql(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<ParkingMattelsaDbContext> builder, DbConnection connection)
        {
            builder.UseNpgsql(connection);
        }
    }
}
