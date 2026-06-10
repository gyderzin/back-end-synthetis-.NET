namespace BackEnd_Synthetis.DTOs.Responses;

public class ModeloResponse
{
    public int Id { get; set; }

    public string Titulo { get; set; } = string.Empty;

    public string Descricao { get; set; } = string.Empty;

    public string Equipe { get; set; } = string.Empty;

    public string ModeloAutomacao { get; set; } = string.Empty;

    public string CriadoPor { get; set; } = string.Empty;

    public DateTime CriadoEm { get; set; }

    public bool Termografia { get; set; }
}