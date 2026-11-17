using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;

namespace CRUD.RegistrosAgua;

public class RegistrosAguaRepository
{
    private readonly IConfiguration configuration;

    public RegistrosAguaRepository(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public int Create(CrearRegistro registro)
    {
        string cadena = configuration.GetConnectionString("ConexionPAEC")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión ConexionPAEC");

        using (SqlConnection conexion = new SqlConnection(cadena))
        {
            using (SqlCommand comando = new SqlCommand("CrearRegistrosAgua", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdRegistro", SqlDbType.Int).Value = registro.Clave;
                comando.Parameters.Add("@FechaRegistro", SqlDbType.DateTime).Value = registro.FechaRegistro;
                comando.Parameters.Add("@CantidadLitros", SqlDbType.Int).Value = registro.CantidadLitros;
                comando.Parameters.Add("@IdTipoMovimiento", SqlDbType.TinyInt).Value = registro.ClaveMovimiento;
                comando.Parameters.Add("@NombreRegistrador", SqlDbType.VarChar, 200).Value = registro.NombreRegistrador;
                comando.Parameters.Add("@IdEdificio", SqlDbType.Char, 2).Value = registro.ClaveEdificio;

                conexion.Open();

                return comando.ExecuteNonQuery();
            }
        }
    }

    public MostrarRegistro? Read(int clave)
    {
        string cadena = configuration.GetConnectionString("ConexionPAEC")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión ConexionPAEC");

        using (SqlConnection conexion = new SqlConnection(cadena))
        {
            using (SqlCommand comando = new SqlCommand("LeerRegistrosAgua", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdRegistro", SqlDbType.Int).Value = clave;

                conexion.Open();

                using (SqlDataReader lector = comando.ExecuteReader())
                {
                    if (lector.Read())
                    {
                        return new MostrarRegistro
                        {
                            Clave = Convert.ToInt32(lector["IdRegistro"]),
                            FechaRegistro = Convert.ToDateTime(lector["FechaRegistro"]),
                            CantidadLitros = Convert.ToInt32(lector["CantidadLitros"]),
                            ClaveMovimiento = Convert.ToByte(lector["IdTipoMovimiento"]),
                            NombreRegistrador = lector["NombreRegistrador"].ToString()!,
                            ClaveEdificio = lector["IdEdificio"].ToString()!
                        };
                    }
                }
            }
        }

        return null;
    }

    public void Update(int clave, ActualizarRegistro registro)
    {
        string cadena = configuration.GetConnectionString("ConexionPAEC")
            ?? throw new InvalidOperationException("No se encontró la cadena de conexión ConexionPAEC");

        using (SqlConnection conexion = new SqlConnection(cadena))
        {
            using (SqlCommand comando = new SqlCommand("ActualizarRegistrosAgua", conexion))
            {
                comando.CommandType = CommandType.StoredProcedure;

                comando.Parameters.Add("@IdRegistro", SqlDbType.Int).Value = clave;
                comando.Parameters.Add("@FechaRegistro", SqlDbType.DateTime).Value = registro.FechaRegistro;
                comando.Parameters.Add("@CantidadLitros", SqlDbType.Int).Value = registro.CantidadLitros;
                comando.Parameters.Add("@IdTipoMovimiento", SqlDbType.TinyInt).Value = registro.ClaveMovimiento;
                comando.Parameters.Add("@NombreRegistrador", SqlDbType.VarChar, 200).Value = registro.NombreRegistrador;
                comando.Parameters.Add("@IdEdificio", SqlDbType.Char, 2).Value = registro.ClaveEdificio;

                conexion.Open();

                comando.ExecuteNonQuery();
            }
        }
    }
}