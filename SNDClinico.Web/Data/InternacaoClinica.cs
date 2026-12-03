namespace SNDClinico.Web.Data;

public class InternacaoClinica
{
    public int Id { get; set; }
    public int PacienteClinicoId { get; set; }
    public PacienteClinico Paciente { get; set; } = null!;
    public DateOnly DataInternacao { get; set; }
    public string? Unidade { get; set; }
    public bool Ativa { get; set; } = true;
    public DateTime ImportadaEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadaEm { get; set; } = DateTime.UtcNow;
    public ICollection<ImportacaoSaluxRegistro> HistoricoImportacoes { get; set; } = new List<ImportacaoSaluxRegistro>();
}