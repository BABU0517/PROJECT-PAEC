using Microsoft.AspNetCore.Mvc;
using ProyectoWEB.Models;

namespace ProyectoWEB.Controllers;

public class PanelController : Controller
{
    public IActionResult Control()
    {
        return View();
    }
}