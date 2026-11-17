namespace CRUD.RegistrosAgua;

public class ActualizarRegistro
{
    public int Clave { get; set; }
    public DateTime FechaRegistro { get; set; }
    public int CantidadLitros { get; set; }
    public byte ClaveMovimiento { get; set; }
    public string NombreRegistrador { get; set; } = string.Empty;
    public string ClaveEdificio { get; set; } = string.Empty;
}