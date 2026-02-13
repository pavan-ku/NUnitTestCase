using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class changesuploadhiredocument : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountType",
                table: "UploadHireDocuments");

            migrationBuilder.DropColumn(
                name: "AddressProof",
                table: "UploadHireDocuments");

            migrationBuilder.DropColumn(
                name: "CancelledCheque",
                table: "UploadHireDocuments");

            migrationBuilder.DropColumn(
                name: "CertificateDetails",
                table: "UploadHireDocuments");

            migrationBuilder.DropColumn(
                name: "LicenseImage",
                table: "UploadHireDocuments");

            migrationBuilder.DropColumn(
                name: "SsnImage",
                table: "UploadHireDocuments");

            migrationBuilder.DropColumn(
                name: "W4Form",
                table: "UploadHireDocuments");

            migrationBuilder.AddColumn<bool>(
                name: "FinalCheck",
                table: "UploadHireDocuments",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "FinalComment",
                table: "UploadHireDocuments",
                type: "varchar(300)",
                maxLength: 300,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "HireDocuments",
                table: "UploadHireDocuments",
                type: "varchar(3000)",
                maxLength: 3000,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "FinalCheck",
                table: "UploadHireDocuments");

            migrationBuilder.DropColumn(
                name: "FinalComment",
                table: "UploadHireDocuments");

            migrationBuilder.DropColumn(
                name: "HireDocuments",
                table: "UploadHireDocuments");

            migrationBuilder.AddColumn<string>(
                name: "AccountType",
                table: "UploadHireDocuments",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "AddressProof",
                table: "UploadHireDocuments",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "CancelledCheque",
                table: "UploadHireDocuments",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "CertificateDetails",
                table: "UploadHireDocuments",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "LicenseImage",
                table: "UploadHireDocuments",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "SsnImage",
                table: "UploadHireDocuments",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddColumn<string>(
                name: "W4Form",
                table: "UploadHireDocuments",
                type: "longtext",
                nullable: false);
        }
    }
}
