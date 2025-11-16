// ================================================================
// IG Solutions - Inventario y Facturación Mobile
// ================================================================
// Desarrollador: Iván M. Garcia
// Cargo: Software Engineer
// Empresa: IG Solutions
// GitHub: https://github.com/labarta
// ================================================================
// Descripción: Configuración centralizada de la aplicación
// Fecha: 2025
// ================================================================

namespace InventarioFacturacion.Mobile.Helpers;

public static class AppSettings
{
    // API Configuration
    public static string ApiBaseUrl => DeviceInfo.Platform == DevicePlatform.Android
        ? "http://10.0.2.2:5000"      // Android Emulator
        : "http://localhost:5000";     // iOS, Windows, etc.

    // App Configuration
    public static string AppName => "Inventario y Facturación";
    public static string AppVersion => "1.0.0";
    
    // Pagination
    public static int DefaultPageSize => 20;
    public static int MaxPageSize => 100;
    
    // Cache
    public static TimeSpan CacheExpiration => TimeSpan.FromMinutes(5);
    
    // Timeouts
    public static TimeSpan ApiTimeout => TimeSpan.FromSeconds(30);
    
    // Storage Keys
    public static class StorageKeys
    {
        public const string AuthToken = "auth_token";
        public const string UserId = "user_id";
        public const string UserName = "user_name";
        public const string RememberMe = "remember_me";
    }
    
    // Routes
    public static class Routes
    {
        public const string Login = "login";
        public const string Main = "main";
        public const string Productos = "productos";
        public const string ProductoDetalle = "productodetalle";
        public const string ProductoNuevo = "productonuevo";
        public const string Clientes = "clientes";
        public const string Facturas = "facturas";
        public const string Inventario = "inventario";
    }
}
