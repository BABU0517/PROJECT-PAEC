using Microsoft.AspNetCore.Mvc;
using CRUD.Movimientos;

namespace API.Controllers;

[ApiController]
[Route("api/movimientos")]
public class MovimientosController : ControllerBase
{
    private readonly MovimientosRepository repository;
    public MovimientosController(MovimientosRepository repository) => this.repository = repository;

    [HttpGet]
    public IActionResult List() => Ok(repository.List());

    [HttpPost]
    public IActionResult Create([FromBody] CrearMovimiento registro)
    {
        if (repository.Read(registro.IdTipoMovimiento) is not null)
            return Conflict(new { mensaje = "Ya existe un movimiento con ese identificador." });
        repository.Create(registro);
        return CreatedAtAction(nameof(Read), new { clave = registro.IdTipoMovimiento }, new { IdTipoMovimiento = registro.IdTipoMovimiento });
    }

    [HttpGet("{clave}")]
    public IActionResult Read(byte clave)
    {
        var registro = repository.Read(clave);
        return registro is null ? NotFound(new { mensaje = "No se encontró el movimiento solicitado." }) : Ok(registro);
    }

    [HttpPut("{clave}")]
    public IActionResult Update(byte clave, [FromBody] ActualizarMovimiento registro)
    {
        if (repository.Read(clave) is null)
            return NotFound(new { mensaje = "No se encontró el movimiento que se desea actualizar." });
        repository.Update(clave, registro);
        return NoContent();
    }

    [HttpDelete("{clave}")]
    public IActionResult Delete(byte clave)
    {
        if (repository.Read(clave) is null)
            return NotFound(new { mensaje = "No se encontró el movimiento que se desea eliminar." });
        repository.Delete(clave);
        return NoContent();
    }
}
