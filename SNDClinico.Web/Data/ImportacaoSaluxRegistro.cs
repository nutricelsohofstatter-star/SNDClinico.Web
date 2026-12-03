namespace SNDClinico.Web.Data;

public class ImportacaoSaluxRegistro
{
    public int Id { get; set; }
    public int InternacaoClinicaId { get; set; }
    public InternacaoClinica Internacao { get; set; } = null!;
    public string NomeArquivo { get; set; } = string.Empty;
    public DateTime ImportadoEm { get; set; } = DateTime.UtcNow;
    public string? UsuarioId { get; set; }
}