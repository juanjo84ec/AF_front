namespace AF_front.Models;

public sealed class AsignacionDto
{
    public int IdAsignacion { get; set; }
    public int IdEquipo { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public int IdUsuario { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public int IdOficina { get; set; }
    public string Oficina { get; set; } = string.Empty;
    public DateTime FechaEntrega { get; set; }
    public DateTime? FechaDevolucion { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string EstadoRegistro { get; set; } = string.Empty;
}