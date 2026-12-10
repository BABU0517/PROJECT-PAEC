# Integración del proyecto PAEC

## Ramas incorporadas

La rama de trabajo de integración parte de `main` e incorpora:

- `origin/vistas`: dashboard de captación y estilos `agua.css`.
- `origin/CRUD(sql)-CRUD(c#)`: biblioteca `CRUD`, repositorios, controladores REST de `API` y procedimientos SQL.
- `origin/analaura_dashboardvistas`: controlador `InicioPaecController`.
- `origin/hdzmtz_registrosvistas`: sus cambios de registro y validaciones ya estaban incluidos en `main`.
- `origin/alfredo`: su historial ya estaba incluido en `main`.

## Navegación de vistas

| Desde | Destino | Ruta MVC |
|---|---|---|
| Menú principal | Inicio | `/Home/Index` |
| Menú principal | Dashboard | `/Panel/Control` |
| Menú principal | Registro de agua | `/RegistroDatos/Formulario` |
| Menú principal | Selección de acceso | `/Accesos/Registro` |
| Menú principal | Perfil | `/Accesos/Perfil` |
| Selección de acceso: administrador | Acceso de administración | `/Accesos/PerfilAdmin` |
| Selección de acceso: mantenimiento | Acceso de mantenimiento | `/Accesos/PerfilMantenimiento` |
| Selección de acceso: usuario | Acceso de usuario | `/Accesos/PerfilUsuario` |
| Acceso de administración (validación visual) | Dashboard | `/Panel/Control` |
| Acceso de mantenimiento (validación visual) | Formulario de registro | `/RegistroDatos/Formulario` |
| Acceso de usuario (validación visual) | Perfil | `/Accesos/Perfil` |
| `InicioPaecController` | Dashboard integrado | `/Inicio-Paec/Dashboard` redirige a `/Panel/Control` |

## Proyectos y ejecución

La solución `Project-Paec-Solucion.slnx` contiene los tres proyectos:

- `ProyectoWEB`: interfaz MVC.
- `API`: endpoints REST; referencia al proyecto `CRUD`.
- `CRUD`: repositorios SQL Server y modelos de las operaciones.

Con el SDK de .NET 10 instalado, abre dos terminales en la raíz del repositorio:

```bash
dotnet run --project API/API.csproj
```

```bash
dotnet run --project ProyectoWEB/ProyectoWEB.csproj
```

La API está configurada para escuchar en `http://localhost:4000` y la interfaz web en `http://localhost:5238` (según los perfiles HTTP de `launchSettings.json`).

## Alcance actual del CRUD

La API contiene operaciones POST, GET por identificador, PUT y DELETE para edificios, movimientos y registros de agua. La conexión requiere que SQL Server esté disponible, que exista la base de datos PAEC y que se hayan creado las tablas y procedimientos almacenados requeridos.

**Pendiente de conectar la vista `RegistroDatos/Formulario` con la API:** los controles actuales usan nombres de edificios y tipos de movimiento como valores de texto, mientras que el CRUD requiere claves (`IdEdificio`, `IdTipoMovimiento`) y también un `IdRegistro` explícito. Además, la API actual ofrece lectura por identificador, no un listado general para llenar la tabla. No se asignaron claves arbitrarias ni se simuló una conexión a la base de datos.

Las pantallas de acceso actuales hacen validación de campos en el navegador y navegación de demostración; no implementan autenticación real.
