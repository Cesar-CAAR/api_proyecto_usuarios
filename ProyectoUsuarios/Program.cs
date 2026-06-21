using Microsoft.EntityFrameworkCore;
using ProyectoUsuarios.Models;
using ProyectoUsuarios.Data;
using ProyectoUsuarios.DTOs;

var builder = WebApplication.CreateBuilder(args);

// --- 1. CONFIGURACIÓN DE LA BASE DE DATOS (PostgreSQL) ---
var connectionString = builder.Configuration.GetConnectionString("ConexionPostgres");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));
// ---------------------------------------------------------

// Add services to the container.
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();

// --- 2. ENDPOINT DE PRUEBA (Por defecto) ---
var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast = Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

// ====================================================================
//                       ENDPOINTS DE USUARIOS
// ====================================================================

// --- 3. ENDPOINT PARA REGISTRAR UN NUEVO USUARIO ---
app.MapPost("/api/usuarios/registro", async (RegistroUsuarioDto request, AppDbContext db) =>
{
    var usuarioExiste = await db.Usuarios.AnyAsync(u => u.CorreoElectronico == request.CorreoElectronico);
    if (usuarioExiste)
    {
        return Results.BadRequest(new { mensaje = "Este correo ya está registrado." });
    }

    var nuevoUsuario = new Usuario
    {
        CorreoElectronico = request.CorreoElectronico,
        ContrasenaHash = request.Contrasena,
        FechaCreacion = DateTime.UtcNow
    };

    db.Usuarios.Add(nuevoUsuario);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        mensaje = "Usuario registrado con éxito.",
        usuarioId = nuevoUsuario.Id
    });
});

// --- 4. ENDPOINT PARA INICIAR SESIÓN (LOGIN) ---
app.MapPost("/api/usuarios/login", async (LoginUsuarioDto request, AppDbContext db) =>
{
    var usuario = await db.Usuarios.FirstOrDefaultAsync(u =>
        u.CorreoElectronico == request.CorreoElectronico &&
        u.ContrasenaHash == request.Contrasena);

    if (usuario == null)
    {
        return Results.BadRequest(new { mensaje = "Correo o contraseña incorrectos." });
    }

    return Results.Ok(new
    {
        mensaje = "Login exitoso.",
        usuarioId = usuario.Id
    });
});

// ====================================================================
//                       ENDPOINTS DE CLIENTES (CRUD)
// ====================================================================

// --- 5. CREAR: REGISTRAR UN CLIENTE ---
app.MapPost("/api/clientes/registro", async (RegistroClienteDto request, AppDbContext db) =>
{
    var usuarioExiste = await db.Usuarios.AnyAsync(u => u.Id == request.UsuarioId);
    if (!usuarioExiste)
    {
        return Results.BadRequest(new { mensaje = "Acceso denegado. El usuario no existe o no ha iniciado sesión." });
    }

    var nuevoCliente = new Cliente
    {
        Clave = request.Clave,
        Nombre = request.Nombre,
        Edad = request.Edad,
        FechaNacimiento = request.FechaNacimiento.ToUniversalTime(),
        UsuarioId = request.UsuarioId
    };

    db.Clientes.Add(nuevoCliente);
    await db.SaveChangesAsync();

    return Results.Ok(new
    {
        mensaje = "Cliente registrado con éxito.",
        clienteId = nuevoCliente.Id
    });
});

// --- 6. LEER: OBTENER TODOS LOS CLIENTES DE UN USUARIO (Para el Grid) ---
app.MapGet("/api/clientes/usuario/{usuarioId}", async (Guid usuarioId, AppDbContext db) =>
{
    var clientes = await db.Clientes
                           .Where(c => c.UsuarioId == usuarioId)
                           .OrderBy(c => c.Clave)
                           .ToListAsync();
    return Results.Ok(clientes);
});

// --- 7. LEER: BUSCAR CLIENTE POR CLAVE Y USUARIO (Autollenado) ---
app.MapGet("/api/clientes/clave/{clave}/usuario/{usuarioId}", async (string clave, Guid usuarioId, AppDbContext db) =>
{
    var cliente = await db.Clientes
                          .FirstOrDefaultAsync(c => c.Clave == clave && c.UsuarioId == usuarioId);

    if (cliente == null) return Results.NotFound();

    return Results.Ok(cliente);
});

// --- 8. ACTUALIZAR: MODIFICAR UN CLIENTE EXISTENTE ---
app.MapPut("/api/clientes/{id}", async (Guid id, RegistroClienteDto request, AppDbContext db) =>
{
    var cliente = await db.Clientes.FindAsync(id);
    if (cliente == null) return Results.NotFound(new { mensaje = "Cliente no encontrado." });

    cliente.Clave = request.Clave;
    cliente.Nombre = request.Nombre;
    cliente.Edad = request.Edad;
    cliente.FechaNacimiento = request.FechaNacimiento.ToUniversalTime();

    await db.SaveChangesAsync();
    return Results.Ok(new { mensaje = "Cliente actualizado correctamente." });
});

// --- 9. ELIMINAR: BORRAR UN CLIENTE ---
app.MapDelete("/api/clientes/{id}", async (Guid id, AppDbContext db) =>
{
    var cliente = await db.Clientes.FindAsync(id);
    if (cliente == null) return Results.NotFound(new { mensaje = "Cliente no encontrado." });

    db.Clientes.Remove(cliente);
    await db.SaveChangesAsync();
    return Results.Ok(new { mensaje = "Cliente eliminado con éxito." });
});

// ¡APP.RUN SIEMPRE AL FINAL!
app.Run();

// --- 10. MODELOS INTERNOS ---
internal record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}