// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: DTOs para autenticación
// Fecha: 2025
// ================================================================

using System.Linq;

namespace InventarioFacturacion.Mobile.DTOs;

public class LoginRequest
{
    public string NombreUsuario { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}

public class LoginResponse
{
    public string Mensaje { get; set; } = string.Empty;
    public LoginData? Data { get; set; }
    
    // Propiedades de compatibilidad
    public bool Success => !string.IsNullOrEmpty(Data?.Token);
    public string Message => Mensaje;
    public string? Token => Data?.Token;
    public UserInfo? User => Data != null ? new UserInfo
    {
        Id = 0, // El backend no devuelve ID en el login
        NombreUsuario = Data.NombreUsuario,
        Nombre = Data.NombreCompleto.Split(' ').FirstOrDefault() ?? "",
        Apellido = Data.NombreCompleto.Split(' ').Skip(1).FirstOrDefault() ?? "",
        Email = Data.Email,
        Rol = Data.Rol
    } : null;
}

public class LoginData
{
    public string Token { get; set; } = string.Empty;
    public string NombreUsuario { get; set; } = string.Empty;
    public string NombreCompleto { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public DateTime Expiracion { get; set; }
}

public class UserInfo
{
    public int Id { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Apellido { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public string? FotoPerfil { get; set; }
}
