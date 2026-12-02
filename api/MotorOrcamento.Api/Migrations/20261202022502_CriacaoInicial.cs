using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MotorOrcamento.Api.Migrations
{
    /// <inheritdoc />
    public partial class CriacaoInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Documento = table.Column<string>(type: "TEXT", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "TEXT", maxLength: 150, nullable: true),
                    Porte = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orcamentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DataCriacao = table.Column<DateTime>(type: "TEXT", nullable: false),
                    ClienteId = table.Column<int>(type: "INTEGER", nullable: false),
                    Projeto = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Porte = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Moeda = table.Column<string>(type: "TEXT", maxLength: 3, nullable: false),
                    Nivel = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    ValorHora = table.Column<double>(type: "REAL", nullable: false),
                    FatorIA = table.Column<double>(type: "REAL", nullable: false),
                    ComplexidadeFront = table.Column<double>(type: "REAL", nullable: false),
                    ComplexidadeBack = table.Column<double>(type: "REAL", nullable: false),
                    MargemLucro = table.Column<double>(type: "REAL", nullable: false),
                    Aliquota = table.Column<double>(type: "REAL", nullable: false),
                    Criticidade = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    HorasSLA = table.Column<double>(type: "REAL", nullable: false),
                    CloudBase = table.Column<double>(type: "REAL", nullable: false),
                    TotalPF = table.Column<int>(type: "INTEGER", nullable: false),
                    PfHumano = table.Column<double>(type: "REAL", nullable: false),
                    PfIA = table.Column<double>(type: "REAL", nullable: false),
                    HorasBrutas = table.Column<int>(type: "INTEGER", nullable: false),
                    HorasPoupadasIA = table.Column<double>(type: "REAL", nullable: false),
                    HorasFinais = table.Column<double>(type: "REAL", nullable: false),
                    CustoTecnico = table.Column<double>(type: "REAL", nullable: false),
                    CustoComplexidade = table.Column<double>(type: "REAL", nullable: false),
                    CustoAjustadoPorte = table.Column<double>(type: "REAL", nullable: false),
                    ValorLucro = table.Column<double>(type: "REAL", nullable: false),
                    ValorImposto = table.Column<double>(type: "REAL", nullable: false),
                    PrecoFinal = table.Column<double>(type: "REAL", nullable: false),
                    PrazoSemanas = table.Column<int>(type: "INTEGER", nullable: false),
                    ValorSLA = table.Column<double>(type: "REAL", nullable: false),
                    TokensMes = table.Column<double>(type: "REAL", nullable: false),
                    RecorrenteCloud = table.Column<double>(type: "REAL", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orcamentos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orcamentos_Clientes_ClienteId",
                        column: x => x.ClienteId,
                        principalTable: "Clientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "OrcamentoModulos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OrcamentoId = table.Column<int>(type: "INTEGER", nullable: false),
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Horas = table.Column<int>(type: "INTEGER", nullable: false),
                    PontosFuncao = table.Column<int>(type: "INTEGER", nullable: false),
                    UsaIA = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrcamentoModulos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrcamentoModulos_Orcamentos_OrcamentoId",
                        column: x => x.OrcamentoId,
                        principalTable: "Orcamentos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Documento",
                table: "Clientes",
                column: "Documento",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clientes_Nome",
                table: "Clientes",
                column: "Nome");

            migrationBuilder.CreateIndex(
                name: "IX_OrcamentoModulos_OrcamentoId",
                table: "OrcamentoModulos",
                column: "OrcamentoId");

            migrationBuilder.CreateIndex(
                name: "IX_Orcamentos_ClienteId",
                table: "Orcamentos",
                column: "ClienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Orcamentos_DataCriacao",
                table: "Orcamentos",
                column: "DataCriacao");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrcamentoModulos");

            migrationBuilder.DropTable(
                name: "Orcamentos");

            migrationBuilder.DropTable(
                name: "Clientes");
        }
    }
}
