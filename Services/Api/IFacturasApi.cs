// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: API de facturas con Refit
// Fecha: 2025
// ================================================================

using Refit;
using InventarioFacturacion.Mobile.Models;
using InventarioFacturacion.Mobile.DTOs;

namespace InventarioFacturacion.Mobile.Services.Api;

public interface IFacturasApi
{
    [Get("/api/facturasventa")]
    Task<PagedResponse<FacturaVenta>> GetFacturasAsync(
        [Query] int pageNumber = 1,
        [Query] int pageSize = 10,
        [Query] string? estado = null);
    
    [Get("/api/facturasventa/{id}")]
    Task<FacturaVenta> GetFacturaByIdAsync(int id);
    
    [Post("/api/facturasventa")]
    Task<FacturaVenta> CreateFacturaAsync([Body] FacturaVenta factura);
    
    [Put("/api/facturasventa/{id}")]
    Task<FacturaVenta> UpdateFacturaAsync(int id, [Body] FacturaVenta factura);
    
    [Post("/api/facturasventa/{id}/anular")]
    Task AnularFacturaAsync(int id);
    
    [Get("/api/facturasventa/{id}/pdf")]
    Task<byte[]> GetFacturaPdfAsync(int id);
}
