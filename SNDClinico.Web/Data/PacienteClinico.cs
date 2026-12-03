namespace SNDClinico.Web.Data;

public class PacienteClinico
{
    public int Id { get; set; }
    public string NumeroFia { get; set; } = string.Empty;
    public string NomeCompleto { get; set; } = string.Empty;
    public DateOnly? DataNascimento { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    public ICollection<InternacaoClinica> Internacoes { get; set; } = new List<InternacaoClinica>();
}