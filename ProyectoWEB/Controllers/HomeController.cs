using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProyectoWEB.Models;

namespace ProyectoWEB.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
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
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
