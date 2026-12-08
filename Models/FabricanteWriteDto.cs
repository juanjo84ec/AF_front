using System.ComponentModel.DataAnnotations;

namespace AF_front.Models;

public sealed class FabricanteWriteDto
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Nombre { get; set; } = string.Empty;

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; set; } = "A";
}