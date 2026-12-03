using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SNDClinico.Web.Data;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SNDClinico.Web.Migrations;

[DbContext(typeof(SndDbContext))]
[Migration("20261203150000_BaseCentralPacientesInternacoes")]
public partial class BaseCentralPacientesInternacoes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "PacientesClinicos",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false).Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                NumeroFia = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                NomeCompleto = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                DataNascimento = table.Column<DateOnly>(type: "date", nullable: true),
                CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                AtualizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_PacientesClinicos", x => x.Id));

        migrationBuilder.CreateTable(
            name: "InternacoesClinicas",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false).Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                PacienteClinicoId = table.Column<int>(type: "integer", nullable: false),
                DataInternacao = table.Column<DateOnly>(type: "date", nullable: false),
                Unidade = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: true),
                Ativa = table.Column<bool>(type: "boolean", nullable: false),
                ImportadaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                AtualizadaEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_InternacoesClinicas", x => x.Id);
                table.ForeignKey("FK_InternacoesClinicas_PacientesClinicos_PacienteClinicoId", x => x.PacienteClinicoId, "PacientesClinicos", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateTable(
            name: "ImportacoesSaluxRegistros",
            columns: table => new
            {
                Id = table.Column<int>(type: "integer", nullable: false).Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                InternacaoClinicaId = table.Column<int>(type: "integer", nullable: false),
                NomeArquivo = table.Column<string>(type: "character varying(260)", maxLength: 260, nullable: false),
                ImportadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UsuarioId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ImportacoesSaluxRegistros", x => x.Id);
                table.ForeignKey("FK_ImportacoesSaluxRegistros_InternacoesClinicas_InternacaoClinicaId", x => x.InternacaoClinicaId, "InternacoesClinicas", "Id", onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex("IX_PacientesClinicos_NumeroFia", "PacientesClinicos", "NumeroFia", unique: true);
        migrationBuilder.CreateIndex("IX_InternacoesClinicas_PacienteClinicoId_DataInternacao", "InternacoesClinicas", new[] { "PacienteClinicoId", "DataInternacao" }, unique: true);
        migrationBuilder.CreateIndex("IX_InternacoesClinicas_Ativa_Unidade", "InternacoesClinicas", new[] { "Ativa", "Unidade" });
        migrationBuilder.CreateIndex("IX_ImportacoesSaluxRegistros_InternacaoClinicaId", "ImportacoesSaluxRegistros", "InternacaoClinicaId");
        migrationBuilder.CreateIndex("IX_ImportacoesSaluxRegistros_ImportadoEm", "ImportacoesSaluxRegistros", "ImportadoEm");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "ImportacoesSaluxRegistros");
        migrationBuilder.DropTable(name: "InternacoesClinicas");
        migrationBuilder.DropTable(name: "PacientesClinicos");
    }
}