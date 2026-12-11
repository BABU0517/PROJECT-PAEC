namespace CRUD.RegistrosAgua;

/// <summary>Registro de agua con los nombres legibles de movimiento y edificio.</summary>
public class RegistroAguaDetalle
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
