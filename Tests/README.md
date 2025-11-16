# Pruebas Unitarias - Inventario y Facturación Mobile

Este proyecto contiene pruebas unitarias para la aplicación móvil MAUI.

## 🚀 Ejecutar Pruebas

### Todas las pruebas
```powershell
dotnet test Tests/InventarioFacturacion.Mobile.Tests.csproj
```

### Con detalles
```powershell
dotnet test Tests/InventarioFacturacion.Mobile.Tests.csproj --verbosity normal
```

### Con cobertura
```powershell
dotnet test Tests/InventarioFacturacion.Mobile.Tests.csproj --collect:"XPlat Code Coverage"
```

### Pruebas específicas
```powershell
dotnet test Tests/InventarioFacturacion.Mobile.Tests.csproj --filter "FullyQualifiedName~LoginResponse"
```

## 📁 Estructura

```
Tests/
├── DTOs/                    # Pruebas de DTOs
│   └── LoginResponseTests.cs
├── Models/                  # Pruebas de modelos
├── ViewModels/             # Pruebas de ViewModels (con mocks)
└── README.md
```

## ✅ Cobertura Actual

- ✅ DTOs: LoginResponse, LoginData, LoginRequest
- 🔄 Modelos: Pendiente
- 🔄 ViewModels: Pendiente

## 🔧 Agregar Nuevas Pruebas

1. Crear archivo en la carpeta correspondiente
2. Usar xUnit y Moq para mocks
3. Seguir el patrón Arrange-Act-Assert
4. Ejecutar `dotnet test` para verificar

## 📝 Ejemplo de Prueba

```csharp
[Fact]
public void MiMetodo_ConParametroValido_DebeRetornarResultadoEsperado()
{
    // Arrange
    var input = "valor";
    
    // Act
    var result = MiClase.MiMetodo(input);
    
    // Assert
    Assert.Equal("esperado", result);
}
```

## 🎯 Beneficios

- ✅ Detectar errores antes de ejecutar en emulador
- ✅ Validar lógica de negocio
- ✅ Documentación viva del código
- ✅ Refactorización segura
- ✅ CI/CD integration ready
