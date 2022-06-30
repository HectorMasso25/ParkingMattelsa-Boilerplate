using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingMattelsa.Migrations
{
    public partial class PruebaLlavesForaneas : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TipoVehiculoId",
                table: "vehiculo",
                type: "integer",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_vehiculo_TipoVehiculoId",
                table: "vehiculo",
                column: "TipoVehiculoId");

            migrationBuilder.AddForeignKey(
                name: "FK_vehiculo_tipo_vehiculo_TipoVehiculoId",
                table: "vehiculo",
                column: "TipoVehiculoId",
                principalTable: "tipo_vehiculo",
                principalColumn: "id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_vehiculo_tipo_vehiculo_TipoVehiculoId",
                table: "vehiculo");

            migrationBuilder.DropIndex(
                name: "IX_vehiculo_TipoVehiculoId",
                table: "vehiculo");

            migrationBuilder.DropColumn(
                name: "TipoVehiculoId",
                table: "vehiculo");
        }
    }
}
