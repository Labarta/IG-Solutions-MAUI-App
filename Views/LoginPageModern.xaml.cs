// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Code-behind para LoginPageModern
// Fecha: 2025
// ================================================================

using InventarioFacturacion.Mobile.ViewModels;

namespace InventarioFacturacion.Mobile.Views;

public partial class LoginPageModern : ContentPage
{
    public LoginPageModern(LoginViewModel viewModel)
    {
        try
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error in LoginPageModern constructor: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            throw;
        }
    }
}
