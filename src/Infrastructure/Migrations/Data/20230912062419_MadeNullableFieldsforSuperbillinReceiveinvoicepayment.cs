using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class MadeNullableFieldsforSuperbillinReceiveinvoicepayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceiveInvoicePayment_SuperBills_SuperBillId",
                table: "ReceiveInvoicePayment");

            migrationBuilder.AlterColumn<int>(
                name: "SuperBillId",
                table: "ReceiveInvoicePayment",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiveInvoicePayment_SuperBills_SuperBillId",
                table: "ReceiveInvoicePayment",
                column: "SuperBillId",
                principalTable: "SuperBills",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceiveInvoicePayment_SuperBills_SuperBillId",
                table: "ReceiveInvoicePayment");

            migrationBuilder.AlterColumn<int>(
                name: "SuperBillId",
                table: "ReceiveInvoicePayment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiveInvoicePayment_SuperBills_SuperBillId",
                table: "ReceiveInvoicePayment",
                column: "SuperBillId",
                principalTable: "SuperBills",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
