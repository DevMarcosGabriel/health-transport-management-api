using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace health_transport_management.api.Migrations
{
    /// <inheritdoc />
    public partial class AddAgendamentoTransporte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "AgendamentoTransporte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SolicitacaoTransporteId = table.Column<int>(type: "int", nullable: false),
                    EscalaId = table.Column<int>(type: "int", nullable: false),
                    DataAgendamento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AgendamentoTransporte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AgendamentoTransporte_Escalas_EscalaId",
                        column: x => x.EscalaId,
                        principalTable: "Escalas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_AgendamentoTransporte_SolicitacaoTransporte_SolicitacaoTransporteId",
                        column: x => x.SolicitacaoTransporteId,
                        principalTable: "SolicitacaoTransporte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_AgendamentoTransporte_EscalaId",
                table: "AgendamentoTransporte",
                column: "EscalaId");

            migrationBuilder.CreateIndex(
                name: "IX_AgendamentoTransporte_SolicitacaoTransporteId_Ativo",
                table: "AgendamentoTransporte",
                columns: new[] { "SolicitacaoTransporteId", "Ativo" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AgendamentoTransporte");
        }
    }
}
