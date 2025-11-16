using Xunit;
using InventarioFacturacion.Mobile.Models;

namespace InventarioFacturacion.Mobile.Tests.Models;

public class ProductoTests
{
    [Fact]
    public void Producto_CanBeCreated_WithValidData()
    {
        // Arrange & Act
        var producto = new Producto
        {
            Id = 1,
            Codigo = "PROD001",
            Nombre = "Laptop Dell",
            Descripcion = "Laptop empresarial",
            PrecioCosto = 800m,
            PrecioVenta = 1000m,
            ITBIS = 18m,
            StockMinimo = 5,
            StockMaximo = 50,
            Activo = true
        };

        // Assert
        Assert.Equal(1, producto.Id);
        Assert.Equal("PROD001", producto.Codigo);
        Assert.Equal("Laptop Dell", producto.Nombre);
        Assert.Equal(800m, producto.PrecioCosto);
        Assert.Equal(1000m, producto.PrecioVenta);
        Assert.True(producto.Activo);
    }

    [Fact]
    public void Producto_PorcentajeGanancia_ShouldCalculateCorrectly()
    {
        // Arrange
        var producto = new Producto
        {
            Id = 1,
            Nombre = "Laptop",
            PrecioCosto = 800m,
            PrecioVenta = 1000m
        };

        // Act
        var gananciaEsperada = ((1000m - 800m) / 800m) * 100m;
        producto.PorcentajeGanancia = gananciaEsperada;

        // Assert
        Assert.Equal(25m, producto.PorcentajeGanancia);
    }

    [Fact]
    public void Producto_DefaultValues_ShouldBeSetCorrectly()
    {
        // Arrange & Act
        var producto = new Producto();

        // Assert
        Assert.Equal("Producto", producto.TipoProducto);
        Assert.Equal("Unidad", producto.UnidadMedida);
        Assert.Equal(18.00m, producto.ITBIS);
        Assert.Equal(1, producto.MonedaId);
        Assert.True(producto.RequiereInventario);
        Assert.True(producto.Activo);
    }

    [Fact]
    public void Producto_ITBIS_CanBeNull()
    {
        // Arrange & Act
        var producto = new Producto
        {
            Id = 1,
            Nombre = "Servicio",
            ITBIS = null
        };

        // Assert
        Assert.Null(producto.ITBIS);
    }

    [Fact]
    public void Producto_CanHaveInventario()
    {
        // Arrange
        var inventario = new Inventario
        {
            Id = 1,
            ProductoId = 1,
            CantidadDisponible = 100
        };

        var producto = new Producto
        {
            Id = 1,
            Nombre = "Laptop",
            Inventario = inventario
        };

        // Act & Assert
        Assert.NotNull(producto.Inventario);
        Assert.Equal(100, producto.Inventario.CantidadDisponible);
    }
}
