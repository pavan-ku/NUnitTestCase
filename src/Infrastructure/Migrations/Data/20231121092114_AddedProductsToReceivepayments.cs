using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class AddedProductsToReceivepayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceivePayment_ServicePricingDb_ServicePricingDbId",
                table: "ReceivePayment");

            migrationBuilder.AlterColumn<int>(
                name: "ServicePricingDbId",
                table: "ReceivePayment",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<int>(
                name: "PaymentReason",
                table: "ReceivePayment",
                type: "int",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");

            migrationBuilder.AddColumn<int>(
                name: "SupplementaryProductMasterId",
                table: "ReceivePayment",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePayment_SupplementaryProductMasterId",
                table: "ReceivePayment",
                column: "SupplementaryProductMasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivePayment_ServicePricingDb_ServicePricingDbId",
                table: "ReceivePayment",
                column: "ServicePricingDbId",
                principalTable: "ServicePricingDb",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivePayment_SupplementaryProductMaster_SupplementaryProdu~",
                table: "ReceivePayment",
                column: "SupplementaryProductMasterId",
                principalTable: "SupplementaryProductMaster",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceivePayment_ServicePricingDb_ServicePricingDbId",
                table: "ReceivePayment");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceivePayment_SupplementaryProductMaster_SupplementaryProdu~",
                table: "ReceivePayment");

            migrationBuilder.DropIndex(
                name: "IX_ReceivePayment_SupplementaryProductMasterId",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "SupplementaryProductMasterId",
                table: "ReceivePayment");

            migrationBuilder.AlterColumn<int>(
                name: "ServicePricingDbId",
                table: "ReceivePayment",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PaymentReason",
                table: "ReceivePayment",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivePayment_ServicePricingDb_ServicePricingDbId",
                table: "ReceivePayment",
                column: "ServicePricingDbId",
                principalTable: "ServicePricingDb",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
