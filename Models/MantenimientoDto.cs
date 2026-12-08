namespace AF_front.Models;

public sealed class MantenimientoDto
{
    public int IdMantenimiento { get; set; }
    public int IdEquipo { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaMantenimiento { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal? Costo { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string EstadoRegistro { get; set; } = string.Empty;
}