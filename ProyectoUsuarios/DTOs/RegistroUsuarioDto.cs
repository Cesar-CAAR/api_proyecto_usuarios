using System;
using System.ComponentModel.DataAnnotations;

namespace ProyectoUsuarios.DTOs;

public class RegistroUsuarioDto
{
    // Usamos DataAnnotations para validar el formato del correo automáticamente
    [Required(ErrorMessage = "El correo es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
    public string CorreoElectronico { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres.")]
    public string Contrasena { get; set; } = string.Empty;
}