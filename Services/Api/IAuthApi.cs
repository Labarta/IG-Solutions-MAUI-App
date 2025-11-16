// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: API de autenticación con Refit
// Fecha: 2025
// ================================================================

using Refit;
using InventarioFacturacion.Mobile.DTOs;

namespace InventarioFacturacion.Mobile.Services.Api;

public interface IAuthApi
{
    [Post("/api/auth/login")]
    Task<LoginResponse> LoginAsync([Body] LoginRequest request);
    
    [Post("/api/auth/logout")]
    Task LogoutAsync();
    
    [Get("/api/auth/me")]
    Task<UserInfo> GetCurrentUserAsync();
}
