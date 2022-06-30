using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingMattelsa.Migrations
{
    public partial class Test : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_vehiculo_empleado_EmpleadoCc",
                table: "vehiculo");

            migrationBuilder.DropForeignKey(
                name: "FK_vehiculo_tipo_vehiculo_TipoVehiculoId",
                table: "vehiculo");

            migrationBuilder.AlterColumn<int>(
                name: "TipoVehiculoId",
                table: "vehiculo",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "EmpleadoCc",
                table: "vehiculo",
                type: "integer",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "integer",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_vehiculo_empleado_EmpleadoCc",
                table: "vehiculo",
                column: "EmpleadoCc",
                principalTable: "empleado",
                principalColumn: "cc",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_vehiculo_tipo_vehiculo_TipoVehiculoId",
                table: "vehiculo",
                column: "TipoVehiculoId",
                principalTable: "tipo_vehiculo",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_vehiculo_empleado_EmpleadoCc",
                table: "vehiculo");

            migrationBuilder.DropForeignKey(
                name: "FK_vehiculo_tipo_vehiculo_TipoVehiculoId",
                table: "vehiculo");

            migrationBuilder.AlterColumn<int>(
                name: "TipoVehiculoId",
                table: "vehiculo",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AlterColumn<int>(
                name: "EmpleadoCc",
                table: "vehiculo",
                type: "integer",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "integer");

            migrationBuilder.AddForeignKey(
                name: "FK_vehiculo_empleado_EmpleadoCc",
                table: "vehiculo",
                column: "EmpleadoCc",
                principalTable: "empleado",
                principalColumn: "cc");

            migrationBuilder.AddForeignKey(
                name: "FK_vehiculo_tipo_vehiculo_TipoVehiculoId",
                table: "vehiculo",
                column: "TipoVehiculoId",
                principalTable: "tipo_vehiculo",
                principalColumn: "id");
        }
    }
}
