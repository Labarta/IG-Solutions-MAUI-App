using Xunit;

namespace InventarioFacturacion.Mobile.Tests.DTOs;

public class LoginResponseTests
{
    [Fact]
    public void LoginResponse_WithValidData_ShouldHaveSuccessTrue()
    {
        // Arrange
        var loginData = new InventarioFacturacion.Mobile.DTOs.LoginData
        {
            Token = "test-token",
            NombreUsuario = "admin",
            NombreCompleto = "Admin User",
            Email = "admin@test.com",
            Rol = "Admin",
            Expiracion = DateTime.Now.AddHours(1)
        };

        var response = new InventarioFacturacion.Mobile.DTOs.LoginResponse
        {
            Mensaje = "Login exitoso",
            Data = loginData
        };

        // Act & Assert
        Assert.True(response.Success);
        Assert.Equal("Login exitoso", response.Message);
        Assert.Equal("test-token", response.Token);
        Assert.NotNull(response.User);
        Assert.Equal("admin", response.User.NombreUsuario);
    }

    [Fact]
    public void LoginResponse_WithNullData_ShouldHaveSuccessFalse()
    {
        // Arrange
        var response = new InventarioFacturacion.Mobile.DTOs.LoginResponse
        {
            Mensaje = "Error de autenticación",
            Data = null
        };

        // Act & Assert
        Assert.False(response.Success);
        Assert.Equal("Error de autenticación", response.Message);
        Assert.Null(response.Token);
        Assert.Null(response.User);
    }

    [Fact]
    public void LoginResponse_ShouldParseNombreCompleto()
    {
        // Arrange
        var loginData = new InventarioFacturacion.Mobile.DTOs.LoginData
        {
            Token = "test-token",
            NombreUsuario = "admin",
            NombreCompleto = "Ivan Garcia",
            Email = "admin@test.com",
            Rol = "Admin",
            Expiracion = DateTime.Now.AddHours(1)
        };

        var response = new InventarioFacturacion.Mobile.DTOs.LoginResponse
        {
            Mensaje = "Login exitoso",
            Data = loginData
        };

        // Act
        var user = response.User;

        // Assert
        Assert.NotNull(user);
        Assert.Equal("Ivan", user.Nombre);
        Assert.Equal("Garcia", user.Apellido);
    }
}
