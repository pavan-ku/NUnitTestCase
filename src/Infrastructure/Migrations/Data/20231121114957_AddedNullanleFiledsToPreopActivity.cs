using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class AddedNullanleFiledsToPreopActivity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_preOpbyInsuranceandCareplans_CarePlans_CarePlanId",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.DropForeignKey(
                name: "FK_preOpbyInsuranceandCareplans_VOBs_VOBId",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.AlterColumn<int>(
                name: "VOBId",
                table: "preOpbyInsuranceandCareplans",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "CarePlanId",
                table: "preOpbyInsuranceandCareplans",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_preOpbyInsuranceandCareplans_CarePlans_CarePlanId",
                table: "preOpbyInsuranceandCareplans",
                column: "CarePlanId",
                principalTable: "CarePlans",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_preOpbyInsuranceandCareplans_VOBs_VOBId",
                table: "preOpbyInsuranceandCareplans",
                column: "VOBId",
                principalTable: "VOBs",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_preOpbyInsuranceandCareplans_CarePlans_CarePlanId",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.DropForeignKey(
                name: "FK_preOpbyInsuranceandCareplans_VOBs_VOBId",
                table: "preOpbyInsuranceandCareplans");

            migrationBuilder.AlterColumn<int>(
                name: "VOBId",
                table: "preOpbyInsuranceandCareplans",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<int>(
                name: "CarePlanId",
                table: "preOpbyInsuranceandCareplans",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_preOpbyInsuranceandCareplans_CarePlans_CarePlanId",
                table: "preOpbyInsuranceandCareplans",
                column: "CarePlanId",
                principalTable: "CarePlans",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_preOpbyInsuranceandCareplans_VOBs_VOBId",
                table: "preOpbyInsuranceandCareplans",
                column: "VOBId",
                principalTable: "VOBs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
