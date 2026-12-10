using CRUD;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace CRUD.RegistrosAgua;

public class RegistrosAguaRepository : repository
{
    public RegistrosAguaRepository(IConfiguration configuration) : base(configuration) { }

    public void Create(CrearRegistro registro)
    {
        EjecutarConsulta("CrearRegistrosAgua",
            new SqlParameter("@IdRegistro", SqlDbType.Int) { Value = registro.Clave },
            new SqlParameter("@FechaRegistro", SqlDbType.DateTime) { Value = registro.FechaRegistro },
            new SqlParameter("@CantidadLitros", SqlDbType.Int) { Value = registro.CantidadLitros },
            new SqlParameter("@IdTipoMovimiento", SqlDbType.TinyInt) { Value = registro.ClaveMovimiento },
            new SqlParameter("@NombreRegistrador", SqlDbType.VarChar, 200) { Value = registro.NombreRegistrador },
            new SqlParameter("@IdEdificio", SqlDbType.Char, 2) { Value = registro.ClaveEdificio });
    }

    public MostrarRegistro? Read(int clave)
    {
        DataTable tabla = ObtenerRegistros("LeerRegistrosAgua",
            new SqlParameter("@IdRegistro", SqlDbType.Int) { Value = clave });

        if (tabla.Rows.Count == 0) return null;
        DataRow fila = tabla.Rows[0];
        return new MostrarRegistro
        {
            Clave = Convert.ToInt32(fila["IdRegistro"]),
            FechaRegistro = Convert.ToDateTime(fila["FechaRegistro"]),
            CantidadLitros = Convert.ToInt32(fila["CantidadLitros"]),
            ClaveMovimiento = Convert.ToByte(fila["IdTipoMovimiento"]),
            NombreRegistrador = Convert.ToString(fila["NombreRegistrador"]) ?? string.Empty,
            ClaveEdificio = Convert.ToString(fila["IdEdificio"])?.Trim() ?? string.Empty
        };
    }

    public void Update(int clave, ActualizarRegistro registro)
    {
        EjecutarConsulta("ActualizarRegistrosAgua",
            new SqlParameter("@IdRegistro", SqlDbType.Int) { Value = clave },
            new SqlParameter("@FechaRegistro", SqlDbType.DateTime) { Value = registro.FechaRegistro },
            new SqlParameter("@CantidadLitros", SqlDbType.Int) { Value = registro.CantidadLitros },
            new SqlParameter("@IdTipoMovimiento", SqlDbType.TinyInt) { Value = registro.ClaveMovimiento },
            new SqlParameter("@NombreRegistrador", SqlDbType.VarChar, 200) { Value = registro.NombreRegistrador },
            new SqlParameter("@IdEdificio", SqlDbType.Char, 2) { Value = registro.ClaveEdificio });
    }

    public void Delete(int clave)
    {
        EjecutarConsulta("EliminarRegistrosAgua",
            new SqlParameter("@IdRegistro", SqlDbType.Int) { Value = clave });
    }
}
