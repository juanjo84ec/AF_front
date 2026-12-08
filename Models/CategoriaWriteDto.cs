using System.ComponentModel.DataAnnotations;

namespace AF_front.Models;

public sealed class CategoriaWriteDto
{
    [Required]
    [StringLength(100, MinimumLength = 1)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; set; } = "A";
}