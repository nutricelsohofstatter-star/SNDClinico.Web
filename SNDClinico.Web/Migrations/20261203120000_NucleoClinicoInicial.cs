using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SNDClinico.Web.Data;

#nullable disable

namespace SNDClinico.Web.Migrations;

[DbContext(typeof(SndDbContext))]
[Migration("20261203120000_NucleoClinicoInicial")]
public partial class NucleoClinicoInicial : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ImportacoesSalux",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                NomeArquivo = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                ImportadaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                TotalRegistros = table.Column<int>(type: "integer", nullable: false),
                RegistrosIncluidos = table.Column<int>(type: "integer", nullable: false),
                RegistrosAtualizados = table.Column<int>(type: "integer", nullable: false),
                RegistrosIgnorados = table.Column<int>(type: "integer", nullable: false),
                RegistrosComErro = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                ResumoErros = table.Column<string>(type: "text", nullable: true),
                UsuarioResponsavelId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_ImportacoesSalux", x => x.Id));

        migrationBuilder.CreateTable(
            name: "PacientesClinicos",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                CodigoSalux = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                NomeCompleto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                DataNascimento = table.Column<DateOnly>(type: "date", nullable: true),
                Sexo = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                DataInternacao = table.Column<DateOnly>(type: "date", nullable: false),
                DataAlta = table.Column<DateOnly>(type: "date", nullable: true),
                Leito = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                Unidade = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                EstadoNutricionalAtual = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: true),
                InternacaoAtiva = table.Column<bool>(type: "boolean", nullable: false),
                CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                AtualizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UsuarioResponsavelId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_PacientesClinicos", x => x.Id));

        migrationBuilder.CreateTable(
            name: "TriagensNutricionais",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", Npgsql.EntityFrameworkCore.PostgreSQL.Metadata.NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PacienteClinicoId = table.Column<int>(type: "integer", nullable: false),
                DataTriagem = table.Column<DateOnly>(type: "date", nullable: false),
                EstadoNutricional = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                MetodoTriagem = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                ResultadoTriagem = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                Pontuacao = table.Column<decimal>(type: "numeric(8,2)", precision: 8, scale: 2, nullable: true),
                NivelAssistencia = table.Column<string>(type: "character varying(80)", maxLength: 80, nullable: false),
                DataPrevistaRetriagem = table.Column<DateOnly>(type: "date", nullable: true),
                DataRetriagemRealizada = table.Column<DateOnly>(type: "date", nullable: true),
                ResultadoRetriagem = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: true),
                EhRetriagem = table.Column<bool>(type: "boolean", nullable: false),
                TriagemOrigemId = table.Column<int>(type: "integer", nullable: true),
                Observacoes = table.Column<string>(type: "text", nullable: true),
                CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                AtualizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                UsuarioResponsavelId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_TriagensNutricionais", x => x.Id);
                table.ForeignKey(
                    name: "FK_TriagensNutricionais_PacientesClinicos_PacienteClinicoId",
                    column: x => x.PacienteClinicoId,
                    principalTable: "PacientesClinicos",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
                table.ForeignKey(
                    name: "FK_TriagensNutricionais_TriagensNutricionais_TriagemOrigemId",
                    column: x => x.TriagemOrigemId,
                    principalTable: "TriagensNutricionais",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ImportacoesSalux_ImportadaEm",
            table: "ImportacoesSalux",
            column: "ImportadaEm");

        migrationBuilder.CreateIndex(
            name: "IX_PacientesClinicos_CodigoSalux",
            table: "PacientesClinicos",
            column: "CodigoSalux");

        migrationBuilder.CreateIndex(
            name: "IX_PacientesClinicos_DataInternacao_Leito",
            table: "PacientesClinicos",
            columns: new[] { "DataInternacao", "Leito" });

        migrationBuilder.CreateIndex(
            name: "IX_PacientesClinicos_InternacaoAtiva_NomeCompleto",
            table: "PacientesClinicos",
            columns: new[] { "InternacaoAtiva", "NomeCompleto" });

        migrationBuilder.CreateIndex(
            name: "IX_TriagensNutricionais_PacienteClinicoId_DataTriagem",
            table: "TriagensNutricionais",
            columns: new[] { "PacienteClinicoId", "DataTriagem" });

        migrationBuilder.CreateIndex(
            name: "IX_TriagensNutricionais_DataPrevistaRetriagem_DataRetriagemRealizada",
            table: "TriagensNutricionais",
            columns: new[] { "DataPrevistaRetriagem", "DataRetriagemRealizada" });

        migrationBuilder.CreateIndex(
            name: "IX_TriagensNutricionais_TriagemOrigemId",
            table: "TriagensNutricionais",
            column: "TriagemOrigemId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ImportacoesSalux");
        migrationBuilder.DropTable(name: "TriagensNutricionais");
        migrationBuilder.DropTable(name: "PacientesClinicos");
    }
}
