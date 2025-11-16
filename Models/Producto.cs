// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Modelo de datos de Producto
// Fecha: 2025
// ================================================================

namespace InventarioFacturacion.Mobile.Models;

public class Producto
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public string TipoProducto { get; set; } = "Producto";
    public string? Categoria { get; set; }
    public string? Marca { get; set; }
    public string? Modelo { get; set; }
    public string UnidadMedida { get; set; } = "Unidad";
    public decimal PrecioCosto { get; set; }
    public decimal PrecioVenta { get; set; }
    public decimal PorcentajeGanancia { get; set; }
    public decimal? ITBIS { get; set; } = 18.00m;
    public int MonedaId { get; set; } = 1;
    public int StockMinimo { get; set; }
    public int StockMaximo { get; set; }
    public bool RequiereInventario { get; set; } = true;
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    public string? FotoProducto { get; set; }
    
    // Propiedades de navegación
    public Inventario? Inventario { get; set; }
}
