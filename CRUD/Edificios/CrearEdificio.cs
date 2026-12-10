using System.ComponentModel.DataAnnotations;

namespace CRUD.Edificios;

public class CrearEdificio
{
    [Required(ErrorMessage = "El identificador del edificio es obligatorio.")]
    [StringLength(2, MinimumLength = 2, ErrorMessage = "El identificador debe tener exactamente 2 caracteres.")]
    public string IdEdificio { get; set; } = string.Empty;

    [Required(ErrorMessage = "El nombre del edificio es obligatorio.")]
    [StringLength(20, ErrorMessage = "El nombre del edificio no puede superar 20 caracteres.")]
    public string Edificio { get; set; } = string.Empty;
}
