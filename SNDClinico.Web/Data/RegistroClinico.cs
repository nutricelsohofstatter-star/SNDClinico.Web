namespace SNDClinico.Web.Data;

public class RegistroClinico
{
    public long Id { get; set; }
    public int InternacaoClinicaId { get; set; }
    public InternacaoClinica Internacao { get; set; } = null!;
    public string Modulo { get; set; } = string.Empty;
    public DateOnly DataReferencia { get; set; }
    public string ConteudoJson { get; set; } = "{}";
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    public string? UsuarioId { get; set; }
}
