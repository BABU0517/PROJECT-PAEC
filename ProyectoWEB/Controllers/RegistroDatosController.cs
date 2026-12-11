using Microsoft.AspNetCore.Mvc;
using ProyectoWEB.Models;
using ProyectoWEB.Services;

namespace PROJECTPAEC.Controllers;

public class RegistroDatosController : Controller
{
    private readonly PaecApiClient api;
    private readonly ILogger<RegistroDatosController> logger;

    public RegistroDatosController(PaecApiClient api, ILogger<RegistroDatosController> logger)
    {
        this.api = api;
        this.logger = logger;
    }

    public async Task<IActionResult> Formulario(CancellationToken ct)
    {
        var vm = new FormularioViewModel();
        try
        {
            vm.Edificios = await api.ObtenerEdificiosAsync(ct);
            vm.Movimientos = await api.ObtenerMovimientosAsync(ct);
            vm.Registros = await api.ObtenerRegistrosAsync(ct);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            logger.LogError(ex, "No se pudieron cargar los datos del formulario desde la API.");
            vm.Error = "No se pudo conectar con la API. Verifique que esté en ejecución y que SQL Server esté disponible.";
        }
        return View(vm);
    }

    /// <summary>Recibe el JSON del formulario y lo guarda en la BD a través de la API.</summary>
    [HttpPost]
    public async Task<IActionResult> Guardar([FromBody] NuevoRegistroForm form, CancellationToken ct)
    {
        if (!ModelState.IsValid)
        {
            var mensajes = ModelState.Values
                .SelectMany(v => v.Errors).Select(e => e.ErrorMessage).Distinct();
            return BadRequest(new { mensaje = string.Join(" ", mensajes) });
        }

        if (form.Fecha is not null && form.Fecha.Value.Date > DateTime.Today)
            return BadRequest(new { mensaje = "La fecha no puede ser posterior a hoy." });

        try
        {
            var (clave, error) = await api.CrearRegistroAsync(form, ct);
            if (clave is null)
                return BadRequest(new { mensaje = error ?? "No se pudo guardar el registro." });

            return Ok(new { clave });
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            logger.LogError(ex, "No se pudo guardar el registro en la API.");
            return StatusCode(503, new { mensaje = "No se pudo conectar con la API. Intente de nuevo." });
        }
    }
}
