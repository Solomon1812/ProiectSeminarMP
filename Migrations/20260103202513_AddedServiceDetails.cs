using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectSeminarMP.Migrations
{
    /// <inheritdoc />
    public partial class AddedServiceDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Descriere",
                table: "Service",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ImagineUrl",
                table: "Service",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Descriere",
                table: "Service");

            migrationBuilder.DropColumn(
                name: "ImagineUrl",
                table: "Service");
        }
    }
}
