// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: ViewModel para el dashboard principal
// Fecha: 2025
// ================================================================

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventarioFacturacion.Mobile.Services;
using InventarioFacturacion.Mobile.Services.Api;
using InventarioFacturacion.Mobile.Models;
using System.Collections.ObjectModel;

namespace InventarioFacturacion.Mobile.ViewModels;

public partial class DashboardViewModel : BaseViewModel
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;
    private readonly IProductosApi _productosApi;

    [ObservableProperty]
    private string userName = string.Empty;

    [ObservableProperty]
    private int totalProductos;

    [ObservableProperty]
    private int productosStockBajo;

    [ObservableProperty]
    private int facturasHoy;

    [ObservableProperty]
    private decimal ventasHoy;

    [ObservableProperty]
    private ObservableCollection<Producto> productosRecientes = new();

    public DashboardViewModel(
        IAuthService authService,
        INavigationService navigationService,
        IProductosApi productosApi)
    {
        _authService = authService;
        _navigationService = navigationService;
        _productosApi = productosApi;
        Title = "Dashboard";
    }

    public async Task InitializeAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("=== INICIO DASHBOARD INITIALIZE ===");
            
            if (_authService.CurrentUser != null)
            {
                System.Diagnostics.Debug.WriteLine($"Usuario actual: {_authService.CurrentUser.Nombre}");
                UserName = _authService.CurrentUser.Nombre;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine("ADVERTENCIA: CurrentUser es null");
            }

            System.Diagnostics.Debug.WriteLine("Cargando datos del dashboard...");
            await LoadDashboardDataAsync();
            System.Diagnostics.Debug.WriteLine("Datos del dashboard cargados exitosamente");
        }
        catch (Exception ex)
        {
            // Log error but don't crash
            System.Diagnostics.Debug.WriteLine($"=== ERROR EN DASHBOARD INITIALIZE ===");
            System.Diagnostics.Debug.WriteLine($"Tipo: {ex.GetType().Name}");
            System.Diagnostics.Debug.WriteLine($"Mensaje: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            if (ex.InnerException != null)
            {
                System.Diagnostics.Debug.WriteLine($"InnerException: {ex.InnerException.Message}");
            }
        }
        finally
        {
            System.Diagnostics.Debug.WriteLine("=== FIN DASHBOARD INITIALIZE ===");
        }
    }

    [RelayCommand]
    private async Task LoadDashboardDataAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            System.Diagnostics.Debug.WriteLine("=== INICIO LOAD DASHBOARD DATA ===");

            // Set default values first
            TotalProductos = 0;
            ProductosStockBajo = 0;
            FacturasHoy = 0;
            VentasHoy = 0;
            ProductosRecientes.Clear();

            System.Diagnostics.Debug.WriteLine("Llamando a APIs de productos...");
            
            try
            {
                // Cargar datos del dashboard
                var productosTask = _productosApi.GetProductosAsync(1, 5);
                var stockBajoTask = _productosApi.GetProductosStockBajoAsync();

                await Task.WhenAll(productosTask, stockBajoTask);

                var productos = await productosTask;
                var stockBajo = await stockBajoTask;

                System.Diagnostics.Debug.WriteLine($"Productos recibidos: {productos?.Items?.Count ?? 0}");
                System.Diagnostics.Debug.WriteLine($"Stock bajo recibidos: {stockBajo?.Count ?? 0}");

                TotalProductos = productos?.TotalItems ?? 0;
                ProductosStockBajo = stockBajo?.Count ?? 0;

                if (productos?.Items != null)
                {
                    foreach (var producto in productos.Items)
                    {
                        ProductosRecientes.Add(producto);
                    }
                }
                
                System.Diagnostics.Debug.WriteLine("Datos del dashboard cargados correctamente");
            }
            catch (Exception apiEx)
            {
                System.Diagnostics.Debug.WriteLine($"Error en llamadas API (no crítico): {apiEx.Message}");
                // No lanzar excepción, solo usar valores por defecto
            }
        }
        catch (Exception ex)
        {
            // Log error but don't crash
            System.Diagnostics.Debug.WriteLine($"=== ERROR EN LOAD DASHBOARD DATA ===");
            System.Diagnostics.Debug.WriteLine($"Tipo: {ex.GetType().Name}");
            System.Diagnostics.Debug.WriteLine($"Mensaje: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
            
            // Set default values
            TotalProductos = 0;
            ProductosStockBajo = 0;
            FacturasHoy = 0;
            VentasHoy = 0;
        }
        finally
        {
            IsBusy = false;
            System.Diagnostics.Debug.WriteLine("=== FIN LOAD DASHBOARD DATA ===");
        }
    }

    [RelayCommand]
    private async Task NavigateToProductosAsync()
    {
        await _navigationService.NavigateToAsync("productos");
    }

    [RelayCommand]
    private async Task NavigateToFacturasAsync()
    {
        await _navigationService.NavigateToAsync("facturas");
    }

    [RelayCommand]
    private async Task NavigateToClientesAsync()
    {
        await _navigationService.NavigateToAsync("clientes");
    }

    [RelayCommand]
    private async Task NavigateToInventarioAsync()
    {
        await _navigationService.NavigateToAsync("inventario");
    }
}
