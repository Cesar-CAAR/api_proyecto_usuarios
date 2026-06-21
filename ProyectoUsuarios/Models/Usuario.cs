using System;

namespace ProyectoUsuarios.Models;

public class Usuario
{
    public Guid Id { get; set; }
    public string CorreoElectronico { get; set; } = string.Empty;
    public string ContrasenaHash { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    // Relación: Un usuario puede registrar muchos clientes
    public ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}