# NetVue

Catálogo personal de libros para practicar una SPA con Vue y una API de ASP.NET Core. La interfaz está en español. Permite agregar, editar y eliminar libros, buscarlos por título o autor y filtrar por estado de lectura. Los cambios se guardan en SQL Server LocalDB.

## Proyectos

| Proyecto | Responsabilidad |
| --- | --- |
| [`netvue.frontend`](netvue.frontend/) | SPA con Vue 3, TypeScript y Vite. Usa Tailwind CSS para los estilos, Lucide para los iconos y Vue Sonner para las notificaciones. |
| [`NetVue.Api`](NetVue.Api/) | Minimal API de ASP.NET Core con los endpoints del catálogo. |
| [`NetVue.Application`](NetVue.Application/) | Modelo `Book` y estados de lectura. |
| [`NetVue.Data`](NetVue.Data/) | Contexto de EF Core y migraciones para SQL Server. |

## Requisitos

- Windows con SQL Server Express LocalDB y la instancia `(localdb)\MSSQLLocalDB`.
- SDK de .NET 11.
- Visual Studio con soporte para .NET 11 para ejecutar la migración desde la consola de NuGet.
- Node.js `^22.18.0` o `>=24.12.0`, con npm.

## Ejecutar en local

### 1. Preparar la base de datos

Abre [`NetVue.slnx`](NetVue.slnx) en Visual Studio. En **Herramientas → Administrador de paquetes NuGet → Consola del Administrador de paquetes**, ejecuta:

```powershell
Update-Database -Project NetVue.Data -StartupProject NetVue.Api -Context BookCatalogDbContext -Args '--environment Development'
```

Las migraciones crean `NetVueBookCatalog` y la tabla `Books`, y cargan tres libros de ejemplo. La conexión `BookCatalog` está en [`NetVue.Api/appsettings.json`](NetVue.Api/appsettings.json) y usa autenticación de Windows.

### 2. Iniciar la API

Desde la carpeta que contiene `NetVue.slnx`, ejecuta:

```powershell
dotnet run --project .\NetVue.Api\NetVue.Api.csproj --launch-profile https
```

También puedes iniciar `NetVue.Api` con el perfil **https** desde Visual Studio. La API escucha en `https://localhost:7122`. Para comprobarla, abre [GET /api/health](https://localhost:7122/api/health) o [GET /api/books](https://localhost:7122/api/books).

### 3. Iniciar Vue

Con la API en ejecución, abre otra terminal en la carpeta de la solución y ejecuta:

```powershell
Set-Location .\netvue.frontend
npm.cmd ci
npm.cmd run dev
```

Abre [http://localhost:63113](http://localhost:63113). El proxy de Vite reenvía las peticiones `/api` a la API HTTPS local durante el desarrollo.

## Rutas del catálogo

| Método y ruta | Operación |
| --- | --- |
| `GET /api/books` | Lista los libros. |
| `POST /api/books` | Crea un libro con `title` y `author`, con estado inicial `pending`. |
| `PUT /api/books/{id}` | Actualiza el título y el autor. |
| `PATCH /api/books/{id}/status` | Cambia `status` siguiendo `pending` → `reading` → `read`. |
| `DELETE /api/books/{id}` | Elimina el libro. |

## Compilar

Desde la carpeta de la solución, ejecuta `dotnet build .\NetVue.Api\NetVue.Api.csproj`. Desde `netvue.frontend`, ejecuta `npm.cmd run build` para comprobar los tipos de Vue y generar la compilación del frontend.
