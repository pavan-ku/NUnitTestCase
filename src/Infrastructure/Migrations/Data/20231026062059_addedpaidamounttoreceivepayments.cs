using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class addedpaidamounttoreceivepayments : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PaymentReason",
                table: "ReceivePayment",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<double>(
                name: "Balance",
                table: "ReceivePayment",
                type: "double",
                nullable: true);

            migrationBuilder.AddColumn<double>(
                name: "PaidAmount",
                table: "ReceivePayment",
                type: "double",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Balance",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "PaidAmount",
                table: "ReceivePayment");

            migrationBuilder.AlterColumn<string>(
                name: "PaymentReason",
                table: "ReceivePayment",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext");
        }
    }
}
