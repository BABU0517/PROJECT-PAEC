using CRUD;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace CRUD.Movimientos;

public class MovimientosRepository : repository
{
    public MovimientosRepository(IConfiguration configuration) : base(configuration) { }

    public void Create(CrearMovimiento registro)
    {
        EjecutarConsulta("CrearMovimientos",
            new SqlParameter("@IdTipoMovimiento", SqlDbType.TinyInt) { Value = registro.IdTipoMovimiento },
            new SqlParameter("@Movimiento", SqlDbType.VarChar, 50) { Value = registro.Movimiento });
    }

    public List<MostrarMovimiento> List()
    {
        DataTable tabla = ObtenerRegistros("ListarMovimientos");
        return tabla.Rows.Cast<DataRow>().Select(fila => new MostrarMovimiento
        {
            IdTipoMovimiento = Convert.ToByte(fila["IdTipoMovimiento"]),
            Movimiento = Convert.ToString(fila["Movimiento"]) ?? string.Empty
        }).ToList();
    }

    public MostrarMovimiento? Read(byte clave)
    {
        DataTable tabla = ObtenerRegistros("MostrarMovimientos",
            new SqlParameter("@IdTipoMovimiento", SqlDbType.TinyInt) { Value = clave });

        if (tabla.Rows.Count == 0) return null;
        DataRow fila = tabla.Rows[0];
        return new MostrarMovimiento
        {
            IdTipoMovimiento = Convert.ToByte(fila["IdTipoMovimiento"]),
            Movimiento = Convert.ToString(fila["Movimiento"]) ?? string.Empty
        };
    }

    public void Update(byte clave, ActualizarMovimiento registro)
    {
        EjecutarConsulta("ActualizarMovimientos",
            new SqlParameter("@IdTipoMovimiento", SqlDbType.TinyInt) { Value = clave },
            new SqlParameter("@Movimiento", SqlDbType.VarChar, 50) { Value = registro.Movimiento });
    }

    public void Delete(byte clave)
    {
        EjecutarConsulta("EliminarMovimientos",
            new SqlParameter("@IdTipoMovimiento", SqlDbType.TinyInt) { Value = clave });
    }
}
