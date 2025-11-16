// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: ViewModel para la gestión de productos
// Fecha: 2025
// ================================================================

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using InventarioFacturacion.Mobile.Services;
using InventarioFacturacion.Mobile.Services.Api;
using InventarioFacturacion.Mobile.Models;
using System.Collections.ObjectModel;

namespace InventarioFacturacion.Mobile.ViewModels;

public partial class ProductosViewModel : BaseViewModel
{
    private readonly IProductosApi _productosApi;
    private readonly INavigationService _navigationService;
    private readonly IDialogService _dialogService;

    [ObservableProperty]
    private ObservableCollection<Producto> productos = new();

    [ObservableProperty]
    private string searchText = string.Empty;

    [ObservableProperty]
    private int currentPage = 1;

    [ObservableProperty]
    private int totalPages;

    [ObservableProperty]
    private bool hasMoreItems;

    public ProductosViewModel(
        IProductosApi productosApi,
        INavigationService navigationService,
        IDialogService dialogService)
    {
        _productosApi = productosApi;
        _navigationService = navigationService;
        _dialogService = dialogService;
        Title = "Productos";
    }

    public async Task InitializeAsync()
    {
        await LoadProductosAsync();
    }

    [RelayCommand]
    private async Task LoadProductosAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            var response = await _productosApi.GetProductosAsync(
                CurrentPage, 
                20, 
                string.IsNullOrWhiteSpace(SearchText) ? null : SearchText);

            if (CurrentPage == 1)
            {
                Productos.Clear();
            }

            foreach (var producto in response.Items)
            {
                Productos.Add(producto);
            }

            TotalPages = response.TotalPages;
            HasMoreItems = CurrentPage < TotalPages;
        }
        catch (Exception ex)
        {
            await _dialogService.ShowAlertAsync("Error", $"Error al cargar productos: {ex.Message}");
        }
        finally
        {
            IsBusy = false;
            IsRefreshing = false;
        }
    }

    [RelayCommand]
    private async Task RefreshAsync()
    {
        CurrentPage = 1;
        await LoadProductosAsync();
    }

    [RelayCommand]
    private async Task LoadMoreAsync()
    {
        if (HasMoreItems && !IsBusy)
        {
            CurrentPage++;
            await LoadProductosAsync();
        }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        CurrentPage = 1;
        await LoadProductosAsync();
    }

    [RelayCommand]
    private async Task ProductoSelectedAsync(Producto producto)
    {
        if (producto == null)
            return;

        var parameters = new Dictionary<string, object>
        {
            { "ProductoId", producto.Id }
        };

        await _navigationService.NavigateToAsync("productodetalle", parameters);
    }

    [RelayCommand]
    private async Task AddProductoAsync()
    {
        await _navigationService.NavigateToAsync("productonuevo");
    }
}
