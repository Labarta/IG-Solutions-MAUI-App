// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: API de clientes con Refit
// Fecha: 2025
// ================================================================

using Refit;
using InventarioFacturacion.Mobile.Models;
using InventarioFacturacion.Mobile.DTOs;

namespace InventarioFacturacion.Mobile.Services.Api;

public interface IClientesApi
{
    [Get("/api/clientes")]
    Task<PagedResponse<Cliente>> GetClientesAsync(
        [Query] int pageNumber = 1,
        [Query] int pageSize = 10,
        [Query] string? search = null);
    
    [Get("/api/clientes/{id}")]
    Task<Cliente> GetClienteByIdAsync(int id);
    
    [Post("/api/clientes")]
    Task<Cliente> CreateClienteAsync([Body] Cliente cliente);
    
    [Put("/api/clientes/{id}")]
    Task<Cliente> UpdateClienteAsync(int id, [Body] Cliente cliente);
    
    [Delete("/api/clientes/{id}")]
    Task DeleteClienteAsync(int id);
}
