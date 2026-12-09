using System.ComponentModel.DataAnnotations;

namespace CRUD.Edificios;

public class ActualizarEdificio
{
    [Required(ErrorMessage = "El nombre del edificio es obligatorio.")]
    [StringLength(20, ErrorMessage = "El nombre del edificio no puede superar 20 caracteres.")]
    public string Edificio { get; set; } = string.Empty;
}
