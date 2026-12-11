using Microsoft.AspNetCore.Mvc;
using ProyectoWEB.Models;
using ProyectoWEB.Services;

namespace ProyectoWEB.Controllers;

public class PanelController : Controller
{
    private readonly PaecApiClient api;
    private readonly ILogger<PanelController> logger;

    public PanelController(PaecApiClient api, ILogger<PanelController> logger)
    {
        this.api = api;
        this.logger = logger;
    }

    public async Task<IActionResult> Control(CancellationToken ct)
    {
        try
        {
            var registros = await api.ObtenerRegistrosAsync(ct);
            return View(DashboardBuilder.Construir(registros));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            logger.LogError(ex, "No se pudo leer el historial desde la API.");
            return View(new DashboardViewModel
            {
                Error = "No se pudo conectar con la API. Verifique que esté en ejecución y que SQL Server esté disponible."
            });
        }
    }
}
