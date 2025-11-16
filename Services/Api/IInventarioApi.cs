// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: API de inventario con Refit
// Fecha: 2025
// ================================================================

using Refit;
using InventarioFacturacion.Mobile.Models;
using InventarioFacturacion.Mobile.DTOs;

namespace InventarioFacturacion.Mobile.Services.Api;

public interface IInventarioApi
{
    [Get("/api/inventario")]
    Task<PagedResponse<Inventario>> GetInventarioAsync(
        [Query] int pageNumber = 1,
        [Query] int pageSize = 10);
    
    [Get("/api/inventario/producto/{productoId}")]
    Task<Inventario> GetInventarioByProductoAsync(int productoId);
    
    [Get("/api/inventario/alertas")]
    Task<List<Inventario>> GetAlertasStockAsync();
}
