// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Servicio de autenticación JWT
// Fecha: 2025
// ================================================================

using InventarioFacturacion.Mobile.Services.Api;
using InventarioFacturacion.Mobile.DTOs;

namespace InventarioFacturacion.Mobile.Services;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(string username, string password);
    Task LogoutAsync();
    Task<UserInfo?> GetCurrentUserAsync();
    bool IsAuthenticated { get; }
    string? Token { get; }
    UserInfo? CurrentUser { get; }
}

public class AuthService : IAuthService
{
    private readonly IAuthApi _authApi;
    private readonly ISecureStorageService _secureStorage;
    private string? _token;
    private UserInfo? _currentUser;

    public AuthService(IAuthApi authApi, ISecureStorageService secureStorage)
    {
        _authApi = authApi;
        _secureStorage = secureStorage;
    }

    public bool IsAuthenticated => !string.IsNullOrEmpty(_token);
    public string? Token => _token;
    public UserInfo? CurrentUser => _currentUser;

    public async Task<LoginResponse> LoginAsync(string username, string password)
    {
        try
        {
            var request = new LoginRequest
            {
                NombreUsuario = username,
                Password = password
            };

            var response = await _authApi.LoginAsync(request);

            if (response.Success && !string.IsNullOrEmpty(response.Token))
            {
                _token = response.Token;
                _currentUser = response.User;
                
                // Guardar token de forma segura
                await _secureStorage.SetAsync("auth_token", response.Token);
                await _secureStorage.SetAsync("user_id", response.User?.Id.ToString() ?? "");
            }

            return response;
        }
        catch (Refit.ApiException apiEx)
        {
            // Error de API (400, 401, 500, etc.)
            var errorMessage = "Error de autenticación";
            
            if (!string.IsNullOrEmpty(apiEx.Content))
            {
                errorMessage = apiEx.Content;
            }
            else if (apiEx.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            {
                errorMessage = "Usuario o contraseña incorrectos";
            }
            else if (apiEx.StatusCode == System.Net.HttpStatusCode.BadRequest)
            {
                errorMessage = "Datos de inicio de sesión inválidos";
            }
            
            return new LoginResponse
            {
                Mensaje = errorMessage,
                Data = null
            };
        }
        catch (Exception ex)
        {
            return new LoginResponse
            {
                Mensaje = $"Error al conectar con el servidor: {ex.Message}",
                Data = null
            };
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            await _authApi.LogoutAsync();
        }
        catch
        {
            // Ignorar errores al hacer logout en el servidor
        }
        finally
        {
            _token = null;
            _currentUser = null;
            await _secureStorage.RemoveAsync("auth_token");
            await _secureStorage.RemoveAsync("user_id");
        }
    }

    public async Task<UserInfo?> GetCurrentUserAsync()
    {
        if (_currentUser != null)
            return _currentUser;

        try
        {
            _currentUser = await _authApi.GetCurrentUserAsync();
            return _currentUser;
        }
        catch
        {
            // Si falla, retornar null
        }

        return null;
    }

    public async Task InitializeAsync()
    {
        _token = await _secureStorage.GetAsync("auth_token");
        if (!string.IsNullOrEmpty(_token))
        {
            await GetCurrentUserAsync();
        }
    }
}
