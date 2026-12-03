using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MotorOrcamento.Api.Migrations.Postgres
{
    /// <inheritdoc />
    public partial class CriacaoInicialPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Clientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nome = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Documento = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: true),
                    Porte = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    DataCadastro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clientes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Orcamentos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    DataCriacao = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ClienteId = table.Column<int>(type: "integer", nullable: false),
                    Projeto = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    Porte = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    Moeda = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Nivel = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    ValorHora = table.Column<decimal>(type: "numeric", nullable: false),
                    FatorIA = table.Column<decimal>(type: "numeric", nullable: false),
                    ComplexidadeFront = table.Column<decimal>(type: "numeric", nullable: false),
                    ComplexidadeBack = table.Column<decimal>(type: "numeric", nullable: false),
                    MargemLucro = table.Column<decimal>(type: "numeric", nullable: false),
                    Aliquota = table.Column<decimal>(type: "numeric", nullable: false),
                    Criticidade = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    HorasSLA = table.Column<decimal>(type: "numeric", nullable: false),
                    CloudBase = table.Column<decimal>(type: "numeric", nullable: false),
                    TotalPF = table.Column<int>(type: "integer", nullable: false),
                    PfHumano = table.Column<decimal>(type: "numeric", nullable: false),
                    PfIA = table.Column<decimal>(type: "numeric", nullable: false),
                    HorasBrutas = table.Column<int>(type: "integer", nullable: false),
                    HorasPoupadasIA = table.Column<decimal>(type: "numeric", nullable: false),
                    HorasFinais = table.Column<decimal>(type: "numeric", nullable: false),
                    CustoTecnico = table.Column<decimal>(type: "numeric", nullable: false),
                    CustoComplexidade = table.Column<decimal>(type: "numeric", nullable: false),
                    CustoAjustadoPorte = table.Column<decimal>(type: "numeric", nullable: false),
                    ValorLucro = table.Column<decimal>(type: "numeric", nullable: false),
                    ValorImposto = table.Column<decimal>(type: "numeric", nullable: false),
                    PrecoFinal = table.Column<decimal>(type: "numeric", nullable: false),
                    PrazoSemanas = table.Column<int>(type: "integer", nullable: false),
                    ValorSLA = table.Column<decimal>(type: "numeric", nullable: false),
                    TokensMes = table.Column<decimal>(type: "numeric", nullable: false),
                    RecorrenteCloud = table.Column<decimal>(type: "numeric", nullable: false)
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrcamentoId = table.Column<int>(type: "integer", nullable: false),
                    Codigo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    Nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Horas = table.Column<int>(type: "integer", nullable: false),
                    PontosFuncao = table.Column<int>(type: "integer", nullable: false),
                    UsaIA = table.Column<bool>(type: "boolean", nullable: false)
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
