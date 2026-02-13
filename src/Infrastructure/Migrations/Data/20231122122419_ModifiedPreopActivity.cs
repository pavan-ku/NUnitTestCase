using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class ModifiedPreopActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ByVOB",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.AddColumn<DateTime>(
                name: "CompletedDate",
                table: "preOpbyInsuranceandCareplans",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<DateTime>(
                name: "DueDate",
                table: "preOpbyInsuranceandCareplans",
                type: "datetime(6)",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.AddColumn<string>(
                name: "PreOPActivitiesName",
                table: "preOpbyInsuranceandCareplans",
                type: "varchar(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UploadDocuments",
                table: "preOpbyInsuranceandCareplans",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "preOpbyInsuranceandCareplans",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.AddColumn<bool>(
                name: "isCompleted",
                table: "preOpbyInsuranceandCareplans",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CompletedDate",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.DropColumn(
                name: "DueDate",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.DropColumn(
                name: "PreOPActivitiesName",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.DropColumn(
                name: "UploadDocuments",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.DropColumn(
                name: "isCompleted",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.AddColumn<string>(
                name: "ByVOB",
                table: "preOpbyInsuranceandCareplans",
                type: "longtext",
                nullable: false);
        }
    }
}
