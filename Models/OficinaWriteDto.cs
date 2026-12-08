using System.ComponentModel.DataAnnotations;

namespace AF_front.Models;

public sealed class OficinaWriteDto
{
    [Required]
    [StringLength(150, MinimumLength = 1)]
    public string Nombre { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int IdCampus { get; set; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; set; } = "A";
}