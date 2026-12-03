namespace SNDClinico.Web.Data;

/// <summary>
/// Rastreabilidade de cada arquivo importado do Salux, sem armazenar
/// o conteúdo integral do arquivo nem dados sensíveis desnecessários.
/// </summary>
public class ImportacaoSalux
{
    public int Id { get; set; }
    public string NomeArquivo { get; set; } = string.Empty;
    public DateTime ImportadaEm { get; set; } = DateTime.UtcNow;
    public int TotalRegistros { get; set; }
    public int RegistrosIncluidos { get; set; }
    public int RegistrosAtualizados { get; set; }
    public int RegistrosIgnorados { get; set; }
    public int RegistrosComErro { get; set; }
    public string Status { get; set; } = "Concluída";
    public string? ResumoErros { get; set; }
    public string? UsuarioResponsavelId { get; set; }
}
