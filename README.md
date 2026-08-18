# 🛒 API Tienda

API RESTful desarrollada en **.NET (C#)** para la gestión de una tienda, con operaciones CRUD sobre productos, usuarios y ventas. Construida aplicando los **principios SOLID** para lograr un código mantenible, desacoplado y escalable.

## 📋 Descripción

API backend que expone endpoints para gestionar tres entidades principales de un sistema de tienda: **Productos**, **Usuarios** y **Ventas**. El proyecto está estructurado en capas (Controllers, Services, Interfaces, DTOs, Models) siguiendo buenas prácticas de arquitectura de software.

## ✨ Funcionalidades

- 📦 **Productos**: operaciones CRUD completas (crear, consultar, actualizar, eliminar)
- 👤 **Usuarios**: gestión de usuarios de la tienda
- 💰 **Ventas**: registro y consulta de ventas
- 🏗️ Arquitectura en capas con separación de responsabilidades (Controllers → Services → Interfaces → Models)
- 📐 Aplicación de **principios SOLID** en el diseño del código

## 🧱 Principios SOLID aplicados

Este proyecto fue diseñado teniendo en cuenta los 5 principios SOLID:

- **S**ingle Responsibility — cada clase (Controller, Service) tiene una única responsabilidad
- **O**pen/Closed — la lógica de negocio se extiende mediante interfaces sin modificar código existente
- **L**iskov Substitution — las implementaciones de servicios pueden sustituirse mediante sus interfaces sin romper el sistema
- **I**nterface Segregation — interfaces específicas por entidad (`IProductoService`, `IUsuarioService`, `IVentaService`) en lugar de una interfaz genérica
- **D**ependency Inversion — los controladores dependen de abstracciones (interfaces), no de implementaciones concretas, mediante inyección de dependencias

## 🛠️ Tecnologías utilizadas

- **.NET / C#**
- **Entity Framework Core** (ORM)
- **SQL Server** (base de datos)
- Arquitectura en capas: `Controllers`, `Services`, `Interfaces`, `DTOs`, `Models`

## 🗄️ Modelo de datos

La base de datos cuenta con 3 tablas principales:

| Tabla | Descripción |
|-------|-------------|
| **Producto** | Catálogo de productos disponibles en la tienda |
| **Usuario** | Usuarios registrados en el sistema |
| **Venta** | Registro de transacciones/ventas realizadas |

## 🚀 Instalación y ejecución local

### Requisitos previos
- [.NET SDK](https://dotnet.microsoft.com/download) instalado
- SQL Server (local o en contenedor Docker)

### Pasos

```bash
# Clonar el repositorio
git clone https://github.com/tu-usuario/api-tienda.git
cd api-tienda

# Restaurar dependencias
dotnet restore

# Configurar la cadena de conexión
# Edita appsettings.Development.json con tu cadena de conexión a SQL Server

# Aplicar migraciones (si usas EF Core Migrations)
dotnet ef database update

# Ejecutar la API
dotnet run
```

La API quedará disponible en `https://localhost:{puerto}` (revisa la consola al ejecutar `dotnet run` para el puerto exacto). Puedes probar los endpoints usando el archivo `API_TIENDA.http` incluido, o con Swagger si está habilitado.

## ⚙️ Configuración

Este proyecto requiere una cadena de conexión a SQL Server. Edita `appsettings.Development.json` (no incluido/no versionado por seguridad) con tu configuración local:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=TiendaDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## 📁 Estructura del proyecto

```
├── Controllers/     # Endpoints de la API (Producto, Usuario, Venta)
├── Services/        # Lógica de negocio
├── Interfaces/       # Contratos/abstracciones para inyección de dependencias
├── DTOs/             # Objetos de transferencia de datos
├── Models/           # Entidades del dominio (mapeadas a la base de datos)
├── Properties/
├── Program.cs        # Punto de entrada y configuración de la app
└── appsettings.json   # Configuración general
```

## 📌 Notas

- Este proyecto no implementa autenticación/autorización; es una API de tipo CRUD abierta, pensada como ejercicio académico enfocado en arquitectura y principios SOLID.
- Próxima mejora posible: agregar autenticación con JWT y control de roles.

## 📌 Estado del proyecto

✅ Completo y funcional.

## 👤 Autor

Desarrollado por Adrian-Ariza como parte de mi formación en Ingeniería de Sistemas.

- LinkedIn: https://www.linkedin.com/in/adrian-ariza-tapia-41a4603b7/
- GitHub: [@Adrian-Ariza](https://github.com/Adrian-Ariza)
