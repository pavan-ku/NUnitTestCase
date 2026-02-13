using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class SuperBill : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "ReceivePayment");

            migrationBuilder.AddColumn<int>(
                name: "PaymentStatus",
                table: "ReceivePayment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ServicePricingDbId",
                table: "ReceivePayment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "SuperBillId",
                table: "ReceivePayment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "Total",
                table: "ReceivePayment",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Units",
                table: "ReceivePayment",
                type: "longtext",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VOBId",
                table: "ReceivePayment",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "SuperBills",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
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
                    table.PrimaryKey("PK_SuperBills", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePayment_ServicePricingDbId",
                table: "ReceivePayment",
                column: "ServicePricingDbId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePayment_SuperBillId",
                table: "ReceivePayment",
                column: "SuperBillId");

            migrationBuilder.CreateIndex(
                name: "IX_ReceivePayment_VOBId",
                table: "ReceivePayment",
                column: "VOBId");

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivePayment_ServicePricingDb_ServicePricingDbId",
                table: "ReceivePayment",
                column: "ServicePricingDbId",
                principalTable: "ServicePricingDb",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivePayment_SuperBills_SuperBillId",
                table: "ReceivePayment",
                column: "SuperBillId",
                principalTable: "SuperBills",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ReceivePayment_VOBs_VOBId",
                table: "ReceivePayment",
                column: "VOBId",
                principalTable: "VOBs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ReceivePayment_ServicePricingDb_ServicePricingDbId",
                table: "ReceivePayment");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceivePayment_SuperBills_SuperBillId",
                table: "ReceivePayment");

            migrationBuilder.DropForeignKey(
                name: "FK_ReceivePayment_VOBs_VOBId",
                table: "ReceivePayment");

            migrationBuilder.DropTable(
                name: "SuperBills");

            migrationBuilder.DropIndex(
                name: "IX_ReceivePayment_ServicePricingDbId",
                table: "ReceivePayment");

            migrationBuilder.DropIndex(
                name: "IX_ReceivePayment_SuperBillId",
                table: "ReceivePayment");

            migrationBuilder.DropIndex(
                name: "IX_ReceivePayment_VOBId",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "PaymentStatus",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "ServicePricingDbId",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "SuperBillId",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "Total",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "Units",
                table: "ReceivePayment");

            migrationBuilder.DropColumn(
                name: "VOBId",
                table: "ReceivePayment");

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "ReceivePayment",
                type: "longtext",
                nullable: false);
        }
    }
}
