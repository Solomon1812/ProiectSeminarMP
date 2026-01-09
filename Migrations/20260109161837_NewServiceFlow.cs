using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectSeminarMP.Migrations
{
    /// <inheritdoc />
    public partial class NewServiceFlow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Service_ServiceID",
                table: "Appointment");

            migrationBuilder.DropIndex(
                name: "IX_Feedback_AppointmentID",
                table: "Feedback");

            migrationBuilder.RenameColumn(
                name: "Date",
                table: "Appointment",
                newName: "RequestDate");

            migrationBuilder.AddColumn<int>(
                name: "DurationHours",
                table: "Service",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<int>(
                name: "Status",
                table: "Appointment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "ServiceID",
                table: "Appointment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ClientID",
                table: "Appointment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<DateTime>(
                name: "FinishDate",
                table: "Appointment",
                type: "datetime2",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Feedback_AppointmentID",
                table: "Feedback",
                column: "AppointmentID",
                unique: true,
                filter: "[AppointmentID] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Appointment_ClientID",
                table: "Appointment",
                column: "ClientID");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Client_ClientID",
                table: "Appointment",
                column: "ClientID",
                principalTable: "Client",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Service_ServiceID",
                table: "Appointment",
                column: "ServiceID",
                principalTable: "Service",
                principalColumn: "ID",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Client_ClientID",
                table: "Appointment");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointment_Service_ServiceID",
                table: "Appointment");

            migrationBuilder.DropIndex(
                name: "IX_Feedback_AppointmentID",
                table: "Feedback");

            migrationBuilder.DropIndex(
                name: "IX_Appointment_ClientID",
                table: "Appointment");

            migrationBuilder.DropColumn(
                name: "DurationHours",
                table: "Service");

            migrationBuilder.DropColumn(
                name: "ClientID",
                table: "Appointment");

            migrationBuilder.DropColumn(
                name: "FinishDate",
                table: "Appointment");

            migrationBuilder.RenameColumn(
                name: "RequestDate",
                table: "Appointment",
                newName: "Date");

            migrationBuilder.AlterColumn<string>(
                name: "Status",
                table: "Appointment",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "ServiceID",
                table: "Appointment",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.CreateIndex(
                name: "IX_Feedback_AppointmentID",
                table: "Feedback",
                column: "AppointmentID");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointment_Service_ServiceID",
                table: "Appointment",
                column: "ServiceID",
                principalTable: "Service",
                principalColumn: "ID");
        }
    }
}
