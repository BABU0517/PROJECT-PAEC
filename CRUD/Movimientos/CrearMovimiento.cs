using System.ComponentModel.DataAnnotations;

namespace CRUD.Movimientos;

public class CrearMovimiento
{
    [Range(1, 255, ErrorMessage = "El identificador del movimiento debe ser mayor que cero.")]
    public byte IdTipoMovimiento { get; set; }

    [Required(ErrorMessage = "La descripción del movimiento es obligatoria.")]
    [StringLength(50, ErrorMessage = "El movimiento no puede superar 50 caracteres.")]
    public string Movimiento { get; set; } = string.Empty;
}
