namespace AF_front.Models;

public sealed class FabricanteDto
{
    public int IdFabricante { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public string EstadoRegistro { get; set; } = string.Empty;
}