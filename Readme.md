# 📘 Minimal API – Documentación del Proyecto

Este proyecto es una **Minimal API en .NET 10** diseñada como ejemplo básico de backend moderno utilizando buenas prácticas, Entity Framework Core, endpoints organizados y documentación OpenAPI con **Scalar**.

---

## 🚀 Tecnologías Utilizadas

| Tecnología                   | Uso                                     |
| ---------------------------- | --------------------------------------- |
| **.NET 10**                  | Framework principal para servicios web  |
| **Minimal APIs**             | Creación de endpoints simples y rápidos |
| **Entity Framework Core 10** | Acceso a base de datos                  |
| **EF Core Design**           | Migraciones y herramientas              |
| **SQL Server Provider**      | Conexión a SQL Server                   |
| **Scalar.AspNetCore**        | Documentación OpenAPI moderna           |

---

## 📦 Paquetes Instalados

### 📌 Instalación manual de paquetes (si se requiere)

```bash
dotnet add package Microsoft.EntityFrameworkCore
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.AspNetCore.OpenApi
dotnet add package Scalar.AspNetCore
```

---

## 📂 Estructura del Proyecto

```
src/
└── MinimalApi.Basic/
    ├── Data/
    │   └── ApplicationDbContext.cs
    ├── Domain/
    │   ├── Dtos/
    │   └── Entities/
    ├── Endpoints/
    │   └── ProductEndpoints.cs
    ├── Services/
    │   ├── Interfaces/
    │   └── Implementation/
    ├── appsettings.json
    ├── Program.cs
    ├── MinimalApi.Basic.csproj
```

---

## ⚙️ Configuración de Base de Datos

Puedes habilitar EF Core con:

```csharp
// builder.Services.AddDbContext<ApplicationDbContext>(opt =>
//     opt.UseSqlServer(builder.Configuration.GetConnectionString("MinimalApiDb"))
// );
```

Ejemplo de conexión en `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "MinimalApiDb": "Server=localhost;Database=MinimalApiDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

---

## 🧱 Endpoints

Los endpoints se organizan en carpetas y se mapean desde `Program.cs`:

```csharp
app.MapProductEndpoints();
```

Ejemplo de endpoint:

```csharp
map.Get("/products", async (IProductService service) =>
{
    return Results.Ok(await service.GetAll());
});
```

---

## 🧪 Ejecutar el Proyecto

```bash
dotnet run --project src/MinimalApi.Basic
```

Con hot reload:

```bash
dotnet watch run --project src/MinimalApi.Basic
```

---
