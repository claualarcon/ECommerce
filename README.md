# 🛒 E-Commerce API

API REST modular para un sistema de comercio electrónico desarrollada con ASP.NET Core 9.0 y PostgreSQL. La aplicación utiliza una arquitectura de plugins que permite agregar módulos de forma dinámica.

## 📋 Tabla de Contenidos

- [Características](#-características)
- [Tecnologías](#-tecnologías)
- [Requisitos Previos](#-requisitos-previos)
- [Instalación](#-instalación)
- [Configuración](#-configuración)
- [Estructura del Proyecto](#-estructura-del-proyecto)
- [Módulos](#-módulos)
- [API Endpoints](#-api-endpoints)
- [Base de Datos y Migraciones](#-base-de-datos-y-migraciones)
- [Autenticación](#-autenticación)
- [Desarrollo](#-desarrollo)
- [Scripts Útiles](#-scripts-útiles)

## ✨ Características

- **Arquitectura Modular**: Sistema basado en plugins que permite agregar módulos dinámicamente
- **Autenticación JWT**: Sistema de autenticación seguro con tokens JWT
- **Auto-migraciones**: Migraciones automáticas de base de datos en modo desarrollo
- **PostgreSQL**: Base de datos relacional robusta
- **CORS Configurado**: Listo para desarrollo frontend
- **API RESTful**: Endpoints REST bien estructurados
- **Separación de Responsabilidades**: Arquitectura limpia con servicios, repositorios y DTOs

## 🛠 Tecnologías

- **.NET 9.0**: Framework principal
- **ASP.NET Core**: Framework web
- **Entity Framework Core 9.0.11**: ORM para acceso a datos
- **PostgreSQL**: Base de datos
- **Npgsql.EntityFrameworkCore.PostgreSQL**: Proveedor de PostgreSQL para EF Core
- **JWT Bearer Authentication**: Autenticación basada en tokens
- **PowerShell**: Scripts de automatización

## 📦 Requisitos Previos

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [PostgreSQL](https://www.postgresql.org/download/) (versión 12 o superior)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) o [VS Code](https://code.visualstudio.com/)
- PowerShell 5.1 o superior (para scripts)

## 🚀 Instalación

1. **Clonar el repositorio**
   ```bash
   git clone <url-del-repositorio>
   cd ECommerce
   ```

2. **Restaurar paquetes NuGet**
   ```bash
   dotnet restore
   ```

3. **Configurar la base de datos**
   - Crear una base de datos PostgreSQL llamada `ECommerceDB`
   - O modificar la cadena de conexión en `appsettings.json`

4. **Configurar appsettings.json**
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Host=localhost;Port=5432;Database=ECommerceDB;Username=tu_usuario;Password=tu_contraseña"
     },
     "Jwt": {
       "Key": "tu_clave_secreta_muy_larga_y_segura",
       "Issuer": "ECommerce",
       "Audience": "ECommerceUsers",
       "ExpirationMinutes": 60
     }
   }
   ```

5. **Ejecutar la aplicación**
   ```bash
   cd ECommerce
   dotnet run
   ```

La aplicación estará disponible en `https://localhost:5001` o `http://localhost:5000` (según la configuración).

## ⚙️ Configuración

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=ECommerceDB;Username=postgres;Password=tu_password"
  },
  "Jwt": {
    "Key": "Tu_clave_secreta_muy_larga_minimo_32_caracteres",
    "Issuer": "ECommerce",
    "Audience": "ECommerceUsers",
    "ExpirationMinutes": 60
  },
  "AllowedHosts": "*"
}
```

### Variables de Entorno (Opcional)

Puedes usar variables de entorno para configuraciones sensibles:

- `ConnectionStrings__DefaultConnection`
- `Jwt__Key`
- `Jwt__Issuer`
- `Jwt__Audience`

## 📁 Estructura del Proyecto

```
ECommerce/
├── ECommerce/                          # Proyecto Host (Startup)
│   ├── Program.cs                      # Configuración principal
│   ├── Extension/
│   │   └── DatabaseMigrationExtensions.cs  # Auto-migraciones
│   └── appsettings.json                # Configuración
│
├── Modules/                            # Módulos del sistema
│   ├── ECommerce.Module.Core/         # Módulo Core (IPlugin)
│   │   └── IPlugin.cs                 # Interfaz base para plugins
│   │
│   ├── Ecommerce.Module.User/         # Módulo de Usuarios
│   │   ├── Controllers/               # Controladores API
│   │   ├── Services/                  # Lógica de negocio
│   │   ├── Models/                    # Entidades
│   │   ├── DTOs/                      # Data Transfer Objects
│   │   ├── Data/                      # DbContext y configuración
│   │   ├── Migrations/                # Migraciones de BD
│   │   └── UserPlugin.cs              # Plugin del módulo
│   │
│   └── ECommerce.Module.Product/      # Módulo de Productos
│       ├── Controllers/
│       ├── Services/
│       ├── Models/
│       ├── Data/
│       ├── Migrations/
│       └── ProductsPlugin.cs
│
└── migrate-all.ps1                    # Script de migraciones
```

## 🔌 Módulos

### Módulo Core (`ECommerce.Module.Core`)

Módulo base que define la interfaz `IPlugin` que deben implementar todos los módulos:

```csharp
public interface IPlugin
{
    string Name { get; }
    void ConfigureServices(IServiceCollection services, IConfiguration config);
    void Configure(WebApplication app);
    void MapEndpoints(WebApplication app);
}
```

### Módulo de Usuarios (`Ecommerce.Module.User`)

Gestiona usuarios, autenticación y datos geográficos:

- **Modelos**: User, Role, Country, Province, City
- **Funcionalidades**:
  - Registro y gestión de usuarios
  - Autenticación JWT
  - Gestión de roles
  - Datos geográficos (países, provincias, ciudades)

### Módulo de Productos (`ECommerce.Module.Product`)

Gestiona productos, categorías, tiendas e imágenes:

- **Modelos**: Product, Category, Store, ProductImage
- **Funcionalidades**:
  - CRUD de productos
  - Gestión de categorías
  - Gestión de tiendas
  - Imágenes de productos

## 🌐 API Endpoints

### Autenticación

#### `POST /api/auth/login`
Iniciar sesión y obtener token JWT.

**Request:**
```json
{
  "email": "usuario@example.com",
  "password": "contraseña"
}
```

**Response:**
```json
{
  "id": "guid",
  "email": "usuario@example.com",
  "token": "jwt_token_here",
  "role": "Admin"
}
```

### Usuarios

- `POST /api/user/CreateUser` - Crear nuevo usuario
- `GET /api/user/GetUserById/{id}` - Obtener usuario por ID
- `GET /api/user/GetAll` - Obtener todos los usuarios

### Productos

- `GET /api/products` - Obtener todos los productos
- `GET /api/products/{id}` - Obtener producto por ID
- `POST /api/products` - Crear nuevo producto
- `PUT /api/products/{id}` - Actualizar producto
- `DELETE /api/products/{id}` - Eliminar producto

### Tiendas

- `GET /api/store` - Obtener todas las tiendas
- `GET /api/store/{id}` - Obtener tienda por ID
- `POST /api/store` - Crear nueva tienda
- `PUT /api/store/{id}` - Actualizar tienda
- `DELETE /api/store/{id}` - Eliminar tienda

### Ubicaciones

- `GET /api/country` - Obtener países
- `GET /api/province` - Obtener provincias
- `GET /api/city` - Obtener ciudades

## 🗄️ Base de Datos y Migraciones

### Auto-migraciones

La aplicación aplica automáticamente las migraciones pendientes al iniciar en modo **Development**. Esto se realiza mediante el método `ApplyAllMigrations()` que detecta todos los DbContexts registrados.

### Crear Migraciones Manualmente

Usa el script PowerShell para crear migraciones en todos los módulos:

```powershell
.\migrate-all.ps1 "NombreDeLaMigracion"
```

**Ejemplo:**
```powershell
.\migrate-all.ps1 "AddNewFeature"
```

El script:
- ✅ Detecta automáticamente todos los módulos
- ✅ Verifica la compilación de cada módulo
- ✅ Crea migraciones para cada DbContext
- ✅ Muestra errores detallados si algo falla
- ✅ Advierte si la aplicación está ejecutándose

### Crear Migración Individual

Para crear una migración en un módulo específico:

```bash
# Módulo User
dotnet ef migrations add NombreMigracion --project Modules/Ecommerce.Module.User/Ecommerce.Module.User.csproj --startup-project ECommerce/ECommerce.Host.csproj --context Ecommerce.Module.User.Data.UserDbContext

# Módulo Products
dotnet ef migrations add NombreMigracion --project Modules/ECommerce.Module.Product/ECommerce.Module.Products.csproj --startup-project ECommerce/ECommerce.Host.csproj --context ECommerce.Module.Products.Data.ProductsDbContext
```

### Aplicar Migraciones Manualmente

```bash
# Aplicar migraciones del módulo User
dotnet ef database update --project Modules/Ecommerce.Module.User/Ecommerce.Module.User.csproj --startup-project ECommerce/ECommerce.Host.csproj --context Ecommerce.Module.User.Data.UserDbContext

# Aplicar migraciones del módulo Products
dotnet ef database update --project Modules/ECommerce.Module.Product/ECommerce.Module.Products.csproj --startup-project ECommerce/ECommerce.Host.csproj --context ECommerce.Module.Products.Data.ProductsDbContext
```

## 🔐 Autenticación

La aplicación utiliza autenticación JWT (JSON Web Tokens). Para acceder a endpoints protegidos:

1. **Obtener token**: `POST /api/auth/login`
2. **Incluir token en requests**: Agregar header `Authorization: Bearer {token}`

**Ejemplo con cURL:**
```bash
# Login
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"usuario@example.com","password":"contraseña"}'

# Request autenticado
curl -X GET https://localhost:5001/api/user/GetAll \
  -H "Authorization: Bearer {tu_token_jwt}"
```

## 💻 Desarrollo

### Agregar un Nuevo Módulo

1. **Crear proyecto de módulo** en `Modules/`
2. **Implementar IPlugin**:
   ```csharp
   public class MiModuloPlugin : IPlugin
   {
       public string Name => "Mi Módulo";
       
       public void ConfigureServices(IServiceCollection services, IConfiguration config)
       {
           // Registrar servicios, DbContext, etc.
       }
       
       public void Configure(WebApplication app)
       {
           // Configurar middlewares si es necesario
       }
       
       public void MapEndpoints(WebApplication app)
       {
           // Mapear endpoints minimal API si es necesario
       }
   }
   ```
3. **Agregar referencia** en `ECommerce.Host.csproj`
4. **Compilar** y el módulo se cargará automáticamente

### Estructura de un Módulo

```
MiModulo/
├── Controllers/          # API Controllers
├── Services/             # Lógica de negocio
├── Models/               # Entidades
├── DTOs/                 # Data Transfer Objects
├── Data/                 # DbContext
├── Migrations/           # Migraciones
└── MiModuloPlugin.cs     # Plugin principal
```

## 📜 Scripts Útiles

### migrate-all.ps1

Script para crear migraciones en todos los módulos:

```powershell
.\migrate-all.ps1 "NombreMigracion"
```

**Características:**
- Detecta automáticamente módulos
- Verifica compilación
- Crea migraciones para todos los DbContexts
- Manejo de errores mejorado

## 🐛 Troubleshooting

### Error: "Archivos bloqueados"

Si ves errores de archivos bloqueados al crear migraciones:
1. Detén la aplicación si está ejecutándose
2. Cierra Visual Studio si está abierto
3. Vuelve a ejecutar el script

### Error: "No se encontró el proyecto"

Verifica que estés ejecutando el script desde la raíz del proyecto:
```powershell
cd "D:\Bootcamp 4.0\Proy Final\ECommerce"
.\migrate-all.ps1 "NombreMigracion"
```

### Error de conexión a PostgreSQL

1. Verifica que PostgreSQL esté ejecutándose
2. Revisa la cadena de conexión en `appsettings.json`
3. Asegúrate de que la base de datos exista

## 📝 Notas

- Las auto-migraciones solo se ejecutan en modo **Development**
- En producción, aplica las migraciones manualmente o mediante CI/CD
- El script `migrate-all.ps1` detecta si la aplicación está ejecutándose y advierte al usuario
- Cada módulo tiene su propio DbContext y migraciones independientes

## 📄 Licencia

Este proyecto es parte de un bootcamp de desarrollo.

## 👥 Contribuidores

- Desarrollado como proyecto final de bootcamp

---

**Última actualización**: Diciembre 2025

