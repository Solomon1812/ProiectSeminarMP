using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectSeminarMP.Migrations
{
    /// <inheritdoc />
    public partial class ModifServiceDetails : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImagineUrl",
                table: "Service",
                newName: "ImageUrl");

            migrationBuilder.RenameColumn(
                name: "Descriere",
                table: "Service",
                newName: "Description");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "ImageUrl",
                table: "Service",
                newName: "ImagineUrl");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Service",
                newName: "Descriere");
        }
    }
}
