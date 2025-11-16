# 🚀 Guía de Inicio Rápido - Inventario y Facturación Mobile

> **Distribuido por IG Solutions** · Software Engineer: **Iván M. García (Labarta)** · Repositorio público sugerido: `https://github.com/Labarta/IG-Solutions-MAUI-App`

Esta guía documenta la configuración completa del proyecto, su estructura técnica y las instrucciones para publicarlo en GitHub de forma segura.

---

## ✅ Proyecto Completado

Tu aplicación móvil .NET MAUI está lista para ejecutarse. El proyecto incluye:

### 📦 Características Implementadas

✅ **Arquitectura Moderna**
- MVVM Pattern con CommunityToolkit.Mvvm
- Inyección de dependencias
- Navegación con Shell
- Refit para API REST

✅ **Funcionalidades**
- Sistema de autenticación JWT
- Dashboard con métricas
- Gestión de productos con búsqueda
- Navegación con menú lateral (Flyout)
- Almacenamiento seguro de tokens

✅ **UI Profesional**
- Diseño moderno con Material Design
- Tarjetas con sombras y bordes redondeados
- Colores personalizados
- Iconos emoji para mejor UX
- Pull-to-refresh en listas

## 🏗️ Estructura del Proyecto

| Capas | Descripción |
|-------|-------------|
| **Presentación (Views)** | Páginas MAUI XAML con estilos modernos inspirados en Syncfusion UI Kit, usando exclusivamente controles nativos. |
| **Lógica (ViewModels)** | Implementan MVVM con CommunityToolkit.Mvvm (atributos `[ObservableProperty]`, `[RelayCommand]`). |
| **Servicios** | `Services` (navegación, diálogos, almacenamiento seguro) y `Services/Api` (Refit para Auth, Productos, Clientes, Facturas, Inventario). |
| **Datos** | `Models` y `DTOs` alineados al backend InventarioFacturacion.API. |
| **Infraestructura** | `MauiProgram.cs` registra DI, handlers autenticados y configuraciones multi-plataforma. |


```
MAUI/
├── Models/              # Modelos de datos
├── DTOs/                # Data Transfer Objects
├── Services/            # Servicios de negocio
│   └── Api/            # Interfaces Refit
├── ViewModels/          # ViewModels con MVVM
├── Views/               # Páginas XAML
├── Helpers/             # Clases auxiliares
├── Resources/           # Recursos (imágenes, fuentes)
├── AppShell.xaml       # Navegación principal
├── MauiProgram.cs      # Configuración DI
└── App.xaml.cs         # Punto de entrada
```

## ⚙️ Configuración Detallada

- **Target Frameworks:** `net8.0-android`, `net8.0-ios`, `net8.0-windows10.0.19041.0`, `net8.0-maccatalyst`.
- **Workloads requeridos:** `dotnet workload install maui` (Windows + Android). Para iOS/Mac, instalar workloads en macOS.
- **Dependencias clave:**
  - `CommunityToolkit.Mvvm` 8.3.2
  - `CommunityToolkit.Maui` 9.1.1
  - `Refit` 7.2.22
  - `Microsoft.Extensions.Http` (para HttpClientFactory + handler autenticado)
- **Autenticación:** JWT almacenado en `SecureStorage` mediante `ISecureStorageService`.
- **Logging:** `Console.WriteLine` + `System.Diagnostics.Debug` en Login y Dashboard para depuración en Android (`logcat`).
- **Temas y estilos:** `Resources/Styles/ModernStyles.xaml` centraliza paleta oscura, gradientes y cards. Se fusiona en `App.xaml`.

## 🚀 Cómo Ejecutar

### Opción 1: Visual Studio 2022

1. Abre el archivo `InventarioFacturacion.Mobile.csproj`
2. Selecciona la plataforma de destino:
   - **Windows Machine** para ejecutar en Windows
   - **Android Emulator** para Android
   - **iOS Simulator** para iOS (requiere Mac)
3. Presiona `F5` o clic en el botón "Run"

### Opción 2: Línea de Comandos

**Windows:**
```bash
cd C:\Users\elalf\CascadeProjects\InventarioFacturacion\MAUI
dotnet build -t:Run -f net8.0-windows10.0.19041.0
```

**Android:**
```bash
dotnet build -t:Run -f net8.0-android
```

## ⚙️ Configuración de la API

### URL de la API

La aplicación se conecta automáticamente a:
- **Android Emulator:** `http://10.0.2.2:5000`
- **Windows/iOS:** `http://localhost:5000`

Para cambiar la URL, edita `MauiProgram.cs` línea 31-33:

```csharp
var baseUrl = DeviceInfo.Platform == DevicePlatform.Android
    ? "http://10.0.2.2:5000"      // Tu URL para Android
    : "http://localhost:5000";     // Tu URL para otras plataformas
```

### Iniciar el Backend

Antes de ejecutar la app móvil, asegúrate de que el backend esté corriendo:

```bash
cd C:\Users\elalf\CascadeProjects\InventarioFacturacion\backend\InventarioFacturacion.API
dotnet run
```

El backend debe estar disponible en `http://localhost:5000`

## 🔐 Credenciales de Prueba

Usa estas credenciales para iniciar sesión:

| Usuario | Contraseña | Rol |
|---------|------------|-----|
| admin | admin123 | Admin |
| vendedor | vendedor123 | Vendedor |
| contador | contador123 | Contador |

## 📱 Plataformas Probadas

- ✅ **Windows** - Compilación exitosa
- ⚠️ **Android** - Requiere emulador o dispositivo
- ⚠️ **iOS** - Requiere Mac con Xcode
- ⚠️ **macOS** - Requiere Mac

## 🛠️ Solución de Problemas

### Error: "No se puede conectar a la API"

