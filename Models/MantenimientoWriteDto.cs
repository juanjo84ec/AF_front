using System.ComponentModel.DataAnnotations;

namespace AF_front.Models;

public sealed class MantenimientoWriteDto
{
    [Range(1, int.MaxValue)]
    public int IdEquipo { get; set; }

    public DateTime FechaMantenimiento { get; set; } = DateTime.Today;

    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(typeof(decimal), "0", "99999999.99")]
    public decimal? Costo { get; set; }

    [RegularExpression("^[AI]$")]
    public string EstadoRegistro { get; set; } = "A";
}