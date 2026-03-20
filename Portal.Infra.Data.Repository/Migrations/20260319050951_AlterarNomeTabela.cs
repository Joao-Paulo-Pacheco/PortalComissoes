using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Portal.Infra.Data.Repository.Migrations
{
    /// <inheritdoc />
    public partial class AlterarNomeTabela : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "P_INVOICES",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Numero = table.Column<int>(type: "INTEGER", maxLength: 30, nullable: false),
                    DataEmissao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    VendedorId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Cliente = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    DocumentoCliente = table.Column<string>(type: "TEXT", maxLength: 14, nullable: false),
                    ValorTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    Observacoes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_P_INVOICES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_P_INVOICES_P_VENDEDORES_VendedorId",
                        column: x => x.VendedorId,
                        principalTable: "P_VENDEDORES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "P_COMISSOES",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    InvoiceId = table.Column<Guid>(type: "TEXT", nullable: false),
                    ValorBase = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    PercentualAplicado = table.Column<decimal>(type: "decimal(5,2)", nullable: false),
                    ValorComissao = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<int>(type: "INTEGER", nullable: false),
                    DataCalculo = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DataPagamento = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_P_COMISSOES", x => x.Id);
                    table.ForeignKey(
                        name: "FK_P_COMISSOES_P_INVOICES_InvoiceId",
                        column: x => x.InvoiceId,
                        principalTable: "P_INVOICES",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_P_COMISSOES_InvoiceId",
                table: "P_COMISSOES",
                column: "InvoiceId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_P_INVOICES_Numero",
                table: "P_INVOICES",
                column: "Numero",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_P_INVOICES_VendedorId",
                table: "P_INVOICES",
                column: "VendedorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "P_COMISSOES");

            migrationBuilder.DropTable(
                name: "P_INVOICES");
        }
    }
}
