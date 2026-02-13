using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class dropColumnWithWrongSpelling : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ReferedBy",
                table: "userIntakes");

            migrationBuilder.DropColumn(
                name: "ReferedDate",
                table: "userIntakes");

            migrationBuilder.DropColumn(
                name: "ReferralMail",
                table: "userIntakes");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ReferedBy",
                table: "userIntakes",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ReferedDate",
                table: "userIntakes",
                type: "datetime(6)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReferralMail",
                table: "userIntakes",
                type: "longtext",
                nullable: true);
        }
    }
}
