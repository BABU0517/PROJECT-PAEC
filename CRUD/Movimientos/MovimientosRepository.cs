using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CRUD.Movimientos;

public class MovimientosRepository
{
    private readonly IConfiguration configuration;

    public MovimientosRepository(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public int Create(CrearMovimiento registro)
    {
        string cadena = configuration.GetConnectionString("ConexionPAEC")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión ConexionPAEC");

        using (SqlConnection conexion = new SqlConnection(cadena))
        {
            using (SqlCommand comando = new SqlCommand("CrearMovimientos", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdTipoMovimiento", SqlDbType.TinyInt).Value = registro.IdTipoMovimiento;
                comando.Parameters.Add("@Movimiento", SqlDbType.VarChar, 50).Value = registro.Movimiento;

                conexion.Open();

                return comando.ExecuteNonQuery();
            }
        }
    }

    public MostrarMovimiento? Read(byte clave)
    {
        string cadena = configuration.GetConnectionString("ConexionPAEC")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión ConexionPAEC");

        using (SqlConnection conexion = new SqlConnection(cadena))
        {
            using (SqlCommand comando = new SqlCommand("MostrarMovimientos", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdTipoMovimiento", SqlDbType.TinyInt).Value = clave;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return new MostrarMovimiento
                        {
                            IdTipoMovimiento = Convert.ToByte(lector["IdTipoMovimiento"]),
                            Movimiento = lector["Movimiento"].ToString()!
                        };
                    }
                }
            }
        }

        return null;
    }

    public void Update(byte clave, ActualizarMovimiento registro)
    {
        string cadena = configuration.GetConnectionString("ConexionPAEC")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión ConexionPAEC");

        using (SqlConnection conexion = new SqlConnection(cadena))
        {
            using (SqlCommand comando = new SqlCommand("ActualizarMovimientos", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdTipoMovimiento", SqlDbType.TinyInt).Value = clave;
                comando.Parameters.Add("@Movimiento", SqlDbType.VarChar, 50).Value = registro.Movimiento;

                conexion.Open();

                comando.ExecuteNonQuery();
            }
        }
    }
}