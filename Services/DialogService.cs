// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Servicio de diálogos y notificaciones
// Fecha: 2025
// ================================================================

namespace InventarioFacturacion.Mobile.Services;

public interface IDialogService
{
    Task ShowAlertAsync(string title, string message, string cancel = "OK");
    Task<bool> ShowConfirmAsync(string title, string message, string accept = "Sí", string cancel = "No");
    Task<string?> ShowPromptAsync(string title, string message, string accept = "OK", string cancel = "Cancelar", string? placeholder = null);
    Task ShowToastAsync(string message);
}

public class DialogService : IDialogService
{
    public async Task ShowAlertAsync(string title, string message, string cancel = "OK")
    {
        if (Application.Current?.MainPage != null)
        {
            await Application.Current.MainPage.DisplayAlert(title, message, cancel);
        }
    }

    public async Task<bool> ShowConfirmAsync(string title, string message, string accept = "Sí", string cancel = "No")
    {
        if (Application.Current?.MainPage != null)
        {
            return await Application.Current.MainPage.DisplayAlert(title, message, accept, cancel);
        }
        return false;
    }

    public async Task<string?> ShowPromptAsync(string title, string message, string accept = "OK", string cancel = "Cancelar", string? placeholder = null)
    {
        if (Application.Current?.MainPage != null)
        {
            return await Application.Current.MainPage.DisplayPromptAsync(title, message, accept, cancel, placeholder);
        }
        return null;
    }

    public async Task ShowToastAsync(string message)
    {
        // Implementar con CommunityToolkit.Maui Toast
        await Task.CompletedTask;
        // TODO: Implementar Toast cuando se configure CommunityToolkit.Maui
    }
}
