// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Modelo de datos de Factura de Venta
// Fecha: 2025
// ================================================================

namespace InventarioFacturacion.Mobile.Models;

public class FacturaVenta
{
    public int Id { get; set; }
    public string NumeroFactura { get; set; } = string.Empty;
    public int ClienteId { get; set; }
    public DateTime FechaFactura { get; set; }
    public DateTime? FechaVencimiento { get; set; }
    public string Estado { get; set; } = "Pendiente";
    public string TipoComprobante { get; set; } = "Factura";
    public string TipoPago { get; set; } = "Contado";
    public int? TerminosCredito { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Descuento { get; set; }
    public decimal ITBIS { get; set; }
    public decimal Total { get; set; }
    public int MonedaId { get; set; } = 1;
    public string? Observaciones { get; set; }
    public int UsuarioCreacionId { get; set; }
    public DateTime FechaCreacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
    
    // Navegación
    public Cliente? Cliente { get; set; }
    public List<DetalleFacturaVenta> Detalles { get; set; } = new();
}

public class DetalleFacturaVenta
{
    public int Id { get; set; }
    public int FacturaVentaId { get; set; }
    public int ProductoId { get; set; }
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }
    public decimal Descuento { get; set; }
    public decimal ITBIS { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Total { get; set; }
    
    // Navegación
    public Producto? Producto { get; set; }
}
