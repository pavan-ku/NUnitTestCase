using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class UserIntake : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "userIntakes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    UserId = table.Column<Guid>(type: "char(36)", nullable: false),
                    YourQuery = table.Column<string>(type: "longtext", nullable: true),
                    Module = table.Column<int>(type: "int", nullable: true),
                    SubModule = table.Column<int>(type: "int", nullable: true),
                    EmployerName = table.Column<string>(type: "longtext", nullable: true),
                    ReferedBy = table.Column<string>(type: "longtext", nullable: true),
                    ReferralMail = table.Column<string>(type: "longtext", nullable: true),
                    ReferedDate = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    LastRegistration = table.Column<DateTime>(type: "datetime(6)", nullable: true),
                    SelectService = table.Column<string>(type: "longtext", nullable: true),
                    CreatedBy = table.Column<Guid>(type: "char(36)", nullable: false),
                    UpdatedBy = table.Column<Guid>(type: "char(36)", nullable: false),
                    DeletedBy = table.Column<Guid>(type: "char(36)", nullable: false),
                    UpdatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    DeletedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    IsDeleted = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    IsActive = table.Column<bool>(type: "tinyint(1)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_userIntakes", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "userIntakes");
        }
    }
}
