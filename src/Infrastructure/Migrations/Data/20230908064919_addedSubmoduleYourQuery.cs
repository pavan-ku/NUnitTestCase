using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class addedSubmoduleYourQuery : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Referral",
                table: "VoluntaryCalls",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "YourQuery",
                table: "VoluntaryCalls",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "SubModule",
                table: "VoluntaryAppointment",
                type: "longtext",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "SelectService",
                table: "ReferralRegistrations",
                type: "longtext",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<string>(
                name: "Referral",
                table: "ContactUs",
                type: "longtext",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Referral",
                table: "VoluntaryCalls");

            migrationBuilder.DropColumn(
                name: "YourQuery",
                table: "VoluntaryCalls");

            migrationBuilder.DropColumn(
                name: "SubModule",
                table: "VoluntaryAppointment");

            migrationBuilder.DropColumn(
                name: "Referral",
                table: "ContactUs");

            migrationBuilder.AlterColumn<int>(
                name: "SelectService",
                table: "ReferralRegistrations",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(string),
                oldType: "longtext",
                oldNullable: true);
        }
    }
}
