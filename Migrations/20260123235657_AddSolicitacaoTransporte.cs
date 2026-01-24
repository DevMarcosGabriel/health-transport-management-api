using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace health_transport_management.api.Migrations
{
    /// <inheritdoc />
    public partial class AddSolicitacaoTransporte : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SolicitacaoTransporte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    UnidadeOrigemId = table.Column<int>(type: "int", nullable: false),
                    UnidadeDestinoId = table.Column<int>(type: "int", nullable: false),
                    DataSolicitacao = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataAtendimento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DataRetorno = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NecessitaAcompanhante = table.Column<bool>(type: "bit", nullable: false),
                    Status = table.Column<int>(type: "int", nullable: false),
                    Observacao = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SolicitacaoTransporte", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SolicitacaoTransporte_Paciente_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Paciente",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_SolicitacaoTransporte_Pessoa_UnidadeDestinoId",
                        column: x => x.UnidadeDestinoId,
                        principalTable: "Pessoa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SolicitacaoTransporte_Pessoa_UnidadeOrigemId",
                        column: x => x.UnidadeOrigemId,
                        principalTable: "Pessoa",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_SolicitacaoTransporte_PacienteId_DataAtendimento_UnidadeDestinoId",
                table: "SolicitacaoTransporte",
                columns: new[] { "PacienteId", "DataAtendimento", "UnidadeDestinoId" });

            migrationBuilder.CreateIndex(
                name: "IX_SolicitacaoTransporte_UnidadeDestinoId",
                table: "SolicitacaoTransporte",
                column: "UnidadeDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_SolicitacaoTransporte_UnidadeOrigemId",
                table: "SolicitacaoTransporte",
                column: "UnidadeOrigemId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SolicitacaoTransporte");
        }
    }
}
