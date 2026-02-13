using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class AddedUserIdSuperbill : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                table: "SuperBills",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserId",
                table: "SuperBills");
        }
    }
}
