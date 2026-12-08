namespace AF_front.Models;

public sealed class OficinaDto
{
    public int IdOficina { get; set; }
    public int IdCampus { get; set; }
    public string Campus { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public string EstadoRegistro { get; set; } = string.Empty;
}