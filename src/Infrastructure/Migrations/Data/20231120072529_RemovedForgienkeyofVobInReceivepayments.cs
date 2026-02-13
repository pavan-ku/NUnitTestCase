using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class RemovedForgienkeyofVobInReceivepayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceivePayment_VOBs_VOBId",
                table: "ReceivePayment");

            migrationBuilder.DropIndex(
                name: "IX_ReceivePayment_VOBId",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "PaymentMode",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "VOBId",
                table: "ReceivePayment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymentMode",
                table: "ReceivePayment",
                type: "longtext",
                nullable: false);

            migrationBuilder.AddColumn<int>(
                name: "VOBId",
                table: "ReceivePayment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePayment_VOBId",
                table: "ReceivePayment",
                column: "VOBId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivePayment_VOBs_VOBId",
                table: "ReceivePayment",
                column: "VOBId",
                principalTable: "VOBs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
