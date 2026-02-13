using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

namespace Naava.Infrastructure.Migrations.Data
{
    /// <inheritdoc />
    public partial class addedRPCompositeTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_ReceivePayment_RecievePaymentId",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Payments_RecievePaymentId",
                table: "Payments");

            migrationBuilder.DropColumn(
                name: "RecievePaymentId",
                table: "Payments");

            migrationBuilder.CreateTable(
                name: "RPPayments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ReceivePaymentId = table.Column<int>(type: "int", nullable: false),
                    PaymentId = table.Column<int>(type: "int", nullable: false),
                    IsPartial = table.Column<bool>(type: "tinyint(1)", nullable: false),
                    Amount = table.Column<double>(type: "double", nullable: false),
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
                    table.PrimaryKey("PK_RPPayments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RPPayments_Payments_PaymentId",
                        column: x => x.PaymentId,
                        principalTable: "Payments",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RPPayments_ReceivePayment_ReceivePaymentId",
                        column: x => x.ReceivePaymentId,
                        principalTable: "ReceivePayment",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                })
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_RPPayments_PaymentId",
                table: "RPPayments",
                column: "PaymentId");

            migrationBuilder.CreateIndex(
                name: "IX_RPPayments_ReceivePaymentId",
                table: "RPPayments",
                column: "ReceivePaymentId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RPPayments");

            migrationBuilder.AddColumn<int>(
                name: "RecievePaymentId",
                table: "Payments",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Payments_RecievePaymentId",
                table: "Payments",
                column: "RecievePaymentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_ReceivePayment_RecievePaymentId",
                table: "Payments",
                column: "RecievePaymentId",
                principalTable: "ReceivePayment",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
