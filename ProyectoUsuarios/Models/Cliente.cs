using System;

namespace ProyectoUsuarios.Models;

public class Cliente
{
    public Guid Id { get; set; }
    public string Clave { get; set; } = string.Empty; // El ID de negocio/control del cliente
    public string Nombre { get; set; } = string.Empty;
    public int Edad { get; set; }
    public DateTime FechaNacimiento { get; set; }

    // Relación con el Usuario que lo creó
    public Guid UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
}