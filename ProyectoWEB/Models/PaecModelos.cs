using System.ComponentModel.DataAnnotations;

namespace ProyectoWEB.Models;

// DTOs que reflejan el JSON de la API (nombres de propiedad idénticos).

public class EdificioDto
{
    public string IdEdificio { get; set; } = string.Empty;
    public string Edificio { get; set; } = string.Empty;
}

public class MovimientoDto
{
    public byte IdTipoMovimiento { get; set; }
    public string Movimiento { get; set; } = string.Empty;
}

public class RegistroAguaDto
{
    public int Clave { get; set; }
    public DateTime FechaRegistro { get; set; }
    public int CantidadLitros { get; set; }
    public byte ClaveMovimiento { get; set; }
    public string Movimiento { get; set; } = string.Empty;
    public string NombreRegistrador { get; set; } = string.Empty;
    public string ClaveEdificio { get; set; } = string.Empty;
    public string Edificio { get; set; } = string.Empty;
}

/// <summary>Lo que envía el formulario de captura (la vista).</summary>
public class NuevoRegistroForm
{
    [Required(ErrorMessage = "Seleccione un tipo de movimiento.")]
    [Range(1, 255, ErrorMessage = "Seleccione un tipo de movimiento.")]
    public byte ClaveMovimiento { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad de litros debe ser mayor que cero.")]
    public int CantidadLitros { get; set; }

    [Required(ErrorMessage = "Seleccione un edificio.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "Seleccione un edificio.")]
    public string ClaveEdificio { get; set; } = string.Empty;

    [Required(ErrorMessage = "Escriba quién registra.")]
    [StringLength(200, ErrorMessage = "El nombre no puede superar 200 caracteres.")]
    public string NombreRegistrador { get; set; } = string.Empty;

    /// <summary>Día del registro (yyyy-MM-dd). Si viene vacío se usa la fecha actual.</summary>
    public DateTime? Fecha { get; set; }
}

public class FormularioViewModel
{
    public List<EdificioDto> Edificios { get; set; } = new();
    public List<MovimientoDto> Movimientos { get; set; } = new();
    public List<RegistroAguaDto> Registros { get; set; } = new();
    public string? Error { get; set; }
}

// ----- Dashboard -----

public class ResumenMensual
{
    public string Mes { get; set; } = string.Empty;
    public int Dias { get; set; }
    public int TotalLitros { get; set; }
    public double PromedioDiario { get; set; }
    public double PromedioSemanal { get; set; }
}

public class ResumenSemanal
{
    public string Etiqueta { get; set; } = string.Empty;
    public int Recolectados { get; set; }
    public int Huerto { get; set; }
}

public class DashboardViewModel
{
    public List<ResumenMensual> Meses { get; set; } = new();
    public ResumenMensual Total { get; set; } = new();
    public List<ResumenSemanal> Semanas { get; set; } = new();
    public int TotalRecolectado { get; set; }
    public int TotalHuerto { get; set; }
    public DateTime? UltimoRegistro { get; set; }
    public List<RegistroAguaDto> Ultimos { get; set; } = new();
    public string? Error { get; set; }
    /// <summary>Máximo del eje vertical de la gráfica mensual (litros).</summary>
    public int EjeMaximo { get; set; }
    public bool SinDatos => Ultimos.Count == 0;
}
