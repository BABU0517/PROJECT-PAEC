using Microsoft.Data.SqlClient;
using CRUD.Edificios;
using CRUD.Movimientos;
using CRUD.RegistrosAgua;

var builder = WebApplication.CreateBuilder(args);

var ConexionPAEC = builder.Configuration.GetConnectionString("ConexionPAEC");

builder.Services.AddScoped<SqlConnection>(servicios =>
    new SqlConnection(ConexionPAEC));

    builder.Services.AddScoped<EdificiosRepository>();
    builder.Services.AddScoped<MovimientosRepository>();
    builder.Services.AddScoped<RegistrosAguaRepository>();

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.MapGet("/api/PruebaConexion", async () =>
{
    try
    {
        using var conexion = new SqlConnection(ConexionPAEC);
        await conexion.OpenAsync();

        return Results.Ok("Conexión exitosa con la base de datos PAEC.");
    }
    catch (Exception ex)
    {
        return Results.Problem("Error de conexión: " + ex.Message);
    }
});

app.Run();