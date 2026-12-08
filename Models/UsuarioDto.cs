namespace AF_front.Models;

public sealed class UsuarioDto
{
    public int IdUsuario { get; set; }
    public string Usuario { get; set; } = string.Empty;
    public DateTime FechaRegistro { get; set; }
    public string EstadoRegistro { get; set; } = string.Empty;
}