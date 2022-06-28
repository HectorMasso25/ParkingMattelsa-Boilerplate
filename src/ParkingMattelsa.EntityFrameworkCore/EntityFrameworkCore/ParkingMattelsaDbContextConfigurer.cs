using System.Data.Common;
using Microsoft.EntityFrameworkCore;

namespace ParkingMattelsa.EntityFrameworkCore
{
    public static class ParkingMattelsaDbContextConfigurer
    {
        public static void Configure(DbContextOptionsBuilder<ParkingMattelsaDbContext> builder, string connectionString)
        {
            builder.UseSqlServer(connectionString);
        }

        public static void Configure(DbContextOptionsBuilder<ParkingMattelsaDbContext> builder, DbConnection connection)
        {
            builder.UseSqlServer(connection);
        }
    }
}
