using System.ComponentModel.DataAnnotations;

namespace AF_front.Models;

public sealed class EquipoWriteDto
{
    [Range(1, int.MaxValue)]
    public int IdCategoria { get; set; }

    [Range(1, int.MaxValue)]
    public int IdFabricante { get; set; }

    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string CodigoBarras { get; set; } = string.Empty;

    [StringLength(150)]
    public string? NumeroSerie { get; set; }

    [RegularExpression("^[ODV]$")]
    public string? EstadoSalida { get; set; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; set; } = "A";
}