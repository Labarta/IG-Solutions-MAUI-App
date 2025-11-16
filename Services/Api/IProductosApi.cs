// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: API de productos con Refit
// Fecha: 2025
// ================================================================

using Refit;
using InventarioFacturacion.Mobile.Models;
using InventarioFacturacion.Mobile.DTOs;

namespace InventarioFacturacion.Mobile.Services.Api;

public interface IProductosApi
{
    [Get("/api/productos")]
    Task<PagedResponse<Producto>> GetProductosAsync(
        [Query] int pageNumber = 1,
        [Query] int pageSize = 10,
        [Query] string? search = null);
    
    [Get("/api/productos/{id}")]
    Task<Producto> GetProductoByIdAsync(int id);
    
    [Post("/api/productos")]
    Task<Producto> CreateProductoAsync([Body] Producto producto);
    
    [Put("/api/productos/{id}")]
    Task<Producto> UpdateProductoAsync(int id, [Body] Producto producto);
    
    [Delete("/api/productos/{id}")]
    Task DeleteProductoAsync(int id);
    
    [Get("/api/productos/stock-bajo")]
    Task<List<Producto>> GetProductosStockBajoAsync();
}
