using Microsoft.AspNetCore.Mvc;
using CRUD.Edificios;

namespace API.Controllers;

[ApiController]
[Route("api/edificios")]
public class EdificiosController : ControllerBase
{
    private readonly EdificiosRepository repository;
    public EdificiosController(EdificiosRepository repository) => this.repository = repository;

    [HttpGet]
    public IActionResult List() => Ok(repository.List());

    [HttpPost]
    public IActionResult Create([FromBody] CrearEdificio registro)
    {
        if (repository.Read(registro.IdEdificio) is not null)
            return Conflict(new { mensaje = "Ya existe un edificio con ese identificador." });

        repository.Create(registro);
        return CreatedAtAction(nameof(Read), new { clave = registro.IdEdificio }, new { Clave = registro.IdEdificio });
    }

    [HttpGet("{clave}")]
    public IActionResult Read(string clave)
    {
        var registro = repository.Read(clave);
        return registro is null ? NotFound(new { mensaje = "No se encontró el edificio solicitado." }) : Ok(registro);
    }

    [HttpPut("{clave}")]
    public IActionResult Update(string clave, [FromBody] ActualizarEdificio registro)
    {
        if (repository.Read(clave) is null)
            return NotFound(new { mensaje = "No se encontró el edificio que se desea actualizar." });
        repository.Update(clave, registro);
        return NoContent();
    }

    [HttpDelete("{clave}")]
    public IActionResult Delete(string clave)
    {
        if (repository.Read(clave) is null)
            return NotFound(new { mensaje = "No se encontró el edificio que se desea eliminar." });
        repository.Delete(clave);
        return NoContent();
    }
}
