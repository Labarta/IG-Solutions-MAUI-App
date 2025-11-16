// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Modelo de datos de Cliente
// Fecha: 2025
// ================================================================

namespace InventarioFacturacion.Mobile.Models;

public class Cliente
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Apellido { get; set; }
    public string? RazonSocial { get; set; }
    public string TipoCliente { get; set; } = "Individual";
    public string? Cedula { get; set; }
    public string? RNC { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public string? Ciudad { get; set; }
    public string? Provincia { get; set; }
    public string? CodigoPostal { get; set; }
    public bool Activo { get; set; } = true;
    public DateTime FechaCreacion { get; set; }
    
    public string NombreCompleto => 
        TipoCliente == "Empresa" ? RazonSocial ?? Nombre : $"{Nombre} {Apellido}";
}
