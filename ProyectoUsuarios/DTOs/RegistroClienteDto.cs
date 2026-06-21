namespace ProyectoUsuarios.DTOs;

public class RegistroClienteDto
{
    public string Clave { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public int Edad { get; set; }
    public DateTime FechaNacimiento { get; set; }

    // Aquí es donde Android enviará el ID del Login
    public Guid UsuarioId { get; set; }
}