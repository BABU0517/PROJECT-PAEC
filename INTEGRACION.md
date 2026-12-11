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

## Vista conectada a la base de datos

Flujo: `Formulario` (navegador) -> `POST /RegistroDatos/Guardar` (ProyectoWEB) -> `POST /api/registrosagua` (API) -> procedimiento `CrearRegistrosAguaAuto` (SQL Server).

- El formulario carga edificios y tipos de movimiento desde la BD (`GET /api/edificios`, `GET /api/movimientos`) y envía sus claves (`IdEdificio`, `IdTipoMovimiento`).
- `IdRegistro` lo genera la BD (`MAX + 1` dentro de una transacción con bloqueo); la API acepta `Clave = 0` para esto.
- El historial del formulario y el Dashboard (`/Panel/Control`) se leen con `GET /api/registrosagua` (join con nombres). Los cálculos están en `ProyectoWEB/Services/DashboardBuilder.cs`.
- Dashboard: bimestre = los dos meses que terminan en el mes del último registro; recolección = movimiento 1, envío al huerto = movimiento 2; promedio semanal = promedio diario x 5.
- La URL de la API se configura en `ProyectoWEB/appsettings.json` (`Api:BaseUrl`).

### Orden para ponerlo a funcionar
1. Crear tablas (`BASE DE DATOS/TABLAS`).
2. Ejecutar `BaseDatos/Procedimientos_PAEC_SQLServer.sql` (incluye los procedimientos nuevos `Listar*` y `CrearRegistrosAguaAuto`).
3. Ejecutar `BaseDatos/Datos_Iniciales_PAEC.sql` (catálogos). Opcional: `Datos_Prueba_Registros.sql`.
4. Levantar la API y luego ProyectoWEB.

Las pantallas de acceso actuales hacen validación de campos en el navegador y navegación de demostración; no implementan autenticación real.
