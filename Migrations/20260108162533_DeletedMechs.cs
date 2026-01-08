using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectSeminarMP.Migrations
{
    /// <inheritdoc />
    public partial class DeletedMechs : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Mechanic_MechanicID",
                table: "Appointment");

            migrationBuilder.DropTable(
                name: "Mechanic");

            migrationBuilder.DropIndex(
                name: "IX_Appointment_MechanicID",
                table: "Appointment");

            migrationBuilder.DropColumn(
                name: "MechanicID",
                table: "Appointment");

            migrationBuilder.CreateTable(
                name: "Feedback",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Comment = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Rating = table.Column<int>(type: "int", nullable: false),
                    DatePosted = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppointmentID = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Feedback", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Feedback_Appointment_AppointmentID",
                        column: x => x.AppointmentID,
                        principalTable: "Appointment",
                        principalColumn: "ID");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Feedback_AppointmentID",
                table: "Feedback",
                column: "AppointmentID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Feedback");

            migrationBuilder.AddColumn<int>(
                name: "MechanicID",
                table: "Appointment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Mechanic",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Job = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mechanic", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_MechanicID",
                table: "Appointment",
                column: "MechanicID");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Mechanic_MechanicID",
                table: "Appointment",
                column: "MechanicID",
                principalTable: "Mechanic",
                principalColumn: "ID");
        }
    }
}
