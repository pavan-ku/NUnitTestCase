using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class removedrelationforcustomrolesId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_GoalsForRoles_CustomRoles_CustomRolesId",
                table: "GoalsForRoles");

            migrationBuilder.DropIndex(
                name: "IX_GoalsForRoles_CustomRolesId",
                table: "GoalsForRoles");

            migrationBuilder.DropColumn(
                name: "CustomRolesId",
                table: "GoalsForRoles");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "CustomRolesId",
                table: "GoalsForRoles",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_GoalsForRoles_CustomRolesId",
                table: "GoalsForRoles",
                column: "CustomRolesId");

            migrationBuilder.AddForeignKey(
                name: "FK_GoalsForRoles_CustomRoles_CustomRolesId",
                table: "GoalsForRoles",
                column: "CustomRolesId",
                principalTable: "CustomRoles",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
