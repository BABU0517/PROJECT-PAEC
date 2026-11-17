using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;
namespace CRUD.Edificios;

public class EdificiosRepository
{
    private readonly IConfiguration configuration;
    public EdificiosRepository(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public int Create(CrearEdificio registro)
{
    string cadena = configuration.GetConnectionString("ConexionPAEC")
    ?? throw new InvalidOperationException("No se encontró la cadena de conexión ConexionPAEC");
    using (SqlConnection conexion = new SqlConnection(cadena))
    {
        using (SqlCommand comando = new SqlCommand("CrearEdificios", conexion))
        {
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@IdEdificio", SqlDbType.Char, 2).Value = registro.IdEdificio;
            comando.Parameters.Add("@Edificio", SqlDbType.VarChar, 20).Value = registro.Edificio;

            conexion.Open();

            return comando.ExecuteNonQuery();
        }
    }
}

   public MostrarEdificio? Read(string clave)
{
    string cadena = configuration.GetConnectionString("ConexionPAEC")
        ?? throw new InvalidOperationException("No se encontró la cadena de conexión ConexionPAEC");

    using (SqlConnection conexion = new SqlConnection(cadena))
    {
        using (SqlCommand comando = new SqlCommand("MostrarEdificios", conexion))
        {
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@IdEdificio", SqlDbType.Char, 2).Value = clave;

            conexion.Open();

            using (SqlDataReader lector = comando.ExecuteReader())
            {
                if (lector.Read())
                {
                    return new MostrarEdificio
                    {
                        IdEdificio = lector["IdEdificio"].ToString()!,
                        Edificio = lector["Edificio"].ToString()!
                    };
                }
            }
        }
    }

    return null;
}

    public void Update(string clave, ActualizarEdificio registro)
{
    string cadena = configuration.GetConnectionString("ConexionPAEC")
        ?? throw new InvalidOperationException("No se encontró la cadena de conexión ConexionPAEC");

    using (SqlConnection conexion = new SqlConnection(cadena))
    {
        using (SqlCommand comando = new SqlCommand("ActualizarEdificios", conexion))
        {
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.Add("@IdEdificio", SqlDbType.Char, 2).Value = clave;
            comando.Parameters.Add("@Edificio", SqlDbType.VarChar, 20).Value = registro.Edificio;

            conexion.Open();

            comando.ExecuteNonQuery();
        }
    }
}
}