using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectSeminarMP.Migrations
{
    /// <inheritdoc />
    public partial class AddedPlateNumberCar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PlateNumber",
                table: "Car",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PlateNumber",
                table: "Car");
        }
    }
}
