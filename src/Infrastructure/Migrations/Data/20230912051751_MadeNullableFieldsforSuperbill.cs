using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class MadeNullableFieldsforSuperbill : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceivePayment_SuperBills_SuperBillId",
                table: "ReceivePayment");

            migrationBuilder.AlterColumn<int>(
                name: "SuperBillId",
                table: "ReceivePayment",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivePayment_SuperBills_SuperBillId",
                table: "ReceivePayment",
                column: "SuperBillId",
                principalTable: "SuperBills",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceivePayment_SuperBills_SuperBillId",
                table: "ReceivePayment");

            migrationBuilder.AlterColumn<int>(
                name: "SuperBillId",
                table: "ReceivePayment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivePayment_SuperBills_SuperBillId",
                table: "ReceivePayment",
                column: "SuperBillId",
                principalTable: "SuperBills",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
