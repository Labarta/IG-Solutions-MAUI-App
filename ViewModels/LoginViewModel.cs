// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: ViewModel para la pantalla de login
// Fecha: 2025
// ================================================================

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventarioFacturacion.Mobile.Services;

namespace InventarioFacturacion.Mobile.ViewModels;

public partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [ObservableProperty]
    private bool rememberMe;

    public LoginViewModel(
        IAuthService authService,
        INavigationService navigationService,
        IDialogService dialogService)
    {
        _authService = authService;
        _navigationService = navigationService;
        _dialogService = dialogService;
        Title = "Iniciar Sesión";
    }

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (IsBusy)
            return;

        if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
        {
            await _dialogService.ShowAlertAsync("Error", "Por favor ingrese usuario y contraseña");
            return;
        }

        try
        {
            IsBusy = true;
            System.Diagnostics.Debug.WriteLine("=== INICIO LOGIN ===");
            Console.WriteLine("MAUI_LOGIN: === INICIO LOGIN ===");

            System.Diagnostics.Debug.WriteLine($"Llamando LoginAsync con usuario: {Username}");
            Console.WriteLine($"MAUI_LOGIN: Llamando LoginAsync con usuario: {Username}");
            var response = await _authService.LoginAsync(Username, Password);
            System.Diagnostics.Debug.WriteLine($"Respuesta recibida - Success: {response.Success}, Message: {response.Message}");
            Console.WriteLine($"MAUI_LOGIN: Respuesta recibida - Success: {response.Success}, Message: {response.Message}");

            if (response.Success)
            {
                System.Diagnostics.Debug.WriteLine("Login exitoso, navegando a //main");
                Console.WriteLine("MAUI_LOGIN: Login exitoso, navegando a //main");
                // Navegar al dashboard
                await _navigationService.NavigateToAsync("//main");
                System.Diagnostics.Debug.WriteLine("Navegación completada");
                Console.WriteLine("MAUI_LOGIN: Navegación completada");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"Login fallido: {response.Message}");
                await _dialogService.ShowAlertAsync("Error", response.Message);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"=== ERROR EN LOGIN ===");
            Console.WriteLine($"MAUI_LOGIN: === ERROR EN LOGIN ===");
            System.Diagnostics.Debug.WriteLine($"Tipo: {ex.GetType().Name}");
            Console.WriteLine($"MAUI_LOGIN: Tipo: {ex.GetType().Name}");
            System.Diagnostics.Debug.WriteLine($"Mensaje: {ex.Message}");
            Console.WriteLine($"MAUI_LOGIN: Mensaje: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            Console.WriteLine($"MAUI_LOGIN: StackTrace: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException.Message}");
                Console.WriteLine($"MAUI_LOGIN: InnerException: {ex.InnerException.Message}");
                System.Diagnostics.Debug.WriteLine($"InnerStackTrace: {ex.InnerException.StackTrace}");
            }
            
            var errorMessage = $"Error al iniciar sesión: {ex.Message}";
            if (ex.InnerException != null)
            {
                errorMessage += $"\nDetalle: {ex.InnerException.Message}";
            }
            await _dialogService.ShowAlertAsync("Error", errorMessage);
        }
        finally
        {
            IsBusy = false;
            System.Diagnostics.Debug.WriteLine("=== FIN LOGIN ===");
        }
    }

    [RelayCommand]
    private void ForgotPassword()
    {
        // TODO: Implementar recuperación de contraseña
    }
}
