using Microsoft.AspNetCore.Mvc;

namespace ProyectoWEB.Controllers;
[Route("Inicio-Paec")]
public class InicioPaecController : Controller
{
    [Route("Dashboard")]
    public IActionResult InicioDashboard()
    {
        return RedirectToAction("Control", "Panel");
    }
}