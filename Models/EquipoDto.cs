namespace AF_front.Models;

public sealed class EquipoDto
{
    public int IdEquipo { get; set; }
    public int IdCategoria { get; set; }
    public string Categoria { get; set; } = string.Empty;
    public int IdFabricante { get; set; }
    public string Fabricante { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string CodigoBarras { get; set; } = string.Empty;
    public string? NumeroSerie { get; set; }
    public string? EstadoSalida { get; set; }
    public DateTime FechaRegistro { get; set; }
    public string EstadoRegistro { get; set; } = string.Empty;
}