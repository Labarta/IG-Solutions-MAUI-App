// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Code-behind de la página de dashboard
// Fecha: 2025
// ================================================================

using InventarioFacturacion.Mobile.ViewModels;

namespace InventarioFacturacion.Mobile.Views;

public partial class DashboardPage : ContentPage
{
    private readonly DashboardViewModel _viewModel;

    public DashboardPage(DashboardViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        System.Diagnostics.Debug.WriteLine("=== DASHBOARD PAGE APPEARING ===");
        try
        {
            System.Diagnostics.Debug.WriteLine("Llamando InitializeAsync del ViewModel...");
            await _viewModel.InitializeAsync();
            System.Diagnostics.Debug.WriteLine("InitializeAsync completado exitosamente");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"=== ERROR EN DASHBOARD PAGE APPEARING ===");
            System.Diagnostics.Debug.WriteLine($"Tipo: {ex.GetType().Name}");
            System.Diagnostics.Debug.WriteLine($"Mensaje: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException.Message}");
            }
        }
        finally
        {
            System.Diagnostics.Debug.WriteLine("=== FIN DASHBOARD PAGE APPEARING ===");
        }
    }
}
