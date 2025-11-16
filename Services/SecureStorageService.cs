// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Servicio de almacenamiento seguro
// Fecha: 2025
// ================================================================

namespace InventarioFacturacion.Mobile.Services;

public interface ISecureStorageService
{
    Task<string?> GetAsync(string key);
    Task SetAsync(string key, string value);
    Task RemoveAsync(string key);
    Task RemoveAllAsync();
}

public class SecureStorageService : ISecureStorageService
{
    public async Task<string?> GetAsync(string key)
    {
        try
        {
            return await SecureStorage.Default.GetAsync(key);
        }
        catch
        {
            return null;
        }
    }

    public async Task SetAsync(string key, string value)
    {
        try
        {
            await SecureStorage.Default.SetAsync(key, value);
        }
        catch
        {
            // Log error
        }
    }

    public async Task RemoveAsync(string key)
    {
        try
        {
            SecureStorage.Default.Remove(key);
            await Task.CompletedTask;
        }
        catch
        {
            // Log error
        }
    }

    public async Task RemoveAllAsync()
    {
        try
        {
            SecureStorage.Default.RemoveAll();
            await Task.CompletedTask;
        }
        catch
        {
            // Log error
        }
    }
}
