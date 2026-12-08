using System.ComponentModel.DataAnnotations;

namespace AF_front.Models;

public sealed class AsignacionWriteDto
{
    [Range(1, int.MaxValue)]
    public int IdEquipo { get; set; }

    [Range(1, int.MaxValue)]
    public int IdUsuario { get; set; }

    [Range(1, int.MaxValue)]
    public int IdOficina { get; set; }

    public DateTime FechaEntrega { get; set; } = DateTime.Today;

    public DateTime? FechaDevolucion { get; set; }
}