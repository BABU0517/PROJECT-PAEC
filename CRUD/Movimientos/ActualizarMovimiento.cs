using System.ComponentModel.DataAnnotations;

namespace CRUD.Movimientos;

public class ActualizarMovimiento
{
    [Required(ErrorMessage = "La descripción del movimiento es obligatoria.")]
    [StringLength(50, ErrorMessage = "El movimiento no puede superar 50 caracteres.")]
    public string Movimiento { get; set; } = string.Empty;
}
