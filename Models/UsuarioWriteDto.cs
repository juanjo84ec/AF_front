using System.ComponentModel.DataAnnotations;

namespace AF_front.Models;

public sealed class UsuarioWriteDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Usuario { get; set; } = string.Empty;

    [StringLength(128)]
    public string? Password { get; set; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; set; } = "A";
}