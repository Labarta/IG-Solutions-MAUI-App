// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Modelo de datos de Inventario
// Fecha: 2025
// ================================================================

namespace InventarioFacturacion.Mobile.Models;

public class Inventario
{
    public int Id { get; set; }
    public int ProductoId { get; set; }
    public int CantidadActual { get; set; }
    public int CantidadReservada { get; set; }
    public int CantidadDisponible { get; set; }
    public DateTime FechaUltimaActualizacion { get; set; }
    
    // Navegación
    public Producto? Producto { get; set; }
}
