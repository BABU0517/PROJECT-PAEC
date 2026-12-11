
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProyectoWEB.Models;
using ProyectoWEB.Services;

namespace ProyectoWEB.Controllers;

public class HomeController : Controller
{
    private readonly PaecApiClient api;
    private readonly ILogger<HomeController> logger;

    public HomeController(PaecApiClient api, ILogger<HomeController> logger)
    {
        this.api = api;
        this.logger = logger;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        try
        {
            var registros = await api.ObtenerRegistrosAsync(ct);

            var modelo = DashboardBuilder.Construir(registros);

            return View(modelo);
        }
        catch (Exception ex) when (
            ex is HttpRequestException ||
            ex is TaskCanceledException ||
            ex is System.Text.Json.JsonException)
        {
            logger.LogError(ex, "No se pudo leer el historial desde la API.");

            return View(new DashboardViewModel
            {
                Error = "No se pudo conectar con la API. Verifique que esté en ejecución y que SQL Server esté disponible."
            });
        }
    }

    public IActionResult Control()
    {
        return View("~/Views/Panel/Control.cshtml");
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}
