using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SNDClinico.Web.Data;

namespace SNDClinico.Web.Migrations;

[DbContext(typeof(SndDbContext))]
[Migration("20261215004000_AlimentosAvulsosCardapio")]
public class AlimentosAvulsosCardapio : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AlterColumn<int>(name:"FichaTecnicaId", table:"PreparacoesCardapio", type:"integer", nullable:true, oldClrType:typeof(int), oldType:"integer");
        migrationBuilder.AddColumn<int>(name:"AlimentoId",table:"PreparacoesCardapio",type:"integer",nullable:true);
        migrationBuilder.AddColumn<string>(name:"UnidadePorcao",table:"PreparacoesCardapio",type:"character varying(8)",maxLength:8,nullable:true);
        migrationBuilder.CreateIndex(name:"IX_PreparacoesCardapio_AlimentoId",table:"PreparacoesCardapio",column:"AlimentoId");
        migrationBuilder.AddForeignKey(name:"FK_PreparacoesCardapio_Alimentos_AlimentoId",table:"PreparacoesCardapio",column:"AlimentoId",principalTable:"Alimentos",principalColumn:"Id",onDelete:ReferentialAction.Restrict);
        migrationBuilder.Sql("ALTER TABLE \"PreparacoesCardapio\" ADD CONSTRAINT \"CK_PreparacoesCardapio_Origem\" CHECK ((\"FichaTecnicaId\" IS NOT NULL AND \"AlimentoId\" IS NULL) OR (\"FichaTecnicaId\" IS NULL AND \"AlimentoId\" IS NOT NULL))");
    }
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("DO $$ BEGIN IF EXISTS (SELECT 1 FROM \"PreparacoesCardapio\" WHERE \"FichaTecnicaId\" IS NULL) THEN RAISE EXCEPTION 'Remova ou migre os alimentos avulsos antes de reverter esta migracao.'; END IF; END $$");
        migrationBuilder.Sql("ALTER TABLE \"PreparacoesCardapio\" DROP CONSTRAINT \"CK_PreparacoesCardapio_Origem\"");
        migrationBuilder.DropForeignKey(name:"FK_PreparacoesCardapio_Alimentos_AlimentoId",table:"PreparacoesCardapio");
        migrationBuilder.DropIndex(name:"IX_PreparacoesCardapio_AlimentoId",table:"PreparacoesCardapio");
        migrationBuilder.DropColumn(name:"AlimentoId",table:"PreparacoesCardapio");
        migrationBuilder.DropColumn(name:"UnidadePorcao",table:"PreparacoesCardapio");
        migrationBuilder.AlterColumn<int>(name:"FichaTecnicaId",table:"PreparacoesCardapio",type:"integer",nullable:false,oldClrType:typeof(int),oldType:"integer",oldNullable:true);
    }
}
