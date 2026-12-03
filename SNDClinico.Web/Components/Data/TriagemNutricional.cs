namespace SNDClinico.Web.Data;

/// <summary>
/// Avaliação nutricional vinculada a uma internação. Reavaliações são
/// armazenadas como novos registros para preservar o histórico clínico.
/// </summary>
public class TriagemNutricional
{
    public int Id { get; set; }
    public int PacienteClinicoId { get; set; }
    public PacienteClinico Paciente { get; set; } = null!;

    public DateOnly DataTriagem { get; set; }
    public string EstadoNutricional { get; set; } = "Não avaliado";
    public string? MetodoTriagem { get; set; }
    public string? ResultadoTriagem { get; set; }
    public decimal? Pontuacao { get; set; }
    public string NivelAssistencia { get; set; } = "Não definido";

    public DateOnly? DataPrevistaRetriagem { get; set; }
    public DateOnly? DataRetriagemRealizada { get; set; }
    public string? ResultadoRetriagem { get; set; }

    public bool EhRetriagem { get; set; }
    public int? TriagemOrigemId { get; set; }
    public TriagemNutricional? TriagemOrigem { get; set; }

    public string? Observacoes { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AtualizadoEm { get; set; }
    public string? UsuarioResponsavelId { get; set; }
}
