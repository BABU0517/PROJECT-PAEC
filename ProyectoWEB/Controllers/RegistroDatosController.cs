using Microsoft.AspNetCore.Mvc;

namespace PROJECTPAEC.Controllers;

public class RegistroDatosController : Controller
{
    public IActionResult Formulario()
    {
        return View();
    }
}