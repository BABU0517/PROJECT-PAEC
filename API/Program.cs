using CRUD.Edificios;
using CRUD.Movimientos;
using CRUD.RegistrosAgua;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers().AddJsonOptions(options =>
{
    // Conserva los nombres de propiedades definidos en los modelos C#.
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

builder.Services.AddScoped<EdificiosRepository>();
builder.Services.AddScoped<MovimientosRepository>();
builder.Services.AddScoped<RegistrosAguaRepository>();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
    app.MapOpenApi();

app.UseHttpsRedirection();
app.MapControllers();

app.MapGet("/api/PruebaConexion", async (IConfiguration configuration) =>
{
    var cadena = configuration.GetConnectionString("ConexionPAEC");
    if (string.IsNullOrWhiteSpace(cadena))
        return Results.Problem("No está configurada la cadena de conexión ConexionPAEC.");

    try
    {
        await using var conexion = new Microsoft.Data.SqlClient.SqlConnection(cadena);
        await conexion.OpenAsync();
        return Results.Ok("Conexión exitosa con la base de datos PAEC.");
    }
    catch (Microsoft.Data.SqlClient.SqlException)
    {
        // No exponer detalles internos de SQL Server en la respuesta HTTP.
        return Results.Problem("No fue posible conectar con la base de datos PAEC. Revise la configuración y el servicio SQL Server.");
    }
});

app.Run();
