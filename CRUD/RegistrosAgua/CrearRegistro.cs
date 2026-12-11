using System.ComponentModel.DataAnnotations;

namespace CRUD.RegistrosAgua;

public class CrearRegistro : IValidatableObject
{
    /// <summary>0 (o ausente) = la base de datos genera el identificador.</summary>
    [Range(0, int.MaxValue, ErrorMessage = "El identificador del registro no puede ser negativo.")]
    public int Clave { get; set; }

    public DateTime FechaRegistro { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "La cantidad de litros debe ser mayor que cero.")]
    public int CantidadLitros { get; set; }

    [Range(1, 255, ErrorMessage = "Debe seleccionar un tipo de movimiento válido.")]
    public byte ClaveMovimiento { get; set; }

    [Required(ErrorMessage = "El nombre del registrador es obligatorio.")]
    [StringLength(200, ErrorMessage = "El nombre del registrador no puede superar 200 caracteres.")]
    public string NombreRegistrador { get; set; } = string.Empty;

    [Required(ErrorMessage = "El identificador del edificio es obligatorio.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "El identificador del edificio debe tener 2 caracteres.")]
    public string ClaveEdificio { get; set; } = string.Empty;

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (FechaRegistro == default)
            yield return new ValidationResult("La fecha del registro es obligatoria.", new[] { nameof(FechaRegistro) });
    }
}