**Problema:** La app no puede comunicarse con el backend.

**Solución:**
1. Verifica que el backend esté corriendo en `http://localhost:5000`
2. Para Android Emulator, usa `http://10.0.2.2:5000`
3. Desactiva temporalmente el firewall de Windows
4. Verifica que CORS esté configurado en el backend

### Error: "Certificado SSL no válido"

**Problema:** Error de certificado HTTPS en desarrollo.

**Solución:**
1. Usa HTTP en lugar de HTTPS en desarrollo
2. O instala el certificado de desarrollo:
   ```bash
   dotnet dev-certs https --trust
   ```

### Error: "Workload no instalado"

**Problema:** Falta el workload de MAUI.

**Solución:**
```bash
dotnet workload install maui
```

### La app se cierra al iniciar

**Problema:** Error en tiempo de ejecución.

**Solución:**
1. Revisa los logs en Output de Visual Studio
2. Verifica que todas las dependencias estén instaladas
3. Limpia y reconstruye el proyecto:
   ```bash
   dotnet clean
   dotnet build
   ```

## 📚 Próximos Pasos

### 1. Agregar Más Páginas

Crea nuevas páginas siguiendo el patrón existente:

```csharp
// 1. Crear ViewModel
public partial class MiViewModel : BaseViewModel
{
    [ObservableProperty]
    private string miPropiedad;
    
    [RelayCommand]
    private async Task MiComandoAsync()
    {
        // Lógica aquí
    }
}

// 2. Crear View (XAML)
// 3. Registrar en MauiProgram.cs
// 4. Agregar ruta en AppShell.xaml
```

### 2. Implementar Páginas Faltantes

Las siguientes páginas están pendientes:
- Detalle de producto
- Crear/editar producto
- Lista de clientes
- Detalle de cliente
- Lista de facturas
- Crear factura
- Vista de inventario

### 3. Agregar Funcionalidades

Considera agregar:
- Modo offline con sincronización
- Escaneo de códigos de barras
- Notificaciones push
- Generación de reportes PDF
- Gráficos y estadísticas
- Tema oscuro/claro
- Múltiples idiomas

### 4. Optimizaciones

- Implementar caché local
- Agregar indicadores de carga
- Mejorar manejo de errores
- Agregar validaciones de formularios
- Implementar retry policies

## 🎨 Personalización

### Branding oficial IG Solutions

- **Logo principal:** `Resources/Images/ig_logo.svg` (ya referenciado en LoginPageModern).
- **Marca en UI:**
  - Login: footer `© 2025 IG Solutions. Powered by IG Solutions.`
  - Dashboard y Flyout: etiquetas "Powered by IG Solutions" y gradientes corporativos.
- **Colores corporativos:** definidos en `ModernStyles.xaml` (`PrimaryColor`, gradientes índigo/violeta/naranja).

Para cambiar el logo sólo reemplaza el SVG manteniendo dimensiones similares (200x120) para conservar proporción.

### Cambiar Colores

Edita `Resources/Styles/Colors.xaml`:

```xml
<Color x:Key="Primary">#512BD4</Color>
<Color x:Key="Secondary">#DFD8F7</Color>
```

### Cambiar Logo

Reemplaza `Resources/AppIcon/appicon.svg` con tu logo.

### Cambiar Nombre de la App

Edita `InventarioFacturacion.Mobile.csproj`:

```xml
<ApplicationTitle>Tu Nombre de App</ApplicationTitle>
<ApplicationId>com.tuempresa.tuapp</ApplicationId>
```

### Recursos Adicionales

#### Documentación

*   [.NET MAUI Docs](https://learn.microsoft.com/dotnet/maui/)
*   [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)
*   [Refit](https://github.com/reactiveui/refit)
### Tutoriales
- [MAUI Blazor Hybrid](https://learn.microsoft.com/dotnet/maui/tutorials/blazor-hybrid)
- [MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/)

## 💡 Tips de Desarrollo

1. **Hot Reload:** Usa XAML Hot Reload para ver cambios en tiempo real
2. **Debugging:** Usa breakpoints en ViewModels para depurar lógica
3. **Emuladores:** Usa emuladores rápidos como Android x86_64
4. **Logs:** Revisa siempre la ventana Output en Visual Studio

## 🎉 ¡Listo para Desarrollar!

Tu proyecto está completamente configurado y listo para ejecutarse. 

**Siguiente paso:** Inicia el backend y ejecuta la aplicación móvil.

```bash
# Terminal 1 - Backend
cd C:\Users\elalf\CascadeProjects\InventarioFacturacion\backend\InventarioFacturacion.API
dotnet run

# Terminal 2 - Mobile (Windows)
cd C:\Users\elalf\CascadeProjects\InventarioFacturacion\MAUI
dotnet build -t:Run -f net8.0-windows10.0.19041.0
```

¡Disfruta desarrollando tu aplicación móvil! 🚀

---

## 🌐 Publicar en GitHub (Repositorio Público)

1. **Configura el remoto** (si no existe):
   ```bash
   git init
   git remote add origin https://github.com/Labarta/IG-Solutions-MAUI-App.git
   ```
2. **Verifica el estado actual:**
   ```bash
   git status
   ```
3. **Incluye todos los archivos del proyecto MAUI:**
   ```bash
   git add .
   git commit -m "feat: publish IG Solutions MAUI app"
   ```
4. **Sube al repositorio público (rama principal):**
   ```bash
   git branch -M main
   git push -u origin main
   ```
5. **Confirma en GitHub:** visita `https://github.com/Labarta/IG-Solutions-MAUI-App` y verifica que la app esté listada como pública con la documentación actual.

> **Nota:** agrega un archivo `README.md` (puedes reutilizar esta guía) en la raíz del repo para que GitHub muestre la documentación desde el inicio.
