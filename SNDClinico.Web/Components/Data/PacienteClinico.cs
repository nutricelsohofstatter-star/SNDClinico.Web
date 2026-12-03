namespace SNDClinico.Web.Data;

/// <summary>
/// Registro clínico do paciente internado. Mantém o identificador de origem
/// do Salux para permitir importações idempotentes sem duplicar internações.
/// </summary>
public class PacienteClinico
{
    public int Id { get; set; }
    public string? CodigoSalux { get; set; }
    public string NomeCompleto { get; set; } = string.Empty;
    public DateOnly? DataNascimento { get; set; }
    public string? Sexo { get; set; }
    public DateOnly DataInternacao { get; set; }
    public DateOnly? DataAlta { get; set; }
    public string? Leito { get; set; }
    public string? Unidade { get; set; }
    public string? EstadoNutricionalAtual { get; set; }
    public bool InternacaoAtiva { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime AtualizadoEm { get; set; } = DateTime.UtcNow;
    public string? UsuarioResponsavelId { get; set; }

    public ICollection<TriagemNutricional> Triagens { get; set; } = new List<TriagemNutricional>();
}
