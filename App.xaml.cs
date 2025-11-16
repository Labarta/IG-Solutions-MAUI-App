// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Punto de entrada de la aplicación
// Fecha: 2025
// ================================================================

using InventarioFacturacion.Mobile.Services;
using InventarioFacturacion.Mobile.Views;

namespace InventarioFacturacion.Mobile;

public partial class App : Application
{
	private readonly IAuthService _authService;

	public App(IAuthService authService)
	{
		try
		{
			InitializeComponent();
			_authService = authService;

			// Registrar rutas de navegación
			Routing.RegisterRoute("login", typeof(LoginPage));
			Routing.RegisterRoute("main", typeof(DashboardPage));
			Routing.RegisterRoute("productos", typeof(ProductosPage));

			MainPage = new AppShell();
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Error in App constructor: {ex.Message}");
			System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
			if (ex.InnerException != null)
			{
				System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
			}
			throw;
		}
	}

	protected override void OnStart()
	{
		try
		{
			base.OnStart();
			
			// No hacer navegación automática aquí - dejar que AppShell maneje la ruta inicial
		}
		catch (Exception ex)
		{
			System.Diagnostics.Debug.WriteLine($"Error in OnStart: {ex.Message}");
			System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
		}
	}
}
