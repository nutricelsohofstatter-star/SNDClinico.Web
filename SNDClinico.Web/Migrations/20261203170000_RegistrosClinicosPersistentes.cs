using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Infrastructure;
using SNDClinico.Web.Data;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace SNDClinico.Web.Migrations;

[DbContext(typeof(SndDbContext))]
[Migration("20261203170000_RegistrosClinicosPersistentes")]
public partial class RegistrosClinicosPersistentes : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "RegistrosClinicos",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                InternacaoClinicaId = table.Column<int>(type: "integer", nullable: false),
                Modulo = table.Column<string>(type: "character varying(60)", maxLength: 60, nullable: false),
                DataReferencia = table.Column<DateOnly>(type: "date", nullable: false),
                ConteudoJson = table.Column<string>(type: "jsonb", nullable: false),
                CriadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                AtualizadoEm = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UsuarioId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_RegistrosClinicos", x => x.Id);
                table.ForeignKey(
                    name: "FK_RegistrosClinicos_InternacoesClinicas_InternacaoClinicaId",
                    column: x => x.InternacaoClinicaId,
                    principalTable: "InternacoesClinicas",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_RegistrosClinicos_InternacaoClinicaId_Modulo_DataReferencia",
            table: "RegistrosClinicos",
            columns: new[] { "InternacaoClinicaId", "Modulo", "DataReferencia" });

        migrationBuilder.CreateIndex(
            name: "IX_RegistrosClinicos_CriadoEm",
            table: "RegistrosClinicos",
            column: "CriadoEm");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "RegistrosClinicos");
    }
}
