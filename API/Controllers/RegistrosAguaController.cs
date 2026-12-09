using Microsoft.AspNetCore.Mvc;
using CRUD.RegistrosAgua;
using CRUD.Edificios;
using CRUD.Movimientos;

namespace API.Controllers;

[ApiController]
[Route("api/registrosagua")]
public class RegistrosAguaController : ControllerBase
{
    private readonly RegistrosAguaRepository registrosRepository;
    private readonly EdificiosRepository edificiosRepository;
    private readonly MovimientosRepository movimientosRepository;

    public RegistrosAguaController(
        RegistrosAguaRepository registrosRepository,
        EdificiosRepository edificiosRepository,
        MovimientosRepository movimientosRepository)
    {
        this.registrosRepository = registrosRepository;
        this.edificiosRepository = edificiosRepository;
        this.movimientosRepository = movimientosRepository;
    }

    [HttpPost]
    public IActionResult Create([FromBody] CrearRegistro registro)
    {
        if (registrosRepository.Read(registro.Clave) is not null)
            return Conflict(new { mensaje = "Ya existe un registro con ese identificador." });

        if (edificiosRepository.Read(registro.ClaveEdificio) is null)
            ModelState.AddModelError(nameof(registro.ClaveEdificio), "El edificio indicado no existe.");
        if (movimientosRepository.Read(registro.ClaveMovimiento) is null)
            ModelState.AddModelError(nameof(registro.ClaveMovimiento), "El tipo de movimiento indicado no existe.");
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        registrosRepository.Create(registro);
        return CreatedAtAction(nameof(Read), new { clave = registro.Clave }, new { Clave = registro.Clave });
    }

    [HttpGet("{clave:int}")]
    public IActionResult Read(int clave)
    {
        var registro = registrosRepository.Read(clave);
        return registro is null ? NotFound(new { mensaje = "No se encontró el registro de agua solicitado." }) : Ok(registro);
    }

    [HttpPut("{clave:int}")]
    public IActionResult Update(int clave, [FromBody] ActualizarRegistro registro)
    {
        if (registrosRepository.Read(clave) is null)
            return NotFound(new { mensaje = "No se encontró el registro de agua que se desea actualizar." });

        if (edificiosRepository.Read(registro.ClaveEdificio) is null)
            ModelState.AddModelError(nameof(registro.ClaveEdificio), "El edificio indicado no existe.");
        if (movimientosRepository.Read(registro.ClaveMovimiento) is null)
            ModelState.AddModelError(nameof(registro.ClaveMovimiento), "El tipo de movimiento indicado no existe.");
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        registrosRepository.Update(clave, registro);
        return NoContent();
    }

    [HttpDelete("{clave:int}")]
    public IActionResult Delete(int clave)
    {
        if (registrosRepository.Read(clave) is null)
            return NotFound(new { mensaje = "No se encontró el registro de agua que se desea eliminar." });
        registrosRepository.Delete(clave);
        return NoContent();
    }
}
