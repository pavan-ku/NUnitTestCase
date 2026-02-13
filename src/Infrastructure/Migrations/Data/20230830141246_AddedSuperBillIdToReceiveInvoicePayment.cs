using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class AddedSuperBillIdToReceiveInvoicePayment : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "SuperBillId",
                table: "ReceiveInvoicePayment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ReceiveInvoicePayment_SuperBillId",
                table: "ReceiveInvoicePayment",
                column: "SuperBillId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceiveInvoicePayment_SuperBills_SuperBillId",
                table: "ReceiveInvoicePayment",
                column: "SuperBillId",
                principalTable: "SuperBills",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceiveInvoicePayment_SuperBills_SuperBillId",
                table: "ReceiveInvoicePayment");

            migrationBuilder.DropIndex(
                name: "IX_ReceiveInvoicePayment_SuperBillId",
                table: "ReceiveInvoicePayment");

            migrationBuilder.DropColumn(
                name: "SuperBillId",
                table: "ReceiveInvoicePayment");
        }
    }
}
