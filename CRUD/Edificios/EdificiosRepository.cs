using CRUD;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace CRUD.Edificios;

public class EdificiosRepository : repository
{
    public EdificiosRepository(IConfiguration configuration) : base(configuration) { }

    public void Create(CrearEdificio registro)
    {
        EjecutarConsulta("CrearEdificios",
            new SqlParameter("@IdEdificio", SqlDbType.Char, 2) { Value = registro.IdEdificio },
            new SqlParameter("@Edificio", SqlDbType.VarChar, 20) { Value = registro.Edificio });
    }

    public List<MostrarEdificio> List()
    {
        DataTable tabla = ObtenerRegistros("ListarEdificios");
        return tabla.Rows.Cast<DataRow>().Select(fila => new MostrarEdificio
        {
            IdEdificio = Convert.ToString(fila["IdEdificio"])?.Trim() ?? string.Empty,
            Edificio = Convert.ToString(fila["Edificio"]) ?? string.Empty
        }).ToList();
    }

    public MostrarEdificio? Read(string clave)
    {
        DataTable tabla = ObtenerRegistros("MostrarEdificios",
            new SqlParameter("@IdEdificio", SqlDbType.Char, 2) { Value = clave });

        if (tabla.Rows.Count == 0) return null;
        DataRow fila = tabla.Rows[0];
        return new MostrarEdificio
        {
            IdEdificio = Convert.ToString(fila["IdEdificio"])?.Trim() ?? string.Empty,
            Edificio = Convert.ToString(fila["Edificio"]) ?? string.Empty
        };
    }

    public void Update(string clave, ActualizarEdificio registro)
    {
        EjecutarConsulta("ActualizarEdificios",
            new SqlParameter("@IdEdificio", SqlDbType.Char, 2) { Value = clave },
            new SqlParameter("@Edificio", SqlDbType.VarChar, 20) { Value = registro.Edificio });
    }

    public void Delete(string clave)
    {
        EjecutarConsulta("EliminarEdificio",
            new SqlParameter("@IdEdificio", SqlDbType.Char, 2) { Value = clave });
    }
}
