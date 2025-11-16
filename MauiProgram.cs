// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Configuración principal de la aplicación MAUI
// Fecha: 2025
// ================================================================

using Microsoft.Extensions.Logging;
using CommunityToolkit.Maui;
using Refit;
using InventarioFacturacion.Mobile.Services;
using InventarioFacturacion.Mobile.Services.Api;
using InventarioFacturacion.Mobile.ViewModels;
using InventarioFacturacion.Mobile.Views;
using System.Net.Http.Headers;

namespace InventarioFacturacion.Mobile;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// Configurar la URL base de la API
		var baseUrl = DeviceInfo.Platform == DevicePlatform.Android
			? "http://10.0.2.2:5000" // Emulador Android
			: "http://localhost:5000"; // iOS, Windows, etc.

		// Registrar HttpClient con autenticación
		builder.Services.AddSingleton<ISecureStorageService, SecureStorageService>();
		
		builder.Services.AddTransient<AuthenticatedHttpClientHandler>();
		
		builder.Services.AddHttpClient("AuthenticatedClient", client =>
		{
			client.BaseAddress = new Uri(baseUrl);
			client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
		})
		.AddHttpMessageHandler<AuthenticatedHttpClientHandler>();

		// Registrar APIs de Refit
		builder.Services.AddRefitClient<IAuthApi>()
			.ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl));

		builder.Services.AddRefitClient<IProductosApi>()
			.ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl))
			.AddHttpMessageHandler<AuthenticatedHttpClientHandler>();

		builder.Services.AddRefitClient<IClientesApi>()
			.ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl))
			.AddHttpMessageHandler<AuthenticatedHttpClientHandler>();

		builder.Services.AddRefitClient<IFacturasApi>()
			.ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl))
			.AddHttpMessageHandler<AuthenticatedHttpClientHandler>();

		builder.Services.AddRefitClient<IInventarioApi>()
			.ConfigureHttpClient(c => c.BaseAddress = new Uri(baseUrl))
			.AddHttpMessageHandler<AuthenticatedHttpClientHandler>();

		// Registrar servicios
		builder.Services.AddSingleton<ISecureStorageService, SecureStorageService>();
		builder.Services.AddSingleton<IAuthService, AuthService>();
		builder.Services.AddSingleton<INavigationService, NavigationService>();
		builder.Services.AddSingleton<IDialogService, DialogService>();

		// Registrar ViewModels
		builder.Services.AddTransient<LoginViewModel>();
		builder.Services.AddTransient<DashboardViewModel>();
		builder.Services.AddTransient<ProductosViewModel>();

		// Registrar Views
		builder.Services.AddTransient<TestPage>();
		builder.Services.AddTransient<LoginPage>();
		builder.Services.AddTransient<LoginPageModern>();
		builder.Services.AddTransient<DashboardPage>();
		builder.Services.AddTransient<ProductosPage>();

		return builder.Build();
	}
}

// Handler para agregar el token de autenticación a las peticiones
public class AuthenticatedHttpClientHandler : DelegatingHandler
{
	private readonly ISecureStorageService _secureStorage;

	public AuthenticatedHttpClientHandler(ISecureStorageService secureStorage)
	{
		_secureStorage = secureStorage;
		// NO asignar InnerHandler aquí - HttpClientFactory lo hace automáticamente
	}

	protected override async Task<HttpResponseMessage> SendAsync(
		HttpRequestMessage request, 
		CancellationToken cancellationToken)
	{
		var token = await _secureStorage.GetAsync("auth_token");
		
		if (!string.IsNullOrEmpty(token))
		{
			request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
		}

		return await base.SendAsync(request, cancellationToken);
	}
}
