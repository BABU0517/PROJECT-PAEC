# PROJECT-PAEC

Solución .NET con tres proyectos: `API`, `CRUD` y `ProyectoWEB`. Esta entrega conserva esa estructura y adapta el patrón CRUD de los tutoriales a SQL Server/T-SQL.

## Requisitos
- .NET SDK 10 (según los archivos `.csproj`).
- Microsoft SQL Server / SQL Server Express.
- Visual Studio o Visual Studio Code.

## Configurar la base de datos
1. Abra `API/appsettings.json`.
2. Revise `ConnectionStrings:ConexionPAEC` y ajuste el servidor y catálogo a su instalación.
3. Abra `BaseDatos/Procedimientos_PAEC_SQLServer.sql` en SQL Server Management Studio.
4. Antes de ejecutar el script, confirme que existen las tablas y columnas descritas en el encabezado del archivo. El ZIP original no incluye el script de creación de tablas ni el diagrama físico de PAEC.
5. Ejecute el script en la base de datos `PAEC`.

## Ejecutar la API
Desde la carpeta `API`:

```bash
dotnet restore
dotnet run
```

La URL concreta se muestra en la terminal. En entorno Development se expone el documento OpenAPI en `/openapi/v1.json` (según configuración de ASP.NET Core).

## Endpoints CRUD
| Recurso | GET | POST | PUT | DELETE |
|---|---|---|---|---|
| Edificios | `/api/edificios/{clave}` | `/api/edificios` | `/api/edificios/{clave}` | `/api/edificios/{clave}` |
| Movimientos | `/api/movimientos/{clave}` | `/api/movimientos` | `/api/movimientos/{clave}` | `/api/movimientos/{clave}` |
| Registros de agua | `/api/registrosagua/{clave}` | `/api/registrosagua` | `/api/registrosagua/{clave}` | `/api/registrosagua/{clave}` |

`POST` y `PUT` reciben JSON con los nombres de propiedades definidos en los modelos C# (se conserva la política JSON original de nombres).

## Prueba de conexión
`GET /api/PruebaConexion` verifica la conexión configurada. La respuesta no revela detalles internos de SQL Server.

## Cambios principales
- `CRUD/repository.cs` ahora centraliza la conexión, creación de comandos y lectura de resultados con `SqlDataAdapter`/`DataTable`, siguiendo el segundo tutorial.
- Los tres repositorios heredan de `CRUD.repository`.
- Se agregaron validaciones de entrada con Data Annotations y `IValidatableObject`.
- Los controladores responden `404` cuando el recurso no existe y `409` ante identificadores duplicados.
- Registros de agua comprueba que el edificio y el tipo de movimiento existan antes de crear/actualizar.
- Se completaron las operaciones DELETE de Movimientos y RegistrosAgua.

## Alcance y limitaciones
El documento MariaDB contiene siete entidades. En esta versión solo se adaptan `EDIFICIOS`, `MOVIMIENTOS` y `REGISTROSAGUA`, porque son las entidades que ya existen en el código C# de PAEC. `ROLES`, `USUARIOS`, `EQUIPOSAIRE` y `TOTEMS` requieren confirmar primero el modelo relacional y las tablas de PAEC; no se agregaron tablas nuevas ni se inventaron relaciones.

El script SQL contiene procedimientos, no crea tablas. Los nombres/tipos de columnas se dedujeron de los repositorios C# entregados y deben cotejarse con el esquema real antes de ejecutarse. No se pudo ejecutar una prueba de integración contra su instancia local de SQL Server desde este entorno.
