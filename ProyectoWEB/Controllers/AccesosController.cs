using Microsoft.AspNetCore.Mvc;

namespace PROJECTPAEC.Controllers;

public class AccesosController : Controller
{
    public IActionResult Registro()
    {
        return View();
    }
    public IActionResult Perfil()
    {
        return View();
    }
     public IActionResult PerfilAdmin()
    {
        return View();
    }
     public IActionResult PerfilMantenimiento()
    {
        return View();
    }
     public IActionResult PerfilUsuario()
    {
        return View();
    }
}