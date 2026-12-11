using System.Net.Http.Json;
using ProyectoWEB.Models;

namespace ProyectoWEB.Services;

/// <summary>Cliente tipado para consumir la API de PAEC desde los controladores MVC.</summary>
public class PaecApiClient
{
    private readonly HttpClient http;
    public PaecApiClient(HttpClient http) => this.http = http;

    public async Task<List<EdificioDto>> ObtenerEdificiosAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<EdificioDto>>("api/edificios", ct) ?? new();

    public async Task<List<MovimientoDto>> ObtenerMovimientosAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<MovimientoDto>>("api/movimientos", ct) ?? new();

    public async Task<List<RegistroAguaDto>> ObtenerRegistrosAsync(CancellationToken ct = default) =>
        await http.GetFromJsonAsync<List<RegistroAguaDto>>("api/registrosagua", ct) ?? new();

    /// <summary>Guarda un registro. Devuelve el Id generado o un mensaje de error.</summary>
    public async Task<(int? Clave, string? Error)> CrearRegistroAsync(
        NuevoRegistroForm form, CancellationToken ct = default)
    {
        var cuerpo = new
        {
            Clave = 0, // 0 = la base de datos genera el identificador
            FechaRegistro = FechaCompleta(form.Fecha),
            form.CantidadLitros,
            form.ClaveMovimiento,
            form.NombreRegistrador,
            form.ClaveEdificio
        };

        using var respuesta = await http.PostAsJsonAsync("api/registrosagua", cuerpo, ct);
        if (respuesta.IsSuccessStatusCode)
        {
            var creado = await respuesta.Content.ReadFromJsonAsync<RespuestaCreado>(cancellationToken: ct);
            return (creado?.Clave, null);
        }

        var texto = await respuesta.Content.ReadAsStringAsync(ct);
        return (null, ExtraerMensaje(texto) ?? $"La API respondió {(int)respuesta.StatusCode}.");
    }

    // La fecha elegida + la hora actual; si no hay fecha, ahora mismo.
    private static DateTime FechaCompleta(DateTime? dia)
    {
        var ahora = DateTime.Now;
        return dia is null ? ahora : dia.Value.Date + ahora.TimeOfDay;
    }

    private static string? ExtraerMensaje(string json)
    {
        try
        {
            using var doc = System.Text.Json.JsonDocument.Parse(json);
            var raiz = doc.RootElement;
            if (raiz.TryGetProperty("mensaje", out var m)) return m.GetString();
            if (raiz.TryGetProperty("errors", out var errores))
            {
                var mensajes = errores.EnumerateObject()
                    .SelectMany(p => p.Value.EnumerateArray().Select(v => v.GetString()));
                return string.Join(" ", mensajes);
            }
        }
        catch (System.Text.Json.JsonException) { }
        return null;
    }

    private record RespuestaCreado(int Clave);
}
