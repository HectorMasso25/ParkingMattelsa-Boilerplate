using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ParkingMattelsa.Migrations
{
    public partial class updateModels : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NombreProp",
                table: "vehiculo");

            migrationBuilder.DropColumn(
                name: "NombreTipo",
                table: "vehiculo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NombreProp",
                table: "vehiculo",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NombreTipo",
                table: "vehiculo",
                type: "text",
                nullable: true);
        }
    }
}
