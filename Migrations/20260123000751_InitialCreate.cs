using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace health_transport_management.api.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CoresPredominantes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CoresPredominantes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Motoristas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Motoristas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposTransporte",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Descricao = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposTransporte", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Ufs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Sigla = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ufs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Transportes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Placa = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    AnoFabricacao = table.Column<int>(type: "int", nullable: false),
                    MarcaModelo = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Identificacao = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TipoTransporteId = table.Column<int>(type: "int", nullable: false),
                    CorPredominanteId = table.Column<int>(type: "int", nullable: false),
                    Categoria = table.Column<int>(type: "int", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transportes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transportes_CoresPredominantes_CorPredominanteId",
                        column: x => x.CorPredominanteId,
                        principalTable: "CoresPredominantes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Transportes_TiposTransporte_TipoTransporteId",
                        column: x => x.TipoTransporteId,
                        principalTable: "TiposTransporte",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Municipios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    UfId = table.Column<int>(type: "int", nullable: false),
                    Ativo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Municipios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Municipios_Ufs_UfId",
                        column: x => x.UfId,
                        principalTable: "Ufs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Linhas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nome = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MunicipioOrigemId = table.Column<int>(type: "int", nullable: false),
                    MunicipioDestinoId = table.Column<int>(type: "int", nullable: false),
                    DuracaoViagemHoras = table.Column<int>(type: "int", nullable: false),
                    DistanciaKm = table.Column<int>(type: "int", nullable: false),
                    DescricaoRoteiro = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Ativa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Linhas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Linhas_Municipios_MunicipioDestinoId",
                        column: x => x.MunicipioDestinoId,
                        principalTable: "Municipios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Linhas_Municipios_MunicipioOrigemId",
                        column: x => x.MunicipioOrigemId,
                        principalTable: "Municipios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Escalas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataEscala = table.Column<DateOnly>(type: "date", nullable: false),
                    HoraSaida = table.Column<TimeOnly>(type: "time", nullable: false),
                    LinhaId = table.Column<int>(type: "int", nullable: false),
                    MotoristaId = table.Column<int>(type: "int", nullable: false),
                    Ativa = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Escalas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Escalas_Linhas_LinhaId",
                        column: x => x.LinhaId,
                        principalTable: "Linhas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Escalas_Motoristas_MotoristaId",
                        column: x => x.MotoristaId,
                        principalTable: "Motoristas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "CoresPredominantes",
                columns: new[] { "Id", "Ativo", "Descricao" },
                values: new object[,]
                {
                    { 1, true, "Azul" },
                    { 2, true, "Branco" },
                    { 3, true, "Verde" },
                    { 4, true, "Vermelho" }
                });

            migrationBuilder.InsertData(
                table: "TiposTransporte",
                columns: new[] { "Id", "Ativo", "Descricao" },
                values: new object[,]
                {
                    { 1, true, "Ônibus" },
                    { 2, true, "Van" }
                });

            migrationBuilder.InsertData(
                table: "Ufs",
                columns: new[] { "Id", "Ativo", "Nome", "Sigla" },
                values: new object[] { 1, true, "Bahia", "BA" });

            migrationBuilder.InsertData(
                table: "Municipios",
                columns: new[] { "Id", "Ativo", "Nome", "UfId" },
                values: new object[,]
                {
                    { 1, true, "Ilhéus", 1 },
                    { 2, true, "Salvador", 1 },
                    { 3, true, "Teixeira de Freitas", 1 },
                    { 4, true, "Juazeiro", 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Escalas_LinhaId_DataEscala_HoraSaida",
                table: "Escalas",
                columns: new[] { "LinhaId", "DataEscala", "HoraSaida" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Escalas_MotoristaId",
                table: "Escalas",
                column: "MotoristaId");

            migrationBuilder.CreateIndex(
                name: "IX_Linhas_MunicipioDestinoId",
                table: "Linhas",
                column: "MunicipioDestinoId");

            migrationBuilder.CreateIndex(
                name: "IX_Linhas_MunicipioOrigemId_MunicipioDestinoId",
                table: "Linhas",
                columns: new[] { "MunicipioOrigemId", "MunicipioDestinoId" });

            migrationBuilder.CreateIndex(
                name: "IX_Municipios_Nome_UfId",
                table: "Municipios",
                columns: new[] { "Nome", "UfId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Municipios_UfId",
                table: "Municipios",
                column: "UfId");

            migrationBuilder.CreateIndex(
                name: "IX_Transportes_CorPredominanteId",
                table: "Transportes",
                column: "CorPredominanteId");

            migrationBuilder.CreateIndex(
                name: "IX_Transportes_Placa",
                table: "Transportes",
                column: "Placa",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Transportes_TipoTransporteId",
                table: "Transportes",
                column: "TipoTransporteId");

            migrationBuilder.CreateIndex(
                name: "IX_Ufs_Sigla",
                table: "Ufs",
                column: "Sigla",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Escalas");

            migrationBuilder.DropTable(
                name: "Transportes");

            migrationBuilder.DropTable(
                name: "Linhas");

            migrationBuilder.DropTable(
                name: "Motoristas");

            migrationBuilder.DropTable(
                name: "CoresPredominantes");

            migrationBuilder.DropTable(
                name: "TiposTransporte");

            migrationBuilder.DropTable(
                name: "Municipios");

            migrationBuilder.DropTable(
                name: "Ufs");
        }
    }
}
