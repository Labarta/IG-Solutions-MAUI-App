# Inventario y Facturación - Aplicación Móvil MAUI

Aplicación móvil multiplataforma desarrollada con .NET MAUI para el sistema de inventario y facturación.

## 🚀 Características

### Arquitectura Moderna
- **MVVM Pattern** con CommunityToolkit.Mvvm
- **Inyección de Dependencias** nativa de .NET
- **Refit** para comunicación con API REST
- **CommunityToolkit.Maui** para componentes UI avanzados
- **Secure Storage** para almacenamiento seguro de tokens

### Funcionalidades Principales
- ✅ Autenticación JWT
- ✅ Dashboard con métricas en tiempo real
- ✅ Gestión de productos con búsqueda y paginación
- ✅ Gestión de clientes
- ✅ Creación y consulta de facturas
- ✅ Control de inventario
- ✅ Alertas de stock bajo
- ✅ Navegación con Shell y Flyout Menu

## 📁 Estructura del Proyecto

```
InventarioFacturacion.Mobile/
├── Models/                 # Modelos de datos
│   ├── Usuario.cs
│   ├── Producto.cs
│   ├── Cliente.cs
│   ├── FacturaVenta.cs
│   └── Inventario.cs
├── DTOs/                   # Data Transfer Objects
│   ├── LoginRequest.cs
│   └── ApiResponse.cs
├── Services/               # Servicios de negocio
│   ├── Api/               # Interfaces Refit
│   │   ├── IAuthApi.cs
│   │   ├── IProductosApi.cs
│   │   ├── IClientesApi.cs
│   │   ├── IFacturasApi.cs
│   │   └── IInventarioApi.cs
│   ├── AuthService.cs
│   ├── NavigationService.cs
│   ├── DialogService.cs
│   └── SecureStorageService.cs
├── ViewModels/            # ViewModels con MVVM Toolkit
│   ├── BaseViewModel.cs
│   ├── LoginViewModel.cs
│   ├── DashboardViewModel.cs
│   └── ProductosViewModel.cs
├── Views/                 # Páginas XAML
│   ├── LoginPage.xaml
│   ├── DashboardPage.xaml
│   └── ProductosPage.xaml
├── Resources/             # Recursos (imágenes, fuentes, etc.)
├── AppShell.xaml         # Navegación principal
├── MauiProgram.cs        # Configuración de servicios
└── App.xaml.cs           # Punto de entrada

```

## 🛠️ Tecnologías Utilizadas

### Frameworks y Librerías
- **.NET MAUI 8.0** - Framework multiplataforma
- **CommunityToolkit.Mvvm 8.3.2** - MVVM helpers y source generators
- **CommunityToolkit.Maui 9.1.1** - Componentes UI avanzados
- **Refit 7.2.22** - Cliente HTTP tipado
- **Microsoft.Extensions.Http** - HttpClientFactory

### Plataformas Soportadas
- ✅ Android (API 21+)
- ✅ iOS (11.0+)
- ✅ Windows (10.0.17763.0+)
- ✅ macOS Catalyst (13.1+)

## 🔧 Configuración

### Prerrequisitos
1. Visual Studio 2022 17.8+ o Visual Studio Code con extensión .NET MAUI
2. .NET 8.0 SDK
3. Workloads de MAUI instalados:
   ```bash
   dotnet workload install maui
   ```

### Configuración de la API

La URL base de la API se configura automáticamente en `MauiProgram.cs`:

```csharp
var baseUrl = DeviceInfo.Platform == DevicePlatform.Android
    ? "http://10.0.2.2:5000"      // Emulador Android
    : "http://localhost:5000";     // iOS, Windows, etc.
```

Para producción, actualiza esta URL a tu servidor.

## 🚀 Ejecución

### Desde Visual Studio 2022
1. Abrir `InventarioFacturacion.Mobile.csproj`
2. Seleccionar la plataforma de destino (Android, iOS, Windows)
3. Presionar F5 o hacer clic en "Run"

### Desde línea de comandos

**Windows:**
```bash
dotnet build -t:Run -f net8.0-windows10.0.19041.0
```

**Android:**
```bash
dotnet build -t:Run -f net8.0-android
```

**iOS (requiere Mac):**
```bash
dotnet build -t:Run -f net8.0-ios
```

## 🔐 Autenticación

La aplicación utiliza JWT para autenticación:
1. El token se almacena de forma segura usando `SecureStorage`
2. Se agrega automáticamente a todas las peticiones HTTP mediante `AuthenticatedHttpClientHandler`
3. Al cerrar sesión, el token se elimina del almacenamiento seguro

### Usuarios de prueba
- **Usuario:** admin | **Contraseña:** admin123
- **Usuario:** vendedor | **Contraseña:** vendedor123
- **Usuario:** contador | **Contraseña:** contador123

## 📱 Características de UI

### Diseño Moderno
- **Material Design** con colores personalizados
- **Tarjetas con sombras** y bordes redondeados
- **Animaciones suaves** en transiciones
- **Iconos emoji** para mejor UX
- **Responsive design** para diferentes tamaños de pantalla

### Navegación
- **Shell Navigation** con Flyout Menu
- **Navegación por rutas** tipadas
- **Deep linking** soportado
- **Back navigation** automática

### Componentes Reutilizables
- `BaseViewModel` con propiedades comunes (IsBusy, Title, IsRefreshing)
- Servicios inyectables para lógica compartida
- Templates de datos reutilizables

## 🔄 Sincronización con API

### Manejo de Errores
- Try-catch en todos los ViewModels
- Mensajes de error amigables al usuario
- Logging de errores en debug

### Paginación
- Implementada en listas de productos
- Carga incremental al hacer scroll
- Indicador de carga visible

### Refresh
- Pull-to-refresh en todas las listas
- Actualización manual de datos
- Indicador visual de actualización

## 🧪 Testing

### Estructura para Tests
```
InventarioFacturacion.Mobile.Tests/
├── ViewModels/
├── Services/
└── Integration/
```

### Comandos de Testing
```bash
dotnet test
```

## 📦 Publicación

### Android (APK/AAB)
```bash
dotnet publish -f net8.0-android -c Release
```

### iOS (IPA)
```bash
dotnet publish -f net8.0-ios -c Release
```

### Windows (MSIX)
```bash
dotnet publish -f net8.0-windows10.0.19041.0 -c Release
```

## 🎨 Personalización

### Colores
Los colores se definen en `Resources/Styles/Colors.xaml`:
- Primary: Color principal de la aplicación
- Secondary: Color secundario
- Tertiary: Color terciario

### Fuentes
Las fuentes se configuran en `MauiProgram.cs`:
- OpenSans-Regular
- OpenSans-Semibold

## 📝 Próximas Mejoras

- [ ] Modo offline con sincronización
- [ ] Notificaciones push
- [ ] Escaneo de códigos de barras
- [ ] Generación de reportes PDF
- [ ] Gráficos y estadísticas avanzadas
- [ ] Soporte para múltiples idiomas
- [ ] Tema oscuro/claro
- [ ] Biometría para login

## 🤝 Contribución

1. Fork el proyecto
2. Crea una rama para tu feature (`git checkout -b feature/AmazingFeature`)
3. Commit tus cambios (`git commit -m 'Add some AmazingFeature'`)
4. Push a la rama (`git push origin feature/AmazingFeature`)
5. Abre un Pull Request

## 📄 Licencia

Este proyecto es de uso interno y educativo.

---

**Desarrollado con ❤️ usando .NET MAUI y las mejores prácticas de desarrollo móvil**
